import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact',
  imports: [FormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.css',
})
export class Contact {

  contact = {
    name: '',
    email: '',
    subject: '',
    message: ''
  };

  onSubmit() {
    console.log('Contact Form Data:', this.contact);
    alert('Message submitted successfully!');

    this.contact = {
      name: '',
      email: '',
      subject: '',
      message: ''
    };
  }
}