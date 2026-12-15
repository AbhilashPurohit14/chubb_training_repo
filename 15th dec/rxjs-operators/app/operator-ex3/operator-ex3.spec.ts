import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperatorEx3 } from './operator-ex3';

describe('OperatorEx3', () => {
  let component: OperatorEx3;
  let fixture: ComponentFixture<OperatorEx3>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperatorEx3],
    }).compileComponents();

    fixture = TestBed.createComponent(OperatorEx3);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
