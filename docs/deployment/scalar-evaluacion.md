# Scalar para la evaluacion academica de BodeGo

El backend conserva 64 operaciones REST de negocio. Scalar y OpenAPI son documentacion; GET / solo redirige y se excluye del documento con ExcludeFromDescription(). No se aplico el stash historico: se adaptaron manualmente su condicion de publicacion, configuracion y guia. No se recuperaron proyectos de tests.

## Entornos y rutas

La documentacion se publica cuando el entorno es Development O ApiDocumentation:Enabled es true. Development la mantiene disponible incluso con opcion false. Production la desactiva por defecto mediante appsettings.Production.json; si no existe la clave, GetValue<bool> tambien devuelve false.

| Entorno | Variable ApiDocumentation__Enabled | GET / | /scalar | /openapi/v1.json |
|---|---|---|---|---|
| Development | false o ausente | 302 a /scalar | 302 a ruta canonica; UI 200 | 200, 64 operaciones |
| Production | ausente | 404, sin redireccion | 404 | 404 |
| Production | false | 404, sin redireccion | 404 | 404 |
| Production | true | 302 a /scalar | 302 a ruta canonica; UI 200 | 200, 64 operaciones |

La opcion solo agrega rutas de documentacion. No altera rutas REST existentes ni hace publicos endpoints protegidos. La raiz usa redireccion temporal HTTP 302, sin cache permanente. El formato de la ruta canonica lo gestiona la version actual de Scalar; se comprobo el destino HTTP 200, sin afirmar una prueba visual de navegador.

## Activar y desactivar en Render posteriormente

Tras revisar, publicar y desplegar estos commits, configurar en Environment del Web Service:

```text
ApiDocumentation__Enabled=true
```

Mantener ASPNETCORE_ENVIRONMENT=Production y DOTNET_ENVIRONMENT=Production. No usar Development para habilitar Scalar. No se agrego esa variable a Render durante esta implementacion.

Direcciones previstas despues del despliegue:

- https://bodego-api-2puc.onrender.com/ redirige a /scalar.
- https://bodego-api-2puc.onrender.com/scalar muestra la documentacion.
- https://bodego-api-2puc.onrender.com/openapi/v1.json publica el contrato.

Despues de la evaluacion, cambiar ApiDocumentation__Enabled=false o quitar la variable y reiniciar/re desplegar la configuracion del servicio. Comprobar que raiz, Scalar y OpenAPI devuelvan 404. Esto deja de servir la documentacion, pero no elimina copias ya descargadas por visitantes.

Dockerfile y docker-entrypoint.sh permanecen intactos: Production, puerto PORT y escucha 0.0.0.0 se conservan. Las variables de entorno de ASP.NET Core convierten __ en :. No se incluyen secretos en la imagen ni se depende de launchSettings.json. Docker no se construyo ni ejecuto localmente para esta verificacion.

## Bearer JWT y permisos

IamOpenApi.Configure ya registra el esquema HTTP Bearer JWT y la seguridad por operacion. No se duplico ni se introdujeron valores de token, usuarios o contrasenas en Scalar.

1. Abrir Scalar y consultar POST /api/v1/auth/login con credenciales propias introducidas localmente. No compartirlas en capturas ni documentacion.
2. Copiar el accessToken de la respuesta al mecanismo de autenticacion Bearer de Scalar. No guardar un token en appsettings, scripts versionados, ejemplos, URL o configuracion compartida.
3. Comprobar que las solicitudes protegidas incluyan Authorization: Bearer seguido del token. Evitar duplicar el prefijo si Scalar lo agrega automaticamente.
4. GET /api/v1/auth/me requiere identidad valida. Los permisos de cada operacion siguen determinados por el backend y el rol vigente, no por la interfaz de documentacion.
5. Sin JWT valido se responde 401; una identidad sin permiso recibe 403 donde corresponda. La politica por propietario de Commercial conserva 404 para lecturas de documentos ajenos.

Habilitar la documentacion no elimina restricciones JWT. El Administrador conserva sus permisos; Empleado no obtiene acceso a los reportes financieros ni a documentos ajenos. El dashboard sigue omitiendo financial para Empleado. No se desactivaron politicas ni se modificaron CORS o inicializadores administrativos.

La documentacion interactiva permite intentar operaciones de escritura: no usarlas para la evaluacion sobre datos importantes sin una decision consciente. Evitar dejar una sesion administrativa abierta en equipos compartidos; retirar el token de la interfaz y cerrar la sesion al finalizar. No asumir que ocultar Scalar vuelve privada una API publica: la seguridad efectiva esta en cada endpoint.

## Verificacion local realizada

Se arranco la API publicada en cuatro procesos temporales sucesivos con puertos loopback libres, un host de base ficticio database.invalid y clave JWT efimera solo en memoria. Nunca se abrieron conexiones MySQL ni se ejecutaron inicializadores. Todos los procesos se detuvieron al finalizar.

- 50 comprobaciones reales de arranque, HTTP y OpenAPI aprobadas, cero fallidas: tabla de entornos, redireccion exacta 302, UI canonica 200, documento 200/404, exactamente 64 operaciones y ausencia de / en paths.
- Bearer HTTP presente y seguridad por operacion conservada. Se comprobaron 401 sin token en auth/me, compras, ventas y un reporte administrativo en los cuatro entornos.
- 147 comprobaciones HTTP/JWT/Application con dobles aprobadas: JWT firmado y middleware reales; identidad y persistencia dobles. Incluyen 403 para Empleado en reportes administrativos y dashboard sin financial. No equivalen a pruebas MySQL ni a validacion de roles en una base real.
- Restore, build, publish Release y git diff --check correctos. No se modificaron migraciones ni ModelSnapshot.

Verificadores temporales: %TEMP%/BodeGo-Scalar-Verification/Verify.csproj y %TEMP%/BodeGo-Reporting-Verification/Verify.csproj. Se ejecutan mediante dotnet run --project seguido de su ruta. No estan incluidos en Git, no son parte de Docker y no se recreo tests. La comprobacion de Production con variable ausente usa el valor false del JSON publicado.

## Comprobacion manual posterior al despliegue

```powershell
curl.exe -i https://bodego-api-2puc.onrender.com/
curl.exe -I https://bodego-api-2puc.onrender.com/scalar
curl.exe -i https://bodego-api-2puc.onrender.com/openapi/v1.json
curl.exe -i https://bodego-api-2puc.onrender.com/api/v1/auth/me
```

Para comprobar GET de Scalar sin depender del soporte de HEAD, usar curl.exe -i -L con esa URL. Con documentacion activa: raiz 302 hacia /scalar, Scalar termina en 200, documento 200 y auth/me sin token 401. Con documentacion desactivada: raiz, Scalar y documento 404; auth/me sigue 401. Contar los metodos HTTP del documento: 64; no contar recursos de interfaz o la redireccion como operaciones de negocio.

Quedan pendientes navegador real y carga de JavaScript/recursos de Scalar (puede requerir acceso externo a sus recursos), Docker/Linux real, Render, HTTPS/proxy y verificacion desde internet. No se validaron estos puntos ni se cambio el servicio desplegado. Publicar el esquema expone rutas y contratos a cualquiera mientras este habilitado; evitar datos sensibles en ejemplos y desactivar la opcion despues de evaluar.
