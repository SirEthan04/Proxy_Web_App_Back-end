# Monitoring y dashboard: contratos vigentes

La rama añade cinco operaciones a las 53 anteriores: total 58. Monitoring mantiene dominio y Commands/Queries; Reporting usa modelos de lectura. No hay tareas periódicas: las condiciones se actualizan solo al ejecutar una evaluación. Consultar alertas o dashboard no genera alertas.

## Endpoints y permisos

| Método | Ruta | Permiso |
|---|---|---|
| POST | /api/v1/alerts/evaluations | Administrador |
| PATCH | /api/v1/alerts/{id}/attention | Administrador o Empleado |
| GET | /api/v1/alert-rules | Administrador |
| PUT | /api/v1/alert-rules | Administrador |
| GET | /api/v1/reports/dashboard | Administrador o Empleado, con respuesta por rol |

GET /api/v1/alerts y GET /api/v1/alerts/{id} ahora requieren Administrador o Empleado. Los reportes existentes GET /api/v1/reports/sales-summary y GET /api/v1/reports/top-products requieren Administrador, conservando rutas y respuestas. Vue debe enviar Authorization: Bearer TOKEN. Los permisos efectivos se deciden en el backend con el usuario y rol vigentes; no por lo que oculte Vue.

## Reglas y fechas

Configuración inicial única: advanceDays=7; lowStockEnabled, outOfStockEnabled, expiringEnabled y expiredEnabled en true; version=0.

- Agotado: producto activo con stock=0.
- Stock bajo: producto activo con 0 < stock <= Product.MinimumStock. Agotado y stock bajo son excluyentes; deshabilitar agotado no lo convierte en stock bajo.
- Próximo a vencer: producto activo, lote con unidades, fecha no nula y entre hoy y hoy+advanceDays, ambos incluidos.
- Vencido: fecha anterior a hoy. En su fecha de vencimiento no está vencido, aunque puede alertarse como próximo a vencer.
- Productos inactivos y lotes sin unidades o sin fecha no generan alertas nuevas. No se inventan fechas.

El día de vencimiento es el día comercial de Perú, UTC-05:00. Las fechas DATE siguen siendo días calendario; los instantes de auditoría son UTC. Las políticas de Monitoring no dependen de Commercial ni de los nombres de zona de Windows/Linux. Stock y mínimo permanecen en Inventory.

## Evaluar alertas

```http
POST /api/v1/alerts/evaluations
Authorization: Bearer TOKEN_ADMINISTRADOR
Idempotency-Key: GUID_NUEVO_POR_EVALUACION
Content-Type: application/json

{"reason":"Revisión de existencias antes de abrir la bodega"}
```

Idempotency-Key debe ser GUID no vacío. El motivo es obligatorio, admite 255 caracteres y se normaliza con Trim. Misma clave y motivo equivalente devuelve la evaluación original sin consultar otra fotografía ni repetir efectos, incluso si cambiaron reglas o inventario. Una clave ya usada con otro motivo responde 409. Usar una nueva clave para evaluar nuevamente. No se acepta userId ni parámetros desconocidos.

Respuesta 200: id, userId, evaluatedAt, businessDate, rulesVersion, productsExamined, lotsExamined, createdAlertIds, resolvedAlertIds y conditionsStillActive. La cabecera Idempotency-Replayed indica true/false.

Ejemplo conceptual de inventario vacío; los marcadores deben sustituirse por valores reales:

```json
{"id":"GUID_EVALUACION","userId":"GUID_ADMIN","evaluatedAt":"2026-12-01T12:00:00Z","businessDate":"2026-12-01","rulesVersion":0,"productsExamined":0,"lotsExamined":0,"createdAlertIds":[],"resolvedAlertIds":[],"conditionsStillActive":0}
```

La evaluación guarda motivo, actor, versión de reglas, política versión 1, fotografía de productos/lotes, candidatos y resultado. La evidencia original de cada alerta no se reescribe en evaluaciones posteriores. Esto permite interpretar la condición según los datos observados, sin afirmar que siga vigente en tiempo real.

La configuración se bloquea con FOR UPDATE y se comparte entre evaluación, atención y actualización de reglas. Las lecturas de productos y lotes comparten RepeatableRead. Se admite un máximo de 5000 productos y 20000 lotes por evaluación; si se supera o el stock no coincide con la suma de lotes, se responde 409 sin aplicar efectos. No se escriben productos, precios, lotes ni movimientos.

Una clave estable diferencia condición/producto/lote; un índice único nullable impide alertas activas duplicadas. Pending y Attended conservan la clave mientras la condición siga detectándose. Si desaparece, el evaluador pasa la alerta gestionada a Resolved, registra motivo/fecha y libera la clave. Una recurrencia posterior crea otro GUID, conservando el episodio anterior. Desactivar una condición se aplica en la siguiente evaluación y resuelve sus episodios gestionados con un motivo explícito.

No se actualiza el historial por cambios de reglas sin evaluación. No se permite una alerta falsa para compensar datos incoherentes. Un conflicto de persistencia revierte la transacción; ante un fallo de comunicación consultar/reintentar con la misma clave antes de crear otra intención.

## Atender y distinguir legado

```http
PATCH /api/v1/alerts/GUID_ALERTA/attention
Authorization: Bearer TOKEN_ADMIN_O_EMPLEADO
```

Sin cuerpo. Pending pasa a Attended mediante Attend(), con actor y fecha UTC. La condición permanece activa. Repetir devuelve 200 y conserva la primera atención, incluso si solicita otro usuario. Resolved responde 409. Inexistente: 404; GUID inválido: 400.

Los Resources de alertas conservan sus campos anteriores y añaden condition, evidence, evaluationId, isCurrent, isUnverifiedLegacy, resolvedAt y resolutionReason. Evidence representa la fotografía original, no los valores actuales.

Las alertas históricas mantienen estados, textos y fechas originales. Sus nuevos campos permanecen null: isUnverifiedLegacy=true e isCurrent=false. No se les asigna evidencia inventada ni se resuelven automáticamente. Pueden atenderse explícitamente si siguen Pending. Se muestran separadas en el dashboard; la ausencia de clave no significa que se haya demostrado la desaparición de su condición.

## Configurar reglas

GET /api/v1/alert-rules devuelve:

```json
{"advanceDays":7,"lowStockEnabled":true,"outOfStockEnabled":true,"expiringEnabled":true,"expiredEnabled":true,"version":0}
```

PUT reemplaza los campos editables con versión esperada:

```json
{"advanceDays":14,"lowStockEnabled":true,"outOfStockEnabled":true,"expiringEnabled":true,"expiredEnabled":true,"expectedVersion":0}
```

Todos los campos son obligatorios. Anticipación entre 0 y 365. Versión obsoleta: 409; parámetros inválidos: 400. Se incrementa la versión y se devuelve la configuración nueva. Es válido deshabilitar explícitamente las cuatro condiciones. El umbral de stock por producto no se copia a esta tabla.

## Dashboard y reportes financieros

```http
GET /api/v1/reports/dashboard?from=2026-11-01&to=2026-11-30
Authorization: Bearer TOKEN
```

Ambas fechas yyyy-MM-dd o ninguna; máximo 366 días inclusivos. Por defecto, últimos 30 días calendario UTC hasta hoy. El período financiero es UTC, coherente con los reportes existentes, y no el calendario comercial usado para vencimientos.

La respuesta incluye from, to, periodTimeZone="UTC", canViewFinancialMetrics y operations:

- productsCount: todo el catálogo; activeProductsCount: solo activos.
- lowStockProductsCount: activos con stock positivo <= mínimo; outOfStockProductsCount: activos con stock cero.
- activeStockUnits: suma de unidades de productos activos; no valor monetario ni reconstrucción histórica.
- pendingManagedAlerts, attendedActiveAlerts: episodios gestionados con clave activa.
- unverifiedLegacyPendingAlerts: legado pendiente sin evidencia.
- lastEvaluationAt: última evaluación completada o null.

Los indicadores operativos reflejan la fotografía actual; las alertas pueden estar desactualizadas si no se ha reevaluado. Los filtros financieros no retrotraen existencias.

Administrador recibe además financial con confirmedSalesCount, grossSalesAmount, confirmedPurchasesCount y grossPurchasesAmount, filtrados por registered_at y status Confirmed. No cuenta Draft/Cancelled. Son importes brutos registrados, no utilidad, caja ni netos de devoluciones. El modelo no almacena moneda por documento; no se inventan conversiones.

Empleado no recibe la propiedad financial: tampoco se ejecuta su consulta financiera. canViewFinancialMetrics=false. No depender de ocultar campos en Vue. El repositorio usa agregaciones SQL y una transacción de lectura consistente; no materializa tablas completas para construir el dashboard.

## Persistencia y migración pendiente

Única migración nueva: 20261201005455_RegistrarEvaluacionesAlertas.

Añade alert_rules y alert_evaluations y seis columnas opcionales a alerts. La fila de reglas se inserta como id=1; PK y CHECK id=1 impiden configuraciones paralelas. El índice único de idempotency_key protege evaluaciones y el índice único de active_key permite múltiples NULL para historial/legado. Las FKs hacia evaluación, usuario, producto y lote son restrictivas. Los CHECK preservan coherencia de atención, resolución, condición y evidencia JSON.

La columna condition se conserva. En el commit 5 se corrigieron exclusivamente las referencias a ese identificador reservado dentro de ck_alerts_condition y ck_alerts_managed usando backticks. Se regeneraron los metadatos mediante EF; el snapshot no se editó manualmente. El backend conserva una sola migración nueva y el mismo identificador. Los archivos temporales de scaffolding no forman parte del proyecto.

Las migraciones anteriores permanecen intactas. Down lanza NotSupportedException antes de producir operaciones destructivas: recuperación mediante migración correctiva hacia adelante. MySQL DDL puede hacer commits implícitos; el script debe revisarse y aplicarse con escritores detenidos en un despliegue autorizado. Una revisión del SQL no equivale a ejecución MySQL.

La migración se aplicó únicamente en la base local autorizada bodego_monitoring_verificacion_20261130_c84a6f2d; no se aplicó en Enzonic ni producción. No ejecutar EnsureCreated ni migraciones automáticas al arrancar. No cambiar Enzonic o Render durante esta preparación. Las instancias que utilicen el nuevo código necesitarán que la migración se aplique previamente de forma coordinada.

## Verificación ejecutada sin base de datos

- 27 comprobaciones de políticas y contratos: stock, inactivos, vencimientos, ventana inclusiva, null, reglas desactivadas, medianoche, bisiesto y borde de calendario.
- 36 comprobaciones de servicios/modelo con dobles: generación, evidencia, idempotencia, recurrencia, atención, resolución, legado, versiones de reglas, permisos, serialización por rol, modelo y Down sin operaciones.
- 36 comprobaciones HTTP/JWT con firma real y dobles de usuarios/persistencia: 401/403, cinco rutas, reportes administrativos, JSON de Empleado sin financial, validaciones, atención y repetición idempotente.
- OpenAPI del proceso publicado localmente: 58 operaciones y cinco rutas nuevas documentadas con Bearer. Build y Publish Release correctos. EF confirma ausencia de diferencias entre modelo y snapshot.

Los verificadores se ejecutaron fuera del repositorio: no se recreó tests. La concurrencia mediante semáforo y la restauración en memoria prueban el contrato del doble, no los bloqueos ni el rollback de MySQL. La autenticación de usuarios en las pruebas HTTP no consultó MySQL. Las comprobaciones iniciales anteriores no usaron MySQL; las verificaciones reales posteriores se detallan a continuación.

La verificación posterior utilizó exclusivamente la base local autorizada. Permanecen pendientes ejecución específica en MySQL 8.4, Linux real, carga prolongada y carreras simultáneas contra escrituras de otros contextos. No se afirma haber ensayado una actualización con alertas anteriores presentes antes del DDL: el legado se verificó mediante filas con campos nuevos nulos en el esquema migrado.

## Comprobación manual posterior a la autorización

En Scalar, entrar con Administrador y configurar Bearer. Obtener reglas, crear inventario ficticio mediante los endpoints existentes y evaluar con una clave nueva. Consultar alertas. Repetir la misma clave: mismo ID y resultado. Otra clave sobre el mismo inventario: ninguna alerta activa duplicada. Atender como Empleado: conservar vigencia. Reponer stock mediante compra válida y reevaluar: resolver el episodio agotado/bajo. No modificar directamente el stock mediante SQL para probarlo.

Probar lotes de ayer, hoy, límite de ventana, mañana fuera de ventana y sin fecha. No esperar actualizaciones sin evaluación explícita. Cambiar reglas con versión vigente; repetir versión obsoleta: 409. Probar ambos roles en dashboard y confirmar ausencia física de financial en la respuesta del Empleado.

Solo después de autorizar el destino se podrán ejecutar lecturas de Workbench como:

```sql
SELECT DATABASE();
SELECT * FROM alert_rules;
SELECT id,user_id,evaluated_at,rules_version FROM alert_evaluations;
SELECT id,product_id,lot_id,alert_type,status,`condition`,active_key,evaluation_id,
       created_at,attended_at,resolved_at FROM alerts;
SELECT active_key,COUNT(*) FROM alerts WHERE active_key IS NOT NULL
GROUP BY active_key HAVING COUNT(*)>1;
```

No compartir contraseñas, User Secrets, claves JWT ni tokens. Vue debe adaptar sus permisos para sales-summary/top-products y las nuevas acciones, conservar la clave de cada intención durante reintentos y distinguir Attended de Resolved.
## Corrección de precisión y resultados reales posteriores

El primer intento de verificación se detuvo con 77 comprobaciones aprobadas y una fallida: la fecha de atención de la primera respuesta no coincidía exactamente con la repetición. Se reprodujo el defecto antes de cambiar código. El proveedor truncaba el séptimo decimal del instante enviado, mientras una conversión SQL explícita a DATETIME(6) redondeaba. No se modificó indebidamente el responsable.

MonitoringInstant normaliza instantes UTC al microsegundo más cercano (empates hacia arriba) antes de asignarlos y construir respuestas. Se entregan exactamente seis decimales al proveedor, evitando un segundo truncamiento/redondeo. Se aplica a CreatedAt, AttendedAt, ResolvedAt y EvaluatedAt y al instante compartido de la evaluación. No convierte zonas, no cambia columnas DATETIME(6) ni DateOnly y no reescribe fechas históricas. Repetir una atención conserva la fecha y responsable persistidos, incluso para alertas anteriores a la corrección.

Después de corregir: 15 comprobaciones reales de regresión temporal, 52 de continuación funcional y 66 de cierre, todas aprobadas. Son 133 comprobaciones HTTP/EF/MySQL posteriores a la corrección (incluyen verificaciones de preparación repetidas, no 133 escenarios únicos). Además pasaron 12 comparaciones de precisión mediante SELECT con el proveedor y SQL real, incluidos empates, cambio de segundo y de día; dos límites adicionales se probaron sin base.

Se verificaron dashboard poblado, exclusión de Draft/Cancelled, propiedad financial ausente para Empleado, resolución tras reposición real, historial, cambios de reglas/versiones e idempotencia. Dos evaluaciones concurrentes con la misma clave produjeron el mismo ID y una sola evaluación persistida; claves distintas no duplicaron condiciones activas. Dos atenciones simultáneas devolvieron el mismo responsable y fecha, coincidentes con SQL. Evaluación y actualización esperaron el mismo bloqueo y utilizaron una configuración completa.

Un fallo inyectado después de SaveChanges y antes del commit revirtió inserciones de evaluación, liberaciones de claves y cambios de estado/fecha de alertas. Esa prueba ejecutó Application/EF sobre MySQL real con una identidad de prueba; no fue otra prueba HTTP de JWT. Se comprobó el reintento con la clave original tras rollback. INSERT inválidos dentro de transacciones revertidas probaron índices únicos, singleton y CHECK de condición y evidencia JSON; no se borraron ni actualizaron registros históricos para forzar errores.

El servidor local informa 26.10.0: no se presenta esta ejecución como una validación real sobre MySQL 8.4. Los datos ficticios y las bases quedaron conservados. Las suites previas sin MySQL se repitieron satisfactoriamente. La autorización y la corrección no incluyen publicación ni despliegue.