CREATE TABLE tipo_documento (
    id_tipo_documento INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre_documento VARCHAR(150) NOT NULL UNIQUE,

    descripcion VARCHAR(300),

    obligatorio BOOLEAN NOT NULL DEFAULT FALSE
);