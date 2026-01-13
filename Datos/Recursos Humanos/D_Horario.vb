Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Horario : Inherits dConectarBD
    Public Sub D_Horario()
    End Sub

    Public Sub abHorario(ByVal objEntHorario As E_Horario)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spHorario"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdHorario", SqlDbType.Int).Value = objEntHorario.IdHorario
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntHorario.Descripcion
        cm.Parameters.Add("@HoraEntrada", SqlDbType.VarChar).Value = objEntHorario.HoraEntrada.ToString
        cm.Parameters.Add("@HoraSalida", SqlDbType.VarChar).Value = objEntHorario.HoraSalida.ToString
        cm.Parameters.Add("@HorasConsideradas", SqlDbType.Float).Value = objEntHorario.HorasConsideradas
        cm.Parameters.Add("@HorasExtras", SqlDbType.Float).Value = objEntHorario.HorasExtras
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntHorario.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntHorario.Um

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
