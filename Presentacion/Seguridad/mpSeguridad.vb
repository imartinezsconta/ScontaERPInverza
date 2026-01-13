Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpSeguridad
    'Dim objnFG As New nFuncionesGenerales
    Dim objnOxR As New nOpcionesxRol

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub bbiCBancos_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiModulos.ItemClick
        MostrarFormulario(xfModulos, Me, acMensajes)
    End Sub

    Private Sub mpSeguridad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Acceso As New xfAcceso
        Dim ds As New DataSet
        Try
            InitSkins()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("SEGURIDAD, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
    End Sub

    'Private Sub bbiRoles_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRoles.ItemClick
    '    MostrarFormulario(xfRoles, Me, acMensajes)
    'End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        If My.Settings.FechaFinal = vbNullString Then
            My.Settings.FechaInicial = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
            My.Settings.FechaFinal = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
        End If
        My.Settings.Save()
    End Sub
    Private Sub bbiUsuarios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUsuarios.ItemClick
        MostrarFormulario(xfmseUsuarios, Me, acMensajes)
    End Sub

    Private Sub bbiCxBeneficiario_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEmpresa.ItemClick
        MostrarFormulario(xfmseEmpresas, Me, acMensajes)
    End Sub

    Private Sub CargarPermisos()
        Dim ds As New DataSet
        Dim i As Integer = 1
        Dim j As Integer = 1

        ds = objnOxR.ExtraerOpcionesxRol(Usuario, ModuloAccesado)
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                For Each cPage As RibbonPage In Me.RibbonControl.Pages
                    For Each cGroup As RibbonPageGroup In cPage.Groups
                        For Each cbbi As DevExpress.XtraBars.BarButtonItemLink In cGroup.ItemLinks
                            If cbbi.Item.Name = ds.Tables(0).Rows(i - 1).Item(6) Then
                                cbbi.Item.Enabled = True
                                If (Usuario = "imartinez" Or Usuario = "kaguilar") And cbbi.Item.Name = "bbiModulos" Then
                                    cbbi.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                                Else
                                    If cbbi.Item.Name = "bbiModulos" Then
                                        cbbi.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                                    Else
                                        cbbi.Item.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                                    End If
                                End If
                            End If
                        Next
                    Next
                Next
            Next
        Else
            MsgBox("No tiene ningún permiso para este módulo!!!", vbOKOnly, "Advertencia")
            Me.Close()
        End If
    End Sub

    Private Sub bbiOpciones_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiOpciones.ItemClick
        MostrarFormulario(xfOpciones, Me, acMensajes)
    End Sub

    Private Sub bbiOpcionesxRol_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiOpcionesxRol.ItemClick
        MostrarFormulario(xfRoles, Me, acMensajes)
    End Sub

    Private Sub bbiUxR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUxR.ItemClick
        MostrarFormulario(xfUsuariosxEmpresaxRol, Me, acMensajes)
    End Sub

    Private Sub bbiClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClientes.ItemClick
        MostrarFormulario(xfClientesCentinela, Me, acMensajes)
    End Sub

    Private Sub bbiTCC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTCC.ItemClick
        MostrarFormulario(xfTipoCuentaContable, Me, acMensajes)
    End Sub

    Private Sub bbiRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetenciones.ItemClick
        MostrarFormulario(xfRetenciones, Me, acMensajes)
    End Sub

    Private Sub bbiConfiguraReporte_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfiguraReporte.ItemClick
        MostrarFormulario(xfPlantilla, Me, acMensajes)
    End Sub

    Private Sub bbiReporteArchivos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteArchivos.ItemClick
        MostrarFormulario(xfReporteArchivos, Me, acMensajes)
    End Sub

    Private Sub bbiFirmas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiFirmas.ItemClick
        Dim fFirmas As New xfFirmas
        fFirmas.ShowDialog()
    End Sub
End Class