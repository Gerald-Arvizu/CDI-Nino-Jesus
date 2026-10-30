-- Fuente de verdad: movimientos registrados. Las filas históricas sin color
-- quedan separadas; no se distribuyen entre variantes sin evidencia.
WITH variantes AS (
    SELECT pc.id_producto, c.id_color, c.nombre_color AS color
    FROM producto_color pc
    JOIN color c ON c.id_color = pc.id_color
    UNION ALL
    SELECT p.id_producto, NULL::INTEGER, '—'
    FROM producto p
    WHERE NOT EXISTS (SELECT 1 FROM producto_color pc WHERE pc.id_producto = p.id_producto)
    UNION ALL
    SELECT DISTINCT m.id_producto, NULL::INTEGER, 'Histórico sin variante'
    FROM movimiento_inventario m
    WHERE m.id_color IS NULL
      AND EXISTS (SELECT 1 FROM producto_color pc WHERE pc.id_producto = m.id_producto)
)
SELECT
    p.codigo,
    p.nombre_producto,
    cp.nombre_categoria,
    v.color,
    p.presentacion,
    p.unidad_medida,
    COALESCE(SUM(CASE WHEN m.tipo_movimiento = 'ENTRADA' THEN 1 ELSE -1 END
        * ((m.cantidad_paquetes * p.cantidad_presentacion) + m.cantidad_unidades)), 0) AS existencia,
    p.stock_minimo,
    CASE WHEN COALESCE(SUM(CASE WHEN m.tipo_movimiento = 'ENTRADA' THEN 1 ELSE -1 END
        * ((m.cantidad_paquetes * p.cantidad_presentacion) + m.cantidad_unidades)), 0) <= p.stock_minimo
        THEN 'BAJO' ELSE 'NORMAL' END AS estado
FROM variantes v
JOIN producto p ON p.id_producto = v.id_producto
JOIN categoria_producto cp ON cp.id_categoria = p.id_categoria
LEFT JOIN movimiento_inventario m
    ON m.id_producto = v.id_producto AND m.id_color IS NOT DISTINCT FROM v.id_color
GROUP BY p.id_producto, p.codigo, p.nombre_producto, cp.nombre_categoria,
    v.id_color, v.color, p.presentacion, p.unidad_medida, p.stock_minimo
ORDER BY p.nombre_producto, v.color;
