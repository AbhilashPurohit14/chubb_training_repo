import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperatorEx2 } from './operator-ex2';

describe('OperatorEx2', () => {
  let component: OperatorEx2;
  let fixture: ComponentFixture<OperatorEx2>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperatorEx2],
    }).compileComponents();

    fixture = TestBed.createComponent(OperatorEx2);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
