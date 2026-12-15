import { Component } from '@angular/core';
import { map, filter, interval, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-operator-ex4',
  styleUrl: './operator-ex4.css',
  templateUrl: './operator-ex4.html',
})
export class OperatorEx4 {
  //ex4
  startObservable() {
    interval(1000).pipe(
      take(10),
      map(value => value * 5)
    ).subscribe(value => console.log(value));
  }
}
