import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { NavigationExtras, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const toastr = inject(ToastrService);

  return next(req).pipe(
    catchError(error => {
      if (error) {
        if (error.status === 400) {
          if (error.error.errors) {
            throw error.error;
          } else {
            toastr.error(error.error.message || 'Bad Request', error.status.toString());
          }
        }

        if (error.status === 401) {
          // التعديل هنا: منع الـ Toastr لو الطلب جاي من شاشة اللوجن
          if (!req.url.includes('account/login')) {
            const errorMessage = error.error?.message || 'Unauthorized: Access Denied';
            toastr.error(errorMessage, error.status.toString());
          }
        }

        if (error.status === 404) {
          toastr.error('Resource not found', '404');
          router.navigateByUrl('/not-found');
        }

        if (error.status === 500) {
          toastr.error('Internal Server Error! Check console for details.', '500');
          const navigationExtras: NavigationExtras = { state: { error: error.error } };
          router.navigateByUrl('/server-error', navigationExtras);
        }
      }
      return throwError(() => error); // بنرمي הـ Error الأصلي عشان صفحة اللوجن تحس بيه
    })
  );
};
