SELECT
    p.id_producto,
    p.codigo,
    p.nombre_producto,
    COALESCE(
        SUM(
            CASE
                WHEN m.tipo_movimiento = 'ENTRADA' THEN m.cantidad
                WHEN m.tipo_movimiento = 'SALIDA' THEN -m.cantidad
                ELSE 0
            END
        ), 0
    ) AS stock_actual
FROM producto p
LEFT JOIN movimiento_inventario m
    ON p.id_producto = m.id_producto
GROUP BY
    p.id_producto,
    p.codigo,
    p.nombre_producto
ORDER BY
    p.nombre_producto;