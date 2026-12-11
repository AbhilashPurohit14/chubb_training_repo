import { Component, inject } from '@angular/core';
import { Calculator as CalcService } from '../calculator'; 

@Component({
  imports: [],
  selector: 'app-calculator',
  styleUrl: './calculator.css',
  templateUrl: './calculator.html',
})
export class Calculator {
  calcService = inject(CalcService);
  addNum: number|null = null;
  subNum: number|null = null;
  mulNum: number|null = null;
  divNum: number|null = null;  
}
