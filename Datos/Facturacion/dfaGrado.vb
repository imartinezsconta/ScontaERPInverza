Imports System.Data.SqlClient
Imports Entidades

Public Class dfaGrado : Inherits dConectarBD

    Public Sub spfaGrado(objeG As efaGrado)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaGrado", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeG.IdEmpresa
        If objeG.IdGrado = 0 Then
            cm.Parameters.Add("@IdGrado", SqlDbType.Int).Value = objeG.IdGrado
            cm.Parameters("@IdGrado").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdGrado").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdGrado", SqlDbType.VarChar).Value = objeG.IdGrado
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeG.Descripcion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeG.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeG.IdGrado = IIf(IsDBNull(cm.Parameters("@IdGrado").Value), 0, cm.Parameters("@IdGrado").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
