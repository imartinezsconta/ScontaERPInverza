Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfCatalogoProveedores
    Dim objnFG As New nFuncionesGenerales
    Dim objnProveedores As New nProveedores
    Dim objeProveedores As New eProveedores
    Dim Opcion As String

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdProveedor As NoProveedor, 
                                                    RUC as NoRUC, 
                                                    [Razon Social], 
                                                    [Gran Contribuyente], 
                                                    [Pago Retenciones], 
                                                    Contacto As [Beneficiario Cheque], 
                                                    Correo, 
                                                    Direccion, 
                                                    Telefono, 
                                                    Celular, 
                                                    [Dias Credito], 
                                                    uc, 
                                                    um, 
                                                    fc, 
                                                    fm 
                                            From ciProveedores Where id_empresa = {0}", IdEmpresa), "Proveedores")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()

        'ds = Nothing
        'ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where Id_Empresa = '{0}' Order By Cuenta", IdEmpresa), "CatalogoContable")
        'gluevCC.Columns.Clear()
        'glueCC.Properties.DataSource = ds.Tables(0)
        'glueCC.Properties.ValueMember = "Cuenta"
        'glueCC.Properties.DisplayMember = "Descripcion"
        'gluevCC.OptionsView.ColumnAutoWidth = False
        'gluevCC.BestFitColumns()
        'glueCC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = "0"
        tRUC.Text = String.Empty
        tRazonSocial.Text = String.Empty
        teBeneficiario.Text = String.Empty
        tCorreo.Text = String.Empty
        tDireccion.Text = String.Empty
        tTelefono.Text = String.Empty
        tCelular.Text = String.Empty
        cbePagoRet.SelectedText = ""
        tDiasCredito.Text = String.Empty
        ceGC.Checked = False
        Opcion = String.Empty
    End Sub

    Private Sub xfCatalogoProveedores_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub CargarObjeto()
        objeProveedores.IdEmpresa = IdEmpresa
        objeProveedores.IdProveedor = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeProveedores.RUC = tRUC.Text
        objeProveedores.RazonSocial = tRazonSocial.Text
        objeProveedores.GranContribuyente = ceGC.Checked
        objeProveedores.PagoRetenciones = cbePagoRet.Text
        objeProveedores.Contacto = teBeneficiario.Text
        objeProveedores.Correo = tCorreo.Text
        objeProveedores.Direccion = tDireccion.Text
        objeProveedores.Telefono = tTelefono.Text
        objeProveedores.Celular = tCelular.Text
        objeProveedores.CCCredito = "" 'glueCC.EditValue.ToString
        objeProveedores.DiasCredito = tDiasCredito.EditValue
        objeProveedores.Uc = Usuario
        objeProveedores.Um = Usuario
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("NoProveedor")
        tRUC.Text = gvDatos.GetFocusedRowCellValue("NoRUC")
        tRazonSocial.Text = gvDatos.GetFocusedRowCellValue("Razon Social")
        teBeneficiario.Text = gvDatos.GetFocusedRowCellValue("Beneficiario Cheque")
        tCorreo.Text = gvDatos.GetFocusedRowCellValue("Correo")
        tDireccion.Text = gvDatos.GetFocusedRowCellValue("Direccion")
        tTelefono.Text = gvDatos.GetFocusedRowCellValue("Telefono")
        tCelular.Text = gvDatos.GetFocusedRowCellValue("Celular")
        'glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        tDiasCredito.EditValue = gvDatos.GetFocusedRowCellValue("Dias Credito")
        ceGC.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Gran Contribuyente")), False, gvDatos.GetFocusedRowCellValue("Gran Contribuyente"))
        cbePagoRet.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Pago Retenciones")), "", gvDatos.GetFocusedRowCellValue("Pago Retenciones"))
        Opcion = "Actualizar"
        tRUC.Focus()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRUC.Text = vbNullString Then
            Validar = False
            MsgBox("El Número RUC del Proveedor es de carácter obligatorio ingresarlo", vbOKOnly, "Advertencia")
            tRUC.Focus()
        ElseIf tRazonSocial.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre de la Razón Social del Proveedor", vbOKOnly, "Advertencia")
            tRazonSocial.Focus()
        ElseIf teBeneficiario.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el Nombre Completo que figurará en los Cheques", vbOKOnly, "Advertencia")
            teBeneficiario.Focus()
        ElseIf tDiasCredito.EditValue < 0 Then
            Validar = False
            MsgBox("Debe registrar los dias de crédito otorgados", vbOKOnly, "Advertencia")
            tDiasCredito.Focus()
        ElseIf cbePagoRet.Text = vbNullString Or cbePagoRet.Text = "" Then
            Validar = False
            MsgBox("Debe seleccionar la Forma en la que se aplicarán las Retenciones", vbOKOnly, "Advertencia")
            cbePagoRet.Focus()
        ElseIf tDireccion.EditValue = vbNullString Or tDireccion.EditValue = "" Then
            Validar = False
            MsgBox("Debe ingresar la dirección para este proveedor", vbOKOnly, "Advertencia")
            tDireccion.Select()
        ElseIf tTelefono.EditValue = vbNullString Or tTelefono.EditValue = "" Then
            Validar = False
            MsgBox("Debe ingresar el número de teléfono (22002200 - ejemplo) para continuar", vbOKOnly, "Advertencia")
            tTelefono.Select()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Dim xfTP As New xfProveedoresClasificacion

            Select Case tag
                Case "Actualizar Catalogos"
                    CargarDatos()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tRUC.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                    Opcion = "Crear"
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnProveedores.acProveedores(objeProveedores)
                            tID.Text = objeProveedores.IdProveedor
                            CargarDatos()
                            MsgBox("El Registro se guardó correctamente, ahora deberá agregar su Clasificación para continuar", vbOKOnly, "Felicidades")
                            'xfTP.lblTitulo.Text = tID.Text.ToString & " - " & tRazonSocial.Text.ToString
                            xfTP.teIdProveedor.EditValue = tID.EditValue.ToString 'gvDatos.GetFocusedRowCellValue("NoProveedor").ToString
                            xfTP.teRazonSocial.EditValue = tRazonSocial.EditValue.ToString 'gvDatos.GetFocusedRowCellValue("Razon Social")
                            xfTP.IdProveedor = tID.Text
                            xfTP.ShowDialog()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            Opcion = String.Empty
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            objnFG.EjecutarComando(String.Format("DELETE FROM ciProveedores WHERE id_empresa = {0} AND IdProveedor = {1} AND IdProveedor NOT IN 
                                                                (SELECT IdProveedor FROM ciProveedoresClasificacion WHERE id_empresa = {0})", IdEmpresa, gvDatos.GetFocusedRowCellValue("NoProveedor")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            Opcion = String.Empty
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    Opcion = String.Empty
                Case "TipoProveedor"
                    'xfTP.lblTitulo.Text = gvDatos.GetFocusedRowCellValue("NoProveedor").ToString & " - " & gvDatos.GetFocusedRowCellValue("Razon Social")
                    xfTP.teIdProveedor.EditValue = gvDatos.GetFocusedRowCellValue("NoProveedor").ToString
                    xfTP.teRazonSocial.EditValue = gvDatos.GetFocusedRowCellValue("Razon Social")
                    xfTP.IdProveedor = gvDatos.GetFocusedRowCellValue("NoProveedor")
                    xfTP.ShowDialog()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tRUC_Leave(sender As Object, e As EventArgs) Handles tRUC.Leave
        Dim ds As New DataSet

        If Opcion = "Crear" Then
            ds = objnFG.Consultas(String.Format("Select convert(varchar,pnom) + ' ' + convert(varchar,snom) + ' ' + convert(varchar,papell) + ' ' + convert(varchar,sapell)
                                             From msePadronElectoral Where convert(varchar,ci) = '{0}'", tRUC.EditValue), "Cedula")
            If ds.Tables(0).Rows.Count > 0 Then
                tRazonSocial.EditValue = ds.Tables(0).Rows(0).Item(0)
            Else
                tRazonSocial.EditValue = String.Empty
            End If
        End If
    End Sub
End Class
