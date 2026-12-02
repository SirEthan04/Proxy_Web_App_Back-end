# Inventory: implementación y guía de integración

Estado: ocho endpoints implementados. **Las pruebas reales HTTP/MySQL están PENDIENTES** y deben ejecutarse antes del merge a develop. No se ejecutaron migraciones, INSERT SQL ni pruebas contra MySQL durante esta implementación.

## Alcance y organización

Se reutiliza BodeGo.API, .NET 10, el proveedor MySql.EntityFrameworkCore y BodeGoDbContext.
No se cambia el esquema aprobado de 14 tablas ni las migraciones.

- Domain: Product, Category, ProductLot, Value Objects, validaciones, comandos, consultas, excepciones y contratos de repositorios.
- Application: CategoryCommandService y ProductCommandService registran; CategoryQueryService y ProductQueryService consultan y proyectan resultados.
- Infrastructure: repositorios EF con el DbContext compartido y AddInventory para registrar dependencias.
- Interfaces/REST: controladores, recursos JSON, ensambladores y errores HTTP en español.

CQRS separa mensajes y servicios de escritura y lectura. No requiere MediatR ni bases separadas.
Las consultas EF usan AsNoTracking. Cada registro guarda una entidad con SaveChangesAsync.
No se crean lotes ni movimientos al registrar productos. Commercial y Operations deberán coordinar sus propios movimientos válidos.

## Endpoints

Todos llevan la etiqueta **Inventory** en Scalar.

| Método | Ruta | Respuesta correcta | Errores previstos |
| --- | --- | --- | --- |
| POST | /api/v1/categories | 201 + recurso + Location | 400, 409 |
| GET | /api/v1/categories | 200 + lista | — |
| GET | /api/v1/categories/{id} | 200 + recurso | 400, 404 |
| POST | /api/v1/products | 201 + recurso + Location | 400 |
| GET | /api/v1/products | 200 + lista | — |
| GET | /api/v1/products/{id} | 200 + recurso | 400, 404 |
| GET | /api/v1/products/{id}/lots | 200 + lista | 400, 404 |
| GET | /api/v1/products/low-stock | 200 + lista | — |

Los identificadores son GUID en texto con guiones. GUID inválido o vacío devuelve 400; GUID válido inexistente devuelve 404.
La ruta literal low-stock tiene prioridad sobre {id}; no se interpreta como un GUID.
Los listados de categorías/productos ordenan por nombre e ID; los lotes por received_at e ID. No hay paginación en este alcance.

## JSON exacto de categorías

| Campo | Tipo | Regla |
| --- | --- | --- |
| name | string obligatorio | No blanco; máximo 100 caracteres |
| description | string o null, opcional | Si se envía texto, no blanco; máximo 255 caracteres |

El dominio recorta espacios exteriores. El nombre tiene índice único.
El chequeo previo de duplicados usa la comparación de MySQL; el índice protege también las solicitudes concurrentes.
La comparación de mayúsculas y acentos depende de la collation real del servidor; los dobles unitarios no demuestran esa semántica.

POST /api/v1/categories:

```json
{
  "name": "Abarrotes Inventory",
  "description": "Arroz, azúcar y productos secos"
}
```

También es válido omitir description o enviarlo como null. No enviar id ni active; se asignan en el dominio.
Las propiedades JSON desconocidas se rechazan con 400 en los dos POST.

Respuesta ilustrativa 201, **no resultado de una ejecución MySQL**:

```json
{
  "id": "11111111-1111-4111-8111-111111111111",
  "name": "Abarrotes Inventory",
  "description": "Arroz, azúcar y productos secos",
  "active": true
}
```

Copiar el ID real devuelto y verificar el encabezado Location: /api/v1/categories/{id}.
GET por ID devuelve ese recurso; GET general devuelve un arreglo de recursos de esta forma, o [] si no existen categorías.
Se incluyen las categorías existentes sin filtrar actividad.

## JSON exacto de productos

| Campo | Tipo | Regla |
| --- | --- | --- |
| categoryId | string GUID obligatorio | No vacío; debe existir en categories |
| name | string obligatorio | No blanco; máximo 150 caracteres |
| salePrice | número decimal obligatorio | Entre 0 y 9999999999.99, máximo dos decimales |
| minimumStock | número entero obligatorio | Entre 0 y 2147483647 |

Se permite precio cero según Money y el CHECK existente. No se impone unicidad al nombre de producto porque el esquema no la exige.
Se comprueba existencia de categoría, sin inventar una restricción de actividad que el modelo no contiene.
No enviar stock, lots, version, active ni id. Se rechazan campos adicionales; omitir campos numéricos no equivale a enviarlos como cero.

POST /api/v1/products (reemplazar categoryId con el ID real del POST de categoría):

```json
{
  "categoryId": "11111111-1111-4111-8111-111111111111",
  "name": "Arroz extra Inventory 1 kg",
  "salePrice": 3.50,
  "minimumStock": 5
}
```

Respuesta ilustrativa 201, **no resultado de una ejecución MySQL**:

```json
{
  "id": "22222222-2222-4222-8222-222222222222",
  "categoryId": "11111111-1111-4111-8111-111111111111",
  "name": "Arroz extra Inventory 1 kg",
  "salePrice": 3.50,
  "stock": 0,
  "minimumStock": 5,
  "active": true,
  "version": 0
}
```

Copiar el ID real y comprobar Location: /api/v1/products/{id}.
GET por ID devuelve ese recurso. GET general y GET low-stock devuelven arreglos de recursos de esta misma forma, o [].
El producto nuevo pertenece a low-stock porque 0 <= 5. Incluso con mínimo cero, 0 <= 0 y también pertenece.
La consulta compara el stock persistido con minimum_stock; no calcula ni inventa existencias y no filtra por actividad.

GET /api/v1/products/{id}/lots devuelve [] para un producto nuevo.
Para un producto existente con lotes, cada elemento tiene esta forma ilustrativa:

```json
{
  "id": "33333333-3333-4333-8333-333333333333",
  "productId": "22222222-2222-4222-8222-222222222222",
  "lotCode": "LOTE-REAL",
  "expirationDate": "2027-12-31",
  "quantityAvailable": 4,
  "receivedAt": "2026-11-09T12:00:00Z"
}
```

expirationDate puede ser null. receivedAt representa UTC; MySQL datetime(6) no almacena zona y la serialización de fechas materializadas puede no incluir Z.
No hay POST de lotes en este módulo.

## Errores para probar

Los errores de negocio usan ProblemDetails; los errores de binding/anotaciones usan ValidationProblemDetails.
Los campos type, traceId, instance y el texto técnico de parámetros pueden variar. Verificar status y title o errors según corresponda.

- 400: POST categoría con {"name":" "} o nombre de 101 caracteres; description con 256 caracteres o solo espacios.
- 400: POST producto con nombre vacío/de 151 caracteres, precio -1, precio 1.001, precio 10000000000, mínimo -1, GUID vacío o categoría inexistente.
- 400: omitir categoryId, salePrice o minimumStock; enviar mínimo fraccionario, JSON malformado o stock adicional.
- 400: GET con id igual a texto inválido o GUID vacío.
- 404: GET categoría/producto con GUID válido inexistente; GET lotes de producto inexistente.
- 409: repetir exactamente el POST de categoría existente. No se espera 409 por nombres repetidos de producto.

Ejemplos de cuerpos ProblemDetails abreviados:

```json
{"status":400,"title":"La categoría indicada no existe."}
```

```json
{"status":404,"title":"No se encontró el producto solicitado."}
```

```json
{"status":409,"title":"El nombre de la categoría ya está registrado."}
```

Ejemplo abreviado de validación de campo obligatorio:

```json
{
  "status": 400,
  "title": "Se produjeron uno o más errores de validación.",
  "errors": {"Name":["El nombre de la categoría es obligatorio."]}
}
```

## Procedimiento con Scalar y MySQL (PENDIENTE)

1. Usar feature/inventory, con las 14 tablas previamente preparadas. Revisar la conexión propia conforme a [tablas.md](../database/tablas.md). Guardar credenciales en User Secrets; no en Git. No ejecutar una migración inicial sobre tablas existentes.
2. Ejecutar dotnet restore y dotnet build -c Release desde la raíz.
3. Iniciar en Development: dotnet run --project BodeGo.API -c Release. Usar la URL que indique la terminal y abrir /scalar/v1.
4. Confirmar las ocho operaciones Inventory y las cinco IAM. /openapi/v1.json verifica documentación; esto por sí solo no prueba MySQL.
5. En Scalar abrir POST categories, usar el ejemplo y ejecutar. Guardar status, cuerpo y Location; copiar el ID real. Repetir el mismo POST para 409 y comprobar que no se duplicó la fila.
6. Probar ambos GET de categorías y los casos 400/404.
7. Crear un producto con el ID de categoría copiado. Guardar el ID real y verificar 201, Location, stock = 0 y version = 0. No agregar stock inicial al JSON.
8. Probar GET productos, GET por ID y GET lotes: el producto nuevo debe tener [] con 200. Un ID inexistente debe dar 404.
9. Probar GET low-stock y comprobar que se ejecuta esa ruta, devuelve 200 y contiene el producto creado.
10. Probar todos los errores anteriores; verificar con SELECT que las solicitudes rechazadas no insertaron filas.
11. Registrar resultados reales en el PR antes de aprobar el merge. Mantenerlo abierto si quedan fallos.

## SELECT para comprobar persistencia

Los nombres provienen de las configuraciones Inventory y la convención snake_case de BodeGoDbContext.
Reemplazar los GUID de ejemplo por los IDs reales obtenidos con Scalar.

```sql
SELECT id, name, description, active
FROM categories
ORDER BY name, id;

SELECT id, category_id, name, sale_price, stock, minimum_stock, active, version
FROM products
ORDER BY name, id;

SELECT id, product_id, lot_code, expiration_date, quantity_available, received_at
FROM product_lots
ORDER BY received_at, id;

SELECT id, name, description, active
FROM categories
WHERE id = '11111111-1111-4111-8111-111111111111';

SELECT id, category_id, name, sale_price, stock, minimum_stock, active, version
FROM products
WHERE id = '22222222-2222-4222-8222-222222222222';

SELECT id, product_id, lot_code, expiration_date, quantity_available, received_at
FROM product_lots
WHERE product_id = '22222222-2222-4222-8222-222222222222'
ORDER BY received_at, id;

SELECT COUNT(*) AS category_name_count
FROM categories
WHERE name = 'Abarrotes Inventory';

SELECT id, category_id, name, sale_price, stock, minimum_stock, active, version
FROM products
WHERE stock <= minimum_stock
ORDER BY name, id;
```

Después del POST categoría, debe existir exactamente una fila por el ID devuelto y el nombre enviado. Repetir el POST debe devolver 409 y mantener el conteo por nombre.
Después del POST producto, comprobar category_id, precio, mínimo y stock cero en esa fila. No debe haber lotes para el producto nuevo.
Comparar los IDs del SELECT low-stock con los del GET correspondiente; deben coincidir con el estado actual de la base.

Para probar stock positivo menor/igual/mayor al mínimo, usar productos y lotes reales ya existentes o un flujo válido de Commercial/Operations que registre movimientos de forma coherente.
No ejecutar UPDATE manual de stock ni INSERT ficticio de lotes para esta prueba.
Si todavía no existe tal flujo o esos datos, dejar esos casos de integración pendientes; las pruebas unitarias solo verifican las reglas en objetos aislados.

## Verificaciones sin MySQL

Los proyectos de comprobación se retiraron de esta entrega. Desde la raíz:

```powershell
dotnet restore
dotnet build -c Release
```

Con la API iniciada en Development, revisar manualmente `/openapi/v1.json` y los
contratos Inventory en Scalar. Consultar la sección de procedimiento manual de esta
guía para comprobar respuestas y persistencia; no sustituir una comprobación real
con MySQL por una compilación. Los resultados siguientes corresponden a las suites
históricas, anteriores a su retiro, y no son comandos ejecutables de esta entrega.

## Integración pendiente antes del merge

Resultados ejecutados durante la implementación:

- dotnet restore: correcto (solución y proyecto InventoryChecks).
- dotnet build -c Release: correcto, cero advertencias y cero errores.
- BodeGo.Checks: 76 comprobaciones sin acceso a base de datos.
- BodeGo.IamChecks sin argumentos: 12 comprobaciones unitarias.
- BodeGo.InventoryChecks: 63 comprobaciones sin MySQL.
- OpenAPI en una instancia separada: ocho operaciones Inventory y cinco IAM documentadas.
- El intento de compilación Debug encontró el ejecutable bloqueado por una instancia existente; Release compiló correctamente sin detenerla.

Estos resultados no acreditan integración HTTP/MySQL.

- **PENDIENTE:** los ocho endpoints HTTP con MySQL real, incluidos 201/Location y lectura posterior de filas insertadas.
- **PENDIENTE:** materialización de GUID, Money, StockLevel, fechas, booleanos y valores nulos con datos reales.
- **PENDIENTE:** traducción/ejecución de consultas, comparación de stock y ordenamiento con el proveedor real.
- **PENDIENTE:** comportamiento de unicidad según collation y traducción de error 1062 a 409 en registros concurrentes.
- **PENDIENTE:** FK de categoría y traducción de error 1452 si desaparece entre validación e inserción.
- **PENDIENTE:** validación HTTP real de cuerpos, identificadores, 400, 404, 409 y ruta literal low-stock.
- **PENDIENTE:** lotes reales y stock positivo en los tres límites, mediante datos/movimientos válidos.
- **PENDIENTE:** comprobar que POST producto no altera movimientos ni crea lotes.
- **PENDIENTE:** regresión HTTP/MySQL de IAM por el integrante responsable; su código no se modifica.

## Mantenimiento final de Inventory: ocho operaciones nuevas

Estas operaciones se suman a las ocho originales de Inventory: 16 en el módulo y
40 en toda esta rama. No se agregaron migraciones, paquetes ni cambios en otros
contextos. Los POST existentes de categorías y productos requieren ahora Administrador.
Las lecturas antiguas conservan sus permisos previos.

| Método | Ruta | JSON o parámetros | Acceso |
|---|---|---|---|
| PUT | /api/v1/categories/{id} | name, description opcional | Administrador |
| PATCH | /api/v1/categories/{id}/status | active obligatorio | Administrador |
| DELETE | /api/v1/categories/{id} | Sin body | Administrador |
| PUT | /api/v1/products/{id} | categoryId, name, expectedVersion | Administrador |
| PATCH | /api/v1/products/{id}/sale-price | salePrice, expectedVersion | Administrador |
| PATCH | /api/v1/products/{id}/minimum-stock | minimumStock, expectedVersion | Administrador |
| PATCH | /api/v1/products/{id}/status | active, expectedVersion | Administrador |
| GET | /api/v1/products/{id}/stock-card | from, to, page, pageSize opcionales | Administrador o Empleado |

### Reglas y concurrencia

Conservar GUID. El PUT de producto no acepta precio, mínimo, estado, stock ni lotes;
los campos no reconocidos se rechazan. Los PATCH tampoco admiten stock. Obtener la
versión actual con GET antes de enviar cualquier cambio de producto; cada cambio
incrementa Version y EF verifica su valor original al persistir. Una versión obsoleta
o una escritura concurrente produce 409, no un reintento automático.

Categorías mantienen nombres únicos mediante consulta y restricción MySQL. DELETE
solo elimina categorías sin productos; devuelve 204, 404 si no existe y 409 si está
en uso o una FK aparece concurrentemente. Nunca elimina productos ni historia.
Los PUT y PATCH exitosos devuelven 200 con el recurso actualizado. Errores: 400 por
GUID vacío/malformado o valores inválidos; 404 por recurso inexistente; 409 por
conflicto; 401 sin JWT válido y 403 sin rol permitido.

Una categoría inactiva impide crear o reasignar productos a ella. No desactiva en
cascada los productos existentes ni cambia su inventario. Un producto inactivo
conserva stock y lotes; las confirmaciones comerciales y mermas existentes ya
rechazan productos inactivos. No se modificaron esos casos de uso. Los mínimos se
persisten para las consultas de stock bajo; no se crean alertas automáticamente.

### Ejemplos de solicitudes

Los valores son ilustrativos, no datos insertados ni credenciales. Sustituir los
GUID por los reales y expectedVersion por el obtenido mediante GET.

```json
{"name":"Bebidas","description":"Bebidas sin alcohol"}
```

```json
{"active":false}
```

```json
{"categoryId":"11111111-1111-1111-1111-111111111111","name":"Agua 625 ml","expectedVersion":0}
```

```json
{"salePrice":2.50,"expectedVersion":1}
```

```json
{"minimumStock":6,"expectedVersion":2}
```

```json
{"active":true,"expectedVersion":3}
```

Ejemplo ilustrativo de respuesta de producto, con la versión incrementada:

```json
{"id":"22222222-2222-2222-2222-222222222222","categoryId":"11111111-1111-1111-1111-111111111111","name":"Agua 625 ml","salePrice":2.50,"stock":0,"minimumStock":6,"active":true,"version":4}
```

Los precios aceptan 0..9999999999.99 y como máximo dos decimales; los mínimos son
enteros no negativos. El cambio de precio no modifica detalles de ventas históricas.

### Kardex reconstruido: alcance de los saldos

Ejemplo:

```text
GET /api/v1/products/{id}/stock-card?from=2026-11-01&to=2026-11-30&page=1&pageSize=25
Authorization: Bearer <token de la cuenta de demostración>
```

from/to son fechas yyyy-MM-dd de días UTC inclusivos, desde el año 1000. from no
puede ser posterior a to. page empieza en 1; pageSize está entre 1 y 100, por defecto
25. Una página fuera del resultado devuelve items vacío conservando totalItems.
No hay cambios de zona horaria automáticos a Perú.

La lectura usa una transacción Repeatable Read InnoDB para stock y movimientos de
una misma fotografía. El repositorio conserva el orden SQL CreatedAt e Id. Ese
orden es estable, pero NO garantiza el orden transaccional real, particularmente
en movimientos simultáneos. Entre solicitudes de páginas pueden entrar nuevas
operaciones: la paginación no conserva un snapshot entre peticiones diferentes.

Campos:
- currentStock: existencia REAL observada en esa fotografía.
- recordedNetMovement: suma de deltas de todo el historial registrado, no solo la página.
- inferredUnrecordedOpeningBalance: stock actual menos neto registrado. Es una
  diferencia algebraica; NO acredita un stock inicial real ni un ajuste autorizado.
- historicalCompletenessVerified: siempre false; este esquema no permite certificar
  que nunca faltaron movimientos.
- estimatedPeriodOpeningBalance: estimación anterior al filtro, o null si hay
  discrepancias o falta de datos.
- items: fecha, tipo, entradas/salidas, lote, origen y saldos ESTIMADOS por movimiento.
- warnings: advertencias explícitas sobre integridad y orden.

Se reconstruye hacia atrás anclando al stock actual, sin suponer un origen cero.
Incluso si la diferencia resulta cero, eso no demuestra integridad y los saldos
siguen etiquetados como estimados. Si la diferencia no es cero, no hay movimientos
o algún acumulado es negativo, se omiten las estimaciones (null). Nunca se inventan
movimientos de apertura, ajustes ni saldos históricos exactos.

Los acumulados se calculan sobre el historial completo ANTES de filtrar y paginar;
la página 2 no reinicia el saldo en cero. La primera versión carga el historial del
producto en memoria para reconstruirlo: es funcional para la entrega universitaria,
pero debe optimizarse con agregaciones/ventanas SQL antes de manejar historiales
muy grandes. pageSize limita la respuesta, no el volumen interno leído.

Ejemplo ilustrativo SIN movimientos y stock cero:

```json
{"productId":"22222222-2222-2222-2222-222222222222","currentStock":0,"recordedNetMovement":0,"inferredUnrecordedOpeningBalance":0,"historicalCompletenessVerified":false,"warnings":["Los saldos reconstruidos son estimaciones ancladas al stock actual; no se ha probado la integridad historica.","Orden estable por fecha e identificador; no garantiza la secuencia transaccional real.","No hay datos suficientes o coherentes para mostrar saldos historicos; se omiten las estimaciones por movimiento."],"page":1,"pageSize":25,"totalItems":0,"estimatedPeriodOpeningBalance":null,"items":[]}
```

### Verificación manual y evidencia real

1. Iniciar API local y abrir Scalar en Development. OpenAPI muestra los ocho contratos
   nuevos y Bearer. No activar documentación en Production como parte de este trabajo.
2. Sin token: POST de catálogo y nuevas escrituras deben responder 401.
3. Con Empleado: mantenimiento 403, kardex autorizado. Con Administrador: probar
   exclusivamente en una base aislada autorizada.
4. Corregir categoría, intentar nombre duplicado, alternar active y eliminar una
   categoría libre. Una categoría con producto debe devolver 409.
5. Obtener versión del producto, cambiar catálogo/precio/mínimo/estado. Confirmar
   que GUID, stock, lotes y movimientos permanecen iguales.
6. Reenviar versión antigua: 409. Intentar body con stock, precio negativo, más de
   dos decimales, mínimo negativo, GUID inválido/vacío: 400.
7. Comparar kardex completo con filtros y páginas: no reiniciar acumulados. Probar
   from > to, page=0, pageSize=101. Verificar advertencias y estimaciones null ante
   falta de historia; no modificar stock para simular una discrepancia.
8. Para probar carreras MySQL, usar contextos independientes y una base aislada:
   dos cambios con la misma versión deben producir un éxito y un conflicto; intentar
   borrar una categoría mientras se le asocia un producto debe respetar la FK.

Se ejecutaron 26 verificaciones temporales de dominio/Application y 28 verificaciones
HTTP/JWT/OpenAPI con persistencia doble, fuera del repositorio y sin recrear tests.
Incluyen las 40 operaciones, permisos 401/403, respuestas 400/404/409/204/200, saldos
entre páginas, discrepancias, fechas y conservación de stock. No son pruebas MySQL.

MySQL2610 funciona y se enumeraron mediante SOLO LECTURA seis bases antiguas de
pruebas. No se modificaron. Su nombre no acredita que estén libres ni que su esquema
coincida: falta revisar el historial EF, columnas/FKs y coordinar su uso exclusivo.
Alternativa preferida: autorizar una base NUEVA local bodego_inventory_test_<sufijo>,
verificar host localhost/127.0.0.1:3306 y ese nombre antes de aplicar exclusivamente
la migración existente; nunca bodego_db ni Enzonic. Esta preparación y cualquier
escritura quedan pendientes de autorización/verificación del destino. No se generó
ni aplicó ninguna migración durante este avance.
