Imports Datos
Imports Entidades

Public Class N_RubrosProvision
    Dim objnRP As New D_RubrosProvision

    Public Sub spRubrosProvision(ByVal objeRP As E_RubrosProvision, ByVal objeRPD As E_RubrosProvisionDetalle)
        objnRP.spRubrosProvision(objeRP, objeRPD)
    End Sub
End Class
