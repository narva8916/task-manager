import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest } from '../../../core/models/auth.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  registerRequest = signal<RegisterRequest>({
    username: '',
    email: '',
    password: '',
    firstName: '',
    lastName: '',
  });

  isLoading = signal(false);
  errorMessage = signal<string | null>(null);

  async onSubmit(): Promise<void> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      await this.authService.register(this.registerRequest());
      this.router.navigate(['/dashboard']);
    } catch (error: any) {
      const message = this.extractErrorMessage(error);
      console.error('Registration error:', error);
      this.errorMessage.set(message);
    } finally {
      this.isLoading.set(false);
    }
  }

  private extractErrorMessage(error: any): string {
    if (error?.error?.errors) {
      const errors = error.error.errors;
      const messages: string[] = [];
      
      for (const field in errors) {
        if (errors.hasOwnProperty(field)) {
          const fieldErrors = errors[field];
          if (Array.isArray(fieldErrors)) {
            messages.push(...fieldErrors);
          }
        }
      }
      
      return messages.join(' ');
    }
    
    if (error?.error?.message) {
      return error.error.message;
    }
    
    return 'Registration failed. Please try again.';
  }

  updateField(field: keyof RegisterRequest, value: string): void {
    this.registerRequest.update((req) => ({ ...req, [field]: value }));
  }
}
