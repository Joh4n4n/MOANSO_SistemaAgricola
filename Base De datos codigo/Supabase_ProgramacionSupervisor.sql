-- Migración aditiva: persiste el trabajador elegido como supervisor.
-- No elimina ni modifica registros existentes; la nueva columna acepta NULL.
ALTER TABLE public.entprogramacionsemanal
    ADD COLUMN IF NOT EXISTS supervisor VARCHAR(200);
