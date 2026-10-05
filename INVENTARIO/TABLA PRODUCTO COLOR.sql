CREATE TABLE producto_color (
    id_producto INTEGER NOT NULL,
    id_color INTEGER NOT NULL,

    PRIMARY KEY (id_producto, id_color),

    CONSTRAINT fk_producto_color_producto
        FOREIGN KEY (id_producto)
        REFERENCES producto(id_producto),

    CONSTRAINT fk_producto_color_color
        FOREIGN KEY (id_color)
        REFERENCES color(id_color)
);