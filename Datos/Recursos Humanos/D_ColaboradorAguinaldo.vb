Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorAguinaldo : Inherits dConectarBD
    Public Sub D_ColaboradorAguinaldo()
    End Sub

    Public Sub abColaboradorAguinaldo(ByVal objEntCAguinaldo As E_ColaboradorAguinaldo)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorAguinaldo"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCAguinaldo.IdEmpleado
        cm.Parameters.Add("@Año", SqlDbType.Int).Value = objEntCAguinaldo.Año
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntCAguinaldo.IdNomina
        cm.Parameters.Add("@DiasaPagar", SqlDbType.Float).Value = objEntCAguinaldo.DiasaPagar
        cm.Parameters.Add("@SalarioMes", SqlDbType.Money).Value = objEntCAguinaldo.SalarioMes
        cm.Parameters.Add("@SalarioDiario", SqlDbType.Money).Value = objEntCAguinaldo.SalarioDiario
        cm.Parameters.Add("@Embargo", SqlDbType.Money).Value = objEntCAguinaldo.Embargo
        cm.Parameters.Add("@Adelanto", SqlDbType.Money).Value = objEntCAguinaldo.Adelanto
        cm.Parameters.Add("@Neto", SqlDbType.Money).Value = objEntCAguinaldo.Neto
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCAguinaldo.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCAguinaldo.Um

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
