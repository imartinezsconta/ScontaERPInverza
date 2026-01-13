Imports System.Data.SqlClient
Imports Entidades

Public Class D_NivelAcademico : Inherits dConectarBD
    Public Sub D_NivelAcademico()
    End Sub

    Public Sub abNivelAcademico(ByVal objEntNivelAcademico As E_NivelAcademico)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spNivelAcademico", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntNivelAcademico.IdEmpresa
        cm.Parameters.Add("@IdNA", SqlDbType.Int).Value = objEntNivelAcademico.IdNA
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntNivelAcademico.Descripcion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNivelAcademico.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNivelAcademico.Um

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
