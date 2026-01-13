Imports System.Data.SqlClient
Imports Entidades

Public Class D_Departamento : Inherits dConectarBD

    Public Sub D_Departamento()
    End Sub

    Public Sub abDepartamento(ByVal objEntDepartamento As E_Departamento)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDepartamento", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntDepartamento.IdEmpresa
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objEntDepartamento.IdDepartamento
        cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objEntDepartamento.Nombre
        cm.Parameters.Add("@Responsable", SqlDbType.VarChar).Value = objEntDepartamento.Responsable
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objEntDepartamento.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntDepartamento.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntDepartamento.Um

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
        cm.CommandText = "spvDepartamento"
        cm.Connection = Conexion

        Try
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
