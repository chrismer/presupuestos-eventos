-- =====================================================================================
-- Esquema PostgreSQL (Neon) del sistema de presupuestos para eventos.
--
-- Pensado para una base VACÍA. Se puede correr dos veces sin error (CREATE ... IF NOT EXISTS
-- y ON CONFLICT DO NOTHING), pero NO corrige una tabla que ya exista con otro diseño: en ese
-- caso hay que borrarla antes de correr el script.
--
-- No sigue la página 3 del diagrama (desactualizada). Manda el dominio:
--   - el salón y la hora de inicio son del evento, y el evento vive en la fila de presupuesto;
--   - presupuesto_item no apunta al salón: el ítem Lugar guarda el nombre (detalle) y el costo pactado.
-- Los textos de estado, tipo de invitado y tipo de ítem usan los nombres del enum de C#.
-- =====================================================================================

-- ---------- Catálogo ----------

CREATE TABLE IF NOT EXISTS salon (
    id                SERIAL        PRIMARY KEY,
    nombre            VARCHAR(80)   NOT NULL CHECK (btrim(nombre) <> ''),
    costo_base        NUMERIC(12,2) NOT NULL CHECK (costo_base >= 0),
    capacidad_maxima  INT           NOT NULL CHECK (capacidad_maxima > 0)
);

CREATE TABLE IF NOT EXISTS tipo_menu_base (
    id                    SERIAL        PRIMARY KEY,
    nombre                VARCHAR(80)   NOT NULL CHECK (btrim(nombre) <> ''),
    costo_adulto          NUMERIC(12,2) NOT NULL CHECK (costo_adulto > 0),
    costo_nino            NUMERIC(12,2) NOT NULL CHECK (costo_nino > 0),
    ultima_actualizacion  DATE          NOT NULL DEFAULT CURRENT_DATE
);

CREATE TABLE IF NOT EXISTS tipo_menu_especial (
    id            SERIAL        PRIMARY KEY,
    nombre        VARCHAR(80)   NOT NULL CHECK (btrim(nombre) <> ''),
    costo_adulto  NUMERIC(12,2) NOT NULL CHECK (costo_adulto > 0),
    costo_nino    NUMERIC(12,2) NOT NULL CHECK (costo_nino > 0)
);

-- ---------- Transaccionales ----------

CREATE TABLE IF NOT EXISTS cliente (
    id        SERIAL        PRIMARY KEY,
    nombre    VARCHAR(60)   NOT NULL CHECK (btrim(nombre) <> ''),
    apellido  VARCHAR(60)   NOT NULL CHECK (btrim(apellido) <> ''),
    email     VARCHAR(120)  NOT NULL CHECK (btrim(email) <> ''),
    telefono  VARCHAR(30)   NOT NULL DEFAULT ''
);

-- Email único sin distinguir mayúsculas de minúsculas (igual que la búsqueda del service).
CREATE UNIQUE INDEX IF NOT EXISTS ux_cliente_email_lower ON cliente (lower(email));

-- El evento no tiene tabla: es composición 1 a 1 con el presupuesto y sus columnas viven en esta fila.
CREATE TABLE IF NOT EXISTS presupuesto (
    id                SERIAL        PRIMARY KEY,
    numero            VARCHAR(20)   NOT NULL UNIQUE,
    fecha_confeccion  TIMESTAMP     NOT NULL,    -- sin zona horaria, como DateTime local
    estado            VARCHAR(15)   NOT NULL
                      CHECK (estado IN ('Pendiente', 'Aprobado', 'Rechazado', 'Vencido')),
    cliente_id        INT           NOT NULL REFERENCES cliente (id),
    salon_id          INT           NOT NULL REFERENCES salon (id),
    fecha_evento      DATE          NOT NULL,
    hora_inicio       TIME          NOT NULL,
    duracion_horas    INT           NOT NULL CHECK (duracion_horas >= 1),
    cantidad_adultos  INT           NOT NULL CHECK (cantidad_adultos >= 0),
    cantidad_ninos    INT           NOT NULL CHECK (cantidad_ninos >= 0),
    ruta_pdf          VARCHAR(255)  NULL
);

-- Herencia de ítems en una sola tabla: la columna tipo dice qué subclase reconstruir.
--   Lugar:    detalle = nombre del salón, costo_fijo = costo pactado.
--   Menu:     menu_base_id + precio_adulto y precio_nino pactados.
--   Servicio: detalle = detalle del servicio, costo_fijo = monto.
-- Un CHECK con NULL pasa en PostgreSQL, por eso ck_presupuesto_item_por_tipo exige las columnas de cada tipo.
CREATE TABLE IF NOT EXISTS presupuesto_item (
    id              SERIAL        PRIMARY KEY,
    presupuesto_id  INT           NOT NULL REFERENCES presupuesto (id) ON DELETE CASCADE,
    tipo            VARCHAR(10)   NOT NULL CHECK (tipo IN ('Lugar', 'Menu', 'Servicio')),
    titulo          VARCHAR(80)   NOT NULL CHECK (btrim(titulo) <> ''),
    detalle         VARCHAR(200)  NULL,
    costo_fijo      NUMERIC(12,2) NULL,
    menu_base_id    INT           NULL REFERENCES tipo_menu_base (id),
    precio_adulto   NUMERIC(12,2) NULL,
    precio_nino     NUMERIC(12,2) NULL,
    CONSTRAINT ck_presupuesto_item_por_tipo CHECK (
        (tipo = 'Lugar'
            AND detalle IS NOT NULL AND btrim(detalle) <> ''
            AND costo_fijo IS NOT NULL AND costo_fijo >= 0
            AND menu_base_id IS NULL AND precio_adulto IS NULL AND precio_nino IS NULL)
        OR
        (tipo = 'Menu'
            AND menu_base_id IS NOT NULL
            AND precio_adulto IS NOT NULL AND precio_adulto > 0
            AND precio_nino IS NOT NULL AND precio_nino > 0
            AND costo_fijo IS NULL AND detalle IS NULL)
        OR
        (tipo = 'Servicio'
            AND detalle IS NOT NULL AND btrim(detalle) <> ''
            AND costo_fijo IS NOT NULL AND costo_fijo > 0
            AND menu_base_id IS NULL AND precio_adulto IS NULL AND precio_nino IS NULL)
    )
);

-- La clase MenuEspecialSolicitado no tiene Id; la tabla sí, como clave técnica.
CREATE TABLE IF NOT EXISTS menu_especial_solicitado (
    id                     SERIAL        PRIMARY KEY,
    item_id                INT           NOT NULL REFERENCES presupuesto_item (id) ON DELETE CASCADE,
    tipo_menu_especial_id  INT           NOT NULL REFERENCES tipo_menu_especial (id),
    tipo_invitado          VARCHAR(10)   NOT NULL CHECK (tipo_invitado IN ('Adulto', 'Nino')),
    cantidad               INT           NOT NULL CHECK (cantidad >= 1),
    precio_unitario        NUMERIC(12,2) NOT NULL CHECK (precio_unitario > 0)
);

-- ---------- Seed del catálogo (mismos datos y orden que DatosIniciales) ----------

INSERT INTO salon (id, nombre, costo_base, capacidad_maxima) VALUES
    (1, 'Los Aromos',         1800000.00, 150),
    (2, 'Quinta La Arboleda', 2500000.00, 250),
    (3, 'Mirador',            1200000.00,  80)
ON CONFLICT (id) DO NOTHING;

INSERT INTO tipo_menu_base (id, nombre, costo_adulto, costo_nino, ultima_actualizacion) VALUES
    (1, 'Clásico',            28000.00, 16000.00, CURRENT_DATE),
    (2, 'Parrilla argentina', 35000.00, 19000.00, CURRENT_DATE),
    (3, 'Gourmet',            45000.00, 25000.00, CURRENT_DATE)
ON CONFLICT (id) DO NOTHING;

INSERT INTO tipo_menu_especial (id, nombre, costo_adulto, costo_nino) VALUES
    (1, 'Vegetariano', 30000.00, 17000.00),
    (2, 'Celíaco',     33000.00, 18500.00),
    (3, 'Diabético',   31000.00, 17500.00),
    (4, 'Vegano',      32000.00, 18000.00)
ON CONFLICT (id) DO NOTHING;

-- Las filas del seed usan id explícito: la secuencia sigue después del máximo.
SELECT setval(pg_get_serial_sequence('salon', 'id'),              (SELECT MAX(id) FROM salon));
SELECT setval(pg_get_serial_sequence('tipo_menu_base', 'id'),     (SELECT MAX(id) FROM tipo_menu_base));
SELECT setval(pg_get_serial_sequence('tipo_menu_especial', 'id'), (SELECT MAX(id) FROM tipo_menu_especial));
