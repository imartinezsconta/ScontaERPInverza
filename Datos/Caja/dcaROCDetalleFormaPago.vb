Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROCDetalleFormaPago : Inherits dConectarBD
    Public Sub spcaROCDetalleFormaPago(objecaRDFP As ecaROCDetalleFormaPago)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCDetalleFormaPago", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaRDFP.IdEmpresa
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = objecaRDFP.IdROC
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaRDFP.ROC
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaRDFP.IdCliente
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaRDFP.IdCaja
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objecaRDFP.IdFormaPago
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecaRDFP.Descripcion
        cmd.Parameters.Add("@ValorCordobas", SqlDbType.Float).Value = objecaRDFP.ValorCordobas
        cmd.Parameters.Add("@ValorDolares", SqlDbType.Float).Value = objecaRDFP.ValorDolares
        cmd.Parameters.Add("@TCCompra", SqlDbType.Float).Value = objecaRDFP.TCCompra
        cmd.Parameters.Add("@TCVenta", SqlDbType.Float).Value = objecaRDFP.TCVenta
        cmd.Parameters.Add("@MonedaOrigen", SqlDbType.VarChar).Value = objecaRDFP.MonedaOrigen
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaRDFP.Moneda
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaRDFP.Uc
        cmd.Parameters.Add("@TarjetaHabiente", SqlDbType.VarChar).Value = objecaRDFP.TarjetaHabiente
        cmd.Parameters.Add("@NoTarjeta", SqlDbType.VarChar).Value = ""
        cmd.Parameters.Add("@Vencimiento", SqlDbType.VarChar).Value = ""
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objecaRDFP.Referencia
        cmd.Parameters.Add("@Linea", SqlDbType.Int).Value = objecaRDFP.Linea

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
