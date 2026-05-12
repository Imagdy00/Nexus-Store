import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Basket } from '../shared/models/basket';
import { map } from 'rxjs';
import { BasketService } from '../basket/basket';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  baseUrl = 'https://localhost:7124/api/';

  constructor(private http: HttpClient, private basketService: BasketService) { }

  createOrUpdatePaymentIntent() {
    const basket = this.basketService.getCurrentBasketValue();
    if (!basket) return;

    return this.http.post<Basket>(this.baseUrl + 'payments/' + basket.id, {}).pipe(
      map(basket => {
        // بنسيف السلة الجديدة اللي فيها الكلاينت سيكريت
        this.basketService.setBasketLocally(basket);
      })
    );
  }
}
