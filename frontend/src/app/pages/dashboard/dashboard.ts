import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Charts } from '../../components/charts/charts';
import { api } from '../../services/api.service';
import { SignalrService } from '../../services/signalr.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, Charts, RouterLink],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss']
})
export class Dashboard implements OnInit {

  expenses: any[] = [];

  constructor(
    private router: Router,
    private signalrService: SignalrService
  ) {}

  async ngOnInit() {

    // LOAD INITIAL DATA
    await this.loadExpenses();

    // START SIGNALR CONNECTION
    this.signalrService.startConnection();

    // LISTEN FOR REALTIME EVENTS
    this.signalrService.addExpenseListener((message: string) => {

      console.log('Realtime Update:', message);

      // RELOAD EXPENSES AUTOMATICALLY
      this.loadExpenses();
    });
  }

  async loadExpenses() {

    try {

      const res = await api.get('/expenses');

      console.log(res.data);

      this.expenses = res.data;

    } catch (err) {

      console.error(err);
    }
  }
}