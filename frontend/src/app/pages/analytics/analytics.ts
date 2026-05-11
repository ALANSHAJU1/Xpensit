import { CommonModule } from '@angular/common';

import {
  AfterViewInit,
  Component,
  OnInit,
  QueryList,
  ViewChildren
} from '@angular/core';

import {
  ChartConfiguration,
  ChartOptions
} from 'chart.js';

import { BaseChartDirective } from 'ng2-charts';

import { api } from '../../services/api.service';

@Component({
  selector: 'app-analytics',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  templateUrl: './analytics.html',
  styleUrls: ['./analytics.scss']
})
export class Analytics
implements OnInit, AfterViewInit {

  // =========================
  // CHART REFERENCES
  // =========================

  @ViewChildren(BaseChartDirective)
  charts!: QueryList<BaseChartDirective>;

  // =========================
  // SUMMARY DATA
  // =========================

  totalExpense = 0;

  predictedExpense = 0;

  highestCategory = '';

  predictionCards: any[] = [];

  // =========================
  // LINE CHART
  // =========================

  lineChartData: ChartConfiguration<'line'>['data'] = {

    labels: [],

    datasets: [
      {
        data: [],

        label: 'Monthly Spending',

        fill: true,

        tension: 0.4,

        borderColor: '#60a5fa',

        backgroundColor:
          'rgba(96,165,250,0.35)',

        pointBackgroundColor: '#60a5fa',

        pointBorderColor: '#ffffff',

        pointRadius: 5
      }
    ]
  };

  // =========================
  // DOUGHNUT CHART
  // =========================

  doughnutChartData:
    ChartConfiguration<'doughnut'>['data'] = {

    labels: [],

    datasets: [
      {
        data: [],

        backgroundColor: [
          '#60a5fa',
          '#34d399',
          '#f472b6',
          '#fde047',
          '#a78bfa',
          '#fb923c'
        ],

        borderColor: '#ffffff',

        borderWidth: 2
      }
    ]
  };

  // =========================
  // LINE CHART OPTIONS
  // =========================

  chartOptions: ChartOptions<'line'> = {

    responsive: true,

    maintainAspectRatio: false,

    plugins: {

      legend: {

        labels: {

          color: '#ffffff'
        }
      }
    },

    scales: {

      x: {

        ticks: {

          color: '#ffffff'
        },

        grid: {

          color: 'rgba(255,255,255,0.1)'
        }
      },

      y: {

        ticks: {

          color: '#ffffff'
        },

        grid: {

          color: 'rgba(255,255,255,0.1)'
        }
      }
    }
  };

  // =========================
  // DOUGHNUT OPTIONS
  // =========================

  doughnutOptions:
    ChartOptions<'doughnut'> = {

    responsive: true,

    maintainAspectRatio: false,

    plugins: {

      legend: {

        labels: {

          color: '#ffffff'
        }
      }
    }
  };

  constructor() {}

  // =========================
  // ON INIT
  // =========================

  async ngOnInit() {

    await this.loadMonthlyAnalytics();

    await this.loadCategoryBreakdown();

    await this.loadPredictions();
  }

  // =========================
  // AFTER VIEW INIT
  // =========================

  ngAfterViewInit(): void {

    setTimeout(() => {

      this.refreshCharts();

    }, 800);
  }

  // =========================
  // REFRESH CHARTS
  // =========================

  refreshCharts() {

    this.charts.forEach(chart => {

      chart.update();
    });

    window.dispatchEvent(
      new Event('resize')
    );
  }

  // =========================
  // LOAD MONTHLY ANALYTICS
  // =========================

  async loadMonthlyAnalytics() {

    try {

      const res: any = await api.get(
        '/analytics/monthly'
      );

      console.log(
        'Monthly Analytics:',
        res.data
      );

      const labels = Object.keys(
        res.data
      );

      const values = Object.values(
        res.data
      ) as number[];

      this.lineChartData.labels = labels;

      this.lineChartData.datasets[0].data =
        values;

      this.totalExpense = values.reduce(
        (a, b) => Number(a) + Number(b),
        0
      );

      setTimeout(() => {

        this.refreshCharts();

      }, 200);

    } catch (err) {

      console.error(
        'Monthly analytics error:',
        err
      );
    }
  }

  // =========================
  // LOAD CATEGORY BREAKDOWN
  // =========================

  async loadCategoryBreakdown() {

    try {

      const res: any = await api.get(
        '/analytics/category-breakdown'
      );

      console.log(
        'Category Breakdown:',
        res.data
      );

      const labels = Object.keys(
        res.data
      );

      const values = Object.values(
        res.data
      ) as number[];

      this.doughnutChartData.labels =
        labels;

      this.doughnutChartData.datasets[0].data =
        values;

      let max = 0;

      labels.forEach((label, index) => {

        if (Number(values[index]) > max) {

          max = Number(values[index]);

          this.highestCategory = label;
        }
      });

      setTimeout(() => {

        this.refreshCharts();

      }, 200);

    } catch (err) {

      console.error(
        'Category breakdown error:',
        err
      );
    }
  }

  // =========================
  // LOAD PREDICTIONS
  // =========================

  async loadPredictions() {

    
    const predictionInputs = [

      {
        category: 'Food',
        prevAmount: 150,
        rollingAvg: 125,
        frequency: 3
      },

      {
        category: 'Travel',
        prevAmount: 600,
        rollingAvg: 500,
        frequency: 3
      },

      {
        category: 'Shopping',
        prevAmount: 1200,
        rollingAvg: 1200,
        frequency: 2
      }
    ];

    for (const item of predictionInputs) {

      try {

        const response: any =
          await api.post(
            '/analytics/predictions',
            {
              userId: 1,
              ...item
            }
          );

        console.log(
          'Prediction Response:',
          response
        );

        this.predictionCards.push({

          category: item.category,

          amount:
            response.data.predictedAmount
        });

        this.predictedExpense += Number(
          response.data.predictedAmount
        );

      } catch (err) {

        console.error(
          'Prediction API Error:',
          err
        );
      }
    }
  }
}