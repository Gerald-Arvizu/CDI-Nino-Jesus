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