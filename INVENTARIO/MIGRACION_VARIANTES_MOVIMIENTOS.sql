-- Ejecutar una vez sobre la base existente.
-- Los movimientos anteriores conservan id_color = NULL porque no existe
-- información verificable para asignarlos a una variante.
BEGIN;
ALTER TABLE movimiento_inventario
    ADD COLUMN id_color INTEGER NULL;

ALTER TABLE movimiento_inventario
    ADD CONSTRAINT fk_movimiento_color
        FOREIGN KEY (id_color) REFERENCES color(id_color);

-- Si id_color no es NULL, la variante debe estar asociada al mismo producto.
ALTER TABLE movimiento_inventario
    ADD CONSTRAINT fk_movimiento_producto_color
        FOREIGN KEY (id_producto, id_color)
        REFERENCES producto_color(id_producto, id_color);

CREATE INDEX ix_movimiento_producto_color_fecha
    ON movimiento_inventario (id_producto, id_color, fecha_movimiento);

COMMIT;
