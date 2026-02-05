import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../Service/auth.service';
import { NotificationService } from '../../Service/notification.service'; // 1. Import Service

@Component({
  selector: 'app-sign-up-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './sign-up-form.component.html',
  styleUrl: './sign-up-form.component.css'
})
export class SignUpFormComponent {

  @Output() onSwitch = new EventEmitter<void>();
  @Output() onBack = new EventEmitter<void>();
  @Output() onRegisterSuccess = new EventEmitter<number>();

  signupData = { fullName: '', email: '', phone: '', password: '' };
  isLoading: boolean = false;

  // 2. Inject the NotificationService
  constructor(
    private authService: AuthService,
    private notification: NotificationService 
  ) { }

  onRegisterSubmit() {
    this.isLoading = true;

    const payload = {
      fullName: this.signupData.fullName,
      email: this.signupData.email,
      phone: this.signupData.phone,
      passwordHash: this.signupData.password
    };

    this.authService.register(payload).subscribe({
      next: (res) => {
        this.isLoading = false;
        if (res.success) {
          // 3. Show Success Modal
          this.notification.show(
            'Account Created!', 
            'Welcome to our platform. You can now log in.', 
            'success'
          );
          
          this.onRegisterSuccess.emit(res.customerId);
          this.onSwitch.emit(); 
        } else {
          // 4. Show Error Modal for validation issues
          this.notification.show(
            'Registration Failed', 
            res.message || 'Please check your details.', 
            'error'
          );
        }
      },
      error: (err) => {
        this.isLoading = false;
        // 5. Show Error Modal for server/network errors
        this.notification.show(
          'Error', 
          'The email might already be in use or the server is down.', 
          'error'
        );
        console.error(err);
      }
    });
  }

  switchToSignin() { this.onSwitch.emit(); }
  goBack() { this.onBack.emit(); }
}