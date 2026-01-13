Imports Entidades
Imports System.Data
Imports System.Data.SqlClient

Public Class D_TipoAusencia : Inherits dConectarBD

    Public Sub D_TipoAusencia()
    End Sub

    Public Sub abTipoAusencia(ByVal objEntTA As E_TipoAusencia)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTipoAusencia", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntTA.IdEmpresa
        cm.Parameters.Add("@IdTipoAusencia", SqlDbType.Int).Value = objEntTA.IdTipoAusencia
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntTA.Descripcion
        cm.Parameters.Add("@Justificada", SqlDbType.Bit).Value = objEntTA.Justificada
        cm.Parameters.Add("@Pagada", SqlDbType.Bit).Value = objEntTA.Pagada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntTA.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntTA.Um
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

    Public Function ListarDatos() As DataSet
        Dim cm As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        dConectarBD()

        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spvTipoAusencia"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
        Return ds
    End Function
End Class
