import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class Auth {
  private users = [
    { username: 'admin', password: 'admin123', role: 'admin' },
    { username: 'user', password: 'user123', role: 'user' },
  ];
  username = signal('');
  role = signal<string | null>(null);
  login(username: string, password: string): boolean {
    const found = this.users.find((u) => u.username === username && u.password === password);
    if (!found) return false;
    this.username.set(found.username);
    this.role.set(found.role);
    return true;
  }
  logout(){
    this.username.set('');
    this.role.set(null);
  }
  isLoggedIn(){
    return this.role() !== null;
  }
  isAdmin(){
    return this.role() === 'admin';
  }
}