import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reset-password.html',
  styleUrls: ['./reset-password.scss']
})
export class ResetPassword {

  email = '';
  otp = '';
  newPassword = '';

  constructor(private router: Router) {}

  async resetPassword() {

    if (!this.email || !this.otp || !this.newPassword) {
      alert("All fields required");
      return;
    }

    try {
      // ✅ Step 1: Verify OTP
      await api.post('/auth/verify-otp', {
        email: this.email,
        code: this.otp
      });

      // ✅ Step 2: Reset password
      await api.post('/auth/reset-password', {
        email: this.email,
        newPassword: this.newPassword
      });

      alert("Password updated successfully");

      this.router.navigate(['/']);

    } catch (err) {
      console.error(err);
      alert("Invalid OTP or reset failed");
    }
  }
}