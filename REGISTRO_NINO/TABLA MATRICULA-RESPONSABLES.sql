CREATE TABLE matricula_responsables (
    id_matricula INTEGER NOT NULL,

    id_responsable INTEGER NOT NULL,

    parentesco VARCHAR(20) NOT NULL
        CHECK (parentesco IN ('padre', 'madre', 'tutor', 'tutora')),

    PRIMARY KEY (id_matricula, id_responsable),

    CONSTRAINT fk_matricula_responsable_matricula
        FOREIGN KEY (id_matricula)
        REFERENCES matricula(id_matricula),

    CONSTRAINT fk_matricula_responsable_responsable
        FOREIGN KEY (id_responsable)
        REFERENCES responsables(id_responsable)
);