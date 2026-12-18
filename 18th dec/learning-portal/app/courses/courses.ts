import { Component } from '@angular/core';
import { RouterLink, ActivatedRoute } from '@angular/router';
@Component({
  imports: [RouterLink],
  selector: 'app-courses',
  styleUrl: './courses.css',
  templateUrl: './courses.html',
})
export class Courses {
  
  courses = [
    {
      id: 101,
      name: 'Angular Fundamentals',
      category: 'Development',
      duration: '40 hours',
      fee: 5000
    },
    {
      id: 102,
      name: 'Azure Fundamentals',
      category: 'Cloud',
      duration: '24 hours',
      fee: 4000
    },
    {
      id: 103,
      name: 'Python Programming',
      category: 'Development',
      duration: '30 hours',
      fee: 3500
    },
    {
      id: 104,
      name: 'AWS Fundamentals',
      category: 'Cloud',
      duration: '25 hours',
      fee: 4500
    },
    {
      id: 105,
      name: 'SQL Fundamentals',
      category: 'Database',
      duration: '20 hours',
      fee: 3000
    },
    {
      id: 106,
      name: 'MongoDB',
      category: 'Database',
      duration: '15 hours',
      fee: 2500
    }
  ];
  selectedCategory: string = '';
  constructor(private route: ActivatedRoute) {
    this.route.queryParams.subscribe(params => {
      this.selectedCategory = params['category'] || '';
      if(this.selectedCategory === '')
        this.filteredCourses = this.courses;
      else
        this.filteredCourses = this.courses.filter(course => course.category === this.selectedCategory);
      console.log(this.selectedCategory);
    });
  }
  filteredCourses = this.courses;
}
