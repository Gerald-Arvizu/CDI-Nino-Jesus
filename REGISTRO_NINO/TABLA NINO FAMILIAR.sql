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