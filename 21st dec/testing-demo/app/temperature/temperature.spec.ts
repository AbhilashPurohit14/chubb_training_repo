import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Temperature', () => {
  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Temperature],
    }).compileComponents();

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create component', () => {
    expect(component).toBeTruthy();
  });
  it('check initial temperature', () => {
    expect(component.temp).toBe(24);
  });
  it('call increase', () => {
    component.increase();
    expect(component.temp).toBe(25);
  });
  it('call decrease', () => {
    component.decrease();
    expect(component.temp).toBe(23);
  });
  it('increase twice and reset', () => {
    component.increase();
    component.increase();
    component.reset();
    expect(component.temp).toBe(24);
  });
  it('increase when temp is 30', () => {
    component.temp = 30;
    component.increase();
    expect(component.temp).toBe(30);
  });
  it('decrease when temp is 16', () => {
    component.temp = 16;
    component.decrease();
    expect(component.temp).toBe(16);
  });
  it('click the increase button', () => {
    const button = fixture.nativeElement.querySelector('button');
    button.click();
    expect(component.temp).toBe(25);
  });
  it('click the decrease button', () => {
    const buttons = fixture.nativeElement.querySelectorAll('button');
    buttons[1].click();
    expect(component.temp).toBe(23);
  });
  it('click the reset button after increasing', () => {
    component.increase();
    const buttons = fixture.nativeElement.querySelectorAll('button');
    buttons[2].click();
    expect(component.temp).toBe(24);
  });
});
