import { Component, signal, OnDestroy } from '@angular/core';
import { interval, Subscription } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-countdown-timer',
  styleUrl: './countdown-timer.css',
  templateUrl: './countdown-timer.html',
})
export class CountdownTimer implements OnDestroy {
  counter = signal(10);
  get formattedTime() {
    const minutes = Math.floor(this.counter() / 60);
    const seconds = this.counter() % 60;
    return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
  }
  subscription?: Subscription;
  startCountdown(){
    this.subscription?.unsubscribe();
    this.subscription = interval(1000).subscribe(value => {
      this.counter.set(10 - (value + 1));
      console.log('Countdown:', this.counter());
      if (this.counter() === 0) {
        this.stopCountdown();
      }
    });
  }
  stopCountdown() {
    this.subscription?.unsubscribe();
    console.log('Subscription stopped');
  }
  resetCountdown(){
    this.stopCountdown();
    this.counter.set(10);
  }
  ngOnDestroy() {
    console.log("Component is being destroyed");
    this.stopCountdown();
  }
}
