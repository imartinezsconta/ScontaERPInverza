Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfmseEmpresas
    Dim objnFG As New nFuncionesGenerales
    Dim objeEmpresas As New ecEmpresas
    Dim objnEmpresas As New nEmpresas
    Dim riFoto As New Repository.RepositoryItemPictureEdit

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(" Select  [id_empresa]
                                      ,[ruc]
                                      ,[cedula]
                                      ,[razon_social]
                                      ,[direccion]
                                      ,[telefono]
                                      ,[gerente_general]
                                      ,[factor_ir]
                                      ,[logo]
                                      ,[alto_logo]
                                      ,[ancho_logo]
                                      ,[activa]
                                      ,[id_cliente]
                                      ,[Impresion Voucher]
                                      ,[Autorizacion DGI]
                                      ,COALESCE([IdclasificacionEmpresa],0) AS IdclasificacionEmpresa
                                      ,COALESCE([Utiliza Centro Costo],0) AS [Utiliza Centro Costo]
                                      ,COALESCE([Servicios],0) AS [Servicios]
                                      ,[Registra Vehiculos] 
                                      ,COALESCE([Porcentaje Costo Administrativo],0) AS [Porcentaje Costo Administrativo]
                                      ,COALESCE([Margen Utilidad],0) AS [Margen Utilidad]
                                      ,COALESCE([Nombre Cheque],'') AS [Nombre Cheque]  
                                      ,[uc]
                                      ,[um]
                                      ,[fc]
                                      ,[fm]
                                From mseEmpresas", "Empresas")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        ripeLogo.SizeMode = PictureSizeMode.Stretch
        gvRegistros.Columns("id_cliente").Width = 40
        gvRegistros.Columns("id_empresa").Width = 40
        gvRegistros.Columns("ruc").Width = 120
        gvRegistros.Columns("cedula").Width = 120
        gvRegistros.Columns("razon_social").Width = 210
        gvRegistros.Columns("direccion").Width = 300
        gvRegistros.Columns("telefono").Width = 90
        gvRegistros.Columns("gerente_general").Width = 150
        gvRegistros.Columns("factor_ir").Width = 80
        gvRegistros.Columns("logo").Width = 100
        gvRegistros.Columns("alto_logo").Width = 90
        gvRegistros.Columns("ancho_logo").Width = 90
        gvRegistros.Columns("activa").Width = 40
        gvRegistros.Columns("Impresion Voucher").Width = 40
        gvRegistros.Columns("Autorizacion DGI").Width = 80
        gvRegistros.Columns("Nombre Cheque").Width = 120
        gvRegistros.Columns("IdclasificacionEmpresa").Width = 40
        gvRegistros.Columns("Utiliza Centro Costo").Width = 40
        gvRegistros.Columns("Servicios").Width = 40
        gvRegistros.Columns("Registra Vehiculos").Width = 40
        gvRegistros.Columns("Porcentaje Costo Administrativo").Width = 80
        gvRegistros.Columns("Margen Utilidad").Width = 80

        gvRegistros.Columns.Item("logo").ColumnEdit = ripeLogo 'riFoto
        gvRegistros.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog With {
            .Multiselect = False,
            .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*",
            .Title = "Seleccionar Archivo"
        }

        If Buscar.ShowDialog = DialogResult.OK Then
            peLogo.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peLogo.Image = Nothing
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        glueClientes.EditValue = -1
        glueClasificacion.EditValue = -1
        tEmpresa.Text = String.Empty
        tRUC.Text = String.Empty
        teCedula.Text = String.Empty
        teRazonSocial.Text = String.Empty
        teDireccion.Text = String.Empty
        tGerenteGeneral.Text = String.Empty
        teAutorizacionDGI.Text = String.Empty
        tTelefono.Text = String.Empty
        seNivelAF.EditValue = 0
        peLogo.Image = Nothing
        ceUtilizaCC.Checked = False
        ceServicios.Checked = False
        teAltoLogo.EditValue = 0.0000
        teAnchoLogo.EditValue = 0.0000
        ceRegistraVehiculos.Checked = False
        teChequeNombre.EditValue = String.Empty
    End Sub

    Private Sub CargarObjeto()
        objeEmpresas.IdCliente = glueClientes.EditValue
        objeEmpresas.IdClasificacion = glueClasificacion.EditValue
        objeEmpresas.IdEmpresa = Val(tEmpresa.Text)
        objeEmpresas.RUC = tRUC.Text
        objeEmpresas.Cedula = teCedula.Text
        objeEmpresas.RazonSocial = teRazonSocial.Text
        objeEmpresas.Direccion = teDireccion.Text
        objeEmpresas.Telefono = tTelefono.Text
        objeEmpresas.GerenteGeneral = tGerenteGeneral.Text
        objeEmpresas.FactorIR = 0 'Val(tIR.Text)
        Dim Data() As Byte
        If Not peLogo.Image Is Nothing Then
            Dim ms As New MemoryStream
            peLogo.Image.Save(ms, Imaging.ImageFormat.Jpeg)
            Data = ms.ToArray
            objeEmpresas.AltoLogo = Val(teAltoLogo.EditValue)
            objeEmpresas.AnchoLogo = Val(teAnchoLogo.EditValue)
        Else
            Data = Nothing
            objeEmpresas.AltoLogo = 0.0000
            objeEmpresas.AnchoLogo = 0.0000
        End If
        objeEmpresas.Logo = IIf(Data Is Nothing, Nothing, Data)
        objeEmpresas.AutorizacionDGI = teAutorizacionDGI.Text
        objeEmpresas.NivelAF = seNivelAF.EditValue
        objeEmpresas.UtilizaCC = ceUtilizaCC.Checked
        objeEmpresas.Servicios = ceServicios.Checked
        objeEmpresas.RegistraVehiculos = ceRegistraVehiculos.Checked
        objeEmpresas.Uc = Usuario
        objeEmpresas.Um = Usuario
        objeEmpresas.CostoAdministrativo = Val(seCA.EditValue)
        objeEmpresas.MargenUtilidad = Val(seMU.EditValue)
        objeEmpresas.NombreCheque = teChequeNombre.EditValue
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvRegistros.GetFocusedRowCellValue("id_empresa")
        tRUC.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("ruc")), "", gvRegistros.GetFocusedRowCellValue("ruc"))
        teCedula.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("cedula")), "", gvRegistros.GetFocusedRowCellValue("cedula"))
        teRazonSocial.Text = gvRegistros.GetFocusedRowCellValue("razon_social")
        teDireccion.Text = gvRegistros.GetFocusedRowCellValue("direccion")
        tTelefono.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("telefono")), "", gvRegistros.GetFocusedRowCellValue("telefono"))
        tGerenteGeneral.Text = gvRegistros.GetFocusedRowCellValue("gerente_general")
        glueClientes.EditValue = gvRegistros.GetFocusedRowCellValue("id_cliente")
        glueClasificacion.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdclasificacionEmpresa")), -1, gvRegistros.GetFocusedRowCellValue("IdclasificacionEmpresa"))
        IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Autorizacion DGI")), "", gvRegistros.GetFocusedRowCellValue("Autorizacion DGI"))
        IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Nivel Contabilizacion AF")), 0, gvRegistros.GetFocusedRowCellValue("Nivel Contabilizacion AF"))
        ceUtilizaCC.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Utiliza Centro Costo")), False, gvRegistros.GetFocusedRowCellValue("Utiliza Centro Costo"))
        ceServicios.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Servicios")), False, gvRegistros.GetFocusedRowCellValue("Servicios"))
        ceRegistraVehiculos.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Registra Vehiculos")), False, gvRegistros.GetFocusedRowCellValue("Registra Vehiculos"))
        If IsDBNull(gvRegistros.GetFocusedRowCellValue("logo")) Then
            peLogo.Image = Nothing
            teAltoLogo.EditValue = 0
            teAnchoLogo.EditValue = 0
        Else
            Dim Img() As Byte = Nothing
            Img = CType(gvRegistros.GetFocusedRowCellValue("logo"), Byte())
            teAltoLogo.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("alto_logo")), 0.0000, gvRegistros.GetFocusedRowCellValue("alto_logo"))
            teAnchoLogo.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("ancho_logo")), 0.0000, gvRegistros.GetFocusedRowCellValue("ancho_logo"))
            Try
                Dim ms As New MemoryStream(Img)
                peLogo.Properties.SizeMode = PictureSizeMode.Stretch
                peLogo.Image = Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
        seCA.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Porcentaje Costo Administrativo")), False, gvRegistros.GetFocusedRowCellValue("Porcentaje Costo Administrativo"))
        seMU.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Margen Utilidad")), False, gvRegistros.GetFocusedRowCellValue("Margen Utilidad"))
        teChequeNombre.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Nombre Cheque")), False, gvRegistros.GetFocusedRowCellValue("Nombre Cheque"))
        tRUC.Focus()
    End Sub

    Private Sub xfmseEmpresas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Limpiar()
            CargarDatos()
            CargarAuxiliares()
            cargarClasificacion()
            Habilitar(True)

            With Me.glueClasificacion.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueClientes.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRUC.Text = vbNullString And teCedula.Text = vbNullString Then
            Validar = False
            MsgBox("Debe especificar un documento para identificar la legalidad de la Empresa, ya sea el No. RUC o el No. de Cédula", vbOKOnly, "Advertencia")
            tRUC.Select()
        ElseIf teRazonSocial.Text = vbNullString Then
            Validar = False
            MsgBox("La Razón Social no puede ser un campo vacío, por favor ingrese un valor adecuado", vbOKOnly, "Advertencia")
            teRazonSocial.Select()
        ElseIf teDireccion.Text = vbNullString Then
            Validar = False
            MsgBox("La ubicación geográfica de la empresa es de carácter obligatorio ingresarla", vbOKOnly, "Advertencia")
            teDireccion.Select()
        ElseIf tGerenteGeneral.Text = vbNullString Then
            Validar = False
            MsgBox("Debe especificar el nombre del Gerente General", vbOKOnly, "Advertencia")
            tGerenteGeneral.Select()
        ElseIf glueClientes.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Cliente al cual asociar la Empresa para continuar", vbOKOnly, "Advertencia")
            glueClasificacion.Select()
        ElseIf glueClasificacion.EditValue <= 0 Then
            Validar = False
            MsgBox("Debe seleccionar la Clasificación de la empresa para poder continuar", vbOKOnly, "Advertencia")
            glueClasificacion.Select()
        End If
    End Function

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas("Select * From mseClientes", "Clientes")

        gluevClientes.Columns.Clear()
        gluevClientes.OptionsView.ColumnAutoWidth = False
        glueClientes.Properties.DataSource = ds.Tables(0)

        glueClientes.Properties.ValueMember = "id_cliente"
        glueClientes.Properties.DisplayMember = "razon_social"
        glueClientes.Properties.PopupFormSize = New Size(400, 200)
        glueClientes.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub cargarClasificacion()
        Dim ds As New DataSet

        ds = objnFG.Consultas("Select   IdclasificacionEmpresa,
	                                    Nombre
                               From clasificacionEmpresa
                               Where Activo = 1", "clasificacion")

        gluevClasificacion.Columns.Clear()
        gluevClasificacion.OptionsView.ColumnAutoWidth = False
        glueClasificacion.Properties.DataSource = ds.Tables(0)
        glueClasificacion.Properties.ValueMember = "IdclasificacionEmpresa"
        glueClasificacion.Properties.DisplayMember = "Nombre"
        glueClasificacion.Properties.PopupFormSize = New Size(400, 200)
        glueClasificacion.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        glueClasificacion.Properties.PopulateViewColumns()
        'glueClasificacion.Properties.View.Columns("IdClasificacionEmpresa").Visible = False
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                    cargarClasificacion()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tRUC.Focus()
                    CargarAuxiliares()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnEmpresas.ac_Empresas(objeEmpresas)
                            MsgBox("Operación Realizada con Exito", MsgBoxStyle.OkOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrEmpresas With {
                        .DataSource = Nothing
                    }
                    Informe.DataSource = objnEmpresas.ImprimirEmpresas

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueClasificacion_MouseWheel(sender As Object, e As MouseEventArgs) Handles glueClasificacion.MouseWheel
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueClientes_Popup(sender As Object, e As EventArgs) Handles glueClientes.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
