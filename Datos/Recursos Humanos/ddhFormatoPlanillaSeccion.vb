Imports Entidades
Imports System.Data.SqlClient

Public Class ddhFormatoPlanillaSeccion : Inherits dConectarBD
    Public Sub spdhFormatoPlanillaSeccion(objedhFPS As edhFormatoPlanillaSeccion)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhFormatoPlanillaSeccion", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objedhFPS.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objedhFPS.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objedhFPS.IdSeccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objedhFPS.Nombre
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objedhFPS.Alto
            cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objedhFPS.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objedhFPS.Uc

            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
