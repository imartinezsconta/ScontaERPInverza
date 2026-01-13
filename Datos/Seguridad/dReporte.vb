Imports Entidades
Imports System.Data.SqlClient

Public Class dReporte : Inherits dConectarBD

    Public Sub spmseReporte(objeR As eReporte)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmseReporte", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeR.IdEmpresa
        If objeR.IdReporte = 0 Then
            cm.Parameters.Add("@IdReporte", SqlDbType.Int).Value = objeR.IdReporte
            cm.Parameters("@IdReporte").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdReporte").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdReporte", SqlDbType.Int).Value = objeR.IdReporte
        End If
        cm.Parameters.Add("@Modulo", SqlDbType.Int).Value = objeR.Modulo
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeR.IdBanco
        cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objeR.Archivo
        cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objeR.Nombre
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeR.Activo
        cm.Parameters.Add("@TipoPapel", SqlDbType.VarChar).Value = objeR.TipoPapel
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeR.Uc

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
