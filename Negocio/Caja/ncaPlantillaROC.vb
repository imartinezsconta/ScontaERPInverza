Imports Datos
Imports Entidades

Public Class ncaPlantillaROC
    Dim ncaPR As New dcaPlantillaROC
    Dim objnFG As New nFuncionesGenerales

    Public Sub spcaPlantillaROC(objePROC As ecaPlantillaROC)
        ncaPR.spcaPlantillaROC(objePROC)
    End Sub
End Class
