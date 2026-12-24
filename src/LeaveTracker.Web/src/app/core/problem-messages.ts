import { HttpErrorResponse } from '@angular/common/http';

/** The messages to show for a failed API call (ProblemDetails). */
export function problemMessages(error: unknown): string[] {
  if (error instanceof HttpErrorResponse) {
    const fields = Object.values<string[]>(error.error?.errors ?? {}).flat();
    if (fields.length) return fields;
    if (error.error?.detail) return [error.error.detail];
  }
  return ['Something went wrong. Please try again.'];
}
