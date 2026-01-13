Imports System.Data.SqlClient
Imports Entidades
Public Class dDocumentosBancos : Inherits dConectarBD

    Public Sub spbcTransferencia(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcTransferencias", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeDocumentos.IdEmpresa
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeDocumentos.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeDocumentos.IdCuenta
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeDocumentos.NoCuenta
        cm.Parameters.Add("@IdBancoD", SqlDbType.Int).Value = objeDocumentos.IdBancoD
        cm.Parameters.Add("@IdCuentaD", SqlDbType.Int).Value = objeDocumentos.IdCuentaD
        cm.Parameters.Add("@NoCuentaD", SqlDbType.VarChar).Value = objeDocumentos.NoCuentaD

        If objeDocumentos.IdDocumento = "" Then
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
            cm.Parameters("@IdDocumento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdDocumento").Size = 50
            cm.Parameters("@IdDocumento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
        End If

        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeDocumentos.Fecha
        cm.Parameters.Add("@IdTipoDocumento", SqlDbType.Int).Value = objeDocumentos.IdTipoMovimiento
        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objeDocumentos.Banco
        cm.Parameters.Add("@NoDocumento", SqlDbType.VarChar).Value = objeDocumentos.NoDocumento
        cm.Parameters.Add("@IdFactura", SqlDbType.Int).Value = objeDocumentos.IdFactura
        cm.Parameters.Add("@Transaccion", SqlDbType.Bit).Value = objeDocumentos.Transaccion
        cm.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = objeDocumentos.Beneficiario
        cm.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = objeDocumentos.IdProveedor
        cm.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objeDocumentos.Concepto
        cm.Parameters.Add("@MontoC$", SqlDbType.Float).Value = objeDocumentos.MontoC
        cm.Parameters.Add("@MontoU$", SqlDbType.Float).Value = objeDocumentos.MontoU
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objeDocumentos.TC
        cm.Parameters.Add("@TCP", SqlDbType.Float).Value = objeDocumentos.TCP
        cm.Parameters.Add("@MontoLetras", SqlDbType.VarChar).Value = objeDocumentos.MontoLetras
        cm.Parameters.Add("@Contabilizado", SqlDbType.Bit).Value = objeDocumentos.Contabilizado
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objeDocumentos.AsientoContable
        cm.Parameters.Add("@Conciliado", SqlDbType.Bit).Value = objeDocumentos.Conciliado
        cm.Parameters.Add("@FechaConciliacion", SqlDbType.VarChar).Value = objeDocumentos.FechaConciliacion
        cm.Parameters.Add("@Anulado", SqlDbType.Bit).Value = objeDocumentos.Anulado
        cm.Parameters.Add("@Comentario", SqlDbType.VarChar).Value = objeDocumentos.Comentario
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeDocumentos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeDocumentos.Um
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeDocumentosD.Linea
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeDocumentosD.CuentaC
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeDocumentosD.NombreCuenta
        cm.Parameters.Add("@DebeC$", SqlDbType.Float).Value = objeDocumentosD.DebeC
        cm.Parameters.Add("@DebeU$", SqlDbType.Float).Value = objeDocumentosD.DebeU
        cm.Parameters.Add("@HaberC$", SqlDbType.Float).Value = objeDocumentosD.HaberC
        cm.Parameters.Add("@HaberU$", SqlDbType.Float).Value = objeDocumentosD.HaberU
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objeDocumentosD.Documento
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeDocumentos.Moneda
        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objeDocumentosD.RUC
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeDocumentosD.RazonSocial
        cm.Parameters.Add("@Factura", SqlDbType.VarChar).Value = objeDocumentosD.Factura
        cm.Parameters.Add("@SubTotal", SqlDbType.Float).Value = objeDocumentosD.SubTotal
        cm.Parameters.Add("@FechaEmision", SqlDbType.Date).Value = objeDocumentosD.FechaEmision
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objeDocumentosD.IdRetencion
        cm.Parameters.Add("@NumeroRetencion", SqlDbType.VarChar).Value = objeDocumentosD.NumeroRetencion

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeDocumentos.IdDocumento = IIf(IsDBNull(cm.Parameters("@IdDocumento").Value), "", cm.Parameters("@IdDocumento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spReactivarChequeAnulado(IdEmpresa As Integer, IdDocumento As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spReactivarChequeAnulado", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = IdDocumento

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub acDocumentos(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcDocumentos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeDocumentos.IdEmpresa
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeDocumentos.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeDocumentos.IdCuenta
        If objeDocumentos.IdDocumento = "" Then
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
            cm.Parameters("@IdDocumento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdDocumento").Size = 50
            cm.Parameters("@IdDocumento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
        End If
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeDocumentos.NoCuenta
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeDocumentos.Fecha
        cm.Parameters.Add("@IdTipoDocumento", SqlDbType.Int).Value = objeDocumentos.IdTipoMovimiento
        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objeDocumentos.Banco
        cm.Parameters.Add("@NoDocumento", SqlDbType.VarChar).Value = objeDocumentos.NoDocumento
        cm.Parameters.Add("@IdFactura", SqlDbType.Int).Value = objeDocumentos.IdFactura
        cm.Parameters.Add("@Transaccion", SqlDbType.Bit).Value = objeDocumentos.Transaccion
        cm.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = objeDocumentos.Beneficiario
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeDocumentos.IdProveedor
        cm.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objeDocumentos.Concepto
        cm.Parameters.Add("@MontoC$", SqlDbType.Float).Value = objeDocumentos.MontoC
        cm.Parameters.Add("@MontoU$", SqlDbType.Float).Value = objeDocumentos.MontoU
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objeDocumentos.TC
        cm.Parameters.Add("@MontoLetras", SqlDbType.VarChar).Value = objeDocumentos.MontoLetras
        cm.Parameters.Add("@Contabilizado", SqlDbType.Bit).Value = objeDocumentos.Contabilizado
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objeDocumentos.AsientoContable
        cm.Parameters.Add("@Conciliado", SqlDbType.Bit).Value = objeDocumentos.Conciliado
        cm.Parameters.Add("@FechaConciliacion", SqlDbType.VarChar).Value = objeDocumentos.FechaConciliacion
        cm.Parameters.Add("@Anulado", SqlDbType.Bit).Value = objeDocumentos.Anulado
        cm.Parameters.Add("@Comentario", SqlDbType.VarChar).Value = objeDocumentos.Comentario
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeDocumentos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeDocumentos.Um
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeDocumentosD.Linea
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeDocumentosD.CuentaC
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeDocumentosD.NombreCuenta
        cm.Parameters.Add("@DebeC$", SqlDbType.Float).Value = objeDocumentosD.DebeC
        cm.Parameters.Add("@DebeU$", SqlDbType.Float).Value = objeDocumentosD.DebeU
        cm.Parameters.Add("@HaberC$", SqlDbType.Float).Value = objeDocumentosD.HaberC
        cm.Parameters.Add("@HaberU$", SqlDbType.Float).Value = objeDocumentosD.HaberU
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objeDocumentosD.Documento
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeDocumentos.Moneda
        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objeDocumentosD.RUC
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeDocumentosD.RazonSocial
        cm.Parameters.Add("@Encargado", SqlDbType.VarChar).Value = objeDocumentos.Encargado
        cm.Parameters.Add("@Factura", SqlDbType.VarChar).Value = objeDocumentosD.Factura
        cm.Parameters.Add("@SubTotal", SqlDbType.Float).Value = objeDocumentosD.SubTotal
        cm.Parameters.Add("@FechaEmision", SqlDbType.Date).Value = objeDocumentosD.FechaEmision
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeDocumentosD.IdCentroCosto
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objeDocumentosD.IdRetencion
        cm.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = objeDocumentos.IdEncargado
        cm.Parameters.Add("@CajaChica", SqlDbType.Bit).Value = objeDocumentos.CajaChica
        cm.Parameters.Add("@NumeroRetencion", SqlDbType.VarChar).Value = objeDocumentosD.NumeroRetencion
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeDocumentos.IdDocumento = IIf(IsDBNull(cm.Parameters("@IdDocumento").Value), "", cm.Parameters("@IdDocumento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub acDocumentosAnticiposProveedores(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcDocumentosAnticipos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeDocumentos.IdEmpresa
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeDocumentos.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeDocumentos.IdCuenta
        If objeDocumentos.IdDocumento = "" Then
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
            cm.Parameters("@IdDocumento").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdDocumento").Size = 50
            cm.Parameters("@IdDocumento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = objeDocumentos.IdDocumento
        End If
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeDocumentos.NoCuenta
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeDocumentos.Fecha
        cm.Parameters.Add("@IdTipoDocumento", SqlDbType.Int).Value = objeDocumentos.IdTipoMovimiento
        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objeDocumentos.Banco
        cm.Parameters.Add("@NoDocumento", SqlDbType.VarChar).Value = objeDocumentos.NoDocumento
        cm.Parameters.Add("@IdFactura", SqlDbType.Int).Value = objeDocumentos.IdFactura
        cm.Parameters.Add("@Transaccion", SqlDbType.Bit).Value = objeDocumentos.Transaccion
        cm.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = objeDocumentos.Beneficiario
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeDocumentos.IdProveedor
        cm.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objeDocumentos.Concepto
        cm.Parameters.Add("@MontoC$", SqlDbType.Float).Value = objeDocumentos.MontoC
        cm.Parameters.Add("@MontoU$", SqlDbType.Float).Value = objeDocumentos.MontoU
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objeDocumentos.TC
        cm.Parameters.Add("@TCP", SqlDbType.Float).Value = objeDocumentos.TCP
        cm.Parameters.Add("@MontoLetras", SqlDbType.VarChar).Value = objeDocumentos.MontoLetras
        cm.Parameters.Add("@Contabilizado", SqlDbType.Bit).Value = objeDocumentos.Contabilizado
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objeDocumentos.AsientoContable
        cm.Parameters.Add("@Conciliado", SqlDbType.Bit).Value = objeDocumentos.Conciliado
        cm.Parameters.Add("@FechaConciliacion", SqlDbType.VarChar).Value = objeDocumentos.FechaConciliacion
        cm.Parameters.Add("@Anulado", SqlDbType.Bit).Value = objeDocumentos.Anulado
        cm.Parameters.Add("@Comentario", SqlDbType.VarChar).Value = objeDocumentos.Comentario
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeDocumentos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeDocumentos.Um
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeDocumentosD.Linea
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeDocumentosD.CuentaC
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeDocumentosD.NombreCuenta
        cm.Parameters.Add("@DebeC$", SqlDbType.Float).Value = objeDocumentosD.DebeC
        cm.Parameters.Add("@DebeU$", SqlDbType.Float).Value = objeDocumentosD.DebeU
        cm.Parameters.Add("@HaberC$", SqlDbType.Float).Value = objeDocumentosD.HaberC
        cm.Parameters.Add("@HaberU$", SqlDbType.Float).Value = objeDocumentosD.HaberU
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objeDocumentosD.Documento
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeDocumentos.Moneda
        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objeDocumentosD.RUC
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeDocumentosD.RazonSocial
        cm.Parameters.Add("@Encargado", SqlDbType.VarChar).Value = objeDocumentos.Encargado
        cm.Parameters.Add("@Factura", SqlDbType.VarChar).Value = objeDocumentosD.Factura
        cm.Parameters.Add("@SubTotal", SqlDbType.Float).Value = objeDocumentosD.SubTotal
        cm.Parameters.Add("@FechaEmision", SqlDbType.Date).Value = objeDocumentosD.FechaEmision
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeDocumentosD.IdCentroCosto
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objeDocumentosD.IdRetencion
        cm.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = objeDocumentos.IdEncargado
        cm.Parameters.Add("@CajaChica", SqlDbType.Bit).Value = objeDocumentos.CajaChica
        cm.Parameters.Add("@NumeroRetencion", SqlDbType.VarChar).Value = objeDocumentosD.NumeroRetencion

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeDocumentos.IdDocumento = IIf(IsDBNull(cm.Parameters("@IdDocumento").Value), "", cm.Parameters("@IdDocumento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub EliminarDetalleCheque(IdEmpresa As Integer, IdDocumento As String, Linea As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spEliminarDetalleCheque"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = IdDocumento
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = Linea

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

    Public Function ImprimirMontos(FechaInicio As String, FechaFinal As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirMontosBancos"
        cm.CommandTimeout = 200
        cm.Connection = Conexion
        cm.Parameters.Add("@Fi", SqlDbType.VarChar).Value = FechaInicio
        cm.Parameters.Add("@Ff", SqlDbType.VarChar).Value = FechaFinal
        cm.Connection = Conexion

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
End Class
