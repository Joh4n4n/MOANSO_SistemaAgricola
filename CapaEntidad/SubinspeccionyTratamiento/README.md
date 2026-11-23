# Entidades de Fitosanidad

Implementación de datos del módulo para .NET Framework 4.7.2, en el namespace
`CapaEntidad.Fitosanidad`. Carpeta hermana de `Sub Seguimiento`.
Las clases contienen exclusivamente propiedades públicas automáticas.

## Fuentes y alcance

- `AGENTS.md` de la raíz. La solicitud actual autoriza expresamente crear estas
  entidades y actualizar su proyecto, ampliando el alcance anterior de frontend.
- `docs/UI/Inventario_Controles_WinForms_Fitosanidad_15_Pantallas.pdf`, 18 páginas:
  inventario de pantallas en páginas 3 a 17 y vacíos explícitos en página 18.
- `docs/UI/ESPECIFICACION_PANTALLAS.md`, transcripción del inventario.
- `docs/UI/imagenes/Pantalla_01.png` a `Pantalla_15.png`.
- `docs/UI/INFORME_IMPLEMENTACION.md`: límites del frontend y ausencia de datos reales.
- Los 15 conjuntos `.cs`, `.Designer.cs` y `.resx` de
  `MOANSO_SistemaAgricola/FitosanidadForms` y su auxiliar `FitosanidadUi.cs`.
- Las ocho clases existentes de `CapaEntidad`, incluidas las siete de
  `Sub Seguimiento`.

No se conectan las entidades a los formularios en esta entrega. No se modifican
otras capas ni se implementan validaciones, consultas, persistencia o comunicaciones.

## Estructura

```text
CapaEntidad/
  Fitosanidad/
    AplicacionTratamiento.cs
    DocumentoAplicacion.cs
    FichaModulo.cs
    InformeDesviacion.cs
    InspeccionFitosanitaria.cs
    ObservacionCampo.cs
    PreparacionAplicacion.cs
    SeguimientoAplicacion.cs
    SolicitudCorreccion.cs
    Tratamiento.cs
    README.md
```

`CapaEntidad.csproj` incorpora explícitamente los diez archivos C# mediante
`Compile Include`, como el resto de las entidades del proyecto.

## Propiedades y trazabilidad

| Clase | Propiedades y tipos | Fuente |
|---|---|---|
| `FichaModulo` | `Modulo: Modulo`; `EstadoActual: string`; `InformacionFicha: string` | Pantallas 01 y 02, PDF pp. 3-4: Módulo, Estado actual, Información de la ficha. |
| `ObservacionCampo` | `Modulo: Modulo`; `EstadoGeneralObservado: string`; `AreaDano: string`; `MuestrasTomadas: string` | Pantalla 03, p. 5: Módulo, Estado general observado, Área con daño, Muestras tomadas. |
| `InformeDesviacion` | `Modulo: Modulo`; `Referencia: string`; `InformacionConsultada: string` | Pantalla 04, p. 6: Módulo, Informe de desviación (identificación o referencia), Información consultada. |
| `InspeccionFitosanitaria` | `Modulo: Modulo`; `Hallazgo: string`; `HayIncidencia: bool?`; `Resultado: string` | Pantalla 05, p. 7: Módulo, Plaga / enfermedad / daño, ¿Se encontró incidencia?, Resultado de la inspección. |
| `Tratamiento` | `Modulo: Modulo`; `Inspeccion: InspeccionFitosanitaria`; `Descripcion: string`; `ProductosPropuestos: string`; `Estado: string`; `EsAdecuado: bool?` | Pantallas 06-11, pp. 8-13: Módulo / incidencia, Tratamiento o medida de control, Productos propuestos, Estado; incidencia e inspección y decisión Sí/No en pantalla 09. |
| `SolicitudCorreccion` | `Tratamiento: Tratamiento`; `AjustesRequeridos: string` | Pantallas 07 y 10, pp. 9 y 12: tratamiento seleccionado y ajustes solicitados/requeridos. |
| `PreparacionAplicacion` | `Tratamiento: Tratamiento`; `ProductosAPreparar: string`; `EquiposAPreparar: string`; `SolicitudProductos: string` | Pantalla 12, p. 14: Tratamiento aprobado, Productos a preparar, Equipos a preparar, Solicitud de productos. |
| `AplicacionTratamiento` | `Tratamiento: Tratamiento`; `FechaAplicacion: DateTime?`; `ProductoAplicado: string`; `DosisAplicada: string`; `AreaAplicada: string` | Pantalla 13, p. 15: Tratamiento aprobado, Fecha de aplicación, Producto aplicado, Dosis aplicada, Área aplicada. |
| `DocumentoAplicacion` | `Aplicacion: AplicacionTratamiento`; `Documento: string`; `ResultadosParaComunicar: string` | Pantalla 14, p. 16: Aplicación, Documento, Resultados para comunicar. El tratamiento y los datos de la aplicación se obtienen de la referencia a la aplicación. |
| `SeguimientoAplicacion` | `Aplicacion: AplicacionTratamiento`; `EvolucionObservada: string`; `PlantaRecuperada: bool?`; `ResultadoFinal: string` | Pantalla 15, p. 17: Aplicación registrada, Evolución observada, ¿La planta se recuperó?, Resultado final. |

## Agrupación y relaciones

- `FichaModulo`, `ObservacionCampo`, `InformeDesviacion`,
  `InspeccionFitosanitaria` y `Tratamiento` referencian el `CapaEntidad.Modulo`
  existente. No se copia su código, nombre, zona ni identificador.
- `Tratamiento.Inspeccion` permite consultar el hallazgo, la presencia de incidencia
  y el resultado de la inspección en las pantallas 08 y 09. La pantalla 06 permite
  vincular por módulo o incidencia: las referencias no imponen obligatoriedad ni
  exclusión y no se crean instancias por defecto.
- La inspección conserva los únicos datos documentados de incidencia. No se crea
  una entidad `Incidencia` sin atributos independientes documentados. La equivalencia
  con una desviación de Seguimiento no está establecida.
- Propuesta, propuesta corregida, pendiente y aprobada comparten `Tratamiento`.
  `Descripcion` contiene el texto vigente; `Estado` conserva el estado informado.
  `EsAdecuado` representa la respuesta de revisión y no ejecuta una aprobación.
  No se impone un historial de versiones o revisiones.
- `SolicitudCorreccion` referencia el tratamiento al que se refieren los ajustes.
  El texto corregido se representa en `Tratamiento.Descripcion`.
- Preparación y aplicación referencian su tratamiento. No se añade un vínculo
  directo aplicación-preparación: el flujo lo sugiere, pero no define su asociación.
- Documento y seguimiento referencian una aplicación. Su tratamiento se consulta
  mediante `Aplicacion.Tratamiento`, sin duplicar la misma relación.
- Las referencias expresan asociaciones de los registros mostrados. No fijan
  multiplicidades inversas, integridad referencial ni un esquema de claves.

Los listados son colecciones de estos conceptos, sin nuevas entidades por cada
consulta. Los resúmenes de propuesta y aplicación son presentaciones de datos ya
representados. Las acciones de botones, los pies DAS/RFD y el texto de ausencia
de registros no son atributos del dominio.

## Reutilización de clases existentes

La reutilización directa es `CapaEntidad.Modulo`, definido en
`Sub Seguimiento/Modulo.cs`, cuyo namespace real es `CapaEntidad`.
Se respeta su definición sin herencia ni modificaciones. `Modulo.activo` no se
interpreta como estado fitosanitario; ese dato está en `FichaModulo.EstadoActual`.

Se revisaron también `Desviacion`, `TipoIncidencia`, `EntEvaluacionModulo`,
`EntProgramacionSemanal`, `CaracteristicasEvaluacion`, `Planta` y `EntTrasplante`.
No se duplican ni se fuerzan relaciones con ellas:

- `Desviacion` es un registro ligado por identificadores a evaluación y tipo de
  incidencia. No especifica referencia o contenido del informe. `InformeDesviacion`
  representa únicamente los datos de consulta documentados; queda por definir
  cómo se compone a partir de los registros existentes.
- `EntEvaluacionModulo` contiene programación, conteos de plantas y pérdidas.
  La inspección fitosanitaria captura otros datos y no se documenta equivalencia
  entre ambos procesos.
- `TipoIncidencia` no aparece como catálogo seleccionable en estas pantallas.
- `Planta` existe, pero el seguimiento selecciona una aplicación, sin selección
  ni identificación de planta individual. No se añade esa asociación por inferencia.
- Programación, características de evaluación y trasplante no tienen campos ni
  asociaciones explícitas en este inventario.

## Tipos y decisiones pendientes de validación

1. **Identidad:** no se agregan nuevos `Id`, códigos, números de registro, claves
   foráneas o fechas de auditoría. Las claves de tratamientos, aplicaciones y demás
   registros no están definidas. Las columnas genéricas `Registro`, `Consulta`
   y `Acción` no bastan para deducir una clave o un atributo de negocio.
2. **Texto y medidas:** dosis, área aplicada y área con daño se conservan como
   `string`, conforme a los campos de texto. Faltan unidades, precisión y formato;
   en particular, área con daño describe el lugar donde se obtiene la muestra.
   No se presupone que sea una superficie numérica.
3. **Catálogos y detalles:** productos, equipos y muestras son descripciones;
   faltan catálogos, atributos propios, cantidades y asociaciones para normalizarlos.
   Tampoco se conoce la estructura interna de solicitud de productos, ficha o documento.
4. **Estados:** se conserva texto sin valores iniciales, enumeraciones ni transiciones.
   Propuesto/aprobado y las consultas de pendientes no definen un catálogo completo.
   La adecuación de una propuesta no implica que se haya ejecutado su aprobación.
5. **Ausencia de captura:** `bool?` distingue Sí, No y selección vacía; `DateTime?`
   distingue fecha seleccionada y casilla desmarcada del formulario existente.
   Esto no declara que los datos sean opcionales al guardar. La obligatoriedad,
   longitudes y validaciones de todos los campos quedan pendientes.
6. **Relaciones:** confirmar multiplicidades, correspondencia módulo-inspección del
   tratamiento, identidad independiente de incidencia, relación del informe con
   `Desviacion` y su evaluación/programación, vínculo preparación-aplicación y
   asociación del seguimiento con plantas individuales. No hay colecciones inversas
   ni sincronización automática entre referencias.
7. **Revisiones y correcciones:** no se documentan cantidad de solicitudes,
   versionado ni historial de propuestas. Se conserva el texto vigente y cada
   solicitud puede representarse como un objeto sin imponer cardinalidad global.
8. **Actores y comunicación:** el destinatario Especialista Fitosanitario de la
   pantalla 10 es un rol visible fijo. No se crean usuarios, identificadores de
   destinatarios, estados de envío ni servicios de notificación.
9. **Nueva evaluación:** el botón expresa una acción, sin campos de solicitud ni
   asociación definida con `EntEvaluacionModulo`. No se agrega una bandera que
   pueda aparentar una solicitud registrada ni una entidad vacía.
10. **Reglas futuras:** edición antes de aprobación y preparación/aplicación de
    aprobados pertenecen al flujo documentado. Las entidades transportan los datos;
    no ejecutan ni validan esas operaciones.

## Verificación

La compilación Debug inicial de la solución, antes de editar, fue correcta.

Reconstrucciones completas posteriores con MSBuild de Visual Studio 2022:

| Configuración | Resultado | Advertencias | Errores |
|---|---|---:|---:|
| Debug / Any CPU | Correcta, los cuatro proyectos | 0 | 0 |
| Release / Any CPU | Correcta, los cuatro proyectos | 0 | 0 |

```powershell
msbuild MOANSO_SistemaAgricola.sln /t:Rebuild /p:Configuration=Debug /p:Platform="Any CPU"
msbuild MOANSO_SistemaAgricola.sln /t:Rebuild /p:Configuration=Release /p:Platform="Any CPU"
```

Comprobación XML: los diez archivos C# están incluidos exactamente una vez en
`CapaEntidad.csproj`. `git diff --check` correcto. La rama permanece en `JEFFERSON`.
No se alteraron staging, formularios, clases previas, CapaLogica ni CapaDatos;
se conservaron los cambios locales anteriores. No se hicieron commits, push,
merge ni cambios de rama. No corresponde verificar el diseñador porque no
se editaron formularios.
