# Detalles técnicos de operaciones OpenAPI

Las descripciones principales de Scalar son breves. Se conservan aquí los metadatos originales de los controladores; complementar con las guías DDD de cada módulo.


## CancelPurchaseController.cs

Cancela una compra Draft del propietario o Administrador, sin modificar stock.

## CancelSaleController.cs

Cancela una venta Draft del propietario o Administrador, sin modificar stock.

## CommercialControllers.cs

Administrador consulta todos los documentos; Empleado solo los creados por su identidad JWT. Conserva importes operativos propios.

## CommercialControllers.cs

Administrador o creador autenticado. Un documento ajeno al Empleado responde 404 igual que uno inexistente.

## CommercialControllers.cs

Administrador consulta todos los documentos; Empleado solo los creados por su identidad JWT. Conserva importes operativos propios.

## CommercialControllers.cs

Administrador o creador autenticado. Un documento ajeno al Empleado responde 404 igual que uno inexistente.

## CommercialDraftController.cs

Reemplaza detalles solo en Draft. Requiere expectedRevision vigente; no modifica stock.

## CommercialReceiptController.cs

Comprobante interno no tributario. Administrador o creador autenticado; ajeno responde 404. Precios registrados y nombres actuales del catalogo.

## SaleReceiptController.cs

Comprobante interno de venta para Administrador o creador autenticado; ajeno responde 404. No constituye comprobante SUNAT.

## SaleReturnHistoryController.cs

Consulta devoluciones de venta Confirmed: Administrador o creador autenticado. Venta ajena responde 404 antes de consultar su historial.

## SaleReturnsController.cs

Solo Administrador. Idempotency-Key obligatorio. Reintegro condicionado a aptitud y evidencia del lote original.

## UpdateSaleController.cs

Reemplaza detalles solo en Draft y con expectedRevision vigente; no descuenta stock.

## CategoryStatusController.cs

Activa o desactiva sin borrar productos ni referencias; requiere Administrador.

## DeleteCategoryController.cs

Borrado fisico solo sin productos asociados; 409 si esta en uso; nunca borra historia.

## InventoryMaintenanceController.cs

Reemplaza nombre y descripcion de categoria; GUID permanente, nombre unico; requiere Administrador.

## MinimumStockController.cs

Minimo entero no negativo; expectedVersion obligatorio. No modifica stock real ni genera alertas automaticamente.

## ProductCatalogController.cs

Reemplaza nombre y categoria activa. expectedVersion obligatorio; no acepta stock, precio, minimo ni estado; 409 si cambio.

## ProductStatusController.cs

Baja logica o reactivacion con expectedVersion. Conserva stock, lotes e historia; las confirmaciones existentes rechazan inactivos.

## SalePriceController.cs

Precio 0..9999999999.99, maximo dos decimales; expectedVersion obligatorio; conserva ventas historicas.

## StockCardController.cs

Kardex reconstruido: stock actual real; saldos estimados, nunca historia certificada. Orden fecha/ID no garantiza secuencia transaccional. Filtros UTC inclusivos; pagina no reinicia el saldo. Advertencias de integridad incluidas.

## AlertAttentionController.cs

Atiende Pending sin resolver su condicion. Repetir conserva fecha y responsable originales; Resolved devuelve 409. Se permite atender legado sin inventar vigencia. Sin cuerpo JSON.

## AlertEvaluationsController.cs

Evalua una fotografia consistente con las reglas vigentes. No cambia inventario. Idempotency-Key GUID obligatorio: misma clave y motivo normalizado retorna el resultado anterior sin reevaluar. Actualizacion solo bajo demanda; maximo 5000 productos y 20000 lotes.

## AlertRulesController.cs

Configuracion unica efectiva: anticipacion inclusiva 0..365 dias y cuatro condiciones. Stock bajo: 0 < stock <= minimumStock de Inventory; agotado: stock = 0. Ventana segun dia de Peru; aplicacion en la siguiente evaluacion.

## UpdateAlertRulesController.cs

Reemplaza todas las reglas con expectedVersion. Se aplican en la siguiente evaluacion; no modifica alertas existentes ni inventario. Todas las condiciones pueden deshabilitarse explicitamente.

## InventoryCountsController.cs

Lista conteos sin ajustar stock. Filtros from/to inclusivos como instantes con zona, convertidos a UTC; estado exacto Draft/Confirmed/Cancelled. Orden fecha descendente e Id. TotalDifference es una suma firmada que puede compensar faltantes y sobrantes; DifferentItemCount indica los detalles discrepantes.

## InventoryMovementsController.cs

Consulta un movimiento historico real con cantidad firmada, origen y responsable. No modifica inventario.

## InventoryReconciliationsController.cs

Aplica una sola conciliacion por conteo con lotes y versiones capturadas. Requiere Administrador e Idempotency-Key GUID. Misma clave y motivo normalizado repiten el resultado sin efectos. No redistribuye diferencias globales ni vuelve vendibles los lotes vencidos.

## ReconciliationHistoryController.cs

Historial real, separado del conteo original. Cero o una conciliacion Applied por conteo, con diferencias por lote y GUID de los movimientos; diferencias cero no generan movimiento. Administrador o Empleado.

## WastesController.cs

Consulta una merma real sin alterar existencias. Requiere Administrador o Empleado.

## AnalyticalReportsController.cs

Solo Administrador. Compras Confirmed, cantidad e importe bruto de adquisicion; no utilidad. from/to yyyy-MM-dd ambos o ninguno; UTC inclusivos, defecto 30 dias y maximo 366. Currency null: el modelo no almacena moneda.

## DashboardController.cs

Indicadores actuales de inventario y alertas de la ultima evaluacion. Finanzas solo Administrador y solo Confirmed; importes brutos, no utilidad ni netos de devoluciones. Empleado no recibe financial. Periodo financiero UTC: from/to yyyy-MM-dd inclusivos, ambos o ninguno; defecto ultimos 30 dias, maximo 366. El periodo no reconstruye existencias pasadas.

## ExpiringLotsReportController.cs

Solo Administrador. Lotes disponibles vencidos, vencen hoy o hasta hoy+days inclusive. Dia comercial Peru UTC-05; valido durante vencimiento. days 0..365 defecto 7; limit 1..100 defecto 50. Sin fecha y sin unidades excluidos; incluye productos inactivos identificados. Orden vencimiento/id y aviso truncated. No modifica alertas ni stock.

## InventoryAgingReportController.cs

Solo Administrador. Existencias actuales por lote; corte de edad: fecha UTC al iniciar consulta, dias calendario desde recepcion original. No reconstruye stock historico ni edad de cada unidad repuesta. Incluye productos inactivos identificados; solo lotes con unidades. Fecha futura: ageDays null y advertencia dataQuality. Orden recepcion/id; limit 1..100, defecto 50, truncated indica recorte. Sin costos ni vencimientos inferidos.

## InventoryDiscrepanciesReportController.cs

Solo Administrador. Detalles originales de conteos, incluso diferencia cero, estado y conciliacion posterior identificada por reconciliationId/appliedAt/movementId. No son stock actual ni todos son elegibles para conciliar. lotId y expectedProductVersion historicos pueden ser null, sin reconstruccion. from/to filtra fecha UTC del conteo, inclusivos ambos o ninguno; defecto 30 dias, maximo 366. reconciled true/false opcional; limit 1..100 defecto 50 y truncated. Orden conteo fecha DESC/id/detalle.

## SlowMovingReportController.cs

Solo Administrador. Productos activos con stock actual>0 y unidades brutas de ventas Confirmed <= maxSoldUnits (0..1000000, defecto 5). NoRecordedSales=0; LowRecordedSales=1..umbral. No infiere demanda, antiguedad en catalogo ni ventas netas. Devoluciones de ventas del periodo se muestran separadas, registradas hasta la consulta, sin restarlas ni calcular reembolsos. from/to UTC inclusivos ambos o ninguno, defecto 30 dias, maximo 366. Orden unidades/id; limit 1..100 defecto 50 y truncated.

## WastesReportController.cs

Solo Administrador. Mermas registradas: cantidades fisicas, sin valorizacion historica. Totales del periodo completo y productos principales limitados (1..100, defecto 50); productsTruncated indica recorte. from/to UTC inclusivos ambos o ninguno; defecto 30 dias, maximo 366.
