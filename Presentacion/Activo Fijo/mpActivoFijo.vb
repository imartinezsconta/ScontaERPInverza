Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class mpActivoFijo
    Dim objnFG As New nFuncionesGenerales
    Dim objnOxR As New nOpcionesxRol

#Region "Metodos"
    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub InitSkinGallery()
        SkinHelper.InitSkinGallery(rgbiFormasAF, True)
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

#End Region

#Region "Acciones"
    Private Sub mpActivoFijo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & IdEmpresa & " " & RazonSocial & " - Módulo # 4: Propiedad Planta y Equipos" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar Transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & IdEmpresa & RazonSocial & " - Módulo # 4: Propiedad Planta y Equipos" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("PROPIEDAD PLANTA Y EQUIPOS, Empresa: {1} - {0}", RazonSocial, IdEmpresa)
    End Sub

    'Carga catalogo de clasificacion
    Private Sub bbiClasificacionAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClasificacionAF.ItemClick
        MostrarFormulario(xfafClasificacionAF, Me, acMensajes)
    End Sub

    Private Sub bbiDepartamentosAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDepartamentosAF.ItemClick
        MostrarFormulario(xfafDepartamentos, Me, acMensajes)
    End Sub

    Private Sub btActivoFijo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiActivoFijo.ItemClick
        MostrarFormulario(xfafActivoFijo, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleAF.ItemClick
        MostrarFormulario(xfComprasAF, Me, acMensajes)
    End Sub

    Private Sub bbiAsignarAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAsignarAF.ItemClick
        MostrarFormulario(xfafAsignacion, Me, acMensajes)
    End Sub

    Private Sub bbiBajaAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiBajaAF.ItemClick

    End Sub

    Private Sub bbiDepreciarAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDepreciarAF.ItemClick
        MostrarFormulario(xfafDepreciacion, Me, acMensajes)
    End Sub

    Private Sub bbiBajassAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiBajassAF.ItemClick
        MostrarFormulario(xfafBajas, Me, acMensajes)
    End Sub

    Private Sub bbiFichaGeneralAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiFichaGeneralAF.ItemClick
        Try
            Dim ds As New DataSet
            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
            Dim Informe As New xrafActivoFijo

            Informe.xrRazonSocial.Text = RazonSocial
            ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
            Informe.DataSource = Nothing

            Informe.DataSource = objnFG.Consultas((String.Format("Select * from fActivosFijos ({0})", IdEmpresa)), "fActivosFijos")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                Dim ms As New MemoryStream(Img)
                Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                Informe.xrpbLogo.Image = Image.FromStream(ms)
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                'Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - {0}", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub bbiReporteLibrosAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteLibrosAF.ItemClick
        MostrarFormulario(xfReporteLibrosActivoFijo, Me, acMensajes)
    End Sub

    Private Sub bbiAsignacionesDetalleAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAsignacionesDetalleAF.ItemClick
        MostrarFormulario(xfReporteAsignaciones, Me, acMensajes)
    End Sub

    Private Sub bbiTrasladosAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTrasladosAF.ItemClick
        MostrarFormulario(xfTraslado, Me, acMensajes)
    End Sub

    Private Sub bbiCargosAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargosAF.ItemClick
        MostrarFormulario(xfafPuestos, Me, acMensajes)
    End Sub

    Private Sub bbiColaboradoresAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiColaboradoresAF.ItemClick
        MostrarFormulario(xfafColaborador, Me, acMensajes)
    End Sub

    Private Sub bbiCargaMasivaAF_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargaMasivaAF.ItemClick
        MostrarFormulario(xfCargaMasivoActivoFijo, Me, acMensajes)
    End Sub

    Private Sub bbiCambiarPassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassword.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiDistxCC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDistxCC.ItemClick
        If UtilizaCC Then
            MostrarFormulario(xfafDistribucionxCC, Me, acMensajes)
        Else
            MsgBox("Esta Empresa no tiene configurado el uso de Centros de Costos, por favor verifique", vbOKOnly, "Advertencia")
        End If
    End Sub
#End Region

End Class