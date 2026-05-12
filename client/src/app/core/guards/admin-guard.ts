import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../../account/account'; // تأكد من مسار הסيرفيس
import { map } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

export const adminGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountService);
  const router = inject(Router);
  const toastr = inject(ToastrService);

  return accountService.currentUser$.pipe(
    map(user => {
      if (!user) {
        router.navigate(['/account/login'], { queryParams: { returnUrl: state.url } });
        return false;
      }

      // فك التشفير عن التوكن
      const tokenPayload = JSON.parse(atob(user.token.split('.')[1]));

      // הـ .NET بيستخدم الاسم الطويل ده للـ Role، فلازم نقرأه بيه
      const roleName = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
      const role = tokenPayload.role || tokenPayload[roleName];

      // فحص هل اليوزر أدمن (سواء הـ role ده String أو Array)
      if (role === 'Admin' || (Array.isArray(role) && role.includes('Admin'))) {
        return true;
      }

      toastr.error('You are not authorized to enter this area', 'Access Denied');
      router.navigateByUrl('/');
      return false;
    })
  );
};
