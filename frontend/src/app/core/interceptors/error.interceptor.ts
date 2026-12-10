// src/app/core/interceptors/error.interceptor.ts
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { NormalizedApiError, ValidationProblemDetails } from '../models/problem-details.model';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const normalizedError: NormalizedApiError = {
        status: error.status,
        message: 'An unexpected error occurred. Please try again.',
        fieldErrors: {}
      };

      if (error.status === 0) {
        normalizedError.message = 'Unable to connect to the API server. Check if .NET is running.';
      } else if (error.error) {
        const problem = error.error as ValidationProblemDetails;
        normalizedError.message = problem.title || problem.error || normalizedError.message;

        // Normalize .NET PascalCase keys (e.g. "Name") to camelCase ("name")
        if (problem.errors) {
          for (const [key, messages] of Object.entries(problem.errors)) {
            const camelKey = key.charAt(0).toLowerCase() + key.slice(1);
            normalizedError.fieldErrors[camelKey] = messages;
          }
        }
      }

      return throwError(() => normalizedError);
    })
  );
};
