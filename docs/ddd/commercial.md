# Commercial: compras, ventas y devoluciones

El módulo tiene 16 operaciones; la API completa conserva 58. Todos los identificadores siguen siendo GUID. Las lecturas comerciales requieren JWT de Administrador o Empleado. Nunca enviar userId: el responsable procede de la identidad autenticada.

## Permisos por propietario (corrección posterior a Monitoring)

La identidad procede de `ICurrentUser` y del JWT validado, con usuario activo y rol vigente. No se acepta `userId` del cliente para seleccionar el propietario. Los importes de compras propias son una excepción operativa explícita para Empleado; no otorgan acceso al historial de otros usuarios ni a métricas financieras globales.

| Operación | Administrador | Empleado |
|---|---|---|
| GET /api/v1/purchases | Todas | Solo propias |
| GET /api/v1/purchases/{id} | Cualquiera | Solo propia; ajena devuelve 404 |
| GET /api/v1/purchases/{id}/receipt | Cualquiera | Solo propia; ajena devuelve 404 |
| GET /api/v1/sales | Todas | Solo propias |
| GET /api/v1/sales/{id} | Cualquiera | Solo propia; ajena devuelve 404 |
| GET /api/v1/sales/{id}/receipt | Cualquiera | Solo propia; ajena devuelve 404 |
| GET /api/v1/sales/{id}/returns | Cualquiera, según estado | Solo propia; ajena devuelve 404 antes de validar estado |
| POST /api/v1/purchases y /api/v1/sales | Crear | Crear con su identidad |
| PUT de documento, POST cancel y POST confirm | Cualquiera, según estado/revisión | Solo propio, según estado/revisión |
| POST /api/v1/sales/{id}/returns | Permitido según reglas | 403 |
| GET /api/v1/reports/sales-summary y /top-products | Permitido | 403 |

Sin JWT: 401. Una consulta por identificador ajeno recibe el mismo 404 que una consulta inexistente. Las escrituras conservan sus respuestas existentes, incluidos 403 para falta de permiso y 409 para conflictos. Una venta propia no confirmada conserva el 409 al consultar devoluciones. No se cambia el creador original.

Los repositorios aplican `WHERE user_id = identidad` antes de `Include`, materialización o lectura de devoluciones. Administrador no recibe ese filtro. Los listados actuales devuelven colecciones sin paginación; cualquier futura paginación o total debe calcularse sobre esta consulta filtrada. No se filtran colecciones completas en memoria. Application comprueba además que los resultados devueltos por sus puertos pertenezcan al actor cuando corresponde.

No cambia `CommercialResponse` ni `CommercialItemResponse`: `total`, `unitAmount` y `subtotal` siguen presentes para el propietario autorizado. No hay endpoints nuevos ni cambios en GUID, migraciones, FEFO, lotes, transacciones o movimientos.

### Vue

Se revisaron en modo lectura `real-commercial-api.js`, `real-commercial.js`, `backend-workflow.js`, `backend-commercial.js` y los permisos IAM. Empleado conserva creación y lectura de compras y ventas; el flujo GET propio → confirmación → consulta posterior sigue autorizado. No hay cambios obligatorios de JSON ni que quitar la entrada de costos de compras propias. Axios debe continuar enviando Bearer.

Los historiales del Empleado representan ahora sus documentos; adaptar los textos para no presentarlos como historial global. No asumir que los importes sumados en esa pantalla son métricas administrativas. Tratar un 404 de detalle/comprobante ajeno como no disponible. La administración conserva todos los documentos. Verificar limpieza de caché de documentos al cambiar de sesión. No se modificó el frontend; la navegación real en navegador queda pendiente.

### Verificaciones de esta corrección

- 101 verificaciones aprobadas, cero fallidas, en un ejecutable temporal fuera del repositorio. JWT y middleware reales; usuarios, repositorios, creación/edición y sesiones de persistencia son dobles. Las confirmaciones utilizan los servicios y agregados reales sobre una sesión doble. Esto no acredita persistencia, rollback ni concurrencia MySQL.
- HTTP: 401 sin token; listas de Administrador y de dos Empleados; detalles, comprobantes y devoluciones propias/ajenas; 404 ajeno; conservación de importes propios; creación y confirmación propias; rechazo de `userId` arbitrario; restricciones de escritura ajena y devolución administrativa; reportes financieros 401/403.
- Application: rechazo de actor inválido y fallo cerrado ante un repositorio doble que entrega documentos ajenos.
- EF/MySQL: `ToQueryString()` comprobó traducción del filtro de propietario a SQL para compras y ventas. Solo generación SQL, sin abrir conexiones ni ejecutar consultas. `HasPendingModelChanges()` no detectó cambios del modelo.
- API publicada ejecutada localmente en puerto temporal, con conexión ficticia no utilizada: OpenAPI registra 58 operaciones y mantiene contratos Bearer. Solicitudes anónimas de rutas protegidas responden 401 sin acceder a MySQL.
- Restore, build y publish Release correctos; build sin errores ni advertencias. `git diff --check` correcto.

Las comprobaciones anteriores de MySQL descritas más abajo pertenecen a la implementación previa de Commercial. No se repitieron contra MySQL para esta corrección. No se utilizó ninguna base local, Enzonic o Render.

### Guía manual reproducible (solo en una base aislada autorizada)

1. Iniciar sesión mediante POST `/api/v1/auth/login` con Administrador y dos Empleados ficticios. Mantener sus tokens en privado.
2. Crear una compra y una venta por Empleado con los contratos existentes, sin `userId`. Conservar sus identificadores y revisiones.
3. Con cada token GET `/purchases` y `/sales`: cada Empleado ve solo sus documentos; Administrador ve todos. Añadir `?userId=GUID_AJENO` no cambia el alcance.
4. Consultar detalle y comprobante de ambos tipos y GET de devoluciones: propietario obtiene respuesta según estado; otro Empleado recibe 404. Un GUID inexistente también devuelve 404.
5. Editar/cancelar borradores propios y confirmar documentos propios utilizando las revisiones vigentes. Comprobar que el creador sigue siendo el original. Las escrituras ajenas siguen rechazadas.
6. Confirmar con MySQL que los filtros preceden la materialización y que no hay cambios inesperados de stock/lotes/movimientos. Este paso está pendiente para la corrección actual y requiere autorización independiente de la base.
7. POST de devoluciones y GET de ambos reportes financieros: Empleado 403; Administrador conserva acceso según reglas. Sin token, 401. No ejecutar operaciones de prueba en producción.
8. Revisar los contratos de las respuestas y las 58 operaciones de `/openapi/v1.json` en Development. No publicar tokens ni credenciales en capturas.

## Ocho operaciones nuevas

| Método | Ruta | Regla |
|---|---|---|
| PUT | /api/v1/purchases/{id} | Reemplazar detalles de compra Draft |
| POST | /api/v1/purchases/{id}/cancel | Cancelar compra Draft |
| GET | /api/v1/purchases/{id}/receipt | Comprobante interno de compra |
| PUT | /api/v1/sales/{id} | Reemplazar detalles de venta Draft |
| POST | /api/v1/sales/{id}/cancel | Cancelar venta Draft |
| GET | /api/v1/sales/{id}/receipt | Comprobante interno de venta |
| POST | /api/v1/sales/{id}/returns | Registrar devolución, solo Administrador |
| GET | /api/v1/sales/{id}/returns | Consultar devoluciones de venta Confirmed |

Edición y cancelación: propietario o Administrador. Confirmed y Cancelled no se editan. La cancelación conserva documento y detalles; no registra un nuevo motivo o instante de cancelación porque el esquema no los contiene. Respuestas: 200 éxito, 201 nueva devolución, 400 parámetros inválidos, 401 sin identidad, 403 sin permiso, 404 inexistente, 409 estado, revisión, stock o idempotencia incompatibles.

## Recepción con lotes y vencimientos

POST /api/v1/purchases conserva el contrato anterior y admite metadatos opcionales por detalle:

```json
{"items":[{"productId":"GUID_PRODUCTO","lotId":null,"quantity":20,"unitAmount":4.50,"receivedLotCode":"LOTE-DEMO","receivedExpirationDate":"2027-06-30"}]}
```

Utilizar GUID reales del catálogo. Para un producto no perecible, receivedExpirationDate puede ser null. Si no se proporciona código de lote, se genera uno. Varios lotes se representan mediante varios detalles; los índices permiten ese modelo. Con lotId existente se rechazan metadatos contradictorios. Los metadatos de recepción no son válidos en ventas.

La creación y edición no cambian stock. POST /api/v1/purchases/{id}/confirm recibe la mercadería mediante Product y registra movimientos en la misma transacción. No inventa vencimientos ni duplica entradas al repetir la confirmación.

## Edición y cancelación

Las respuestas comerciales incorporan revision, calculada sobre el contenido del documento. Usar la revisión recibida en GET o POST; no calcularla en Vue. Los importes se normalizan a dos decimales para que el almacenamiento DECIMAL no produzca conflictos falsos.

```json
{"expectedRevision":"REVISION_HEXADECIMAL_DE_64_CARACTERES","items":[{"productId":"GUID_PRODUCTO","lotId":null,"quantity":20,"unitAmount":4.50,"receivedLotCode":"LOTE-DEMO","receivedExpirationDate":"2027-06-30"}]}
```

PUT reemplaza los detalles completos; sus identificadores pueden cambiar. En ventas omitir los metadatos de recepción. Para cancelar:

```json
{"expectedRevision":"REVISION_HEXADECIMAL_DE_64_CARACTERES"}
```

Se bloquea la cabecera mediante FOR UPDATE dentro de una transacción para coordinar edición, cancelación y confirmación. El DbContext solo permite retirar detalles originales Draft en el ámbito interno del caso de uso autorizado; no habilita borrados directos ni debilita movimientos o historial confirmado.

## FEFO y fechas calendario

Las ventas consumen primero lotes con fecha más próxima, luego lotes sin vencimiento; desempate por ReceivedAt e Id. Un lote con fecha anterior al día comercial de Perú está vencido. En su fecha de vencimiento todavía es admisible. La política utiliza UTC-05:00 para el día comercial; los instantes se mantienen en UTC. El lote explícito también debe ser del producto, tener disponibilidad y no estar vencido. Se rechaza insuficiencia sin persistir descuentos parciales.

PurchaseItem.ReceivedExpirationDate y ProductLot.ExpirationDate usan DateOnlyCalendarConverter: DateOnly se convierte en DateTime con Kind Unspecified y hora cero, conservando columna SQL DATE. EF conserva null sin invocar el convertidor. No hay conversión de zona horaria ni pérdida del día calendario. Corrige la materialización DateTime del proveedor MySQL. La comprobación del modelo no detecta cambios de esquema: este ajuste no añade una migración ni modifica manualmente el snapshot.

## Comprobantes internos

Los GET receipt retornan identificación, tipo, estado, fechas, creador, responsables de confirmación obtenidos de movimientos, revisión, total y detalles con importes registrados, lotes y vencimientos disponibles. isTaxDocument es false: no son comprobantes SUNAT. CurrentProductName y CurrentCreatorName son nombres actuales, no instantáneas históricas. Un comprobante Draft no acredita recepción o venta confirmada.

## Devoluciones

POST /api/v1/sales/{id}/returns requiere una venta Confirmed, Administrador y cabecera Idempotency-Key con un GUID nuevo por intención de devolución:

```json
{"reason":"Devolución de demostración","items":[{"saleItemId":"GUID_DETALLE_VENTA","quantity":1,"merchandiseFit":true,"restockRequested":true,"lotId":"GUID_LOTE_ORIGINAL"}]}
```

La misma clave y contenido retorna la devolución existente (200, Idempotency-Replayed: true); la misma clave con contenido diferente responde 409. Un registro nuevo responde 201. No generar otra clave al reintentar una solicitud cuyo resultado se desconoce.

Se bloquea primero la venta y después los productos en orden determinista. La suma de devoluciones de cada detalle no puede superar lo vendido. Una restricción única protege la clave por venta. Se guardan devolución, stock, lotes y movimientos SaleReturn en una sola transacción.

Solo se reincorpora mercadería apta, solicitada para reintegro, con lote original suficientemente acreditado por los movimientos y no vencido. No se infiere una distribución entre detalles que el historial no registra. Si falta evidencia, la devolución se registra sin incrementar stock y con explicación. Una devolución previa de lote desconocido limita conservadoramente posteriores reintegros. No se modifica el documento vendido ni sus precios. No hay reembolsos, pagos ni cálculo de ingresos netos: Reporting continúa usando totales históricos de ventas confirmadas.

GET returns retorna saleId, returns y quantities; cada resumen incluye saleItemId, soldQuantity, returnedQuantity y remainingReturnableQuantity. No confundir esta consulta con las existencias actuales.

## Persistencia y despliegue pendiente

Migraciones nuevas generadas con EF Core, sin cambiar la inicial:

- 20261128052906_RegistrarLotesRecepcion: dos columnas opcionales en purchase_items.
- 20261128054154_RegistrarDevolucionesVentas: sale_returns y sale_return_items, claves, índices y restricciones; incorpora SaleReturn conservando los valores de tipos anteriores.

El esquema resultante contiene 16 tablas de negocio más __EFMigrationsHistory. La segunda migración también actualiza restricciones de movimientos y añade una clave alternativa a sale_items. MySQL ejecuta DDL con commits implícitos: revisar el script y detener escritores antes de un despliegue autorizado. No se aplicó a producción. No ejecutar Down sobre datos importantes.

## Verificación ejecutada

Destino exclusivo: localhost:3306/bodego_commercial_verificacion_20261128_7d9e41a3. Se conservaron los datos ficticios existentes, sin recrear ni limpiar la base.

- 120 comprobaciones reales HTTP/EF/MySQL: ocho rutas, JWT, revisiones, compra Draft anteriormente fallida, fechas guardadas y recuperadas, lotes con fecha y null, compras confirmadas, FEFO, vencidos, stock y lotes, permisos, cancelaciones, devoluciones parciales, límites e idempotencia.
- Concurrencia real de devoluciones: misma clave produce una creación y una repetición; claves distintas que excederían lo vendido producen un éxito y un 409.
- Rollback real mediante fallo inyectado antes del commit después de SaveChanges, comprobando ausencia de efectos persistidos. Este escenario utiliza llamada Application con identidad de prueba, no equivale a otra prueba HTTP de JWT.
- Venta con varios detalles e insuficiencia: no quedan descuentos ni movimientos parciales.
- 31 comprobaciones sin MySQL de dominio/Application/modelo con dobles y conversión: fechas extremas admitidas, bisiesto, null y Kind Unspecified.

Los verificadores se ejecutaron fuera del repositorio; no se recreó tests. Quedan pendientes ejecución real en Linux/Render, pruebas de carga prolongada y fallos de red/caída del servidor. No se afirma haber probado Docker localmente. El orden FEFO es independiente del identificador de zona de Windows/Linux, pero la ejecución Linux queda pendiente.

## Guía manual en Scalar y Workbench

Usar solo una base de demostración autorizada. Iniciar sesión y enviar Authorization: Bearer TOKEN, sin guardar tokens en archivos compartidos. Crear categoría y producto con stock cero; registrar compra de 20 con lote y fecha futura, confirmar y consultar stock 20. Registrar venta de 3 a 6.00, confirmar y consultar stock 17. Consultar ambos receipt. Devolver una unidad apta al lote original: stock 18; repetir la misma clave y comprobar que permanece 18. Si el lote no puede acreditarse, no esperar reintegro.

```sql
SELECT DATABASE();
SELECT id, stock, version FROM products;
SELECT id, product_id, lot_code, expiration_date, quantity_available FROM product_lots;
SELECT id, status, total FROM purchases;
SELECT id, received_lot_code, received_expiration_date FROM purchase_items;
SELECT id, status, total FROM sales;
SELECT id, sale_id, user_id, idempotency_key, created_at FROM sale_returns;
SELECT return_id, sale_item_id, quantity, lot_id, restocked, disposition_reason FROM sale_return_items;
SELECT product_id, movement_type, quantity_delta, source_type, source_id FROM inventory_movements;
SELECT p.id, p.stock, COALESCE(SUM(l.quantity_available),0) AS lot_stock
FROM products p LEFT JOIN product_lots l ON l.product_id=p.id
GROUP BY p.id,p.stock;
```

Antes de cualquier migración verificar host, puerto y DATABASE(). Vue debe enviar expectedRevision para editar/cancelar, metadatos opcionales de recepción y clave idempotente por devolución. No enviar userId; no tratar estos comprobantes como documentos tributarios. Las categorías y productos conservan sus GUID.

## Correcciones de revisión del PR #15

La confirmación de venta obtiene el día comercial después de adquirir todos los bloqueos de productos y antes de validar vencimientos y asignar lotes. Una comprobación con reloj controlado simula la espera cruzando medianoche: el lote del día anterior se rechaza sin descontar unidades ni generar movimientos.

RegistrarDevolucionesVentas no admite reversión automática: Down lanza NotSupportedException antes de añadir operaciones al MigrationBuilder. Esto evita borrar las tablas y descubrir después movimientos SaleReturn incompatibles con las restricciones antiguas. La recuperación debe hacerse mediante una migración correctiva hacia adelante revisada, preservando datos. No ejecutar database update hacia una migración anterior; para revertir varias migraciones EF podría procesar otras antes de llegar a esta barrera. La protección aquí cubre el Down de esta migración, no operaciones manuales de un administrador SQL.
