Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfcaCajas
    Dim objnFG As New nFuncionesGenerales
    Dim objnCajas As New NcaCajas
    Dim objeCajas As New ecaCajas
    Dim MonedaCaja As String

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja],
                                                        Q1.[Fecha Apertura],
                                                        Q1.Usuario,
                                                        Q1.IdEmpleado,
                                                        Q1.[TC Venta],
                                                        Q1.[TC Compra],
                                                        Q1.[Tipo Caja],
                                                        Q1.Moneda,
                                                        Q1.[Cuenta Contable],
                                                        Q1.IdPuntoVenta,
                                                        Q2.Responsable,
                                                        Q2.Ubicacion,
                                                        CASE WHEN Q1.Moneda = 'C$'
                                                            THEN Q1.[SI Cordobas]
                                                            ELSE 0
                                                        END AS [SI Cordobas],
                                                        CASE WHEN Q1.Moneda = 'C$'
                                                            THEN Q1.[IN Cordobas]
                                                            ELSE 0
                                                        END AS [IN Cordobas],
                                                        CASE WHEN Q1.Moneda = 'C$'
                                                            THEN Q1.[SA Cordobas]
                                                            ELSE 0
                                                        END AS [SA Cordobas],
                                                        CASE WHEN Q1.Moneda = 'USD$'
                                                            THEN Q1.[SI Dolares]
                                                            ELSE 0
                                                        END AS [SI Dolares],
                                                        CASE WHEN Q1.Moneda = 'USD$'
                                                            THEN Q1.[IN Dolares]
                                                            ELSE 0
                                                        END AS [IN Dolares],
                                                        CASE WHEN Q1.Moneda = 'USD$'
                                                            THEN Q1.[SA Dolares]
                                                            ELSE 0
                                                        END AS [SA Dolares],
                                                        Q1.Cerrada,
                                                        Q1.Arqueada 
                                                From caCajas As Q1 
                                                Inner Join faPuntoVenta As Q2 On Q1.IdPuntoVenta = Q2.IdPuntoVenta And Q2.id_empresa = {0}
                                                Where Q1.id_empresa = {0} /*And Q1.Moneda = 'C$'*/", IdEmpresa), "Cajas")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("SI Cordobas").Summary.Add(Data.SummaryItemType.Sum, "SI Cordobas", "{0:n2}")
            gvDatos.Columns.Item("IN Cordobas").Summary.Add(Data.SummaryItemType.Sum, "IN Cordobas", "{0:n2}")
            gvDatos.Columns.Item("SA Cordobas").Summary.Add(Data.SummaryItemType.Sum, "SA Cordobas", "{0:n2}")
            gvDatos.Columns.Item("SI Dolares").Summary.Add(Data.SummaryItemType.Sum, "SI Dolares", "{0:n2}")
            gvDatos.Columns.Item("IN Dolares").Summary.Add(Data.SummaryItemType.Sum, "IN Dolares", "{0:n2}")
            gvDatos.Columns.Item("SA Dolares").Summary.Add(Data.SummaryItemType.Sum, "SA Dolares", "{0:n2}")

            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()
            gvDatos.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select IdPuntoVenta,
                                                        Ubicacion,
                                                        Responsable,
                                                        [Ultimo ROC],
                                                        [Serie ROC],
                                                        [Ultima Factura],
                                                        [Serie Factura]
                                                 From faPuntoVenta Where id_empresa = {0}", IdEmpresa), "PV")
            gluevPV.Columns.Clear()
            gluevPV.OptionsView.ColumnAutoWidth = False
            gluePV.Properties.DataSource = ds.Tables(0)
            gluePV.Properties.ValueMember = "IdPuntoVenta"
            gluePV.Properties.DisplayMember = "Ubicacion"
            gluePV.Properties.PopupFormSize = New Size(400, 200)
            gluePV.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                        Descripcion,
                                                        Nivel,
                                                        Naturaleza 
                                                From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "CC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdEmpleado,
                                                    Q1.[Nombre Completo],
                                                    Q1.IdPuesto,
                                                    Q2.Descripcion As Cargo,
                                                    Q1.IdDepartamento,
                                                    Q3.Nombre As Departamento,
                                                    Q1.[Fecha Ingreso],
                                                    Q1.[Lugar Nacimiento] 
                                            From dhColaborador As Q1
                                            Inner Join dhPuestos As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdPuesto = Q2.IdPuesto 
                                            Inner Join dhDepartamentos As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdDepartamento = Q3.IdDepartamento
                                            Where Q1.id_empresa = {0} And Q1.[Estado Empleado] In (1,2,3);", IdEmpresa), "Empleados")
            gluevEmpleados.Columns.Clear()
            glueEmpleados.Properties.DataSource = ds.Tables(0)
            glueEmpleados.Properties.ValueMember = "IdEmpleado"
            glueEmpleados.Properties.DisplayMember = "Nombre Completo"
            gluevEmpleados.OptionsView.ColumnAutoWidth = False
            gluevEmpleados.BestFitColumns()
            glueEmpleados.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFechaApertura.Text = String.Empty
            tCajero.Text = String.Empty
            tSIC.Text = "0.00"
            tTCV.EditValue = 0.0000
            tTCC.EditValue = 0.0000
            glueEmpleados.EditValue = -1
            gluePV.EditValue = -1
            glueCC.EditValue = -1
            cbeMoneda.Text = String.Empty
            cbeTipoCaja.Text = String.Empty
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaCajas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            Habilitar(True)
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            CargarAuxiliares()

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEmpleados.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.gluePV.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        Try
            objeCajas.IdEmpresa = IdEmpresa
            objeCajas.IdCaja = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
            objeCajas.FechaApertura = Now()
            objeCajas.Usuario = tCajero.Text
            objeCajas.IdEmpleado = glueEmpleados.EditValue
            objeCajas.TCVenta = Val(tTCV.EditValue)
            objeCajas.TCCompra = Val(tTCC.EditValue)
            objeCajas.Moneda = cbeMoneda.Text
            objeCajas.TipoCaja = cbeTipoCaja.Text
            objeCajas.IdPuntoVenta = gluePV.EditValue
            If MonedaCaja = "C$" Then
                objeCajas.SICordobas = Val(tSIC.EditValue)
                objeCajas.SIDolares = 0
            Else
                objeCajas.SICordobas = 0
                objeCajas.SIDolares = Val(tSIC.EditValue)
            End If
            objeCajas.CuentaContable = glueCC.EditValue
            objeCajas.Uc = Usuario
            objeCajas.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Case When Max([Id Caja]) Is Null Then 0 Else Max([Id Caja]) End 
                                             From caCajas Where Cerrada = 0 And id_empresa = {0}
                                             And IdPuntoVenta = {1} And Moneda = '{2}'", IdEmpresa, gluePV.EditValue, Moneda), "Cajas Abiertas")

        Validar = True
        If tCajero.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Cajero", vbOKOnly, "Advertencia")
            tCajero.Select()
        ElseIf tSIC.Text.ToString = vbNullString Or Val(tSIC.EditValue) < 0 Then
            Validar = False
            MsgBox("El valor del Saldo Inicial en Córdobas no puede ser vació, ponga un valor >= 0", vbOKOnly, "Advertencia")
            tSIC.Select()
        ElseIf cbeMoneda.Text = vbNullString Then
            Validar = False
            MsgBox("Debe elegir el tipo de Moneda que va a utilizar para esta Caja", vbOKOnly, "Advertencia")
            cbeMoneda.Select()
        ElseIf cbeTipoCaja.Text = vbNullString Then
            Validar = False
            MsgBox("Debe elegir el tipo de Caja o clasificación de la misma", vbOKOnly, "Advertencia")
            cbeTipoCaja.Select()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar una Cuenta Contable asociada a la Caja", vbOKOnly, "Advertencia")
            glueCC.Select()
        ElseIf gluePV.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Punto de Venta de esta Caja para continuar", vbOKOnly, "Advertencia")
            gluePV.Select()
            'ElseIf glueEmpleados.EditValue = "-1" Then
            '    Validar = False
            '    MsgBox("Debe seleccionar el Usuario del sistema para asociarlo a la respectiva Caja para continuar", vbOKOnly, "Advertencia")
            '    glueEmpleados.Select()
        ElseIf Val(tTCV.EditValue) <= 0 Then
            Validar = False
            MsgBox("Debe registrar el Tipo de Cambio Paralelo de Venta para poder continuar", vbOKOnly, "Advertencia")
            tTCV.Select()
        ElseIf Val(tTCC.EditValue) <= 0 Then
            Validar = False
            MsgBox("Debe registrar el Tipo de Cambio Paralelo de Compra para poder continuar", vbOKOnly, "Advertencia")
            tTCC.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("Id Caja")
        deFechaApertura.Text = gvDatos.GetFocusedRowCellValue("Fecha Apertura")
        tCajero.Text = gvDatos.GetFocusedRowCellValue("Usuario")
        cbeMoneda.EditValue = gvDatos.GetFocusedRowCellValue("Moneda")
        cbeTipoCaja.EditValue = gvDatos.GetFocusedRowCellValue("Tipo Caja")
        gluePV.EditValue = gvDatos.GetFocusedRowCellValue("IdPuntoVenta")
        MonedaCaja = gvDatos.GetFocusedRowCellValue("Moneda")
        If MonedaCaja = "C$" Then
            tSIC.Text = gvDatos.GetFocusedRowCellValue("SI Cordobas")
        Else
            tSIC.Text = gvDatos.GetFocusedRowCellValue("SI Dolares")
        End If
        tTCV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TC Venta")), 0.0000, gvDatos.GetFocusedRowCellValue("TC Venta"))
        tTCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TC Compra")), 0.0000, gvDatos.GetFocusedRowCellValue("TC Compra"))
        glueEmpleados.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEmpleado")), "-1", gvDatos.GetFocusedRowCellValue("IdEmpleado"))
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        tCajero.Select()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    CargarDatos()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear Caja C$"
                    Limpiar()
                    Habilitar(False)
                    CargarAuxiliares()
                    glueEmpleados.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                    MonedaCaja = "C$"
                    cbeMoneda.Text = "C$"
                    lcSaldoInicial.Text = "Saldo Inicial C$"
                Case "Crear Caja USD$"
                    Limpiar()
                    Habilitar(False)
                    CargarAuxiliares()
                    glueEmpleados.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                    MonedaCaja = "USD$"
                    cbeMoneda.Text = "USD$"
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            If cbeMoneda.Text = "C$" Then
                                objnCajas.CaCajas(objeCajas)
                            Else
                                objnCajas.spcaCajasDolares(objeCajas)
                            End If

                            Dim Denominacion As New xfCajaDetalleDenominacionCordobas
                            Denominacion.Moneda = MonedaCaja
                            Denominacion.IdCaja = objeCajas.IdCaja
                            Denominacion.ShowDialog()
                            Limpiar()
                            Habilitar(True)
                            CargarDatos()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Dim ds As New DataSet
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From caROC where id_empresa = {0} And [Id Caja] = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("Id Caja")), "TRL")
                            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                                MsgBox("No se puede Borrar este registro porque tiene ROC asociados, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            objnFG.EjecutarComando(String.Format("DELETE FROM caCajas WHERE id_empresa = {0} And [Id Caja] = {1};
                                                                  DELETE FROM caCajasDetalleAperturaCordobas Where id_empresa = {0} And IdCaja = {1};
                                                                  DELETE FROM caCajasDetalleAperturaDolares Where id_empresa = {0} And IdCaja = {1};",
                                                                 IdEmpresa,
                                                                 gvDatos.GetFocusedRowCellValue("Id Caja")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Regresar"
                    Close()
                Case "Denominacion"
                    Dim Denominacion As New xfCajaDetalleDenominacionCordobas
                    Denominacion.Moneda = MonedaCaja
                    Denominacion.IdCaja = Val(tID.EditValue)
                    Denominacion.ShowDialog()
                    CargarDatos()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gluePV_Popup(sender As Object, e As EventArgs) Handles gluePV.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueUsuarios_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmpleados.EditValueChanged
        If glueEmpleados.EditValue Is Nothing Then
            tCajero.Properties.ReadOnly = False
            Exit Sub
        Else
            If glueEmpleados.EditValue = -1 Or glueEmpleados.EditValue = 0 Then
                tCajero.Properties.ReadOnly = False
                Exit Sub
            Else
                tCajero.EditValue = glueEmpleados.GetSelectedDataRow("Nombre Completo")
                tCajero.Properties.ReadOnly = True
            End If
        End If
    End Sub

    Private Sub glueUsuarios_Popup(sender As Object, e As EventArgs) Handles glueEmpleados.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
