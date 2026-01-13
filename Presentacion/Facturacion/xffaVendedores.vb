Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaVendedores
    Dim objnFG As New nFuncionesGenerales
    Dim objnVen As New nfaVendedores
    Dim objeVen As New efaVendedores

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdVendedor,
                                                    Q1.IdEmpleado,
                                                    Q1.[Cedula], 
                                                    Q1.[Nombre Completo], 
                                                    Q1.[Cuenta Contable], 
                                                    Q1.IdPuntoVenta, 
                                                    Q2.Ubicacion, 
                                                    Q1.Correo, 
                                                    Q1.Direccion, 
                                                    Q1.Telefono, 
                                                    Q1.Celular,
                                                    Q1.[Vendedor por Defecto],
                                                    Q1.TipoVendedor,
                                                    Q3.ZonaGeografica,
                                                    Coalesce(Q1.Login,'') As Login,
                                                    Q1.ComisionGeneral,  
                                                    Q1.ComisionxRecuperacion,
                                                    Q1.Activo,
                                                    Q1.Local,
                                                    COALESCE(Q1.IdBodega,0) As IdBodega,
                                                    COALESCE(Q4.Descripcion,'') As Bodega,
                                                    COALESCE(Q4.Responsable,'') As Responsable,
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm
                                            From faVendedores As Q1
                                            Left Outer Join faPuntoVenta As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.IdPuntoVenta = Q2.IdPuntoVenta 
                                            LEFT JOIN faZonaGeografica AS Q3 ON 
                                                Q3.IdZonaGeografica =  Q1.IdZonaGeografica AND 
                                                Q3.id_empresa =  Q1.id_empresa
                                            LEFT JOIN ciBodegas As Q4 ON
                                                Q4.id_empresa = Q1.id_empresa AND
                                                Q4.IdBodega = Q1.IdBodega
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Vendedores")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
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
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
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
        glueBodega.EditValue = -1
        glueUsuarios.EditValue = "-1"
        glueZonaGeografica.EditValue = -1
        glueEmpleado.EditValue = -1
        ceVPD.Checked = False
        chkcomisiongeneral.Checked = False
        chkComisionxRecuperacion.Checked = False
        chkActivo.Checked = False
        ceLocal.Checked = False
    End Sub

    Private Sub xffaVendedores_Load(sender As Object, e As EventArgs) Handles Me.Load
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

        With Me.glueBodega.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueZonaGeografica.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueUsuarios.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueEmpleado.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeVen.IdEmpresa = IdEmpresa
        objeVen.IdVendedor = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeVen.IdEmpleado = glueEmpleado.EditValue
        objeVen.Cedula = tRUC.Text
        objeVen.NombreCompleto = tRazonSocial.Text
        objeVen.Correo = tCorreo.Text
        objeVen.Direccion = tDireccion.Text
        objeVen.Telefono = tTelefono.Text
        objeVen.Celular = tCelular.Text
        objeVen.CxP = glueCC.EditValue
        objeVen.IdPuntoVenta = gluePV.EditValue
        objeVen.VendedorporDefecto = ceVPD.Checked
        objeVen.ComisionGeneral = chkcomisiongeneral.Checked
        objeVen.ComisionxRecuperacion = chkComisionxRecuperacion.Checked
        objeVen.Activo = chkActivo.Checked
        objeVen.IdBodega = IIf(glueBodega.EditValue < 0, 0, glueBodega.EditValue)
        objeVen.Local = ceLocal.Checked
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
        Try
            Limpiar()
            Habilitar(False)
            tID.Text = gvDatos.GetFocusedRowCellValue("IdVendedor")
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
            glueBodega.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdBodega")), -1, gvDatos.GetFocusedRowCellValue("IdBodega"))
            glueEmpleado.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEmpleado")), -1, gvDatos.GetFocusedRowCellValue("IdEmpleado"))
            chkcomisiongeneral.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("ComisionGeneral")), False, gvDatos.GetFocusedRowCellValue("ComisionGeneral"))
            chkComisionxRecuperacion.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("ComisionxRecuperacion")), False, gvDatos.GetFocusedRowCellValue("ComisionxRecuperacion"))
            chkActivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activo")), False, gvDatos.GetFocusedRowCellValue("Activo"))
            chknoasignado.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activo")), False, gvDatos.GetFocusedRowCellValue("Activo"))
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
            ceLocal.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Local")), False, gvDatos.GetFocusedRowCellValue("Local"))
            If IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoVendedor")), "", gvDatos.GetFocusedRowCellValue("TipoVendedor")) = "No Asignado" Then
                chknoasignado.Checked = True
                chkdistribuidor.Checked = False
                chkfreelance.Checked = False
                chkComisionista.Checked = False
            ElseIf IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoVendedor")), "", gvDatos.GetFocusedRowCellValue("TipoVendedor")) = "Comisionista" Then
                chkComisionista.Checked = True
                chkdistribuidor.Checked = False
                chkfreelance.Checked = False
                chknoasignado.Checked = False
            ElseIf IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoVendedor")), "", gvDatos.GetFocusedRowCellValue("TipoVendedor")) = "Distribuidor" Then
                chkdistribuidor.Checked = True
                chknoasignado.Checked = False
                chkComisionista.Checked = False
                chkfreelance.Checked = False
            ElseIf IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoVendedor")), "", gvDatos.GetFocusedRowCellValue("TipoVendedor")) = "Freelance" Then
                chkfreelance.Checked = True
                chkdistribuidor.Checked = False
                chknoasignado.Checked = False
                chkComisionista.Checked = False
            End If
            tRUC.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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

        ds = objnFG.Consultas(String.Format("Select IdUsuario,Login,NombreCompleto,Fecha,Activo,uc,um,fc,fm From mseUsuarios Where Activo = 1"), "ZG")
        gluevUsuarios.Columns.Clear()
        glueUsuarios.Properties.DataSource = ds.Tables(0)
        glueUsuarios.Properties.ValueMember = "Login"
        glueUsuarios.Properties.DisplayMember = "NombreCompleto"
        gluevUsuarios.OptionsView.ColumnAutoWidth = False
        gluevUsuarios.BestFitColumns()
        glueUsuarios.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Bod")
        gluevBodega.Columns.Clear()
        glueBodega.Properties.DataSource = ds.Tables(0)
        glueBodega.Properties.ValueMember = "IdBodega"
        glueBodega.Properties.DisplayMember = "Descripcion"
        gluevBodega.OptionsView.ColumnAutoWidth = False
        gluevBodega.BestFitColumns()
        glueBodega.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("
                    Select  IdEmpleado,
                            [Nombre Completo],
                            [Estado Empleado],
                            Direccion,
                            [Telefono Domicilio],
                            [Telefono Celular],
                            [Telefono Oficina],
                            IdNominaINSS
                    From dhColaborador Where [Estado Empleado] IN (1,2,3) And id_empresa = {0}", IdEmpresa), "Bod")
        gluevEmpleado.Columns.Clear()
        glueEmpleado.Properties.DataSource = ds.Tables(0)
        glueEmpleado.Properties.ValueMember = "IdEmpleado"
        glueEmpleado.Properties.DisplayMember = "Nombre Completo"
        gluevEmpleado.OptionsView.ColumnAutoWidth = False
        gluevEmpleado.BestFitColumns()
        glueEmpleado.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                            objnVen.spfaVendedores(objeVen)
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
                Case "Asignar Clientes"
                    Try
                        Dim frmAClientes As New xffaAsignaClientesaVendedor
                        If gvDatos.GetFocusedRowCellValue("IdVendedor") <> 0 Then
                            frmAClientes.tIdVendedor.EditValue = gvDatos.GetFocusedRowCellValue("IdVendedor")
                            frmAClientes.tVendedor.EditValue = gvDatos.GetFocusedRowCellValue("Nombre Completo")

                            frmAClientes.ShowDialog()
                        Else
                            MsgBox("Debe seleccionar un vendedor primero para luego asignarle clientes", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Trasladar Clientes"
                    Try
                        Dim frmTClientes As New xffaTrasladarClientesaVendedor
                        If gvDatos.GetFocusedRowCellValue("IdVendedor") <> 0 Then
                            frmTClientes.tIdVendedor.EditValue = gvDatos.GetFocusedRowCellValue("IdVendedor")
                            frmTClientes.tVendedor.EditValue = gvDatos.GetFocusedRowCellValue("Nombre Completo")

                            frmTClientes.ShowDialog()
                        Else
                            MsgBox("Debe seleccionar un vendedor primero para luego asignarle clientes", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Asignar Auxiliar"
                    Try
                        Dim frmAsignarVendedor As New xffaAuxiliaresVendedor

                        If gvDatos.GetFocusedRowCellValue("IdVendedor") <> 0 Then
                            frmAsignarVendedor.glueVendedor.EditValue = gvDatos.GetFocusedRowCellValue("IdVendedor")
                            frmAsignarVendedor.ShowDialog()
                        Else
                            MsgBox("Debe seleccionar un vendedor primero para luego asignarle clientes", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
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

    Private Sub glueBodega_Popup(sender As Object, e As EventArgs) Handles glueBodega.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEmpleado_Popup(sender As Object, e As EventArgs) Handles glueEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
