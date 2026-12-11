import { Component } from '@angular/core';
import { EmployeeList } from './employee-list/employee-list';
import { ProductList } from './product-list/product-list';
@Component({
  imports: [EmployeeList, ProductList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
