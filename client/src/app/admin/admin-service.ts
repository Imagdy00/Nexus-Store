import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Product } from '../shared/models/product';
import { Order } from '../shared/models/order';

@Injectable({ providedIn: 'root' })
export class AdminService {
  baseUrl = 'https://localhost:7124/api/';

  constructor(private http: HttpClient) { }

  createProduct(productForm: FormData) {
    return this.http.post<Product>(this.baseUrl + 'admin/products', productForm);
  }

  updateProduct(id: number, productForm: FormData) {
    return this.http.put<Product>(this.baseUrl + 'admin/products/' + id, productForm);
  }

  deleteProduct(id: number) {
    return this.http.delete(this.baseUrl + 'admin/products/' + id);
  }

  getAllOrders() {
    return this.http.get<Order[]>(this.baseUrl + 'admin/orders');
  }

  shipOrder(id: number) {
    return this.http.put<Order>(this.baseUrl + 'admin/orders/' + id + '/ship', {});
  }
}
