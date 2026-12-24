import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Subject, of, throwError } from 'rxjs';
import { AgentApiService, ChatReply, LeaveDraft } from '../../core/agent-api.service';
import { LeaveApiService } from '../../core/leave-api.service';
import { Copilot } from './copilot';

const draft: LeaveDraft = {
  type: 'Annual', startDate: '2027-01-01', endDate: '2027-01-01', reason: null, workingDays: 1, availableAfter: 17,
};

describe('Copilot', () => {
  const agent = { chat: vi.fn() };
  const api = { submit: vi.fn() };
  let fixture: ComponentFixture<Copilot>;
  let page: HTMLElement;
  let submitted: number;

  beforeEach(async () => {
    vi.resetAllMocks();
    agent.chat.mockReturnValue(of({ reply: 'Please check the **draft**.', draft }));
    api.submit.mockReturnValue(of({}));
    TestBed.configureTestingModule({
      providers: [{ provide: AgentApiService, useValue: agent }, { provide: LeaveApiService, useValue: api }],
    });
    fixture = TestBed.createComponent(Copilot);
    fixture.componentRef.setInput('employeeId', 2);
    submitted = 0;
    fixture.componentInstance.submitted.subscribe(() => submitted++);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  async function send(text: string) {
    const box = page.querySelector('textarea')!;
    box.value = text;
    box.dispatchEvent(new Event('input'));
    page.querySelector('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  }

  async function press(label: string) {
    [...page.querySelectorAll('button')].find((b) => b.textContent!.trim() === label)!.click();
    await fixture.whenStable();
  }

  const card = () => page.querySelector('.draft');

  it('shows the reply and the draft without submitting anything', async () => {
    await send('next Friday off');

    expect(agent.chat).toHaveBeenCalledWith(2, [{ role: 'user', content: 'next Friday off' }]);
    expect(page.querySelector('strong')!.textContent).toBe('draft');
    expect(card()!.textContent).toContain('Friday 1 January 2027');
    expect(card()!.textContent).toContain('17');
    expect(api.submit).not.toHaveBeenCalled();
  });

  it('does not submit when the employee types yes', async () => {
    await send('next Friday off');
    agent.chat.mockReturnValue(of({ reply: 'Press Confirm.', draft: null }));

    await send('yes, submit it');

    expect(api.submit).not.toHaveBeenCalled();
  });

  it('submits the draft once when Confirm is pressed', async () => {
    await send('next Friday off');

    await press('Confirm');

    expect(api.submit).toHaveBeenCalledExactlyOnceWith({
      employeeId: 2, type: 'Annual', startDate: '2027-01-01', endDate: '2027-01-01', reason: null,
    });
    expect(submitted).toBe(1);
    expect(card()).toBeNull();
    expect(page.textContent).toContain('Request sent');
  });

  it('saves nothing when Cancel is pressed', async () => {
    await send('next Friday off');

    await press('Cancel');

    expect(api.submit).not.toHaveBeenCalled();
    expect(card()).toBeNull();
  });

  it('shows why a confirmed draft was refused and removes it', async () => {
    api.submit.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 400, error: { errors: { dates: ['Overlaps.'] } },
    })));
    await send('next Friday off');

    await press('Confirm');

    expect(page.querySelector('[role="alert"]')!.textContent).toContain('Overlaps.');
    expect(card()).toBeNull();
    expect(submitted).toBe(0);
  });

  it('shows the message when the Copilot is unavailable', async () => {
    agent.chat.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 503, error: { detail: 'The Copilot is not set up. You can still use the form.' },
    })));

    await send('hi');

    expect(page.querySelector('[role="alert"]')!.textContent).toContain('not set up');
  });

  it('shows that a reply is being prepared', async () => {
    const reply = new Subject<ChatReply>();
    agent.chat.mockReturnValue(reply);

    await send('hi');

    expect(page.querySelector('[role="status"]')!.textContent).toContain('replying');
  });

  it('clears the conversation and ignores a late reply when the person changes', async () => {
    const late = new Subject<ChatReply>();
    agent.chat.mockReturnValue(late);
    await send('my secret plans');

    fixture.componentRef.setInput('employeeId', 3);
    await fixture.whenStable();
    late.next({ reply: 'For Alice only', draft });
    await fixture.whenStable();

    expect(page.textContent).not.toContain('secret plans');
    expect(page.textContent).not.toContain('For Alice only');
    expect(card()).toBeNull();
  });
});
