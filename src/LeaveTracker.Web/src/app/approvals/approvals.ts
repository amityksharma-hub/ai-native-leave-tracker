import { DatePipe } from '@angular/common';
import { Component, effect, inject, signal, untracked } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { LeaveRequest, PendingRequest } from '../core/api.models';
import { CurrentUserService } from '../core/current-user.service';
import { LeaveApiService } from '../core/leave-api.service';
import { problemMessages } from '../core/problem-messages';

@Component({
  selector: 'app-approvals',
  imports: [DatePipe],
  templateUrl: './approvals.html',
  styleUrl: './approvals.css',
})
export class Approvals {
  private readonly api = inject(LeaveApiService);
  private readonly user = inject(CurrentUserService);
  private loading?: Subscription;

  protected readonly pending = signal<PendingRequest[] | null>(null);
  protected readonly errors = signal<string[]>([]);
  protected readonly rowErrors = signal<Record<number, string[]>>({});
  protected readonly busy = signal<number | null>(null);

  constructor() {
    effect(() => {
      const user = this.user.current();
      untracked(() => {
        this.pending.set(null);
        this.rowErrors.set({});
        if (user?.isManager) this.load(user.id);
      });
    });
  }

  protected teamWarning(count: number): string {
    return `${count} team ${count === 1 ? 'member' : 'members'} already off on these dates`;
  }

  protected approve(request: PendingRequest): void {
    this.decide(request.id, (managerId) => this.api.approve(request.id, { managerId }));
  }

  protected reject(request: PendingRequest, comment: string): void {
    this.decide(request.id, (managerId) => this.api.reject(request.id, { managerId, comment }));
  }

  private decide(id: number, send: (managerId: number) => Observable<LeaveRequest>): void {
    const managerId = this.user.current()?.id;
    if (managerId === undefined || this.busy() !== null) return;

    this.busy.set(id);
    this.rowErrors.update((errors) => ({ ...errors, [id]: [] }));
    send(managerId).subscribe({
      next: () => {
        this.busy.set(null);
        this.pending.update((rows) => rows?.filter((r) => r.id !== id) ?? null);
        this.load(managerId); // the decision changes balances and warnings on other rows
      },
      error: (error) => {
        this.busy.set(null);
        this.rowErrors.update((errors) => ({ ...errors, [id]: problemMessages(error) }));
      },
    });
  }

  private load(managerId: number): void {
    this.loading?.unsubscribe();
    this.errors.set([]);
    this.loading = this.api.getPending(managerId).subscribe({
      next: (rows) => this.pending.set(rows),
      error: (error) => this.errors.set(problemMessages(error)),
    });
  }
}
