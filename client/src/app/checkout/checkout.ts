import { Component, OnInit, ChangeDetectorRef, AfterViewInit, ViewChild, ElementRef, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AccountService } from '../account/account';
import { ShopService } from '../shop/shop.service';
import { BasketService } from '../basket/basket';
import { PaymentService } from './payment';
import { Address } from '../shared/models/user';
import { DeliveryMethod } from '../shared/models/deliveryMethod';
import { OrderSummaryComponent } from '../shared/order-summary/order-summary';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { loadStripe, Stripe, StripeCardElement } from '@stripe/stripe-js';
import { lastValueFrom } from 'rxjs';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, OrderSummaryComponent],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss'
})
export class CheckoutComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('cardElement') cardElementRef?: ElementRef;

  stripe: Stripe | null = null;
  card?: StripeCardElement;
  cardErrors: any;
  loading = false;

  deliveryMethods: DeliveryMethod[] = [];
  baseUrl = 'https://localhost:7124/api/';

  checkoutForm = new FormGroup({
    addressForm: new FormGroup({
      firstName: new FormControl('', Validators.required),
      lastName: new FormControl('', Validators.required),
      street: new FormControl('', Validators.required),
      city: new FormControl('', Validators.required),
      state: new FormControl('', Validators.required),
      zipCode: new FormControl('', Validators.required),
    }),
    deliveryForm: new FormGroup({
      deliveryMethod: new FormControl('', Validators.required)
    })
  });

  constructor(
    private accountService: AccountService,
    private shopService: ShopService,
    public basketService: BasketService,
    private paymentService: PaymentService,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private http: HttpClient
  ) {}

  ngOnInit(): void {
    this.getAddressFormValues();
    this.getDeliveryMethods();

    this.paymentService.createOrUpdatePaymentIntent()?.subscribe({
      next: () => console.log('Payment Intent initialized.'),
      error: err => console.log(err)
    });
  }

  async ngAfterViewInit() {
    this.stripe = await loadStripe('pk_test_51RMU8YCclcLK0gaP2xTZSk5BgT2YwH525s9Lz3bt5cC7jOCyXV5mfj69hPY4AatvJvHBrdduOQis3ZGIP9ceAqqX00uHdBGU1B');

    if (this.stripe && this.cardElementRef) {
      const elements = this.stripe.elements();
      this.card = elements.create('card');
      this.card.mount(this.cardElementRef.nativeElement);

      this.card.on('change', event => {
        if (event.error) {
          this.cardErrors = event.error.message;
        } else {
          this.cardErrors = null;
        }
        this.cdr.detectChanges();
      });
    }
  }

  ngOnDestroy(): void {
    this.card?.destroy();
  }

  getAddressFormValues() {
    this.accountService.getUserAddress().subscribe({
      next: (address: Address) => {
        if (address) {
          this.checkoutForm.get('addressForm')?.patchValue(address);
          this.cdr.detectChanges();
        }
      }
    });
  }

  getDeliveryMethods() {
    this.shopService.getDeliveryMethods().subscribe({
      next: (dm: DeliveryMethod[]) => {
        this.deliveryMethods = dm;
        this.cdr.detectChanges();
      }
    });
  }

  setShippingPrice(deliveryMethod: DeliveryMethod) {
    this.basketService.setShippingPrice(deliveryMethod);

    this.paymentService.createOrUpdatePaymentIntent()?.subscribe({
      next: () => console.log('Payment Intent updated with new shipping price.'),
      error: err => console.log(err)
    });
  }

  async submitOrder() {
    this.loading = true;
    const basket = this.basketService.getCurrentBasketValue();

    if (!basket || !basket.clientSecret) {
      this.cardErrors = 'Payment verification missing. Please refresh the page.';
      this.loading = false;
      return;
    }

    try {
      const orderToCreate = {
        basketId: basket.id,
        deliveryMethodId: +this.checkoutForm.get('deliveryForm.deliveryMethod')?.value!,
        shipToAddress: this.checkoutForm.get('addressForm')?.value
      };

      // 1. الدفع
      const paymentResult = await this.stripe?.confirmCardPayment(basket.clientSecret, {
        payment_method: {
          card: this.card!,
          billing_details: {
            name: this.checkoutForm.get('addressForm.firstName')?.value + ' ' + this.checkoutForm.get('addressForm.lastName')?.value
          }
        }
      });

      if (paymentResult?.error) {
        this.cardErrors = paymentResult.error.message;
        this.loading = false;
        this.cdr.detectChanges();
      } else {
        if (paymentResult?.paymentIntent?.status === 'succeeded') {
          console.log('Payment Succeeded in Stripe!');

          // 2. إنشاء الطلب (Pending)
          const createdOrder: any = await lastValueFrom(this.http.post(this.baseUrl + 'orders', orderToCreate));

          // 3. تحديث الطلب لـ (Payment Received) باستخدام הـ ID اللي رجع
          await lastValueFrom(this.http.put(this.baseUrl + 'orders/' + createdOrder.id + '/pay', {}));

          // 4. إنهاء العملية
          this.basketService.deleteBasket(basket);
          this.router.navigateByUrl('/checkout/success');
        }
      }
    } catch (error) {
      console.log(error);
      this.loading = false;
      this.cdr.detectChanges();
    }
  }
}
