Imports Datos
Imports Entidades

Public Class nPeriodoFiscal
    Dim objnPeriodoFiscal As New dPeriodoFiscal

    Public Sub ac_PeriodoFiscal(ByVal objPeriodoFiscal As e_cPeriodoFiscal)
        objnPeriodoFiscal.ac_PeriodoFiscal(objPeriodoFiscal)
    End Sub

    Public Function ImprimirPF(ByVal IdEmpresa As String) As DataSet
        Return objnPeriodoFiscal.ImprimirPF(IdEmpresa)
    End Function
End Class
