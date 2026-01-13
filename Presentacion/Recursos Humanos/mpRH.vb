Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class mpRH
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

    Private Sub mpRH_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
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

        Me.Text = String.Format("CAPITAL HUMANO, Empresa: {0} - '{1}'", IdEmpresa, RazonSocial)
    End Sub

    Private Sub bbiTipoAP_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfTipoAccionPersonal, Me, acMensajes)
    End Sub

    Private Sub bbiBancos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfBancos, Me, acMensajes)
    End Sub

    Private Sub bbiTipoAusencias_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAusencias.ItemClick
        MostrarFormulario(xfTipoAusencia, Me, acMensajes)
    End Sub

    Private Sub bbiDeducciones_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfDeducciones, Me, acMensajes)
        MostrarFormulario(xfCatalogoDeducciones, Me, acMensajes)
    End Sub

    Private Sub bbiIngresos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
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

    Private Sub bbiAccionesPersonal_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfAccionesdePersonal, Me, acMensajes)
    End Sub

    Private Sub bbiRetPagar_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfPagarRetA, Me, acMensajes)
    End Sub

    Private Sub bbiEmpleado_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEmpleado.ItemClick
        'MostrarFormulario(xfColaborador, Me, acMensajes)
        MostrarFormulario(xfdhColaborador, Me, acMensajes)
    End Sub

    Private Sub bbiOcupacion_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiOcupacion.ItemClick
        MostrarFormulario(xfOcupacion, Me, acMensajes)
    End Sub

    Private Sub bbiNomina_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfNomina, Me, acMensajes)
    End Sub

    Private Sub bbiContratos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContratos.ItemClick
        'MostrarFormulario(xfContratos, Me, acMensajes)
        MostrarFormulario(xfdhColaboradorContrato, Me, acMensajes)
    End Sub

    Private Sub bbiAPxEmpleado_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfAprobarAccionesPersonal, Me, acMensajes)
    End Sub

    Private Sub bbiPlanillas_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfGenerarPlanillas, Me, acMensajes)
    End Sub

    Private Sub bbiAPD_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfAPDocs, Me, acMensajes)
    End Sub

    Private Sub bbiAPI_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        OpcionxfAPSalario = True
        MostrarFormulario(xfAPSalario, Me, acMensajes)
    End Sub

    Private Sub bbiAPDev_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        OpcionxfAPSalario = False
        MostrarFormulario(xfAPSalario, Me, acMensajes)
    End Sub

    'Private Sub bbiPrestamos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
    '    MostrarFormulario(xfPrestamos, Me, acMensajes)
    'End Sub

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

    Private Sub bbiProduccionHoraria_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfProduccionDiaria, Me, acMensajes)
        'MostrarFormulario(xfProduccion, Me, acMensajes)
    End Sub

    Private Sub bbiAprobarProduccion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfAprobarProduccion, Me, acMensajes)
    End Sub

    Private Sub rcMenuDH_Click(sender As Object, e As EventArgs) Handles rcMenuDH.Click

    End Sub

    Private Sub bbDesAprobarAP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        MostrarFormulario(xfDesaprobarAP, Me, acMensajes)
    End Sub

    Private Sub bbiCambiarPassRH_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassRH.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiReporteIngresos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfInformeDetalleIngresos, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleDeducciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfInformeDetalleDeducciones, Me, acMensajes)
    End Sub

    Private Sub bbiAccxEmpleado_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)

    End Sub

    Private Sub bbiMovVacas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiMovVacas.ItemClick
        MostrarFormulario(xfColaboradorDetalleVacaciones, Me, acMensajes)
    End Sub

    Private Sub bbiAPD_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPD.ItemClick
        'MostrarFormulario(xfAPDocs, Me, acMensajes)
        MostrarFormulario(xfAPxDocumento, Me, acMensajes)
    End Sub

    Private Sub bbiAPI_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPI.ItemClick
        OpcionxfAPSalario = True
        'MostrarFormulario(xfAPSalario, Me, acMensajes)
        MostrarFormulario(xfAPxIngresos, Me, acMensajes)
    End Sub

    Private Sub bbiAPDev_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPDev.ItemClick
        OpcionxfAPSalario = False
        'MostrarFormulario(xfAPSalarioDeducciones, Me, acMensajes)
        MostrarFormulario(xfAPxDeducciones, Me, acMensajes)
    End Sub

    Private Sub bbiAPxEmpleado_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAPxEmpleado.ItemClick
        MostrarFormulario(xfAprobarAccionesPersonal, Me, acMensajes)
    End Sub

    Private Sub bbDesAprobarAP_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbDesAprobarAP.ItemClick
        MostrarFormulario(xfDesaprobarAP, Me, acMensajes)
    End Sub

    Private Sub bbiPrestamos_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPrestamos.ItemClick
        'MostrarFormulario(xfPrestamos, Me, acMensajes)
        MostrarFormulario(xfColaboradorPrestamos, Me, acMensajes)
    End Sub

    Private Sub bbiIngresosGlobales_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiIngresosGlobales.ItemClick
        MostrarFormulario(xfColaboradoresIngresos, Me, acMensajes)
    End Sub

    Private Sub bbiEmpleadosxDepartamento_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEmpleadosxDepartamento.ItemClick
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe As New xrColaboradoresxDpto 'xrEmpleadosxDepartamento

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirEmpleadosActivosxDepartamento({0})", IdEmpresa), "ColxDep")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xlPeriodoBC.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub BarButtonItem3_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiImprimirColaboradorxSexo.ItemClick
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe As New xrEmpleadosxSexo

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirEmpleadosActivosxSexo({0})", IdEmpresa), "ColxDep")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xlPeriodoBC.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub bbiImprimirColaboradorPorEdad_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiImprimirColaboradorPorEdad.ItemClick
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe As New xrEmpleadosxEdad

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirEmpleadosActivosxEdad({0})", IdEmpresa), "ColxDep")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xlPeriodoBC.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub BarButtonItem3_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiImprimirColaboradorPorRegion.ItemClick
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe As New xrEmpleadosxRegionGeografica

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirEmpleadosActivosxRegionGeografica({0})", IdEmpresa), "ColxDep")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xlPeriodoBC.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub bbiTiposPrestamo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTiposPrestamo.ItemClick
        MostrarFormulario(xfClasificacionPrestamos, Me, acMensajes)
    End Sub

    Private Sub bbiDeduccionesMasivas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDeduccionesMasivas.ItemClick
        MostrarFormulario(xfColaboradorDeducciones, Me, acMensajes)
    End Sub

    Private Sub BarButtonItem3_ItemClick_2(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesColaborador.ItemClick
        'Dim altasBajas As New xfInformeAltaBajas
        'altasBajas.ShowDialog()
        MostrarFormulario(xfInformeAltaBajas, Me, acMensajes)
    End Sub

    Private Sub bbiTipoContrato_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoContrato.ItemClick
        MostrarFormulario(xfdhTipoContrato, Me, acMensajes)
    End Sub

    Private Sub bbiNoAccidentes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNoAccidentes.ItemClick
        MostrarFormulario(xfdhHojaNoAccidentes, Me, acMensajes)
    End Sub

    Private Sub bbiCancelarPrestamoManual_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCancelarPrestamoManual.ItemClick
        MostrarFormulario(xfdhColaboradorPrestamoCancelacionManual, Me, acMensajes)
    End Sub

    Private Sub bbiCargaMasivaVacaciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargaMasivaVacaciones.ItemClick
        MostrarFormulario(xfCargaMasivaVacaciones, Me, acMensajes)
    End Sub

    Private Sub bbiControldeVac_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiControldeVac.ItemClick
        MostrarFormulario(xfdhControlVacaciones, Me, acMensajes)
    End Sub

    Private Sub bbiTipoAP_ItemClick_1(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoAP.ItemClick
        MostrarFormulario(xfTipoAccionPersonal, Me, acMensajes)
    End Sub
End Class