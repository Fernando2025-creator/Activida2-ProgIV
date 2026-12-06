# Actividad 2 — Patrones de diseño

Implementación en **ASP.NET Core MVC** de tres problemas de diseño, cada uno resuelto con un
patrón distinto: **Factory Method**, **Adapter** y **Strategy**. El proyecto incluye pantallas
ejecutables para demostrar cada solución, la base de datos restaurada con Entity Framework Core
y el informe técnico con la justificación y los diagramas de clases.

Repositorio: <https://github.com/Fernando2025-creator/Activida2-ProgIV>

**Demostración en línea (GitHub Pages):** <https://fernando2025-creator.github.io/Activida2-ProgIV/>

> La demostración publicada en GitHub Pages es estática: reproduce las pantallas con sus
> resultados ya calculados. Para usar los formularios y el CRUD contra SQL Server hay que
> ejecutar el proyecto localmente (ver sección 7).

---

## 1. Objetivo

Resolver de forma individual tres casos de implementación aplicando un patrón de diseño
diferente en cada uno:

1. Identificar el problema de diseño.
2. Elegir y justificar el patrón.
3. Implementar y demostrar el funcionamiento.
4. Documentar el diagrama de clases de cada solución.

---

## 2. Tecnologías utilizadas

| Tecnología | Versión / detalle |
|---|---|
| SDK de .NET | 10.0.401 |
| Framework | `net10.0` |
| ASP.NET Core | MVC + Razor Views |
| Entity Framework Core | 10.0.15 |
| Base de datos | SQL Server LocalDB — `PersonasDb` |
| Herramienta EF | `dotnet-ef` 10.0.15 |
| UI | Bootstrap 5 |
| Informe | LaTeX (`informe.tex`) + PDF compilado |

---

## 3. Patrones implementados

| Problema | Patrón | Categoría | Código | Pantalla |
|---|---|---|---|---|
| 1. Factura o recibo según el cliente | **Factory Method** | Creacional | `progrClase4/Patrones/FactoryMethod` | `/Comprobantes` |
| 2. Adaptación de la pasarela del banco | **Adapter** | Estructural | `progrClase4/Patrones/Adapter` | `/Pagos` |
| 3. Descuentos según el tipo de cliente | **Strategy** | De comportamiento | `progrClase4/Patrones/Strategy` | `/Descuentos` |

### Problema 1 — Factory Method

`Caja.Cobrar(Venta)` trabaja únicamente con `IComprobante`. Cada subclase de `Caja` decide qué
comprobante crear mediante el método fábrica `Crear()`:

- `CajaConNit` → `Factura`
- `CajaSinNit` → `Recibo`
- `CajaNotaCredito` → `NotaCredito`

La nota de crédito se agregó sin modificar `Caja.Cobrar`, demostrando el principio
abierto/cerrado.

### Problema 2 — Adapter

El sistema espera `IPasarelaPago`, que trabaja en **bolivianos** y devuelve `bool`. La biblioteca
del banco `BancoQrSdk` recibe **centavos** (`long`) y devuelve un **código entero**.

- `BancoQrAdapter` convierte Bs → centavos y código → `bool`.
- `BancoTransferenciaAdapter` adapta un segundo SDK que recibe `double` y devuelve texto.

Cambiar de banco solo requiere escribir otro adaptador; el controlador no se modifica.

### Problema 3 — Strategy

Cada regla de descuento implementa `IDescuento`. `Venta` recibe la estrategia desde fuera y solo
ejecuta `Aplicar(subtotal)`:

- `SinDescuento`
- `DescuentoClienteFrecuente` (5 %)
- `DescuentoMayorista` (10 %)
- `DescuentoPromocion` (15 %)
- `DescuentoEmpleado` (20 %)

Una promoción nueva es una clase nueva; `Venta` no cambia.

---

## 4. Estructura del proyecto

```text
Activida2-ProgIV/
├── progrClase4.slnx
├── informe.tex
├── informe.pdf
├── problema1.png
├── problema2.png
├── problema3.png
├── README.md
├── docs/                (demostración estática para GitHub Pages)
└── progrClase4/
    ├── progrClase4.csproj
    ├── Program.cs
    ├── Controllers/
    │   ├── HomeController.cs
    │   ├── PersonasController.cs
    │   ├── ComprobantesController.cs
    │   ├── PagosController.cs
    │   └── DescuentosController.cs
    ├── Data/
    │   └── AppDbContext.cs
    ├── Infrastructure/
    │   └── FlexibleDecimalModelBinder.cs
    ├── Migrations/
    │   ├── 20261206060205_Inicial.cs
    │   ├── 20261206060205_Inicial.Designer.cs
    │   └── AppDbContextModelSnapshot.cs
    ├── Models/
    │   └── Persona.cs
    ├── Patrones/
    │   ├── FactoryMethod/
    │   ├── Adapter/
    │   └── Strategy/
    ├── ViewModels/
    ├── Views/
    └── wwwroot/
```

---

## 5. Requisitos

- .NET SDK 10.
- SQL Server LocalDB o SQL Server con autenticación de Windows.
- Herramienta `dotnet-ef` (solo para migraciones):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

La cadena de conexión se encuentra en `progrClase4/appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PersonasDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

---

## 6. Restauración de la base de datos

Desde la raíz del repositorio:

```powershell
dotnet restore progrClase4.slnx
dotnet ef database update --project progrClase4 --startup-project progrClase4
```

Esto crea la base `PersonasDb` y aplica la migración `20261206060205_Inicial`, que incluye la
tabla `Personas` con los campos `Id`, `Nombre`, `Apellido` y `FechaNacimiento`.

---

## 7. Ejecución

```powershell
dotnet run --project progrClase4
```

Luego abrir:

- Inicio: <http://localhost:5248/>
- Problema 1: <http://localhost:5248/Comprobantes>
- Problema 2: <http://localhost:5248/Pagos>
- Problema 3: <http://localhost:5248/Descuentos>
- Personas (CRUD + base de datos): <http://localhost:5248/Personas>

---

## 8. Demostración

**Demostración en línea:** <https://fernando2025-creator.github.io/Activida2-ProgIV/>

### Problema 1 — Factory Method

![Problema 1](problema1.png)

### Problema 2 — Adapter

![Problema 2](problema2.png)

### Problema 3 — Strategy

![Problema 3](problema3.png)

---

## 9. Informe

El informe contiene:

- Identificación del problema de diseño de cada caso.
- Justificación del patrón elegido y comparación con alternativas.
- Fragmentos de la implementación.
- Capturas de la solución en ejecución.
- Diagramas de clases UML de las tres soluciones.
- Proceso de actualización del proyecto y restauración de la base de datos.

Archivos:

- `informe.tex` — fuente LaTeX.
- `informe.pdf` — documento compilado.

Para recompilar el informe:

```powershell
pdflatex informe.tex
pdflatex informe.tex
```

---

## 10. Verificación realizada

- `dotnet build` → **0 errores, 0 advertencias**.
- Rutas `/`, `/Comprobantes`, `/Pagos`, `/Descuentos` y `/Personas` → HTTP **200**.
- Base de datos `PersonasDb` restaurada y migración `Inicial` aplicada.
- CRUD de personas probado contra SQL Server LocalDB.
- Capturas generadas desde la aplicación en ejecución.

---

## 11. Autor

Trabajo individual de **Programación IV**.

GitHub: [Fernando2025-creator](https://github.com/Fernando2025-creator)
