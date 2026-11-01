-- Requiere revisión y ejecución manual en una copia de la base.
-- No modifica roles, permisos, usuarios ni las asignaciones rol_permiso existentes.
-- Registra únicamente excepciones individuales respecto a los permisos heredados del rol.

BEGIN;

CREATE TABLE IF NOT EXISTS public.usuario_permiso
(
    id_usuario integer NOT NULL,
    id_permiso integer NOT NULL,
    permitido boolean NOT NULL,
    CONSTRAINT usuario_permiso_pkey PRIMARY KEY (id_usuario, id_permiso),
    CONSTRAINT fk_usuario_permiso_usuario
        FOREIGN KEY (id_usuario) REFERENCES public.usuario (id_usuario)
        ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT fk_usuario_permiso_permiso
        FOREIGN KEY (id_permiso) REFERENCES public.permiso (id_permiso)
        ON UPDATE NO ACTION ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS ix_usuario_permiso_id_permiso
    ON public.usuario_permiso (id_permiso);

COMMENT ON TABLE public.usuario_permiso IS
    'Excepciones individuales de permisos; permitido=true concede y false revoca un permiso heredado del rol.';

COMMIT;
