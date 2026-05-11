import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './forgot-password.html'
})
export class ForgotPassword {

  email = '';

  constructor(private router: Router, private route: ActivatedRoute) { }

  ngOnInit() {
    this.email = this.route.snapshot.queryParams['email'] || '';
  }
  async sendOtp() {
    try {
      await api.post('/auth/send-otp', `"${this.email}"`, {
        headers: { 'Content-Type': 'application/json' }
      });

      alert('OTP sent successfully');
      this.router.navigate(['/reset-password'], {
        queryParams: { email: this.email }
      });
    } catch (err: any) {
      console.error('OTP ERROR:', err);
      alert(err?.error || 'Failed to send OTP');
    }
  }
}