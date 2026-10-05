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