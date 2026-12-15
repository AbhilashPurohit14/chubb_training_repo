import { Component } from '@angular/core';
import { map, filter, interval, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-operator-ex5',
  styleUrl: './operator-ex5.css',
  templateUrl: './operator-ex5.html',
})
export class OperatorEx5 {
  //ex5
  startObservable() {
    let nums = of(10, 15, 20, 25, 30, 35, 40)
    nums.pipe(
      take(5),
      filter(value => value%2 === 0),
      map(value => value*value)
    ).subscribe(value => console.log(value));
  }
}
