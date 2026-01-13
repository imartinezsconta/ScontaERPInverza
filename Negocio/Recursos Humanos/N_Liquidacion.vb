Imports Datos
Imports Entidades

Public Class N_Liquidacion
    Dim objNegLiquidacion As New D_Liquidacion

    Public Sub abLiquidacion(ByVal objEntLiquidacion As E_Liquidacion)
        objNegLiquidacion.abLiquidacion(objEntLiquidacion)
    End Sub

End Class
