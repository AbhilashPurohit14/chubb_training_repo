import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';
import { OperatorEx } from './operator-ex/operator-ex';
import { OperatorEx2 } from './operator-ex2/operator-ex2';
import { OperatorEx3 } from './operator-ex3/operator-ex3';
import { OperatorEx4 } from './operator-ex4/operator-ex4';
import { OperatorEx5 } from './operator-ex5/operator-ex5';
import { Notifications } from './notifications/notifications';
import { BehaviorSubjectDemo } from './behavior-subject/behavior-subject';
@Component({
  imports: [RouterOutlet, RxjsDemo, OperatorEx, OperatorEx2, OperatorEx3, OperatorEx4, OperatorEx5, Notifications, BehaviorSubjectDemo],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('rxjs-practice');
}
