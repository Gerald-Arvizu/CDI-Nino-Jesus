CREATE TABLE producto (
    id_producto INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo VARCHAR(10) NOT NULL UNIQUE,
    nombre_producto VARCHAR(150) NOT NULL,
    descripcion VARCHAR(300),
    unidad_medida VARCHAR(50) NOT NULL,
    presentacion VARCHAR(50) NOT NULL,
    cantidad_presentacion INTEGER NOT NULL DEFAULT 1,
    stock_minimo INTEGER NOT NULL DEFAULT 0,
    id_categoria INTEGER NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT fk_producto_categoria
        FOREIGN KEY (id_categoria)
        REFERENCES categoria_producto(id_categoria),

    CONSTRAINT chk_producto_stock_minimo
        CHECK (stock_minimo >= 0),

    CONSTRAINT chk_cantidad_presentacion
        CHECK (cantidad_presentacion > 0)
);