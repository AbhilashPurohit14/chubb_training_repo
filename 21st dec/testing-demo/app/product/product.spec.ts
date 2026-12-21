import { TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount';
import { describe, it, beforeEach, expect, vi } from 'vitest';

describe('Product Component', () => {
  const mockDiscountService = {
    getDiscountPercentage: vi.fn(),
  };

  beforeEach(() => {
    mockDiscountService.getDiscountPercentage.mockReset();

    TestBed.configureTestingModule({
      imports: [Product],
      providers: [{ provide: Discount, useValue: mockDiscountService }],
    });
  });

  it('10% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(10);
    const component = TestBed.createComponent(Product).componentInstance;

    expect(component.calculateFinalPrice()).toBe(1800);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledTimes(1);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
  });

  it('25% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(25);
    const component = TestBed.createComponent(Product).componentInstance;

    expect(component.calculateFinalPrice()).toBe(1500);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledTimes(1);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
  });

  it('0% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(0);
    const component = TestBed.createComponent(Product).componentInstance;

    expect(component.calculateFinalPrice()).toBe(2000);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledTimes(1);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
  });

  it('50% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(50);
    const component = TestBed.createComponent(Product).componentInstance;

    expect(component.calculateFinalPrice()).toBe(1000);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledTimes(1);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
  });

  it('100% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(100);
    const component = TestBed.createComponent(Product).componentInstance;

    expect(component.calculateFinalPrice()).toBe(0);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledTimes(1);
    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
  });
});
