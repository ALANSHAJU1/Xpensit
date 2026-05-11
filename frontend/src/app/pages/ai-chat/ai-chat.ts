import {
  Component,
  ElementRef,
  ViewChild
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { FormsModule } from '@angular/forms';

import {
  sendChatMessage
} from '../../services/api.service';

@Component({
  selector: 'app-ai-chat',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './ai-chat.html',
  styleUrls: ['./ai-chat.scss']
})

export class AiChat {

  @ViewChild('chatContainer')
  chatContainer!: ElementRef;

  userMessage = '';

  loading = false;

  messages: any[] = [

    {
      sender: 'bot',
      text: 'Hello Alex 👋\nI am your XPENSIT AI Assistant.\nAsk me anything about your expenses, analytics, predictions, or budgeting.',
      time: this.getCurrentTime()
    }

  ];

  async sendMessage() {

    if (!this.userMessage.trim()) return;

    const messageText = this.userMessage;

    // USER MESSAGE
    this.messages.push({
      sender: 'user',
      text: messageText,
      time: this.getCurrentTime()
    });

    this.userMessage = '';

    this.scrollToBottom();

    this.loading = true;

    try {

      const response =
        await sendChatMessage(
          1,
          messageText
        );

      // AI RESPONSE
      this.messages.push({
        sender: 'bot',
        text: response.response,
        time: this.getCurrentTime()
      });

    } catch (error) {

      this.messages.push({
        sender: 'bot',
        text: '⚠ AI service unavailable.',
        time: this.getCurrentTime()
      });

      console.error(error);

    } finally {

      this.loading = false;

      this.scrollToBottom();
    }
    
  }
  stopGeneration() {

  this.loading = false;
}
  clearChat() {

    this.messages = [
      {
        sender: 'bot',
        text: 'Chat cleared successfully.',
        time: this.getCurrentTime()
      }
    ];
  }

  getCurrentTime(): string {

    const now = new Date();

    return now.toLocaleTimeString([], {
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  scrollToBottom() {

    setTimeout(() => {

      if (this.chatContainer) {

        this.chatContainer.nativeElement.scrollTop =
          this.chatContainer.nativeElement.scrollHeight;
      }

    }, 100);
  }
}