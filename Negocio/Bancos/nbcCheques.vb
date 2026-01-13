Imports Datos
Imports Entidades

Public Class nbcCheques
    Dim nbcC As New dbcCheques
    Dim objnFG As New nFuncionesGenerales

    Public Sub spbcPlantillaCheques(objePlantillaCheques As ebcCheques)
        nbcC.spbcPlantillaCheques(objePlantillaCheques)
    End Sub
End Class
