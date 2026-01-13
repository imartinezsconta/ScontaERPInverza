Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpCaja
    Dim objnFG As New nFuncionesGenerales
    Dim objnOxR As New nOpcionesxRol

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub bbiCBancos_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRecibos.ItemClick
        MostrarFormulario(xfIngresosCaja, Me, acMensajes)
    End Sub

    Private Sub mpCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Acceso As New xfAcceso
        Dim ds As New DataSet
        Try
            Acceso.Modulo = 8
            InitSkins()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 8: Caja" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 8: Caja" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("CAJA, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
    End Sub

    Private Sub bbiDocumentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRealizarPagos.ItemClick
        MostrarFormulario(xfcaEgresosPago, Me, acMensajes)
    End Sub

    Private Sub bbiElaborar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCerrarCaja.ItemClick
        MostrarFormulario(xfCierreCaja, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        My.Settings.Save()
    End Sub
    Private Sub bbiAnular_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiArqueoCaja.ItemClick
        'MostrarFormulario(xfArqueoCaja, Me, acMensajes)
        MostrarFormulario(xfcaArqueoCaja, Me, acMensajes)
    End Sub

    'Private Sub bbiCxBeneficiario_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
    '    MostrarFormulario(xfReporteCheques, Me, acMensajes)
    'End Sub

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

    Private Sub bbiRptDetalleCheques_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfConsultasDCC, Me, acMensajes)
    End Sub

    Private Sub bbiAperturaCaja_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAperturaCaja.ItemClick
        'MostrarFormulario(xfCajas, Me, acMensajes)
        MostrarFormulario(xfcaCajas, Me, acMensajes)
    End Sub

    Private Sub bbiFinalizarVenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiFinalizarVenta.ItemClick
        MostrarFormulario(xfPagarFacturas, Me, acMensajes)
    End Sub

    Private Sub bbiFormasPago_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiFormasPago.ItemClick
        'MostrarFormulario(xfTipoIngreso, Me, acMensajes)
        MostrarFormulario(xfFormasPago, Me, acMensajes)
    End Sub

    Private Sub bbiTipoEgreso_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoEgreso.ItemClick
        MostrarFormulario(xfTipoEgreso, Me, acMensajes)
    End Sub

    Private Sub mpCaja_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        'If e.CloseReason = CloseReason.UserClosing Then
        '    If TipoIngreso Or TipoEgreso Or AperturaCaja Or AperturaCaja Or FinalizarVenta Or Ingresos Or RealizarPagos Or CerrarCaja Or ArqueoCaja Then
        '        MsgBox("No puede cerrar el Menú de Caja porque tiene una operación pendiente de terminar, por favor verifique")
        '        e.Cancel = True
        '    End If
        ''End If
    End Sub

    Private Sub bbiPuntoVenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPuntoVenta.ItemClick
        'MostrarFormulario(xfPuntoVenta, Me, acMensajes)
    End Sub

    Private Sub bbiAperturaCajaUSD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAperturaCajaUSD.ItemClick
        'MostrarFormulario(xfCajasDolares, Me, acMensajes)
    End Sub

    Private Sub bbiROCC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiROCC.ItemClick
        'MostrarFormulario(xfROCC, Me, acMensajes)
        MostrarFormulario(xfcaROC, Me, acMensajes)
    End Sub

    Private Sub bbiROCD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiROCD.ItemClick
        'MostrarFormulario(xfROCD, Me, acMensajes)
    End Sub

    Private Sub bbiRetencionesIndep_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetencionesIndep.ItemClick
        'MostrarFormulario(xfRetencionesIndep, Me, acMensajes)
        MostrarFormulario(xfcaRetIndependiente, Me, acMensajes)
    End Sub

    Private Sub bbiRetencionesIndepD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetencionesIndepD.ItemClick
        'MostrarFormulario(xfRetencionesIndepD, Me, acMensajes)
    End Sub

    'Private Sub bbiAntiguedadSaldo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
    '    MostrarFormulario(xfAntiguedadSaldo, Me, acMensajes)
    'End Sub

    Private Sub bbiConfigurarROC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarROC.ItemClick
        MostrarFormulario(xfConfigurarROC, Me, acMensajes)
    End Sub

    Private Sub bbiTipoPagoROC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoPagoROC.ItemClick
        MostrarFormulario(xfcaTipoPago, Me, acMensajes)
    End Sub

    Private Sub bbiROCLocal_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiROCLocal.ItemClick
        MostrarFormulario(xfcaROCLocal, Me, acMensajes)
    End Sub

    Private Sub bbiSalidaCaja_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSalidaCaja.ItemClick
        'MostrarFormulario(xfSalidaCaja, Me, acMensajes)
        MostrarFormulario(xfcaSalidaCaja, Me, acMensajes)
    End Sub

    Private Sub bbiEgresosPago_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEgresosPago.ItemClick
        MostrarFormulario(xfcaEgresosPago, Me, acMensajes)
    End Sub

    Private Sub bbiROCCM_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiROCCM.ItemClick
        MostrarFormulario(xfcaROCCM, Me, acMensajes)
    End Sub

    Private Sub bbiCajasxUsuarios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCajasxUsuarios.ItemClick
        MostrarFormulario(xfcaCajasxUsuario, Me, acMensajes)
    End Sub

    Private Sub bbiAnularROC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnularROC.ItemClick
        MostrarFormulario(xfAnularROCxFecha, Me, acMensajes)
    End Sub

    Private Sub bbiListadoROC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoROC.ItemClick
        MostrarFormulario(xfcaReporteROC, Me, acMensajes)
    End Sub

    Private Sub bbiSalidaEfectivoCaja_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSalidaEfectivoCaja.ItemClick
        MostrarFormulario(xfSalidaCajaEfectivo, Me, acMensajes)
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoCuentaCliente.ItemClick
        MostrarFormulario(xfEstadoCuentaCliente, Me, acMensajes)
    End Sub

    Private Sub bbiListadoRocRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoRocRetenciones.ItemClick
        MostrarFormulario(xfListadoROCRetenciones, Me, acMensajes)
    End Sub

    Private Sub bbilistadoderecibos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbilistadoderecibos.ItemClick
        MostrarFormulario(xfConsultaListadodeRecibos, Me, acMensajes)
    End Sub

    Private Sub bbiListadoRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoRetenciones.ItemClick
        MostrarFormulario(xfConsultaListadodeRetenciones, Me, acMensajes)
    End Sub
End Class