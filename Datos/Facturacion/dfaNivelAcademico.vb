Imports System.Data.SqlClient
Imports Entidades

Public Class dfaNivelAcademico : Inherits dConectarBD

    Public Sub spfaNivelAcademico(objeNA As efaNivelAcademico)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaNivelAcademico", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeNA.IdEmpresa
        If objeNA.IdNivelAcademico = 0 Then
            cm.Parameters.Add("@IdNivelAcademico", SqlDbType.Int).Value = objeNA.IdNivelAcademico
            cm.Parameters("@IdNivelAcademico").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdNivelAcademico").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdNivelAcademico", SqlDbType.VarChar).Value = objeNA.IdNivelAcademico
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeNA.Descripcion
        cm.Parameters.Add("@CCCxC", SqlDbType.VarChar).Value = objeNA.CCCxC
        cm.Parameters.Add("@CCDescuentos", SqlDbType.Int).Value = objeNA.CCDescuentos
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeNA.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeNA.IdNivelAcademico = IIf(IsDBNull(cm.Parameters("@IdNivelAcademico").Value), 0, cm.Parameters("@IdNivelAcademico").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
