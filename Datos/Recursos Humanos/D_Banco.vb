Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Banco : Inherits dConectarBD
    Public Sub D_Banco()
    End Sub

    Public Sub abBanco(ByVal objEntBanco As E_Banco)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spBanco"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objEntBanco.IdBanco
        cm.Parameters.Add("@NombreBanco", SqlDbType.VarChar).Value = objEntBanco.NombreBanco
        cm.Parameters.Add("@CuentaaDebitar", SqlDbType.VarChar).Value = objEntBanco.CuentaaDebitar
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntBanco.uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntBanco.um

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
