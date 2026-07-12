import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/authService';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './login.html',
  styleUrls: ['./login.scss']
})
export class LoginComponent {
  loginData = {
    Email: '',
    Password: ''
  };

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}
//פונקצית כניסה
  onLogin() {
    if (!this.loginData.Email || !this.loginData.Password) {
      alert('נא למלא אימייל וסיסמה');
      return;
    }

    const body = {
      email: this.loginData.Email,
      password: this.loginData.Password
    };

this.authService.login(body).subscribe({
  next: (response: any) => {
    console.log('Login successful, response:', response);
    
    this.authService.setSession(
      response.token, 
      response.name, 
      response
    );
    
    alert('התחברת בהצלחה!');
    this.router.navigate(['/gifts']);
  },
  error: (err: any) => {
    console.error('Login error:', err);
    alert('שגיאה בהתחברות: בדקי את המייל והסיסמה');
  }
});

  }
}