Imports System.Data.SqlClient
Imports Entidades

Public Class D_EstadoColaborador : Inherits dConectarBD
    Public Sub D_EstadoColaborador()
    End Sub

    Public Sub abEstadoColaborador(ByVal objEntEC As E_EstadoColaborador)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spEstadoColaborador", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntEC.IdEmpresa
        cm.Parameters.Add("@IdEstadoEmpleado", SqlDbType.Int).Value = objEntEC.IdEstadoEmpleado
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntEC.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objEntEC.Activo
        cm.Parameters.Add("@Pago", SqlDbType.Bit).Value = objEntEC.Pago
        cm.Parameters.Add("@InactivaColaborador", SqlDbType.Bit).Value = objEntEC.InactivaColaborador
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntEC.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntEC.Um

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
