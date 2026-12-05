import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup } from '@angular/forms';
import { aplicarErrores, interpretarError } from './problema';

describe('interpretarError', () => {
  it('usa el detalle de una regla de negocio (422)', () => {
    const error = new HttpErrorResponse({
      status: 422,
      error: { title: 'Regla de negocio incumplida', detail: 'Dr. Ruiz no pasa consulta el lunes a las 15:00.' },
    });
    expect(interpretarError(error)).toEqual({ mensaje: 'Dr. Ruiz no pasa consulta el lunes a las 15:00.', errores: {} });
  });

  it('devuelve los errores por campo de una validación (400)', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { title: 'Los datos enviados no son válidos.', errors: { nif: ['El campo Nif es obligatorio.'] } },
    });
    expect(interpretarError(error)).toEqual({
      mensaje: 'Revisa los campos marcados.',
      errores: { nif: ['El campo Nif es obligatorio.'] },
    });
  });

  it('explica qué hacer si la API no responde', () => {
    expect(interpretarError(new HttpErrorResponse({ status: 0 })).mensaje).toContain('Comprueba que la API está en marcha');
  });
});

describe('aplicarErrores', () => {
  it('marca el error en el campo correspondiente y devuelve los que no tienen campo', () => {
    const formulario = new FormGroup({ nif: new FormControl('') });
    const sinCampo = aplicarErrores(formulario, { nif: ['Ya existe.'], $: ['JSON no válido.'] });

    expect(formulario.controls.nif.errors).toEqual({ servidor: 'Ya existe.' });
    expect(sinCampo).toEqual(['JSON no válido.']);
  });
});
