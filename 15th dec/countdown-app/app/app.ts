import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CountdownTimer } from './countdown-timer/countdown-timer';
@Component({
  imports: [RouterOutlet, CountdownTimer],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('countdown-app');
}
