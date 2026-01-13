Imports System.Data.SqlClient
Imports Entidades

Public Class D_PagarRetA : Inherits dConectarBD
    Public Sub D_PagarRetA()
    End Sub

    Public Sub abPagarRetA(ByVal objEntPagarRetA As E_PagarRetA)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spPagarRetA", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntPagarRetA.IdEmpresa
        cm.Parameters.Add("@IdPagarA", SqlDbType.Int).Value = objEntPagarRetA.IdPagarA
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objEntPagarRetA.RazonSocial
        cm.Parameters.Add("@PagarseA", SqlDbType.VarChar).Value = objEntPagarRetA.PagarseA
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objEntPagarRetA.Direccion
        cm.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objEntPagarRetA.Concepto
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objEntPagarRetA.Cuenta
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntPagarRetA.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntPagarRetA.Um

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
