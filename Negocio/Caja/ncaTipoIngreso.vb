Imports Datos
Imports Entidades

Public Class ncaTipoIngreso
    Dim ncaTipoIngreso As New dcaTipoIngreso

    Public Sub CaTipoIngreso(objecaTipoIngreso As ecaTipoIngreso)
        ncaTipoIngreso.spcaTipoIngreso(objecaTipoIngreso)
    End Sub

End Class
