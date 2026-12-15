import { Component } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-behavior-subject',
  styleUrl: './behavior-subject.css',
  templateUrl: './behavior-subject.html',
})
export class BehaviorSubjectDemo {
    cartCount = new BehaviorSubject<number>(0);
    addProduct(){
      this.cartCount.next(this.cartCount.value + 1);
    }

    removeProduct(){
      if(this.cartCount.value > 0){
        this.cartCount.next(this.cartCount.value-1);
      }
    }

    sub1 = "Not subscribed";

    subscribe1(){
      this.cartCount.subscribe(value => {
        this.sub1 = value.toString();
        console.log('Subscriber 1:', value);
      });
    }

    sub2 = "Not subscribed";

    subscribe2(){
      this.cartCount.subscribe(value => {
        this.sub2 = value.toString();
        console.log('Subscriber 2:', value);
      });
    }
}
