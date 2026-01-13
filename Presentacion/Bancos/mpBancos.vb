Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Ribbon
Imports Negocio
Imports DevExpress.XtraBars.Helpers

Public Class mpBancos

    Dim objnFG As New nFuncionesGenerales
    Dim objnOxR As New nOpcionesxRol

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub InitSkinGallery()
        SkinHelper.InitSkinGallery(rgbiFormasBanco, True)
    End Sub

    Private Sub bbiCBancos_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCBancos.ItemClick
        'MostrarFormulario(xfBancosCuentas, Me, acMensajes)
        MostrarFormulario(xfbcBancosDetalles, Me, acMensajes)
    End Sub

    Private Sub mpBancos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            'Dim Acceso As New xfAcceso
            Dim ds As New DataSet

            InitSkins()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 3: Bancos" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 3: Bancos" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("BANCOS, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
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

    Private Sub bbiDocumentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDocumentos.ItemClick
        MostrarFormulario(xfbcDocumentos, Me, acMensajes)
    End Sub

    Private Sub bbiElaborar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiElaborar.ItemClick
        Dim Cheques As New xfCheques With {
            .Transaccion = False
        }
        MostrarFormulario(xfCheques, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        My.Settings.Save()
    End Sub
    Private Sub bbiAnular_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnular.ItemClick
        MostrarFormulario(xfAnularChequexFecha, Me, acMensajes)
    End Sub

    Private Sub bbiTipoDocBancarios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoDocBancarios.ItemClick
        MostrarFormulario(xfTipoDocBancos, Me, acMensajes)
    End Sub

    Private Sub bbiIngresosBancarios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiIngresosBancarios.ItemClick
        xfTransacciones.Transaccion = True
        MostrarFormulario(xfTransacciones, Me, acMensajes)
    End Sub

    Private Sub bbiEgresosBancarios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEgresosBancarios.ItemClick
        xfTransaccionesEgresosB.Transaccion = False
        MostrarFormulario(xfTransaccionesEgresosB, Me, acMensajes)
    End Sub

    Private Sub bbiTransfBancaria_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTransfBancaria.ItemClick
        xfTransferenciaBancaria.Transaccion = True
        MostrarFormulario(xfTransferenciaBancaria, Me, acMensajes)
    End Sub

    Private Sub bbiConciliacionCordobas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConciliacionCordobas.ItemClick
        MostrarFormulario(xfbcConciliaciones, Me, acMensajes)
    End Sub

    Private Sub bbiAnticipoCkProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnticipoCkProveedores.ItemClick
        MostrarFormulario(xfChequeAnticipoProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiAnticipoTransfProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnticipoTransfProveedores.ItemClick
        MostrarFormulario(xfTransaccionesEgresosBAntiProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiConciliacionDolares_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
    End Sub

    Private Sub bbiReportesBanco_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesBanco.ItemClick
        xfbcReporteBancos.ShowDialog()
    End Sub

    Private Sub bbiPagoProveedoresCkMultiple_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPagoProveedoresCkMultiple.ItemClick
        MostrarFormulario(xfChequeProveedoresComprasMultiple, Me, acMensajes)
    End Sub

    Private Sub bbiPagoMultiplexTransferencia_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPagoMultiplexTransferencia.ItemClick
        MostrarFormulario(xfTransferenciaAProveedoresMultiple, Me, acMensajes)
    End Sub

    Private Sub bbiConfiguraCK_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfiguraCK.ItemClick
        'MostrarFormulario(xfConfiguraReporteCk, Me, acMensajes)
        MostrarFormulario(xfConfiguraCheques, Me, acMensajes)
    End Sub

    Private Sub bbiListadoIngresos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoIngresos.ItemClick
        MostrarFormulario(xfbcDocumentosIngresos, Me, acMensajes)
    End Sub

    Private Sub bbiListadoEgresos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoEgresos.ItemClick
        MostrarFormulario(xfbcDocumentosEgresos, Me, acMensajes)
    End Sub

    Private Sub bbiListadoCheques_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoCheques.ItemClick
        MostrarFormulario(xfbcListadoCheques, Me, acMensajes)
    End Sub

    Private Sub bbiListadAnticiposProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) 
        MostrarFormulario(xfbcAnticipoProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiCambiarPassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassword.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub
End Class