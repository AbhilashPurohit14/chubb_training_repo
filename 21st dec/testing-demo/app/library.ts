import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Library {
  private books: number = 50;
  getAvailableBooks(): number {
    return this.books;
  }
  addBooks(quantity: number): number {
    if(quantity < 0){
        return this.books;
    }
    this.books += quantity;
    return this.books;
  }
  borrowBooks(quantity: number): number {
    if(quantity > this.books){
      return this.books;
    }
    this.books -= quantity;
    return this.books;
  }
  returnBooks(quantity: number): number {
    this.books += quantity;
    return this.books;
  }
  isAvailable(quantity: number): boolean {
    return quantity <= this.books;
  }
}