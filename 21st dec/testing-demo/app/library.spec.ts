import { TestBed } from '@angular/core/testing';
import { Library } from './library';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Library', () => {
  let service: Library;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('check initial book amount', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });
  it('add 10 books', () => {
    expect(service.addBooks(10)).toBe(60);
  });
  it('borrow 5 books', () => {
    expect(service.borrowBooks(5)).toBe(45);
  });
  it('attempt to borrow 60 books', () => {
    expect(service.borrowBooks(60)).toBe(50);
  });
  it('borrow 10 books and return 5', () => {
    expect(service.borrowBooks(10)).toBe(40);
    expect(service.returnBooks(5)).toBe(45);
  });
  it('check availability of 20 books', () => {
    expect(service.isAvailable(20)).toBe(true);
  });
  it('check availability of 60 books', () => {
    expect(service.isAvailable(60)).toBe(false);
  });
  it('attempt to add negative quantity', () => {
    expect(service.addBooks(-10)).toBe(50);
  });
});
