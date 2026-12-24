import { Injectable, computed, inject, signal } from '@angular/core';
import { Employee } from './api.models';
import { LeaveApiService } from './leave-api.service';
import { problemMessages } from './problem-messages';

/** Who the user is acting as. Replaces login in this POC. */
@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private readonly api = inject(LeaveApiService);

  readonly employees = signal<Employee[]>([]);
  readonly current = signal<Employee | null>(null);
  readonly errors = signal<string[]>([]);
  readonly isManager = computed(() => this.current()?.isManager ?? false);

  load(): void {
    this.api.getEmployees().subscribe({
      next: (employees) => {
        this.employees.set(employees);
        this.current.set(employees.find((e) => !e.isManager) ?? employees[0] ?? null);
      },
      error: (error) => this.errors.set(problemMessages(error)),
    });
  }

  select(id: number): void {
    this.current.set(this.employees().find((e) => e.id === id) ?? null);
  }
}
