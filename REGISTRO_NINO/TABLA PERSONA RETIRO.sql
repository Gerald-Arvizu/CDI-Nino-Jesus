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