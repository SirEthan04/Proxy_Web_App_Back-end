# Operations: mermas, conteos y conciliaciones

La API contiene 53 operaciones; Operations tiene 10, incluidas cinco nuevas. Conserva GUID, JWT, conteos confirmados al crearlos y movimientos históricos inmutables. Un conteo no modifica stock; una conciliación autorizada posterior sí lo ajusta.

## Contratos y permisos

| Método | Ruta | Permiso | Resultado |
|---|---|---|---|
| GET | /api/v1/wastes | Administrador/Empleado | Listado de mermas |
| POST | /api/v1/wastes | Administrador/Empleado | Merma y descuento atómico |
| GET | /api/v1/wastes/{id} | Administrador/Empleado | NUEVO: detalle real, 404 si falta |
| GET | /api/v1/inventory-movements | Administrador/Empleado | Historial de movimientos |
| GET | /api/v1/inventory-movements/{id} | Administrador/Empleado | NUEVO: detalle firmado, origen y responsable |
| POST | /api/v1/inventory-counts | Administrador/Empleado | Conteo Confirmed, sin ajustar existencias |
| GET | /api/v1/inventory-counts/{id} | Administrador/Empleado | Conteo original y detalles |
| GET | /api/v1/inventory-counts | Administrador/Empleado | NUEVO: listado paginado |
| POST | /api/v1/inventory-counts/{id}/reconciliations | Solo Administrador | NUEVO: aplicar conciliación |
| GET | /api/v1/inventory-counts/{id}/reconciliations | Administrador/Empleado | NUEVO: historial del ajuste |

Usar Authorization: Bearer TOKEN obtenido de IAM; no guardar tokens en el repositorio. El backend comprueba usuario activo y rol vigente. Nunca enviar userId para atribuir una escritura: procede de la identidad validada. Sin token: 401; sin permiso: 403; parámetros inválidos: 400; registro inexistente: 404; conflicto de estado, versión o conciliación: 409.

## Consultas nuevas

GET wastes/{id} devuelve id, productId, lotId opcional, userId, quantity, reason y registeredAt. GET inventory-movements/{id} devuelve id, productId, lotId, userId, movementType, quantityDelta, sourceType, sourceId y createdAt. Se reutilizan los Resources existentes, sin inventar nombres históricos ni alterar cantidades.

Listado de conteos:

```http
GET /api/v1/inventory-counts?page=1&pageSize=20&status=Confirmed&from=2026-11-01T00:00:00Z&to=2026-11-30T23:59:59Z
Authorization: Bearer TOKEN
```

Filtros opcionales: from y to inclusivos como instantes DateTimeOffset, userId y productId GUID, status exacto Draft/Confirmed/Cancelled. Usar zona explícita en fechas. Page empieza en 1; pageSize entre 1 y 100. Orden CountedAt descendente e Id ascendente. El total y la página se obtienen bajo RepeatableRead. Filtrar por producto selecciona conteos que lo incluyen, pero el resumen corresponde al conteo completo.

Ejemplo ilustrativo de listado vacío:

```json
{"page":1,"pageSize":20,"totalCount":0,"items":[]}
```

Cada resumen incluye id, userId, countedAt, status, itemCount, differentItemCount y totalDifference. La diferencia total es firmada: faltantes y sobrantes pueden compensarse; no interpretarla sola como ausencia de diferencias. Los listados anteriores de mermas y movimientos conservan su contrato sin paginación.

## Crear conteos y mermas

Obtener GUID de producto y lote con GET /api/v1/products/{id}/lots. Ejemplo de conteo por lote (sustituir los marcadores por GUID reales):

```json
{"notes":"Conteo físico de demostración","items":[{"productId":"GUID_PRODUCTO","lotId":"GUID_LOTE","countedQuantity":12}]}
```

Los nuevos conteos capturan ExpectedProductVersion en el servidor bajo bloqueos transaccionales de productos en orden determinista. Las cantidades esperadas y versiones proceden de lecturas bloqueantes de producto y lotes; se conservan en inventory_count_items. No hay que enviar versiones desde Vue. La respuesta anterior de creación se conserva. El conteo queda Confirmed y NO cambia stock ni genera movimientos.

Para registrar merma se conserva el contrato:

```json
{"productId":"GUID_PRODUCTO","lotId":"GUID_LOTE","quantity":2,"reason":"Mercadería dañada"}
```

La merma sigue su flujo existente de dominio, persistencia y movimiento; no se sustituye por conciliación.

## Aplicar una conciliación

Solo se admiten conteos Confirmed con todos sus detalles por lotes explícitos y ExpectedProductVersion no nula. Los conteos globales por producto y los anteriores a la migración permanecen consultables, pero no conciliables: responderán 409. Registrar un conteo nuevo por lotes; nunca inventar su distribución ni rellenar versiones históricas.

```http
POST /api/v1/inventory-counts/GUID_CONTEO/reconciliations
Authorization: Bearer TOKEN_ADMINISTRADOR
Idempotency-Key: GUID_NUEVO_POR_INTENCION
Content-Type: application/json

{"reason":"Regularización del conteo físico revisado"}
```

No se reciben cantidades, usuario ni lotes alternativos en este POST: los ajustes salen exclusivamente del conteo original. Propiedades JSON desconocidas se rechazan. Motivo obligatorio de hasta 255 caracteres. La clave debe ser un GUID no vacío.

- Primera aplicación: 201 y Idempotency-Replayed: false.
- Misma clave y mismo motivo después de Trim: 200, misma conciliación e Idempotency-Replayed: true, sin nuevos movimientos.
- Misma clave y otro motivo, o una segunda clave para el conteo: 409.
- Conteo antiguo, global, estado no elegible, versión obsoleta o stock incoherente: 409.
- Conteo que no existe: 404.

La respuesta incluye id, countId, userId, appliedAt UTC, reason, status Applied e items. Cada detalle incluye id, countItemId, productId, lotId, previousQuantity, resultingQuantity, quantityDelta y movementId nullable. GET de conciliaciones devuelve [] o una colección con ese mismo recurso. Se distingue la fotografía original del ajuste posterior; no se modifica el estado ni los detalles originales.

## Integridad, concurrencia y trazabilidad

1. Bloquear primero la cabecera del conteo con FOR UPDATE. Esto serializa reintentos y solicitudes distintas del mismo conteo.
2. Comprobar existencia del usuario activo y conciliación previa antes de efectos. Una restricción única en count_id impide duplicados incluso si otro cliente eludiera el flujo normal.
3. Bloquear productos por Id ascendente y sus lotes. Verificar versiones originales una sola vez por producto antes de modificar cualquiera de sus lotes.
4. Exigir igualdad entre stock de producto y suma de lotes y entre cantidades esperadas y actuales de cada lote contado. Cambios de catálogo que aumenten Version también invalidan el conteo conservadoramente.
5. Validar capacidad del stock final y del contador de versión. Aplicar reducciones antes de aumentos por producto para evitar desbordamientos intermedios.
6. Usar Product.ReceiveStock(lotId, cantidad) y Product.RemoveStock(lotId, cantidad), siempre sobre el lote explícito. No hay selección FEFO/FIFO para distribuir ajustes.
7. Registrar un InventoryMovement CountAdjustment por diferencia no nula, con usuario real y source_type InventoryReconciliation/source_id igual al GUID de conciliación. Diferencia cero conserva detalle sin movimiento y no incrementa Version.
8. Guardar productos, lotes, conciliación, detalles y movimientos una sola vez dentro de una transacción ReadCommitted. Ante error se revierte; los conflictos de versión, unicidad y bloqueo se comunican como 409. Consultar el resultado antes de reintentar después de un fallo de comunicación.

No se modifica Product ni el significado de MovementType. Las escrituras existentes de cantidades encontradas pasan por los métodos de Product e incrementan Version; las modificaciones de ProductLot son internas al dominio. Esto no protege contra cambios SQL manuales fuera de la aplicación: evitarlos.

ProtectHistory añade protección de conciliaciones e impide modificaciones de conteos ya confirmados. Conserva las protecciones anteriores de Commercial, devoluciones y movimientos. El historial de conciliación no se elimina ni se edita por HTTP.

Los lotes vencidos conservan su fecha: contar o ajustar su cantidad física no los vuelve aptos para venta. Commercial continúa excluyéndolos mediante FEFO. La medición física es responsabilidad del operador: durante la toma de cantidades se deben coordinar las operaciones del local; el backend no puede acreditar cuándo se midieron unidades fuera del sistema.

## Migración y operación segura

Migración nueva: 20261128192024_RegistrarConciliacionesInventario.

Añade expected_product_version nullable, las tablas inventory_reconciliations/inventory_reconciliation_items, índices únicos por conteo, clave alternativa del detalle original y FKs restrictivas al conteo, usuario, lote, detalle y movimiento. Los detalles enlazan el conteo/producto original mediante FK compuesta; Application comprueba además el lote exacto del detalle inmutable. CHECKs protegen cantidades, diferencias y presencia de movimiento. No rellena versiones antiguas. Resultado previsto: 18 tablas de negocio más __EFMigrationsHistory.

La migración inicial y las de Commercial no se modificaron. El snapshot fue generado por EF, no editado manualmente. Down falla con NotSupportedException antes de generar operaciones: recuperar con una migración correctiva hacia adelante para no destruir historial. MySQL puede realizar commits implícitos de DDL; el script no equivale a una migración de esquema totalmente reversible.

No se aplicó esta migración a ninguna base. Antes de ejecutarla, confirmar servidor, puerto y nombre exacto y obtener autorización. No ejecutar contra bodego_db, Inventory/Commercial de pruebas, Enzonic o Render.

## Verificaciones realizadas y pendientes

- Build después de cada commit y Publish Release correctos.
- 16 comprobaciones de consultas Operations con dobles aprobadas.
- 26 comprobaciones de conciliación con dobles/modelo: diferencias positivas/negativas/cero, lotes exactos, versiones obsoletas, conteos antiguos/globales, idempotencia, permisos de Application, serialización simulada, coherencia, guard histórico y Down sin operaciones destructivas.
- 35 comprobaciones anteriores de Commercial sin MySQL aprobadas.
- OpenAPI local: 53 operaciones; cinco rutas nuevas documentadas y respuestas HTTP 401 sin token. La API de esta comprobación no accedió a MySQL.

Los verificadores están fuera del repositorio; no se recreó tests. Una exclusión por rol en dobles no equivale a una prueba HTTP/MySQL 403, ni un semáforo en memoria demuestra FOR UPDATE. Quedan pendientes la aplicación real de la migración, persistencia, consultas traducidas por MySQL, JWT con usuarios reales, 403, rollback después de SaveChanges, dos solicitudes simultáneas y carreras con Commercial/mermas/catálogo. No se declara el módulo validado con MySQL hasta ejecutar esos escenarios en una base nueva autorizada.

## Guía manual y Workbench

Solo en una base aislada autorizada: preparar un producto mediante compra confirmada para obtener lotes reales. Anotar stock, lotes y Version. Crear un conteo por lotes con una diferencia positiva, otra negativa y otra cero. Comprobar que el conteo no cambia inventario. Conciliar como Administrador; verificar diferencias exactas y stock igual a suma de lotes. Repetir la clave y comprobar mismos IDs y cantidades; cambiar motivo y comprobar 409. Intentar como Empleado: 403. Cambiar un producto después de otro conteo: conciliación 409 sin efectos.

```sql
SELECT DATABASE();
SELECT id, stock, version FROM products;
SELECT id, product_id, quantity_available, expiration_date FROM product_lots;
SELECT id, count_id, product_id, lot_id, expected_quantity, counted_quantity,
       difference, expected_product_version FROM inventory_count_items;
SELECT id, count_id, user_id, reason, applied_at FROM inventory_reconciliations;
SELECT reconciliation_id, count_item_id, product_id, lot_id, previous_quantity,
       resulting_quantity, quantity_delta, movement_id FROM inventory_reconciliation_items;
SELECT id, product_id, lot_id, user_id, movement_type, quantity_delta, source_type, source_id
FROM inventory_movements WHERE source_type='InventoryReconciliation';
SELECT p.id,p.stock,COALESCE(SUM(l.quantity_available),0) AS lot_stock
FROM products p LEFT JOIN product_lots l ON l.product_id=p.id GROUP BY p.id,p.stock;
```

Pruebas pendientes de concurrencia: mantener bloqueada la cabecera desde una segunda conexión, lanzar dos POST y liberar; esperar una creación y una repetición (misma clave) o un 409 (clave distinta). Inyectar un fallo después de SaveChanges antes de Commit y comprobar que ningún efecto persista. Nunca usar datos de producción para estas verificaciones.

Vue debe enviar Bearer, usar lotes explícitos al contar y generar una clave por intención de conciliación, conservándola durante reintentos. Debe mostrar 409 como necesidad de revisar o volver a contar; no reintentar creando claves nuevas automáticamente. No ofrecer una acción de conciliación al Empleado ni ocultar la distinción entre conteo y ajuste.