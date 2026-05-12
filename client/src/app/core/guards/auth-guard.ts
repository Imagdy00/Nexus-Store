import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../../account/account';
import { map } from 'rxjs';

export const authGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const router = inject(Router);

  return accountService.currentUser$.pipe(
    map(auth => {
      if (auth) return true; // لو مسجل دخول عدي يا باشا

      // لو مش مسجل، ابعته لصفحة اللوجن وقوله كنت رايح فين (returnUrl)
      router.navigate(['/account/login'], {queryParams: {returnUrl: state.url}});
      return false;
    })
  );
};
