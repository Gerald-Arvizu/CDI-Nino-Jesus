CREATE TABLE movimiento_inventario (
    id_movimiento INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_producto INTEGER NOT NULL,
    id_color INTEGER NULL,
    id_usuario INTEGER NOT NULL,
    tipo_movimiento VARCHAR(10) NOT NULL,
    cantidad_paquetes INTEGER NOT NULL DEFAULT 0,
    cantidad_unidades INTEGER NOT NULL DEFAULT 0,
    fecha_movimiento TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    observacion VARCHAR(300),

    CONSTRAINT fk_movimiento_producto
        FOREIGN KEY (id_producto)
        REFERENCES producto(id_producto),

    CONSTRAINT fk_movimiento_usuario
        FOREIGN KEY (id_usuario)
        REFERENCES usuario(id_usuario),

    CONSTRAINT fk_movimiento_color
        FOREIGN KEY (id_color)
        REFERENCES color(id_color),

    CONSTRAINT fk_movimiento_producto_color
        FOREIGN KEY (id_producto, id_color)
        REFERENCES producto_color(id_producto, id_color),

    CONSTRAINT chk_tipo_movimiento
        CHECK (tipo_movimiento IN ('ENTRADA', 'SALIDA')),

    CONSTRAINT chk_cantidad_paquetes
        CHECK (cantidad_paquetes >= 0),

    CONSTRAINT chk_cantidad_unidades
        CHECK (cantidad_unidades >= 0),

    CONSTRAINT chk_cantidad_total
        CHECK (cantidad_paquetes > 0 OR cantidad_unidades > 0)
);
