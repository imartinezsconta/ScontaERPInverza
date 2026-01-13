Imports System.Data.SqlClient
Imports Entidades
Public Class dafAsignacion : Inherits dConectarBD
    Public Sub spafAsignacion(ByVal objeafAsignacion As eafAsignacion, ByVal objafAsignacionDetalle As eafAsignacionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "SpafAsignacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafAsignacion.IdEmpresa
        If objeafAsignacion.IdAsignacion = 0 Then
            cm.Parameters.Add("@IdAsignacion", SqlDbType.Int).Value = objeafAsignacion.IdAsignacion
            cm.Parameters("@IdAsignacion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdAsignacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAsignacion", SqlDbType.Int).Value = objeafAsignacion.IdAsignacion
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeafAsignacion.IdEmpleado
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeafAsignacion.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafAsignacion.Descripcion
        cm.Parameters.Add("@TipoAsignacion", SqlDbType.VarChar).Value = objeafAsignacion.TipoAsignacion

        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objafAsignacionDetalle.Etiqueta
        cm.Parameters.Add("@Estado", SqlDbType.VarChar).Value = objafAsignacionDetalle.Estado
        cm.Parameters.Add("@FechaInicio", SqlDbType.VarChar).Value = objafAsignacionDetalle.FechaInicioAsignacion
        cm.Parameters.Add("@FechaFin", SqlDbType.VarChar).Value = objafAsignacionDetalle.FechaFinAsignacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafAsignacion.uc
        cm.Parameters.Add("@Asignado", SqlDbType.Bit).Value = False 'default

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeafAsignacion.IdAsignacion = IIf(IsDBNull(cm.Parameters("@IdAsignacion")), 0, cm.Parameters("@IdAsignacion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
