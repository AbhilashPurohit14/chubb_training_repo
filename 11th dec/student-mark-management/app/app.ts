
import { DecimalPipe } from '@angular/common';
import { Component } from '@angular/core';
import { UpdateMarks } from './update-marks/update-marks';

interface Marks {
  mathematics: number;
  science: number;
  english: number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [DecimalPipe, UpdateMarks],
  templateUrl: './app.html'
})
export class App {

  studentName = 'Arjun Kumar';

  marks: Marks = {
    mathematics: 75,
    science: 80,
    english: 85
  };

  get totalMarks() {
    return this.marks.mathematics +
           this.marks.science +
           this.marks.english;
  }

  get percentage() {
    return (this.totalMarks / 300) * 100;
  }

  get result() {
    return this.percentage >= 40 ? 'PASS' : 'FAIL';
  }

  updateMarks(updatedMarks: Marks) {
    this.marks = updatedMarks;
  }
}
