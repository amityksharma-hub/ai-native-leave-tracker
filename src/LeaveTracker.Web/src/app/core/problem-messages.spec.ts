import { HttpErrorResponse } from '@angular/common/http';
import { problemMessages } from './problem-messages';

describe('problemMessages', () => {
  it('lists every validation message', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { endDate: ['End is wrong.'], startDate: ['Start is wrong.'] } },
    });

    expect(problemMessages(error)).toEqual(['End is wrong.', 'Start is wrong.']);
  });

  it('uses the detail when there are no field errors', () => {
    const error = new HttpErrorResponse({ status: 409, error: { detail: 'Already decided.' } });

    expect(problemMessages(error)).toEqual(['Already decided.']);
  });

  it('falls back to a friendly message', () => {
    const fallback = ['Something went wrong. Please try again.'];

    expect(problemMessages(new HttpErrorResponse({ status: 0 }))).toEqual(fallback);
    expect(problemMessages(new Error('boom'))).toEqual(fallback);
  });
});
