import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../../services/authService';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrls: ['./register.scss']
})
export class RegisterComponent {
  registerForm: FormGroup;
  isLoading: boolean = false;
  errorMessage: string = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: [''], 
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }
//אישור
  onSubmit() {
    this.errorMessage = '';
    
    if (this.registerForm.valid) {
      this.isLoading = true;
      const formValues = this.registerForm.value;

      const registerData = {
        Name: `${formValues.firstName} ${formValues.lastName}`,
        Email: formValues.email,
        Password: formValues.password,
        Phone: formValues.phone || null,
        Role: "User"
      };

      console.log('שולח נתונים לשרת:', registerData);

      this.authService.register(registerData).subscribe({
        next: (res: any) => {
          this.isLoading = false;
          alert('הרישום בוצע בהצלחה!');
          this.router.navigate(['/login']);
        },
        error: (err: any) => {
          this.isLoading = false;
          console.error('שגיאה מלאה מהשרת:', err);
          
          if (err.error && err.error.errors) {
            this.errorMessage = Object.values(err.error.errors).flat().join(', ');
          } else if (typeof err.error === 'string') {
            this.errorMessage = err.error;
          } else {
            this.errorMessage = 'חלה שגיאה (400) - ודא שהנתונים תקינים והאימייל לא קיים כבר.';
          }
        }
      });
    }
  }
}