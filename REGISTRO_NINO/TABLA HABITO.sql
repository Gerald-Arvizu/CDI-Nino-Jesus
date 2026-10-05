CREATE TABLE habito (
    id_habito INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    id_nino INTEGER NOT NULL UNIQUE,

    apetito VARCHAR(50),

    sueno VARCHAR(50),

    preferencia_musica VARCHAR(50),

    succion_dedo BOOLEAN,

    uso_chupete BOOLEAN,

    usa_colchon BOOLEAN,

    usa_almohada BOOLEAN,

    presenta_berrinches BOOLEAN,

    comportamiento VARCHAR(50),

    tipo_juego VARCHAR(50),

    control_esfinteres BOOLEAN,

    miedos TEXT,

    observaciones TEXT,

    CONSTRAINT fk_habito_nino
        FOREIGN KEY (id_nino)
        REFERENCES nino(id_nino)
);