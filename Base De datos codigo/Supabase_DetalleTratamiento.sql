-- Relaciones seleccionadas desde el formulario de tratamiento.
-- Conserva los catálogos y registra cada uso sin duplicar ni alterar sus filas.
CREATE TABLE IF NOT EXISTS public.tratamiento_plaga (
    tratamientoid VARCHAR(100) NOT NULL,
    plagaenfermedaddanoid VARCHAR(100) NOT NULL,
    PRIMARY KEY (tratamientoid, plagaenfermedaddanoid),
    CONSTRAINT fk_tratamiento_plaga_tratamiento
        FOREIGN KEY (tratamientoid) REFERENCES public.tratamiento(tratamientoid) ON DELETE CASCADE,
    CONSTRAINT fk_tratamiento_plaga_catalogo
        FOREIGN KEY (plagaenfermedaddanoid) REFERENCES public.plagaenfermedaddano(plagaenfermedaddanoid)
);

CREATE TABLE IF NOT EXISTS public.tratamiento_producto (
    tratamientoid VARCHAR(100) NOT NULL,
    productoaplicarid VARCHAR(100) NOT NULL,
    dosispropuesta VARCHAR(100) NOT NULL,
    PRIMARY KEY (tratamientoid, productoaplicarid),
    CONSTRAINT fk_tratamiento_producto_tratamiento
        FOREIGN KEY (tratamientoid) REFERENCES public.tratamiento(tratamientoid) ON DELETE CASCADE,
    CONSTRAINT fk_tratamiento_producto_catalogo
        FOREIGN KEY (productoaplicarid) REFERENCES public.productoaplicar(productoaplicarid)
);
