Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorCHoras : Inherits dConectarBD
    Public Sub D_ColaboradorCHoras()
    End Sub

    Public Sub abColaboradorCHoras(ByVal objEntCCHoras As E_ColaboradorControlHoras)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorControlHoras"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCCHoras.IdEmpleado
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntCCHoras.Fecha
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objEntCCHoras.IdProyecto
        cm.Parameters.Add("@SalarioxDia", SqlDbType.Money).Value = objEntCCHoras.SalarioxDia
        cm.Parameters.Add("@SalarioxHora", SqlDbType.Money).Value = objEntCCHoras.SalarioxHora
        cm.Parameters.Add("@Dias", SqlDbType.Money).Value = objEntCCHoras.Dias
        cm.Parameters.Add("@Aprobado", SqlDbType.Bit).Value = 0
        cm.Parameters.Add("@TotalHorasExtras", SqlDbType.Float).Value = objEntCCHoras.TotalHorasExt
        cm.Parameters.Add("@Observaciones", SqlDbType.Text).Value = objEntCCHoras.Observaciones
        cm.Parameters.Add("@Pagado", SqlDbType.Bit).Value = objEntCCHoras.Pagado
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCCHoras.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCCHoras.Um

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

    Public Sub dProduccionDiaria(IdEmpleado As String, Fecha As String, IdProyecto As Integer)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spEliminarPD"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = IdEmpleado
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = IdProyecto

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
