import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Navbar } from '../../components/navbar/navbar';
import { api } from '../../services/api.service';

@Component({
  selector: 'app-add-expense',
  standalone: true,
  imports: [FormsModule, Navbar],
  templateUrl: './add-expense.html',
  styleUrls: ['./add-expense.scss']
})
export class AddExpense {

  amount: number = 0;
  category: string = '';

  constructor(private router: Router) {}

  async addExpense() {
    try {
      await api.post('/expenses', {
        amount: this.amount,
        category: this.category
      });

      alert('Expense added!');
      this.router.navigate(['/dashboard']);
    } catch (err) {
      console.error(err);
      alert('Failed to add expense');
    }
  }
}