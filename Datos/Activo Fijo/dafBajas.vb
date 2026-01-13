Imports System.Data.SqlClient
Imports Entidades
Public Class dafBajas : Inherits dConectarBD

    Public Sub spafBajas(ByVal objeafBajas As eafBajas)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafBajas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafBajas.IdEmpresa
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objeafBajas.Etiqueta
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeafBajas.IdEmpleado
        cm.Parameters.Add("@TipoBaja", SqlDbType.VarChar).Value = objeafBajas.TipoBaja
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafBajas.Descripcion
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeafBajas.Fecha
        cm.Parameters.Add("@IdEmpleadoAprueba", SqlDbType.VarChar).Value = objeafBajas.IdEmpleadoAprueba
        cm.Parameters.Add("@ValorBaja", SqlDbType.VarChar).Value = objeafBajas.ValorBaja
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafBajas.uc
        cm.Parameters.Add("@OtrasCCxCobrar", SqlDbType.VarChar).Value = objeafBajas.OtrasCCxCobrar
        cm.Parameters.Add("@ValorLibros", SqlDbType.Float).Value = objeafBajas.ValorLibros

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

    Public Sub spafBajasSoportes(objeafBajasSoporte As eafBajasSoportes)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spafBajasSoportes"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafBajasSoporte.IdEmpresa
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objeafBajasSoporte.Etiqueta
        cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objeafBajasSoporte.IdSoporte
        cm.Parameters.Add("@TipoDocumento", SqlDbType.VarChar).Value = objeafBajasSoporte.TipoDocumento
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafBajasSoporte.Descripcion
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeafBajasSoporte.Imagen
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafBajasSoporte.uc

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
