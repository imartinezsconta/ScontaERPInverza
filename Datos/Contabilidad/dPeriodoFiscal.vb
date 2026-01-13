Imports System.Data
Imports System.Data.SqlClient
Imports Entidades
Imports System.Text.RegularExpressions

Public Class dPeriodoFiscal : Inherits dConectarBD
    Public Sub dPeriodoFiscal()
    End Sub

    Public Sub ac_PeriodoFiscal(ByVal objPeriodoFiscal As e_cPeriodoFiscal)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spPeriodoFiscal"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objPeriodoFiscal.IdEmpresa
        cm.Parameters.Add("@Año", SqlDbType.Int).Value = objPeriodoFiscal.Año
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objPeriodoFiscal.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objPeriodoFiscal.Um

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

    Public Function ImprimirPF(ByVal IdEmpresa As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirPF"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function
End Class
