import { Component } from '@angular/core';
import { map, filter, interval, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-operator-ex',
  styleUrl: './operator-ex.css',
  templateUrl: './operator-ex.html',
})
export class OperatorEx {
  //ex1
  startObservable() {
    let nums = of(1,2,3,4,5)
    let sqnums = nums.pipe(
      map(value => value*value)
    ).subscribe(value => console.log(value));
  }
}
