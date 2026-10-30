CREATE TABLE color (
    id_color INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre_color VARCHAR(50) NOT NULL UNIQUE,
    codigo_hex VARCHAR(7),
    activo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT chk_color_codigo_hex
        CHECK (codigo_hex IS NULL OR codigo_hex ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE UNIQUE INDEX ux_color_nombre_color_lower ON color (LOWER(nombre_color));
