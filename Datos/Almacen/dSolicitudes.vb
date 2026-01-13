Imports System.Data.SqlClient
Imports Entidades

Public Class dSolicitudes : Inherits dConectarBD

    Public Sub acSolicitudes(objeSol As eSolicitudes, objeSolD As eSolicitudesDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSolicitudes", .Connection = Conexion}

        If objeSol.IdSolicitud = "Esperando..." Then
            cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSol.IdSolicitud
            cm.Parameters("@IdSolicitud").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdSolicitud").Size = 50
            cm.Parameters("@IdSolicitud").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSol.IdSolicitud
        End If
        'cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSol.IdSolicitud
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeSol.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeSol.Descripcion
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeSol.IdBodega
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objeSol.IdProyecto
        cm.Parameters.Add("@SolicitadaPor", SqlDbType.VarChar).Value = objeSol.SolicitadaPor
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeSolD.Linea
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeSolD.Id
        cm.Parameters.Add("@CantidadSolicitada", SqlDbType.Money).Value = objeSolD.CantidadSolicitada
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeSolD.Costo
        cm.Parameters.Add("@CantidadAprobada", SqlDbType.Money).Value = objeSolD.CantidadAprobada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeSol.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeSol.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeSol.IdSolicitud = IIf(IsDBNull(cm.Parameters("@IdSolicitud").Value), "Esperando...", cm.Parameters("@IdSolicitud").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
