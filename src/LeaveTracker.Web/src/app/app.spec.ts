import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { App } from './app';
import { LeaveApiService } from './core/leave-api.service';

describe('App', () => {
  it('lists everyone in the person selector', async () => {
    const people = [
      { id: 2, name: 'Alice', managerId: 1, isManager: false },
      { id: 1, name: 'Maria Manager', managerId: null, isManager: true },
    ];
    TestBed.configureTestingModule({
      providers: [provideRouter([{ path: '**', children: [] }]), { provide: LeaveApiService, useValue: { getEmployees: () => of(people) } }],
    });

    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const options = (fixture.nativeElement as HTMLElement).querySelectorAll('option');

    expect([...options].map((o) => o.textContent?.trim())).toEqual(['Alice', 'Maria Manager']);
  });

  it('sends an employee who opened the approvals address to My leave', async () => {
    const people = [{ id: 2, name: 'Alice', managerId: 1, isManager: false }];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        { provide: LeaveApiService, useValue: { getEmployees: () => of(people) } },
      ],
    });
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/approvals');

    await TestBed.createComponent(App).whenStable();

    expect(router.url).toBe('/my-leave');
  });
});
