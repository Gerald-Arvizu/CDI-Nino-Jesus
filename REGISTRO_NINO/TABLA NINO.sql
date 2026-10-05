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