import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Pagination, Product } from '../shared/models/product';
import { Brand } from '../shared/models/brand';
import { Category } from '../shared/models/category';
import { DeliveryMethod } from '../shared/models/deliveryMethod';
import { Order } from '../shared/models/order';

@Injectable({ providedIn: 'root' })
export class ShopService {
  baseUrl = 'https://localhost:7124/api/';

  constructor(private http: HttpClient) { }

  getProducts(brandId?: number, catId?: number, sort?: string, pageIndex?: number, pageSize?: number, search?: string) {
    let params = new HttpParams();
    if (brandId) params = params.append('brandId', brandId.toString());
    if (catId) params = params.append('categoryId', catId.toString());
    if (sort) params = params.append('sort', sort);
    if (pageIndex) params = params.append('pageIndex', pageIndex.toString());
    if (pageSize) params = params.append('pageSize', pageSize.toString());
    if (search) params = params.append('search', search);

    return this.http.get<Pagination<Product[]>>(this.baseUrl + 'products', { params });
  }

  getProduct(id: number) {
    return this.http.get<Product>(this.baseUrl + 'products/' + id);
  }

  getBrands() { return this.http.get<Brand[]>(this.baseUrl + 'products/brands'); }
  getCategories() { return this.http.get<Category[]>(this.baseUrl + 'products/categories'); }
  getDeliveryMethods() { return this.http.get<DeliveryMethod[]>(this.baseUrl + 'orders/deliveryMethods'); }

  getOrdersForUser() {
    return this.http.get<Order[]>(this.baseUrl + 'orders');
  }

  // الميثود الجديدة لجلب تفاصيل أوردر واحد
  getOrderDetailed(id: number) {
    return this.http.get<Order>(this.baseUrl + 'orders/' + id);
  }
}
