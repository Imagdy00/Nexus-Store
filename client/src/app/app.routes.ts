import { Routes } from '@angular/router';
import { HomeComponent } from './home/home';
import { ShopComponent } from './shop/shop';
import { ProductDetailsComponent } from './shop/product-details/product-details';
import { BasketDetailsComponent } from './basket/basket-details/basket-details';
import { LoginComponent } from './account/login/login';
import { RegisterComponent } from './account/register/register';
import { CheckoutComponent } from './checkout/checkout';
import { CheckoutSuccessComponent } from './checkout/checkout-success/checkout-success';
import { authGuard } from './core/guards/auth-guard';
import { OrdersComponent } from './orders/orders';
import { OrderDetailedComponent } from './orders/order-detailed/order-detailed';
import { ContactComponent } from './contact/contact';
import { AdminComponent } from './admin/admin';

// التعديل الجوهري: اسم الملف هنا admin-guard
import { adminGuard } from './core/guards/admin-guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'shop', component: ShopComponent },
  { path: 'shop/:id', component: ProductDetailsComponent },
  { path: 'basket', component: BasketDetailsComponent },
  { path: 'account/login', component: LoginComponent },
  { path: 'account/register', component: RegisterComponent },
  { path: 'contact', component: ContactComponent },

  { path: 'checkout', component: CheckoutComponent, canActivate: [authGuard] },
  { path: 'checkout/success', component: CheckoutSuccessComponent, canActivate: [authGuard] },

  { path: 'orders', component: OrdersComponent, canActivate: [authGuard] },
  { path: 'orders/:id', component: OrderDetailedComponent, canActivate: [authGuard] },

  // مسار الأدمن محمي بـ adminGuard
  { path: 'admin', component: AdminComponent, canActivate: [adminGuard] },

  { path: '**', redirectTo: '', pathMatch: 'full' },
];
