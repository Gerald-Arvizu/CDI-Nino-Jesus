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