Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports System.IO

Partial Public Class xffaClientes
    Dim objnFG As New nFuncionesGenerales
    Dim objnCxR As New nfaClientes
    Dim objeCxR As New efaClientes

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                    Q1.[RUC-Cedula], 
                                                    Q1.[Razon Social],
                                                    Q1.IdDepartamento, 
                                                    Q1.IdLimiteCredito,
                                                    Q3.Descripcion As Departamento,
                                                    Q1.IdMunicipio, 
                                                    Q4.Descripcion As Municipio,
                                                    Q1.[Cuenta Contable], 
                                                    Q1.IdDescuento, 
                                                    Q2.Descripcion, 
                                                    Q1.Contacto, 
                                                    Q1.Correo, 
                                                    Q1.Direccion,
                                                    Q1.Telefono, 
                                                    Q1.Celular, 
                                                    Q1.[Dias Credito],
                                                    Coalesce(Q1.IdLimiteCredito,0) As IdLimiteCredito,
                                                    Coalesce(Q5.Descripcion,'') AS [Limite de Credito],  
                                                    Coalesce(Q1.IdZonaGeografica,0) As IdZonaGeografica,
                                                    Coalesce(Q6.Descripcion,'') As [Zona Geografica],
                                                    Coalesce(Q1.Activo,'0') As Activo,
                                                    Coalesce(Q1.IdVendedor,0) As IdVendedor,
                                                    Q7.[Nombre Completo] As Vendedor,
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm
                                            From faClientes As Q1
                                            Left Join faVendedores As Q7 ON
                                                Q7.id_empresa = Q1.id_empresa And 
                                                Q7.IdVendedor = Q1.IdVendedor
                                            Left Join faDescuentos As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.IdDescuento = Q2.IdDescuento
                                            Inner Join mseMunicipio As Q3 On 
                                                Q1.IdDepartamento = Q3.IdDepartamento And 
                                                Q1.IdMunicipio = Q3.IdMunicipio
                                            Inner Join mseDepartamento As Q4 ON 
                                                Q3.IdDepartamento = Q4.IdDepartamento
                                            Left Outer Join faLimitedeCredito As Q5 ON 
                                                Q1.id_empresa = Q5.id_empresa AND 
                                                Q1.IdLimiteCredito = Q5.IdLimiteCredito    
                                            Left Outer Join faZonaGeografica As Q6 On
                                                Q1.id_empresa = Q6.id_empresa AND
                                                Q1.IdZonaGeografica = Q6.IdZonaGeografica
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("IdLimiteCredito").Visible = False
        gvDatos.Columns.Item("IdDepartamento").Visible = False
        gvDatos.Columns.Item("IdMunicipio").Visible = False
        gvDatos.Columns.Item("IdDescuento").Visible = False
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
        wuiBotones.Buttons(7).Properties.Enabled = opc
        wuiBotones.Buttons(8).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tRUC.Text = String.Empty
        tRazonSocial.Text = String.Empty
        tContacto.Text = String.Empty
        tCorreo.Text = String.Empty
        tDireccion.Text = String.Empty
        tTelefono.Text = String.Empty
        tCelular.Text = String.Empty
        glueLimitedeCredito.EditValue = -1
        glueCC.EditValue = -1
        glueMunicipios.EditValue = -1
        glueZonaGeografica.EditValue = -1
        tDiasCredito.EditValue = 0
        glueDescuento.EditValue = -1
        ceActivo.Checked = False
        glueVendedores.EditValue = -1
    End Sub

    Private Sub xffaClientes_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueDescuento.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueLimitedeCredito.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueMunicipios.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueZonaGeografica.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueVendedores.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeCxR.IdEmpresa = IdEmpresa
        objeCxR.IdCliente = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeCxR.RUCCedula = tRUC.Text
        objeCxR.RazonSocial = tRazonSocial.Text
        objeCxR.IdDescuento = IIf(glueDescuento.EditValue = -1, 0, glueDescuento.EditValue)
        objeCxR.IdLimiteCredito = IIf(glueLimitedeCredito.EditValue = -1, 0, glueLimitedeCredito.EditValue)
        objeCxR.Contacto = tContacto.Text
        objeCxR.Correo = tCorreo.Text
        objeCxR.Direccion = tDireccion.Text
        objeCxR.Telefono = tTelefono.Text
        objeCxR.Celular = tCelular.Text
        objeCxR.CuentaContable = glueCC.EditValue
        objeCxR.IdDepartamento = glueMunicipios.GetSelectedDataRow("IdDepartamento")
        objeCxR.IdMunicipio = glueMunicipios.EditValue
        objeCxR.DiasCredito = tDiasCredito.EditValue
        objeCxR.IdClienteOrigen = String.Empty
        objeCxR.IdNivelAcademico = 0
        objeCxR.IdGrado = 0
        objeCxR.IdZonaGeografica = IIf(glueZonaGeografica.EditValue = -1, 0, glueZonaGeografica.EditValue)
        objeCxR.Activo = ceActivo.Checked
        objeCxR.IdVendedor = glueVendedores.EditValue

        objeCxR.Uc = Usuario
        objeCxR.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRUC.Text = vbNullString Then
            Validar = False
            MsgBox("El Numero RUC o de Cédula del Cliente es de carácter obligatorio ingresarlo", vbOKOnly, "Advertencia")
            tRUC.Select()
        ElseIf tRazonSocial.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre de la Razon Social del Proveedor", vbOKOnly, "Advertencia")
            tRazonSocial.Select()
        ElseIf tContacto.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar un Contacto", vbOKOnly, "Advertencia")
            tContacto.Select()
        ElseIf glueMunicipios.EditValue <= 0 Then
            Validar = False
            MsgBox("Debe seleccionar la Región (Departamento - Municipio) para continuar", vbOKOnly, "Advertencia")
            glueMunicipios.Select()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Cliente para continuar", vbOKOnly, "Advertencia")
            glueCC.Select()
        ElseIf tDireccion.Text = vbNullString Or tDireccion.Text = "" Then
            Validar = False
            MsgBox("Debe ingresar la dirección del cliente para continuar", vbOKOnly, "Advertencia")
            tDireccion.Select()
        ElseIf tTelefono.EditValue = vbNullString Or tTelefono.EditValue = "" Then
            Validar = False
            MsgBox("Debe digitar el número de teléfono (22002500 - ejemplo) para poder continuar", vbOKOnly, "Advertencia")
            tTelefono.Select()
        ElseIf glueVendedores.EditValue <= 0 Then
            Validar = False
            MsgBox("Debe seleccionar el Vendedor asignado para continuar", vbOKOnly, "Advertencia")
            glueVendedores.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdCliente")
        tRUC.Text = gvDatos.GetFocusedRowCellValue("RUC-Cedula")
        tRazonSocial.Text = gvDatos.GetFocusedRowCellValue("Razon Social")
        glueDescuento.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdDescuento")), 0, gvDatos.GetFocusedRowCellValue("IdDescuento"))
        glueLimitedeCredito.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdLimiteCredito")), -1, gvDatos.GetFocusedRowCellValue("IdLimiteCredito"))
        tContacto.Text = gvDatos.GetFocusedRowCellValue("Contacto")
        tCorreo.Text = gvDatos.GetFocusedRowCellValue("Correo")
        tDireccion.Text = gvDatos.GetFocusedRowCellValue("Direccion")
        tTelefono.Text = gvDatos.GetFocusedRowCellValue("Telefono")
        tCelular.Text = gvDatos.GetFocusedRowCellValue("Celular")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        glueMunicipios.EditValue = gvDatos.GetFocusedRowCellValue("IdMunicipio")
        tDiasCredito.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Dias Credito")), 0, gvDatos.GetFocusedRowCellValue("Dias Credito"))
        glueZonaGeografica.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdZonaGeografica")), -1, gvDatos.GetFocusedRowCellValue("IdZonaGeografica"))
        ceActivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activo")), False, gvDatos.GetFocusedRowCellValue("Activo"))
        glueVendedores.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdVendedor")), -1, gvDatos.GetFocusedRowCellValue("IdVendedor"))
        tContacto.Select()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Transaccional,Naturaleza From cCatalogoContable Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdDescuento,
                                                    Descripcion,
                                                    Porcentaje,
                                                    Activo 
                                            From faDescuentos 
                                            Where id_empresa = {0} And Activo = 1", IdEmpresa), "Descuentos")
        gluevDescuento.Columns.Clear()
        glueDescuento.Properties.DataSource = ds.Tables(0)
        glueDescuento.Properties.ValueMember = "IdDescuento"
        glueDescuento.Properties.DisplayMember = "Descripcion"
        gluevDescuento.OptionsView.ColumnAutoWidth = False
        gluevDescuento.BestFitColumns()
        glueDescuento.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Q1.IdDepartamento,
                                                    Q2.Descripcion As Departamento,
                                                    Q1.IdMunicipio,
                                                    Q1.Descripcion As Municipio 
                                            From mseMunicipio As Q1
                                            Inner Join mseDepartamento As Q2 On 
                                                Q1.IdDepartamento = Q2.IdDepartamento;"), "Municipio")
        gluevMunicipios.Columns.Clear()
        glueMunicipios.Properties.DataSource = ds.Tables(0)
        glueMunicipios.Properties.ValueMember = "IdMunicipio"
        glueMunicipios.Properties.DisplayMember = "Municipio"
        gluevMunicipios.OptionsView.ColumnAutoWidth = False
        gluevMunicipios.BestFitColumns()
        glueMunicipios.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("SELECT IdLimiteCredito,
                                                    FechaRegistro,
                                                    Descripcion,
                                                    [Dias Credito],
                                                    TC,
                                                    [Monto Limite C$], 
                                                    [Monto Limite U$],
                                                    Activo
                                             FROM   faLimitedeCredito Where id_empresa = {0}", IdEmpresa), "LimitedeCredito")
        gluevLimitedeCredito.Columns.Clear()
        glueLimitedeCredito.Properties.DataSource = ds.Tables(0)
        glueLimitedeCredito.Properties.ValueMember = "IdLimiteCredito"
        glueLimitedeCredito.Properties.DisplayMember = "Descripcion"
        gluevLimitedeCredito.OptionsView.ColumnAutoWidth = False
        gluevLimitedeCredito.BestFitColumns()
        glueLimitedeCredito.Properties.BestFitMode = BestFitMode.BestFitResizePopup


        ds = objnFG.Consultas(String.Format("SELECT Q1.IdZonaGeografica,
                                                    Q1.ZonaGeografica,
                                                    Q1.Descripcion,
                                                    Q1.Activo,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                             FROM   faZonaGeografica AS Q1 
                                             WHERE Q1.id_empresa = {0}", IdEmpresa), "ZonaGeografica")
        gluevZonaGeografica.Columns.Clear()
        glueZonaGeografica.Properties.DataSource = ds.Tables(0)
        glueZonaGeografica.Properties.ValueMember = "IdZonaGeografica"
        glueZonaGeografica.Properties.DisplayMember = "ZonaGeografica"
        gluevZonaGeografica.OptionsView.ColumnAutoWidth = False
        gluevZonaGeografica.BestFitColumns()
        glueZonaGeografica.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From faVendedores Where id_empresa = {0} And Activo = 1;", IdEmpresa), "Vendedores")
        gluevVendedores.Columns.Clear()
        glueVendedores.Properties.DataSource = ds.Tables(0)
        glueVendedores.Properties.ValueMember = "IdVendedor"
        glueVendedores.Properties.DisplayMember = "Nombre Completo"
        gluevVendedores.OptionsView.ColumnAutoWidth = False
        gluevVendedores.BestFitColumns()
        glueVendedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tRUC.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnCxR.spClientesRentas(objeCxR)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            'Clientes = False
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
                Case "APS"
                    Dim ds As New DataSet

                    ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From ciCatalogoEP Where id_empresa = {0} And [Combo Dinamico] = 0", IdEmpresa), "ValidaPS")
                    If ds.Tables(0).Rows(0).Item(0) Is Nothing Then
                        MsgBox("No existe registro de ningún Producto o Servicio para asociar, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If ds.Tables(0).Rows(0).Item(0) = 0 Then
                            MsgBox("No existe registro de ningún Producto o Servicio para asociar, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            Dim fCPS As New xffaClientesPS

                            fCPS.tEmpresa.Text = IdEmpresa
                            fCPS.tRS.Text = RazonSocial
                            fCPS.tID.Text = gvDatos.GetFocusedRowCellValue("IdCliente")
                            fCPS.tNombreCombo.Text = gvDatos.GetFocusedRowCellValue("Razon Social")

                            fCPS.ShowDialog()
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    End If
                Case "Padron"
                    Dim fPadron As New xffaValidaPadron
                    fPadron.ShowDialog()
                Case "Soportes"
                    Dim frmSoporte As New xffaClienteSoportes
                    frmSoporte.tIdCliente.EditValue = gvDatos.GetFocusedRowCellValue("IdCliente")
                    frmSoporte.ShowDialog()
                Case "ClientesxVendedor"
                    Dim dl As New DataSet
                    Dim Informe As New xrClientesxVendedor

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT	fc.IdVendedor,
		                                                                        IIF(fc.IdVendedor = 0,'NO ASIGNADO',fv.[Nombre Completo]) AS Vendedor,
		                                                                        COALESCE(fzg.ZonaGeografica,'SZG') AS ZonaGeografica,
		                                                                        fc.IdCliente,
		                                                                        fc.[RUC-Cedula],
		                                                                        fc.[Razon Social],
		                                                                        fc.Estado,
		                                                                        fc.Direccion,
		                                                                        fc.Celular,
		                                                                        fc.[Dias Credito]
                                                                        FROM faClientes AS fc
                                                                        LEFT JOIN faVendedores AS fv ON 
	                                                                        fv.id_empresa = fc.id_empresa AND 
	                                                                        fv.IdVendedor = fc.IdVendedor
                                                                        LEFT JOIN faZonaGeografica AS fzg ON 
	                                                                        fzg.id_empresa = fv.id_empresa AND 
	                                                                        fzg.IdZonaGeografica = fv.IdZonaGeografica
                                                                        WHERE fc.id_empresa = {0} AND fc.Activo = 1;",
                                                                        IdEmpresa), "ReporteFactura")
                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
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
                        Informe.xrRazonSocial.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        Reporte.ShowDialog()
                    Else
                        MsgBox("No hay Clientes asignados a los vendedores, por favor verifique", vbOKOnly, "Información")
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDescuento_Popup(sender As Object, e As EventArgs) Handles glueDescuento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueMunicipios_Popup(sender As Object, e As EventArgs) Handles glueMunicipios.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tRUC_Leave(sender As Object, e As EventArgs) Handles tRUC.Leave
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select convert(varchar,pnom) + ' ' + convert(varchar,snom) + ' ' + convert(varchar,papell) + ' ' + convert(varchar,sapell)
                                             From msePadronElectoral Where convert(varchar,ci) = '{0}'", tRUC.EditValue), "Cedula")
        If ds.Tables(0).Rows.Count > 0 Then
            tRazonSocial.EditValue = ds.Tables(0).Rows(0).Item(0)
            tContacto.EditValue = ds.Tables(0).Rows(0).Item(0)
        Else
            IIf(tRazonSocial.EditValue = String.Empty, "", tRazonSocial.EditValue)
        End If
    End Sub

    Private Sub glueZonaGeografica_Popup(sender As Object, e As EventArgs) Handles glueZonaGeografica.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueVendedores_Popup(sender As Object, e As EventArgs) Handles glueVendedores.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
