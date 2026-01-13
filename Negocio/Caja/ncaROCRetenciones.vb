Imports Entidades
Imports Datos

Public Class ncaROCRetenciones
    Dim objncaROCRet As New dcaROCRetenciones

    Public Sub spcaROCRetenciones(ByVal ecaROCRET As ecaROCRetenciones)
        objncaROCRet.spcaROCRetenciones(ecaROCRET)
    End Sub

    Public Sub spcaROCRetencionesLocales(ByVal ecaROCRETL As ecaROCRetencionesLocales)
        objncaROCRet.spcaROCRetencionesLocales(ecaROCRETL)
    End Sub

End Class
