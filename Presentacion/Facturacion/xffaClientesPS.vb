Imports DevExpress
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.ComponentModel
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xffaClientesPS
    Dim objnFG As New nFuncionesGenerales
    Dim objnCPS As New nfaClientesPS
    Dim objeCPS As New efaClientesPS
    Public PrecioDolarizado As Boolean

    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdCliente,
                                                    Q3.[Razon Social],
                                                    Q1.IdEquipoProducto,
                                                    Q2.Descripcion As [Nombre Producto],
                                                    Q1.IdBodega, 
                                                    Q4.Descripcion As Bodega,
                                                    Q1.Cantidad,
                                                    Q1.[Precio Venta], 
                                                    Q1.Ajuste,
                                                    Q1.[Descuento %],
                                                    Q1.[Descuento Valor],
                                                    Q1.[Precio Final], 
                                                    Q1.Activo/*,
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm */
                                            From faClientesProductosServicios As Q1 
                                            Inner Join ciCatalogoEP As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEquipoProducto = Q2.IdEquipoProducto
                                            Inner Join faClientes As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdCliente = Q3.IdCliente 
                                            Left Outer Join ciBodegas As Q4 ON Q1.id_empresa = Q4.id_empresa And Q1.IdBodega = Q4.IdBodega 
                                            Where Q1.id_empresa = {0} And Q1.IdCliente = {1}", IdEmpresa, Val(tID.EditValue)), "CPS")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Precio Venta").Summary.Add(Data.SummaryItemType.Sum, "Precio Venta", "{0:n2}")
        gvDatos.Columns.Item("Descuento Valor").Summary.Add(Data.SummaryItemType.Sum, "Descuento Valor", "{0:n2}")
        gvDatos.Columns.Item("Ajuste").Summary.Add(Data.SummaryItemType.Sum, "Ajuste", "{0:n2}")
        gvDatos.Columns.Item("Precio Final").Summary.Add(Data.SummaryItemType.Sum, "Precio Final", "{0:n2}")
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tPrecioVenta.Text = "0.00"
        tPrecioFinal.Text = "0.00"
        tDesctoPorc.Text = "0.0000"
        teAjuste.Text = "0.00"
        teCantidad.Text = "0.00"
        tDesctoValor.Text = String.Empty
        ceActivo.Checked = False
        glueProductos.EditValue = "-1"
    End Sub

    Private Sub xffaClientesPS_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueProductos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeCPS.IdEmpresa = IdEmpresa
        objeCPS.IdCliente = IIf(tID.Text = String.Empty, "", tID.Text)
        objeCPS.Cantidad = Val(teCantidad.EditValue)
        objeCPS.IdEquipoProducto = glueProductos.EditValue
        objeCPS.IdBodega = tBodega.Text
        objeCPS.PrecioVenta = Val(tPrecioVenta.EditValue)
        objeCPS.Ajuste = Val(teAjuste.EditValue)
        objeCPS.DescuentoPorcentaje = Val(tDesctoPorc.EditValue)
        objeCPS.DescuentoValor = Val(tDesctoValor.EditValue)
        objeCPS.Activo = ceActivo.Checked
        objeCPS.PrecioDolarizado = glueProductos.GetSelectedDataRow("Precio Dolarizado")
        objeCPS.Uc = Usuario
        objeCPS.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tBodega.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar un Contacto", vbOKOnly, "Advertencia")
            tBodega.Focus()
        ElseIf glueProductos.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar el Producto o Servicio para continuar", vbOKOnly, "Advertencia")
            glueProductos.Focus()
        ElseIf Val(tPrecioFinal.EditValue) <= 0 Then
            Validar = False
            MsgBox("El valor del Precio Final debe de ser mayor que cero, por favor verifique", vbOKOnly, "Advertencia")
            tDesctoValor.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(True)
            tPrecioVenta.EditValue = gvDatos.GetFocusedRowCellValue("Precio Venta")
            teCantidad.EditValue = gvDatos.GetFocusedRowCellValue("Cantidad")
            tPrecioFinal.EditValue = gvDatos.GetFocusedRowCellValue("Precio Final")
            teAjuste.EditValue = gvDatos.GetFocusedRowCellValue("Ajuste")
            glueProductos.EditValue = gvDatos.GetFocusedRowCellValue("IdEquipoProducto")
            tDesctoPorc.EditValue = gvDatos.GetFocusedRowCellValue("Descuento %")
            tDesctoValor.EditValue = gvDatos.GetFocusedRowCellValue("Descuento Valor")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.IdEquipoProducto,
                                                    Q1.[Codigo Alterno],
                                                    Q1.Descripcion,
                                                    Q1.[Unidad Medida],
                                                    Q1.[Codigo SAC],
                                                    Q1.[Precio Venta],
                                                    Q1.[Precio Dolarizado],
                                                    Q1.Servicio,
                                                    Q1.IdBodegaPermanente,
                                                    Q2.Descripcion As [Nombre Bodega],
                                                    Q1.[Tipo Producto]
                                             From ciCatalogoEP As Q1 
                                             Inner Join ciBodegas As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdBodegaPermanente = Q2.IdBodega
                                             Where Q1.Transaccional = 1 And Q1.id_empresa = {0}
                                             /*And Q1.[Precio Dolarizado] = '{1}'*/ And Q1.[Combo Dinamico] = 0", IdEmpresa, PrecioDolarizado), "CInv")
            gluevProductos.Columns.Clear()
            glueProductos.Properties.DataSource = ds.Tables(0)
            glueProductos.Properties.ValueMember = "IdEquipoProducto"
            glueProductos.Properties.DisplayMember = "Descripcion"
            gluevProductos.OptionsView.ColumnAutoWidth = False
            gluevProductos.BestFitColumns()
            glueProductos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnCPS.spfaClientesProductosServicios(objeCPS)
                            'objnFG.EjecutarComando(String.Format("Update faFacturasDetalle 
                            '                                      Set 
                            '                                        [Nombre Producto] = '{0}' 
                            '                                      Where id_empresa = {1} And IdEquipoProducto = '{2}' And IdFactura = {3} And [Combo Dinamico] = 1",
                            'tNombreCombo.Text, IdEmpresa, tID.Text, Val(teIdFactura.EditValue)))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Borrar"
                    Try
                        If MsgBox("¿Esta seguro que desea quitar el producto: " & gvDatos.GetFocusedRowCellValue("Producto") & " del Combo?", vbYesNo, "Por favor elija su respuesta") = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From faClientesProductosServicios Where id_empresa = {0} And IdEquipoProducto = '{1}' And IdCliente = {2};",
                                                                    IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEquipoProducto"), Val(tID.EditValue)))
                            MsgBox("Eliminación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                        Else
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueProductos_EditValueChanged(sender As Object, e As EventArgs) Handles glueProductos.EditValueChanged
        If glueProductos.EditValue = "-1" Then
            tDesctoPorc.EditValue = 0.00
            tDesctoValor.EditValue = 0.00
            teAjuste.EditValue = 0.00
            tPrecioVenta.EditValue = 0.00
            tBodega.Text = String.Empty
            tNombreBodega.Text = String.Empty
            teCantidad.EditValue = 0
        Else
            tPrecioVenta.EditValue = glueProductos.GetSelectedDataRow("Precio Venta")
            tBodega.EditValue = glueProductos.GetSelectedDataRow("IdBodegaPermanente")
            tNombreBodega.Text = glueProductos.GetSelectedDataRow("Nombre Bodega")
        End If
    End Sub

    Private Sub tDesctoPorc_Validating(sender As Object, e As CancelEventArgs) Handles tDesctoPorc.Validating
        tDesctoValor.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))
        tPrecioFinal.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) - ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))) + Val(teAjuste.EditValue)
    End Sub

    Private Sub tDesctoValor_Validating(sender As Object, e As CancelEventArgs) Handles tDesctoValor.Validating
        tPrecioFinal.EditValue = (Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) - Val(tDesctoValor.EditValue) + +Val(teAjuste.EditValue) 'Val(tPrecioVenta.EditValue) - Val(tDesctoValor.EditValue)
        tDesctoPorc.EditValue = IIf(Val(tPrecioVenta.EditValue) = 0, 0, Math.Round(Val(tDesctoValor.EditValue) / (Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)), 4)) 'Math.Round(Val(tDesctoValor.EditValue) / Val(tPrecioVenta.EditValue), 4)
    End Sub

    Private Sub teAjuste_EditValueChanged(sender As Object, e As EventArgs) Handles teAjuste.EditValueChanged
        tDesctoValor.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))
        tPrecioFinal.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) - ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))) + Val(teAjuste.EditValue)
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
