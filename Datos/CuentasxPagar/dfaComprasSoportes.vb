Imports System.Data.SqlClient
Imports Entidades

Public Class dfaComprasSoportes : Inherits dConectarBD

    Public Sub spfaComprasSoportes(objeCS As efaComprasSoportes)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spfaComprasSoportes"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCS.IdEmpresa
        cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeCS.IdCompra
        cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objeCS.IdSoporte
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCS.Descripcion
        cm.Parameters.Add("@NombreArchivo", SqlDbType.VarChar).Value = objeCS.NombreArchivo
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeCS.ImagenSoporte
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCS.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeCS.Um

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
