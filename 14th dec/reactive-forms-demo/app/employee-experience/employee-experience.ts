import { Component } from '@angular/core';
import {
  ReactiveFormsModule,  
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-employee-experience',
  styleUrl: './employee-experience.css',
  templateUrl: './employee-experience.html',
})
export class EmployeeExperience {
  experienceForm = new FormGroup({
    name: new FormControl('', [Validators.required, Validators.minLength(3)]),
    email: new FormControl('', [Validators.required, Validators.email]),
    experiences: new FormArray([
      this.createExperience()
    ])
  });
  
  createExperience() {
    return new FormGroup({
      company: new FormControl('', [Validators.required, Validators.minLength(3)]),
      designation: new FormControl('', [Validators.required, Validators.minLength(3)]),
      years: new FormControl(1, [Validators.required, Validators.min(1)]),
      prevSalary: new FormControl(1, [Validators.required, Validators.min(1)])
    });
  }
  get experiences() {
    return this.experienceForm.controls.experiences;
  }
  addExperience(){
    this.experiences.push(this.createExperience());
  }
  removeExperience(index: number){
    this.experiences.removeAt(index);
  }
  get totalExperience(){
    let ttl = 0;
    for(let exp of this.experiences.controls){
      ttl += exp.controls.years.value ?? 0;
    }
    return ttl;
  }
  get totalCompanies(){
    return this.experiences.controls.length;
  }
  submitExperience() {
    if (this.experienceForm.valid) {
      console.log(this.experienceForm.value);
    }
  }
}
