import { Component } from '@angular/core';
import { map, filter, interval, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-operator-ex2',
  styleUrl: './operator-ex2.css',
  templateUrl: './operator-ex2.html',
})
export class OperatorEx2 {
  //ex2
  startObservable() {
    let salaries = of(75000,40000,50000,80000,12000)
    let goodSalary = salaries.pipe(
      filter(value => value>50000)
    ).subscribe(value => console.log(value));
  }
}
