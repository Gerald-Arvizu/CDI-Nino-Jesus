-- Catálogo inicial para PostgreSQL. Actualiza los códigos solicitados si ya existen.
INSERT INTO public.color (nombre_color, codigo_hex, activo)
VALUES
    ('Rojo',   '#FF0000', TRUE),
    ('Azul',   '#0000FF', TRUE),
    ('Verde',  '#008000', TRUE),
    ('Blanco', '#FFFFFF', TRUE),
    ('Negro',  '#000000', TRUE)
ON CONFLICT (LOWER(nombre_color))
DO UPDATE SET
    codigo_hex = EXCLUDED.codigo_hex,
    activo = TRUE;
