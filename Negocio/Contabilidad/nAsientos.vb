Imports Datos
Imports Entidades

Public Class nAsientos
    Implements IDisposable
    Dim objnAsientos As New dAsientos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnAsientos IsNot Nothing Then
            objnAsientos.Dispose()
            objnAsientos = Nothing
        End If
    End Sub

    Public Sub spCopiarAsiento(ByRef IdEmpresa As Integer, ByRef IdAsientoAnterior As String, ByRef IdAsientoNuevo As String, ByRef Fecha As Date, ByRef Usuario As String, ByRef Moneda As Boolean)
        objnAsientos.spCopiarAsiento(IdEmpresa, IdAsientoAnterior, IdAsientoNuevo, Fecha, Usuario, Moneda)
    End Sub

    Public Sub acAsientos(ByRef objAsientoMaestro As e_cAsientoMaestro, ByRef objAsientoDetalle As e_cAsientoDetalle, ByRef Modulo As Integer)
        objnAsientos.acAsientos(objAsientoMaestro, objAsientoDetalle, Modulo)
    End Sub

    Public Sub spContabilizarPlanilla(ByRef IdEmpresa As Integer, ByRef IdNomina As Integer, ByRef IdPlanilla As Integer, ByRef IdAsiento As String, ByRef Usuario As String)
        objnAsientos.spContabilizarPlanilla(IdEmpresa, IdNomina, IdPlanilla, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarLiquidacion(ByRef IdEmpresa As Integer, ByRef IdLiquidacion As Integer, ByRef IdEmpleado As Integer, ByRef IdAsiento As String, ByRef Usuario As String)
        objnAsientos.spContabilizarLiquidacion(IdEmpresa, IdLiquidacion, IdEmpleado, IdAsiento, Usuario)
    End Sub

    Public Sub acRevertirAsientos(ByRef objAsientoMaestro As e_cAsientoMaestro)
        objnAsientos.acRevertirAsientos(objAsientoMaestro)
    End Sub

    Public Sub spAnularCheques(ByRef objAsientoMaestro As e_cAsientoMaestro, ByRef Documento As String, ByRef TC As Double)
        objnAsientos.spAnularCheques(objAsientoMaestro, Documento, TC)
    End Sub

    Public Function CargarDF(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Return objnAsientos.CargarDF(IdEmpresa, Fecha)
    End Function

    Public Function CargarCCM(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Return objnAsientos.CargarCCM(IdEmpresa, Fecha)
    End Function

    Public Sub AplicarCierreMensual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        objnAsientos.AplicarCierreMensual(IdEmpresa, Fecha, Comprobantes)
    End Sub

    Public Sub DesaplicarCierreMensual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        objnAsientos.DesaplicarCierreMensual(IdEmpresa, Fecha, Comprobantes)
    End Sub

    Public Function CargarCCA(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Return objnAsientos.CargarCCA(IdEmpresa, Fecha)
    End Function

    Public Sub AplicarCierreAnual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        objnAsientos.AplicarCierreAnual(IdEmpresa, Fecha, Comprobantes)
    End Sub

    Public Sub DesaplicarCierreAnual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        objnAsientos.DesaplicarCierreAnual(IdEmpresa, Fecha, Comprobantes)
    End Sub

    Public Function ImprimirAsientos(ByVal IdEmpresa As Integer, ByVal IdAsiento As String, FechaInicial As String, FechaFinal As String) As DataSet
        Return objnAsientos.ImprimirAsientos(IdEmpresa, IdAsiento, FechaInicial, FechaFinal)
    End Function

    Public Function ImprimirAsientosxModulo(ByVal IdEmpresa As Integer, ByVal IdAsiento As String, FechaInicial As String, FechaFinal As String, Modulo As Integer) As DataSet
        Return objnAsientos.ImprimirAsientosxModulo(IdEmpresa, IdAsiento, FechaInicial, FechaFinal, Modulo)
    End Function

    Public Function ImprimirBalanzaComprobacion(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirBalanzaComprobacion(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirBalanzaComprobacionAAA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirBalanzaComprobacionAAA(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirBalanzaComprobacionAAASCA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirBalanzaComprobacionAAASCA(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirBalanzaComprobacionSCA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirBalanzaComprobacionSCA(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirLibroCuentasMayor(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirLibroCuentasMayor(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirLibroMayorCA(ByVal IdEmpresa As Integer, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirLibroMayorCA(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirSituacionFinanciera(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer, ByVal Monto As Double)
        Return objnAsientos.ImprimirSituacionFinanciera(IdEmpresa, FechaInicial, FechaFinal, Nivel, Monto)
    End Function

    Public Function ImprimirEstadoResultado(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer, ByVal TotalIngresos As Double, ByVal UtilidadoPerdida As Double)
        Return objnAsientos.ImprimirEstadoResultado(IdEmpresa, FechaInicial, FechaFinal, Nivel, TotalIngresos, UtilidadoPerdida)
    End Function

    Public Function ImprimirAuxiliar(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Cuenta As String) As DataSet
        Return objnAsientos.ImprimirAuxiliar(IdEmpresa, FechaInicial, FechaFinal, Cuenta)
    End Function

    Public Function ImprimirLibroAuxiliar(ByVal IdEmpresa As String, RazonSocial As String, Uc As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Cuenta As String) As DataSet
        Return objnAsientos.ImprimirLibroAuxiliar(IdEmpresa, RazonSocial, Uc, FechaInicial, FechaFinal, Cuenta)
    End Function

    Public Function ImprimirLibroDiario(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirLibroDiario(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Function ImprimirLibroDiarioCA(ByVal IdEmpresa As Integer, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Return objnAsientos.ImprimirLibroDiarioCA(IdEmpresa, FechaInicial, FechaFinal, Nivel)
    End Function

    Public Sub CargarBGAcumulativo(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarBGAcumulativo(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarBGMensual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarBGMensual(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarBGMensualCAA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarBGMensualCAA(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarBGMensualCMA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarBGMensualCMA(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarERAcumulativo(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERAcumulativo(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarERMensualCAA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERMensualCAA(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarERMensualCMA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERMensualCMA(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub EliminarDetalleAsiento(IdEmpresa As String, IdAsiento As String, Id As Integer)
        objnAsientos.EliminarDetalleAsiento(IdEmpresa, IdAsiento, Id)
    End Sub

    Public Sub EliminarAsientoContable(IdEmpresa As Integer, IdAsiento As String)
        objnAsientos.EliminarAsientoContable(IdEmpresa, IdAsiento)
    End Sub

    Public Sub CambiarFechaAsiento(IdEmpresa As String, IdAsiento As String, ByRef IdAsientoNuevo As String, Fecha As String, Moneda As Boolean)
        objnAsientos.CambiarFechaAsiento(IdEmpresa, IdAsiento, IdAsientoNuevo, Fecha, Moneda)
    End Sub

    Public Sub CargarERAcumulativoSCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERAcumulativoSCAnual(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarERMensualCAASCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERMensualCAASCAnual(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub CargarERMensualCMASCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        objnAsientos.CargarERMensualCMASCAnual(IdEmpresa, FechaFinal, Periodo, Nivel)
    End Sub

    Public Sub spContabilizarEntradas(ByRef IdEmpresa As Integer, ByRef IdEntrada As String, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarEntradas(IdEmpresa, IdEntrada, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarSalidas(ByVal IdEmpresa As Integer, ByVal IdSalida As String, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarSalidas(IdEmpresa, IdSalida, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarTraslados(ByVal IdEmpresa As Integer, ByVal IdTraslado As String, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarTraslados(IdEmpresa, IdTraslado, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarFacturasCredito(ByRef IdEmpresa As Integer, ByRef IdFactura As String, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarFacturasCredito(IdEmpresa, IdFactura, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarFacturasCreditoCosto(ByRef IdEmpresa As Integer, ByRef IdFactura As String, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarFacturasCreditoCosto(IdEmpresa, IdFactura, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarROC(ByRef IdEmpresa As Integer, ByRef IdROC As Integer, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarROC(IdEmpresa, IdROC, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarRetIndep(ByRef IdEmpresa As Integer, ByRef IdDocumento As Integer, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarRetIndep(IdEmpresa, IdDocumento, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarNCCxP(ByRef IdEmpresa As Integer, ByRef IdPago As Integer, ByRef IdCompra As String, ByRef NoFactura As String,
                                   ByRef IdProveedor As Integer, ByRef TipoPago As String, ByRef IdTipoNC As Integer, ByRef Referencia As String, ByRef Moneda As String,
                                   ByRef TC As Double, ByRef TCP As Double, ByRef ValorC As Double, ByRef ValorD As Double, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarNCCxP(IdEmpresa, IdPago, IdCompra, NoFactura, IdProveedor, TipoPago, IdTipoNC, Referencia, Moneda, TC, TCP, ValorC, ValorD, IdAsiento, Usuario)
    End Sub

    Public Sub spContabilizarAnticiposAplicadosProveedores(ByRef IdEmpresa As Integer, ByRef IdPago As Integer, ByRef IdCompra As String, ByRef NoFactura As String,
                                   ByRef IdProveedor As Integer, ByRef TipoPago As String, ByRef Referencia As String, ByRef Moneda As String,
                                   ByRef TC As Double, ByRef TCP As Double, ByRef ValorC As Double, ByRef ValorD As Double, ByRef IdAsiento As String, Usuario As String)
        objnAsientos.spContabilizarAnticiposAplicadosProveedores(IdEmpresa, IdPago, IdCompra, NoFactura, IdProveedor, TipoPago, Referencia, Moneda, TC, TCP, ValorC, ValorD, IdAsiento, Usuario)
    End Sub
End Class
