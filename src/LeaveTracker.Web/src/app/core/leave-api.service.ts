import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApproveRequest, Balance, CreateLeaveRequest, Employee, LeaveRequest, PendingRequest, RejectRequest } from './api.models';

@Injectable({ providedIn: 'root' })
export class LeaveApiService {
  private readonly http = inject(HttpClient);

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>('/api/employees');
  }

  getBalance(employeeId: number): Observable<Balance> {
    return this.http.get<Balance>(`/api/employees/${employeeId}/balance`);
  }

  getRequests(employeeId: number): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(`/api/employees/${employeeId}/leave-requests`);
  }

  submit(request: CreateLeaveRequest): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>('/api/leave-requests', request);
  }

  getPending(managerId: number): Observable<PendingRequest[]> {
    return this.http.get<PendingRequest[]>(`/api/managers/${managerId}/pending`);
  }

  approve(id: number, body: ApproveRequest): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`/api/leave-requests/${id}/approve`, body);
  }

  reject(id: number, body: RejectRequest): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`/api/leave-requests/${id}/reject`, body);
  }
}
