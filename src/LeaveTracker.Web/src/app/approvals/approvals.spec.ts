import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { PendingRequest } from '../core/api.models';
import { CurrentUserService } from '../core/current-user.service';
import { LeaveApiService } from '../core/leave-api.service';
import { Approvals } from './approvals';

const row = (over: Partial<PendingRequest>): PendingRequest => ({
  id: 4, employeeId: 4, employeeName: 'Chen', startDate: '2027-01-04', endDate: '2027-01-07',
  type: 'Annual', reason: 'Family trip', workingDays: 4, status: 'Pending', managerComment: null,
  createdAt: '2026-01-01T00:00:00Z', decidedAt: null, remainingBalance: 18, teamMembersOff: 2, ...over,
});

const chen = row({});
const dana = row({ id: 5, employeeName: 'Dana', reason: null, teamMembersOff: 0 });

describe('Approvals', () => {
  const api = { getPending: vi.fn(), approve: vi.fn(), reject: vi.fn() };
  let fixture: ComponentFixture<Approvals>;
  let page: HTMLElement;

  async function open(rows: PendingRequest[]) {
    api.getPending.mockReturnValueOnce(of(rows));
    fixture = TestBed.createComponent(Approvals);
    page = fixture.nativeElement;
    await fixture.whenStable();
  }

  beforeEach(() => {
    vi.resetAllMocks();
    api.getPending.mockReturnValue(of([dana]));
    TestBed.configureTestingModule({ providers: [{ provide: LeaveApiService, useValue: api }] });
    TestBed.inject(CurrentUserService).current.set({ id: 1, name: 'Maria Manager', managerId: null, isManager: true });
  });

  const rows = () => [...page.querySelectorAll('article')];

  async function click(card: Element, label: string) {
    [...card.querySelectorAll('button')].find((b) => b.textContent?.trim() === label)!.click();
    await fixture.whenStable();
  }

  it('shows each pending request with its balance', async () => {
    await open([chen, dana]);

    expect(api.getPending).toHaveBeenCalledWith(1);
    expect(rows().length).toBe(2);
    for (const text of ['Chen', '4 Jan 2027', 'Annual', '4 working days', 'Family trip', 'Balance: 18']) {
      expect(rows()[0].textContent).toContain(text);
    }
  });

  it('warns how many teammates are already off, and only when some are', async () => {
    await open([chen, dana, row({ id: 6, teamMembersOff: 1 })]);

    expect(rows()[0].textContent).toContain('2 team members already off on these dates');
    expect(rows()[1].textContent).not.toContain('already off');
    expect(rows()[2].textContent).toContain('1 team member already off on these dates');
  });

  it('removes a request once approved', async () => {
    api.approve.mockReturnValue(of(chen));
    await open([chen, dana]);

    await click(rows()[0], 'Approve');

    expect(api.approve).toHaveBeenCalledWith(4, { managerId: 1 });
    expect(rows().length).toBe(1);
    expect(rows()[0].textContent).toContain('Dana');
  });

  it('keeps the row and shows why an approval was refused', async () => {
    api.approve.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 409, error: { detail: 'Not enough Annual leave to approve: 3 days remaining.' },
    })));
    await open([chen, dana]);

    await click(rows()[0], 'Approve');

    expect(rows().length).toBe(2);
    expect(rows()[0].querySelector('[role="alert"]')!.textContent).toContain('3 days remaining');
    expect(rows()[1].querySelector('[role="alert"]')).toBeNull();
  });

  it('sends the rejection comment and shows a refusal', async () => {
    api.reject.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 400, error: { errors: { comment: ['A comment is required to reject a request.'] } },
    })));
    await open([chen]);
    rows()[0].querySelector('textarea')!.value = 'Release week';

    await click(rows()[0], 'Reject');

    expect(api.reject).toHaveBeenCalledWith(4, { managerId: 1, comment: 'Release week' });
    expect(rows()[0].textContent).toContain('A comment is required');
  });

  it('says when there is nothing to decide', async () => {
    await open([]);

    expect(page.textContent).toContain('No pending requests.');
  });
});
