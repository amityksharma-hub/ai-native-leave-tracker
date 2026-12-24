import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { LeaveType } from './api.models';

// Shapes from specs/002-ai-leave-copilot/contracts/agent-api.md
export interface ChatMessage {
  role: 'user' | 'assistant';
  content: string;
}

export interface LeaveDraft {
  type: LeaveType;
  startDate: string;
  endDate: string;
  reason: string | null;
  workingDays: number;
  availableAfter: number | null;
}

export interface ChatReply {
  reply: string;
  draft: LeaveDraft | null;
}

@Injectable({ providedIn: 'root' })
export class AgentApiService {
  private readonly http = inject(HttpClient);

  chat(employeeId: number, messages: ChatMessage[]): Observable<ChatReply> {
    return this.http.post<ChatReply>('/api/agent/chat', { employeeId, messages });
  }
}
