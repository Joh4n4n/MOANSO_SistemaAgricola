-- Guarda el detalle de recursos junto con cada solicitud.
-- Es aditivo: no elimina ni modifica registros existentes.
CREATE TABLE IF NOT EXISTS public.solicitudrecurso_detalle (
    solicitudrecurso_detalleid VARCHAR(100) PRIMARY KEY,
    solicitudrecursoid VARCHAR(100) NOT NULL,
    tiporecurso VARCHAR(30) NOT NULL,
    idrecurso VARCHAR(100) NOT NULL,
    codigo VARCHAR(100),
    nombre VARCHAR(200),
    cantidad INTEGER NOT NULL CHECK (cantidad > 0),
    CONSTRAINT fk_solicitudrecurso_detalle_cabecera
        FOREIGN KEY (solicitudrecursoid)
        REFERENCES public.solicitudrecurso(solicitudrecursoid)
        ON DELETE CASCADE
);

CREATE SEQUENCE IF NOT EXISTS public.solicitudrecurso_detalleid_seq;
ALTER TABLE public.solicitudrecurso_detalle
    ALTER COLUMN solicitudrecurso_detalleid
    SET DEFAULT nextval('public.solicitudrecurso_detalleid_seq'::regclass)::text;
CREATE INDEX IF NOT EXISTS ix_solicitudrecurso_detalle_solicitud
    ON public.solicitudrecurso_detalle(solicitudrecursoid);
