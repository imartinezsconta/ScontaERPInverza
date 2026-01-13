Imports Entidades
Imports System.Data.SqlClient

Public Class dCatTipoGastosPoliza : Inherits dConectarBD

    Public Sub spCatTipoGastosPoliza(objeCatTipoGastosPoliza As eCatTipoGastosPoliza)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "SpciTipoGastosPoliza", .Connection = Conexion}
        cm.Parameters.Add("@id_empresa", SqlDbType.Int).Value = objeCatTipoGastosPoliza.id_empresa
        If objeCatTipoGastosPoliza.Id = 0 Then
            cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeCatTipoGastosPoliza.Id
            cm.Parameters("@Id").SqlDbType = SqlDbType.Int
        Else
            cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeCatTipoGastosPoliza.Id
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCatTipoGastosPoliza.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeCatTipoGastosPoliza.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCatTipoGastosPoliza.Uc
        cm.Parameters.Add("@TipoGasto", SqlDbType.VarChar).Value = objeCatTipoGastosPoliza.TipoGasto
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub
End Class
