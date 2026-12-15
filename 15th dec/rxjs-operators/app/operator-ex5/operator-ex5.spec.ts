import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperatorEx5 } from './operator-ex5';

describe('OperatorEx5', () => {
  let component: OperatorEx5;
  let fixture: ComponentFixture<OperatorEx5>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperatorEx5],
    }).compileComponents();

    fixture = TestBed.createComponent(OperatorEx5);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
