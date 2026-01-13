Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpCuentasxPagar
    Dim objnFG As New nFuncionesGenerales
    Dim objnOxR As New nOpcionesxRol

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub bbiCBancos_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnularCompra.ItemClick
        MostrarFormulario(xfAnularCompras, Me, acMensajes)
    End Sub

    Private Sub mpCuentasxPagar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Acceso As New xfAcceso
        Dim ds As New DataSet
        Try
            Acceso.Modulo = 9
            InitSkins()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 9: Cuentas x Pagar" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 9: Cuentas x Pagar" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("CUENTAS POR PAGAR, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
    End Sub

    Private Sub bbiDocumentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnularNotaCredito.ItemClick
        'MostrarFormulario(xfEgresosCaja, Me, acMensajes)
    End Sub

    Private Sub bbiElaborar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCerrarCaja.ItemClick
        MostrarFormulario(xfCierreCaja, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        If My.Settings.FechaFinal = vbNullString Then
            My.Settings.FechaInicial = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
            My.Settings.FechaFinal = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
        End If
        My.Settings.Save()
    End Sub
    Private Sub bbiAnular_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfArqueoCaja, Me, acMensajes)
    End Sub

    'Private Sub bbiCxBeneficiario_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDocumentos.ItemClick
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

    Private Sub bbiAperturaCaja_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiComprasCreditoD.ItemClick
        'MostrarFormulario(xfComprasDolares, Me, acMensajes)
        MostrarFormulario(xffaCompras, Me, acMensajes)
    End Sub

    Private Sub bbiNotasCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNotasCredito.ItemClick
        'MostrarFormulario(xfPagarFacturas, Me, acMensajes)
        MostrarFormulario(xfNotaCredito, Me, acMensajes)
    End Sub

    Private Sub bbiTipoIngreso_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProveedores.ItemClick
        'MostrarFormulario(xfProveedores, Me, acMensajes)
        MostrarFormulario(xfCatalogoProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiComprasCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiComprasCredito.ItemClick
        'MostrarFormulario(xfComprasCordobas, Me, acMensajes)
        MostrarFormulario(xffaCompras, Me, acMensajes)
    End Sub

    Private Sub mpCaja_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        'If e.CloseReason = CloseReason.UserClosing Then
        '    If TipoIngreso Or TipoEgreso Or AperturaCaja Or AperturaCaja Or FinalizarVenta Or Ingresos Or RealizarPagos Or CerrarCaja Or ArqueoCaja Then
        '        MsgBox("No puede cerrar el Menú de Caja porque tiene una operación pendiente de terminar, por favor verifique")
        '        e.Cancel = True
        '    End If
        ''End If
    End Sub

    Private Sub bbiProyeccionPagos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProyeccionPagos.ItemClick
        'MostrarFormulario(xfEstadoCuentaProveedor, Me, acMensajes)
        MostrarFormulario(xfProyeccionPagos, Me, acMensajes)
    End Sub

    Private Sub bbiConsultaDocumentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConsultaDocumentos.ItemClick
        MostrarFormulario(xfConsultaCXP, Me, acMensajes)
    End Sub

    Private Sub bbiRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetenciones.ItemClick
        'MostrarFormulario(xfRetencionesIR, Me, acMensajes)
        MostrarFormulario(xfRetencionesIRAlcaldia, Me, acMensajes)
    End Sub

    Private Sub bbiAplicarAnticipo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAplicarAnticipo.ItemClick
        MostrarFormulario(xfAplicarAnticiposProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiAntiguedadSaldoCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAntiguedadSaldoCxP.ItemClick
        'MostrarFormulario(xfAntiguedadSaldoCxP, Me, acMensajes)
        MostrarFormulario(xfAntiguedadDeSaldosCxP, Me, acMensajes)
    End Sub

    Private Sub bbiTipoNC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoNC.ItemClick
        MostrarFormulario(xfTipoNCcxp, Me, acMensajes)
    End Sub

    Private Sub bbiTipodeProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipodeProveedores.ItemClick
        MostrarFormulario(xfTipoProveedor, Me, acMensajes)
    End Sub

    Private Sub bbiReporteAnticiposProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteAnticiposProveedores.ItemClick
        MostrarFormulario(xfbcAnticipoProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiCambiarPassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassword.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiEstadoCtaProveedor_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoCtaProveedor.ItemClick
        MostrarFormulario(xfParametroEstadoCuenta, Me, acMensajes)
    End Sub

    Private Sub bbidetallecxp_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbidetallecxp.ItemClick
        MostrarFormulario(xfConsultaDetalleCxP, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleNotaCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleNotaCredito.ItemClick
        MostrarFormulario(xfConsultaDetalleNotaCredito, Me, acMensajes)
    End Sub

    Private Sub bbiCatalogoEncargadoCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCatalogoEncargadoCxP.ItemClick
        MostrarFormulario(xfCatalogodeEncargado, Me, acMensajes)
    End Sub

    Private Sub bbiPagosMultiplesxChequesCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPagosMultiplesxChequesCxP.ItemClick
        MostrarFormulario(xfConsultaDetallePagosMxCheques, Me, acMensajes)
    End Sub

    Private Sub bbiDetallePagoCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetallePagoCxP.ItemClick

    End Sub

    Private Sub bbiConfiguracionCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfiguracionCxP.ItemClick
        MostrarFormulario(xfaConfiguracionCxP, Me, acMensajes)
    End Sub
End Class