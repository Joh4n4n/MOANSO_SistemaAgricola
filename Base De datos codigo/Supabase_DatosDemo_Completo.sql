-- Datos de demostracion coherentes para las cuatro capas/modulos Danper.
-- Ejecutar despues de Supabase_CompatibilidadAplicacion.sql.
-- Seguro para reejecutar: usa codigos DEMO estables y no elimina datos.
BEGIN;

-- Seguimiento: catalogo, modulo, programacion, evaluacion, desviacion y planta.
INSERT INTO public.modulo (activo,codigo,nombremodulo,zonaagricola)
SELECT 'Activo','DEMO-MOD-01','Modulo Demostracion Norte','Zona Norte'
WHERE NOT EXISTS (SELECT 1 FROM public.modulo WHERE codigo='DEMO-MOD-01');
INSERT INTO public.planta (activo,codigoplanta,nombrecomun,variedad)
SELECT 'Activo','DEMO-PL-01','Arandano','Biloxi'
WHERE NOT EXISTS (SELECT 1 FROM public.planta WHERE codigoplanta='DEMO-PL-01');
INSERT INTO public.caracteristicasevaluacion (descripcion)
SELECT 'Vigor y estado sanitario (demo)'
WHERE NOT EXISTS (SELECT 1 FROM public.caracteristicasevaluacion WHERE descripcion='Vigor y estado sanitario (demo)');
INSERT INTO public.tipoincidencia (activotipo,descripcionincidencia,nombretipo)
SELECT 'Activo','Tipo de prueba para desviaciones de campo','DEMO-Plaga'
WHERE NOT EXISTS (SELECT 1 FROM public.tipoincidencia WHERE nombretipo='DEMO-Plaga');
INSERT INTO public.entprogramacionsemanal (estado,fechaevaluacion,idmodulo,enteevaluacionmoduloid)
SELECT 'Programada',CURRENT_DATE,(SELECT moduloid FROM public.modulo WHERE codigo='DEMO-MOD-01'),NULL
WHERE NOT EXISTS (SELECT 1 FROM public.entprogramacionsemanal WHERE estado='Programada' AND idmodulo=(SELECT moduloid FROM public.modulo WHERE codigo='DEMO-MOD-01') AND fechaevaluacion=CURRENT_DATE);
INSERT INTO public.enteevaluacionmodulo (idprogramacion,observaciones,perdidas,plantasafectadas,plantasevaluadas)
SELECT entprogramacionsemanalid,'Evaluacion de demostracion: vigor adecuado con afectacion localizada.',12.50,25,500
FROM public.entprogramacionsemanal p
WHERE p.idmodulo=(SELECT moduloid FROM public.modulo WHERE codigo='DEMO-MOD-01')
  AND NOT EXISTS (SELECT 1 FROM public.enteevaluacionmodulo e WHERE e.idprogramacion=p.entprogramacionsemanalid);
-- La relacion se guarda desde la evaluacion hacia la programacion (idprogramacion).
-- La FK de retorno es circular y opcional, asi que se deja NULL para evitar un valor
-- por defecto heredado (por ejemplo, el ID "1") que no pertenezca a una evaluacion.
UPDATE public.entprogramacionsemanal p SET enteevaluacionmoduloid=NULL
WHERE p.idmodulo=(SELECT moduloid FROM public.modulo WHERE codigo='DEMO-MOD-01')
  AND p.estado='Programada' AND p.fechaevaluacion=CURRENT_DATE
  AND NOT EXISTS (SELECT 1 FROM public.enteevaluacionmodulo e WHERE e.enteevaluacionmoduloid=p.enteevaluacionmoduloid);
INSERT INTO public.desviacion (descripcion,fecregistro,idevaluacion,idtipoincidencia,enteevaluacionmoduloid)
SELECT 'Presencia leve de plaga en borde del modulo.',CURRENT_DATE,e.enteevaluacionmoduloid,t.tipoincidenciaid,NULL
FROM public.enteevaluacionmodulo e CROSS JOIN public.tipoincidencia t
WHERE t.nombretipo='DEMO-Plaga' AND NOT EXISTS (SELECT 1 FROM public.desviacion d WHERE d.descripcion='Presencia leve de plaga en borde del modulo.' AND d.idevaluacion=e.enteevaluacionmoduloid);

-- Inspeccion y tratamiento: diagnostico, muestra, producto, aplicacion y ajuste.
INSERT INTO public.tratamiento (idmodulo,iddesviacion,fecharegistro,diagnosticogeneral,estadoverificacion,activo)
SELECT m.moduloid,d.desviacionid,CURRENT_DATE,'Tratamiento demostrativo preventivo para foco localizado.','Pendiente','Activo'
FROM public.modulo m CROSS JOIN public.desviacion d
WHERE m.codigo='DEMO-MOD-01' AND d.descripcion='Presencia leve de plaga en borde del modulo.'
AND NOT EXISTS (SELECT 1 FROM public.tratamiento t WHERE t.iddesviacion=d.desviacionid AND t.diagnosticogeneral='Tratamiento demostrativo preventivo para foco localizado.');
INSERT INTO public.plagaenfermedaddano (activo,categoria,codigo,idtratamiento,nombre,severidad)
SELECT 'Activo','Plaga','DEMO-PLG-01',t.tratamientoid,' trips (registro demo)','Leve'
FROM public.tratamiento t WHERE t.diagnosticogeneral='Tratamiento demostrativo preventivo para foco localizado.'
AND NOT EXISTS (SELECT 1 FROM public.plagaenfermedaddano p WHERE p.codigo='DEMO-PLG-01');
INSERT INTO public.muestraareadano (activo,areaafectada,codigomuestra,descripcionmuestra,fechatoma,idtratamiento)
SELECT 'Activo',2.50,'DEMO-MUE-01','Muestra de 10 plantas en borde norte.',CURRENT_DATE,t.tratamientoid
FROM public.tratamiento t WHERE t.diagnosticogeneral='Tratamiento demostrativo preventivo para foco localizado.'
AND NOT EXISTS (SELECT 1 FROM public.muestraareadano m WHERE m.codigomuestra='DEMO-MUE-01');
INSERT INTO public.productoaplicar (activo,codigoproducto,nombreproducto,principioactivo,stockdisponible,unidadmedida)
SELECT 'Activo','DEMO-PROD-01','BioControl Demo','Extracto botanico',25,'L'
WHERE NOT EXISTS (SELECT 1 FROM public.productoaplicar WHERE codigoproducto='DEMO-PROD-01');
INSERT INTO public.aplicaciontratamiento (dosisaplicacion,estadoaplicacion,fechaaplicacion,idproducto,idtratamiento,observacion,tratamientoid)
SELECT '0.50 L/ha','Programada',CURRENT_DATE,p.productoaplicarid,t.tratamientoid,'Aplicacion de prueba; validar condiciones antes de uso.',t.tratamientoid
FROM public.tratamiento t CROSS JOIN public.productoaplicar p
WHERE t.diagnosticogeneral='Tratamiento demostrativo preventivo para foco localizado.' AND p.codigoproducto='DEMO-PROD-01'
AND NOT EXISTS (SELECT 1 FROM public.aplicaciontratamiento a WHERE a.tratamientoid=t.tratamientoid AND a.idproducto=p.productoaplicarid);
INSERT INTO public.ajustetratamiento (activo,detalleajuste,fechaajsute,idtratamiento,motivoajuste)
SELECT 'Activo','Ajuste de demostracion: confirmar dosis en evaluacion.','2000-01-01',t.tratamientoid,'Registro historico para probar ajustes'
FROM public.tratamiento t WHERE t.diagnosticogeneral='Tratamiento demostrativo preventivo para foco localizado.'
AND NOT EXISTS (SELECT 1 FROM public.ajustetratamiento a WHERE a.idtratamiento=t.tratamientoid);
UPDATE public.ajustetratamiento SET fechaajsute=CURRENT_DATE WHERE detalleajuste='Ajuste de demostracion: confirmar dosis en evaluacion.' AND fechaajsute='2000-01-01';

-- Preparacion: informe, turno, solicitud, orden, maquinaria y herramientas.
INSERT INTO public.herramienta (activo,codigoherramienta,disponibilidad,nombreherramienta,stockdisponible,unidadmedida)
SELECT 'Activo','DEMO-HER-01','Disponible','Plantadora manual',12,'unidad'
WHERE NOT EXISTS (SELECT 1 FROM public.herramienta WHERE codigoherramienta='DEMO-HER-01');
INSERT INTO public.maquinaria (activo,codigomaquinaria,disponibilidad,nombremaquinaria,tipomaquinaria)
SELECT 'Activo','DEMO-MAQ-01','Disponible','Tractor de campo demo','Tractor'
WHERE NOT EXISTS (SELECT 1 FROM public.maquinaria WHERE codigomaquinaria='DEMO-MAQ-01');
INSERT INTO public.moduloturnocampo (activo,estadomodulo,fechaturno,idmodulo,turno)
SELECT 'Activo','Programado',CURRENT_DATE,m.moduloid,'Mañana'
FROM public.modulo m WHERE m.codigo='DEMO-MOD-01'
AND NOT EXISTS (SELECT 1 FROM public.moduloturnocampo x WHERE x.idmodulo=m.moduloid AND x.fechaturno=CURRENT_DATE AND x.turno='Mañana');
INSERT INTO public.informeestado (activo,condicioncampo,estadoinforme,fechainforme,idmoduloturno,idusuario,observaciones)
SELECT 'Activo','Suelo humedo y accesible','Registrado',CURRENT_DATE,mt.moduloturnocampoid,'DEMO-USUARIO','Informe de campo de demostracion.'
FROM public.moduloturnocampo mt WHERE mt.turno='Mañana' AND mt.fechaturno=CURRENT_DATE
AND mt.idmodulo=(SELECT moduloid FROM public.modulo WHERE codigo='DEMO-MOD-01')
AND NOT EXISTS (SELECT 1 FROM public.informeestado i WHERE i.idmoduloturno=mt.moduloturnocampoid);
UPDATE public.moduloturnocampo mt SET informeestadoid=i.informeestadoid FROM public.informeestado i
WHERE i.idmoduloturno=mt.moduloturnocampoid AND mt.informeestadoid IS NULL;
INSERT INTO public.solicitudrecurso (activo,codigosolicitud,estadosolicitud,fechasolicitud,idusuario,observaciones,prioridad)
SELECT 'Activo','DEMO-SOL-01','Aprobada',CURRENT_DATE,'DEMO-USUARIO','Recursos para trasplante de demostracion.','Media'
WHERE NOT EXISTS (SELECT 1 FROM public.solicitudrecurso WHERE codigosolicitud='DEMO-SOL-01');
INSERT INTO public.ordentrasplante (activo,codigoorden,estadoorden,fechaemision,idinformeestado,idsolicitud,idusuario,observaciones,informeestadoid)
SELECT 'Activo','DEMO-ORD-01','Emitida',CURRENT_DATE,i.informeestadoid,s.solicitudrecursoid,'DEMO-USUARIO','Orden demostrativa enlazada a solicitud e informe.',i.informeestadoid
FROM public.solicitudrecurso s CROSS JOIN public.informeestado i
WHERE s.codigosolicitud='DEMO-SOL-01' AND i.idusuario='DEMO-USUARIO'
AND NOT EXISTS (SELECT 1 FROM public.ordentrasplante o WHERE o.codigoorden='DEMO-ORD-01');
UPDATE public.solicitudrecurso s SET ordentrasplanteid=o.ordentrasplanteid FROM public.ordentrasplante o
WHERE s.codigosolicitud='DEMO-SOL-01' AND o.codigoorden='DEMO-ORD-01' AND s.ordentrasplanteid IS NULL;

-- Registro de trasplante, personal, asignacion, incidencia y consulta.
INSERT INTO public.registtrasplante (activo,cantidadplantas,codigotrasplante,estado,fechatrasplante,idmodulo,observaciones)
SELECT 'Activo',1200,'DEMO-TRAS-01','Programado',CURRENT_DATE,m.moduloid,'Lote de prueba del modulo norte.'
FROM public.modulo m WHERE m.codigo='DEMO-MOD-01'
AND NOT EXISTS (SELECT 1 FROM public.registtrasplante WHERE codigotrasplante='DEMO-TRAS-01');
INSERT INTO public.mantenertrabajadores (cargo,codigotrabajador,estado,nombrecompleto)
SELECT 'Supervisor de campo','DEMO-TRA-01','Activo','Trabajador Demo Uno'
WHERE NOT EXISTS (SELECT 1 FROM public.mantenertrabajadores WHERE codigotrabajador='DEMO-TRA-01');
INSERT INTO public.registrodeasignacion (activo,estado,fechaasignacion,idtrabajador,idtrasplante,rolcampo,mantenertrabajadoresid,registtrasplanteid)
SELECT 'Activo','Asignado',CURRENT_DATE,w.mantenertrabajadoresid,t.registtrasplanteid,w.mantenertrabajadoresid,w.mantenertrabajadoresid,t.registtrasplanteid
FROM public.mantenertrabajadores w CROSS JOIN public.registtrasplante t
WHERE w.codigotrabajador='DEMO-TRA-01' AND t.codigotrasplante='DEMO-TRAS-01'
AND NOT EXISTS (SELECT 1 FROM public.registrodeasignacion a WHERE a.mantenertrabajadoresid=w.mantenertrabajadoresid AND a.registtrasplanteid=t.registtrasplanteid);
INSERT INTO public.asignacion_maquina (registrodeasignacionid,maquinariaid)
SELECT a.registrodeasignacionid,m.maquinariaid FROM public.registrodeasignacion a CROSS JOIN public.maquinaria m
WHERE a.registtrasplanteid=(SELECT registtrasplanteid FROM public.registtrasplante WHERE codigotrasplante='DEMO-TRAS-01')
AND m.codigomaquinaria='DEMO-MAQ-01' ON CONFLICT (registrodeasignacionid,maquinariaid) DO NOTHING;
INSERT INTO public.registincidencia (activo,descripcion,estado,fechaincidencia,gravedad,idtrabajador,idtrasplante,tipoincidencia)
SELECT 'Activo','Incidencia de prueba: revisar humedad en una linea.','Abierta',CURRENT_DATE,'Baja',w.mantenertrabajadoresid,t.registtrasplanteid,'Riego'
FROM public.mantenertrabajadores w CROSS JOIN public.registtrasplante t
WHERE w.codigotrabajador='DEMO-TRA-01' AND t.codigotrasplante='DEMO-TRAS-01'
AND NOT EXISTS (SELECT 1 FROM public.registincidencia WHERE descripcion='Incidencia de prueba: revisar humedad en una linea.');
INSERT INTO public.registrarconsuldeincidencia (activo,detalle,estado,fechaconsulta,idincidencia,resultado,registincidenciaid)
SELECT 'Activo','Consulta de seguimiento de demostracion.','Consultada',CURRENT_DATE,i.registincidenciaid,'Se programo inspeccion en el siguiente turno.',i.registincidenciaid
FROM public.registincidencia i WHERE i.descripcion='Incidencia de prueba: revisar humedad en una linea.'
AND NOT EXISTS (SELECT 1 FROM public.registrarconsuldeincidencia c WHERE c.registincidenciaid=i.registincidenciaid);

COMMIT;

-- Resumen de filas DEMO presentes en cada capa.
SELECT 'seguimiento' AS capa,
 (SELECT count(*) FROM public.modulo WHERE codigo LIKE 'DEMO-%') AS filas
UNION ALL SELECT 'preparacion',
 (SELECT count(*) FROM public.ordentrasplante WHERE codigoorden LIKE 'DEMO-%')
UNION ALL SELECT 'trasplante/incidencias',
 (SELECT count(*) FROM public.registtrasplante WHERE codigotrasplante LIKE 'DEMO-%')
UNION ALL SELECT 'inspeccion/tratamiento',
 (SELECT count(*) FROM public.tratamiento WHERE diagnosticogeneral LIKE '%demostrativo%');
