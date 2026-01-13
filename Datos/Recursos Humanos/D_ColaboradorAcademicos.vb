Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorAcademicos : Inherits dConectarBD

    Public Sub D_ColaboradorAcademicos()
    End Sub

    Public Sub abColAcademicos(objEntCAcademicos As E_ColaboradorAcademicos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorAcademicos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntCAcademicos.IdEmpresa
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntCAcademicos.IdEmpleado
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntCAcademicos.Id
        cm.Parameters.Add("@Capacitacion", SqlDbType.VarChar).Value = objEntCAcademicos.Capacitacion
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntCAcademicos.Fecha
        cm.Parameters.Add("@Titulo", SqlDbType.VarChar).Value = objEntCAcademicos.Titulo
        cm.Parameters.Add("@Institucion", SqlDbType.VarChar).Value = objEntCAcademicos.Institucion
        cm.Parameters.Add("@Instructor", SqlDbType.VarChar).Value = objEntCAcademicos.Instructor
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntCAcademicos.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCAcademicos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCAcademicos.Um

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
