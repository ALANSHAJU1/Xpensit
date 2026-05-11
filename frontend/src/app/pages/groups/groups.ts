import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Navbar } from '../../components/navbar/navbar';
import { api } from '../../services/api.service';
import { SignalrService } from '../../services/signalr.service';

@Component({
  selector: 'app-groups',
  standalone: true,
  imports: [Navbar, FormsModule, RouterLink, CommonModule],
  templateUrl: './groups.html'
})
export class Groups implements OnInit {

  groups: any[] = [];
  newGroup = '';

  constructor(
    private signalrService: SignalrService
  ) {}

  async ngOnInit() {

    await this.loadGroups();

    // START SIGNALR CONNECTION
    this.signalrService.startConnection();

    // LISTEN FOR REALTIME GROUP UPDATES
    this.signalrService.addGroupUpdateListener(
      async (message: string) => {

        console.log(
          'Realtime Group Update:',
          message
        );

        // RELOAD GROUPS
        await this.loadGroups();
      }
    );
  }

  async loadGroups() {

    try {

      const res = await api.get('/groups');

      console.log('Groups:', res.data);

      this.groups = res.data;

    } catch (err) {

      console.error(err);
    }
  }

  async createGroup() {

    try {

      await api.post('/groups', {
        name: this.newGroup
      });

      this.newGroup = '';

      await this.loadGroups();

    } catch (err) {

      console.error(err);
    }
  }
}