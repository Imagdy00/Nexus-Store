import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BasketService } from '../../basket/basket';
// مسارك الصحيح 100%
import { AccountService } from '../../account/account';
import { Observable, map } from 'rxjs';

@Component({
  selector: 'app-nav-bar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, CommonModule],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.scss'
})
export class NavBarComponent implements OnInit {

  isAdmin$: Observable<boolean>;

  constructor(public basketService: BasketService, public accountService: AccountService) {
    this.isAdmin$ = this.accountService.currentUser$.pipe(
      map(user => {
        if (!user) return false;

        try {
            const tokenPayload = JSON.parse(atob(user.token.split('.')[1]));
            const roleName = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
            const role = tokenPayload.role || tokenPayload[roleName];
            return role === 'Admin' || (Array.isArray(role) && role.includes('Admin'));
        } catch (e) {
            return false;
        }
      })
    );
  }

  ngOnInit(): void {}

  getCount(items: any[]) {
    return items.reduce((sum, item) => sum + item.quantity, 0);
  }

  getSubtotal(items: any[]) {
    return items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
  }
}
