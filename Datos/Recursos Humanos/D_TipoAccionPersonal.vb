Imports System.Data.SqlClient
Imports Entidades

Public Class D_TipoAccionPersonal : Inherits dConectarBD
    Public Sub D_TipoAccionPersonal()
    End Sub

    Public Sub abTipoAccionPersonal(ByVal objEntTAP As E_TipoAP)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTipoAP", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntTAP.IdEmpresa
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntTAP.IdTA
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntTAP.Descripcion
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntTAP.Clasificacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntTAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntTAP.Um
        cm.Parameters.Add("@TipoNovedad", SqlDbType.VarChar).Value = objEntTAP.TipoNovedad
        cm.Parameters.Add("@IdEstadoColaborador", SqlDbType.Int).Value = objEntTAP.IdEstadoEmpleado
        cm.Parameters.Add("@Requerimiento", SqlDbType.VarChar).Value = objEntTAP.Requerimiento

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
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spvTipoAP", .Connection = Conexion}
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = 1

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
