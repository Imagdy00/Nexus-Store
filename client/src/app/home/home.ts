import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; // ضفنا ChangeDetectorRef
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ShopService } from '../shop/shop.service';
import { Category } from '../shared/models/category';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, CommonModule],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class HomeComponent implements OnInit {
  categories: Category[] = [];

  constructor(
    private shopService: ShopService,
    private cdr: ChangeDetectorRef // حقن المدير هنا عشان نحدث الشاشة بالعافية
  ) {}

  ngOnInit(): void {
    // جلب الفئات لعرضها في الصفحة الرئيسية
    this.shopService.getCategories().subscribe({
      next: response => {
        // بنخزن الكاتيجوريز الحقيقية
        this.categories = response;
        console.log('Categories loaded for home:', this.categories); // عشان نتأكد في الكونسول
        this.cdr.detectChanges(); // السطر السحري لتحديث الشاشة فوراً
      },
      error: error => console.error('Error loading categories:', error)
    });
  }
}
