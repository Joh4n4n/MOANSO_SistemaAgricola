-- Datos de demostración sintéticos para probar Pantalla1 y sus listas.
-- Es idempotente: al volver a ejecutarlo no duplica estos códigos.
-- No borra ni modifica registros existentes.
BEGIN;

INSERT INTO public.modulo (codigo, nombremodulo, zonaagricola, activo)
SELECT v.codigo, v.nombremodulo, v.zonaagricola, 'Activo'
FROM (VALUES
    ('DEMO-MOD-01', 'Módulo demostración 01', 'Zona demostración norte'),
    ('DEMO-MOD-02', 'Módulo demostración 02', 'Zona demostración sur')
) AS v(codigo, nombremodulo, zonaagricola)
WHERE NOT EXISTS (
    SELECT 1 FROM public.modulo m WHERE m.codigo = v.codigo
);

INSERT INTO public.registtrasplante
    (activo, cantidadplantas, codigotrasplante, estado, fechatrasplante, idmodulo, observaciones)
SELECT 'Activo', v.cantidadplantas, v.codigotrasplante, 'Programado', v.fechatrasplante,
       m.moduloid, 'Registro sintético de demostración.'
FROM (VALUES
    ('DEMO-TR-01', 1200, CURRENT_DATE + 1, 'DEMO-MOD-01'),
    ('DEMO-TR-02', 950, CURRENT_DATE + 2, 'DEMO-MOD-02')
) AS v(codigotrasplante, cantidadplantas, fechatrasplante, codigomodulo)
JOIN public.modulo m ON m.codigo = v.codigomodulo
WHERE NOT EXISTS (
    SELECT 1 FROM public.registtrasplante r
    WHERE r.codigotrasplante = v.codigotrasplante
);

INSERT INTO public.mantenertrabajadores
    (cargo, codigotrabajador, estado, nombrecompleto)
SELECT v.cargo, v.codigotrabajador, 'Activo', v.nombrecompleto
FROM (VALUES
    ('Operario de campo', 'DEMO-TRA-01', 'Trabajador de demostración 01'),
    ('Supervisor de campo', 'DEMO-TRA-02', 'Trabajador de demostración 02'),
    ('Técnico agrícola', 'DEMO-TRA-03', 'Trabajador de demostración 03')
) AS v(cargo, codigotrabajador, nombrecompleto)
WHERE NOT EXISTS (
    SELECT 1 FROM public.mantenertrabajadores t
    WHERE t.codigotrabajador = v.codigotrabajador
);

INSERT INTO public.maquinaria
    (activo, codigomaquinaria, disponibilidad, nombremaquinaria, tipomaquinaria)
SELECT 'Activo', v.codigomaquinaria, 'Disponible', v.nombremaquinaria, v.tipomaquinaria
FROM (VALUES
    ('DEMO-MAQ-01', 'Tractor de demostración', 'Tractor'),
    ('DEMO-MAQ-02', 'Trasplantadora de demostración', 'Trasplantadora')
) AS v(codigomaquinaria, nombremaquinaria, tipomaquinaria)
WHERE NOT EXISTS (
    SELECT 1 FROM public.maquinaria m WHERE m.codigomaquinaria = v.codigomaquinaria
);

COMMIT;

-- Verificación rápida de filas creadas/reutilizadas.
SELECT 'modulo' AS tabla, COUNT(*) AS filas FROM public.modulo WHERE codigo LIKE 'DEMO-MOD-%'
UNION ALL
SELECT 'registtrasplante', COUNT(*) FROM public.registtrasplante WHERE codigotrasplante LIKE 'DEMO-TR-%'
UNION ALL
SELECT 'mantenertrabajadores', COUNT(*) FROM public.mantenertrabajadores WHERE codigotrabajador LIKE 'DEMO-TRA-%'
UNION ALL
SELECT 'maquinaria', COUNT(*) FROM public.maquinaria WHERE codigomaquinaria LIKE 'DEMO-MAQ-%';
