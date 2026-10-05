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