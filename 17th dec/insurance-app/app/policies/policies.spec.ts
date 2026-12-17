import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Policies } from './policies';
import { routes } from '../app.routes';

describe('Policies', () => {
  let component: Policies;
  let fixture: ComponentFixture<Policies>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Policies],
      providers: [provideRouter(routes)],
    }).compileComponents();

    fixture = TestBed.createComponent(Policies);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
