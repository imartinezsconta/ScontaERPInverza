Imports Datos
Imports Entidades

Public Class N_LiquidacionDeducciones
    Dim objNegLiqDed As D_LiquidacionDeduccion

    Public Sub abLiquidacionDeduccion(ByVal objEntLiquidacionDed As E_LiquidacionDeducciones)
        objNegLiqDed.abLiquidacionDeduccion(objEntLiquidacionDed)
    End Sub

End Class
