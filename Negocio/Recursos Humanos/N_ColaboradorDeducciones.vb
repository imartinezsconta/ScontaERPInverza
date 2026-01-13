Imports Datos
Imports Entidades

Public Class N_ColaboradorDeducciones
    Dim objNCD As New D_ColaboradorDeducciones

    Public Sub spColaboradorDeducciones(ByVal objeCD As E_ColaboradorDeducciones, ByVal objeCDD As E_ColaboradorDeduccionesDetalle)
        objNCD.spColaboradorDeducciones(objeCD, objeCDD)
    End Sub
End Class
