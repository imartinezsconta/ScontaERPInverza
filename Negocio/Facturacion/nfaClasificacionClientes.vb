Imports Datos
Imports Entidades

Public Class nfaClasificacionClientes
    Public objnfaCC As New dfaClasificacionClientes

    Public Sub dfaClasificacionClientes(objefaCC As efaClasificacionClientes)
        objnfaCC.spfaClasificacionClientes(objefaCC)
    End Sub
End Class
