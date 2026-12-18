import { Component } from '@angular/core';
import {FormsModule} from '@angular/forms';
import { Auth } from '../auth';
import { Router } from '@angular/router';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  username = '';
  password = '';
  errorMessage = '';
  constructor(private auth: Auth, private router: Router) {}
  login() {
    const result = this.auth.login(this.username, this.password);
    if(result){
      this.router.navigate(['/dashboard']);
    }
    else{
      this.errorMessage = 'Invalid username or password';
    }
  }
}
