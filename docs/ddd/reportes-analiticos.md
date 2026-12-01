# Reporting analítico: seis consultas de solo lectura

La API conserva las 58 operaciones anteriores y agrega seis GET para alcanzar 64. Este desarrollo parte de develop con PR #18 integrado (f99eaf1). No agrega tablas, migraciones, snapshots, índices ni cambios de stock, dominio comercial, permisos comerciales, Program.cs, Docker o configuración de producción.

## Acceso y contratos

Los seis endpoints requieren JWT válido y rol Administrador. Application vuelve a comprobar identidad y rol antes de consultar su puerto. El usuario activo y el rol vigente se validan mediante IAM, como en el resto del backend. Empleado recibe 403; sin JWT se obtiene 401. No enviar userId ni rol como filtros. Las respuestas correctas son 200, incluidas colecciones vacías; filtros inválidos producen 400 ProblemDetails en español. Los contratos anteriores de sales-summary, top-products y dashboard se conservan; dashboard no serializa financial para Empleado.

| Método y ruta | Parámetros admitidos |
|---|---|
| GET /api/v1/reports/purchases-summary | from, to |
| GET /api/v1/reports/wastes-summary | from, to, limit |
| GET /api/v1/reports/inventory-aging | limit |
| GET /api/v1/reports/expiring-lots | days, limit |
| GET /api/v1/reports/slow-moving-products | from, to, maxSoldUnits, limit |
| GET /api/v1/reports/inventory-discrepancies | from, to, reconciled, limit |

- `from` y `to`: fechas yyyy-MM-dd; ambas o ninguna. Por defecto, fecha UTC actual y los 29 días anteriores (30 días inclusivos). Hasta 366 días inclusivos, desde el año 1000. Se usa `[from 00:00 UTC, to+1 día 00:00 UTC)`. No se admite to=9999-12-31 porque no puede representarse el fin exclusivo. Períodos futuros válidos pueden devolver vacío.
- `limit`: entre 1 y 100, defecto 50. Es un límite de filas de detalle o grupos, no paginación. Se pide una fila adicional en SQL para informar `truncated` o `productsTruncated`. Los resultados no representan todo el conjunto si esa propiedad es true.
- `days`: entre 0 y 365, defecto 7. Incluye el último día de la ventana.
- `maxSoldUnits`: entre 0 y 1000000, defecto 5; el cliente puede seleccionar el umbral descriptivo. Cero selecciona productos sin ventas registradas.
- `reconciled`: true o false; omitido devuelve ambos estados.
- Se rechazan parámetros desconocidos, repetidos o vacíos, decimales en filtros enteros y booleanos inválidos. No se aceptan asOf/from/to en inventario actual: estos endpoints no reconstruyen existencias pasadas.

## 1. Compras confirmadas

Suma SQL de `purchases.total` y COUNT de documentos `Confirmed` registrados dentro del período. Draft y Cancelled no cuentan. `grossAcquisitionAmount` es el importe bruto de adquisición registrado, no utilidad, valoración de existencias ni flujo de caja. `currency` es null: el esquema no conserva una moneda por documento y no se inventa esa información. El equipo debe seguir utilizando una convención monetaria uniforme al registrar operaciones.

Ejemplo ilustrativo vacío (no es una consulta ejecutada contra MySQL):

```json
{"period":{"from":"2026-11-01","to":"2026-11-30","timeZone":"UTC"},"currency":null,"purchasesCount":0,"grossAcquisitionAmount":0}
```

## 2. Mermas físicas

Consulta wastes por registered_at UTC y agrupa por producto. Devuelve número de mermas y unidades físicas; no suma costos o precios actuales como si fueran costos históricos. No registra movimientos. Los totales incluyen todos los grupos del período aunque se limite products. La consulta utiliza agregaciones y funciones de ventana MySQL para obtener totales y grupos en un mismo SELECT consistente. Orden: unidades perdidas descendente, GUID de producto ascendente.

```json
{"period":{"from":"2026-11-01","to":"2026-11-30","timeZone":"UTC"},"wasteCount":0,"unitsWasted":0,"products":[],"productsTruncated":false}
```

Cada grupo contiene productId, productName (nombre actual), wasteCount y unitsWasted. No se agrega una valorización monetaria desconocida.

## 3. Antigüedad de inventario

Consulta lotes con quantity_available>0 y su received_at real. `snapshotAtUtc` es el instante capturado por la aplicación al iniciar la consulta; `referenceDateUtc` define el corte para calcular días calendario UTC mediante DATEDIFF. El SELECT obtiene las cantidades actuales, no las cantidades que existían históricamente en ese corte. Orden: recepción más antigua y GUID de lote.

Cada fila contiene lotId, productId, productName, productActive, lotCode, availableUnits, receivedAtUtc, ageDays y dataQuality. El esquema exige received_at, por lo que no hay una fecha faltante normal. Si la recepción es posterior al instante de corte, ageDays es null y dataQuality=FutureReceiptDate; no se fuerza una edad cero. En datos válidos, dataQuality=OriginalLotReceipt.

**Límite de interpretación:** las reposiciones o devoluciones al mismo lote no reinician su recepción original. Esta edad describe el registro del lote, no la edad exacta de cada unidad ni una antigüedad promedio ponderada. No existe evidencia suficiente para ese cálculo por unidad. No se confunde edad con vencimiento ni se inventan costos. Incluye productos inactivos, identificados mediante productActive, porque sus existencias siguen siendo reales.

```json
{"snapshotAtUtc":"2026-11-30T12:00:00Z","referenceDateUtc":"2026-11-30","lots":[],"truncated":false}
```

## 4. Lotes y vencimientos

Usa expiration_date SQL DATE sin convertirla en instante. El día comercial se calcula en Perú (UTC-05:00), igual que FEFO y Monitoring, sin depender de la zona horaria del sistema operativo. Filtra unidades disponibles positivas y fecha <= día comercial + days. Incluye vencidos anteriores a hoy; days=0 incluye vencidos y vencen hoy. Los lotes sin vencimiento se omiten, no se consideran vencidos. Productos inactivos se mantienen identificados para revisión administrativa.

Cada fila contiene identificación de lote/producto, código, nombre actual, productActive, availableUnits, expirationDate, daysToExpiration y expirationStatus:

- Expired: fecha anterior a hoy; delta negativo.
- ExpiresToday: fecha igual a hoy; delta cero. Es válido durante ese día según la política comercial.
- ExpiringSoon: fecha posterior, dentro de la ventana inclusive.

Orden: vencimiento ascendente y GUID del lote. No evalúa ni crea alertas y no modifica inventario.

```json
{"snapshotAtUtc":"2026-11-30T12:00:00Z","businessDatePeru":"2026-11-30","advanceDays":7,"lots":[],"truncated":false}
```

## 5. Baja rotación descriptiva

Incluye productos activos con stock actual positivo cuyas unidades brutas de detalles de ventas Confirmed, registradas dentro del período, no superen maxSoldUnits. NoRecordedSales significa cero ventas registradas; LowRecordedSales significa entre una unidad y el umbral. Se muestran productId, productName, currentStock, grossSoldUnits, returnedUnitsForPeriodSales y classification. Orden: unidades brutas ascendentes y GUID del producto.

Las devoluciones se agregan aparte por producto y se vinculan a las ventas originales del período. Se incluyen las devoluciones registradas hasta ejecutar la consulta, aunque su fecha sea posterior al período de la venta. No se descuentan del indicador bruto, no equivalen a reembolsos ni permiten afirmar ingresos netos. Se agregan ventas y devoluciones por separado antes de unirlas para evitar multiplicar cantidades cuando existen varias devoluciones.

**No es una predicción de demanda ni una tasa de rotación contable.** Un producto nuevo o no disponible anteriormente puede no registrar ventas por razones distintas de baja demanda; no se conoce su tiempo completo de exposición en catálogo. El stock mostrado es actual y no mide disponibilidad histórica. Productos agotados o inactivos se excluyen del candidato administrativo de baja rotación.

```json
{"period":{"from":"2026-11-01","to":"2026-11-30","timeZone":"UTC"},"maxSoldUnits":5,"products":[],"truncated":false}
```

## 6. Diferencias de conteos y conciliaciones

Consulta inventory_counts e inventory_count_items originales y enlaza inventory_reconciliations y sus detalles mediante LEFT JOIN. from/to filtra counted_at del conteo, no applied_at de la conciliación. No inventa registros para conteos sin detalles. Incluye diferencias cero y el estado original del conteo; no supone que todos los conteos sean elegibles para aplicar ajustes. Orden: fecha del conteo descendente, GUID de conteo y GUID de detalle.

Cada fila contiene countId, countItemId, countedAtUtc, countStatus, productId, productName, lotId nullable, expectedQuantity, countedQuantity, difference, expectedProductVersion nullable, reconciliationId nullable, appliedAtUtc nullable y movementId nullable. reconciliationId identifica una conciliación aplicada; null indica que no se encontró una. movementId puede ser null también en conciliaciones con diferencia cero. Los conteos antiguos/globales conservan lote y versión desconocidos como null; este GET no los reconstruye ni los vuelve elegibles. Las cantidades describen el conteo histórico, nunca stock actual. No aplica conciliaciones.

```json
{"period":{"from":"2026-11-01","to":"2026-11-30","timeZone":"UTC"},"items":[],"truncated":false}
```

## Arquitectura y rendimiento

Queries y modelos de lectura en Application; servicios comprueban permisos y reglas de filtros; puertos separan consultas de persistencia. Repositorios de Infrastructure usan SQL parametrizado a través de EF Core, siguiendo SalesSummary/TopProducts existentes. Cada reporte utiliza un único SELECT: no materializa tablas de negocio completas ni necesita una transacción de escritura. Los Controllers solo adaptan parámetros y respuestas HTTP.

Se proyectan exclusivamente columnas necesarias; agregaciones se ejecutan en SQL y listas tienen límite SQL antes de materializar. Los filtros nuevos de período son comparaciones directas >= y < sobre columnas, evitando OR de fechas opcionales y funciones sobre las columnas filtradas. Las fechas vienen de parámetros, no concatenación. No se modificaron consultas ni contratos de los reportes anteriores. No se agrega un índice sin medir su necesidad. El cambio permite mejores planes posibles, pero no se afirma una mejora de latencia sin EXPLAIN/medición en MySQL. Baja rotación y agregación de mermas pueden requerir recorrer registros del período para obtener resultados completos.

## Verificaciones realizadas (sin ejecutar reportes en MySQL)

- Restore, build y publish Release correctos; compilación sin errores ni advertencias. git diff --check correcto.
- 147 comprobaciones aprobadas HTTP/JWT/Application con repositorio y consulta de identidad dobles. Firma JWT y middleware reales. Se verificaron 401/403/200, rechazo antes de invocar el puerto, filtros, ventanas, fechas inválidas, vacíos, límites, propiedades y permisos del dashboard.
- Reloj controlado: 04:59:59 UTC corresponde al día anterior en Perú; 05:00:00 UTC inicia el nuevo día. Se verificó el corte enviado al repositorio, no el consumo de lotes reales.
- API publicada localmente y arrancada con conexión ficticia no utilizada: OpenAPI registra 64 operaciones. Comparación con el OpenAPI del backend anterior: las 58 operaciones se conservan y las seis nuevas describen Bearer y respuestas 200/400/401/403.
- EF generó las seis proyecciones SQL; se contrastaron aliases de DTO y 110 referencias de columnas con el modelo. HasPendingModelChanges no detectó cambios del esquema. No es validación de sintaxis o materialización contra el servidor.
- Verificadores temporales fuera del repositorio: `%TEMP%/BodeGo-Reporting-Verification/Verify.csproj`. Comando `dotnet run --project "$env:TEMP/BodeGo-Reporting-Verification/Verify.csproj"`; no crea bases ni ejecuta reportes contra MySQL. No forman parte de la entrega ni se recreó tests.
- Solo para preparar un destino se ejecutó un SELECT de metadatos en localhost:3306: `bodego_reporting_verificacion_20261130_a37c90e4` no existe. El servidor reportó 26.10.0. No se creó esa base ni se aplicaron migraciones. La comprobación es temporal: volver a verificar antes de cualquier futura creación.

## Verificación real pendiente y guía manual

Solicitar autorización independiente para crear exclusivamente localhost:3306/bodego_reporting_verificacion_20261130_a37c90e4 y aplicar allí las cinco migraciones existentes. Antes: confirmar host local TCP, puerto, nombre exacto, ausencia de base y conexión efectiva; no usar bases anteriores, bodego_db, Enzonic ni Render. No hay migraciones nuevas de Reporting.

Después de autorizar, con datos ficticios y JWT real:

1. Abrir /scalar en la API local Development conectada solo a esa base. Usar Bearer sin publicar token. Probar cada ruta sin token (401), con Empleado (403), con Administrador (200).
2. Compras: crear Draft, Confirmed y Cancelled; comprobar COUNT y SUM exclusivamente de Confirmed, incluidos límites exactos de medianoche UTC. Un período sin compras devuelve ceros y currency null.
3. Mermas: registrar varias por producto mediante Operations y contrastar cantidades; productsTruncated no debe alterar totales globales del período. No esperar costos históricos.
4. Antigüedad: recibir lotes con fechas reales mediante compras y verificar días UTC y cantidades disponibles. Reponer el mismo lote y comprobar que la fecha original no se presenta como edad exacta de las unidades nuevas. Las pruebas de datos anómalos se prepararán de forma controlada, únicamente en la base aislada.
5. Vencimientos: lotes con fecha anterior, hoy, hoy+7, hoy+8, null y sin unidades; comparar inclusión y clasificación. Probar days=0 y 365. No inventar vencimientos para productos no perecibles.
6. Baja rotación: productos activos con existencias, sin ventas, con ventas escasas y sobre el umbral; comprobar exclusión de Draft/Cancelled. Registrar devolución autorizada y comprobar separación, sin multiplicación ni resta de unidades brutas.
7. Diferencias: conteos globales/históricos y por lote con diferencias negativas, positivas y cero; consultar antes y después de una conciliación autorizada. Contrastar filtro reconciled, lotes/versiones null y movimientos asociados.
8. Probar limit=1 sobre varios grupos/filas para validar orden y truncamiento; parámetros vacíos, repetidos, inválidos y períodos demasiado largos deben responder 400.
9. Capturar SQL parametrizado sin secretos, verificar consultas reales y planes EXPLAIN. Verificar igualdad stock/suma de lotes antes y después de todos los GET, movimientos sin cambios y ninguna entidad rastreada modificada.
10. Confirmar 64 operaciones y compatibilidad del dashboard y de los reportes anteriores. Detener procesos temporales al finalizar. No ejecutar escrituras de prueba en producción.

Quedan pendientes materialización y agregaciones en MySQL real, integridad ante datos ficticios completos, planes/rendimiento, concurrencia de lecturas frente a escrituras, validación específica MySQL 8.4, Linux real y navegación Vue. El frontend no fue modificado: deberá consumir las nuevas respuestas y mostrar advertencias/truncamiento, sin ocultar finanzas únicamente en la interfaz. Scalar de producción se mantiene fuera de este alcance.
