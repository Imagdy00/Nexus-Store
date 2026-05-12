import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { Basket, BasketItem, CustomerBasket } from '../shared/models/basket';
import { Product } from '../shared/models/product';
import { DeliveryMethod } from '../shared/models/deliveryMethod'; // استيراد موديل الشحن

@Injectable({ providedIn: 'root' })
export class BasketService {
  baseUrl = 'https://localhost:7124/api/';

  private basketSource = new BehaviorSubject<Basket | null>(null);
  basketSource$ = this.basketSource.asObservable();

  constructor(private http: HttpClient) { }

  // ميثود تحديث سعر الشحن (تستخدم في الـ Checkout)
  setShippingPrice(deliveryMethod: DeliveryMethod) {
    const basket = this.basketSource.value;
    if (basket) {
      basket.shippingPrice = deliveryMethod.price;
      basket.deliveryMethodId = deliveryMethod.id;
      this.setBasket(basket); // حفظ التحديث في الـ Redis
    }
  }

  addItemToBasket(item: Product | BasketItem, quantity = 1) {
    if (this.isProduct(item)) item = this.mapProductItemToBasketItem(item);
    const basket = this.basketSource.value ?? this.createBasket();
    basket.items = this.addOrUpdateItem(basket.items, item, quantity);
    this.setBasket(basket);
  }

  incrementItemQuantity(item: BasketItem) {
    const basket = this.basketSource.value;
    if (basket) {
      const foundItemIndex = basket.items.findIndex(x => x.id === item.id);
      basket.items[foundItemIndex].quantity++;
      this.setBasket(basket);
    }
  }

  removeItemFromBasket(id: number, quantity = 1) {
    const basket = this.basketSource.value;
    if (!basket) return;
    const item = basket.items.find(x => x.id === id);
    if (item) {
      item.quantity -= quantity;
      if (item.quantity <= 0) {
        basket.items = basket.items.filter(x => x.id !== id);
      }
      if (basket.items.length > 0) this.setBasket(basket);
      else this.deleteBasket(basket);
    }
  }

  deleteBasket(basket: Basket) {
    return this.http.delete(this.baseUrl + 'basket?id=' + basket.id).subscribe({
      next: () => {
        this.basketSource.next(null);
        localStorage.removeItem('basket_id');
      }
    });
  }

  private setBasket(basket: Basket) {
    this.http.post<Basket>(this.baseUrl + 'basket', basket).subscribe({
      next: response => this.basketSource.next(response),
      error: error => console.log(error)
    });
  }

  private createBasket(): Basket {
    const basket = new CustomerBasket();
    localStorage.setItem('basket_id', basket.id);
    return basket;
  }

  private addOrUpdateItem(items: BasketItem[], itemToAdd: BasketItem, quantity: number): BasketItem[] {
    const item = items.find(x => x.id === itemToAdd.id);
    if (item) item.quantity += quantity;
    else {
      itemToAdd.quantity = quantity;
      items.push(itemToAdd);
    }
    return items;
  }

  private mapProductItemToBasketItem(item: Product): BasketItem {
    return {
      id: item.id,
      productName: item.name,
      price: item.price,
      quantity: 0,
      pictureUrl: item.pictureUrl,
      brand: item.brandName,
      category: item.categoryName
    };
  }

  private isProduct(item: Product | BasketItem): item is Product {
    return (item as Product).brandName !== undefined;
  }

  // ضيف الميثود دي جوه BasketService
getCurrentBasketValue() {
  return this.basketSource.value;
}

// ضيف دي جوه BasketService
  setBasketLocally(basket: Basket) {
    this.basketSource.next(basket);
  }

}
