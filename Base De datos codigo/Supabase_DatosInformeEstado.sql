-- Carga minima de demostracion para el formulario Informe de Estado.
-- Ejecutar despues de Supabase_CompatibilidadAplicacion.sql.
-- Seguro para reejecutar: no elimina ni duplica registros DEMO.
BEGIN;

INSERT INTO public.modulo (activo, codigo, nombremodulo, zonaagricola)
SELECT 'Activo', 'DEMO-MOD-INF-01', 'Modulo Demo Informe', 'Zona Demo'
WHERE NOT EXISTS (SELECT 1 FROM public.modulo WHERE codigo = 'DEMO-MOD-INF-01');

INSERT INTO public.moduloturnocampo (activo, estadomodulo, fechaturno, idmodulo, turno)
SELECT 'Activo', 'Disponible', CURRENT_DATE, m.moduloid, 'Mañana'
FROM public.modulo AS m
WHERE m.codigo = 'DEMO-MOD-INF-01'
  AND NOT EXISTS (SELECT 1 FROM public.moduloturnocampo AS mt
      WHERE mt.idmodulo = m.moduloid AND mt.fechaturno = CURRENT_DATE AND mt.turno = 'Mañana');

INSERT INTO public.informeestado (activo, condicioncampo, estadoinforme, fechainforme, idmoduloturno, idusuario, observaciones)
SELECT 'Activo', 'Campo de prueba en condiciones adecuadas', 'Registrado', CURRENT_DATE,
       mt.moduloturnocampoid, 'DEMO', 'Registro de demostracion para validar el formulario y la conexion.'
FROM public.moduloturnocampo AS mt
WHERE mt.idmodulo = (SELECT m.moduloid FROM public.modulo AS m WHERE m.codigo = 'DEMO-MOD-INF-01')
  AND mt.fechaturno = CURRENT_DATE AND mt.turno = 'Mañana'
  AND NOT EXISTS (SELECT 1 FROM public.informeestado AS i
      WHERE i.idmoduloturno = mt.moduloturnocampoid
        AND i.observaciones = 'Registro de demostracion para validar el formulario y la conexion.');

COMMIT;

SELECT
    (SELECT count(*) FROM public.modulo WHERE codigo = 'DEMO-MOD-INF-01') AS modulos_demo,
    (SELECT count(*) FROM public.moduloturnocampo mt JOIN public.modulo m ON m.moduloid = mt.idmodulo
      WHERE m.codigo = 'DEMO-MOD-INF-01' AND mt.activo = 'Activo') AS turnos_activos_demo,
    (SELECT count(*) FROM public.informeestado i JOIN public.moduloturnocampo mt ON mt.moduloturnocampoid = i.idmoduloturno
      JOIN public.modulo m ON m.moduloid = mt.idmodulo WHERE m.codigo = 'DEMO-MOD-INF-01' AND i.activo = 'Activo') AS informes_demo;
