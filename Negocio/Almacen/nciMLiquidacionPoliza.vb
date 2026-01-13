Imports Entidades
Imports Datos


'////////////////////////////////  MODIFICACION DE POLIZA 29 DE NOVIEMBRE DEL 2022 /////////////////////////


Public Class nciMLiquidacionPoliza
    Dim objNegciMLiquidacionPoliza As New dciMLiquidacionPoliza

    Public Sub abciMLiquidacionPoliza(ByVal objEntciMLiquidacionPoliza As eciMLiquidacionPoliza)
        objNegciMLiquidacionPoliza.spciMLiquidacionPoliza(objEntciMLiquidacionPoliza)
    End Sub

    Public Sub Sp_Update_CIF(ByVal Empresa As Integer, NumeroPoliza As String, FactorCIF As Decimal)
        objNegciMLiquidacionPoliza.Sp_Update_CIF(Empresa, NumeroPoliza, FactorCIF)
    End Sub

    Public Sub fCalcularCostoCIF(ByVal Empresa As Integer, NumeroPoliza As String)
        objNegciMLiquidacionPoliza.fCalcularCostoCIF(Empresa, NumeroPoliza)
    End Sub

    Public Sub fCalcularSegurosFletes(ByVal Empresa As Integer, NumeroPoliza As String)
        objNegciMLiquidacionPoliza.fCalcularSegurosFletes(Empresa, NumeroPoliza)
    End Sub

    Public Sub SPDELETEPOLIZA(ByVal Empresa As Integer, IdDMPoliza As Integer, NumeroPoliza As String)
        objNegciMLiquidacionPoliza.SPDELETEPOLIZA(Empresa, IdDMPoliza, NumeroPoliza)
    End Sub

    Public Sub Sp_delete_PolizaMaster(ByVal Empresa As Integer, NumeroPoliza As String, FechaIngreso As String)
        objNegciMLiquidacionPoliza.Sp_delete_PolizaMaster(Empresa, NumeroPoliza, FechaIngreso)
    End Sub

End Class