-- Migración incremental para una base CDI Niño Jesús ya instalada.
-- codigo_hex es nullable para conservar colores anteriores sin inventar su código.
BEGIN;

ALTER TABLE public.color
    ADD COLUMN IF NOT EXISTS codigo_hex VARCHAR(7);

ALTER TABLE public.color
    ADD COLUMN IF NOT EXISTS activo BOOLEAN NOT NULL DEFAULT TRUE;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conname = 'chk_color_codigo_hex'
          AND conrelid = 'public.color'::regclass
    ) THEN
        ALTER TABLE public.color
            ADD CONSTRAINT chk_color_codigo_hex
            CHECK (codigo_hex IS NULL OR codigo_hex ~ '^#[0-9A-Fa-f]{6}$');
    END IF;
END $$;

CREATE UNIQUE INDEX IF NOT EXISTS ux_color_nombre_color_lower
    ON public.color (LOWER(nombre_color));

COMMIT;
