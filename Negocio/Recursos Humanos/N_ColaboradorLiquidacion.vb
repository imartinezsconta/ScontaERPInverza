Imports Datos
Imports Entidades

Public Class N_ColaboradorLiquidacion
    Dim objNegColaboradorLiquidacion As New D_ColaboradorLiquidacion

    Public Sub abColaboradorLiquidacion(ByVal objEntColaboradorLiqidacion As E_ColaboradorLiquidacion)
        objNegColaboradorLiquidacion.abColaboradorLiquidacion(objEntColaboradorLiqidacion)
    End Sub
End Class
