# SRS v1 — Análisis Predictivo de Ventas (APV)

## Requisitos funcionales (RF)

REQ-001 (RF): El sistema debe permitir registrar ventas (fecha, producto, cantidad, total) en una base SQL Server.  
REQ-002 (RF): El sistema debe permitir consultar un resumen de ventas (total, registros, rango de fechas).  
REQ-003 (RF): El sistema debe permitir importar ventas desde CSV (validando formato mínimo).  
REQ-004 (RF): El sistema debe ejecutar una predicción básica (modo demo) y devolver un resultado estimado.

## Requisitos no funcionales (RNF)

REQ-005 (RNF - Persistencia): El acceso a datos debe implementarse usando Entity Framework Core.  
REQ-006 (RNF - Seguridad/Trazabilidad): El repositorio no debe incluir credenciales reales;

REQ-007 (RNF - Auditoría): El sistema debe registrar en un archivo de log la fecha y usuario que ejecuta el proceso de predicción (modo demo), para permitir auditoría.

REQ-008 (RNF - Rendimiento): El sistema debe responder en ≤ 2 segundos en el 95% de las búsquedas frecuentes en todas las peticiones de consulta.



\## REQ-009 – Lote obligatorio en productos perecibles

Cuando un producto sea marcado como perecible, el sistema debe exigir

el ingreso del campo Lote.



\## REQ-010 – Fecha de caducidad obligatoria en productos perecibles

Para productos perecibles, el campo Fecha de Caducidad es obligatorio

y no puede ser anterior a la fecha actual.



\## REQ-011 – Inclusión en reportes y exportación

Los campos Lote y Fecha de Caducidad deben incluirse en todos los

reportes y exportaciones de productos perecibles.

