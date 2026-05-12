import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BasketService } from '../basket';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { Basket, BasketItem } from '../../shared/models/basket';

@Component({
  selector: 'app-basket-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './basket-details.html',
  styleUrl: './basket-details.scss'
})
export class BasketDetailsComponent implements OnInit {
  basket$?: Observable<Basket | null>;

  constructor(private basketService: BasketService) {}

  ngOnInit(): void {
    this.basket$ = this.basketService.basketSource$;
  }

  incrementQuantity(item: BasketItem) {
    // التعديل هنا: بنستخدم ميثود زيادة الكمية مش إضافة منتج جديد
    this.basketService.incrementItemQuantity(item);
  }

  decrementQuantity(item: BasketItem) {
    this.basketService.removeItemFromBasket(item.id);
  }

  removeBasketItem(item: BasketItem) {
    this.basketService.removeItemFromBasket(item.id, item.quantity);
  }
}
