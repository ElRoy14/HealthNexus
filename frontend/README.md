# HealthNexus: frontend

Aplicación Angular 21 de HealthNexus. La documentación completa está en
[docs/06-frontend.md](../docs/06-frontend.md).

| Comando | Qué hace |
|---|---|
| `npm install` | Instala las dependencias (la primera vez). |
| `npm start` | Servidor de desarrollo en http://localhost:4200. Reenvía `/api` a la WebApi en http://localhost:8080, que debe estar en marcha. |
| `npm run build` | Compila para producción dentro de `../src/HealthNexus.WebApi/wwwroot`, para que la WebApi sirva la aplicación. |
| `npm test` | Ejecuta las pruebas con Vitest. |
