import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.scss'
})
export class ContactComponent {

  contactForm = new FormGroup({
    name: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
    subject: new FormControl('', Validators.required),
    message: new FormControl('', [Validators.required, Validators.minLength(10)])
  });

  // بنستخدم Toastr عشان نطلع رسالة شيك
  constructor(private toastr: ToastrService) {}

  onSubmit() {
    if (this.contactForm.valid) {
      // في المشروع الحقيقي هنا بنكلم الـ API، بس هنا بنعمل Mocking
      console.log('Form data:', this.contactForm.value);
      this.toastr.success('Your message has been sent successfully!', 'Thank You');
      this.contactForm.reset(); // تفريغ الفورمة بعد الإرسال
    }
  }
}
