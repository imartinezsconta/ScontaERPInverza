Imports System.Data.SqlClient
Imports Entidades

Public Class dfaClientesPS : Inherits dConectarBD
    Public Sub spfaClientesProductosServicios(objefaClientesPS As efaClientesPS)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaClientesProductosServicios", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaClientesPS.IdEmpresa
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objefaClientesPS.IdCliente
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objefaClientesPS.IdEquipoProducto
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objefaClientesPS.IdBodega
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objefaClientesPS.Cantidad
        cm.Parameters.Add("@PrecioVenta", SqlDbType.Float).Value = objefaClientesPS.PrecioVenta
        cm.Parameters.Add("@Ajuste", SqlDbType.Float).Value = objefaClientesPS.Ajuste
        cm.Parameters.Add("@DescuentoPorc", SqlDbType.Float).Value = objefaClientesPS.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objefaClientesPS.DescuentoValor
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objefaClientesPS.Activo
        cm.Parameters.Add("@PrecioDolarizado", SqlDbType.Bit).Value = objefaClientesPS.PrecioDolarizado
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaClientesPS.Uc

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
End Class
