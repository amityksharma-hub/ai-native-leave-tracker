import { DatePipe } from '@angular/common';
import { Component, ElementRef, effect, inject, input, output, signal, untracked, viewChild } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Subscription, timeout } from 'rxjs';
import { AgentApiService, ChatMessage, LeaveDraft } from '../../core/agent-api.service';
import { LeaveApiService } from '../../core/leave-api.service';
import { problemMessages } from '../../core/problem-messages';
import { Block, formatReply } from './format';

interface Line extends ChatMessage {
  blocks: Block[];
}

/** The server gives up after 30 seconds; this only covers a server that never answers. */
const GIVE_UP_AFTER_MS = 35_000;
const HISTORY_LIMIT = 20;

@Component({
  selector: 'app-copilot',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './copilot.html',
  styleUrl: './copilot.css',
})
export class Copilot {
  private readonly agent = inject(AgentApiService);
  private readonly api = inject(LeaveApiService);
  private readonly log = viewChild<ElementRef<HTMLElement>>('log');
  private waiting?: Subscription;

  readonly employeeId = input.required<number>();
  readonly submitted = output<void>();

  protected readonly lines = signal<Line[]>([]);
  protected readonly draft = signal<LeaveDraft | null>(null);
  protected readonly errors = signal<string[]>([]);
  protected readonly replying = signal(false);
  protected readonly confirming = signal(false);
  protected readonly message = new FormControl('', { nonNullable: true });

  constructor() {
    // Another person must never see this conversation or confirm this draft.
    effect(() => {
      this.employeeId();
      untracked(() => {
        this.waiting?.unsubscribe();
        this.message.reset();
        this.lines.set([]);
        this.draft.set(null);
        this.errors.set([]);
        this.replying.set(false);
        this.confirming.set(false);
      });
    });

    // Keep the newest line in view.
    effect(() => {
      this.lines();
      this.draft();
      const element = this.log()?.nativeElement;
      if (element) setTimeout(() => (element.scrollTop = element.scrollHeight));
    });
  }

  protected send(): void {
    const text = this.message.value.trim();
    if (!text || this.replying() || this.confirming()) return;

    this.message.reset();
    this.errors.set([]);
    this.draft.set(null); // a new message replaces the draft
    this.add('user', text);
    this.replying.set(true);

    const history = this.lines().slice(-HISTORY_LIMIT).map(({ role, content }) => ({ role, content }));
    this.waiting = this.agent
      .chat(this.employeeId(), history)
      .pipe(timeout(GIVE_UP_AFTER_MS))
      .subscribe({
        next: ({ reply, draft }) => {
          this.replying.set(false);
          // The server refuses blank messages, so the history must not hold one.
          this.add('assistant', reply.trim() || (draft ? 'Here is your draft.' : 'Sorry, I have no answer for that.'));
          this.draft.set(draft);
        },
        error: (error) => {
          this.replying.set(false);
          this.errors.set(problemMessages(error));
        },
      });
  }

  /** The only way a draft is ever submitted. */
  protected confirm(): void {
    const draft = this.draft();
    const employeeId = this.employeeId();
    if (!draft || this.confirming()) return;

    this.confirming.set(true);
    this.errors.set([]);
    const { type, startDate, endDate, reason } = draft;
    this.api.submit({ employeeId, type, startDate, endDate, reason }).subscribe({
      next: () => {
        this.submitted.emit();
        if (this.employeeId() !== employeeId) return;
        this.confirming.set(false);
        this.draft.set(null);
        this.add('assistant', 'Request sent. It is waiting for your manager’s decision.');
      },
      error: (error) => {
        if (this.employeeId() !== employeeId) return;
        this.confirming.set(false);
        // A refused draft cannot be confirmed; after any other failure it can be tried again.
        if (error.status === 400) this.draft.set(null);
        this.errors.set(problemMessages(error));
      },
    });
  }

  protected cancel(): void {
    this.draft.set(null);
    this.add('assistant', 'Draft cancelled. Nothing was sent.');
  }

  protected enter(event: Event): void {
    if ((event as KeyboardEvent).shiftKey) return;
    event.preventDefault();
    this.send();
  }

  private add(role: ChatMessage['role'], content: string): void {
    const blocks = role === 'assistant' ? formatReply(content) : [{ list: false, lines: [[{ text: content, bold: false }]] }];
    this.lines.update((lines) => [...lines, { role, content, blocks }]);
  }
}
