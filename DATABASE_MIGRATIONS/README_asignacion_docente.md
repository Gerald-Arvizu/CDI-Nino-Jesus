# Migración: Asignación docente

`2026_asignacion_docente.sql` crea cinco tablas en el esquema `public`: `nivel_educativo`, `anio_escolar`, `grupo`, `grupo_docente` y `matricula_grupo`.

El script es independiente y transaccional. No se ejecuta al iniciar API/MVC. Aplicarlo únicamente en una copia restaurada para validar nombres y relaciones antes de considerar cualquier otro entorno. Requiere que existan `public.empleado(id_empleado)` y `public.matricula(id_matricula)` con claves integer, tal como confirmó el esquema local informado.

Las claves foráneas usan `RESTRICT` para impedir borrar grupos, matrículas o empleados con historial. Las asignaciones se cierran actualizando `estado` a `CERRADA` y `fecha_fin`; nunca se borran. Los índices parciales permiten una sola asignación `VIGENTE` por grupo y una sola asignación `VIGENTE` por matrícula.

La API valida que los docentes estén activos y su cargo activo sea exactamente `Maestro` o `Maestro coordinador`. El módulo reutiliza los permisos existentes `matriculas.ver` y `matriculas.gestionar`, sin insertar permisos ni cambiar tablas de seguridad.

El proyecto no automatiza esta migración ni modifica la base de datos al compilar o arrancar.
