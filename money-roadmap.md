# Sysnet Money — hoja de ruta de cuatro actualizaciones

Plan de trabajo para las siguientes cuatro actualizaciones quincenales del MVP gratuito y open source. Cada actualización cubre aproximadamente 15 días; las fechas concretas se fijarán al iniciar cada ciclo. El orden es una propuesta inicial y puede ajustarse según comentarios de usuarios y defectos encontrados.

## Punto de partida

El MVP publicado permite gestionar cuentas, movimientos, categorías, beneficiarios, presupuestos, reportes, monedas, movimientos programados y lista de mercado. Los datos se guardan localmente en IndexedDB. El responsable validó exportar un respaldo en escritorio e importarlo/restaurarlo en móvil.

Durante estas cuatro actualizaciones, el objetivo es reforzar la confianza, la utilidad y la calidad del producto gratuito actual. **No se incluye sincronización con Sysnet Cloud**: al final del cuarto ciclo se evaluará por separado si conviene proponer una licencia económica para integrar la aplicación con la licencia personal de Sysnet Cloud y sincronizar dispositivos.

## Forma de trabajo para cada quincena

1. Recoger comentarios y registrar defectos, solicitudes y problemas de uso.
2. Elegir un alcance pequeño para el ciclo y definir cómo se comprobará.
3. Implementar y probar los cambios en escritorio y móvil.
4. Verificar los flujos principales y la exportación/restauración de respaldos.
5. Publicar la actualización con notas claras de cambios, límites y problemas conocidos.

## Actualización 1 — Fiabilidad y confianza en los datos

**Objetivo:** reducir el riesgo de errores y dejar claros el almacenamiento local y los respaldos.

### Pasos

1. Crear una lista de verificación de regresión para configuración inicial, cuentas, ingresos/gastos/transferencias, edición/eliminación, presupuestos, reportes y lista de mercado.
2. Añadir a la misma lista la exportación e importación de respaldo entre dispositivos; comprobar que un respaldo inválido o incompleto genere un error comprensible y no aparente una restauración exitosa.
3. Revisar los mensajes de confirmación y error de las operaciones que modifican o reemplazan datos.
4. Corregir primero los errores que impidan registrar movimientos, consultar saldos o recuperar los datos desde un respaldo.
5. Documentar para usuarios dónde se guardan los datos, cómo respaldarlos y qué sucede al cambiar de navegador o dispositivo.

### Criterio de salida

- Los flujos críticos tienen una lista de verificación repetible.
- La exportación e importación se verifican en una sesión limpia de escritorio y móvil.
- No quedan defectos conocidos que causen pérdida de datos o impidan usar una función principal sin estar documentados.

## Actualización 2 — Portabilidad y entrada de datos

**Objetivo:** facilitar el inicio y el traslado de información desde herramientas comunes, sin requerir sincronización cloud.

### Pasos

1. Recoger de usuarios ejemplos y necesidades de importación/exportación antes de cerrar el formato y las columnas.
2. Definir un alcance inicial de CSV; priorizar exportar movimientos para hojas de cálculo e intercambio manual.
3. Si la demanda y el tiempo del ciclo lo permiten, añadir importación CSV con selección de archivo, vista previa, validación de campos y resumen antes de guardar.
4. Evitar duplicados o escrituras parciales: mostrar errores por fila y exigir confirmación antes de importar.
5. Documentar el formato CSV admitido, sus límites y la diferencia entre CSV y el respaldo JSON completo.

### Criterio de salida

- La exportación CSV produce datos legibles en una hoja de cálculo y no sustituye al respaldo JSON.
- Si se incluye importación, los archivos inválidos no alteran los datos existentes y el usuario revisa un resumen antes de confirmar.

## Actualización 3 — Claridad de movimientos programados e informes

**Objetivo:** hacer más comprensible el seguimiento periódico del dinero sin prometer procesamiento automático en segundo plano.

### Pasos

1. Revisar con usuarios cómo entienden las frecuencias, fechas de vencimiento y acción para ejecutar movimientos vencidos.
2. Aclarar en la interfaz qué movimientos están pendientes y qué cambios ocurrirán antes de confirmar su ejecución.
3. Comprobar que repetir una acción no cree movimientos duplicados; corregir el comportamiento si las pruebas revelan ese riesgo.
4. Mejorar los reportes que generen confusión, especialmente selección de período, moneda de visualización y relación con las tasas cambiarias locales.
5. Añadir mensajes vacíos, errores y confirmaciones que ayuden a distinguir datos faltantes de un total realmente igual a cero.

### Criterio de salida

- El usuario puede entender y revisar los movimientos vencidos antes de registrarlos.
- Las pruebas de ejecución repetida no generan duplicados.
- Los reportes identifican claramente período y moneda y explican cualquier limitación relevante.

## Actualización 4 — Pulido, accesibilidad y evaluación de cierre

**Objetivo:** cerrar esta fase con una experiencia consistente y decidir el siguiente paso del producto con evidencia.

### Pasos

1. Recopilar y priorizar los comentarios de las tres actualizaciones previas; resolver primero problemas de navegación, comprensión y accesibilidad.
2. Revisar diseño adaptable, navegación por teclado, etiquetas de controles, contraste y mensajes de error en escritorio y móvil.
3. Hacer una pasada de regresión de las funciones principales y de la PWA instalada; verificar el comportamiento offline después de haber cargado los recursos.
4. Actualizar las instrucciones de instalación, preguntas frecuentes, privacidad, respaldo y notas de versión.
5. Resumir adopción, solicitudes frecuentes, defectos pendientes, costos y capacidad de soporte para decidir si el MVP queda estable para promoción continua.
6. Preparar una evaluación independiente de la posible integración con Sysnet Cloud: demanda de sincronización, conflictos entre dispositivos, autenticación, seguridad, privacidad, costos y condiciones de licencia. No activar ni anunciar sincronización como parte de esta actualización.

### Criterio de salida

- Las funciones anunciadas coinciden con la experiencia publicada y las limitaciones están visibles.
- Existe una lista de defectos y mejoras posteriores priorizada por impacto.
- Se toma una decisión documentada de seguir, modificar o descartar la propuesta de licencia económica e integración con Sysnet Cloud; la sincronización solo se planifica después de esa decisión.

## Después de las cuatro actualizaciones

La conversación comercial sobre una licencia económica de Sysnet Cloud se abrirá únicamente al completar esta etapa y revisar la respuesta de los usuarios. Si se aprueba explorarla, la sincronización debe diseñarse como una capacidad nueva, con reglas explícitas para conflictos, autenticación, respaldo, privacidad y recuperación de datos. Hasta entonces, Sysnet Money seguirá presentándose como una aplicación local-first con traslado manual mediante respaldo.
