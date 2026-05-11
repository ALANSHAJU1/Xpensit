import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({
  providedIn: 'root'
})
export class SignalrService {

  private hubConnection!: signalR.HubConnection;

  startConnection() {

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5206/expenseHub')
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => console.log('SignalR Connected'))
      .catch(err => console.log(err));
  }

  addExpenseListener(callback: any) {

    this.hubConnection.on(
      'ReceiveExpenseUpdate',
      (message) => {
        callback(message);
      }
    );
  }

  addGroupUpdateListener(callback: any) {

  this.hubConnection.on(
    'ReceiveGroupUpdate',
    (message) => {
      callback(message);
    }
  );
}

joinGroup(groupId: string) {

  if (
    this.hubConnection &&
    this.hubConnection.state === signalR.HubConnectionState.Connected
  ) {

    this.hubConnection
      .invoke('JoinGroup', groupId)
      .catch(err => console.log(err));
  }
}

leaveGroup(groupId: string) {

  if (
    this.hubConnection &&
    this.hubConnection.state === signalR.HubConnectionState.Connected
  ) {

    this.hubConnection
      .invoke('LeaveGroup', groupId)
      .catch(err => console.log(err));
  }
}

}