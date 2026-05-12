import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AccountService } from '../../account/account';
import { take } from 'rxjs';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const accountService = inject(AccountService);

  // بناخد نسخة من اليوزر الحالي (لو موجود)
  accountService.currentUser$.pipe(take(1)).subscribe({
    next: user => {
      if (user) {
        // بنعمل Clone للطلب وبنضيف عليه التوكن
        req = req.clone({
          setHeaders: {
            Authorization: `Bearer ${user.token}`
          }
        });
      }
    }
  });

  return next(req);
};
