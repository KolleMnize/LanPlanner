import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { UserService } from '../data/user.service';

describe('App', () => {
  // Fake statt echtem Service: kein HttpClient, kein Backend nötig
  const userServiceFake: Partial<UserService> = {
    getCurrentUser: () => Promise.resolve(null),
    register: (name: string) => Promise.reject(new Error('nicht im Test')),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]), // für routerLink in der Navbar
        { provide: UserService, useValue: userServiceFake },
      ],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should render brand in navbar', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.navbar-brand')?.textContent).toContain('Lan Planner');
  });
});
