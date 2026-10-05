CREATE TABLE responsables (
    id_responsable INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    edad INTEGER,

    cedula VARCHAR(20),

    ocupacion VARCHAR(100),

    escolaridad VARCHAR(100),

    direccion_actual TEXT NOT NULL,

    telefono_casa VARCHAR(8)
        CHECK (telefono_casa ~ '^[0-9]{8}$'),

    celular VARCHAR(8)
        CHECK (celular ~ '^[0-9]{8}$'),

    lugar_trabajo VARCHAR(100),

    telefono_trabajo VARCHAR(8)
        CHECK (telefono_trabajo ~ '^[0-9]{8}$'),

    horario_trabajo VARCHAR(100),

    salario NUMERIC(12,2),

    estado_civil VARCHAR(50)
);