Imports System.Data.SqlClient
Imports Entidades

Public Class D_Proyectos : Inherits dConectarBD
    Public Sub D_Proyectos()

    End Sub

    Public Sub abProyectos(ByVal objProyectos As e_Proyectos)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spProyectos"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objProyectos.IdProyecto
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objProyectos.Descripcion
        cm.Parameters.Add("@Supervisor", SqlDbType.VarChar).Value = objProyectos.Supervisor
        cm.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objProyectos.Ubicacion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objProyectos.Activo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objProyectos.IdBodega
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objProyectos.uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objProyectos.um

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
        cm.CommandText = "spvProyectos"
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
