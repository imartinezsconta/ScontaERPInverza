Imports System.Data.SqlClient
Imports Entidades

Public Class dInventarioFisico : Inherits dConectarBD
    Public Sub spciInventarioFisico(objIF As eInventarioFisico, objIFD As eInventarioFisicoDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {
            .CommandType = CommandType.StoredProcedure,
            .CommandText = "spciInventarioFisico",
            .Connection = Conexion, .CommandTimeout = 15000
        }

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objIF.IdEmpresa
        If objIF.IdInventario = 0 Then
            cm.Parameters.Add("@IdInventario", SqlDbType.VarChar).Value = objIF.IdInventario
            cm.Parameters("@IdInventario").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdInventario").Size = 50
            cm.Parameters("@IdInventario").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdInventario", SqlDbType.VarChar).Value = objIF.IdInventario
        End If
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objIF.IdBodega
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objIF.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objIF.Descripcion
        cm.Parameters.Add("@PC", SqlDbType.Bit).Value = objIF.PrimerConteo
        cm.Parameters.Add("@SC", SqlDbType.Bit).Value = objIF.SegundoConteo
        cm.Parameters.Add("@CCSobrante", SqlDbType.VarChar).Value = objIF.CCSobrante
        cm.Parameters.Add("@CCFaltante", SqlDbType.VarChar).Value = objIF.CCFaltante
        cm.Parameters.Add("@IdMarbete", SqlDbType.VarChar).Value = objIFD.IdMarbete
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objIFD.IdEquipoProducto
        cm.Parameters.Add("@CodigoAlterno", SqlDbType.VarChar).Value = objIFD.CodigoAlterno
        cm.Parameters.Add("@Producto", SqlDbType.VarChar).Value = objIFD.Producto
        cm.Parameters.Add("@PrimerConteo", SqlDbType.Float).Value = objIFD.PrimerConteo
        cm.Parameters.Add("@SegundoConteo", SqlDbType.Float).Value = objIFD.SegundoConteo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objIF.Uc
        cm.Parameters.Add("@Existencia", SqlDbType.Float).Value = objIFD.Existencias

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objIF.IdInventario = IIf(IsDBNull(cm.Parameters("@IdInventario").Value), 0, cm.Parameters("@IdInventario").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
