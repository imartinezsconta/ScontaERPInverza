Imports Datos
Imports Entidades

Public Class nfaPlantillaNC
    Dim nfaPR As New dfaPlantillaNC
    Dim objnFG As New nFuncionesGenerales
    Public Sub spfaPlantillaNC(objePROC As efaPlantillaNC)
        nfaPR.spfaPlantillaNC(objePROC)
    End Sub
End Class
