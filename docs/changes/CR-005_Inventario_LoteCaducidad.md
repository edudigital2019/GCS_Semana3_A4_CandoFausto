# Solicitud de Cambio – CR-005

## Datos generales
- **ID CR:** CR-005-SEM4-CANDO-FAUSTO
- **Proyecto:** Sistema de Inventario
- **Tipo de cambio:** Funcional (alcance)
- **Solicitante:** Product Owner
- **Fecha:** 05/02/2026
- **Prioridad:** Alta

---

## Descripción del cambio
Agregar los campos obligatorios **Lote** y **Fecha de Caducidad** para los productos
clasificados como **perecibles**.  
El cambio debe reflejarse en:
- Validación de registro de productos
- Reportes del sistema
- Exportación de datos

---

## Motivo
Garantizar trazabilidad sanitaria, cumplimiento normativo y control de calidad
en productos perecibles.

---

## Elementos de configuración afectados
- Requisitos (SRS)
- Diseño (SDD)
- Código fuente
- Pruebas
- Documentación
- Reportes y exportación

---

# Análisis de Impacto

| Área | Impacto | Evidencia / Nota |
|----|----|----|
| Alcance | Cambia | Nuevos campos obligatorios |
| Tiempo | +8 horas | Desarrollo + pruebas |
| Costo | Incremento leve | Esfuerzo Dev/QA |
| Calidad | Riesgo medio | Requiere pruebas de validación |
| Arquitectura | Cambia | Modelo Producto |
| Seguridad | No afecta | Validaciones funcionales |
| Operación | Requiere despliegue | Nueva versión del sistema |

---

# Matriz de Riesgo

| Riesgo | Probabilidad | Impacto | Mitigación |
|----|----|----|----|
| Productos existentes sin lote/caducidad | Media | Alto | Permitir edición y completar datos |
| Reportes/export fallan por columnas nuevas | Media | Medio | Pruebas de exportación |
| Usuarios desconocen la obligatoriedad | Alta | Medio | Notas de versión y validaciones claras |

---

# Decisión
**APROBADO**

**Justificación:**  
El cambio mejora el control del inventario perecible y no afecta negativamente
la estabilidad del sistema.

---

# Seguimiento del Cambio

| Estado | Responsable | Evidencia |
|----|----|----|
| Registrado | PO | Documento CR |
| En análisis | Líder técnico | Impacto + riesgos |
| En implementación | Desarrollo | Rama Git + commits |
| Verificado | QA | Pruebas ejecutadas |
| Cerrado | PM | Release v1.1.0 |

---

# Trazabilidad

| CR | Artefacto | Evidencia |
|----|----|----|
| CR-005 | Requisitos | SRS_v1.md |
| CR-005 | Diseño | SDD_v1.md |
| CR-005 | Código | Commits rama CR |
| CR-005 | Pruebas | tests ejecutados |
| CR-005 | Release | Tag v1.1.0 |