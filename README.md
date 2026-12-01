# TiendaTech · Front Blazor de commerce-app

Tienda web para el cliente del e-commerce **commerce-app**, desarrollada con **Blazor Web App (.NET 10, C#)**.
Consume la API RESTful del backend JHipster y cubre el proceso de compra completo: catálogo, registro e inicio de sesión,
carrito, checkout, pago y seguimiento de pedidos.

> Curso: Desarrollo de Servicios Web
> Repositorio del front: `<<ENLACE DEL REPOSITORIO FRONT>>`
> Repositorio del backend (requerido): `<<ENLACE DEL REPOSITORIO BACKEND>>`

---

## Contenido

1. [Tecnologías](#tecnologías)
2. [Requisitos](#requisitos)
3. [Instalación y ejecución](#instalación-y-ejecución)
4. [Configuración](#configuración)
5. [Arquitectura](#arquitectura)
6. [Estructura del proyecto](#estructura-del-proyecto)
7. [Páginas](#páginas)
8. [Componentes y servicios](#componentes-y-servicios)
9. [Flujo de compra](#flujo-de-compra)
10. [Endpoints consumidos](#endpoints-consumidos)
11. [Ver las llamadas a la API](#ver-las-llamadas-a-la-api)
12. [Usuarios de prueba](#usuarios-de-prueba)
13. [Capturas](#capturas)
14. [Equipo](#equipo)

---

## Tecnologías

| Tecnología | Uso |
|---|---|
| .NET 10 · C# | Lenguaje y plataforma |
| Blazor Web App (Interactive Server) | Componentes Razor ejecutados en el servidor, UI en tiempo real por SignalR |
| HttpClient tipado (`IHttpClientFactory`) | Consumo de la API REST |
| ProtectedLocalStorage | Token JWT guardado cifrado en el navegador |
| Bootstrap 5.3 · Bootstrap Icons | Estilos y diseño responsive (CDN) |
| DataAnnotations (`[Required]`, `[EmailAddress]`, `[RegularExpression]`...) | Validación de formularios |

No usa paquetes NuGet adicionales: todo viene incluido en .NET 10.

---

## Requisitos

- **.NET SDK 10** (`dotnet --list-sdks`)
- **Backend commerce-app** corriendo en `http://localhost:9999` con la base poblada (ver el README del backend: `.\mvnw` y `poblar-bd.ps1`)

---

## Instalación y ejecución

```powershell
git clone <<ENLACE DEL REPOSITORIO FRONT>> TiendaTech
cd TiendaTech
dotnet run
```

Abrir **http://localhost:5080**.

Orden de arranque:
1. Docker Desktop abierto.
2. Backend: `.\mvnw` en `commerce-app` → `Application 'commerceApp' is running!`
3. Front: `dotnet run` en `TiendaTech`.

---

## Configuración

`appsettings.json`

```json
{
  "Api": { "BaseUrl": "http://localhost:9999/" }
}
```

| Archivo | Para qué |
|---|---|
| `appsettings.json` | URL del backend (`Api:BaseUrl`) y niveles de log |
| `Properties/launchSettings.json` | Puerto del front (`http://localhost:5080`) y entorno `Development` |
| `Program.cs` | Registro de servicios: componentes interactivos, `Sesion`, `ApiClient` y traza de llamadas |

---

## Arquitectura

```
Navegador ──WebSocket (_blazor)──► Servidor Blazor :5080 ──HTTP + JWT──► API JHipster :9999 ──► PostgreSQL
            (eventos y cambios de UI)     ApiClient / Sesion                 /api/tienda/**
```

- Modo **Interactive Server** sin prerenderizado: los componentes se ejecutan en el servidor y el navegador recibe solo los cambios de la interfaz.
- Las llamadas a la API salen **del servidor Blazor**, no del navegador. Por eso el backend no necesita CORS y el token no viaja en las peticiones del navegador.
- Capas del front:
  - **Pages:** pantallas con ruta (`@page`).
  - **Shared:** componentes reutilizables.
  - **Security:** sesión JWT (`AuthenticationStateProvider`), protección de rutas y reloj de sesión.
  - **Services:** acceso a la API, autenticación, notificaciones y formatos.
  - **Models:** DTOs y formularios, una clase por archivo.

---

## Estructura del proyecto

```
TiendaTech/
├─ Program.cs                     Arranque y registro de servicios
├─ appsettings.json               URL del backend
├─ Properties/launchSettings.json Puerto 5080
├─ Settings.cs                    Duración de la sesión (30 min)
├─ Components/
│  ├─ App.razor                   Documento HTML, estilos y modo de renderizado
│  ├─ Routes.razor                Enrutador (RouteGuard) y página 404
│  ├─ _Imports.razor              using comunes
│  ├─ Layout/                     MainLayout y NavMenu (categorías, búsqueda, cuenta, carrito)
│  ├─ Pages/                      Pantallas (ver tabla)
│  ├─ Shared/                     Componentes reutilizables
│  ├─ Security/                   JwtAuthenticationStateProvider, RouteGuard, RedirectToLogin,
│  │                              SessionTimeoutMonitor, [RequiereSesion]
│  ├─ Services/                   ApiClient, ApiException, AuthService, Notificaciones,
│  │                              Formato, LogApiHandler
│  └─ Models/                     DTOs (records) y formularios con validaciones, un archivo por clase
└─ wwwroot/
   ├─ app.css                     Estilos propios
   ├─ favicon.svg
   └─ Image/Productos/            Imágenes del catálogo (referenciadas por el seed del backend)
```

---

## Páginas

| Página | Ruta | Acceso | Descripción |
|---|---|---|---|
| Home | `/` | Público | Categorías, ofertas destacadas y novedades |
| Catalogo | `/catalogo` | Público | Filtros por categoría, marca, ofertas, búsqueda (`q`), orden y paginación por query string |
| ProductoPagina | `/producto/{slug}` | Público | Galería, precio de lista y oferta, stock online y por tienda, especificaciones, reseñas, agregar al carrito |
| Login | `/login` | Público | Inicio de sesión (JWT) |
| Registro | `/registro` | Público | Alta de cliente con validaciones e inicio de sesión automático |
| Carrito | `/carrito` | Cliente | Selección de ítems, cantidades, guardar para después, eliminar, subtotal |
| Checkout | `/checkout` | Cliente | Delivery o recojo en tienda, dirección o tienda, boleta o factura (RUC), cupón, observaciones y resumen |
| Pago | `/pago/{id}` | Cliente | Cuenta regresiva de 30 minutos y métodos de pago (pasarela simulada) |
| MisPedidos | `/mis-pedidos` | Cliente | Listado con estado, total y acceso a pagar los pendientes |
| PedidoPagina | `/mis-pedidos/{id}` | Cliente | Productos, seguimiento (historial), totales, entrega, pagos y comprobantes |
| MiCuenta | `/mi-cuenta` | Cliente | Perfil, direcciones y datos de facturación |
| NoEncontrado | `/no-encontrado` | Público | Página 404 |

Las páginas de cliente redirigen a `/login?volver=...` si no hay sesión y vuelven a la página original después de ingresar.

---

## Componentes y servicios

### Componentes reutilizables (`Components/Shared`)

| Componente | Uso |
|---|---|
| `TarjetaProducto` | Tarjeta del catálogo: imagen, marca, nombre, estrellas y precio |
| `Precio` | Precio con oferta, porcentaje de descuento y precio anterior |
| `Estrellas` | Calificación de 1 a 5 con medias estrellas |
| `EstadoBadge` | Estado del pedido, pago, envío o comprobante con su color |
| `Alerta` | Mensajes de error, éxito o información |
| `ImagenProducto` | Imagen con marcador cuando no existe o falla la carga |
| `FormDireccion` | Alta de dirección con selector de distrito (ubigeo) |
| `FormFacturacion` | Alta de RUC para factura |
| `CuentaRegresiva` | Tiempo restante para pagar un pedido |
| `SeguimientoPedido` | Línea de tiempo con los estados del pedido |
| `Toasts` | Notificaciones emergentes |
| `Esqueleto` | Marcadores de carga mientras llegan los datos |

### Servicios (`Components/Services`)

| Servicio | Responsabilidad |
|---|---|
| `ApiClient` | Cliente HTTP tipado. Agrega el token, convierte las respuestas a DTOs y traduce los errores (`mensaje`, `fieldErrors`, 401) a `ApiException` con un texto claro |
| `AuthService` | Login (`/api/authenticate` + `/api/account`) y cierre de sesión |
| `Notificaciones` | Cola de notificaciones emergentes (toasts) |
| `Formato` | Moneda (S/), fechas en hora de Lima, nombres y colores de estados |
| `LogApiHandler` | En Development registra en la consola cada llamada a la API |

### Seguridad (`Components/Security`)

| Clase | Responsabilidad |
|---|---|
| `JwtAuthenticationStateProvider` | Estado de la sesión: token, usuario, roles del JWT y vencimiento; se guarda cifrado en el navegador |
| `RouteGuard` | Exige sesión en las páginas marcadas con `[RequiereSesion]` |
| `SessionTimeoutMonitor` | Reloj de sesión en el menú; al llegar a cero cierra la sesión |

### Modelos (`Components/Models`)

Un archivo por clase: records de respuesta de la API (`ProductoCard`, `PedidoDetalle`, `CarritoDto`...) y clases de formulario con `DataAnnotations` (`LoginForm`, `RegistroForm`, `CheckoutForm`...).

---

## Flujo de compra

1. **Catálogo:** el cliente busca y filtra productos (sin iniciar sesión).
2. **Producto:** revisa el detalle y lo agrega al carrito. Si no tiene sesión, se le pide ingresar o registrarse.
3. **Carrito:** elige qué ítems comprar (solo los seleccionados pasan al checkout) y puede guardar otros para después.
4. **Checkout:** elige delivery (dirección) o recojo (tienda), boleta o factura (RUC) y aplica un cupón. El resumen se recalcula en el backend.
5. **Confirmar:** se crea el pedido en `PENDIENTE_PAGO` y se reserva el stock por **30 minutos**.
6. **Pago:** con la cuenta regresiva visible, elige el método (tarjeta, Yape, Plin, transferencia, PagoEfectivo). La pasarela es simulada: no se piden datos de tarjeta.
7. **Mis pedidos:** el pedido queda `PAGADO` con su comprobante. Si no se paga a tiempo, el backend lo pasa a `EXPIRADO` y los productos vuelven al carrito.

---

## Endpoints consumidos

| Pantalla | Endpoints |
|---|---|
| Layout / Home / Catálogo | `GET /api/tienda/publico/categorias`, `/marcas`, `/productos` |
| Producto | `GET /api/tienda/publico/productos/{slug}` · `POST /api/tienda/carrito/items` |
| Login / Registro | `POST /api/authenticate` · `GET /api/account` · `POST /api/tienda/publico/registro` |
| Carrito | `GET /api/tienda/carrito` · `PUT` / `DELETE /api/tienda/carrito/items/{id}` |
| Checkout | `GET /api/tienda/perfil`, `/direcciones`, `/facturacion`, `/publico/tiendas`, `/publico/ubigeos` · `POST /api/tienda/checkout/resumen`, `/checkout`, `/direcciones`, `/facturacion` |
| Pago | `GET /api/tienda/pedidos/{id}` · `POST /api/tienda/pedidos/{id}/pago` |
| Mis pedidos | `GET /api/tienda/pedidos`, `/pedidos/{id}` |

La documentación completa de la API, con ejemplos y códigos de error, está en el README del backend.

---

## Ver las llamadas a la API

Como las llamadas salen del servidor Blazor, **no aparecen en F12 → Network** (ahí solo se ve el WebSocket `_blazor`).
En `Development`, `LogApiHandler` las muestra en la consola de `dotnet run`:

```
info: TiendaTech.Components.Services.LogApiHandler[0]
      API POST http://localhost:9999/api/tienda/carrito/items -> 200 (38 ms)
        request : {"productoId":104012,"cantidad":1}
        response: {"items":[...],"cantidadSeleccionada":1,"subtotalSeleccionado":849.00}
```

El cuerpo del login se oculta y el token no se registra.

---

## Usuarios de prueba

| Usuario | Contraseña | Descripción |
|---|---|---|
| `jorge.gonzales@example.com` | `user` | Cliente del seed con historial de pedidos |
| cualquier `<login>@example.com` del seed | `user` | Clientes del seed |
| (registro desde la web) | la que elijas | Cliente nuevo, carrito vacío |

Cupón vigente para probar: `BIENVENIDA10` (10 % desde S/ 100).

---

## Capturas

| Pantalla | Captura |
|---|---|
| Inicio | `<<docs/inicio.png>>` |
| Catálogo | `<<docs/catalogo.png>>` |
| Producto | `<<docs/producto.png>>` |
| Carrito | `<<docs/carrito.png>>` |
| Checkout | `<<docs/checkout.png>>` |
| Pago | `<<docs/pago.png>>` |
| Mis pedidos | `<<docs/mis-pedidos.png>>` |

Para mostrarlas, guárdalas en una carpeta `docs/` y reemplaza cada celda por `![Inicio](docs/inicio.png)`.

---

## Equipo

| Integrante | Rol | Responsabilidades |
|---|---|---|
| Lucio Calderón Cáceres | Jefe de proyecto y analista de negocio | Alcance, reglas de negocio, incorporación del feedback del docente, coordinación y revisión de entregables |
| Jairo Aranya Haman | Arquitecto y modelador de datos | Modelo JDL, generación con JHipster, PostgreSQL/Docker, Liquibase, configuración (`ajustes.ps1`) y diagrama E-R |
| Gino Llanes Calero | Desarrollador backend | API de tienda (`VentaResource`, `VentaService`), validaciones, manejo de errores, job de expiración y datos de prueba |
| Esteffen Medina Silva | Desarrollador frontend | Front Blazor: layout, páginas, componentes, integración con la API y sesión JWT |
| Edwin Cristhian Huertas Arriaga | QA y documentación | Colección Postman y pruebas, README, informe técnico y repositorios en GitHub |
