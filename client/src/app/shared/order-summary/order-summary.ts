import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BasketService } from '../../basket/basket';
import { Observable } from 'rxjs';
import { Basket, BasketItem } from '../models/basket';

@Component({
  selector: 'app-order-summary',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-summary.html'
})
export class OrderSummaryComponent implements OnInit {
  basket$?: Observable<Basket | null>;

  constructor(private basketService: BasketService) {}

  ngOnInit(): void {
    this.basket$ = this.basketService.basketSource$;
  }

  calculateSubtotal(items: BasketItem[]) {
    return items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
  }
}
