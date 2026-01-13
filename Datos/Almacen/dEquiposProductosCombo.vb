Imports System.Data.SqlClient
Imports Entidades

Public Class dEquiposProductosCombo : Inherits dConectarBD

    Public Sub spciEquiposProductosCombo(objeEPC As eEquiposProductosCombo)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciCatalogoEPCombo", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeEPC.IdEmpresa
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeEPC.IdEquipoProducto
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeEPC.Id
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeEPC.IdBodega
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeEPC.Cantidad
        cm.Parameters.Add("@PrecioVenta", SqlDbType.Float).Value = objeEPC.PrecioVenta
        cm.Parameters.Add("@Ajuste", SqlDbType.Float).Value = objeEPC.Ajuste
        cm.Parameters.Add("@DescuentoPorc", SqlDbType.Float).Value = objeEPC.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeEPC.DescuentoValor
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeEPC.Activo
        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeEPC.IdFactura
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEPC.Uc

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
End Class
