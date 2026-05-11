import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Navbar } from '../../components/navbar/navbar';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-add-group-expense',
  standalone: true,
  imports: [Navbar, FormsModule, CommonModule],
  templateUrl: './add-group-expense.html',
  styleUrls: ['./add-group-expense.scss']
})
export class AddGroupExpense implements OnInit {

  groupId!: number;

  amount = 0;
  description = '';
  category = '';

  splitType = 'equal';

  members: any[] = [];
  splits: any[] = [];
  items: any[] = [];

  constructor(private route: ActivatedRoute, private router: Router) {}

  async ngOnInit() {
    this.groupId = Number(this.route.snapshot.paramMap.get('id'));

    const res = await api.get(`/groups/${this.groupId}/members`);
    this.members = res.data;

    this.resetSplits();
  }

  getUserId(m: any) {
    return m.userId ?? m.id;
  }

  resetSplits() {
    this.splits = this.members.map(m => ({
      userId: this.getUserId(m),
      amount: 0
    }));
  }

  addItem() {
    this.items.push({
      name: '',
      price: 0,
      userIds: []
    });
  }

  toggleUser(item: any, userId: number) {
    if (item.userIds.includes(userId)) {
      item.userIds = item.userIds.filter((id: number) => id !== userId);
    } else {
      item.userIds.push(userId);
    }
  }

  async submit() {
    try {

      // 🔥 BASIC VALIDATION
      if (!this.description) {
        alert('Description required');
        return;
      }

      // =====================
      // EQUAL
      // =====================
      if (this.splitType === 'equal') {

        if (!this.category || this.amount <= 0) {
          alert('Category & valid amount required');
          return;
        }

        await api.post(`/groups/${this.groupId}/expenses`, {
          amount: Number(this.amount),
          description: this.description,
          category: this.category
        });
      }

      // =====================
      // UNEQUAL
      // =====================
      else if (this.splitType === 'unequal') {

        const total = this.splits.reduce((sum, s) => sum + Number(s.amount), 0);

        if (total !== Number(this.amount)) {
          alert('Split total must equal amount');
          return;
        }

        await api.post(`/groups/${this.groupId}/expenses`, {
          amount: Number(this.amount),
          description: this.description,
          category: this.category,
          splits: this.splits
        });
      }

      // =====================
      // ITEMIZED (FIXED)
      // =====================
      else if (this.splitType === 'itemized') {

        if (this.items.length === 0) {
          alert('Add at least one item');
          return;
        }

        // 🔥 VALIDATE EACH ITEM
        for (let item of this.items) {
          if (!item.name || item.price <= 0) {
            alert('Each item must have name and valid price');
            return;
          }

          if (!item.userIds || item.userIds.length === 0) {
            alert('Each item must have at least one user');
            return;
          }

          // ensure number
          item.price = Number(item.price);
        }

        if (!this.category) {
          alert('Category required');
          return;
        }

        const itemsWithCategory = this.items.map(item => ({
          ...item,
          category: this.category
        }));

        const payload = {
          description: this.description,
          category: this.category,
          items: itemsWithCategory
        };

        console.log("ITEMIZED PAYLOAD:", payload); // 🔍 DEBUG

        await api.post(`/groups/${this.groupId}/itemized`, payload);
      }

      alert('Expense added!');
      this.router.navigate([`/groups/${this.groupId}`]);

    } catch (err: any) {

      console.error("FULL ERROR:", err);

      let msg = 'Error adding expense';
      if (err?.response?.data) {
        if (typeof err.response.data === 'string') {
          msg = err.response.data;
        } else if (err.response.data.message) {
          msg = err.response.data.message;
        } else if (err.response.data.errors) {
          msg = JSON.stringify(err.response.data.errors);
        } else {
          msg = JSON.stringify(err.response.data);
        }
      } else if (err?.message) {
        msg = err.message;
      }

      alert(msg);
    }
  }
}