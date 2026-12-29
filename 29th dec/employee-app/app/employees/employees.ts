import { Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Employee {
  id: number;
  name: string;
  designation: string;
}

@Component({
  imports: [],
  selector: 'app-employees',
  styleUrl: './employees.css',
  templateUrl: './employees.html',
})
export class Employees implements OnInit {
  private http = inject(HttpClient);
  employees = signal<Employee[]>([]);
  private apiUrl = 'http://localhost:5218/api/employees';

  ngOnInit() {
    this.http.get<Employee[]>(this.apiUrl).subscribe({
      next: (data) => this.employees.set(data),
      error: (err) => console.error('API/CORS error:', err),
    });
  }
}