import { Component } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AsyncPipe } from '@angular/common';
@Component({
  imports: [AsyncPipe],
  selector: 'app-cricket-score',
  styleUrl: './cricket-score.css',
  templateUrl: './cricket-score.html',
})
export class CricketScore {
  score = new BehaviorSubject<number>(0);

  incScore1(){
    this.score.next(this.score.value + 1);
  }
  incScore4(){
    this.score.next(this.score.value + 4);
  }
  incScore6(){
    this.score.next(this.score.value + 6);
  }
  resetScore(){
    this.score.next(0);
  }

  sub1: number | null = null;
  subscribe1(){
    this.score.subscribe(value => {
      this.sub1 = value;
    });
  }

  sub2: number | null = null;
  subscribe2(){
    this.score.subscribe(value => {
      this.sub2 = value;
    });
  }
}
