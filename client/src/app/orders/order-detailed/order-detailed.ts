import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Order } from '../../shared/models/order';
import { ShopService } from '../../shop/shop.service';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-order-detailed',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-detailed.html',
  styleUrl: './order-detailed.scss'
})
export class OrderDetailedComponent implements OnInit {
  order?: Order;

  constructor(
    private shopService: ShopService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.shopService.getOrderDetailed(+id).subscribe({
        next: order => {
          this.order = order;
          this.cdr.detectChanges();
        },
        error: error => console.log(error)
      });
    }
  }
}
