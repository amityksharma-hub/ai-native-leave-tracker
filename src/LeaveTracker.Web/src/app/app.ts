import { Component, effect, inject, untracked } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { CurrentUserService } from './core/current-user.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly user = inject(CurrentUserService);
  private readonly router = inject(Router);

  constructor() {
    this.user.load();

    // Employees only see My leave and the manager only Approvals, however the page was opened.
    effect(() => {
      const user = this.user.current();
      if (user) untracked(() => this.router.navigate([user.isManager ? '/approvals' : '/my-leave']));
    });
  }

  protected select(id: string): void {
    this.user.select(Number(id));
  }
}
