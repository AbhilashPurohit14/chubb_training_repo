import { Component } from '@angular/core';
import { map, filter, interval, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-operator-ex3',
  styleUrl: './operator-ex3.css',
  templateUrl: './operator-ex3.html',
})
export class OperatorEx3 {
  //ex3
  startObservable() {
    interval(1000).pipe(
      take(10)
    ).subscribe(value => console.log(value));
  }
}
