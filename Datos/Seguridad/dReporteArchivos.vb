Imports Entidades
Imports System.Data.SqlClient

Public Class dReporteArchivos : Inherits dConectarBD
    Public Sub spReporteArchivos(objeRA As eReporteArchivos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spReporteArchivos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeRA.IdEmpresa
        If objeRA.IdArchivo = 0 Then
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objeRA.IdArchivo
            cm.Parameters("@IdArchivo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdArchivo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objeRA.IdArchivo
        End If
        cm.Parameters.Add("@Modulo", SqlDbType.Int).Value = objeRA.Modulo
        cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objeRA.Archivo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRA.Uc

        Try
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
