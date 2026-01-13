Imports System.Data.SqlClient
Imports Entidades

Public Class dFamilias : Inherits dConectarBD

    Public Sub acFamilias(objeFamilias As eFamilias)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciFamilias", .Connection = Conexion}

        cm.Parameters.Add("@IdFamilia", SqlDbType.VarChar).Value = objeFamilias.IdFamilia
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFamilias.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeFamilias.CtaContable
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFamilias.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeFamilias.Um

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
