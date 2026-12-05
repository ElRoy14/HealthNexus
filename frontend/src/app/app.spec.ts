import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('muestra una pestaña por cada sección', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const pestanas = [...(fixture.nativeElement as HTMLElement).querySelectorAll('.pestana')].map((a) =>
      a.textContent?.trim(),
    );
    expect(pestanas).toEqual(['Agenda', 'Pacientes', 'Médicos', 'Personal de apoyo', 'Sustituciones', 'Vacaciones']);
  });
});
