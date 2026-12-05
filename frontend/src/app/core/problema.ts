import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';

/** Un error de la API ya interpretado para mostrarlo al usuario. */
export interface Problema {
  /** Mensaje general (el "detail" de la API, o uno propio si no hay). */
  mensaje: string;
  /** Errores por campo de un 400, con las claves del JSON ("nif", "[0].horaInicio"). */
  errores: Record<string, string[]>;
}

/**
 * Convierte cualquier error de una petición en un {@link Problema}. La API responde siempre con
 * ProblemDetails: 400 con "errors" campo por campo, 404 y 422 con "detail".
 */
export function interpretarError(error: unknown): Problema {
  if (!(error instanceof HttpErrorResponse)) {
    return { mensaje: 'Ocurrió un error inesperado en la página.', errores: {} };
  }
  if (error.status === 0) {
    return {
      mensaje: 'No se pudo conectar con el servidor. Comprueba que la API está en marcha (dotnet run --project src/HealthNexus.WebApi).',
      errores: {},
    };
  }

  const cuerpo = (error.error ?? {}) as { title?: string; detail?: string; errors?: Record<string, string[]> };
  const errores = cuerpo.errors ?? {};
  const mensaje =
    cuerpo.detail ??
    (Object.keys(errores).length > 0 ? 'Revisa los campos marcados.' : cuerpo.title) ??
    `El servidor respondió con el error ${error.status}.`;

  return { mensaje, errores };
}

/**
 * Marca en el formulario los errores que devolvió la API para cada campo, para que se muestren junto al control.
 * Devuelve los mensajes de campos que no existen en el formulario, para mostrarlos aparte.
 */
export function aplicarErrores(formulario: FormGroup, errores: Record<string, string[]>): string[] {
  const sinCampo: string[] = [];
  for (const [clave, mensajes] of Object.entries(errores)) {
    const control = formulario.get(clave);
    if (control) {
      control.setErrors({ servidor: mensajes.join(' ') });
      control.markAsTouched();
    } else {
      sinCampo.push(...mensajes);
    }
  }
  return sinCampo;
}
