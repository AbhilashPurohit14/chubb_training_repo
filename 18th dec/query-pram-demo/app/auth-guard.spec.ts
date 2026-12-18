import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';

describe('payroll route guard', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  it('redirects to login when the payroll link is clicked', async () => {
    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/');
    fixture.detectChanges();

    const payrollLink = fixture.nativeElement.querySelector('a[href="/payroll"]') as HTMLAnchorElement;
    payrollLink.click();
    await fixture.whenStable();

    expect(router.url).toBe('/login');
    expect(fixture.nativeElement.querySelector('app-login')).toBeTruthy();
  });

  it('redirects direct payroll navigation to login', async () => {
    const router = TestBed.inject(Router);

    await router.navigateByUrl('/payroll');

    expect(router.url).toBe('/login');
  });

  it('leaves the reports route accessible', async () => {
    const router = TestBed.inject(Router);

    await router.navigateByUrl('/reports');

    expect(router.url).toBe('/reports');
  });
});
