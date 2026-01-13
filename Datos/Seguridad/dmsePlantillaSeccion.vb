Imports Entidades
Imports System.Data.SqlClient

Public Class dmsePlantillaSeccion : Inherits dConectarBD
    Public Sub spmsePlantillaSeccion(objePS As emsePlantillaSeccion)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmsePlantillaSeccion", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePS.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePS.IdSeccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePS.Nombre
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePS.Alto
            cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objePS.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePS.Uc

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
