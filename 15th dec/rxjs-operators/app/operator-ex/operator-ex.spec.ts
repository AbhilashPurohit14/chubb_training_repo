import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperatorEx } from './operator-ex';

describe('OperatorEx', () => {
  let component: OperatorEx;
  let fixture: ComponentFixture<OperatorEx>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperatorEx],
    }).compileComponents();

    fixture = TestBed.createComponent(OperatorEx);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
