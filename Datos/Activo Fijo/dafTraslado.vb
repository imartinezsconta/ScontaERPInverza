Imports System.Data.SqlClient
Imports Entidades
Public Class dafTraslado : Inherits dConectarBD
    Public Sub spafTraslado(ByVal objeafTraslado As eTrasladoAF, ByVal objafTrasladoDetalle As eTrasladoDetalleAF)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafTraslado", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafTraslado.IdEmpresa
        If objeafTraslado.IdTraslado = 0 Then
            cm.Parameters.Add("@IdTraslado", SqlDbType.Int).Value = objeafTraslado.IdTraslado
            cm.Parameters("@IdTraslado").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTraslado").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTraslado", SqlDbType.Int).Value = objeafTraslado.IdTraslado
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeafTraslado.IdEmpleado
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeafTraslado.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafTraslado.Descripcion
        cm.Parameters.Add("@TipoAsignacion", SqlDbType.VarChar).Value = objeafTraslado.TipoAsignacion
        cm.Parameters.Add("@Aplicado", SqlDbType.Bit).Value = objeafTraslado.Aplicado

        cm.Parameters.Add("@IdEmpleadoOrigen", SqlDbType.Int).Value = objafTrasladoDetalle.IdEmpleadoOrigen
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objafTrasladoDetalle.Etiqueta
        cm.Parameters.Add("@Estado", SqlDbType.VarChar).Value = objafTrasladoDetalle.Estado
        cm.Parameters.Add("@Observacion", SqlDbType.VarChar).Value = objafTrasladoDetalle.Observacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafTraslado.uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeafTraslado.IdTraslado = IIf(IsDBNull(cm.Parameters("@IdTraslado")), 0, cm.Parameters("@IdTraslado").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
