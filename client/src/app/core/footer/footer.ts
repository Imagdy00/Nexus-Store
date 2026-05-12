import { Component } from '@angular/core';
import { RouterLink } from '@angular/router'; // ضيفها عشان روابط الفوتر تشتغل

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink], // ضيفها هنا
  templateUrl: './footer.html', // أو footer.html حسب اسم الملف عندك
  styleUrl: './footer.scss' // أو footer.scss
})
export class FooterComponent { }
