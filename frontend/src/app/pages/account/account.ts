import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-account',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './account.html',
  styleUrl: './account.scss'
})
export class Account implements OnInit {
  user = {
    name: '',
    email: '',
    avatar: localStorage.getItem('user_avatar') || null
  };

  preferences = {
    currency: localStorage.getItem('pref_currency') || 'INR',
    theme: localStorage.getItem('pref_theme') || 'dark',
    notifications: localStorage.getItem('pref_notif') !== 'false'
  };

  async ngOnInit() {
    await this.fetchProfile();
  }

  async fetchProfile() {
    try {
      const res = await api.get('/auth/profile');
      this.user.name = res.data.name;
      this.user.email = res.data.email;
    } catch (err) {
      console.error('Failed to fetch profile', err);
    }
  }

  async saveProfile() {
    try {
      await api.post('/auth/update-profile', {
        name: this.user.name,
        email: this.user.email
      });
      
      localStorage.setItem('username', this.user.name);
      
      alert('Profile updated successfully!');
      window.location.reload(); 
    } catch (err: any) {
      alert(err.response?.data || 'Failed to update profile');
    }
  }

  updatePreferences() {
    localStorage.setItem('pref_currency', this.preferences.currency);
    localStorage.setItem('pref_theme', this.preferences.theme);
    localStorage.setItem('pref_notif', this.preferences.notifications.toString());
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        const base64 = e.target.result;
        this.user.avatar = base64;
        localStorage.setItem('user_avatar', base64);
      };
      reader.readAsDataURL(file);
    }
  }
}
