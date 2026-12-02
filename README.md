# Sistema calculador de presupuestos para eventos

Trabajo integrador de "Desarrollo de sistemas orientado a objetos". C# 14 sobre .NET 10, WinForms, arquitectura en capas.

## Qué hace

Arma presupuestos para eventos en un salón. El usuario elige salón, fecha, hora de inicio, duración, cantidad de
adultos y de niños, un menú base, menús especiales (vegetariano, celíaco, etc.) y servicios adicionales. El sistema
recalcula el total en cada cambio: los menús especiales se descuentan del menú base por tipo de invitado, controla la
capacidad del salón y que no esté ocupado en ese horario por otro presupuesto Pendiente o Aprobado. Al guardar asigna
un número (`P-0001`, `P-0002`…), genera un PDF y lo deja en el historial, donde se puede aprobar o rechazar y volver a
abrir el PDF.

## Requisitos

- .NET 10 SDK.
- Visual Studio 2026 con la carga de trabajo "Desarrollo de escritorio de .NET".
- Internet sólo si se usa la base de datos Neon (opcional).

## Cómo ejecutarlo

1. Abrir `Presupuestos.slnx` en Visual Studio.
2. F5.

Sin configurar nada, la aplicación usa repositorios **en memoria** con un catálogo de ejemplo (3 salones, 3 menús
base y 4 menús especiales). El título de la ventana termina en "· Memoria".

Los PDF se guardan en `Documentos\Presupuestos` (la carpeta se crea sola). El nombre es el número más la fecha y
hora de confección, por ejemplo `P-0001_20261128-2130.pdf`.

## Neon (opcional)

1. Crear una base vacía en Neon y correr `docs/schema.sql` (crea las tablas y carga el mismo catálogo de ejemplo).
2. Crear la variable de entorno **de usuario** `NEON_CONNECTION_STRING` con la cadena de conexión. Se aceptan los
   dos formatos: `Host=...;Database=...;Username=...;Password=...` y `postgresql://usuario:clave@host/base`.
3. Cerrar y volver a abrir Visual Studio (para que tome la variable) y F5.

Si la base responde, el título termina en "· Neon". Si la variable existe pero no se puede conectar, la aplicación
avisa con un mensaje genérico y sigue en memoria.

La cadena de conexión **nunca** va en el repositorio ni en el código: sólo en la variable de entorno.

## Arquitectura

Un solo proyecto WinForms; cada carpeta es un namespace y una capa.

| Capa | Carpeta | Qué hace |
|---|---|---|
| Vista | `Views/`, `Views/Utils/` | Lee controles, arma DTOs, llama al controller y muestra lo que vuelve. No calcula ni valida reglas de negocio; sólo no pide el cálculo si falta salón o menú, o si hay 0 invitados (precondición de pantalla de `FrmPresupuesto`). |
| Controller | `Controllers/` | Recibe los pedidos de la vista y delega en los services. |
| Service | `Services/` | Orquesta: convierte DTOs en dominio, busca en repositorios, controla disponibilidad, guarda y genera el PDF. |
| Mapper | `Mappers/` | Traducción pura dominio → DTO y, para el tipo de invitado, DTO → dominio (`ATipoInvitado`). Sin repositorios ni cálculos: el total se lo pide al dominio. |
| Repositorio | `Repositories/` | Guarda y lee entidades: en memoria (`Memoria/`) o en PostgreSQL (`Postgres/`). |
| Datos | `Data/` | `ConexionDb`: abre conexiones a Neon. |
| Dominio | `Models/` | Las reglas y los cálculos: subtotales, total, validaciones, superposición de horarios. |
| DTOs | `Dtos/` | Cajas de datos entre capas. La vista sólo conoce DTOs. |
| Transversal | `Common/` | `NegocioException`, `FormatoMoneda` (es-AR) y `Paleta` (colores). Lo puede usar cualquier capa. |

**Regla de dependencias:** siempre hacia abajo, View → Controller → Service → Repository → Data, sin saltear capas.
`Program.cs` es el *composition root*: es el único lugar que crea las implementaciones concretas y las inyecta por
constructor.

Diagramas:

- `docs/presupuesto-eventos-final.drawio` (se abre con draw.io), tres páginas:
  1. Model (dominio): clases, interfaces, herencia y asociaciones de `Models/`.
  2. Arquitectura en capas: vistas, controller, services, repositorios y datos, con sus dependencias.
  3. Base de datos (Neon): las tablas de `docs/schema.sql`, con columnas y claves.
- `docs/modelo-uml.md`: dominio y `Common`, tal como están en el código.
- `docs/arquitectura-uml.md`: el resto de las clases y las relaciones entre capas.

## Dónde está cada criterio

| Criterio | Dónde |
|---|---|
| Abstracción | `Models/IFacturable.cs` (contrato de todo lo que se cobra), `Models/Entidad.cs` y `Models/ItemFacturable.cs` (clases abstractas), `Repositories/IRepository.cs` (`IRepository<T>`), `Services/IPresupuestoService.cs`, `ICatalogoService.cs`, `IPdfService.cs`. |
| Encapsulamiento | Propiedades `{ get; private set; }` y validaciones en constructores de `Models/`. Listas internas privadas expuestas como `IReadOnlyList` (`Presupuesto.ObtenerItems()`, `ItemMenu.MenusEspeciales`). `Presupuesto.CambiarEstado` y `PuedeActualizarse` controlan cuándo se modifica. `MenuEspecialSolicitado.SumarCantidad` es `internal`. |
| Herencia | `Entidad` → `Cliente`, `Presupuesto`, `Salon`, `TipoMenuBase`, `TipoMenuEspecial`, `ItemFacturable`. `ItemFacturable` → `ItemLugar`, `ItemServicioAdicional`, `ItemMenu`. `PgRepository<T>` → los cinco repositorios de `Repositories/Postgres/`. `NegocioException : Exception`. |
| Polimorfismo | `CalcularSubtotal` y `GenerarDescripcion` sobreescritos en `ItemLugar.cs`, `ItemServicioAdicional.cs` e `ItemMenu.cs`; `Presupuesto.CalcularTotal()` los recorre como `IFacturable` sin saber cuál es cuál. Los services usan `IRepository<T>` sin saber si es memoria o PostgreSQL. `PgRepository<T>` aplica *Template Method*: implementa `Guardar`, `Actualizar`, `ObtenerTodos` y `ObtenerPorId`, y cada subclase redefine `LeerTodas`, `Insertar` y `ActualizarFila`. |
| Singleton | `Repositories/Memoria/MemoriaRepository.cs`: clase `sealed` (línea 10), campo `private static instancia` (línea 12), constructor `private` (línea 17), `public static ObtenerInstancia()` (línea 23). Como la clase es genérica, hay un Singleton por cada entidad. |
| Tipado explícito | Ningún `var` en todo el proyecto: siempre `Tipo nombre = new Tipo(...)`. |
| Separación de la vista | `Views/FrmPresupuesto.cs` y `Views/FrmHistorial.cs` sólo usan el controller, DTOs, `Common` y `Views/Utils`. Nunca `Models`. Atrapan sólo `NegocioException`. Formatear con `FormatoMoneda` es lo único que hacen con los montos. |

## Decisiones de diseño principales

1. El cálculo vive en el dominio; los services orquestan y no multiplican.
2. Los precios se copian al crear el ítem: un cambio de catálogo no altera presupuestos ya hechos.
3. Los menús especiales se descuentan del menú base por tipo de invitado (100 adultos con 5 vegetarianos: el menú base se cobra a 95).
4. `IFacturable` es el contrato que usa `Presupuesto`; `ItemFacturable` es la base abstracta común de los tres ítems.
5. Una sola interfaz de repositorio, `IRepository<T>`, con dos implementaciones intercambiables: memoria (por defecto) y PostgreSQL.
6. El número de presupuesto se asigna recién al guardar; antes, el formulario muestra "Presupuesto: -" mientras faltan datos o hay un error, y "Presupuesto: Sin guardar" cuando el cálculo sale bien.
7. `CalcularYGuardar` no guarda nada hasta que todo es válido: primero arma y valida, después guarda cliente y presupuesto.
8. Disponibilidad del salón por fecha y horario: la regla de superposición vive en `Evento.SeSuperponeCon`; Pendiente y Aprobado bloquean el salón; Rechazado y Vencido lo liberan.
9. Errores de negocio con `NegocioException` (la vista muestra su mensaje); los errores inesperados van a un mensaje genérico en `Program`.
10. En PostgreSQL cada repositorio lee su tabla una sola vez y guarda en una caché; el presupuesto se guarda con sus ítems en una sola transacción.

## Limitaciones

- En memoria, los datos se pierden al cerrar la aplicación (y la numeración vuelve a `P-0001`).
- `ruta_pdf` guarda una ruta local de esta computadora: en otra máquina, "Abrir PDF" avisa que no encuentra el archivo.
