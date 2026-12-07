# Sysnet Money — brief de producto y estado del MVP

Documento base de producto para Sysnet Money. Describe la experiencia del cliente, las validaciones comunicadas por el responsable y distingue las capacidades actuales de las hipótesis y planes futuros.

## Resumen del producto

**Sysnet Money** es una aplicación web progresiva (PWA), gratuita y de código abierto, para organizar las finanzas personales desde el navegador. Permite registrar cuentas, ingresos, gastos y transferencias, consultar resúmenes y reportes, definir presupuestos y llevar una lista de compras cuyo pago se puede registrar como gasto.

La aplicación está diseñada para funcionar **offline-first**: los datos financieros se guardan en IndexedDB en el navegador del usuario y las funciones actuales no dependen de una cuenta en la nube. Tras descargar y almacenar los recursos de la PWA, se puede instalar y usar en navegadores y dispositivos compatibles. La disponibilidad offline depende de que la aplicación y sus recursos ya se hayan cargado.

### Propuesta de valor de trabajo

> Organiza tus cuentas, movimientos y presupuestos en un solo lugar, con tus datos guardados localmente y acceso sin conexión después de cargar la aplicación.

### Estado del MVP

Sysnet Money se considera **completo para iniciar su promoción como MVP gratuito y open source**. El alcance actual cubre el flujo principal de finanzas personales: configurar la aplicación, registrar y consultar movimientos, organizar cuentas y categorías, seguir presupuestos, revisar reportes y exportar/restaurar datos.

La aplicación publicada fue demostrada en funcionamiento. Además, el responsable validó exitosamente el flujo de exportar un respaldo en escritorio e importarlo/restaurarlo en móvil. Esta validación confirma la portabilidad manual del archivo entre esos dispositivos; no equivale a sincronización automática ni garantiza por sí sola el comportamiento en todas las combinaciones de navegador y sistema operativo.

El estado de MVP no implica que el producto tenga integración bancaria, sincronización en la nube, recuperación automática de datos o pruebas automatizadas exhaustivas. La siguiente etapa recomendada es mejorar fiabilidad y experiencia con comentarios de usuarios, sin ocultar las limitaciones de almacenamiento local.

## Para quién podría ser útil

La interfaz y las funciones sugieren como público inicial a personas y hogares que quieren:

- Tener una vista resumida de ingresos, gastos, saldos y flujo mensual.
- Registrar manualmente sus movimientos y clasificarlos.
- Controlar gastos con límites mensuales por categoría.
- Manejar cuentas o movimientos en más de una moneda.
- Planificar compras cotidianas y asociar el gasto a una o varias cuentas al pagar.
- Conservar y respaldar sus datos sin depender de una sincronización en la nube.

Estos segmentos son hipótesis derivadas del producto. Entrevistas, analítica y validación comercial deben confirmar quién tiene mayor necesidad y qué lenguaje conecta con ese público.

## Funcionalidades presentes en el cliente

| Área | Qué permite hacer la interfaz |
| --- | --- |
| Configuración inicial | Guardar localmente nombre, correo y moneda predeterminada; crear una primera cuenta con tipo, saldo inicial y datos opcionales de institución, número y sitio web. |
| Tablero | Consultar patrimonio neto, cuentas activas, ingresos, gastos y flujo neto del mes; ver cuentas, gastos por categoría, progreso de presupuestos y movimientos recientes. Muestra hasta seis cuentas y ocho movimientos recientes. |
| Cuentas | Crear, editar y archivar cuentas; registrar tipo, moneda, saldo inicial, institución, número de cuenta, sitio web, notas y estado cerrado; consultar el saldo actual. |
| Movimientos | Registrar ingresos, gastos y transferencias entre cuentas; asignar fecha, importe, categoría, beneficiario, referencia y descripción; marcar movimientos como conciliados; editar, eliminar, filtrar por cuenta o tipo y buscar texto. |
| Categorías | Crear y organizar categorías jerárquicas de gasto, ingreso o ambos; personalizar color e icono; editar y archivar. El cliente también prepara categorías iniciales para facilitar el comienzo. |
| Beneficiarios | Mantener comercios, clientes y otras contrapartes, con categoría predeterminada y notas. Un nombre nuevo escrito al registrar un movimiento se puede guardar como beneficiario. |
| Presupuestos | Definir un límite mensual por categoría y moneda; consultar gasto, límite, saldo disponible y porcentaje de uso para el mes seleccionado. |
| Movimientos programados | Definir ingresos, gastos o transferencias con frecuencia única, diaria, semanal, quincenal, mensual, trimestral o anual, intervalo y fechas de inicio/fin. Se pueden activar, pausar, editar y archivar. |
| Reportes | Consultar flujo de caja de los últimos seis meses y distribución de gastos por categoría para el mes elegido; seleccionar moneda de visualización. |
| Monedas | Administrar código, nombre, símbolo, moneda predeterminada y una tasa de cambio local referencial frente al USD. |
| Lista de mercado | Crear productos y notas; marcar productos de la lista, anotar cantidad, precio unitario y moneda; consultar subtotales y total; asignar el pago a cuentas y registrar la compra como gasto. |
| Respaldo | Descargar un respaldo JSON e importar un archivo JSON exportado por Sysnet Money. La pantalla permite elegir si se reemplazan los datos actuales antes de importar. El responsable validó exitosamente exportar en escritorio e importar/restaurar en móvil. |
| Experiencia | Interfaz adaptable a escritorio y móvil, instalación como PWA en plataformas compatibles y selección de tema claro, oscuro o del sistema. |

### Precisiones importantes sobre algunas funciones

- **Datos y privacidad:** el cliente utiliza IndexedDB local. El respaldo es manual; no se observa en el cliente inicio de sesión ni sincronización automática entre dispositivos. El archivo de respaldo permite trasladar datos manualmente. No afirmar que los datos nunca salen del dispositivo sin revisar también el alojamiento, telemetría y políticas del producto.
- **Uso offline:** describirlo como uso sin conexión una vez que la PWA y sus recursos se hayan cargado correctamente; la primera visita/descarga requiere acceso a la aplicación. En desarrollo, el service worker no habilita el comportamiento offline de producción.
- **Programaciones:** hay una acción de “Ejecutar vencidos” en la aplicación. No presentar esto como ejecución garantizada en segundo plano: el cliente no evidencia un servicio del sistema que procese movimientos mientras la aplicación está cerrada.
- **Tipos de cambio:** las tasas son configurables localmente y referenciales; no se ve una fuente automática de cotizaciones en el cliente. No anunciar tasas en tiempo real.
- **Respaldo:** se validó satisfactoriamente la exportación en escritorio y restauración en móvil. Describir esta capacidad como traslado manual mediante archivo JSON, no como sincronización. No afirmar que cubre absolutamente todos los tipos de datos salvo que el alcance de la prueba de cada entidad se haya comprobado.
- **Conciliación:** se puede marcar un movimiento como conciliado; esto no equivale a conectar un banco o conciliar automáticamente un estado de cuenta.

## Diferenciadores que merece la pena validar

1. **Control local de los datos:** los registros se almacenan en el navegador, sin que la experiencia financiera dependa de sincronización cloud.
2. **Uso offline-first:** propuesta útil para conexiones intermitentes y para mantener el acceso tras instalar/cargar la PWA.
3. **Vista práctica de finanzas personales:** tablero, libro de movimientos, presupuestos y reportes conectados a los mismos datos.
4. **Multi-moneda configurable:** cuentas y reportes en diferentes monedas con conversión basada en tasas locales introducidas por el usuario.
5. **De la lista al registro del gasto:** capturar cantidades y precios y, al finalizar, registrar la compra contra una o varias cuentas.
6. **Portabilidad manual:** exportar e importar respaldos JSON para guardar o trasladar información.

Son ventajas observables en la implementación. La portabilidad manual entre escritorio y móvil también fue validada por el responsable. Su prioridad frente a alternativas del mercado debe confirmarse con investigación de usuarios.

## Límites: no prometer como funcionalidad actual sin verificar

El README del repositorio menciona algunas capacidades como alcance previsto, pero no todas aparecen en las pantallas actuales del cliente. En particular, no se debe dar por implementado ni publicitar sin confirmación:

- Conexión o sincronización automática con bancos.
- Sincronización cloud, colaboración familiar o acceso compartido.
- Importación automática de estados de cuenta o importación/exportación interoperable CSV, QIF u otros formatos.
- Cotizaciones de moneda automáticas o en tiempo real.
- Ejecución de movimientos programados en segundo plano con la aplicación cerrada.
- Proyecciones de flujo de caja futuro.
- Transacciones divididas (splits) o contabilidad completa por partida doble.
- Conciliación automática contra extractos bancarios.
- Funciones de banca, contabilidad empresarial, punto de venta o facturación electrónica. Los enlaces a estos productos en la navegación llevan a SYSNET Cloud; no demuestran que sean funciones de Sysnet Money.
- Cifrado de extremo a extremo, certificaciones, garantías de seguridad o recuperación de datos en servidores.

## Información comercial comprobable y pendiente

### Confirmado

- **Marca:** Sysnet Money forma parte de la familia SYSNET y se identifica como producto de **LNC PRODUCCIONES**.
- **Modelo actual:** el producto se ofrecerá gratuitamente y como software open source.
- **Distribución de código:** el repositorio declara Apache License 2.0. La marca, nombres, logotipos e identidad de SYSNET/LNC Producciones no se conceden bajo esa licencia.
- **Aplicación publicada:** [money.sysnet.app](https://money.sysnet.app) es la PWA. [money.sysnet.cloud](https://money.sysnet.cloud) figura como sitio del producto en el README; confirmar su contenido y vigencia antes de enlazarlo en comunicaciones.
- **Tecnología del cliente:** .NET 10 Blazor WebAssembly, IndexedDB y PWA.

La licencia Apache 2.0 rige el código fuente según sus términos; no concede derechos sobre las marcas ni define automáticamente los términos de operación del servicio alojado.

### Planes posteriores, aún no comprometidos

- Después de completar las cuatro actualizaciones quincenales de la [hoja de ruta](./money-roadmap.md), evaluar si conviene ofrecer una licencia económica que integre Sysnet Money con la licencia personal de Sysnet Cloud y habilite sincronización entre dispositivos.
- Esa posibilidad todavía no es una función disponible ni una decisión comercial final. Antes de anunciarla, evaluar arquitectura, seguridad, privacidad, costos de operación, licenciamiento y demanda.

### Decisiones pendientes

- Si se ofrecerá solo como PWA, también como aplicación empaquetada o mediante una tienda.
- Países, monedas, idiomas y formatos regionales prioritarios.
- Perfil prioritario: persona, hogar, profesional independiente u otro.
- Política de privacidad, tratamiento del correo de configuración inicial, analítica, telemetría, cookies y soporte.
- Compatibilidad mínima de navegadores y estrategia de soporte para pérdida de datos del almacenamiento del navegador.
- Alcance detallado de cada entidad incluida en la copia de seguridad y procedimiento recomendado de restauración.
- Canales de contacto, soporte, preguntas frecuentes, requisitos y proceso de instalación.

## Guía para construir el sitio web

### Mensaje principal sugerido para probar

**Titular:** “Tus finanzas personales, claras y bajo tu control.”

**Apoyo:** “Registra movimientos, organiza presupuestos y revisa tus gastos desde una aplicación instalable que guarda tus datos localmente y está diseñada para funcionar sin conexión.”

**Llamada a la acción:** invitar a abrir e instalar la PWA, indicando que es gratuita y open source. Explicar que los datos se guardan localmente, que el traslado entre dispositivos requiere exportar e importar un respaldo y que la sincronización automática no está disponible.

### Secciones posibles

1. Hero con propuesta de valor y acceso a la PWA.
2. Capturas del tablero, reportes y lista de mercado.
3. Recorrido de uso: crear cuenta → registrar movimientos → revisar presupuesto → respaldar datos.
4. Beneficios de almacenamiento local y modo offline, descritos con precisión.
5. Funciones agrupadas por cuentas, movimientos, presupuestos, reportes y compras.
6. Instalación en escritorio/móvil y navegadores compatibles.
7. Privacidad, almacenamiento, respaldos y límites de sincronización explicados sin ambigüedad.
8. Preguntas frecuentes, soporte y relación con SYSNET Cloud.
9. Gratuito, licencia del código, términos del servicio y límites de soporte descritos por separado.

### Preguntas de investigación de mercado

- ¿Cómo llevan hoy las personas sus gastos y qué les resulta más frustrante?
- ¿Qué nivel de confianza genera una herramienta que guarda la información en el dispositivo y qué esperan sobre sincronización automática y respaldo manual?
- ¿Qué dispositivos y navegadores utiliza el público prioritario?
- ¿Qué funciones pesan más en la decisión: offline, presupuestos, monedas, lista de compras o reportes?
- ¿Qué alternativas usan y qué propuesta diferenciadora entienden de inmediato?
- ¿Qué disposición de pago existe y qué soporte o garantías esperan a cambio?
- ¿En qué mercados es relevante una tasa cambiaria introducida manualmente frente a una cotización automática?

## Referencias del producto

- Cliente: [`src/SysnetMoney.Client`](./src/SysnetMoney.Client)
- README del proyecto: [`README.md`](./README.md)
- Manifiesto PWA: [`src/SysnetMoney.Client/wwwroot/manifest.webmanifest`](./src/SysnetMoney.Client/wwwroot/manifest.webmanifest)
- Capturas incluidas: [`src/SysnetMoney.Client/wwwroot/screenshots`](./src/SysnetMoney.Client/wwwroot/screenshots)
- Hoja de ruta de las siguientes cuatro actualizaciones: [`money-roadmap.md`](./money-roadmap.md)
