import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { hoyIso } from './fechas';
import { LONGITUDES as L } from './modelos';

/**
 * Controles de los datos personales, con las mismas reglas de formato que la API (obligatorios y longitudes).
 * Comprobarlas aquí da una respuesta inmediata; la API las vuelve a comprobar de todos modos.
 */
export function controlesPersona(fb: NonNullableFormBuilder) {
  const texto = (maximo: number) => fb.control('', [Validators.required, Validators.maxLength(maximo)]);
  return {
    nombre: texto(L.nombre),
    nif: texto(L.nif),
    numeroSeguridadSocial: texto(L.numeroSeguridadSocial),
    telefono: texto(L.telefono),
    direccion: texto(L.direccion),
    codigoPostal: texto(L.codigoPostal),
  };
}

/** Datos personales más los propios de un empleado: residencia, fecha de ingreso y salario. */
export function controlesEmpleado(fb: NonNullableFormBuilder) {
  return {
    ...controlesPersona(fb),
    municipio: fb.control('', [Validators.required, Validators.maxLength(L.municipio)]),
    provincia: fb.control('', [Validators.required, Validators.maxLength(L.provincia)]),
    fechaIngreso: fb.control(hoyIso(), Validators.required),
    salario: fb.control(0, [Validators.required, Validators.min(0)]),
  };
}
