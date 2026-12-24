import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { of, throwError } from 'rxjs';
import { AgentApiService } from '../core/agent-api.service';
import { LeaveRequest } from '../core/api.models';
import { CurrentUserService } from '../core/current-user.service';
import { LeaveApiService } from '../core/leave-api.service';
import { Copilot } from './copilot/copilot';
import { MyLeave } from './my-leave';

const request = (over: Partial<LeaveRequest>): LeaveRequest => ({
  id: 1, employeeId: 2, employeeName: 'Alice', startDate: '2027-03-01', endDate: '2027-03-02',
  type: 'Annual', reason: null, workingDays: 2, status: 'Pending', managerComment: null,
  createdAt: '2026-01-01T00:00:00Z', decidedAt: null, ...over,
});

describe('MyLeave', () => {
  const api = { getBalance: vi.fn(), getRequests: vi.fn(), submit: vi.fn() };
  let fixture: ComponentFixture<MyLeave>;
  let page: HTMLElement;

  beforeEach(async () => {
    vi.resetAllMocks();
    api.getBalance.mockReturnValue(of({ employeeId: 2, year: 2026, allowance: 18, approvedDays: 5, remaining: 13 }));
    api.getRequests.mockReturnValue(of([
      request({ id: 2, status: 'Pending' }),
      request({ id: 1, status: 'Rejected', managerComment: 'Release week' }),
    ]));
    TestBed.configureTestingModule({ providers: [{ provide: LeaveApiService, useValue: api }, { provide: AgentApiService, useValue: {} }] });
    TestBed.inject(CurrentUserService).current.set({ id: 2, name: 'Alice', managerId: 1, isManager: false });
    fixture = TestBed.createComponent(MyLeave);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  function fill(name: string, value: string) {
    const field = page.querySelector<HTMLInputElement>(`[formControlName="${name}"]`)!;
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  async function submitForm() {
    fill('startDate', '2027-04-05');
    fill('endDate', '2027-04-06');
    page.querySelector('[formControlName="startDate"]')!.closest('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  }

  it('shows the remaining balance', () => {
    expect(page.textContent).toContain('Remaining Annual balance: 13');
  });

  it('lists requests in the order received with status and comment', () => {
    const rows = page.querySelectorAll('tbody tr');

    expect(rows.length).toBe(2);
    expect(rows[0].textContent).toContain('Pending');
    expect(rows[1].textContent).toContain('Release week');
  });

  it('shows every refusal message and keeps what was typed', async () => {
    api.submit.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 400, error: { errors: { dates: ['Overlaps.'], type: ['Not enough.'] } },
    })));

    await submitForm();

    const alert = page.querySelector('[role="alert"]')!.textContent;
    expect(alert).toContain('Overlaps.');
    expect(alert).toContain('Not enough.');
    expect(page.querySelector<HTMLInputElement>('[formControlName="startDate"]')!.value).toBe('2027-04-05');
  });

  it('clears the form and reloads after a successful submit', async () => {
    api.submit.mockReturnValue(of(request({ id: 3 })));

    await submitForm();

    expect(api.submit).toHaveBeenCalledWith({
      employeeId: 2, startDate: '2027-04-05', endDate: '2027-04-06', type: 'Annual', reason: null,
    });
    expect(api.getBalance).toHaveBeenCalledTimes(2);
    expect(api.getRequests).toHaveBeenCalledTimes(2);
    expect(page.querySelector<HTMLInputElement>('[formControlName="startDate"]')!.value).toBe('');
  });

  it('reloads when the Copilot has sent a request', async () => {
    fixture.debugElement.query(By.directive(Copilot)).componentInstance.submitted.emit();
    await fixture.whenStable();

    expect(api.getBalance).toHaveBeenCalledTimes(2);
    expect(api.getRequests).toHaveBeenCalledTimes(2);
  });
});
