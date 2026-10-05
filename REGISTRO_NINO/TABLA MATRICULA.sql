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