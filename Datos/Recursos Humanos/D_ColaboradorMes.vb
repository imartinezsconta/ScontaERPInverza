Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorMes : Inherits dConectarBD
    Public Sub D_ColaboradorMes()
    End Sub

    Public Sub abColaboradorMes(ByVal objEntCMes As E_ColaboradorMes)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorMes"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCMes.IdEmpleado
        cm.Parameters.Add("@Mes", SqlDbType.VarChar).Value = objEntCMes.Mes
        cm.Parameters.Add("@DevengadoMes", SqlDbType.Money).Value = objEntCMes.DevengadoMes
        cm.Parameters.Add("@Salario", SqlDbType.Money).Value = objEntCMes.Salario
        cm.Parameters.Add("@DiasTRabajados", SqlDbType.Float).Value = objEntCMes.DiasTrabajados
        cm.Parameters.Add("@INSSLaboral", SqlDbType.Money).Value = objEntCMes.INSSLaboral
        cm.Parameters.Add("@INSSPatronal", SqlDbType.Money).Value = objEntCMes.INSSPatronal
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCMes.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCMes.Um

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
