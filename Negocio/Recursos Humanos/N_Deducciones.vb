Imports Datos
Imports Entidades

Public Class N_Deducciones
    Dim objNegDeducciones As New D_Deducciones

    Public Sub abDeducciones(ByVal objEntDeducciones As E_Deducciones)
        objNegDeducciones.abDeducciones(objEntDeducciones)
    End Sub

End Class
