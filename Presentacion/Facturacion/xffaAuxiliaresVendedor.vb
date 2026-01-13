Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaAuxiliaresVendedor
    Dim objnFG As New nFuncionesGenerales
    Dim objnVen As New nfa_AuxiliaresVendedor
    Dim objeVen As New efa_AuxiliaresVendedor

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.id_empresa, 
                                                    Q1.IdAuxiliar,
                                                    Q1.IdVendedor,
                                                    Q1.[Cedula], 
                                                    Q1.[Nombre Completo], 
                                                    Q1.[Cuenta Contable], 
                                                    Q1.IdPuntoVenta, 
                                                    Q3.Ubicacion, 
                                                    Q1.Correo, 
                                                    Q1.Direccion, 
                                                    Q1.Telefono, 
                                                    Q1.Celular,
                                                    Q1.[Vendedor por Defecto],
                                                    Q1.TipoVendedor,
                                                    Q1.IdZonaGeografica,
                                                    Q4.ZonaGeografica,
                                                    Coalesce(Q1.Login,'') As Login,
                                                    Q1.ComisionGeneral,
                                                    Q1.ComisionxRecuperacion,
                                                    Q1.Activo,  
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm
                                            FROM faAuxiliaresVendedor As Q1
                                            INNER JOIN faVendedores AS Q2 ON Q1.id_empresa = Q2.id_empresa AND Q1.IdVendedor = Q2.IdVendedor
                                            Left Outer Join faPuntoVenta AS Q3 ON Q3.IdPuntoVenta = Q2.IdPuntoVenta AND Q3.id_empresa = Q2.id_empresa
                                            LEFT JOIN faZonaGeografica AS Q4 ON Q4.IdZonaGeografica =  Q2.IdZonaGeografica AND Q4.id_empresa =  Q2.id_empresa
                                            Where Q1.id_empresa = {0}", IdEmpresa), "AuxiliarVendedor")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tIdAuxiliar.Text = String.Empty
        tRUC.Text = String.Empty
        tRazonSocial.Text = String.Empty
        tCorreo.Text = String.Empty
        tDireccion.Text = String.Empty
        tTelefono.Text = String.Empty
        tCelular.Text = String.Empty
        chkComisionista.Checked = False
        chkdistribuidor.Checked = False
        chkfreelance.Checked = False
        glueCC.EditValue = -1
        gluePV.EditValue = -1
        glueUsuarios.EditValue = "-1"
        glueZonaGeografica.EditValue = -1
        glueVendedor.EditValue = -1
        ceVPD.Checked = False
        chkActivo.Checked = False
        chkComisionGeneral.Checked = False
        chkComisionxRecuperacion.Checked = False
    End Sub

    Private Sub xffaAuxiliaresVendedor_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.gluePV.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueZonaGeografica.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueVendedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueUsuarios.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeVen.IdEmpresa = IdEmpresa
        objeVen.IdAuxiliar = IIf(tIdAuxiliar.Text = String.Empty, 0, tIdAuxiliar.Text)
        objeVen.IdVendedor = glueVendedor.EditValue
        objeVen.Cedula = tRUC.Text
        objeVen.NombreCompleto = tRazonSocial.Text
        objeVen.Correo = tCorreo.Text
        objeVen.Direccion = tDireccion.Text
        objeVen.Telefono = tTelefono.Text
        objeVen.Celular = tCelular.Text
        objeVen.CxP = glueCC.EditValue
        objeVen.IdPuntoVenta = gluePV.EditValue
        objeVen.VendedorporDefecto = ceVPD.Checked
        objeVen.ComisionGeneral = chkComisionGeneral.Checked
        objeVen.ComisionxRecuperacion = chkComisionxRecuperacion.Checked
        objeVen.Activo = chkActivo.Checked
        If chknoasignado.Checked = True Then
            objeVen.TipoVendedor = "No Asignado"
            chkdistribuidor.Enabled = False
            chkfreelance.Enabled = False
            chkComisionista.Enabled = False
        End If
        If chkComisionista.Checked = True Then
            objeVen.TipoVendedor = "Comisionista"
            chkdistribuidor.Checked = False
            chkfreelance.Checked = False
            chknoasignado.Checked = False
            chknoasignado.Checked = False
        ElseIf chkdistribuidor.Checked = True Then
            objeVen.TipoVendedor = "Distribuidor"
            chkComisionista.Checked = False
            chkfreelance.Checked = False
            chknoasignado.Checked = False
            chknoasignado.Checked = False
        ElseIf chkfreelance.Checked = True Then
            objeVen.TipoVendedor = "Freelance"
            chkComisionista.Checked = False
            chkdistribuidor.Checked = False
            chknoasignado.Checked = False
            chknoasignado.Checked = False
        End If
        objeVen.IdZonaGeografica = glueZonaGeografica.EditValue
        objeVen.Login = glueUsuarios.EditValue
        objeVen.Uc = Usuario
        objeVen.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRUC.Text = vbNullString Then
            Validar = False
            MsgBox("El Numero de Cédula del Vendedor es de carácter obligatorio ingresarlo", vbOKOnly, "Advertencia")
            tRUC.Focus()
        ElseIf tRazonSocial.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre de la Razon Social del Proveedor", vbOKOnly, "Advertencia")
            tRazonSocial.Focus()
        ElseIf gluePV.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir el Punto de Venta Asociado al Vendedor para poder continuar", vbOKOnly, "Advertencia")
            gluePV.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tIdAuxiliar.Text = gvDatos.GetFocusedRowCellValue("IdAuxiliar")
        glueVendedor.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdVendedor")), -1, gvDatos.GetFocusedRowCellValue("IdVendedor"))
        tRUC.Text = gvDatos.GetFocusedRowCellValue("Cedula")
        tRazonSocial.Text = gvDatos.GetFocusedRowCellValue("Nombre Completo")
        tCorreo.Text = gvDatos.GetFocusedRowCellValue("Correo")
        tDireccion.Text = gvDatos.GetFocusedRowCellValue("Direccion")
        tTelefono.Text = gvDatos.GetFocusedRowCellValue("Telefono")
        tCelular.Text = gvDatos.GetFocusedRowCellValue("Celular")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        gluePV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdPuntoVenta")), -1, gvDatos.GetFocusedRowCellValue("IdPuntoVenta"))
        ceVPD.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Vendedor por Defecto")), False, gvDatos.GetFocusedRowCellValue("Vendedor por Defecto"))
        glueZonaGeografica.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdZonaGeografica")), -1, gvDatos.GetFocusedRowCellValue("IdZonaGeografica"))
        glueUsuarios.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Login")), -1, gvDatos.GetFocusedRowCellValue("Login"))
        chkComisionGeneral.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("ComisionGeneral")), False, gvDatos.GetFocusedRowCellValue("ComisionGeneral"))
        chkComisionxRecuperacion.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("ComisionxRecuperacion")), False, gvDatos.GetFocusedRowCellValue("ComisionxRecuperacion"))
        chkActivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activo")), False, gvDatos.GetFocusedRowCellValue("Activo"))
        If chknoasignado.Checked = True Then
            chkdistribuidor.Enabled = True
            chkfreelance.Enabled = True
            chkComisionista.Enabled = True
        ElseIf chkComisionista.Checked = True Then
            chkdistribuidor.Checked = False
            chkfreelance.Checked = False
            chknoasignado.Enabled = False
        ElseIf chkdistribuidor.Checked = True Then
            chkComisionista.Checked = False
            chkfreelance.Checked = False
            chknoasignado.Checked = False
        ElseIf chkfreelance.Checked = True Then
            chkComisionista.Checked = False
            chkdistribuidor.Checked = False
            chknoasignado.Checked = False
        End If
        If gvDatos.GetFocusedRowCellValue("TipoVendedor") = "No Asignado" Then
            chknoasignado.Checked = True
            chkdistribuidor.Checked = False
            chkfreelance.Checked = False
            chkComisionista.Checked = False
        ElseIf gvDatos.GetFocusedRowCellValue("TipoVendedor") = "Comisionista" Then
            chkComisionista.Checked = True
            chkdistribuidor.Checked = False
            chkfreelance.Checked = False
            chknoasignado.Checked = False
        ElseIf gvDatos.GetFocusedRowCellValue("TipoVendedor") = "Distribuidor" Then
            chkdistribuidor.Checked = True
            chknoasignado.Checked = False
            chkComisionista.Checked = False
            chkfreelance.Checked = False
        ElseIf gvDatos.GetFocusedRowCellValue("TipoVendedor") = "Freelance" Then
            chkfreelance.Checked = True
            chkdistribuidor.Checked = False
            chknoasignado.Checked = False
            chkComisionista.Checked = False
        End If
        tRUC.Focus()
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

        ds = objnFG.Consultas(String.Format("Select IdPuntoVenta,Responsable,Ubicacion,[Serie Factura],[Ultima Factura],uc,um,fc,fm From faPuntoVenta Where Activo = 1 And id_empresa = {0}", IdEmpresa), "PV")
        gluevPV.Columns.Clear()
        gluePV.Properties.DataSource = ds.Tables(0)
        gluePV.Properties.ValueMember = "IdPuntoVenta"
        gluePV.Properties.DisplayMember = "Responsable"
        gluevPV.OptionsView.ColumnAutoWidth = False
        gluevPV.BestFitColumns()
        gluePV.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdZonaGeografica,ZonaGeografica,Descripcion,Activo,uc,um,fc,fm From faZonaGeografica Where Activo = 1 And id_empresa = {0}", IdEmpresa), "ZG")
        gluevZonaGeografica.Columns.Clear()
        glueZonaGeografica.Properties.DataSource = ds.Tables(0)
        glueZonaGeografica.Properties.ValueMember = "IdZonaGeografica"
        glueZonaGeografica.Properties.DisplayMember = "ZonaGeografica"
        gluevZonaGeografica.OptionsView.ColumnAutoWidth = False
        gluevZonaGeografica.BestFitColumns()
        glueZonaGeografica.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdVendedor,[Nombre Completo],Cedula,ComisionGeneral,uc,um,fc,fm From faVendedores Where id_empresa = {0}", IdEmpresa), "Vendedor")
        gluevVendedor.Columns.Clear()
        glueVendedor.Properties.DataSource = ds.Tables(0)
        glueVendedor.Properties.ValueMember = "IdVendedor"
        glueVendedor.Properties.DisplayMember = "Nombre Completo"
        gluevVendedor.OptionsView.ColumnAutoWidth = False
        gluevVendedor.BestFitColumns()
        glueVendedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdUsuario,Login,NombreCompleto,Fecha,Activo,uc,um,fc,fm From mseUsuarios Where Activo = 1"), "ZG")
        gluevUsuarios.Columns.Clear()
        glueUsuarios.Properties.DataSource = ds.Tables(0)
        glueUsuarios.Properties.ValueMember = "Login"
        glueUsuarios.Properties.DisplayMember = "NombreCompleto"
        gluevUsuarios.OptionsView.ColumnAutoWidth = False
        gluevUsuarios.BestFitColumns()
        glueUsuarios.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                    chknoasignado.Checked = True
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnVen.spfaAuxiliarVendedor(objeVen)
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
                    chknoasignado.Checked = True
                Case "Regresar"
                    Close()
                    chknoasignado.Checked = True
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueZonaGeografica_Popup(sender As Object, e As EventArgs) Handles glueZonaGeografica.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gluePV_Popup(sender As Object, e As EventArgs) Handles gluePV.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueVendedor_Popup(sender As Object, e As EventArgs) Handles glueVendedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub chknoasignado_CheckedChanged(sender As Object, e As EventArgs) Handles chknoasignado.CheckedChanged
        If chknoasignado.Checked = True Then
            chkComisionista.Checked = False
            chkdistribuidor.Checked = False
            chkfreelance.Checked = False
        End If
    End Sub

    Private Sub chkdistribuidor_CheckedChanged(sender As Object, e As EventArgs) Handles chkdistribuidor.CheckedChanged
        If chkdistribuidor.Checked = True Then
            chkComisionista.Checked = False
            chknoasignado.Checked = False
            chkfreelance.Checked = False
        End If
    End Sub

    Private Sub chkfreelance_CheckedChanged(sender As Object, e As EventArgs) Handles chkfreelance.CheckedChanged
        If chkfreelance.Checked = True Then
            chkComisionista.Checked = False
            chknoasignado.Checked = False
            chkdistribuidor.Checked = False
        End If
    End Sub

    Private Sub chkComisionista_CheckedChanged(sender As Object, e As EventArgs) Handles chkComisionista.CheckedChanged
        If chkComisionista.Checked = True Then
            chkfreelance.Checked = False
            chknoasignado.Checked = False
            chkdistribuidor.Checked = False
        End If
    End Sub

    Private Sub glueUsuarios_Popup(sender As Object, e As EventArgs) Handles glueUsuarios.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
