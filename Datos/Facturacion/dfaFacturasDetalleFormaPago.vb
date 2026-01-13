Imports System.Data.SqlClient
Imports Entidades

Public Class dfaFacturasDetalleFormaPago : Inherits dConectarBD
    Public Sub spfaFacturaDetalleFormaPago(objefaRDFP As efaFacturasDetalleFormaPago)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaFacturaDetalleFormaPago", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaRDFP.IdEmpresa
        cmd.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objefaRDFP.IdFactura
        cmd.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objefaRDFP.NoFactura
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objefaRDFP.IdCliente
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objefaRDFP.IdCaja
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objefaRDFP.IdFormaPago
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objefaRDFP.Descripcion
        cmd.Parameters.Add("@ValorCordobas", SqlDbType.Float).Value = objefaRDFP.ValorCordobas
        cmd.Parameters.Add("@ValorDolares", SqlDbType.Float).Value = objefaRDFP.ValorDolares
        cmd.Parameters.Add("@TCCompra", SqlDbType.Float).Value = objefaRDFP.TCCompra
        cmd.Parameters.Add("@TCVenta", SqlDbType.Float).Value = objefaRDFP.TCVenta
        cmd.Parameters.Add("@MonedaOrigen", SqlDbType.VarChar).Value = objefaRDFP.MonedaOrigen
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objefaRDFP.Moneda
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaRDFP.Uc
        cmd.Parameters.Add("@TarjetaHabiente", SqlDbType.VarChar).Value = objefaRDFP.TarjetaHabiente
        cmd.Parameters.Add("@NoTarjeta", SqlDbType.VarChar).Value = ""
        cmd.Parameters.Add("@Vencimiento", SqlDbType.VarChar).Value = ""
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objefaRDFP.Referencia
        cmd.Parameters.Add("@Linea", SqlDbType.Int).Value = objefaRDFP.Linea

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
