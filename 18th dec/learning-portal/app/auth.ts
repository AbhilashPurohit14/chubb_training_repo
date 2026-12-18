import { Service } from '@angular/core';

@Service()
export class Auth {
    isLoggedIn: boolean = false;
    username = '';
    name = '';
    email = '';

    login(username: string, password: string): boolean{
        if(username === 'emilys' && password === 'emilyspass'){
            this.isLoggedIn = true;
            this.username = username;
            this.name = 'Emily Smith';
            this.email = 'emilys@example.com';
            return true;
        }else{
            return false;
        }
    }
    logout(){
        this.isLoggedIn = false;
        this.username = '';
        this.name = '';
        this.email = '';
    }
}
