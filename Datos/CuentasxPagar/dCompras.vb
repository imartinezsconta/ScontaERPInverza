Imports Entidades
Imports System.Data.SqlClient

Public Class dCompras : Inherits dConectarBD

    Public Sub spfaCompras(objeCompras As efaCompras, objeComprasDetalle As efaComprasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaCompras", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCompras.IdEmpresa
        If objeCompras.IdCompra = "0" Then
            cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeCompras.IdCompra
            cm.Parameters("@IdCompra").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdCompra").Size = 50
            cm.Parameters("@IdCompra").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeCompras.IdCompra
        End If
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeCompras.NoFactura
        cm.Parameters.Add("@TipoCompra", SqlDbType.VarChar).Value = objeCompras.TipoCompra
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCompras.Fecha
        cm.Parameters.Add("@FechaEmision", SqlDbType.VarChar).Value = objeCompras.FechaEmision
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeCompras.DiasCredito
        cm.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = objeCompras.IdProveedor
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCompras.Descripcion
        cm.Parameters.Add("@TipoCambio", SqlDbType.Money).Value = objeCompras.TasaCambio
        cm.Parameters.Add("@ValorCordobas", SqlDbType.Money).Value = objeCompras.SubTotal
        cm.Parameters.Add("@IVA", SqlDbType.Money).Value = objeCompras.IVA
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objeCompras.IdRetencion
        cm.Parameters.Add("@IR", SqlDbType.Float).Value = objeCompras.IR
        cm.Parameters.Add("@RetAlcaldia", SqlDbType.Money).Value = objeCompras.RetencionAlcaldia
        cm.Parameters.Add("@TotalCordobas", SqlDbType.Float).Value = objeCompras.ValorCordobas
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeCompras.Moneda
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objeCompras.IdProyecto
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCompras.Uc
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeComprasDetalle.Linea
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeComprasDetalle.CuentaContable
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeComprasDetalle.NombreCuenta
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objeComprasDetalle.Documento
        cm.Parameters.Add("@DebeC$", SqlDbType.Float).Value = objeComprasDetalle.DebeCordobas
        cm.Parameters.Add("@DebeU$", SqlDbType.Float).Value = objeComprasDetalle.DebeDolares
        cm.Parameters.Add("@HaberC$", SqlDbType.Float).Value = objeComprasDetalle.HaberCordobas
        cm.Parameters.Add("@HaberU$", SqlDbType.Float).Value = objeComprasDetalle.HaberDolares
        cm.Parameters.Add("@Renglon", SqlDbType.Int).Value = objeCompras.Renglon
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeComprasDetalle.IdCentroCosto
        cm.Parameters.Add("@Poliza", SqlDbType.Bit).Value = objeCompras.Poliza
        cm.Parameters.Add("@IdTipoPoliza", SqlDbType.Int).Value = objeComprasDetalle.IdTipoPoliza
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = objeComprasDetalle.NumeroPoliza
        cm.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = objeCompras.IdEncargado
        cm.Parameters.Add("@IdRetencionDetalle", SqlDbType.Int).Value = objeComprasDetalle.IdRetencion

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCompras.IdCompra = IIf(IsDBNull(cm.Parameters("@IdCompra").Value), "0", cm.Parameters("@IdCompra").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spfaComprasDolares(objeCompras As efaCompras, objeComprasDetalle As efaComprasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaComprasDolares", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCompras.IdEmpresa
        If objeCompras.IdCompra = "0" Then
            cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeCompras.IdCompra
            cm.Parameters("@IdCompra").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdCompra").Size = 50
            cm.Parameters("@IdCompra").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeCompras.IdCompra
        End If
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeCompras.NoFactura
        cm.Parameters.Add("@TipoCompra", SqlDbType.VarChar).Value = objeCompras.TipoCompra
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCompras.Fecha
        cm.Parameters.Add("@FechaEmision", SqlDbType.VarChar).Value = objeCompras.FechaEmision
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeCompras.DiasCredito
        cm.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = objeCompras.IdProveedor
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCompras.Descripcion
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeCompras.TasaCambio
        cm.Parameters.Add("@ValorDolares", SqlDbType.Float).Value = objeCompras.SubTotalDolares
        cm.Parameters.Add("@IVADolares", SqlDbType.Float).Value = objeCompras.IVADolares
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objeCompras.IdRetencion
        cm.Parameters.Add("@IRDolares", SqlDbType.Float).Value = objeCompras.IRDolares
        cm.Parameters.Add("@RetAlcaldiaDolares", SqlDbType.Float).Value = objeCompras.RetencionAlcaldiaDolares
        cm.Parameters.Add("@TotalDolares", SqlDbType.Float).Value = objeCompras.ValorDolares
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeCompras.Moneda
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objeCompras.IdProyecto
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCompras.Uc
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeComprasDetalle.Linea
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeComprasDetalle.CuentaContable
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeComprasDetalle.NombreCuenta
        cm.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objeComprasDetalle.Documento
        cm.Parameters.Add("@DebeC$", SqlDbType.Float).Value = objeComprasDetalle.DebeCordobas
        cm.Parameters.Add("@DebeU$", SqlDbType.Float).Value = objeComprasDetalle.DebeDolares
        cm.Parameters.Add("@HaberC$", SqlDbType.Float).Value = objeComprasDetalle.HaberCordobas
        cm.Parameters.Add("@HaberU$", SqlDbType.Float).Value = objeComprasDetalle.HaberDolares
        cm.Parameters.Add("@Renglon", SqlDbType.Int).Value = objeCompras.Renglon
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeComprasDetalle.IdCentroCosto
        cm.Parameters.Add("@Poliza", SqlDbType.Bit).Value = objeCompras.Poliza
        cm.Parameters.Add("@IdTipoPoliza", SqlDbType.Int).Value = objeComprasDetalle.IdTipoPoliza
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = objeComprasDetalle.NumeroPoliza
        cm.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = objeCompras.IdEncargado
        cm.Parameters.Add("@IdRetencionDetalle", SqlDbType.Int).Value = objeComprasDetalle.IdRetencion


        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCompras.IdCompra = IIf(IsDBNull(cm.Parameters("@IdCompra").Value), "0", cm.Parameters("@IdCompra").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
