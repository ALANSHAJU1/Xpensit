import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,RouterModule],
  templateUrl: './login.html',
})
export class Login {
  email = '';
  password = '';

  constructor(private router: Router) {}

  async login() {
    try {
      const res = await api.post('/auth/login', {
        email: this.email,
        password: this.password
      });

      localStorage.setItem('token', res.data.token);
      localStorage.setItem('username', res.data.name);
      this.router.navigate(['/dashboard']);
    } catch {
      alert('Login failed');
    }
  }
}
