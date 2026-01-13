Imports Datos
Imports Entidades

Public Class nCatalogoContable
    Dim objnCatalogoContable As New dCatalogoContable

    Public Sub acCatalogoContable(ByVal objCatalogoContable As e_cCatalogoContable, ByVal Consecutivo As String)
        objnCatalogoContable.acCatalogoContable(objCatalogoContable, Consecutivo)
    End Sub

    Public Sub acCatalogoContableMasivo(ByVal objCatalogoContable As e_cCatalogoContable)
        objnCatalogoContable.acCatalogoContableMasivo(objCatalogoContable)
    End Sub

    Public Sub acTrasladarCC(ByVal objCatalogoContable As e_cCatalogoContable)
        objnCatalogoContable.acTrasladarCC(objCatalogoContable)
    End Sub

    Public Sub dCatalogoContable(ByVal IdEmpresa As String, ByVal Cuenta As String)
        objnCatalogoContable.dCatalogocontable(IdEmpresa, Cuenta)
    End Sub

    Public Function ImprimirCC(ByVal IdEmpresa As String) As DataSet
        Return objnCatalogoContable.ImprimirCC(IdEmpresa)
    End Function

    Public Sub acHeredarCatalogo(ByVal IdEmpresaO As String, ByVal IdEmpresaD As String, ByVal Nivel As Integer, ByVal Usuario As String)
        objnCatalogoContable.acHeredarCatalogo(IdEmpresaO, IdEmpresaD, Nivel, Usuario)
    End Sub

    Public Sub spConfigurarCatalogoContable(ByVal objeCC As e_cConfigurarCatalogoContable)
        objnCatalogoContable.spConfigurarCatalogoContable(objeCC)
    End Sub
End Class
