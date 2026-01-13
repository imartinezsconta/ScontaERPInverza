Imports System.Data.SqlClient
Imports Entidades

Public Class dAsientos : Inherits dConectarBD
    Public Sub dAsientos()
    End Sub

    Public Sub spCopiarAsiento(ByRef IdEmpresa As Integer, ByRef IdAsientoAnterior As String, ByRef IdAsientoNuevo As String, ByRef Fecha As Date, ByRef Usuario As String, ByRef Moneda As Boolean)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spCopiarAsiento", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsientoAnterior", SqlDbType.VarChar).Value = IdAsientoAnterior
        cm.Parameters.Add("@IdAsientoNuevo", SqlDbType.VarChar).Value = IdAsientoNuevo
        cm.Parameters("@IdAsientoNuevo").SqlDbType = SqlDbType.VarChar
        cm.Parameters("@IdAsientoNuevo").Size = 50
        cm.Parameters("@IdAsientoNuevo").Direction = ParameterDirection.Output
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = Fecha
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario
        cm.Parameters.Add("@MonedaCopia", SqlDbType.Bit).Value = Moneda

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsientoNuevo = cm.Parameters("@IdAsientoNuevo").Value
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub acAsientos(ByRef objAsientoMaestro As e_cAsientoMaestro, ByRef objAsientoDetalle As e_cAsientoDetalle, ByRef Modulo As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spAsientos"
        cm.Connection = Conexion

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objAsientoMaestro.IdEmpresa
        If objAsientoMaestro.IdAsiento = "Esperando..." Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 16
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objAsientoMaestro.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objAsientoMaestro.Descripcion
        cm.Parameters.Add("@TipoAsiento", SqlDbType.Int).Value = objAsientoMaestro.TipoAsiento
        cm.Parameters.Add("@TipoDocumento", SqlDbType.Int).Value = objAsientoMaestro.TipoDocumento
        cm.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objAsientoMaestro.TasaCambio
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objAsientoDetalle.Id
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objAsientoDetalle.Cuenta
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objAsientoDetalle.Documento
        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objAsientoDetalle.RUC
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objAsientoDetalle.RazonSocial
        cm.Parameters.Add("@Factura", SqlDbType.VarChar).Value = objAsientoDetalle.Factura
        cm.Parameters.Add("@SubTotalFactura", SqlDbType.Money).Value = objAsientoDetalle.SubTotalFactura
        cm.Parameters.Add("@DebeCOR", SqlDbType.Money).Value = objAsientoDetalle.DebeCOR
        cm.Parameters.Add("@DebeUSD", SqlDbType.Money).Value = objAsientoDetalle.DebeUSD
        cm.Parameters.Add("@HaberCOR", SqlDbType.Money).Value = objAsientoDetalle.HaberCOR
        cm.Parameters.Add("@HaberUSD", SqlDbType.Money).Value = objAsientoDetalle.HaberUSD
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objAsientoDetalle.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objAsientoDetalle.Um
        cm.Parameters.Add("@Modulo", SqlDbType.Int).Value = Modulo
        cm.Parameters.Add("@FechaEmision", SqlDbType.Date).Value = objAsientoDetalle.FechaEmision
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objAsientoDetalle.IdCentroCosto
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objAsientoDetalle.IdRetencion

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objAsientoMaestro.IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value), "Esperando...", cm.Parameters("@IdAsiento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarPlanilla(ByRef IdEmpresa As Integer, ByRef IdNomina As Integer, ByRef IdPlanilla As Integer, ByRef IdAsiento As String, ByRef Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarPlanilla", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = IdNomina
        cm.Parameters.Add("@IdPlanilla", SqlDbType.Int).Value = IdPlanilla
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value), "", cm.Parameters("@IdAsiento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarLiquidacion(ByRef IdEmpresa As Integer, ByRef IdLiquidacion As Integer, ByRef IdEmpleado As Integer, ByRef IdAsiento As String, ByRef Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarLiquidacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdLiquidacion", SqlDbType.Int).Value = IdLiquidacion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = IdEmpleado
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value), "", cm.Parameters("@IdAsiento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub acRevertirAsientos(ByRef objAsientoMaestro As e_cAsientoMaestro)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spRevertirAsientos"
        cm.Connection = Conexion

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objAsientoMaestro.IdEmpresa
        If objAsientoMaestro.IdAsiento = "Esperando..." Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 16
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objAsientoMaestro.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objAsientoMaestro.Descripcion
        cm.Parameters.Add("@TipoAsiento", SqlDbType.Int).Value = objAsientoMaestro.TipoAsiento
        cm.Parameters.Add("@TipoDocumento", SqlDbType.Int).Value = objAsientoMaestro.TipoDocumento
        cm.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objAsientoMaestro.TasaCambio
        cm.Parameters.Add("@Revertido", SqlDbType.Bit).Value = objAsientoMaestro.Revertido
        cm.Parameters.Add("@AsientoReversion", SqlDbType.VarChar).Value = objAsientoMaestro.AsientoReversion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objAsientoMaestro.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objAsientoMaestro.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objAsientoMaestro.IdAsiento = cm.Parameters("@IdAsiento").Value
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spAnularCheques(ByRef objAsientoMaestro As e_cAsientoMaestro, ByRef Documento As String, ByRef TC As Double)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAnularCheque", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objAsientoMaestro.IdEmpresa
        cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = Documento
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = TC
        If objAsientoMaestro.IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 16
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objAsientoMaestro.IdAsiento
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objAsientoMaestro.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objAsientoMaestro.Descripcion
        cm.Parameters.Add("@TipoAsiento", SqlDbType.Int).Value = objAsientoMaestro.TipoAsiento
        cm.Parameters.Add("@TipoDocumento", SqlDbType.Int).Value = objAsientoMaestro.TipoDocumento
        cm.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objAsientoMaestro.TasaCambio
        cm.Parameters.Add("@Revertido", SqlDbType.Bit).Value = objAsientoMaestro.Revertido
        cm.Parameters.Add("@AsientoReversion", SqlDbType.VarChar).Value = objAsientoMaestro.AsientoReversion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objAsientoMaestro.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objAsientoMaestro.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objAsientoMaestro.IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value), "", cm.Parameters("@IdAsiento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Function CargarDF(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spCDC"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function CargarCCM(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spComprobanteCM"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Sub AplicarCierreMensual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spAplicarCierreMensual"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaTC", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@CompAplicados", SqlDbType.Int).Value = Comprobantes
        cm.Parameters("@CompAplicados").SqlDbType = SqlDbType.Int
        cm.Parameters("@CompAplicados").Direction = ParameterDirection.Output

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            Comprobantes = IIf(IsDBNull(cm.Parameters("@CompAplicados").Value), 0, cm.Parameters("@CompAplicados").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub DesaplicarCierreMensual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spDesaplicarCierreMensual"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaTC", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@CompAplicados", SqlDbType.Int).Value = Comprobantes
        cm.Parameters("@CompAplicados").SqlDbType = SqlDbType.Int
        cm.Parameters("@CompAplicados").Direction = ParameterDirection.Output

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            Comprobantes = IIf(IsDBNull(cm.Parameters("@CompAplicados").Value), 0, cm.Parameters("@CompAplicados").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Function CargarCCA(ByVal IdEmpresa As String, ByVal Fecha As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spComprobanteCA"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Sub AplicarCierreAnual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spAplicarCierreAnual"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaTC", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@CompAplicados", SqlDbType.Int).Value = Comprobantes
        cm.Parameters("@CompAplicados").SqlDbType = SqlDbType.Int
        cm.Parameters("@CompAplicados").Direction = ParameterDirection.Output

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            Comprobantes = IIf(IsDBNull(cm.Parameters("@CompAplicados").Value), 0, cm.Parameters("@CompAplicados").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub DesaplicarCierreAnual(ByVal IdEmpresa As String, ByVal Fecha As String, ByRef Comprobantes As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spDesaplicarCierreAnual"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaTC", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@CompAplicados", SqlDbType.Int).Value = Comprobantes
        cm.Parameters("@CompAplicados").SqlDbType = SqlDbType.Int
        cm.Parameters("@CompAplicados").Direction = ParameterDirection.Output

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            Comprobantes = IIf(IsDBNull(cm.Parameters("@CompAplicados").Value), 0, cm.Parameters("@CompAplicados").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Function ImprimirAsientos(ByVal IdEmpresa As Integer, ByVal IdAsiento As String, FechaInicial As String, FechaFinal As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirAC"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirAsientosxModulo(ByVal IdEmpresa As Integer, ByVal IdAsiento As String, FechaInicial As String, FechaFinal As String, Modulo As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirACxModulo"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Modulo", SqlDbType.Int).Value = Modulo

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirBalanzaComprobacion(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandTimeout = 2500
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBalanzaComprobacion"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirBalanzaComprobacionAAA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBalanzaComprobacionAAA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirBalanzaComprobacionAAASCA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBalanzaComprobacionAAASCA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirBalanzaComprobacionSCA(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBalanzaComprobacionSCA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirLibroCuentasMayor(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLibroCuentasMayor"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirLibroMayorCA(ByVal IdEmpresa As Integer, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLibroMayorCA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirLibroDiario(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLibroDiario"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirLibroDiarioCA(ByVal IdEmpresa As Integer, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLibroDiarioCA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirSituacionFinanciera(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer, ByVal Monto As Double)
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirSF"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel
        cm.Parameters.Add("@PMC", SqlDbType.Money).Value = Monto

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirEstadoResultado(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Nivel As Integer, ByVal TotalIngresos As Double, ByVal UtilidadoPerdida As Double)
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirER"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel
        cm.Parameters.Add("@TotalIngresos", SqlDbType.Money).Value = TotalIngresos
        cm.Parameters.Add("@UtilidadoPerdida", SqlDbType.Money).Value = UtilidadoPerdida

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirAuxiliar(ByVal IdEmpresa As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Cuenta As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spAuxiliarContable"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = Cuenta

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function ImprimirLibroAuxiliar(ByVal IdEmpresa As String, RazonSocial As String, Uc As String, ByVal FechaInicial As String, ByVal FechaFinal As String, ByVal Cuenta As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLibroAuxiliarContable"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = RazonSocial
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Uc
        cm.Parameters.Add("@FechaInicial", SqlDbType.VarChar).Value = FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = Cuenta

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Sub CargarBGAcumulativo(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spcBGAcumulativo"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarBGMensual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spBGMensual"
        cm.CommandText = "spcBGMensual"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarBGMensualCAA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spBGMensualCAA"
        cm.CommandText = "spcBGMensualCAA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarBGMensualCMA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spBGMensualCMA"
        cm.CommandText = "spcBGMensualCMA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERAcumulativo(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spERAcumulativo"
        cm.CommandText = "spcERAcumulativo"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERMensualCAA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spERMensualCAA"
        cm.CommandText = "spcERMensualCAA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERMensualCMA(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        'cm.CommandText = "spERMensualCMA"
        cm.CommandText = "spcERMensualCMA"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub EliminarDetalleAsiento(IdEmpresa As String, IdAsiento As String, Id As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spEliminarDetalleAsiento"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = Id

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub EliminarAsientoContable(IdEmpresa As Integer, IdAsiento As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBorrarAsiento"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CambiarFechaAsiento(IdEmpresa As String, IdAsiento As String, ByRef IdAsientoNuevo As String, Fecha As String, Moneda As Boolean)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spCambiarFechaAsiento"
        cm.Connection = Conexion

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        If IdAsientoNuevo = "Esperando..." Then
            cm.Parameters.Add("@IdNuevoAsiento", SqlDbType.VarChar).Value = IdAsientoNuevo
            cm.Parameters("@IdNuevoAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdNuevoAsiento").Size = 16
            cm.Parameters("@IdNuevoAsiento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdNuevoAsiento", SqlDbType.VarChar).Value = IdAsientoNuevo
        End If
        cm.Parameters.Add("@FechaDestino", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = Moneda

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsientoNuevo = IIf(IsDBNull(cm.Parameters("@IdNuevoAsiento").Value), "Esperando...", cm.Parameters("@IdNuevoAsiento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERAcumulativoSCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spERAcumulativoSCAnual"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERMensualCAASCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spERMensualCAASCAnual"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub CargarERMensualCMASCAnual(IdEmpresa As String, FechaFinal As String, Periodo As String, Nivel As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spERMensualCMASCAnual"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@FechaFinal", SqlDbType.VarChar).Value = FechaFinal
        cm.Parameters.Add("@Periodo", SqlDbType.VarChar).Value = Periodo
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarEntradas(ByRef IdEmpresa As Integer, ByRef IdEntrada As String, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarEntradaCredito", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = IdEntrada
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = cm.Parameters("@IdAsiento").Value.ToString
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarSalidas(ByVal IdEmpresa As Integer, ByVal IdSalida As String, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarSalidas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarTraslados(ByVal IdEmpresa As Integer, ByVal IdTraslado As String, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarTraslados", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdTraslado", SqlDbType.VarChar).Value = IdTraslado
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarFacturasCredito(ByRef IdEmpresa As Integer, ByRef IdFactura As String, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {
            .CommandType = CommandType.StoredProcedure,
            .CommandText = "[spContabilizarFacturasCredito]",
            .CommandTimeout = 5000,
            .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarFacturasCreditoCosto(ByRef IdEmpresa As Integer, ByRef IdFactura As String, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarFacturasCreditoCosto", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarROC(ByRef IdEmpresa As Integer, ByRef IdROC As Integer, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "[spContabilizarROC]", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdROC", SqlDbType.VarChar).Value = IdROC
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarRetIndep(ByRef IdEmpresa As Integer, ByRef IdDocumento As Integer, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarRetIndep", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdDocumento", SqlDbType.Int).Value = IdDocumento
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarNCCxP(ByRef IdEmpresa As Integer, ByRef IdPago As Integer, ByRef IdCompra As String, ByRef NoFactura As String,
                                   ByRef IdProveedor As Integer, ByRef TipoPago As String, ByRef IdTipoNC As Integer, ByRef Referencia As String, ByRef Moneda As String,
                                   ByRef TC As Double, ByRef TCP As Double, ByRef ValorC As Double, ByRef ValorD As Double, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarNotadeCreditoCxP", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = IdPago
        cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = IdCompra
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = NoFactura
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = IdProveedor
        cm.Parameters.Add("@TipoPago", SqlDbType.VarChar).Value = TipoPago
        cm.Parameters.Add("@IdTipoNC", SqlDbType.Int).Value = IdTipoNC
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = Referencia
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = Moneda
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = TC
        cm.Parameters.Add("@TCP", SqlDbType.Float).Value = TCP
        cm.Parameters.Add("@ValorC", SqlDbType.Float).Value = ValorC
        cm.Parameters.Add("@ValorD", SqlDbType.Float).Value = ValorD
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spContabilizarAnticiposAplicadosProveedores(ByRef IdEmpresa As Integer, ByRef IdPago As Integer, ByRef IdCompra As String, ByRef NoFactura As String,
                                   ByRef IdProveedor As Integer, ByRef TipoPago As String, ByRef Referencia As String, ByRef Moneda As String,
                                   ByRef TC As Double, ByRef TCP As Double, ByRef ValorC As Double, ByRef ValorD As Double, ByRef IdAsiento As String, Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spContabilizarAnticipoProveedores", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = IdPago
        cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = IdCompra
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = NoFactura
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = IdProveedor
        cm.Parameters.Add("@TipoPago", SqlDbType.VarChar).Value = TipoPago
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = Referencia
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = Moneda
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = TC
        cm.Parameters.Add("@TCP", SqlDbType.Float).Value = TCP
        cm.Parameters.Add("@ValorC", SqlDbType.Float).Value = ValorC
        cm.Parameters.Add("@ValorD", SqlDbType.Float).Value = ValorD
        If IdAsiento = "" Then
            cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
            cm.Parameters("@IdAsiento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdAsiento").Size = 50
            cm.Parameters("@IdAsiento").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdAsiento = IIf(IsDBNull(cm.Parameters("@IdAsiento").Value.ToString), "", cm.Parameters("@IdAsiento").Value.ToString)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
