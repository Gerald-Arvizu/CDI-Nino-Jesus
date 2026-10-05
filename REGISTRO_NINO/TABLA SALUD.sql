CREATE TABLE salud (
    id_salud INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_nino INTEGER NOT NULL UNIQUE,

    nacimiento_termino VARCHAR(20),

    tipo_parto VARCHAR(50),

    lloro_al_nacer BOOLEAN,

    enfermedades TEXT,

    alergias BOOLEAN,

    tipo_alergia VARCHAR(150),

    discapacidad BOOLEAN,

    tipo_discapacidad VARCHAR(150),

    cuidados_enfermedad TEXT,

    observaciones TEXT,

    CONSTRAINT fk_salud_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino)
);