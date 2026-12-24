import { DatePipe } from '@angular/common';
import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Subscription, forkJoin } from 'rxjs';
import { Balance, LeaveRequest, LeaveType } from '../core/api.models';
import { CurrentUserService } from '../core/current-user.service';
import { LeaveApiService } from '../core/leave-api.service';
import { problemMessages } from '../core/problem-messages';
import { Copilot } from './copilot/copilot';

@Component({
  selector: 'app-my-leave',
  imports: [ReactiveFormsModule, DatePipe, Copilot],
  templateUrl: './my-leave.html',
  styleUrl: './my-leave.css',
})
export class MyLeave {
  private readonly api = inject(LeaveApiService);
  private readonly user = inject(CurrentUserService);
  private loading?: Subscription;

  protected readonly employeeId = computed(() => this.user.current()?.id);
  protected readonly balance = signal<Balance | null>(null);
  protected readonly requests = signal<LeaveRequest[]>([]);
  protected readonly errors = signal<string[]>([]);
  protected readonly saving = signal(false);

  protected readonly form = new FormGroup({
    startDate: new FormControl('', { nonNullable: true }),
    endDate: new FormControl('', { nonNullable: true }),
    type: new FormControl<LeaveType>('Annual', { nonNullable: true }),
    reason: new FormControl('', { nonNullable: true }),
  });

  constructor() {
    // Start again whenever another person is selected.
    effect(() => {
      const id = this.user.current()?.id;
      untracked(() => {
        this.form.reset();
        this.errors.set([]);
        this.balance.set(null);
        this.requests.set([]);
        if (id !== undefined) this.load(id);
      });
    });
  }

  /** Shows what the Copilot's Confirm button has just added. */
  protected reload(): void {
    const id = this.employeeId();
    if (id !== undefined) this.load(id);
  }

  protected submit(): void {
    const employee = this.user.current();
    if (!employee || this.saving()) return;

    const { startDate, endDate, type, reason } = this.form.getRawValue();
    this.saving.set(true);
    this.errors.set([]);
    this.api
      .submit({ employeeId: employee.id, startDate: startDate || null, endDate: endDate || null, type, reason: reason || null })
      .subscribe({
        next: () => {
          this.saving.set(false);
          if (this.user.current()?.id !== employee.id) return;
          this.form.reset();
          this.load(employee.id);
        },
        error: (error) => {
          this.saving.set(false);
          if (this.user.current()?.id === employee.id) this.errors.set(problemMessages(error));
        },
      });
  }

  private load(employeeId: number): void {
    this.loading?.unsubscribe(); // a slow answer for the previous person must not win
    this.loading = forkJoin([this.api.getBalance(employeeId), this.api.getRequests(employeeId)]).subscribe({
      next: ([balance, requests]) => {
        this.balance.set(balance);
        this.requests.set(requests);
      },
      error: (error) => this.errors.set(problemMessages(error)),
    });
  }
}
