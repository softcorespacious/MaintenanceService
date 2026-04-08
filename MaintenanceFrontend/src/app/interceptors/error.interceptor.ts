import { HttpInterceptorFn, HttpErrorResponse, HttpRequest, HttpHandlerFn, HttpEvent } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError, Observable } from 'rxjs';
import { MaintenanceStateService } from '../services/maintenance-state.service';

export const errorInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
  const stateService = inject(MaintenanceStateService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = 'An unknown error occurred.';

      if (error.status === 400) {
        if (error.error?.errors) {
          // Extract validation errors from ASP.NET Core ValidationProblem response
          const validationErrors = error.error.errors;
          errorMessage = Object.values(validationErrors).flat().join(' ');
        } else if (error.error?.error) {
          errorMessage = error.error.error;
        } else {
          errorMessage = 'Bad Request. Please check your data.';
        }
      } else if (error.status === 404) {
        errorMessage = 'Record not found.';
      } else if (error.status === 500) {
        errorMessage = 'Server error. Please try again later.';
      } else if (error.status === 403) {
        errorMessage = 'You do not have permission to perform this action.';
      }

      stateService.setError(errorMessage);
      return throwError(() => new Error(errorMessage));
    })
  );
};
