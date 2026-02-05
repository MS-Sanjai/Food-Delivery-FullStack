import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../Service/auth.service';
import { CommonModule } from '@angular/common';
import { NotificationService } from '../../Service/notification.service';

@Component({
  selector: 'app-sign-in-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './sign-in-form.component.html',
  styleUrl: './sign-in-form.component.css'
})
export class SignInFormComponent {

  @Output() onLoginSuccess = new EventEmitter<number>();
  @Output() onSwitch = new EventEmitter<void>();
  @Output() onBack = new EventEmitter<void>();
  loginData = { email: '', password: '' };
  errorMessage: string = '';
  isLoading: boolean = false;

  constructor(private authService: AuthService,private notification:NotificationService ) { }
  switchToSignup() {
    this.onSwitch.emit();
  }

  goBack() {
    this.onBack.emit();
  }

  onLoginSubmit() {
    this.isLoading = true;

    const payload = {
      email: this.loginData.email,
      passwordHash: this.loginData.password 
    };

    this.authService.login(payload).subscribe({
      next: (res) => {
        this.isLoading = false;
        if (res.success) {
          // 3. Show Success Message
          this.notification.show(
            'Welcome Back!', 
            'You have successfully logged in.', 
            'success'
          );
          
          this.onLoginSuccess.emit(res.customerId);
        } else {
          // 4. Show Error Message for wrong credentials
          this.notification.show(
            'Login Failed', 
            res.message || 'Invalid email or password.', 
            'error'
          );
        }
      },
      error: (err) => {
        this.isLoading = false;
        // 5. Show Error Message for server issues
        this.notification.show(
          'System Error', 
          'Unable to connect to the server. Please try again later.', 
          'error'
        );
        console.error('API Error', err);
      }
    });
  }
}
