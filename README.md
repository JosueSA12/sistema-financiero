# Sistema Financiero

Aplicación web para la gestión de clientes, préstamos y cronogramas de pago. El proyecto está desarrollado con **.NET 8**, **ASP.NET Core Razor Pages**, **Entity Framework Core** y **SQL Server**.

## Objetivo

El sistema permite registrar y administrar clientes, registrar préstamos sujetos a reglas de negocio y generar el cronograma de cuotas correspondiente. La aplicación separa la presentación, la lógica de aplicación, los servicios de negocio, el dominio y la persistencia para facilitar el mantenimiento y las pruebas.

## Funcionalidades implementadas

### Gestión de clientes

- Listado de clientes activos.
- Registro de clientes.
- Validación del tipo de documento: DNI, Pasaporte o Carnet de Extranjería.
- Validación de campos obligatorios.
- Validación de documento único.
- Edición de clientes.
- Desactivación lógica de clientes.
- Restricción para no desactivar clientes que tengan préstamos activos.
- Búsqueda de clientes por número de documento.

### Gestión de préstamos

- Consulta de préstamos por DNI del cliente.
- Visualización de los datos del cliente encontrado.
- Registro de préstamos para clientes existentes y activos.
- Validación de que el cliente no tenga préstamos morosos o incumplidos.
- Registro del préstamo con estado inicial **Vigente**.
- Inicialización del saldo pendiente con el monto del préstamo.
- Consulta del detalle del préstamo.
- Soporte para préstamos personales, vehiculares, hipotecarios y de microempresa.
- Soporte para las monedas PEN y USD.
- La modalidad de pago habilitada actualmente es mensual.

### Cronograma de pagos

- Generación manual del cronograma desde el detalle del préstamo.
- Consulta de un cronograma ya generado.
- Regeneración del cronograma cuando sea necesario.
- Cálculo de cuotas, intereses, amortización y saldo pendiente.
- Ajuste de la última cuota para que el saldo final quede en cero.
- Persistencia de las cuotas asociadas al préstamo.

El flujo conserva explícitamente el paso de **Generar cronograma** después de registrar el préstamo: el registro redirige al detalle del préstamo y desde allí el usuario puede acceder a la opción para generar o consultar las cuotas.

## Reglas de negocio principales

- El monto del préstamo debe estar entre **500** y **500 000**.
- El cliente debe existir y estar activo.
- El préstamo requiere un usuario analista activo.
- El cliente no puede tener préstamos en morosidad o incumplimiento.
- La TEA debe ser mayor que 0 y menor que 1.
- El plazo y la TEA dependen del tipo de préstamo:

| Tipo de préstamo | Plazo permitido | TEA permitida |
|---|---:|---:|
| Personal | 6 a 60 meses | 10 % a 80 % |
| Vehicular | 12 a 72 meses | 8 % a 60 % |
| Hipotecario | 60 a 240 meses | 6 % a 30 % |
| Microempresa | 3 a 48 meses | Desde 15 % y menor que 100 % |

## Cálculo del cronograma

Para generar el cronograma se utilizan las siguientes fórmulas:

1. Conversión de TEA a tasa efectiva mensual:

   `TEM = (1 + TEA)^(1/12) - 1`

2. Cálculo de la cuota fija:

   `Cuota = P * i / (1 - (1 + i)^-n)`

   Donde:
   - `P` es el monto del préstamo.
   - `i` es la tasa efectiva mensual.
   - `n` es el número de cuotas.

3. Para cada cuota se calculan el interés, la amortización y el saldo pendiente. La última cuota se ajusta para amortizar exactamente el saldo restante.

## Arquitectura del proyecto

La solución está organizada en capas:

```text
SistemaFinanciero.sln
├── CapaDominio
├── CapaServicios
├── CapaPersistencia
├── CapaAplicacion
├── CapaPresentacion
└── SistemaFinancieroTests
```

### `CapaDominio`

Contiene las entidades principales (`Cliente`, `Prestamo`, `CuotaPrestamo` y `Usuario`), los enumerados del sistema y las interfaces de los repositorios.

### `CapaServicios`

Contiene la lógica de negocio del sistema, incluyendo:

- Validación y gestión de clientes.
- Registro y consulta de préstamos.
- Validación de políticas crediticias.
- Cálculo y generación de cronogramas.

### `CapaPersistencia`

Implementa el acceso a datos mediante Entity Framework Core y SQL Server. Incluye el `FinancieroDbContext` y los repositorios de clientes, préstamos y cronogramas.

### `CapaAplicacion`

Contiene los DTO, mapeadores, validadores y servicios de aplicación que conectan la presentación con los servicios de negocio.

### `CapaPresentacion`

Es la aplicación web ASP.NET Core. Utiliza Razor Pages para las pantallas de clientes, préstamos y cronogramas, además de controladores MVC para las vistas generales.

### `SistemaFinancieroTests`

Contiene pruebas unitarias con xUnit para validar la gestión de clientes, el registro de préstamos y la generación de cronogramas. Las pruebas utilizan repositorios simulados, por lo que las reglas de negocio pueden probarse sin conectarse a SQL Server.

## Tecnologías utilizadas

- .NET 8.
- ASP.NET Core Razor Pages.
- C#.
- Entity Framework Core 8.
- SQL Server.
- FluentValidation.
- Bootstrap, jQuery y JavaScript.
- xUnit.

## Requisitos previos

- SDK de .NET 8 instalado.
- SQL Server instalado y ejecutándose.
- Base de datos `BDSistemaFinanciero` creada y con las tablas requeridas por el modelo.
- Visual Studio 2022 o posterior, Visual Studio 2026, o cualquier IDE compatible con .NET 8.

## Configuración de la base de datos

La cadena de conexión se encuentra en:

```text
CapaPresentacion/appsettings.json
```

La configuración actual utiliza SQL Server con autenticación integrada:

```text
Server=PC_JOSUESA\\SQL2025;Database=BDSistemaFinanciero;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true;
```

Debe reemplazarse el servidor por el nombre de la instancia SQL Server disponible en el equipo donde se ejecute la aplicación. No se recomienda publicar credenciales reales dentro del repositorio; para otros entornos se pueden utilizar `appsettings.Development.json`, variables de entorno o Secret Manager.

## Ejecución del proyecto

Desde la carpeta raíz de la solución:

```powershell
dotnet restore
dotnet build
dotnet run --project CapaPresentacion/CapaPresentacion.csproj
```

Después de iniciar la aplicación, se debe abrir la URL indicada por ASP.NET Core en la consola. La ruta inicial está configurada para mostrar la gestión de clientes.

## Ejecución de pruebas

Para ejecutar todas las pruebas unitarias:

```powershell
dotnet test
```

Para ejecutar las pruebas de un proyecto específico:

```powershell
dotnet test SistemaFinancieroTests/SistemaFinancieroTests.csproj
```

## Flujo principal de uso

1. Registrar un cliente con sus datos obligatorios.
2. Consultar o seleccionar el cliente mediante su DNI.
3. Registrar un préstamo indicando tipo, monto, plazo, TEA, moneda y fecha de desembolso.
4. Revisar el detalle del préstamo registrado.
5. Seleccionar explícitamente **Generar cronograma**.
6. Consultar las cuotas calculadas o regenerarlas si es necesario.

## Estructura funcional de Razor Pages

- `Pages/Clientes`: alta, edición, listado y desactivación de clientes.
- `Pages/Prestamos`: registro, listado, detalle y generación de cronogramas.
- `Pages/Cronogramas`: acceso informativo a los cronogramas desde los préstamos.

## Notas de implementación

- El acceso a datos está abstraído mediante interfaces de repositorio.
- La inyección de dependencias se configura en `CapaPresentacion/Program.cs`.
- Las validaciones de creación de préstamos se realizan tanto en la capa de aplicación como en la capa de servicios, para proteger las reglas de negocio independientemente de la interfaz utilizada.
- La sesión se configura con almacenamiento en memoria y una duración de 30 minutos.
- La generación del cronograma reemplaza las cuotas existentes del préstamo para evitar duplicados.
