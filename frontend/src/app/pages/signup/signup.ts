import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [FormsModule,RouterModule],
  templateUrl: './signup.html',
})
export class Signup {
  name = '';
  email = '';
  password = '';

  constructor(private router: Router) {}

  async register() {
    try {
      await api.post('/auth/register', {
        name: this.name,
        email: this.email,
        password: this.password
      });

      alert('Account created!');
      this.router.navigate(['/']);
    } catch {
      alert('Signup failed');
    }
  }
}