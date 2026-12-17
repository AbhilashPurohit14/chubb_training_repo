import { Component } from '@angular/core';
import { Highlight } from './highlight';
import { ChangeFont } from './change-font';
import { MaskPipe } from './mask-pipe-pipe';
import { EmpPipe } from './emp-pipe';
import { FileSizePipe } from './file-size-pipe';
import { DiscountPipe } from './discount-pipe';
import { CurrencyPipe } from '@angular/common';
import { Card } from './card/card';
@Component({
  selector: 'app-root',
  imports: [Highlight, ChangeFont, MaskPipe, EmpPipe, FileSizePipe, DiscountPipe, CurrencyPipe, Card],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  policyNumber = '1234567890';
  accountNumber = '9876543210';
  mobileNumber = '9123456789';
}