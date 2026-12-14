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
  selector: 'app-customer-address',
  styleUrl: './customer-address.css',
  templateUrl: './customer-address.html',
})
export class CustomerAddress {
  submitted = false;
  customerForm = new FormGroup({
    name: new FormControl('', [Validators.required, Validators.minLength(3)]),
    phone: new FormControl('', [Validators.required, Validators.pattern(/^[0-9]{10}$/)]),
    addresses: new FormArray([
      new FormControl('', Validators.required)
    ])
  })
  get addresses(){
    return this.customerForm.controls.addresses;
  }
  addAddress(){
    if(this.addresses.length >= 5) {
      return;
    }
    this.addresses.push(
      new FormControl('', [Validators.required, Validators.minLength(3)])
    );
  }
  removeAddress(index: number){
    this.addresses.removeAt(index);
  }
  submitForm(){
    if (this.customerForm.valid) {
      console.log(this.customerForm.value);
      this.submitted = true;
    }
  }
  clearAddresses(){
    (this.customerForm.controls.addresses).clear();
  }
}
