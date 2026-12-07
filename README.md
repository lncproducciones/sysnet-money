<p align="center">
  <img src="https://prepanel.lncproducciones.com/apps/logo-sysnet-web.png" alt="Logo oficial de la familia SYSNET" width="180" />
</p>

# Sysnet Money

<img src="https://money.sysnet.app/screenshots/sysnet-money-main-desktop.png" alt="Pantalla principal de Sysnet Money" />

Aplicación **PWA *offline-first*** de finanzas personales y control de gastos de la familia **SYSNET**, desarrollada con **.NET 10 Blazor WebAssembly**, **CoreUI** e **IndexedDB**.

## Enlaces del proyecto

- **Sitio web del producto:** [https://www.sysnet.cloud/money](https://www.sysnet.cloud/money)
- **Aplicación PWA:** [https://money.sysnet.app](https://money.sysnet.app)
- **Organización:** [LNC PRODUCCIONES](https://www.lncproducciones.com)

## Principios de diseño

- **Offline-first real:** Toda la información financiera se almacena y procesa localmente en el navegador mediante **IndexedDB**, sin requerir conexión ni servicios remotos para funcionar.
- **PWA instalable y responsiva:** Pensada para usarse en escritorio y dispositivos móviles, con diseño adaptable e integración en catálogos y tiendas PWA.
- **Interfaz con CoreUI:** Navegación lateral, soporte de temas claros/oscuros y componentes pensados para tablas, tarjetas y reportes financieros.
- **Ecosistema SYSNET:** Parte de la familia **SYSNET** de **LNC PRODUCCIONES**, con base preparada para evolucionar e integrarse con el ecosistema **Sysnet Cloud**.

## Módulos y funcionalidades

- **Cuentas y multi-moneda:** Gestión de cuentas corrientes, ahorros, efectivo, billeteras/plataformas, tarjetas de crédito, préstamos e inversiones, con soporte multi-moneda y tasas de cambio configurables.
- **Libro mayor y movimientos:** Registro de ingresos, gastos, transferencias entre cuentas, referencias y conciliación de movimientos.
- **Categorías, beneficiarios y presupuestos:** Estructura jerárquica de categorías y subcategorías, administración de comercios/beneficiarios y seguimiento de límites presupuestarios mensuales.
- **Movimientos programados y flujo de caja:** Recurrencias, vencimientos y reportes visuales de flujo de caja y distribución de gastos.
- **Lista de mercado:** Planificación de compras, registro de cantidades, precios unitarios y monedas en tienda, y asentamiento directo del gasto en el libro mayor.
- **Respaldo local (JSON):** Exportación e importación de datos locales en formato JSON para respaldo o traslado entre dispositivos.

## Desarrollo y compilación

El proyecto está construido como una aplicación cliente en **.NET 10 (Blazor WebAssembly)** servida como contenido estático (por ejemplo, desde `wwwroot` tras publicar el paquete cliente):

```bash
dotnet restore
dotnet build -c Release
dotnet publish -c Release