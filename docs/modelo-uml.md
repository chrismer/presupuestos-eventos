# Modelo de dominio en UML

Refleja el código de `Presupuestos/Models` y `Presupuestos/Common` tal como está implementado.

## Convenciones

- Visibilidad: `+` public, `-` private, `#` protected, `~` internal (visible sólo dentro del proyecto).
- Atributos y propiedades: `nombre: Tipo`. Métodos: `nombre(parámetro: Tipo): TipoRetorno`.
- `{readOnly}`: propiedad `{ get; private set; }` o de sólo `get` (nadie de afuera la modifica), o campo `readonly`.
- `{abstract}`: clase o método abstracto. `{static}`: miembro estático.
- `Tipo?`: referencia que puede ser null (multiplicidad 0..1).
- Los miembros heredados no se repiten en las subclases; sí se listan los métodos que la subclase sobreescribe.
- Los constructores se escriben con el nombre de la clase y sin tipo de retorno.

## Common

### NegocioException

Namespace `Presupuestos.Common.Excepciones`.

```
NegocioException
------------------------------------------------------------
+ NegocioException(mensaje: string)
+ NegocioException(mensaje: string, causa: Exception)
```

### FormatoMoneda

Namespace `Presupuestos.Common`.

```
FormatoMoneda {static}
------------------------------------------------------------
- CulturaArgentina: CultureInfo {static} {readOnly}
------------------------------------------------------------
+ Formatear(monto: decimal): string {static}
```

### Paleta

Namespace `Presupuestos.Common`. Constantes (`const`, implícitamente estáticas).

```
Paleta {static}
------------------------------------------------------------
+ Acento: string = "#1F4E79" {static} {readOnly}
+ AcentoSuave: string = "#DCE6F1" {static} {readOnly}
+ FilaAlterna: string = "#F5F7FA" {static} {readOnly}
+ Borde: string = "#D0D7E2" {static} {readOnly}
+ Texto: string = "#222222" {static} {readOnly}
+ Blanco: string = "#FFFFFF" {static} {readOnly}
```

## Models

Namespace `Presupuestos.Models`.

### Entidad

Base de todo lo que guarda un repositorio. `Cliente`, `Presupuesto`, `Salon`, `TipoMenuBase`, `TipoMenuEspecial` e
`ItemFacturable` heredan `Id` y `AsignarId` de esta clase, y no los repiten.

```
Entidad {abstract}
------------------------------------------------------------
+ Id: int {readOnly}
------------------------------------------------------------
+ AsignarId(id: int): void
```

### EstadoPresupuesto

```
«enumeration»
EstadoPresupuesto
------------------------------------------------------------
Pendiente
Aprobado
Rechazado
Vencido
```

### TipoInvitado

```
«enumeration»
TipoInvitado
------------------------------------------------------------
Adulto
Nino
```

### Cliente

```
Cliente
------------------------------------------------------------
+ Nombre: string {readOnly}
+ Apellido: string {readOnly}
+ Email: string {readOnly}
+ Telefono: string {readOnly}
------------------------------------------------------------
+ Cliente(nombre: string, apellido: string, email: string, telefono: string)
+ NombreCompleto(): string
```

### Evento

```
Evento
------------------------------------------------------------
+ FechaEvento: DateTime {readOnly}
+ HoraInicio: TimeOnly {readOnly}
+ DuracionHoras: int {readOnly}
+ CantidadAdultos: int {readOnly}
+ CantidadNinos: int {readOnly}
+ Salon: Salon {readOnly}
------------------------------------------------------------
+ Evento(fechaEvento: DateTime, horaInicio: TimeOnly, duracionHoras: int, cantidadAdultos: int, cantidadNinos: int, salon: Salon)
+ ActualizarInvitados(nuevosAdultos: int, nuevosNinos: int): void
+ CalcularTotalInvitados(): int
+ Inicio(): DateTime
+ Fin(): DateTime
+ SeSuperponeCon(otro: Evento): bool
- ValidarCantidades(adultos: int, ninos: int): void {static}
```

### Salon

```
Salon
------------------------------------------------------------
+ Nombre: string {readOnly}
+ CostoBase: decimal {readOnly}
+ CapacidadMaxima: int {readOnly}
------------------------------------------------------------
+ Salon(nombre: string, costoBase: decimal, capacidadMaxima: int)
+ AdmiteInvitados(cantidad: int): bool
```

### TipoMenuBase

```
TipoMenuBase
------------------------------------------------------------
+ Nombre: string {readOnly}
+ CostoUnitarioAdulto: decimal {readOnly}
+ CostoUnitarioNino: decimal {readOnly}
+ UltimaFechaActualizacion: DateOnly {readOnly}
------------------------------------------------------------
+ TipoMenuBase(nombre: string, costoUnitarioAdulto: decimal, costoUnitarioNino: decimal)
+ Reconstruir(id: int, nombre: string, costoUnitarioAdulto: decimal, costoUnitarioNino: decimal, ultimaFechaActualizacion: DateOnly): TipoMenuBase {static}
+ ActualizarCostos(nuevoAdulto: decimal, nuevoNino: decimal): void
+ CostoPara(tipoInvitado: TipoInvitado): decimal
- ValidarCostos(costoAdulto: decimal, costoNino: decimal): void {static}
```

### TipoMenuEspecial

```
TipoMenuEspecial
------------------------------------------------------------
+ Nombre: string {readOnly}
+ CostoUnitarioAdulto: decimal {readOnly}
+ CostoUnitarioNino: decimal {readOnly}
------------------------------------------------------------
+ TipoMenuEspecial(nombre: string, costoUnitarioAdulto: decimal, costoUnitarioNino: decimal)
+ CostoPara(tipoInvitado: TipoInvitado): decimal
```

### IFacturable

```
«interface»
IFacturable
------------------------------------------------------------
+ CalcularSubtotal(evento: Evento): decimal
+ GenerarDescripcion(): string
```

### ItemFacturable

```
ItemFacturable {abstract}
------------------------------------------------------------
+ TituloItem: string {readOnly}
------------------------------------------------------------
# ItemFacturable(tituloItem: string)
+ CalcularSubtotal(evento: Evento): decimal {abstract}
+ GenerarDescripcion(): string {abstract}
```

### ItemLugar

```
ItemLugar
------------------------------------------------------------
+ NombreSalon: string {readOnly}
+ CostoItem: decimal {readOnly}
------------------------------------------------------------
+ ItemLugar(tituloItem: string, nombreSalon: string, costoItem: decimal)
+ CalcularSubtotal(evento: Evento): decimal
+ GenerarDescripcion(): string
```

### ItemServicioAdicional

```
ItemServicioAdicional
------------------------------------------------------------
+ DetalleServicio: string {readOnly}
+ CostoItem: decimal {readOnly}
------------------------------------------------------------
+ ItemServicioAdicional(tituloItem: string, detalleServicio: string, costoItem: decimal)
+ CalcularSubtotal(evento: Evento): decimal
+ GenerarDescripcion(): string
```

### ItemMenu

```
ItemMenu
------------------------------------------------------------
- menusEspeciales: List<MenuEspecialSolicitado> {readOnly}
+ MenuBase: TipoMenuBase {readOnly}
+ PrecioAdulto: decimal {readOnly}
+ PrecioNino: decimal {readOnly}
+ MenusEspeciales: IReadOnlyList<MenuEspecialSolicitado> {readOnly}
------------------------------------------------------------
+ ItemMenu(tituloItem: string, menuBase: TipoMenuBase)
+ Reconstruir(tituloItem: string, menuBase: TipoMenuBase, precioAdulto: decimal, precioNino: decimal, menusEspeciales: IEnumerable<MenuEspecialSolicitado>): ItemMenu {static}
+ AgregarMenuEspecial(m: MenuEspecialSolicitado): void
+ QuitarMenuEspecial(m: MenuEspecialSolicitado): void
+ CalcularSubtotal(evento: Evento): decimal
+ GenerarDescripcion(): string
- ContarEspeciales(tipo: TipoInvitado): int
- CalcularSubtotalBase(evento: Evento): decimal
- CalcularSubtotalEspeciales(): decimal
```

### MenuEspecialSolicitado

```
MenuEspecialSolicitado
------------------------------------------------------------
+ Tipo: TipoMenuEspecial {readOnly}
+ TipoInvitado: TipoInvitado {readOnly}
+ Cantidad: int {readOnly}
+ PrecioUnitario: decimal {readOnly}
------------------------------------------------------------
+ MenuEspecialSolicitado(tipo: TipoMenuEspecial, tipoInvitado: TipoInvitado, cantidad: int)
+ Reconstruir(tipo: TipoMenuEspecial, tipoInvitado: TipoInvitado, cantidad: int, precioUnitario: decimal): MenuEspecialSolicitado {static}
+ CalcularSubtotal(): decimal
~ SumarCantidad(cantidad: int): void
```

### Presupuesto

```
Presupuesto
------------------------------------------------------------
- items: List<IFacturable> {readOnly}
+ NumeroPresupuesto: string {readOnly}
+ FechaConfeccion: DateTime {readOnly}
+ Estado: EstadoPresupuesto {readOnly}
+ Cliente: Cliente? {readOnly}
+ Evento: Evento {readOnly}
+ RutaPdf: string? {readOnly}
------------------------------------------------------------
+ Presupuesto(numeroPresupuesto: string, cliente: Cliente?, evento: Evento)
+ Reconstruir(id: int, numeroPresupuesto: string, fechaConfeccion: DateTime, estado: EstadoPresupuesto, rutaPdf: string?, cliente: Cliente, evento: Evento, items: IEnumerable<IFacturable>): Presupuesto {static}
+ AgregarItem(item: IFacturable): void
+ QuitarItem(item: IFacturable): void
+ ObtenerItems(): IReadOnlyList<IFacturable>
+ CalcularTotal(): decimal
+ CambiarEstado(nuevoEstado: EstadoPresupuesto): void
+ PuedeActualizarse(): bool
+ BloqueaSalon(): bool
+ AsignarRutaPdf(ruta: string): void
```

## Relaciones

| Tipo | Origen | Destino | Multiplicidad (origen — destino) | En el código |
|---|---|---|---|---|
| Herencia | `NegocioException` | `System.Exception` | — | `: Exception` |
| Herencia | `Cliente` | `Entidad` | — | `: Entidad` |
| Herencia | `Presupuesto` | `Entidad` | — | `: Entidad` |
| Herencia | `Salon` | `Entidad` | — | `: Entidad` |
| Herencia | `TipoMenuBase` | `Entidad` | — | `: Entidad` |
| Herencia | `TipoMenuEspecial` | `Entidad` | — | `: Entidad` |
| Herencia | `ItemFacturable` | `Entidad` | — | `: Entidad, IFacturable` |
| Realización | `ItemFacturable` | `IFacturable` | — | `: Entidad, IFacturable` |
| Herencia | `ItemLugar` | `ItemFacturable` | — | `: ItemFacturable` |
| Herencia | `ItemServicioAdicional` | `ItemFacturable` | — | `: ItemFacturable` |
| Herencia | `ItemMenu` | `ItemFacturable` | — | `: ItemFacturable` |
| Composición | `Presupuesto` ◆ | `IFacturable` | 1 — 0..* | `items: List<IFacturable>` |
| Composición | `Presupuesto` ◆ | `Evento` | 1 — 1 | `Evento: Evento` |
| Asociación | `Presupuesto` → | `Cliente` | 0..* — 0..1 | `Cliente: Cliente?` |
| Asociación | `Evento` → | `Salon` | 0..* — 1 | `Salon: Salon` |
| Composición | `ItemMenu` ◆ | `MenuEspecialSolicitado` | 1 — 0..* | `menusEspeciales: List<MenuEspecialSolicitado>` |
| Asociación | `ItemMenu` → | `TipoMenuBase` | 0..* — 1 | `MenuBase: TipoMenuBase` |
| Asociación | `MenuEspecialSolicitado` → | `TipoMenuEspecial` | 0..* — 1 | `Tipo: TipoMenuEspecial` |
| Asociación | `Presupuesto` → | `EstadoPresupuesto` | 0..* — 1 | `Estado: EstadoPresupuesto` |
| Asociación | `MenuEspecialSolicitado` → | `TipoInvitado` | 0..* — 1 | `TipoInvitado: TipoInvitado` |
| Dependencia | `IFacturable` (y sus implementaciones) | `Evento` | — | parámetro de `CalcularSubtotal(evento: Evento)` |
| Dependencia | `TipoMenuBase`, `TipoMenuEspecial` | `TipoInvitado` | — | parámetro de `CostoPara(tipoInvitado: TipoInvitado)` |
| Dependencia | todas las clases de `Models`, salvo `Entidad` | `NegocioException` | — | la lanzan en sus validaciones (`Entidad.AsignarId` lanza `ArgumentOutOfRangeException` e `InvalidOperationException`) |

Notas:
- La composición con `Evento` y con los ítems es conceptual: el objeto se recibe por parámetro, pero pertenece a un
  único presupuesto y no se comparte.
- Las asociaciones con `TipoMenuBase` y `TipoMenuEspecial` se conservan sólo para el nombre. Los precios se copian
  al crear el ítem (`PrecioAdulto`, `PrecioNino`, `PrecioUnitario`).
- `Evento` conoce su `Salon` para controlar la disponibilidad (`SeSuperponeCon` compara por `Salon.Id`). El
  `ItemLugar` no apunta al salón: el service copia su nombre y su costo al crearlo.

```mermaid
classDiagram
    class IFacturable {
        <<interface>>
    }
    class Entidad {
        <<abstract>>
        +int Id
        +AsignarId(int id) void
    }
    class ItemFacturable {
        <<abstract>>
    }
    class EstadoPresupuesto {
        <<enumeration>>
    }
    class TipoInvitado {
        <<enumeration>>
    }
    Exception <|-- NegocioException
    Entidad <|-- Cliente
    Entidad <|-- Presupuesto
    Entidad <|-- Salon
    Entidad <|-- TipoMenuBase
    Entidad <|-- TipoMenuEspecial
    Entidad <|-- ItemFacturable
    IFacturable <|.. ItemFacturable
    ItemFacturable <|-- ItemLugar
    ItemFacturable <|-- ItemServicioAdicional
    ItemFacturable <|-- ItemMenu
    Presupuesto "1" *-- "0..*" IFacturable : items
    Presupuesto "1" *-- "1" Evento : evento
    Presupuesto "0..*" --> "0..1" Cliente : cliente
    Evento "0..*" --> "1" Salon : salon
    Presupuesto "0..*" --> "1" EstadoPresupuesto : estado
    ItemMenu "1" *-- "0..*" MenuEspecialSolicitado : menusEspeciales
    ItemMenu "0..*" --> "1" TipoMenuBase : menuBase
    MenuEspecialSolicitado "0..*" --> "1" TipoMenuEspecial : tipo
    MenuEspecialSolicitado "0..*" --> "1" TipoInvitado : tipoInvitado
    IFacturable ..> Evento : usa
```
