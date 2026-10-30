-- Base de datos CDI Niño Jesús - PostgreSQL
-- Script ordenado para crear las tablas respetando las dependencias de claves foráneas.

-- ============================================================
-- 1. SEGURIDAD/TABLA ROL.sql
-- ============================================================
CREATE TABLE rol (
    id_rol INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_rol VARCHAR(50) NOT NULL UNIQUE,

    descripcion VARCHAR(300)
);

-- ============================================================
-- 2. SEGURIDAD/TABLA PERMISO.sql
-- ============================================================
CREATE TABLE permiso (
    id_permiso INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_permiso VARCHAR(100) NOT NULL UNIQUE,

    descripcion VARCHAR(300)
);

-- ============================================================
-- 3. SEGURIDAD/TABLA ROL PERMISO.sql
-- ============================================================
CREATE TABLE rol_permiso (
    id_rol INTEGER NOT NULL,

    id_permiso INTEGER NOT NULL,

    PRIMARY KEY (id_rol, id_permiso),

    CONSTRAINT fk_rol_permiso_rol
        FOREIGN KEY (id_rol)
        REFERENCES rol(id_rol),

    CONSTRAINT fk_rol_permiso_permiso
        FOREIGN KEY (id_permiso)
        REFERENCES permiso(id_permiso)
);

-- ============================================================
-- 4. SEGURIDAD/TABLA USUARIO.sql
-- ============================================================
CREATE TABLE usuario (
    id_usuario INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    usuario VARCHAR(50) NOT NULL UNIQUE,

    contrasena VARCHAR(255) NOT NULL,

    correo VARCHAR(150),

    activo BOOLEAN NOT NULL DEFAULT TRUE,

    id_rol INTEGER NOT NULL,

    CONSTRAINT fk_usuario_rol
        FOREIGN KEY (id_rol)
        REFERENCES rol(id_rol)
);

-- ============================================================
-- 5. INVENTARIO/TABLA CATEGORIA PRODUCTO.sql
-- ============================================================
CREATE TABLE categoria_producto (
    id_categoria INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre_categoria VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(300),
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

-- ============================================================
-- 6. INVENTARIO/TABLA COLOR.sql
-- ============================================================
CREATE TABLE color (
    id_color INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre_color VARCHAR(50) NOT NULL UNIQUE,
    codigo_hex VARCHAR(7),
    activo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT chk_color_codigo_hex
        CHECK (codigo_hex IS NULL OR codigo_hex ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE UNIQUE INDEX ux_color_nombre_color_lower ON color (LOWER(nombre_color));

INSERT INTO color (nombre_color, codigo_hex, activo)
VALUES
    ('Rojo',   '#FF0000', TRUE),
    ('Azul',   '#0000FF', TRUE),
    ('Verde',  '#008000', TRUE),
    ('Blanco', '#FFFFFF', TRUE),
    ('Negro',  '#000000', TRUE)
ON CONFLICT DO NOTHING;

-- ============================================================
-- 7. INVENTARIO/TABLA PRODUCTO.sql
-- ============================================================
CREATE TABLE producto (
    id_producto INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo VARCHAR(10) NOT NULL UNIQUE,
    nombre_producto VARCHAR(150) NOT NULL,
    descripcion VARCHAR(300),
    unidad_medida VARCHAR(50) NOT NULL,
    presentacion VARCHAR(50) NOT NULL,
    cantidad_presentacion INTEGER NOT NULL DEFAULT 1,
    stock_minimo INTEGER NOT NULL DEFAULT 0,
    id_categoria INTEGER NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT fk_producto_categoria
        FOREIGN KEY (id_categoria)
        REFERENCES categoria_producto(id_categoria),

    CONSTRAINT chk_producto_stock_minimo
        CHECK (stock_minimo >= 0),

    CONSTRAINT chk_cantidad_presentacion
        CHECK (cantidad_presentacion > 0)
);

-- ============================================================
-- 8. INVENTARIO/TABLA PRODUCTO COLOR.sql
-- ============================================================
CREATE TABLE producto_color (
    id_producto INTEGER NOT NULL,
    id_color INTEGER NOT NULL,

    PRIMARY KEY (id_producto, id_color),

    CONSTRAINT fk_producto_color_producto
        FOREIGN KEY (id_producto)
        REFERENCES producto(id_producto),

    CONSTRAINT fk_producto_color_color
        FOREIGN KEY (id_color)
        REFERENCES color(id_color)
);

-- ============================================================
-- 9. REGISTRO_NINO/TABLA NINO.sql
-- ============================================================
CREATE TABLE nino (
    id_nino INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_nino VARCHAR(100) NOT NULL,

    apellido_nino VARCHAR(100) NOT NULL,

    nombre_conocido VARCHAR(100),

    lugar_nacimiento VARCHAR(150) NOT NULL,

    departamento_nacimiento VARCHAR(100),

    municipio_nacimiento VARCHAR(100),

    fecha_nacimiento DATE NOT NULL,

    direccion TEXT NOT NULL,

    tiene_hermanos BOOLEAN NOT NULL DEFAULT FALSE,

    hermanos_menores7 INTEGER,

    hermanos_mayores7 INTEGER,

    activo BOOLEAN NOT NULL DEFAULT TRUE
);

-- ============================================================
-- 10. REGISTRO_NINO/TABLA FAMILIAR.sql
-- ============================================================
CREATE TABLE familiar (
    id_familiar INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    edad INTEGER,

    cedula VARCHAR(20),

    escolaridad VARCHAR(100),

    ocupacion VARCHAR(100),

    lugar_trabajo VARCHAR(100)
);

-- ============================================================
-- 11. REGISTRO_NINO/TABLA RESPONSABLES.sql
-- ============================================================
CREATE TABLE responsables (
    id_responsable INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    edad INTEGER,

    cedula VARCHAR(20),

    ocupacion VARCHAR(100),

    escolaridad VARCHAR(100),

    direccion_actual TEXT NOT NULL,

    telefono_casa VARCHAR(8)
        CHECK (telefono_casa ~ '^[0-9]{8}$'),

    celular VARCHAR(8)
        CHECK (celular ~ '^[0-9]{8}$'),

    lugar_trabajo VARCHAR(100),

    telefono_trabajo VARCHAR(8)
        CHECK (telefono_trabajo ~ '^[0-9]{8}$'),

    horario_trabajo VARCHAR(100),

    salario NUMERIC(12,2),

    estado_civil VARCHAR(50)
);

-- ============================================================
-- 12. REGISTRO_NINO/TABLA VACUNA.sql
-- ============================================================
CREATE TABLE vacuna (
    id_vacuna INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_vacuna VARCHAR(100) NOT NULL UNIQUE,

    descripcion VARCHAR(300)
);

-- ============================================================
-- 13. REGISTRO_NINO/TABLA TIPO DOCUMENTO.sql
-- ============================================================
CREATE TABLE tipo_documento (
    id_tipo_documento INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_documento VARCHAR(150) NOT NULL UNIQUE,

    descripcion VARCHAR(300),

    obligatorio BOOLEAN NOT NULL DEFAULT FALSE
);

-- ============================================================
-- 14. REGISTRO_NINO/TABLA MATRICULA.sql
-- ============================================================
CREATE TABLE matricula (
    id_matricula INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    fecha_matricula DATE NOT NULL DEFAULT CURRENT_DATE,

    id_nino INTEGER NOT NULL,

    area_cdi VARCHAR(50),

    nivel VARCHAR(50),

    cuota_mensual NUMERIC(10,2),

    observaciones TEXT,

    CONSTRAINT fk_matricula_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino)
);

-- ============================================================
-- 15. REGISTRO_NINO/TABLA CASA.sql
-- ============================================================
CREATE TABLE casa (
    id_casa INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_matricula INTEGER NOT NULL UNIQUE,

    tipo_casa VARCHAR(20) NOT NULL
        CHECK (tipo_casa IN ('propia', 'alquilada', 'posando')),

    titulo_propiedad VARCHAR(20) NOT NULL
        CHECK (titulo_propiedad IN ('si', 'no', 'tramite')),

    estado_casa VARCHAR(20) NOT NULL
        CHECK (estado_casa IN ('humilde', 'comoda', 'lujosa')),

    CONSTRAINT fk_casa_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula)
);

-- ============================================================
-- 16. REGISTRO_NINO/TABLA CONTACTO EMERGENCIA.sql
-- ============================================================
CREATE TABLE contacto_emergencia (
    id_contacto INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_matricula INTEGER NOT NULL,

    nombre_contacto VARCHAR(100) NOT NULL
        CHECK (nombre_contacto ~ '^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$'),

    apellido_contacto VARCHAR(100) NOT NULL
        CHECK (apellido_contacto ~ '^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$'),

    parentesco VARCHAR(50) NOT NULL,

    celular VARCHAR(8)
        CHECK (celular ~ '^[0-9]{8}$'),

    direccion TEXT,

    es_contacto_principal BOOLEAN NOT NULL DEFAULT FALSE,

    CONSTRAINT fk_contacto_emergencia_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula)
);

-- ============================================================
-- 17. REGISTRO_NINO/TABLA DOCUMENTO.sql
-- ============================================================
CREATE TABLE documento (
    id_documento INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_matricula INTEGER NOT NULL,

    id_tipo_documento INTEGER NOT NULL,

    entregado BOOLEAN NOT NULL DEFAULT FALSE,

    fecha_entrega DATE,

    observacion VARCHAR(300),

    CONSTRAINT fk_documento_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula),

    CONSTRAINT fk_documento_tipo
        FOREIGN KEY (id_tipo_documento)
        REFERENCES tipo_documento(id_tipo_documento),

    CONSTRAINT uq_documento_matricula_tipo
        UNIQUE (id_matricula, id_tipo_documento)
);

-- ============================================================
-- 18. REGISTRO_NINO/TABLA PERSONA RETIRO.sql
-- ============================================================
CREATE TABLE persona_retiro (
    id_persona_retiro INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_matricula INTEGER NOT NULL,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    parentesco VARCHAR(50) NOT NULL,

    telefono VARCHAR(8)
        CHECK (telefono ~ '^[0-9]{8}$'),

    horario_retiro VARCHAR(100),

    es_autorizada BOOLEAN NOT NULL DEFAULT TRUE,

    observaciones VARCHAR(300),

    CONSTRAINT fk_persona_retiro_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula)
);

-- ============================================================
-- 19. REGISTRO_NINO/TABLA NINO FAMILIAR.sql
-- ============================================================
CREATE TABLE nino_familiar (
    id_nino INTEGER NOT NULL,

    id_familiar INTEGER NOT NULL,

    parentesco VARCHAR(50) NOT NULL,

    PRIMARY KEY (id_nino, id_familiar),

    CONSTRAINT fk_nino_familiar_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino),

    CONSTRAINT fk_nino_familiar_familiar
        FOREIGN KEY (id_familiar)
        REFERENCES familiar(id_familiar)
);

-- ============================================================
-- 20. REGISTRO_NINO/TABLA NINO VACUNA.sql
-- ============================================================
CREATE TABLE nino_vacuna (
    id_nino INTEGER NOT NULL,

    id_vacuna INTEGER NOT NULL,

    aplicada BOOLEAN NOT NULL DEFAULT FALSE,

    fecha_aplicacion DATE,

    observacion VARCHAR(300),

    PRIMARY KEY (id_nino, id_vacuna),

    CONSTRAINT fk_nino_vacuna_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino),

    CONSTRAINT fk_nino_vacuna_vacuna
        FOREIGN KEY (id_vacuna)
        REFERENCES vacuna(id_vacuna)
);

-- ============================================================
-- 21. REGISTRO_NINO/TABLA SALUD.sql
-- ============================================================
CREATE TABLE salud (
    id_salud INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_nino INTEGER NOT NULL UNIQUE,

    nacimiento_termino VARCHAR(20),

    tipo_parto VARCHAR(50),

    lloro_al_nacer BOOLEAN,

    enfermedades TEXT,

    alergias BOOLEAN,

    tipo_alergia VARCHAR(150),

    discapacidad BOOLEAN,

    tipo_discapacidad VARCHAR(150),

    cuidados_enfermedad TEXT,

    observaciones TEXT,

    CONSTRAINT fk_salud_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino)
);

-- ============================================================
-- 22. REGISTRO_NINO/TABLA HABITO.sql
-- ============================================================
CREATE TABLE habito (
    id_habito INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_nino INTEGER NOT NULL UNIQUE,

    apetito VARCHAR(50),

    sueno VARCHAR(50),

    preferencia_musica VARCHAR(50),

    succion_dedo BOOLEAN,

    uso_chupete BOOLEAN,

    usa_colchon BOOLEAN,

    usa_almohada BOOLEAN,

    presenta_berrinches BOOLEAN,

    comportamiento VARCHAR(50),

    tipo_juego VARCHAR(50),

    control_esfinteres BOOLEAN,

    miedos TEXT,

    observaciones TEXT,

    CONSTRAINT fk_habito_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino)
);

-- ============================================================
-- 23. REGISTRO_NINO/TABLA MATRICULA-RESPONSABLES.sql
-- ============================================================
CREATE TABLE matricula_responsables (
    id_matricula INTEGER NOT NULL,

    id_responsable INTEGER NOT NULL,

    parentesco VARCHAR(20) NOT NULL
        CHECK (parentesco IN ('padre', 'madre', 'tutor', 'tutora')),

    PRIMARY KEY (id_matricula, id_responsable),

    CONSTRAINT fk_matricula_responsable_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula),

    CONSTRAINT fk_matricula_responsable_responsable
        FOREIGN KEY (id_responsable)
        REFERENCES responsables(id_responsable)
);

-- ============================================================
-- 24. INVENTARIO/TABLA MOVIMIENTO INVENTARIO.sql
-- ============================================================
CREATE TABLE movimiento_inventario (
    id_movimiento INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_producto INTEGER NOT NULL,
    id_color INTEGER NULL,
    id_usuario INTEGER NOT NULL,
    tipo_movimiento VARCHAR(10) NOT NULL,
    cantidad_paquetes INTEGER NOT NULL DEFAULT 0,
    cantidad_unidades INTEGER NOT NULL DEFAULT 0,
    fecha_movimiento TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    observacion VARCHAR(300),

    CONSTRAINT fk_movimiento_producto
        FOREIGN KEY (id_producto)
        REFERENCES producto(id_producto),

    CONSTRAINT fk_movimiento_usuario
        FOREIGN KEY (id_usuario)
        REFERENCES usuario(id_usuario),

    CONSTRAINT fk_movimiento_color
        FOREIGN KEY (id_color)
        REFERENCES color(id_color),

    CONSTRAINT fk_movimiento_producto_color
        FOREIGN KEY (id_producto, id_color)
        REFERENCES producto_color(id_producto, id_color),

    CONSTRAINT chk_tipo_movimiento
        CHECK (tipo_movimiento IN ('ENTRADA', 'SALIDA')),

    CONSTRAINT chk_cantidad_paquetes
        CHECK (cantidad_paquetes >= 0),

    CONSTRAINT chk_cantidad_unidades
        CHECK (cantidad_unidades >= 0),

    CONSTRAINT chk_cantidad_total
        CHECK (cantidad_paquetes > 0 OR cantidad_unidades > 0)
);

-- Consulta por variantes disponible en INVENTARIO/CONSULTA STOCK INVENTARIO.sql.
