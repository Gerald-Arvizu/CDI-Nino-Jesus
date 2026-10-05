CREATE TABLE familiar (
    id_familiar INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    edad INTEGER,

    cedula VARCHAR(20),

    escolaridad VARCHAR(100),

    ocupacion VARCHAR(100),

    lugar_trabajo VARCHAR(100)
);