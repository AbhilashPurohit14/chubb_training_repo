
import { Component, input, output } from '@angular/core';

interface Marks {
  mathematics: number;
  science: number;
  english: number;
}

@Component({
  selector: 'app-update-marks',
  standalone: true,
  templateUrl: './update-marks.html'
})
export class UpdateMarks {

  marks = input.required<Marks>();

  marksChange = output<Marks>();

  updateMark(subject: keyof Marks, value: number) {

    const updatedMarks = {
      ...this.marks(),
      [subject]: this.marks()[subject] + value
    };

    if (updatedMarks[subject] >= 0 &&
        updatedMarks[subject] <= 100) {
      this.marksChange.emit(updatedMarks);
    }
  }

  resetMarks() {
    this.marksChange.emit({
      mathematics: 75,
      science: 80,
      english: 85
    });
  }
}
