Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorAFiscal : Inherits dConectarBD
    Public Sub D_ColaboradorAFiscal()
    End Sub

    Public Sub abColaboradorAFiscal(ByVal objEntCAFiscal As E_ColaboradorAFiscal)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorAñoFiscal"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntCAFiscal.IdEmpleado
        cm.Parameters.Add("@AñoFiscal", SqlDbType.Int).Value = objEntCAFiscal.AñoFiscal
        cm.Parameters.Add("@DevegadoAcumulado", SqlDbType.Money).Value = objEntCAFiscal.DevengadoAcumulado
        cm.Parameters.Add("@IRAcumulado", SqlDbType.Money).Value = objEntCAFiscal.IRAcumulado
        cm.Parameters.Add("@FechaInicial", SqlDbType.Date).Value = objEntCAFiscal.FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.Date).Value = objEntCAFiscal.FechaFinal
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCAFiscal.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCAFiscal.Um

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
