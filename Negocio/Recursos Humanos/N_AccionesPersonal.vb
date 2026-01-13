Imports Datos
Imports Entidades

Public Class N_AccionesPersonal
    Implements IDisposable
    Dim objNegAP As New D_AccionesPersonal

    Public Sub Dispose() Implements IDisposable.Dispose
        If objNegAP IsNot Nothing Then
            objNegAP.Dispose()
            objNegAP = Nothing
        End If
    End Sub

    Public Sub abAP12(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP12(objEntAP)
    End Sub

    Public Sub abAP11(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP11(objEntAP)
    End Sub

    Public Sub abAP10(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP10(objEntAP)
    End Sub

    Public Sub abAP9(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP9(objEntAP)
    End Sub

    Public Sub abAP8(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP8(objEntAP)
    End Sub

    Public Sub abAP7(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP7(objEntAP)
    End Sub

    Public Sub abAP6(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP6(objEntAP)
    End Sub

    Public Sub abAP5(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP5(objEntAP)
    End Sub

    Public Sub abAP4(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP4(objEntAP)
    End Sub

    Public Sub abAP123(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAP123(objEntAP)
    End Sub

    Public Sub abAccionesPersonal(ByVal objEntAP As E_AccionesPersonal)
        objNegAP.abAccionesPersonal(objEntAP)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegAP.ListarDatos
    End Function

End Class
