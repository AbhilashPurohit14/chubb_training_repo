import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-temperature',
  styleUrl: './temperature.css',
  templateUrl: './temperature.html',
})
export class Temperature {
  public temp : number = 24;
  increase(): number{
    if(this.temp < 30){
      this.temp++;
    }
    return this.temp;
  }
  decrease(): number{
    if(this.temp > 16){
      this.temp--;
    }
    return this.temp;
  }
  reset(): number{
    this.temp = 24;
    return this.temp;
  }
}
