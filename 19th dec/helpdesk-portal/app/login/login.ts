import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private auth = inject(Auth);
  private router = inject(Router);
  username = '';
  password = '';
  error = '';
  login(){
    if(this.auth.login(this.username, this.password)){
      this.router.navigate(['/dashboard']);
    }else{
      this.error = 'Invalid username or password';
    }
  }
  demo(username: string, password: string){
    this.auth.login(username, password);
    this.router.navigate(['/dashboard']);
  }
}