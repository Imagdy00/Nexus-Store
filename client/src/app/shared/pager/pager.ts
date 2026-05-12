import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaginationModule } from 'ngx-bootstrap/pagination';

@Component({
  selector: 'app-pager',
  standalone: true,
  imports: [CommonModule, PaginationModule],
  templateUrl: './pager.html', // مسمياتك
  styleUrl: './pager.scss'      // مسمياتك
})
export class PagerComponent {
  // استقبال بيانات من الأب (Shop)
  @Input() totalCount?: number;
  @Input() pageSize?: number;

  // إرسال رقم الصفحة الجديد للأب
  @Output() pageChanged = new EventEmitter<number>();

  onPagerChanged(event: any) {
    this.pageChanged.emit(event.page);
  }
}
