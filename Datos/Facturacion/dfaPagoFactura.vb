Imports System.Data.SqlClient
Imports Entidades

Public Class dfaPagoFactura : Inherits dConectarBD

    Public Sub spfaPagoFactura(objefaPagoFactura As efaPagoFactura)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaPagoFactura", .Connection = Conexion}

        If objefaPagoFactura.IdPago = 0 Then
            cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = objefaPagoFactura.IdPago
            cm.Parameters("@IdPago").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdPago").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = objefaPagoFactura.IdPago
        End If

        cm.Parameters.Add("@IdFactura", SqlDbType.Int).Value = objefaPagoFactura.IdFactura
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objefaPagoFactura.NoFactura
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objefaPagoFactura.IdCliente
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objefaPagoFactura.Fecha
        cm.Parameters.Add("@TipoPago", SqlDbType.VarChar).Value = objefaPagoFactura.TipoPago
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objefaPagoFactura.Referencia
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objefaPagoFactura.Moneda
        cm.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objefaPagoFactura.TasaCambio
        cm.Parameters.Add("@ValorCordobas", SqlDbType.Money).Value = objefaPagoFactura.ValorCordobas
        cm.Parameters.Add("@ValorDolares", SqlDbType.Money).Value = objefaPagoFactura.ValorDolares
        cm.Parameters.Add("@Observacion", SqlDbType.VarChar).Value = objefaPagoFactura.Observacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaPagoFactura.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaPagoFactura.IdPago = IIf(IsDBNull(cm.Parameters("@IdPago").Value), 0, cm.Parameters("@IdPago").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try

    End Sub

    Public Sub spFacturasPago(objefaPagoFactura As efaPagoFactura)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spFacturasPago", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaPagoFactura.IdEmpresa
        If objefaPagoFactura.IdPago = 0 Then
            cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = objefaPagoFactura.IdPago
            cm.Parameters("@IdPago").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdPago").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdPago", SqlDbType.Int).Value = objefaPagoFactura.IdPago
        End If
        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objefaPagoFactura.IdFactura
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objefaPagoFactura.NoFactura
        cm.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objefaPagoFactura.ROC
        cm.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = objefaPagoFactura.IdRetencion
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objefaPagoFactura.IdCliente
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objefaPagoFactura.Fecha
        cm.Parameters.Add("@TipoPago", SqlDbType.VarChar).Value = objefaPagoFactura.TipoPago
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objefaPagoFactura.Referencia
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objefaPagoFactura.Moneda
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objefaPagoFactura.TasaCambio
        cm.Parameters.Add("@TCP", SqlDbType.Float).Value = objefaPagoFactura.TasaCambioParalelo
        cm.Parameters.Add("@ValorC", SqlDbType.Float).Value = objefaPagoFactura.ValorCordobas
        cm.Parameters.Add("@ValorD", SqlDbType.Float).Value = objefaPagoFactura.ValorDolares
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaPagoFactura.Uc
        cm.Parameters.Add("@IdROC", SqlDbType.Int).Value = objefaPagoFactura.IdROC

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaPagoFactura.IdPago = IIf(IsDBNull(cm.Parameters("@IdPago").Value), 0, cm.Parameters("@IdPago").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
