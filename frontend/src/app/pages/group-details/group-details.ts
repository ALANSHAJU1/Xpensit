import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Navbar } from '../../components/navbar/navbar';
import { api } from '../../services/api.service';
import { SignalrService } from '../../services/signalr.service';

@Component({
  selector: 'app-group-details',
  standalone: true,
  imports: [Navbar, CommonModule, RouterLink, FormsModule],
  templateUrl: './group-details.html',
  styleUrls: ['./group-details.scss']
})
export class GroupDetails implements OnInit, OnDestroy {

  groupId!: number;

  members: any[] = [];
  balances: any[] = [];
  itemized: any[] = [];
  expenses: any[] = [];
  activities: any[] = [];
  currentUserName: string = '';

  newMemberEmail: string = ''; // ✅ NEW

  constructor(private route: ActivatedRoute, private signalrService: SignalrService) { }

  async ngOnInit() {

  this.groupId = Number(
    this.route.snapshot.paramMap.get('id')
  );

  this.currentUserName =
    localStorage.getItem('userName') || '';

  await this.loadData();
  await this.loadActivities();

  // START SIGNALR
  this.signalrService.startConnection();

  // WAIT A LITTLE FOR CONNECTION
  setTimeout(() => {

    // JOIN THIS GROUP ROOM
    this.signalrService.joinGroup(
      this.groupId.toString()
    );

  }, 1000);

  // LISTEN FOR REALTIME EVENTS
  this.signalrService.addGroupUpdateListener(
    async (message: string) => {

      console.log(
        'Realtime Group Details Update:',
        message
      );

      await this.loadData();
      await this.loadActivities();
    }
  );
}

  ngOnDestroy(): void {

  this.signalrService.leaveGroup(this.groupId.toString());
}

  async loadData() {

    // ✅ MEMBERS
    try {
      const res = await api.get(`/groups/${this.groupId}/members`);
      this.members = res.data;
    } catch (err) {
      console.error("Members error:", err);
    }

    // ✅ BALANCES (SAFE)
    try {
      const res = await api.get(`/groups/${this.groupId}/balances`);
      this.balances = res.data;
    } catch (err) {
      console.error("Balances error:", err);
    }

    // ✅ ITEMIZED (SAFE)
    try {
      const res = await api.get(`/groups/${this.groupId}/itemized`);
      this.itemized = res.data;
    } catch (err) {
      console.error("Itemized error:", err);
    }

    // ✅ EXPENSES (NEW + SAFE)
    try {
      const res = await api.get(`/groups/${this.groupId}/expenses`);
      this.expenses = res.data;
    } catch (err) {
      console.error("Expenses API not available:", err);
      this.expenses = [];
    }
  }

  async confirmDelete() {
    const ok = confirm("⚠️ Delete this group?\nAll expenses will be lost permanently.");

    if (!ok) return;

    await this.deleteGroup();
  }

  async deleteGroup() {
    try {
      await api.delete(`/groups/${this.groupId}`);

      alert("Group deleted");

      window.location.href = "/groups";

    } catch (err) {
      console.error(err);
      alert("Delete failed");
    }
  }
  async settle(fromUserId: number, toUserId: number, amount: number) {
    try {
      await api.post(`/groups/${this.groupId}/settle`, {
        fromUserId,
        toUserId,
        amount
      });

      alert('Settled successfully');
      await this.loadData();

    } catch (err: any) {
      console.error(err);

      //  SHOW ACTUAL ERROR MESSAGE
      alert(err?.response?.data || 'Settlement failed');
    }
  }

  async loadActivities() {
    try {
      const [expensesRes, settlementsRes] = await Promise.all([
        api.get(`/groups/${this.groupId}/expenses`),
        api.get(`/groups/${this.groupId}/settlements`)
      ]);

      const expenses = expensesRes.data.map((e: any) => ({
        type: 'expense',
        description: e.description,
        amount: e.amount,
        paidBy: e.paidBy,
        date: e.createdAt
      }));

      const settlements = settlementsRes.data.map((s: any) => ({
        type: 'settlement',
        from: s.from,
        to: s.to,
        amount: s.amount,
        date: s.date
      }));

      // 🔥 Merge + sort
      this.activities = [...expenses, ...settlements]
        .sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime());

    } catch (err) {
      console.error(err);
    }
  }

  // ✅ ADD MEMBER
  async addMember() {
    try {
      await api.post(`/groups/${this.groupId}/members`, {
        email: this.newMemberEmail
      });

      this.newMemberEmail = '';
      await this.loadData(); // reload everything

    } catch (err) {
      console.error(err);
      alert('Failed to add member');
    }
  }
}