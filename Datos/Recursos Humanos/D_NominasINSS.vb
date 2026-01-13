Imports System.Data.SqlClient
Imports Entidades

Public Class D_NominasINSS : Inherits dConectarBD
    Public Sub spdhNominaINSS(ByVal objeNominasINSS As E_NominasINSS)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhNominaINSS", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeNominasINSS.IdEmpresa
        cm.Parameters.Add("@IdNominaINSS", SqlDbType.Int).Value = objeNominasINSS.IdNominaINSS
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeNominasINSS.Descripcion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeNominasINSS.Activa
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeNominasINSS.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeNominasINSS.Um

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
