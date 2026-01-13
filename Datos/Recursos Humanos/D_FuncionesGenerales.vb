Imports System.Data
Imports System.Data.SqlClient

Public Class D_FuncionesGenerales : Inherits dConectarBD

    Public Sub D_FuncionesGenerales()
    End Sub

    Public Function EjecutarComando(ByVal Q As String) As Integer
        Dim cmd As New SqlCommand

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Q
            cmd.Connection = Conexion
            Return cmd.ExecuteNonQuery
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Function

    Public Function Consultas(ByVal Q As String) As DataSet
        Dim cmd As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Q
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
        Return ds
    End Function

    Public Function ListarDatos(ByVal spNombre As String, Empresa As Integer) As DataSet
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = spNombre, .Connection = Conexion}
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = Empresa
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
