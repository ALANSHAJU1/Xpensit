import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-activity',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="activity-container">
      <h1 class="page-title">Activity Feed</h1>
      <div class="activity-list glass-panel">
        <div class="activity-item" *ngFor="let act of activities">
          <div class="activity-icon" [ngClass]="act.type">
             <svg *ngIf="act.type === 'expense'" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 2v20M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6"/></svg>
             <svg *ngIf="act.type === 'group'" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
          </div>
          <div class="activity-content">
            <p class="activity-text" [innerHTML]="act.text"></p>
            <span class="activity-time">{{ act.time }}</span>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .activity-container { max-width: 800px; margin: 0 auto; }
    .page-title { font-size: 28px; font-weight: 700; margin-bottom: 24px; color: white; }
    .activity-list { padding: 20px; display: flex; flex-direction: column; gap: 15px; }
    .activity-item { display: flex; gap: 15px; padding: 15px; background: rgba(255,255,255,0.03); border-radius: 12px; border: 1px solid rgba(255,255,255,0.05); }
    .activity-icon { width: 40px; height: 40px; border-radius: 10px; display: flex; align-items: center; justify-content: center; }
    .activity-icon.expense { background: rgba(79, 172, 254, 0.1); color: #4facfe; }
    .activity-icon.group { background: rgba(0, 242, 254, 0.1); color: #00f2fe; }
    .activity-text { margin: 0; font-size: 14px; color: #e6edf3; }
    .activity-time { font-size: 12px; color: #8b949e; }
  `]
})
export class Activity {
  activities = [
    { type: 'expense', text: 'You added <strong>"Dinner"</strong> in <strong>"Trip to Goa"</strong> - ₹500', time: '2 hours ago' },
    { type: 'expense', text: '<strong>Alan</strong> added <strong>"Fuel"</strong> - You owe ₹250', time: '5 hours ago' },
    { type: 'group', text: '<strong>Sana</strong> joined the <strong>"Roommates"</strong> group', time: '1 day ago' },
    { type: 'expense', text: 'You settled with <strong>Alan</strong> - ₹1,000', time: '2 days ago' }
  ];
}
