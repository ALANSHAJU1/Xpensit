import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import Chart from 'chart.js/auto';
import { api } from '../../services/api.service';


@Component({
  selector: 'app-charts',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './charts.html',
  styleUrls: ['./charts.scss']
})
export class Charts implements OnInit {

  expenses: any[] = [];

  async ngOnInit() {
    const res = await api.get('/expenses');
    this.expenses = res.data;

    this.createMonthlyChart();
    this.createCategoryChart();
  }

  createMonthlyChart() {
    const ctx: any = document.getElementById('monthlyChart');

    const monthlyMap: any = {};

    this.expenses.forEach(e => {
      const month = new Date(e.createdAt).toLocaleString('default', { month: 'short' });

      if (!monthlyMap[month]) monthlyMap[month] = 0;
      monthlyMap[month] += e.amount;
    });

    const gradient = ctx.getContext('2d').createLinearGradient(0, 0, 0, 300);
    gradient.addColorStop(0, 'rgba(79,172,254,0.7)');
    gradient.addColorStop(1, 'rgba(0,242,254,0.2)');

    new Chart(ctx, {
      type: 'line',
      data: {
        labels: Object.keys(monthlyMap),
        datasets: [{
          label: 'Monthly Spending',
          data: Object.values(monthlyMap),
          borderColor: '#4facfe',
          backgroundColor: gradient,
          fill: true,
          tension: 0.4   // 🔥 smooth curve
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,

        plugins: {
          legend: {
            labels: {
              color: '#ffffff',   // 🔥 FIX: white text
              font: { size: 12 }
            }
          }
        },

        scales: {
          x: {
            ticks: { color: '#cccccc' },  // softer white
            grid: {
              color: 'rgba(255,255,255,0.08)' // subtle grid
            }
          },
          y: {
            ticks: { color: '#cccccc' },
            grid: {
              color: 'rgba(255,255,255,0.08)'
            }
          }
        }
      }
    });
  }

  createCategoryChart() {
    const ctx: any = document.getElementById('categoryChart');

    const categoryMap: any = {};

    this.expenses.forEach(e => {
      if (!categoryMap[e.category]) categoryMap[e.category] = 0;
      categoryMap[e.category] += e.amount;
    });

    new Chart(ctx, {
      type: 'doughnut',   // 🔥 upgrade from pie
      data: {
        labels: Object.keys(categoryMap),
        datasets: [{
          data: Object.values(categoryMap),
          backgroundColor: [
            '#4facfe',
            '#43e97b',
            '#fa709a',
            '#f6d365',
            '#a18cd1'
          ]
        }]
      },
      options: {
  responsive: true,
  maintainAspectRatio: false,

  plugins: {
    legend: {
      position: 'top',
      labels: {
        color: '#ffffff',   // 👈 white text for dark UI
        font: { size: 12 }
      }
    }
  }
}
    });
  }
}