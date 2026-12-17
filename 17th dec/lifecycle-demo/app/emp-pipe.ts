import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'emp',
})
export class EmpPipe implements PipeTransform {
  transform(marks: number): string {
    if(marks < 0 || marks > 100){
      return 'Invalid Score';
    }
    if(marks >= 90){
      return 'Excellent';
    }else if(marks >= 75){
      return 'Very Good';
    }else if(marks >= 60){
      return 'Good';
    }else if(marks >= 40){
      return 'Average';
    }else{
      return 'Poor';
    }
  }
}
