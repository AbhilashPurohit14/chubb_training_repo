import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperatorEx4 } from './operator-ex4';

describe('OperatorEx4', () => {
  let component: OperatorEx4;
  let fixture: ComponentFixture<OperatorEx4>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperatorEx4],
    }).compileComponents();

    fixture = TestBed.createComponent(OperatorEx4);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
