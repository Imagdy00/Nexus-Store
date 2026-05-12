import { Component, ElementRef, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router'; // ضروري للربط
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { Product } from '../shared/models/product';
import { Brand } from '../shared/models/brand';
import { Category } from '../shared/models/category';
import { ShopService } from './shop.service';
import { PagerComponent } from '../shared/pager/pager';
import { BasketService } from '../basket/basket';

@Component({
  selector: 'app-shop',
  standalone: true,
  imports: [CommonModule, PagerComponent, RouterLink], // تأكد من إزالة NgxSkeletonLoaderModule لو شلناها
  templateUrl: './shop.html',
  styleUrl: './shop.scss'
})
export class ShopComponent implements OnInit {
  @ViewChild('search') searchTerm?: ElementRef;

  products: Product[] = [];
  brands: Brand[] = [];
  categories: Category[] = [];

  brandIdSelected = 0;
  catIdSelected = 0;
  sortSelected = 'name';
  pageIndex = 1;
  pageSize = 6;
  totalCount = 0;
  searchString = ''; // تغيير الاسم لفك التعارض مع #search في الـ HTML

  private searchSubject = new Subject<string>();

  constructor(
    private shopService: ShopService,
    private cdr: ChangeDetectorRef,
    private basketService: BasketService,
    private route: ActivatedRoute // حقن للـ Routing
  ) {}

  ngOnInit(): void {
    // استقبال الـ category من الـ Home page لو موجود
    const categoryParam = this.route.snapshot.queryParamMap.get('category');
    if (categoryParam) {
      this.catIdSelected = +categoryParam;
    }

    this.getProducts();
    this.getBrands();
    this.getCategories();

    // البحث اللحظي
    this.searchSubject.pipe(
      debounceTime(500),
      distinctUntilChanged()
    ).subscribe(searchTerm => {
      this.searchString = searchTerm;
      this.pageIndex = 1;
      this.getProducts();
    });
  }

  getProducts() {
    this.shopService.getProducts(this.brandIdSelected, this.catIdSelected, this.sortSelected, this.pageIndex, this.pageSize, this.searchString).subscribe({
      next: response => {
        this.products = response.data;
        this.totalCount = response.count;
        this.pageIndex = response.pageIndex;
        this.pageSize = response.pageSize;
        this.cdr.detectChanges();
      },
      error: error => console.log(error)
    });
  }

  getBrands() { this.shopService.getBrands().subscribe(b => { this.brands = [{id: 0, name: 'All'}, ...b]; this.cdr.detectChanges(); }); }
  getCategories() { this.shopService.getCategories().subscribe(c => { this.categories = [{id: 0, name: 'All'}, ...c]; this.cdr.detectChanges(); }); }

  onBrandSelected(brandId: number) {
    this.brandIdSelected = brandId;
    this.pageIndex = 1;
    this.getProducts();
  }

  onCategorySelected(catId: number) {
    this.catIdSelected = catId;
    this.pageIndex = 1;
    this.getProducts();
  }

  onSortSelected(event: any) {
    this.sortSelected = event.target.value;
    this.getProducts();
  }

  onSearchInput(event: any) {
    this.searchSubject.next(event.target.value);
  }

  onReset() {
    if (this.searchTerm) this.searchTerm.nativeElement.value = '';
    this.searchString = '';
    this.brandIdSelected = 0;
    this.catIdSelected = 0;
    this.sortSelected = 'name';
    this.pageIndex = 1;
    this.getProducts();
  }

  onPageChanged(event: any) {
    if (this.pageIndex !== event) {
        this.pageIndex = event;
        this.getProducts();
    }
  }

  addItemToBasket(product: Product) {
    this.basketService.addItemToBasket(product);
  }
}
