Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorMVacaciones : Inherits dConectarBD
    Public Sub D_ColaboradorMVacaciones()
    End Sub

    Public Sub abColaboradorMVacaciones(ByVal objEntCVacaciones As E_ColaboradorMovVacaciones)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorMovVacaciones"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCVacaciones.IdEmpleado
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntCVacaciones.Id
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntCVacaciones.Fecha
        cm.Parameters.Add("@Movimiento", SqlDbType.VarChar).Value = objEntCVacaciones.Movimiento
        cm.Parameters.Add("@Acumular", SqlDbType.Float).Value = objEntCVacaciones.Acumular
        cm.Parameters.Add("@Disminuir", SqlDbType.Float).Value = objEntCVacaciones.Disminuir
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntCVacaciones.Monto
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objEntCVacaciones.Referencia
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntCVacaciones.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCVacaciones.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCVacaciones.Um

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
