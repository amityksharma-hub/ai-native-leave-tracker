import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AgentApiService } from './agent-api.service';

describe('AgentApiService', () => {
  it('posts the conversation for the selected employee', () => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    const http = TestBed.inject(HttpTestingController);

    TestBed.inject(AgentApiService).chat(2, [{ role: 'user', content: 'Hi' }]).subscribe();

    const call = http.expectOne('/api/agent/chat');
    expect(call.request.method).toBe('POST');
    expect(call.request.body).toEqual({ employeeId: 2, messages: [{ role: 'user', content: 'Hi' }] });
    http.verify();
  });
});
