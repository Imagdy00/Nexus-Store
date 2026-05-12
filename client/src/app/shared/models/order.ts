export interface Order {
id: number;
buyerEmail: string;
orderDate: string;
shipToAddress: any;
deliveryMethod: string;
shippingPrice: number;
orderItems: any[];
subtotal: number;
total: number;
status: string;
}
