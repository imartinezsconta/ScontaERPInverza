Imports System.Data.SqlClient
Imports Entidades

Public Class dCatalogoMarcas : Inherits dConectarBD

    Public Sub spCatalogoMarcas(ByVal objeCM As eCatalogoMarcas)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spCatalogoMarcas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCM.IdEmpresa
        If objeCM.IdMarca = 0 Then
            cm.Parameters.Add("@IdMarca", SqlDbType.Int).Value = objeCM.IdMarca
            cm.Parameters("@IdMarca").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdMarca").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdMarca", SqlDbType.Int).Value = objeCM.IdMarca
        End If
        cm.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objeCM.Marca
        cm.Parameters.Add("@Distribuidor", SqlDbType.VarChar).Value = objeCM.Distribuidor
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeCM.Activa
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCM.Uc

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
