Imports System.Data.SqlClient
Imports Entidades

Public Class dConfiguracion : Inherits dConectarBD
    Public Sub dConfiguracion()
    End Sub

    Public Sub acConfiguracion(objeConfiguracion As e_cConfiguracion)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spConfiguracion"
        cm.Connection = Conexion

        cm.Parameters.Add("@IdEmpresa", SqlDbType.VarChar).Value = objeConfiguracion.IdEmpresa
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeConfiguracion.Id
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeConfiguracion.Descripcion
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objeConfiguracion.Cuenta
        cm.Parameters.Add("@Afectacion", SqlDbType.Char).Value = objeConfiguracion.Afectacion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeConfiguracion.Activa
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeConfiguracion.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeConfiguracion.Um
        cm.Parameters.Add("@ReportesFiscales", SqlDbType.Bit).Value = objeConfiguracion.ReportesFiscales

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