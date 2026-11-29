# Arquitectura en UML (todo lo que está fuera de Models)

Refleja el código de `Presupuestos/` fuera de `Models`, tal como está implementado. `Models` y `Common`
(`NegocioException`, `FormatoMoneda`, `Paleta`) están en `docs/modelo-uml.md` y no se repiten acá.

## Convenciones

Las mismas que `docs/modelo-uml.md`:

- Visibilidad: `+` public, `-` private, `#` protected, `~` internal.
- Atributos y propiedades: `nombre: Tipo`. Métodos: `nombre(parámetro: Tipo): TipoRetorno`.
- `{readOnly}`: campo `readonly`, `const` o propiedad sin `set` público. `{abstract}`, `{static}` donde corresponde.
- `Tipo?`: puede ser null. `T`: parámetro genérico (`where T : Entidad`).
- Los constructores se escriben con el nombre de la clase y sin tipo de retorno.
- De los forms se documentan la clase, sus campos y sus métodos; no los controles que genera el Designer.

## Program

Namespace `Presupuestos`. Composition root.

```
Program {static}
------------------------------------------------------------
- NombreEmpresa: string = "Salones & Eventos" {static} {readOnly}
- VariableConexion: string = "NEON_CONNECTION_STRING" {static} {readOnly}
------------------------------------------------------------
- Main(): void {static}
- ConectarNeon(): ConexionDb? {static}
- MostrarErrorInesperado(sender: object, e: ThreadExceptionEventArgs): void {static}
```

## Views

Namespace `Presupuestos.Views`.

### FrmPresupuesto

```
FrmPresupuesto : Form
------------------------------------------------------------
- controller: PresupuestoController {readOnly}
- menusEspeciales: List<MenuEspecialInputDto> {readOnly}
- servicios: List<ServicioInputDto> {readOnly}
------------------------------------------------------------
+ FrmPresupuesto(controller: PresupuestoController)
- CargarCatalogo(): void
- SuscribirRecalculo(): void
- HoraInicioPorDefecto(): DateTime {static}
- DatoDelEvento_Changed(sender: object?, e: EventArgs): void
- Recalcular(): void
- ArmarInput(): EventoInputDto
- MostrarResultado(resultado: PresupuestoDto): void
- LimpiarResultado(): void
- dgvItems_CellFormatting(sender: object?, e: DataGridViewCellFormattingEventArgs): void
- cmbTipoInvitado_Format(sender: object?, e: ListControlConvertEventArgs): void
- TextoTipoInvitado(tipo: TipoInvitadoDto): string {static}
- btnAgregarEspecial_Click(sender: object?, e: EventArgs): void
- btnQuitarEspecial_Click(sender: object?, e: EventArgs): void
- btnAgregarServicio_Click(sender: object?, e: EventArgs): void
- btnQuitarServicio_Click(sender: object?, e: EventArgs): void
- btnGuardar_Click(sender: object?, e: EventArgs): void
- btnHistorial_Click(sender: object?, e: EventArgs): void
- LimpiarFormulario(): void
```

### FrmHistorial

```
FrmHistorial : Form
------------------------------------------------------------
- controller: PresupuestoController {readOnly}
------------------------------------------------------------
+ FrmHistorial(controller: PresupuestoController)
- CargarGrilla(): void
- dgvHistorial_CellFormatting(sender: object?, e: DataGridViewCellFormattingEventArgs): void
- ObtenerSeleccionado(): PresupuestoDto?
- btnAprobar_Click(sender: object?, e: EventArgs): void
- btnRechazar_Click(sender: object?, e: EventArgs): void
- btnAbrirPdf_Click(sender: object?, e: EventArgs): void
- btnCerrar_Click(sender: object?, e: EventArgs): void
```

## Views/Utils

Namespace `Presupuestos.Views.Utils`.

### Mensajes

```
Mensajes {static}
------------------------------------------------------------
- Titulo: string = "Presupuestos" {static} {readOnly}
------------------------------------------------------------
+ Error(mensaje: string): void {static}
+ Advertencia(mensaje: string): void {static}
+ Informacion(mensaje: string): void {static}
+ Confirmar(pregunta: string): bool {static}
```

### Archivos

```
Archivos {static}
------------------------------------------------------------
+ Abrir(ruta: string): void {static}
```

### Tema

```
Tema {static}
------------------------------------------------------------
- NombreFuente: string = "Segoe UI" {static} {readOnly}
- TamanioFuente: float = 10 {static} {readOnly}
- AltoMinimoFilaLogico: int = 28 {static} {readOnly}
- TitulosNumericos: HashSet<string> {static} {readOnly}
+ ColorAcento: Color {static} {readOnly}
+ ColorAcentoSuave: Color {static} {readOnly}
- ColorFilaAlterna: Color {static} {readOnly}
- ColorBorde: Color {static} {readOnly}
- ColorTexto: Color {static} {readOnly}
- ColorBotonNeutro: Color {static} {readOnly}
- ColorDeshabilitado: Color {static} {readOnly}
- ColorTextoDeshabilitado: Color {static} {readOnly}
------------------------------------------------------------
+ Aplicar(form: Form): void {static}
+ AplicarBotonPrincipal(boton: Button): void {static}
+ AplicarTotal(total: Label): void {static}
+ AplicarEncabezado(panel: Panel, titulo: Label): void {static}
- BotonPrincipal_EnabledChanged(sender: object?, e: EventArgs): void {static}
- PintarBotonPrincipal(boton: Button): void {static}
- AplicarAControles(controles: Control.ControlCollection): void {static}
- AplicarBotonNeutro(boton: Button): void {static}
- AplicarGrilla(grilla: DataGridView): void {static}
- AlinearColumnasNumericas(grilla: DataGridView): void {static}
```

## Controllers

Namespace `Presupuestos.Controllers`.

```
PresupuestoController
------------------------------------------------------------
- presupuestoService: IPresupuestoService {readOnly}
- catalogoService: ICatalogoService {readOnly}
------------------------------------------------------------
+ PresupuestoController(presupuestoService: IPresupuestoService, catalogoService: ICatalogoService)
+ ObtenerCatalogo(): CatalogoDto
+ CalcularPresupuesto(input: EventoInputDto): PresupuestoDto
+ GuardarPresupuesto(input: EventoInputDto): PresupuestoDto
+ ObtenerHistorial(): List<PresupuestoDto>
+ Aprobar(presupuestoId: int): void
+ Rechazar(presupuestoId: int): void
+ ValidarMenuEspecial(especial: MenuEspecialInputDto): void
+ ValidarServicio(servicio: ServicioInputDto): void
```

## Services

Namespace `Presupuestos.Services`.

### IPresupuestoService

```
«interface»
IPresupuestoService
------------------------------------------------------------
+ Calcular(input: EventoInputDto): PresupuestoDto
+ CalcularYGuardar(input: EventoInputDto): PresupuestoDto
+ ListarTodos(): List<PresupuestoDto>
+ Aprobar(presupuestoId: int): void
+ Rechazar(presupuestoId: int): void
+ ValidarMenuEspecial(especial: MenuEspecialInputDto): void
+ ValidarServicio(servicio: ServicioInputDto): void
```

### ICatalogoService

```
«interface»
ICatalogoService
------------------------------------------------------------
+ ObtenerCatalogo(): CatalogoDto
```

### IPdfService

```
«interface»
IPdfService
------------------------------------------------------------
+ GenerarPdf(presupuesto: PresupuestoDto): string
```

### PresupuestoService

```
PresupuestoService
------------------------------------------------------------
- NumeroSinGuardar: string = "Sin guardar" {static} {readOnly}
- TituloSalon: string = "Salón" {static} {readOnly}
- TituloMenu: string = "Menú" {static} {readOnly}
- TituloServicio: string = "Servicio adicional" {static} {readOnly}
- presupuestoRepo: IRepository<Presupuesto> {readOnly}
- clienteRepo: IRepository<Cliente> {readOnly}
- salonRepo: IRepository<Salon> {readOnly}
- menuBaseRepo: IRepository<TipoMenuBase> {readOnly}
- menuEspecialRepo: IRepository<TipoMenuEspecial> {readOnly}
- pdfService: IPdfService {readOnly}
------------------------------------------------------------
+ PresupuestoService(presupuestoRepo: IRepository<Presupuesto>, clienteRepo: IRepository<Cliente>, salonRepo: IRepository<Salon>, menuBaseRepo: IRepository<TipoMenuBase>, menuEspecialRepo: IRepository<TipoMenuEspecial>, pdfService: IPdfService)
+ Calcular(input: EventoInputDto): PresupuestoDto
+ CalcularYGuardar(input: EventoInputDto): PresupuestoDto
+ ListarTodos(): List<PresupuestoDto>
+ Aprobar(presupuestoId: int): void
+ Rechazar(presupuestoId: int): void
+ ValidarMenuEspecial(especial: MenuEspecialInputDto): void
+ ValidarServicio(servicio: ServicioInputDto): void
- ObtenerSiguienteNumero(): string
- BuscarClientePorEmail(email: string): Cliente?
- CambiarEstado(presupuestoId: int, nuevoEstado: EstadoPresupuesto): void
- ValidarDisponibilidad(evento: Evento): void
- CrearMenuEspecial(especial: MenuEspecialInputDto): MenuEspecialSolicitado
- CrearServicio(servicio: ServicioInputDto): ItemServicioAdicional {static}
- ValidarDatosCliente(input: EventoInputDto): void {static}
- ArmarPresupuesto(input: EventoInputDto, numero: string, cliente: Cliente?): Presupuesto
- ArmarItems(input: EventoInputDto, evento: Evento): List<IFacturable>
```

### CatalogoService

```
CatalogoService
------------------------------------------------------------
- salonRepo: IRepository<Salon> {readOnly}
- menuBaseRepo: IRepository<TipoMenuBase> {readOnly}
- menuEspecialRepo: IRepository<TipoMenuEspecial> {readOnly}
------------------------------------------------------------
+ CatalogoService(salonRepo: IRepository<Salon>, menuBaseRepo: IRepository<TipoMenuBase>, menuEspecialRepo: IRepository<TipoMenuEspecial>)
+ ObtenerCatalogo(): CatalogoDto
```

### PdfService

```
PdfService
------------------------------------------------------------
- FormatoFecha: string = "dd/MM/yyyy" {static} {readOnly}
- FormatoHora: string = "HH:mm" {static} {readOnly}
- carpetaSalida: string {readOnly}
- nombreEmpresa: string {readOnly}
------------------------------------------------------------
+ PdfService(carpetaSalida: string, nombreEmpresa: string)
+ GenerarPdf(presupuesto: PresupuestoDto): string
- ComponerEncabezado(contenedor: IContainer, presupuesto: PresupuestoDto): void
- ComponerContenido(contenedor: IContainer, presupuesto: PresupuestoDto): void {static}
- ComponerBloqueCliente(contenedor: IContainer, presupuesto: PresupuestoDto): void {static}
- ComponerBloqueEvento(contenedor: IContainer, presupuesto: PresupuestoDto): void {static}
- ComponerTablaItems(contenedor: IContainer, presupuesto: PresupuestoDto): void {static}
```

## Mappers

Namespace `Presupuestos.Mappers`.

```
PresupuestoMapper {static}
------------------------------------------------------------
+ ADto(p: Presupuesto): PresupuestoDto {static}
+ AItemDto(item: IFacturable, evento: Evento): ItemDto {static}
+ ATipoInvitado(dto: TipoInvitadoDto): TipoInvitado {static}
```

```
CatalogoMapper {static}
------------------------------------------------------------
+ ASalonDto(s: Salon): SalonDto {static}
+ AMenuDto(m: TipoMenuBase): MenuDto {static}
+ AMenuDto(m: TipoMenuEspecial): MenuDto {static}
```

## Repositories

Namespace `Presupuestos.Repositories`.

```
«interface»
IRepository<T>   where T : Entidad
------------------------------------------------------------
+ Guardar(entidad: T): void
+ Actualizar(entidad: T): void
+ ObtenerTodos(): List<T>
+ ObtenerPorId(id: int): T?
```

## Repositories/Memoria

Namespace `Presupuestos.Repositories.Memoria`.

### MemoriaRepository&lt;T&gt;

Singleton por cada `T`: `sealed`, campo `private static instancia`, constructor `private`, `ObtenerInstancia()`.

```
MemoriaRepository<T>   where T : Entidad   «sealed»
------------------------------------------------------------
- instancia: MemoriaRepository<T>? {static}
- entidades: List<T> {readOnly}
- ultimoId: int
------------------------------------------------------------
- MemoriaRepository()
+ ObtenerInstancia(): MemoriaRepository<T> {static}
+ Guardar(entidad: T): void
+ Actualizar(entidad: T): void
+ ObtenerTodos(): List<T>
+ ObtenerPorId(id: int): T?
```

### DatosIniciales

```
DatosIniciales {static}
------------------------------------------------------------
+ Cargar(salonRepo: IRepository<Salon>, menuBaseRepo: IRepository<TipoMenuBase>, menuEspecialRepo: IRepository<TipoMenuEspecial>): void {static}
```

## Repositories/Postgres

Namespace `Presupuestos.Repositories.Postgres`. Ninguna es Singleton: las crea `Program`.

### PgRepository&lt;T&gt;

*Template Method*: los cuatro métodos públicos están implementados acá (con la caché) y llaman a los tres métodos
abstractos, que redefine cada subclase.

```
PgRepository<T> {abstract}   where T : Entidad
------------------------------------------------------------
# conexion: ConexionDb {readOnly}
- cache: List<T>?
------------------------------------------------------------
# PgRepository(conexion: ConexionDb)
+ Guardar(entidad: T): void
+ Actualizar(entidad: T): void
+ ObtenerTodos(): List<T>
+ ObtenerPorId(id: int): T?
# LeerTodas(): List<T> {abstract}
# Insertar(entidad: T): int {abstract}
# ActualizarFila(entidad: T): void {abstract}
# ValorONulo(valor: object?): object {static}
# LeerTextoONulo(lector: NpgsqlDataReader, columna: int): string? {static}
# LeerDecimalONulo(lector: NpgsqlDataReader, columna: int): decimal? {static}
# LeerEnteroONulo(lector: NpgsqlDataReader, columna: int): int? {static}
- ObtenerCache(): List<T>
- ExisteEn(lista: List<T>, id: int): bool {static}
```

### SalonPgRepository, TipoMenuBasePgRepository, TipoMenuEspecialPgRepository, ClientePgRepository

Las cuatro tienen la misma forma; cambia la entidad `E` (`Salon`, `TipoMenuBase`, `TipoMenuEspecial`, `Cliente`) y el
nombre del método de mapeo (`MapearSalon`, `MapearMenuBase`, `MapearMenuEspecial`, `MapearCliente`).

```
<E>PgRepository : PgRepository<E>   «sealed»
------------------------------------------------------------
+ <E>PgRepository(conexion: ConexionDb)
# LeerTodas(): List<E>
# Insertar(e: E): int
# ActualizarFila(e: E): void
- CargarParametros(comando: NpgsqlCommand, e: E): void {static}
- Mapear<E>(lector: NpgsqlDataReader): E {static}
```

### PresupuestoPgRepository

```
PresupuestoPgRepository : PgRepository<Presupuesto>   «sealed»
------------------------------------------------------------
- TipoLugar: string = "Lugar" {static} {readOnly}
- TipoMenu: string = "Menu" {static} {readOnly}
- TipoServicio: string = "Servicio" {static} {readOnly}
- clienteRepo: IRepository<Cliente> {readOnly}
- salonRepo: IRepository<Salon> {readOnly}
- menuBaseRepo: IRepository<TipoMenuBase> {readOnly}
- menuEspecialRepo: IRepository<TipoMenuEspecial> {readOnly}
------------------------------------------------------------
+ PresupuestoPgRepository(conexion: ConexionDb, clienteRepo: IRepository<Cliente>, salonRepo: IRepository<Salon>, menuBaseRepo: IRepository<TipoMenuBase>, menuEspecialRepo: IRepository<TipoMenuEspecial>)
# LeerTodas(): List<Presupuesto>
# Insertar(p: Presupuesto): int
# ActualizarFila(p: Presupuesto): void
- LeerEspeciales(con: NpgsqlConnection): Dictionary<int, List<MenuEspecialSolicitado>>
- LeerItems(con: NpgsqlConnection, especialesPorItem: Dictionary<int, List<MenuEspecialSolicitado>>): Dictionary<int, List<IFacturable>>
- MapearItem(lector: NpgsqlDataReader, itemId: int, especialesPorItem: Dictionary<int, List<MenuEspecialSolicitado>>): IFacturable
- LeerPresupuestos(con: NpgsqlConnection, itemsPorPresupuesto: Dictionary<int, List<IFacturable>>): List<Presupuesto>
- InsertarPresupuesto(con: NpgsqlConnection, transaccion: NpgsqlTransaction, p: Presupuesto): int {static}
- InsertarItem(con: NpgsqlConnection, transaccion: NpgsqlTransaction, presupuestoId: int, item: IFacturable): void {static}
- InsertarFilaItem(con: NpgsqlConnection, transaccion: NpgsqlTransaction, presupuestoId: int, tipo: string, titulo: string, detalle: string?, costoFijo: decimal?, menuBaseId: int?, precioAdulto: decimal?, precioNino: decimal?): int {static}
- InsertarEspecial(con: NpgsqlConnection, transaccion: NpgsqlTransaction, itemId: int, especial: MenuEspecialSolicitado): void {static}
- LeerEstado(texto: string): EstadoPresupuesto {static}
- LeerTipoInvitado(texto: string): TipoInvitado {static}
- ExigirTexto(valor: string?): string {static}
- ExigirDecimal(valor: decimal?): decimal {static}
```

## Data

Namespace `Presupuestos.Data`. No es Singleton: `Program` crea una sola instancia y la inyecta.

```
ConexionDb   «sealed»
------------------------------------------------------------
- cadenaConexion: string {readOnly}
------------------------------------------------------------
+ ConexionDb(cadena: string)
+ Abrir(): NpgsqlConnection
+ ProbarConexion(): bool
- EsUri(cadena: string): bool {static}
- DesdeUri(cadena: string): NpgsqlConnectionStringBuilder {static}
```

## Dtos

Namespace `Presupuestos.Dtos`. Sólo propiedades `{ get; set; }`, sin lógica. Las listas arrancan vacías.

```
EventoInputDto
------------------------------------------------------------
+ NombreCliente: string
+ ApellidoCliente: string
+ EmailCliente: string
+ TelefonoCliente: string
+ FechaEvento: DateTime
+ HoraInicio: TimeOnly
+ DuracionHoras: int
+ CantidadAdultos: int
+ CantidadNinos: int
+ SalonId: int
+ MenuBaseId: int
+ MenusEspeciales: List<MenuEspecialInputDto>
+ ServiciosAdicionales: List<ServicioInputDto>
```

```
MenuEspecialInputDto
------------------------------------------------------------
+ MenuEspecialId: int
+ TipoInvitado: TipoInvitadoDto
+ Cantidad: int
```

```
ServicioInputDto
------------------------------------------------------------
+ Descripcion: string
+ Monto: decimal
```

```
«enumeration»
TipoInvitadoDto
------------------------------------------------------------
Adulto
Nino
```

```
PresupuestoDto
------------------------------------------------------------
+ Id: int
+ NumeroPresupuesto: string
+ FechaConfeccion: DateTime
+ Estado: string
+ NombreCliente: string
+ EmailCliente: string
+ TelefonoCliente: string
+ NombreSalon: string
+ FechaEvento: DateTime
+ HoraInicio: TimeOnly
+ HoraFin: TimeOnly
+ DuracionHoras: int
+ CantidadAdultos: int
+ CantidadNinos: int
+ TotalInvitados: int
+ Items: List<ItemDto>
+ Total: decimal
+ RutaPdf: string
```

```
ItemDto
------------------------------------------------------------
+ Descripcion: string
+ Subtotal: decimal
```

```
CatalogoDto
------------------------------------------------------------
+ Salones: List<SalonDto>
+ MenusBase: List<MenuDto>
+ MenusEspeciales: List<MenuDto>
```

```
SalonDto
------------------------------------------------------------
+ Id: int
+ Nombre: string
+ CostoBase: decimal
```

```
MenuDto
------------------------------------------------------------
+ Id: int
+ Nombre: string
+ CostoAdulto: decimal
+ CostoNino: decimal
```

## Relaciones entre capas

| Tipo | Origen | Destino | Multiplicidad | En el código |
|---|---|---|---|---|
| Herencia | `FrmPresupuesto`, `FrmHistorial` | `Form` | — | `: Form` |
| Asociación | `FrmPresupuesto` → | `PresupuestoController` | 0..* — 1 | campo `controller`, recibido por constructor |
| Asociación | `FrmHistorial` → | `PresupuestoController` | 0..* — 1 | campo `controller`, recibido por constructor |
| Dependencia | `FrmPresupuesto` | `FrmHistorial` | — | `new FrmHistorial(controller)` en `btnHistorial_Click` |
| Dependencia | `FrmPresupuesto`, `FrmHistorial` | DTOs, `Mensajes`, `Tema`, `Archivos`, `FormatoMoneda`, `NegocioException` | — | variables locales y llamadas `static`; `catch (NegocioException)` |
| Asociación | `PresupuestoController` → | `IPresupuestoService`, `ICatalogoService` | 1 — 1 | campos recibidos por constructor |
| Realización | `PresupuestoService` | `IPresupuestoService` | — | `: IPresupuestoService` |
| Realización | `CatalogoService` | `ICatalogoService` | — | `: ICatalogoService` |
| Realización | `PdfService` | `IPdfService` | — | `: IPdfService` |
| Asociación | `PresupuestoService` → | `IRepository<Presupuesto>`, `<Cliente>`, `<Salon>`, `<TipoMenuBase>`, `<TipoMenuEspecial>` | 1 — 1 (cada uno) | campos recibidos por constructor |
| Asociación | `PresupuestoService` → | `IPdfService` | 1 — 1 | campo `pdfService` |
| Asociación | `CatalogoService` → | `IRepository<Salon>`, `<TipoMenuBase>`, `<TipoMenuEspecial>` | 1 — 1 (cada uno) | campos recibidos por constructor |
| Dependencia | `PresupuestoService`, `CatalogoService` | `PresupuestoMapper`, `CatalogoMapper` | — | llamadas `static` (`ADto`, `ASalonDto`, `AMenuDto`, `ATipoInvitado`) |
| Dependencia | `PresupuestoService` | `Models` | — | arma `Evento`, `Presupuesto` e ítems; `ArmarPresupuesto` / `ArmarItems` |
| Dependencia | `PdfService` | `PresupuestoDto`, `FormatoMoneda`, `Paleta` | — | parámetro de `GenerarPdf`; llamadas `static` |
| Dependencia | `PresupuestoMapper`, `CatalogoMapper` | `Models`, DTOs | — | parámetros y tipos de retorno |
| Realización | `MemoriaRepository<T>` | `IRepository<T>` | — | `: IRepository<T>` |
| Asociación | `MemoriaRepository<T>` → | `T` | 1 — 0..* | `entidades: List<T>` |
| Dependencia | `DatosIniciales` | `IRepository<Salon>`, `<TipoMenuBase>`, `<TipoMenuEspecial>` | — | parámetros de `Cargar`; llama `Guardar` |
| Realización | `PgRepository<T>` | `IRepository<T>` | — | `: IRepository<T>` |
| Herencia | `SalonPgRepository`, `TipoMenuBasePgRepository`, `TipoMenuEspecialPgRepository`, `ClientePgRepository`, `PresupuestoPgRepository` | `PgRepository<T>` | — | `: PgRepository<Salon>`, etc. |
| Asociación | `PgRepository<T>` → | `ConexionDb` | 0..* — 1 | campo `conexion`, recibido por constructor (la misma instancia para los cinco) |
| Asociación | `PgRepository<T>` → | `T` | 1 — 0..* | `cache: List<T>?` |
| Asociación | `PresupuestoPgRepository` → | `IRepository<Cliente>`, `<Salon>`, `<TipoMenuBase>`, `<TipoMenuEspecial>` | 1 — 1 (cada uno) | campos recibidos por constructor; arma los presupuestos con esos mismos objetos |
| Dependencia | `ConexionDb` | `NpgsqlConnection`, `NpgsqlConnectionStringBuilder` | — | `Abrir()` y constructor |
| Dependencia | `Program` | todas las capas | — | composition root: crea repositorios, services, controller y `FrmPresupuesto` |
| Dependencia | `Program` | `MemoriaRepository<T>` | — | `ObtenerInstancia()` |
| Dependencia | `Program` | `ConexionDb`, repositorios Pg | — | `ConectarNeon()` y `new ...PgRepository(conexion, ...)` |

Notas:
- Las dependencias van siempre hacia abajo: View → Controller → Service → Repository → Data. `Program` conoce todas
  las capas porque es el composition root; `Common` es transversal.
- `IRepository<T>` tiene dos implementaciones intercambiables: los services no saben si los datos están en memoria
  o en PostgreSQL.

```mermaid
classDiagram
    class IRepository~T~ {
        <<interface>>
    }
    class IPresupuestoService {
        <<interface>>
    }
    class ICatalogoService {
        <<interface>>
    }
    class IPdfService {
        <<interface>>
    }
    class PgRepository~T~ {
        <<abstract>>
    }
    Form <|-- FrmPresupuesto
    Form <|-- FrmHistorial
    FrmPresupuesto --> PresupuestoController : controller
    FrmHistorial --> PresupuestoController : controller
    FrmPresupuesto ..> FrmHistorial : abre
    PresupuestoController --> IPresupuestoService
    PresupuestoController --> ICatalogoService
    IPresupuestoService <|.. PresupuestoService
    ICatalogoService <|.. CatalogoService
    IPdfService <|.. PdfService
    PresupuestoService --> IRepository~T~ : 5 repositorios
    PresupuestoService --> IPdfService
    CatalogoService --> IRepository~T~ : 3 repositorios
    PresupuestoService ..> PresupuestoMapper
    CatalogoService ..> CatalogoMapper
    IRepository~T~ <|.. MemoriaRepository~T~
    IRepository~T~ <|.. PgRepository~T~
    PgRepository~T~ <|-- SalonPgRepository
    PgRepository~T~ <|-- TipoMenuBasePgRepository
    PgRepository~T~ <|-- TipoMenuEspecialPgRepository
    PgRepository~T~ <|-- ClientePgRepository
    PgRepository~T~ <|-- PresupuestoPgRepository
    PgRepository~T~ --> ConexionDb : conexion
    PresupuestoPgRepository --> IRepository~T~ : cliente, salón, menús
    DatosIniciales ..> IRepository~T~ : Guardar
    Program ..> MemoriaRepository~T~ : ObtenerInstancia
    Program ..> ConexionDb : ConectarNeon
    Program ..> FrmPresupuesto : crea
```
