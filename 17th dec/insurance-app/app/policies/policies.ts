import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-policies',
  templateUrl: './policies.html',
  styleUrl: './policies.css'
})
export class Policies {

  policyList = [
    {
      id: 1,
      name: 'Health Insurance',
      description: 'Protection against medical expenses.',
      premium: 5000,
      coverage: 500000
    },
    {
      id: 2,
      name: 'Life Insurance',
      description: 'Financial security for your family.',
      premium: 8000,
      coverage: 1000000
    },
    {
      id: 3,
      name: 'Vehicle Insurance',
      description: 'Protection against vehicle damages.',
      premium: 3000,
      coverage: 300000
    }
  ];
}