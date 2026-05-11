import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './change-password.html',
  styleUrls: ['./change-password.scss']
})
export class ChangePassword {

  oldPassword = '';
  newPassword = '';

  async changePassword() {

    if (!this.oldPassword || !this.newPassword) {
      alert("All fields required");
      return;
    }

    try {
      await api.post('/auth/change-password', {
        oldPassword: this.oldPassword,
        newPassword: this.newPassword
      });

      alert("Password changed successfully");

    } catch (err: any) {
      console.error(err);
      alert(err?.error || "Failed to change password");
    }
  }
}