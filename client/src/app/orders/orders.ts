import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Order } from '../shared/models/order';
import { ShopService } from '../shop/shop.service';
import { RouterLink } from '@angular/router'; // 1. استيراد الأداة دي

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, RouterLink], // 2. لازم تضيف RouterLink هنا
  templateUrl: './orders.html',
  styleUrl: './orders.scss'
})
export class OrdersComponent implements OnInit {
  orders: Order[] = [];

  constructor(private shopService: ShopService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getOrders();
  }

  getOrders() {
    this.shopService.getOrdersForUser().subscribe({
      next: response => {
        this.orders = response;
        this.cdr.detectChanges();
      },
      error: error => console.log(error)
    });
  }
}
