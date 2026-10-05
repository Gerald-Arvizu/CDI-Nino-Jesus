SELECT
    p.id_producto,
    p.codigo,
    p.nombre_producto,
    p.unidad_medida,
    COALESCE(
        SUM(
            CASE
                WHEN m.tipo_movimiento = 'ENTRADA' THEN
                    (m.cantidad_paquetes * p.cantidad_presentacion)
                    + m.cantidad_unidades

                WHEN m.tipo_movimiento = 'SALIDA' THEN
                    -(
                        (m.cantidad_paquetes * p.cantidad_presentacion)
                        + m.cantidad_unidades
                    )

                ELSE 0
            END
        ),
        0
    ) AS stock_actual
FROM producto p
LEFT JOIN movimiento_inventario m
    ON p.id_producto = m.id_producto
GROUP BY
    p.id_producto,
    p.codigo,
    p.nombre_producto,
    p.unidad_medida
ORDER BY
    p.nombre_producto;