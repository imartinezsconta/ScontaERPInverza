Imports System.Data.SqlClient
Imports Entidades

Public Class D_TipoAccidente : Inherits dConectarBD
    Public Sub D_TipoAccidente()
    End Sub

    Public Sub abTipoAccidente(ByVal objEntTipoAccidente As E_TipoAccidente)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTipoAccidente", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntTipoAccidente.IdEmpresa
        cm.Parameters.Add("@IdTAcc", SqlDbType.Int).Value = objEntTipoAccidente.IdTAcc
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntTipoAccidente.Descripcion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntTipoAccidente.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntTipoAccidente.Um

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
