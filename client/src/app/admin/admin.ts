import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ShopService } from '../shop/shop.service';
import { AdminService } from './admin-service';
import { Product } from '../shared/models/product';
import { Brand } from '../shared/models/brand';
import { Category } from '../shared/models/category';
import { Order } from '../shared/models/order';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin.html',
  styleUrl: './admin.scss'
})
export class AdminComponent implements OnInit {
  activeTab = 'products';
  products: Product[] = [];
  brands: Brand[] = [];
  categories: Category[] = [];
  orders: Order[] = [];
  isAddMode = false;
  previewImage: any;
  editingProductId: number | null = null;
  productToDeleteId: number | null = null;

  productForm = new FormGroup({
    name: new FormControl('', Validators.required),
    description: new FormControl('', Validators.required),
    price: new FormControl<number | string>(0, [Validators.required, Validators.min(0.1)]),
    brandId: new FormControl(0, Validators.required),
    categoryId: new FormControl(0, Validators.required),
    picture: new FormControl<File | null>(null)
  });

  constructor(
    private shopService: ShopService,
    private adminService: AdminService,
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.getProducts();
    this.getBrands();
    this.getCategories();
    this.getAllOrders();
  }

  // ميثودز الـ trackBy لمنع إيرور الـ NG0100
  trackByProductId(index: number, product: Product) { return product.id; }
  trackByOrderId(index: number, order: Order) { return order.id; }

  getProducts() {
    this.shopService.getProducts().subscribe(res => {
        this.products = res.data;
        this.cdr.detectChanges();
    });
  }

  getBrands() { this.shopService.getBrands().subscribe(b => this.brands = b); }
  getCategories() { this.shopService.getCategories().subscribe(c => this.categories = c); }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.productForm.patchValue({ picture: file });
      const reader = new FileReader();
      reader.onload = () => { this.previewImage = reader.result; this.cdr.detectChanges(); };
      reader.readAsDataURL(file);
    }
  }

  openEditForm(product: Product) {
    this.isAddMode = true;
    this.editingProductId = product.id;
    this.previewImage = product.pictureUrl;
    this.productForm.get('picture')?.clearValidators();
    this.productForm.get('picture')?.updateValueAndValidity();
    this.productForm.patchValue({
      name: product.name,
      description: product.description,
      price: product.price,
      brandId: this.brands.find(b => b.name === product.brandName)?.id || 0,
      categoryId: this.categories.find(c => c.name === product.categoryName)?.id || 0
    });
    this.cdr.detectChanges();
  }

  onSubmit() {
    const formValues = this.productForm.value;
    const formData = new FormData();
    formData.append('name', formValues.name || '');
    formData.append('description', formValues.description || '');
    const rawPrice = formValues.price;
    let safePrice = typeof rawPrice === 'string' ? parseFloat(rawPrice) || 0 : rawPrice || 0;
    formData.append('price', safePrice.toFixed(2).toString());
    formData.append('brandId', (formValues.brandId || 0).toString());
    formData.append('categoryId', (formValues.categoryId || 0).toString());

    if (formValues.picture && formValues.picture instanceof File) {
      formData.append('picture', formValues.picture, formValues.picture.name);
    }

    if (this.editingProductId) {
      this.adminService.updateProduct(this.editingProductId, formData).subscribe({
        next: () => {
          this.getProducts();
          this.toggleAddMode();
          this.toastr.success('Product updated!');
        },
        error: () => this.toastr.error('Update failed.')
      });
    } else {
      this.adminService.createProduct(formData).subscribe({
        next: (product) => {
          this.products.push(product);
          this.toggleAddMode();
          this.cdr.detectChanges();
          this.toastr.success('Product added!');
        },
        error: () => this.toastr.error('Create failed.')
      });
    }
  }

  prepareDelete(id: number) { this.productToDeleteId = id; }

  confirmDelete() {
    if (this.productToDeleteId) {
      this.adminService.deleteProduct(this.productToDeleteId).subscribe({
        next: () => {
          this.products = this.products.filter(p => p.id !== this.productToDeleteId);
          this.toastr.warning('Deleted.');
          this.productToDeleteId = null;
          this.cdr.detectChanges();
        },
        error: () => this.toastr.error('Delete failed.')
      });
    }
  }

  toggleAddMode() {
    this.isAddMode = !this.isAddMode;
    if (!this.isAddMode) {
      this.productForm.reset();
      this.previewImage = null;
      this.editingProductId = null;
      this.productForm.get('picture')?.setValidators([Validators.required]);
      this.productForm.get('picture')?.updateValueAndValidity();
    }
  }

  getAllOrders() { this.adminService.getAllOrders().subscribe(o => { this.orders = o; this.cdr.detectChanges(); }); }

  shipOrder(id: number) {
    this.adminService.shipOrder(id).subscribe({
      next: () => {
        this.getAllOrders();
        this.toastr.success(`Order #${id} shipped!`);
      }
    });
  }
}
