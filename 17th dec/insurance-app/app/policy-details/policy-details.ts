import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-policy-details',
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css'
})
export class PolicyDetails {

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

  policy: any;

  constructor(private route: ActivatedRoute) {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.policy = this.policyList.find(p => p.id === id);

  }

}