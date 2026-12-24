import { Component, inject } from '@angular/core';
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
  }

  protected select(id: string): void {
    this.user.select(Number(id));
    this.router.navigate([this.user.isManager() ? '/approvals' : '/my-leave']);
  }
}
