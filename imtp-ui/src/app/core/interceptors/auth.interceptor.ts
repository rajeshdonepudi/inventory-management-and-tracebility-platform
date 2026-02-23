import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

// Module-level flag — ensures only the FIRST concurrent 401 triggers a redirect.
// Without this, if 3 API calls fire at the same time and all get 401,
// router.navigate is called 3 times, causing reload loops.
let isHandling401 = false;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const router = inject(Router);
    const authService = inject(AuthService);

    return next(req).pipe(
        catchError((error: HttpErrorResponse) => {
            if (error.status === 401 && !isHandling401) {
                isHandling401 = true;

                // Clear token immediately so auth guard won't re-admit user
                authService.logout();

                const returnUrl = router.url;
                router.navigate(['/login'], {
                    queryParams: returnUrl && returnUrl !== '/login' ? { returnUrl } : {}
                }).finally(() => {
                    // Reset after navigation completes so future sessions work
                    isHandling401 = false;
                });
            }
            return throwError(() => error);
        })
    );
};

