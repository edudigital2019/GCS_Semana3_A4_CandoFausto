\# Impacto de Cambio en el Ciclo de Desarrollo – APV



\## Cambio simulado

RNF: “El sistema debe responder en ≤ 2 segundos en búsquedas frecuentes”.



| Fase | Qué cambia | EC afectados | Riesgo | Evidencia |

|-----|-----------|--------------|--------|----------|

| Requisitos | Ajustar RNF | SRS\_v1.md | Ambigüedad | Revisión |

| Diseño | Optimizar acceso a datos | SDD\_v1.md | Cuellos botella | Diseño |

| Implementación | Optimizar consultas | src | Lentitud | Código |

| Pruebas | Pruebas de rendimiento | tests | Falso OK | Logs |

| Despliegue | Validar entorno | config | Fallos prod | Captura |

