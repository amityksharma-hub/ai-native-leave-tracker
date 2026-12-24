import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { LeaveApiService } from './leave-api.service';

describe('LeaveApiService', () => {
  let api: LeaveApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    api = TestBed.inject(LeaveApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const submit = { employeeId: 2, startDate: '2027-03-01', endDate: '2027-03-02', type: 'Annual' as const, reason: null };

  const cases: [string, () => { subscribe(): unknown }, string, string, unknown][] = [
    ['employees', () => api.getEmployees(), 'GET', '/api/employees', null],
    ['balance', () => api.getBalance(2), 'GET', '/api/employees/2/balance', null],
    ['requests', () => api.getRequests(2), 'GET', '/api/employees/2/leave-requests', null],
    ['submit', () => api.submit(submit), 'POST', '/api/leave-requests', submit],
    ['pending', () => api.getPending(1), 'GET', '/api/managers/1/pending', null],
    ['approve', () => api.approve(4, { managerId: 1 }), 'POST', '/api/leave-requests/4/approve', { managerId: 1 }],
    ['reject', () => api.reject(4, { managerId: 1, comment: 'No' }), 'POST', '/api/leave-requests/4/reject', { managerId: 1, comment: 'No' }],
  ];

  it.each(cases)('calls the %s endpoint', (_name, call, method, url, body) => {
    call().subscribe();

    const request = http.expectOne(url);
    expect(request.request.method).toBe(method);
    expect(request.request.body).toEqual(body);
    request.flush(null);
  });
});
