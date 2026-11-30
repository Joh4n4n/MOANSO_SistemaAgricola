-- Instalacion/compatibilidad aditiva para el sistema Danper en Supabase.
-- Crea tablas faltantes y completa relaciones/columnas. No contiene DROP ni borra datos.
-- Las claves permanecen VARCHAR como en el modelo recibido; se generan como numeros en texto
-- para que sigan siendo compatibles con los modelos C# actuales (propiedades int).

-- Preparacion del trasplante
CREATE TABLE IF NOT EXISTS public.herramienta (
    activo VARCHAR(10), codigoherramienta VARCHAR(100), disponibilidad VARCHAR(50),
    nombreherramienta VARCHAR(150), stockdisponible NUMERIC(12,2), unidadmedida VARCHAR(50),
    herramientaid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.informeestado (
    activo VARCHAR(10), condicioncampo VARCHAR(150), estadoinforme VARCHAR(50), fechainforme DATE,
    idmoduloturno VARCHAR(100), idusuario VARCHAR(100), observaciones TEXT,
    informeestadoid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.maquinaria (
    activo VARCHAR(10), codigomaquinaria VARCHAR(100), disponibilidad VARCHAR(50),
    nombremaquinaria VARCHAR(150), tipomaquinaria VARCHAR(100), maquinariaid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.moduloturnocampo (
    activo VARCHAR(10), estadomodulo VARCHAR(50), fechaturno DATE, idmodulo VARCHAR(100),
    turno VARCHAR(50), moduloturnocampoid VARCHAR(100) PRIMARY KEY, informeestadoid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.ordentrasplante (
    activo VARCHAR(10), codigoorden VARCHAR(100), estadoorden VARCHAR(50), fechaemision DATE,
    idinformeestado VARCHAR(100), idsolicitud VARCHAR(100), idusuario VARCHAR(100), observaciones TEXT,
    ordentrasplanteid VARCHAR(100) PRIMARY KEY, informeestadoid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.solicitudrecurso (
    activo VARCHAR(10), codigosolicitud VARCHAR(100), estadosolicitud VARCHAR(50), fechasolicitud DATE,
    idusuario VARCHAR(100), observaciones TEXT, prioridad VARCHAR(50),
    solicitudrecursoid VARCHAR(100) PRIMARY KEY, ordentrasplanteid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.solicitudrecurso_detalle (
    solicitudrecurso_detalleid VARCHAR(100) PRIMARY KEY,
    solicitudrecursoid VARCHAR(100) NOT NULL,
    tiporecurso VARCHAR(30) NOT NULL,
    idrecurso VARCHAR(100) NOT NULL,
    codigo VARCHAR(100), nombre VARCHAR(200), cantidad INTEGER NOT NULL CHECK (cantidad > 0),
    CONSTRAINT fk_solicitudrecurso_detalle_cabecera FOREIGN KEY (solicitudrecursoid)
        REFERENCES public.solicitudrecurso(solicitudrecursoid) ON DELETE CASCADE
);
CREATE SEQUENCE IF NOT EXISTS public.solicitudrecurso_detalleid_seq;
ALTER TABLE public.solicitudrecurso_detalle ALTER COLUMN solicitudrecurso_detalleid
    SET DEFAULT nextval('public.solicitudrecurso_detalleid_seq'::regclass)::text;
CREATE INDEX IF NOT EXISTS ix_solicitudrecurso_detalle_solicitud
    ON public.solicitudrecurso_detalle(solicitudrecursoid);

-- Registro de incidencias y asignaciones
CREATE TABLE IF NOT EXISTS public.registincidencia (
    activo VARCHAR(10), descripcion TEXT, estado VARCHAR(50), fechaincidencia DATE,
    gravedad VARCHAR(50), idtrabajador VARCHAR(100), idtrasplante VARCHAR(100),
    tipoincidencia VARCHAR(100), registincidenciaid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.mantenertrabajadores (
    cargo VARCHAR(100), codigotrabajador VARCHAR(100), estado VARCHAR(50), nombrecompleto VARCHAR(200),
    mantenertrabajadoresid VARCHAR(100) PRIMARY KEY, registincidenciaid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.registrarconsuldeincidencia (
    activo VARCHAR(10), detalle TEXT, estado VARCHAR(50), fechaconsulta DATE, idincidencia VARCHAR(100),
    resultado TEXT, registrarconsuldeincidenciaid VARCHAR(100) PRIMARY KEY, registincidenciaid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.registtrasplante (
    activo VARCHAR(10), cantidadplantas INTEGER, codigotrasplante VARCHAR(100), estado VARCHAR(50),
    fechatrasplante DATE, idmodulo VARCHAR(100), observaciones TEXT, registtrasplanteid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.registrodeasignacion (
    activo VARCHAR(10), estado VARCHAR(50), fechaasignacion DATE, idtrabajador VARCHAR(100),
    idtrasplante VARCHAR(100), rolcampo VARCHAR(100), registrodeasignacionid VARCHAR(100) PRIMARY KEY,
    mantenertrabajadoresid VARCHAR(100), registtrasplanteid VARCHAR(100)
);

-- Seguimiento de cultivo
CREATE TABLE IF NOT EXISTS public.caracteristicasevaluacion (
    descripcion VARCHAR(255), caracteristicasevaluacionid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.enteevaluacionmodulo (
    idprogramacion VARCHAR(100), observaciones TEXT, perdidas NUMERIC(12,2),
    plantasafectadas INTEGER, plantasevaluadas INTEGER, enteevaluacionmoduloid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.desviacion (
    descripcion TEXT, fecregistro DATE, idevaluacion VARCHAR(100), idtipoincidencia VARCHAR(100),
    desviacionid VARCHAR(100) PRIMARY KEY, enteevaluacionmoduloid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.entprogramacionsemanal (
    estado VARCHAR(50), fechaevaluacion DATE, idmodulo VARCHAR(100), supervisor VARCHAR(200),
    entprogramacionsemanalid VARCHAR(100) PRIMARY KEY, enteevaluacionmoduloid VARCHAR(100)
);
ALTER TABLE public.entprogramacionsemanal
    ADD COLUMN IF NOT EXISTS supervisor VARCHAR(200);
CREATE TABLE IF NOT EXISTS public.modulo (
    activo VARCHAR(10), codigo VARCHAR(100), nombremodulo VARCHAR(150), zonaagricola VARCHAR(150),
    moduloid VARCHAR(100) PRIMARY KEY, entprogramacionsemanalid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.planta (
    activo VARCHAR(10), codigoplanta VARCHAR(100), nombrecomun VARCHAR(150), variedad VARCHAR(150),
    plantaid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.tipoincidencia (
    activotipo VARCHAR(10), descripcionincidencia TEXT, nombretipo VARCHAR(150),
    tipoincidenciaid VARCHAR(100) PRIMARY KEY, desviacionid VARCHAR(100)
);

-- Inspeccion y tratamiento
CREATE TABLE IF NOT EXISTS public.ajustetratamiento (
    activo VARCHAR(10), detalleajuste VARCHAR(255), fechaajsute DATE, idtratamiento VARCHAR(100),
    motivoajuste VARCHAR(255), ajustetratamientoid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.muestraareadano (
    activo VARCHAR(10), areaafectada NUMERIC(12,2), codigomuestra VARCHAR(100), descripcionmuestra TEXT,
    fechatoma DATE, idtratamiento VARCHAR(100), muestraareadanoid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.plagaenfermedaddano (
    activo VARCHAR(10), categoria VARCHAR(100), codigo VARCHAR(100), idtratamiento VARCHAR(100),
    nombre VARCHAR(150), severidad VARCHAR(100), plagaenfermedaddanoid VARCHAR(100) PRIMARY KEY
);
CREATE TABLE IF NOT EXISTS public.tratamiento (tratamientoid VARCHAR(100) PRIMARY KEY);
CREATE TABLE IF NOT EXISTS public.aplicaciontratamiento (
    dosisaplicacion VARCHAR(100), estadoaplicacion VARCHAR(50), fechaaplicacion DATE,
    idproducto VARCHAR(100), idtratamiento VARCHAR(100), observacion TEXT,
    aplicaciontratamientoid VARCHAR(100) PRIMARY KEY, tratamientoid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.productoaplicar (
    activo VARCHAR(10), codigoproducto VARCHAR(100), nombreproducto VARCHAR(150),
    principioactivo VARCHAR(150), stockdisponible NUMERIC(12,2), unidadmedida VARCHAR(50),
    productoaplicarid VARCHAR(100) PRIMARY KEY, aplicaciontratamientoid VARCHAR(100)
);
CREATE TABLE IF NOT EXISTS public.tratamiento_plaga (
    tratamientoid VARCHAR(100) NOT NULL,
    plagaenfermedaddanoid VARCHAR(100) NOT NULL,
    PRIMARY KEY (tratamientoid, plagaenfermedaddanoid),
    CONSTRAINT fk_tratamiento_plaga_tratamiento FOREIGN KEY (tratamientoid)
        REFERENCES public.tratamiento(tratamientoid) ON DELETE CASCADE,
    CONSTRAINT fk_tratamiento_plaga_catalogo FOREIGN KEY (plagaenfermedaddanoid)
        REFERENCES public.plagaenfermedaddano(plagaenfermedaddanoid)
);
CREATE TABLE IF NOT EXISTS public.tratamiento_producto (
    tratamientoid VARCHAR(100) NOT NULL,
    productoaplicarid VARCHAR(100) NOT NULL,
    dosispropuesta VARCHAR(100) NOT NULL,
    PRIMARY KEY (tratamientoid, productoaplicarid),
    CONSTRAINT fk_tratamiento_producto_tratamiento FOREIGN KEY (tratamientoid)
        REFERENCES public.tratamiento(tratamientoid) ON DELETE CASCADE,
    CONSTRAINT fk_tratamiento_producto_catalogo FOREIGN KEY (productoaplicarid)
        REFERENCES public.productoaplicar(productoaplicarid)
);

-- Campos que necesita la interfaz actual para registrar y consultar tratamientos.
ALTER TABLE public.tratamiento
    ADD COLUMN IF NOT EXISTS idmodulo VARCHAR(100),
    ADD COLUMN IF NOT EXISTS iddesviacion VARCHAR(100),
    ADD COLUMN IF NOT EXISTS fecharegistro DATE,
    ADD COLUMN IF NOT EXISTS diagnosticogeneral TEXT,
    ADD COLUMN IF NOT EXISTS estadoverificacion VARCHAR(50),
    ADD COLUMN IF NOT EXISTS activo VARCHAR(10);

-- Relacion entre una asignacion y las maquinas seleccionadas.
CREATE TABLE IF NOT EXISTS public.asignacion_maquina (
    asignacionmaquinaid VARCHAR(100) PRIMARY KEY,
    registrodeasignacionid VARCHAR(100),
    maquinariaid VARCHAR(100),
    CONSTRAINT uq_asignacion_maquina UNIQUE (registrodeasignacionid, maquinariaid)
);
CREATE SEQUENCE IF NOT EXISTS public.asignacionmaquinaid_seq;
ALTER TABLE public.asignacion_maquina
    ADD COLUMN IF NOT EXISTS asignacionmaquinaid VARCHAR(100),
    ADD COLUMN IF NOT EXISTS registrodeasignacionid VARCHAR(100),
    ADD COLUMN IF NOT EXISTS maquinariaid VARCHAR(100);
CREATE UNIQUE INDEX IF NOT EXISTS uq_asignacion_maquina_id
    ON public.asignacion_maquina(asignacionmaquinaid);

-- Genera IDs numericos como texto para mantener compatibilidad con el cliente C#.
DO $$
DECLARE
    v record;
    v_next bigint;
BEGIN
    FOR v IN
        SELECT * FROM (VALUES
            ('herramienta', 'herramientaid', 'herramientaid_seq'),
            ('informeestado', 'informeestadoid', 'informeestadoid_seq'),
            ('maquinaria', 'maquinariaid', 'maquinariaid_seq'),
            ('moduloturnocampo', 'moduloturnocampoid', 'moduloturnocampoid_seq'),
            ('ordentrasplante', 'ordentrasplanteid', 'ordentrasplanteid_seq'),
            ('solicitudrecurso', 'solicitudrecursoid', 'solicitudrecursoid_seq'),
            ('registincidencia', 'registincidenciaid', 'registincidenciaid_seq'),
            ('mantenertrabajadores', 'mantenertrabajadoresid', 'mantenertrabajadoresid_seq'),
            ('registrarconsuldeincidencia', 'registrarconsuldeincidenciaid', 'registrarconsuldeincidenciaid_seq'),
            ('registtrasplante', 'registtrasplanteid', 'registtrasplanteid_seq'),
            ('registrodeasignacion', 'registrodeasignacionid', 'registrodeasignacionid_seq'),
            ('caracteristicasevaluacion', 'caracteristicasevaluacionid', 'caracteristicasevaluacionid_seq'),
            ('desviacion', 'desviacionid', 'desviacionid_seq'),
            ('enteevaluacionmodulo', 'enteevaluacionmoduloid', 'enteevaluacionmoduloid_seq'),
            ('entprogramacionsemanal', 'entprogramacionsemanalid', 'entprogramacionsemanalid_seq'),
            ('modulo', 'moduloid', 'moduloid_seq'),
            ('planta', 'plantaid', 'plantaid_seq'),
            ('tipoincidencia', 'tipoincidenciaid', 'tipoincidenciaid_seq'),
            ('ajustetratamiento', 'ajustetratamientoid', 'ajustetratamientoid_seq'),
            ('muestraareadano', 'muestraareadanoid', 'muestraareadanoid_seq'),
            ('plagaenfermedaddano', 'plagaenfermedaddanoid', 'plagaenfermedaddanoid_seq'),
            ('tratamiento', 'tratamientoid', 'tratamientoid_seq'),
            ('aplicaciontratamiento', 'aplicaciontratamientoid', 'aplicaciontratamientoid_seq'),
            ('productoaplicar', 'productoaplicarid', 'productoaplicarid_seq'),
            ('asignacion_maquina', 'asignacionmaquinaid', 'asignacionmaquinaid_seq')
        ) AS ids(table_name, column_name, sequence_name)
    LOOP
        EXECUTE format('CREATE SEQUENCE IF NOT EXISTS public.%I', v.sequence_name);
        EXECUTE format(
            'ALTER TABLE public.%I ALTER COLUMN %I SET DEFAULT nextval(%L::regclass)::text',
            v.table_name, v.column_name, 'public.' || v.sequence_name
        );
        EXECUTE format(
            'SELECT COALESCE(MAX(%I::bigint), 0) + 1 FROM public.%I WHERE %I ~ %L',
            v.column_name, v.table_name, v.column_name, '^[0-9]+$'
        ) INTO v_next;
        PERFORM setval(('public.' || v.sequence_name)::regclass, GREATEST(v_next, 1), false);
    END LOOP;
END $$;

-- Relaciones declaradas por el modelo y requeridas por los formularios.
-- NOT VALID conserva registros existentes y aplica las FKs a los nuevos cambios.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_moduloturnocampo_informeestado') THEN
        ALTER TABLE public.moduloturnocampo ADD CONSTRAINT fk_moduloturnocampo_informeestado
            FOREIGN KEY (informeestadoid) REFERENCES public.informeestado(informeestadoid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_ordentrasplante_informeestado') THEN
        ALTER TABLE public.ordentrasplante ADD CONSTRAINT fk_ordentrasplante_informeestado
            FOREIGN KEY (informeestadoid) REFERENCES public.informeestado(informeestadoid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_solicitudrecurso_ordentrasplante') THEN
        ALTER TABLE public.solicitudrecurso ADD CONSTRAINT fk_solicitudrecurso_ordentrasplante
            FOREIGN KEY (ordentrasplanteid) REFERENCES public.ordentrasplante(ordentrasplanteid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_orden_solicitudrecurso') THEN
        ALTER TABLE public.ordentrasplante ADD CONSTRAINT fk_orden_solicitudrecurso
            FOREIGN KEY (idsolicitud) REFERENCES public.solicitudrecurso(solicitudrecursoid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_mantenertrabajadores_registincidencia') THEN
        ALTER TABLE public.mantenertrabajadores ADD CONSTRAINT fk_mantenertrabajadores_registincidencia
            FOREIGN KEY (registincidenciaid) REFERENCES public.registincidencia(registincidenciaid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_registrarconsuldeincidencia_registincidencia') THEN
        ALTER TABLE public.registrarconsuldeincidencia ADD CONSTRAINT fk_registrarconsuldeincidencia_registincidencia
            FOREIGN KEY (registincidenciaid) REFERENCES public.registincidencia(registincidenciaid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_registrodeasignacion_mantenertrabajadores') THEN
        ALTER TABLE public.registrodeasignacion ADD CONSTRAINT fk_registrodeasignacion_mantenertrabajadores
            FOREIGN KEY (mantenertrabajadoresid) REFERENCES public.mantenertrabajadores(mantenertrabajadoresid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_registrodeasignacion_registtrasplante') THEN
        ALTER TABLE public.registrodeasignacion ADD CONSTRAINT fk_registrodeasignacion_registtrasplante
            FOREIGN KEY (registtrasplanteid) REFERENCES public.registtrasplante(registtrasplanteid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_desviacion_enteevaluacionmodulo') THEN
        ALTER TABLE public.desviacion ADD CONSTRAINT fk_desviacion_enteevaluacionmodulo
            FOREIGN KEY (enteevaluacionmoduloid) REFERENCES public.enteevaluacionmodulo(enteevaluacionmoduloid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_entprogramacionsemanal_enteevaluacionmodulo') THEN
        ALTER TABLE public.entprogramacionsemanal ADD CONSTRAINT fk_entprogramacionsemanal_enteevaluacionmodulo
            FOREIGN KEY (enteevaluacionmoduloid) REFERENCES public.enteevaluacionmodulo(enteevaluacionmoduloid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_modulo_entprogramacionsemanal') THEN
        ALTER TABLE public.modulo ADD CONSTRAINT fk_modulo_entprogramacionsemanal
            FOREIGN KEY (entprogramacionsemanalid) REFERENCES public.entprogramacionsemanal(entprogramacionsemanalid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_tipoincidencia_desviacion') THEN
        ALTER TABLE public.tipoincidencia ADD CONSTRAINT fk_tipoincidencia_desviacion
            FOREIGN KEY (desviacionid) REFERENCES public.desviacion(desviacionid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_programacion_modulo') THEN
        ALTER TABLE public.entprogramacionsemanal ADD CONSTRAINT fk_programacion_modulo
            FOREIGN KEY (idmodulo) REFERENCES public.modulo(moduloid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_evaluacion_programacion') THEN
        ALTER TABLE public.enteevaluacionmodulo ADD CONSTRAINT fk_evaluacion_programacion
            FOREIGN KEY (idprogramacion) REFERENCES public.entprogramacionsemanal(entprogramacionsemanalid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_desviacion_tipo') THEN
        ALTER TABLE public.desviacion ADD CONSTRAINT fk_desviacion_tipo
            FOREIGN KEY (idtipoincidencia) REFERENCES public.tipoincidencia(tipoincidenciaid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_trasplante_modulo') THEN
        ALTER TABLE public.registtrasplante ADD CONSTRAINT fk_trasplante_modulo
            FOREIGN KEY (idmodulo) REFERENCES public.modulo(moduloid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_incidencia_trasplante') THEN
        ALTER TABLE public.registincidencia ADD CONSTRAINT fk_incidencia_trasplante
            FOREIGN KEY (idtrasplante) REFERENCES public.registtrasplante(registtrasplanteid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_incidencia_trabajador') THEN
        ALTER TABLE public.registincidencia ADD CONSTRAINT fk_incidencia_trabajador
            FOREIGN KEY (idtrabajador) REFERENCES public.mantenertrabajadores(mantenertrabajadoresid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_consulta_incidencia') THEN
        ALTER TABLE public.registrarconsuldeincidencia ADD CONSTRAINT fk_consulta_incidencia
            FOREIGN KEY (idincidencia) REFERENCES public.registincidencia(registincidenciaid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_asignacion_maquina_asignacion') THEN
        ALTER TABLE public.asignacion_maquina ADD CONSTRAINT fk_asignacion_maquina_asignacion
            FOREIGN KEY (registrodeasignacionid) REFERENCES public.registrodeasignacion(registrodeasignacionid) NOT VALID;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_asignacion_maquina_maquinaria') THEN
        ALTER TABLE public.asignacion_maquina ADD CONSTRAINT fk_asignacion_maquina_maquinaria
            FOREIGN KEY (maquinariaid) REFERENCES public.maquinaria(maquinariaid) NOT VALID;
    END IF;
END $$;
