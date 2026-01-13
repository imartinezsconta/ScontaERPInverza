Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpNominas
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

    Private Sub mpNominas_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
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
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 2: Recursos Humanos" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 6: Clientes" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        Me.Text = String.Format("NOMINAS, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
    End Sub

    Private Sub bbiTipoAP_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAP.ItemClick
        MostrarFormulario(xfTipoAccionPersonal, Me, acMensajes)
    End Sub

    Private Sub bbiBancos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiBancos.ItemClick
        MostrarFormulario(xfBancos, Me, acMensajes)
    End Sub

    Private Sub bbiTipoAusencias_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAusencias.ItemClick
        MostrarFormulario(xfTipoAusencia, Me, acMensajes)
    End Sub

    Private Sub bbiDeducciones_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDeducciones.ItemClick
        'MostrarFormulario(xfDeducciones, Me, acMensajes)
        MostrarFormulario(xfCatalogoDeducciones, Me, acMensajes)
    End Sub

    Private Sub bbiIngresos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiIngresos.ItemClick
        'MostrarFormulario(xfIngresos, Me, acMensajes)
        MostrarFormulario(xfCatalogoIngresos, Me, acMensajes)
    End Sub

    Private Sub bbiTipoAccidente_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAccidente.ItemClick
        MostrarFormulario(xfTipoAccidente, Me, acMensajes)
    End Sub

    Private Sub bbiDepartamento_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDepartamento.ItemClick
        'MostrarFormulario(xfDepartamento, Me, acMensajes)
        MostrarFormulario(xfdhDepartamentos, Me, acMensajes)
    End Sub

    Private Sub bbiCargos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargos.ItemClick
        'MostrarFormulario(xfPuesto, Me, acMensajes)
        MostrarFormulario(xfdhPuestos, Me, acMensajes)
    End Sub

    Private Sub bbiHorarios_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiHorarios.ItemClick
        'MostrarFormulario(xfHorario, Me, acMensajes)
    End Sub

    Private Sub bbiNivelAcademico_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNivelAcademico.ItemClick
        MostrarFormulario(xfNivelAcademico, Me, acMensajes)
    End Sub

    Private Sub bbiEstadoColaborador_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoColaborador.ItemClick
        MostrarFormulario(xfEstadoColaborador, Me, acMensajes)
    End Sub

    Private Sub bbiAccionesPersonal_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAccionesPersonal.ItemClick
        'MostrarFormulario(xfAccionesdePersonal, Me, acMensajes)
    End Sub

    Private Sub bbiRetPagar_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRetPagar.ItemClick
        MostrarFormulario(xfPagarRetA, Me, acMensajes)
    End Sub

    Private Sub bbiEmpleado_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEmpleado.ItemClick
        'MostrarFormulario(xfColaborador, Me, acMensajes)
    End Sub

    Private Sub bbiOcupacion_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiOcupacion.ItemClick
        MostrarFormulario(xfOcupacion, Me, acMensajes)
    End Sub

    Private Sub bbiNomina_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNomina.ItemClick
        'MostrarFormulario(xfNomina, Me, acMensajes)
        MostrarFormulario(xfdhNominas, Me, acMensajes)
    End Sub

    'Private Sub bbiContratos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContratos.ItemClick
    '    MostrarFormulario(xfContratos, Me, acMensajes)
    'End Sub

    Private Sub bbiAPxEmpleado_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPxEmpleado.ItemClick
        'MostrarFormulario(xfAprobarAccionesPersonal, Me, acMensajes)
    End Sub

    Private Sub bbiPlanillas_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPlanillas.ItemClick
        MostrarFormulario(xfGenerarPlanillas, Me, acMensajes)
    End Sub

    Private Sub bbiAPD_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPD.ItemClick
        'MostrarFormulario(xfAPDocs, Me, acMensajes)
    End Sub

    Private Sub bbiAPI_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPI.ItemClick
        'OpcionxfAPSalario = True
        'MostrarFormulario(xfAPSalario, Me, acMensajes)
    End Sub

    Private Sub bbiAPDev_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPDev.ItemClick
        'OpcionxfAPSalario = False
        'MostrarFormulario(xfAPSalario, Me, acMensajes)
    End Sub

    Private Sub bbiPrestamos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPrestamos.ItemClick
        'MostrarFormulario(xfPrestamos, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemClick(sender As Object, e As GalleryItemClickEventArgs) Handles rgbiFormas.GalleryItemClick
        My.Settings.Fachada = e.Item.Caption
        My.Settings.Save()
    End Sub

    Private Sub CargarPermisos()
        Dim ds As New DataSet
        Dim i As Integer = 1
        Dim j As Integer = 1

        ds = objnOxR.ExtraerOpcionesxRol(Usuario, ModuloAccesado)
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                For Each cPage As RibbonPage In Me.rcMenuDH.Pages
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

    Private Sub bbiFamiliares_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiFamiliares.ItemClick
        MostrarFormulario(xfColaboradorFamiliares, Me, acMensajes)
    End Sub

    Private Sub bbiNAxEmpleado_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNAxEmpleado.ItemClick
        MostrarFormulario(xfColaboradorAcademicos, Me, acMensajes)
    End Sub

    Private Sub bbiProduccionHoraria_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProduccionHoraria.ItemClick
        'MostrarFormulario(xfProduccionDiaria, Me, acMensajes)
        'MostrarFormulario(xfProduccion, Me, acMensajes)
    End Sub

    Private Sub bbiAprobarProduccion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAprobarProduccion.ItemClick
        'MostrarFormulario(xfAprobarProduccion, Me, acMensajes)
    End Sub

    Private Sub bbDesAprobarAP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbDesAprobarAP.ItemClick
        'MostrarFormulario(xfDesaprobarAP, Me, acMensajes)
    End Sub

    Private Sub bbiCambiarPassRH_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassRH.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiReporteIngresos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteIngresos.ItemClick
        'MostrarFormulario(xfInformeDetalleIngresos, Me, acMensajes)
        MostrarFormulario(xfReporteIngresosDetalle, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleDeducciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleDeducciones.ItemClick
        'MostrarFormulario(xfInformeDetalleDeducciones, Me, acMensajes)
        MostrarFormulario(xfReporteDeduccionesDetalle, Me, acMensajes)
    End Sub

    Private Sub bbiAccxEmpleado_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAccxEmpleado.ItemClick

    End Sub

    Private Sub bbiMovVacas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiMovVacas.ItemClick
        MostrarFormulario(xfColaboradorDetalleVacaciones, Me, acMensajes)
    End Sub

    Private Sub bbiReportesINSS_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesINSS.ItemClick
        MostrarFormulario(xfInformeINSS, Me, acMensajes)
    End Sub

    Private Sub bbiLiquidarEmpleado_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiLiquidarEmpleado.ItemClick
        MostrarFormulario(xfLiquidacion, Me, acMensajes)
    End Sub

    Private Sub bbiAguinaldo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAguinaldo.ItemClick
        MostrarFormulario(xfGenerarPlanillasAguinaldo, Me, acMensajes)
    End Sub

    Private Sub bbiRubrosProvision_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRubrosProvision.ItemClick
        MostrarFormulario(xfRubrosProvision, Me, acMensajes)
    End Sub

    Private Sub bbiTipoPrestamoxMes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoPrestamoxMes.ItemClick
        MostrarFormulario(xfReporteTipoPrestamoxMes, Me, acMensajes)
    End Sub

    Private Sub bbiReportesConstanciaRet_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesConstanciaRet.ItemClick
        MostrarFormulario(xfConstanciaIRAnual, Me, acMensajes)
    End Sub

    Private Sub bbiIndeminizacionAcumulada_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiIndeminizacionAcumulada.ItemClick
        Dim fIndemnizacion As New xfInmdenizacionAcumulada
        fIndemnizacion.ShowDialog()
    End Sub

    Private Sub bbiConfiguraFormatoPlanilla_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfiguraFormatoPlanilla.ItemClick
        MostrarFormulario(xfdhFormatoPlanilla, Me, acMensajes)
    End Sub

    Private Sub bbiNovedadesINSS_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNovedadesINSS.ItemClick
        MostrarFormulario(xfTipoNovedades, Me, acMensajes)
    End Sub

    Private Sub bbiNominasINSS_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNominasINSS.ItemClick
        MostrarFormulario(xfdhNominaINSS, Me, acMensajes)
    End Sub

    Private Sub bbiReportePrestaciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportePrestaciones.ItemClick
        MostrarFormulario(xfReportePrestaciones, Me, acMensajes)
    End Sub
End Class