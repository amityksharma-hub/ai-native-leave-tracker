import { Routes } from '@angular/router';
import { Approvals } from './approvals/approvals';
import { MyLeave } from './my-leave/my-leave';

export const routes: Routes = [
  { path: 'my-leave', component: MyLeave },
  { path: 'approvals', component: Approvals },
  { path: '**', redirectTo: 'my-leave' },
];
