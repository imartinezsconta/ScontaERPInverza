Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorAccidentes : Inherits dConectarBD
    Public Sub D_ColaboradorAccidentes()
    End Sub

    Public Sub abColaboradorAccidentes(ByVal objEntCAccidentes As E_ColaboradorAccidentes)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorAccidentes"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCAccidentes.IdEmpleado
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntCAccidentes.Id
        cm.Parameters.Add("@IdTAcc", SqlDbType.Int).Value = objEntCAccidentes.IdTAcc
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntCAccidentes.Fecha
        cm.Parameters.Add("@Lugar", SqlDbType.VarChar).Value = objEntCAccidentes.Lugar
        cm.Parameters.Add("@Causa", SqlDbType.VarChar).Value = objEntCAccidentes.Causa
        cm.Parameters.Add("@Consecuencia", SqlDbType.VarChar).Value = objEntCAccidentes.Consecuencia
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objEntCAccidentes.Descripcion
        cm.Parameters.Add("@DiasIncapacidad", SqlDbType.Int).Value = objEntCAccidentes.DiasIncapacidad
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntCAccidentes.IdAP
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCAccidentes.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCAccidentes.Um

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
