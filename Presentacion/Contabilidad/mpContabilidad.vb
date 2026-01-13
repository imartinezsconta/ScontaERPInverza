Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpContabilidad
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
        SkinHelper.InitSkinGallery(rgbiFormas, True)
    End Sub

    Private Sub MenuPrincipal_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim ds As New DataSet
        Try
            InitSkins()
            Me.InitSkinGallery()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 1: Contabilidad" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar Transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 1: Contabilidad" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("CONTABILIDAD, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
        'MostrarFormulario(xfAsientosDescuadrados, Me, acMensajes)
        MostrarFormulario(xfAsientosConDescuadre, Me, acMensajes)
    End Sub

    Private Sub bbiEmpresas_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEmpresas.ItemClick
        'MostrarFormulario(xfEmpresas, Me, acMensajes)
    End Sub

    Private Sub bbiCatalogoContable_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCatalogoContable.ItemClick
        'MostrarFormulario(xfCatalogoContable, Me, acMensajes)
        'MostrarFormulario(xfCatalogoC, Me, acMensajes)
        MostrarFormulario(xfcCatalogoContable, Me, acMensajes)
    End Sub

    Private Sub bbiTDocumentos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTDocumentos.ItemClick
        MostrarFormulario(xfTipoDocumentos, Me, acMensajes)
    End Sub

    Private Sub bbiTipoAsiento_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAsiento.ItemClick
        MostrarFormulario(xfTipoAsiento, Me, acMensajes)
    End Sub

    Private Sub bbiTasaCambio_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTasaCambio.ItemClick
        MostrarFormulario(xfTasaCambio, Me, acMensajes)
    End Sub

    Private Sub bbiGenerarPeriodoContable_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiGenerarPeriodoContable.ItemClick
        MostrarFormulario(xfPeriodoFiscal, Me, acMensajes)
    End Sub

    Private Sub bbiAsientosContables_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAsientosContables.ItemClick
        MostrarFormulario(xfAsientosContables, Me, acMensajes)
    End Sub

    Private Sub bbiRevertirAsiento_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRevertirAsiento.ItemClick
        MostrarFormulario(xfRevertirAsientos, Me, acMensajes)
    End Sub

    Private Sub bbiDiferencialCambiario_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDiferencialCambiario.ItemClick
        MostrarFormulario(xfDiferencialCambiario, Me, acMensajes)
    End Sub

    Private Sub bbiCierreMensual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCierreMensual.ItemClick
        MostrarFormulario(xfCierreMensual, Me, acMensajes)
    End Sub

    Private Sub bbiAplicarCierreMensual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAplicarCierreMensual.ItemClick
        EtiquetaCierre = "Aplicar Cierre"
        'MostrarFormulario(xfAplicarDesaplicarCM, Me, acMensajes)
        'MostrarFormulario(xfCerrarAbrirMes, Me, acMensajes)
        xfCerrarAbrirMes.ShowDialog()
    End Sub

    Private Sub bbiAbrirCierreMensual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAbrirCierreMensual.ItemClick
        EtiquetaCierre = "Desaplicar Cierre"
        'MostrarFormulario(xfAplicarDesaplicarCM, Me, acMensajes)
        xfCerrarAbrirMes.ShowDialog()
    End Sub

    Private Sub bbiUsuarios_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUsuarios.ItemClick
        MostrarFormulario(xfUsuarios, Me, acMensajes)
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
            ds = objnFG.Consultas(String.Format("Select Coalesce([Utiliza Centro Costo],0) From mseEmpresas Where id_empresa = {0}", IdEmpresa), "VCC")
            If ds.Tables(0).Rows(0).Item(0) = False Then
                Me.bbiCentroCostos.Enabled = False
            Else
                Me.bbiCentroCostos.Enabled = True
            End If
        Else
            MsgBox("No tiene ningún permiso para este módulo!!!", vbOKOnly, "Advertencia")
            Me.Close()
        End If
    End Sub

    Private Sub bbiCompCierreAnual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCompCierreAnual.ItemClick
        MostrarFormulario(xfCierreAnual, Me, acMensajes)
    End Sub

    Private Sub bbiCierreAnual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCierreAnual.ItemClick
        EtiquetaCierre = "Aplicar Cierre"
        MostrarFormulario(xfAplicarDesaplicarCA, Me, acMensajes)
    End Sub

    Private Sub bbiAbrirCierreAnual_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAbrirCierreAnual.ItemClick
        EtiquetaCierre = "Desaplicar Cierre"
        MostrarFormulario(xfAplicarDesaplicarCA, Me, acMensajes)
    End Sub

    Private Sub bbiBalanzaComprobacion_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiBalanzaComprobacion.ItemClick
        'MostrarFormulario(xfBalanzaComprobacion, Me, acMensajes)
        MostrarFormulario(xfBalanza, Me, acMensajes)
        'Dim fBalanza As New xfBalanza
        'fBalanza.MdiParent = Me.Parent
        'fBalanza.Show()
    End Sub

    Private Sub bbiBalanceGeneral_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiBalanceGeneral.ItemClick
        MostrarFormulario(xfSituacionFinanciera, Me, acMensajes)
        'xfSituacionFinanciera.Show()
    End Sub

    Private Sub bbiEstadoResultado_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoResultado.ItemClick
        MostrarFormulario(xfEstadoResultado, Me, acMensajes)
        'xfEstadoResultado.Show()
    End Sub

    Private Sub bbiAuxiliarContable_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAuxiliarContable.ItemClick
        MostrarFormulario(xfAuxiliarContable, Me, acMensajes)
    End Sub

    Private Sub bbiHeredarCC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiHeredarCC.ItemClick
        MostrarFormulario(xfHeredarCC, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_Gallery_ItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.Gallery.ItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        If My.Settings.FechaFinal = vbNullString Then
            My.Settings.FechaInicial = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
            My.Settings.FechaFinal = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
        End If
        My.Settings.Save()
    End Sub

    Private Sub bbiConfiguracion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfiguracion.ItemClick
        MostrarFormulario(xfConfiguracion, Me, acMensajes)
    End Sub

    Private Sub bbiLibrosContables_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiLibrosContables.ItemClick
        'MostrarFormulario(xfLibrosContables, Me, acMensajes)
        'MostrarFormulario(xfLibros, Me, acMensajes)
        xfLibros.ShowDialog()
    End Sub

    Private Sub bbiCambiarPass_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPass.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarSF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarSF.ItemClick
        MostrarFormulario(xfConfigurarSF, Me, acMensajes)
    End Sub

    Private Sub bbiPanoramico_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPanoramico.ItemClick
        MostrarFormulario(xfPanoramicoContable, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarER_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarER.ItemClick
        MostrarFormulario(xfConfigurarER, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarCC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarCC.ItemClick
        MostrarFormulario(xfConfigurarCC, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarEntradas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarEntradas.ItemClick
        MostrarFormulario(xfContabilizarEntradas, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarFacturaCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarFacturaCredito.ItemClick
        MostrarFormulario(xfContabilizarFacturasCredito, Me, acMensajes)
    End Sub

    Private Sub bbiROC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiROC.ItemClick
        MostrarFormulario(xfContabilizarROC, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarRetIndep_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarRetIndep.ItemClick
        MostrarFormulario(xfContabilizarRetIndep, Me, acMensajes)
    End Sub

    Private Sub bbiNCCxP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNCCxP.ItemClick
        MostrarFormulario(xfContabilizarNCCxP, Me, acMensajes)
    End Sub

    Private Sub bbiAjusteCambiarioCuentasME_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAjusteCambiarioCuentasME.ItemClick
        MostrarFormulario(xfContabilizarAjusteCuentasME, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarAplicacionAnticipo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarAplicacionAnticipo.ItemClick
        MostrarFormulario(xfContabilizarAnticipoProveedores, Me, acMensajes)
    End Sub

    Private Sub bbiSalidasdeInventario_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSalidasdeInventario.ItemClick
        MostrarFormulario(xfContabilizarSalidas, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarFacturasCreditoCosto_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarFacturasCreditoCosto.ItemClick
        MostrarFormulario(xfContabilizarFacturasCreditoCosto, Me, acMensajes)
    End Sub

    Private Sub bbiContabilizarTraslados_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContabilizarTraslados.ItemClick
        MostrarFormulario(xfContabilizarTaslados, Me, acMensajes)
    End Sub

    Private Sub bbiRFCreditoFiscal_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRFCreditoFiscal.ItemClick
        MostrarFormulario(xfRFCreditoFiscal, Me, acMensajes)
    End Sub

    Private Sub bbiCentroCostos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCentroCostos.ItemClick
        MostrarFormulario(xfcCentrosdeCostos, Me, acMensajes)
    End Sub

    Private Sub bbiRFDetalleFacturacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRFDetalleFacturacion.ItemClick
        MostrarFormulario(xfRFDetalleFacturacion, Me, acMensajes)
    End Sub

    Private Sub bbiRFDetalleRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRFDetalleRetenciones.ItemClick
        MostrarFormulario(xfConsultaDetalleRetencionxCliente, Me, acMensajes)
    End Sub

    Private Sub bbiRFDetalleRetProveedor_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRFDetalleRetProveedor.ItemClick
        MostrarFormulario(xfConsultaDetalleRetenciones, Me, acMensajes)
    End Sub

    Private Sub bbiRetenciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetenciones.ItemClick
        MostrarFormulario(xfRetencionesIRAlcaldia, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarFE_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarFE.ItemClick
        MostrarFormulario(xfConfigurarFC, Me, acMensajes)
    End Sub

    Private Sub bbiCargaMasivaCatalogoContable_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargaMasivaCatalogoContable.ItemClick
        'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
        If PermisoAdministrador = False Then
            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta Opción de Menú, por favor contacte al administrador", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        MostrarFormulario(xfCargaMasivaCatalogoContable, Me, acMensajes)
    End Sub

    Private Sub bbiAsientosContablesCCM_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAsientosContablesCCM.ItemClick
        MostrarFormulario(xfAsientosContablesconCarga, Me, acMensajes)
    End Sub
End Class