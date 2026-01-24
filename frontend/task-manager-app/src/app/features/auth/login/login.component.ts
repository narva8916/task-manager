import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { LoginRequest } from '../../../core/models/auth.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  loginRequest = signal<LoginRequest>({
    email: '',
    password: '',
  });

  isLoading = signal(false);
  errorMessage = signal<string | null>(null);

  async onSubmit(): Promise<void> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      await this.authService.login(this.loginRequest());
      this.router.navigate(['/dashboard']);
    } catch (error: any) {
      const message =
        error?.error?.message || 'Login failed. Please try again.';
      this.errorMessage.set(message);
    } finally {
      this.isLoading.set(false);
    }
  }

  updateEmail(email: string): void {
    this.loginRequest.update((req) => ({ ...req, email }));
  }

  updatePassword(password: string): void {
    this.loginRequest.update((req) => ({ ...req, password }));
  }
}
