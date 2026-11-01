# Integración infantil: secuencia segura

`2026_infantil_integracion.sql` es una propuesta para revisar y probar en una copia de la base. **No se ejecutó en este trabajo y no debe aplicarse a Neon production.** La migración conserva las filas existentes y asigna una identidad Persona distinta por cada fila heredada; no enlaza ni fusiona coincidencias entre roles.

## Antes de probar

1. Confirmar el DDL real de Neon frente a los nombres usados en el SQL. El script supone el esquema `public`, 31 tablas existentes y la PK compuesta `nino_vacuna_pkey`; detenerse si la inspección de la copia difiere.
2. Crear un respaldo de la base completa, registrar fecha/tamaño y verificarlo restaurándolo en una base aislada. No basta con que `pg_dump` termine sin error.
3. Probar la migración en esa copia. Comparar conteos antes y después por tabla y confirmar que ninguna tabla perdió filas.
4. Resolver los `POR_CLASIFICAR` con usuarios responsables y confirmación explícita; no inferir fechas ni cierres. El asistente exige resolución individual para cada matrícula que se utilice en una nueva matrícula.
5. El SQL crea restricciones CHECK para estado/fechas de matrícula y rango de dosis, y valida las cuatro FK de Persona y esos CHECK al final. Validar índices, múltiples dosis, búsquedas de Persona y rollback integral antes de proponer cualquier ejecución en producción.

## Limpieza de datos de prueba

No se requiere para esta propuesta: el SQL conserva niños, responsables, familiares, contactos, matrículas, vacunas y documentos. **No se preparó ni ejecutó DELETE/TRUNCATE.** Si las pruebas posteriores demuestran que hace falta limpiar la copia, antes se entregará una lista exacta de tablas, IDs afectados, relaciones dependientes y un respaldo restaurado verificable; se pedirá confirmación explícita sobre esa lista. Nunca se aplicará una limpieza a Neon production como parte de esta etapa.

## Revisión de filas sin datos personales

Estas consultas son únicamente de lectura y se pueden usar en la copia para cotejar conteos:

```sql
SELECT 'nino' tabla, count(*) filas FROM public.nino
UNION ALL SELECT 'matricula', count(*) FROM public.matricula
UNION ALL SELECT 'responsables', count(*) FROM public.responsables
UNION ALL SELECT 'familiar', count(*) FROM public.familiar
UNION ALL SELECT 'contacto_emergencia', count(*) FROM public.contacto_emergencia
UNION ALL SELECT 'persona_retiro', count(*) FROM public.persona_retiro
UNION ALL SELECT 'nino_vacuna', count(*) FROM public.nino_vacuna
UNION ALL SELECT 'documento', count(*) FROM public.documento;

SELECT estado, count(*) matrículas
FROM public.matricula
GROUP BY estado
ORDER BY estado;

SELECT count(*) vacunas_sin_dosis_valida
FROM public.nino_vacuna
WHERE numero_dosis < 1;
```

Las comprobaciones posteriores de limpieza deberán usar IDs y mostrarse antes de preparar cualquier sentencia de escritura.

## Resultado de validación local

El 2026-11-01 se restauró el archivo local `cdi_nino_jesus_backup.dump` (cabecera del archivo: base fuente `cdi_nino_jesus`, PostgreSQL 18.6; 31 tablas `public`) en una instancia PostgreSQL aislada en `127.0.0.1:55439`, base nueva `cdi_infantil_migration_final_20261101`. Se confirmó que el nombre no existía antes de crearla. No se usó la conexión de la API, Neon ni Render.

Se añadieron filas sintéticas en esa copia para verificar el backfill fila por fila; la versión actual de la migración aplicó y se reejecutó sin duplicar personas ni fallar. Se comprobaron las PK/FK, estados `POR_CLASIFICAR`, conversión de cada fila heredada de vacuna a dosis 1, generación de IDs identity posteriores al backfill, FK/checks validadas, unicidad de matrícula vigente y unicidad niño/vacuna/dosis. El respaldo local sólo tenía un niño y no tenía registros infantiles asociados antes de los fixtures. Este resultado valida el dump local, **no demuestra que el DDL de Neon production sea idéntico al del respaldo**. Al terminar, se detuvo PostgreSQL temporal y se eliminó el clúster/bases creados para la validación; el servidor local preexistente en su puerto 5432 no se modificó.
