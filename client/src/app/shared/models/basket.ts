export interface BasketItem {
    id: number;
    productName: string;
    price: number;
    quantity: number;
    pictureUrl: string;
    brand: string;
    category: string;
}

export interface Basket {
    id: string;
    items: BasketItem[];
    clientSecret?: string;
    paymentIntentId?: string;
    deliveryMethodId?: number;
    shippingPrice: number; // دي اللي كانت ناقصة
}

export class CustomerBasket implements Basket {
    id = crypto.randomUUID();
    items: BasketItem[] = [];
    shippingPrice = 0; // لازم نديها قيمة ابتدائية هنا
}
