Imports DevExpress
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.ComponentModel
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfProductosComboDinamico
    Dim objnFG As New nFuncionesGenerales
    Dim objnCC As New nEquiposProductosCombo
    Dim objeCC As New eEquiposProductosCombo
    Public PrecioDolarizado As Boolean

    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdFactura,
                                                    Q1.IdEquipoProducto,
                                                    Q2.Descripcion As [Nombre Combo],
                                                    Q1.Id As Producto,
                                                    Q3.Descripcion As [Nombre Producto],
                                                    Q1.IdBodega, 
                                                    Q1.Cantidad,
                                                    Q4.Descripcion As Bodega,
                                                    Q1.[Precio Venta], 
                                                    (Q1.[Precio Venta] * Q1.Cantidad) As [Precio Combo Original],
                                                    Q1.Ajuste,
                                                    Q1.[Descuento %],
                                                    Q1.[Descuento Valor],
                                                    Q1.[Precio Final]/*, 
                                                    Q1.Activo,
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm */
                                            From ciCatalogoEPCombo As Q1 
                                            Inner Join ciCatalogoEP As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEquipoProducto = Q2.IdEquipoProducto
                                            Inner Join ciCatalogoEP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.Id = Q3.IdEquipoProducto 
                                            Inner Join ciBodegas As Q4 ON Q1.id_empresa = Q4.id_empresa And Q1.IdBodega = Q4.IdBodega 
                                            Where Q1.id_empresa = {0} And Q1.IdEquipoProducto = '{1}' And Q1.IdFactura = '{2}'", IdEmpresa, tID.Text, teIdFactura.EditValue), "Combos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Precio Venta").Summary.Add(Data.SummaryItemType.Sum, "Precio Venta", "{0:n2}")
        gvDatos.Columns.Item("Precio Combo Original").Summary.Add(Data.SummaryItemType.Sum, "Precio Combo Original", "{0:n2}")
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
        teCantidad.Text = "0.00"
        teAjuste.Text = "0.00"
        tDesctoValor.Text = String.Empty
        'teIdFactura.Text = "0"

        glueProductos.EditValue = "-1"
    End Sub

    Private Sub xfProductosComboDinamico_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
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
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeCC.IdEmpresa = IdEmpresa
        objeCC.IdEquipoProducto = IIf(tID.Text = String.Empty, "", tID.Text)
        objeCC.Id = glueProductos.EditValue
        objeCC.IdBodega = tBodega.Text
        objeCC.Cantidad = Val(teCantidad.EditValue)
        objeCC.PrecioVenta = Val(tPrecioVenta.EditValue)
        objeCC.Ajuste = Val(teAjuste.EditValue)
        objeCC.DescuentoPorcentaje = Val(tDesctoPorc.EditValue)
        objeCC.DescuentoValor = Val(tDesctoValor.EditValue)
        objeCC.Activo = True
        objeCC.IdFactura = teIdFactura.EditValue
        objeCC.Uc = Usuario
        objeCC.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tNombreCombo.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Combo que se esta creando o modificando", vbOKOnly, "Advertencia")
            tNombreCombo.Focus()
        ElseIf tBodega.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar un Contacto", vbOKOnly, "Advertencia")
            tBodega.Focus()
        ElseIf glueProductos.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Cliente para continuar", vbOKOnly, "Advertencia")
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
            glueProductos.EditValue = gvDatos.GetFocusedRowCellValue("Producto")
            tDesctoPorc.EditValue = gvDatos.GetFocusedRowCellValue("Descuento %")
            tDesctoValor.EditValue = gvDatos.GetFocusedRowCellValue("Descuento Valor")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,
                                                    [Codigo Alterno],
                                                    Descripcion,
                                                    [Unidad Medida],
                                                    [Codigo SAC],
                                                    [Precio Venta],
                                                    [Precio Dolarizado],
                                                    Servicio,
                                                    IdBodegaPermanente,
                                                    [Tipo Producto]
                                             From ciCatalogoEP Where Transaccional = 1 And id_empresa = {0}
                                             And IdEquipoProducto <> '{1}' And [Precio Dolarizado] = '{2}'", IdEmpresa, tID.Text, PrecioDolarizado), "CInv")
        gluevProductos.Columns.Clear()
        glueProductos.Properties.DataSource = ds.Tables(0)
        glueProductos.Properties.ValueMember = "IdEquipoProducto"
        glueProductos.Properties.DisplayMember = "Descripcion"
        gluevProductos.OptionsView.ColumnAutoWidth = False
        gluevProductos.BestFitColumns()
        glueProductos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                            objnCC.spciEquiposProductosCombo(objeCC)
                            objnFG.EjecutarComando(String.Format("Update faFacturasDetalle 
                                                                  Set 
                                                                    [Nombre Producto] = '{0}' 
                                                                  Where id_empresa = {1} And IdEquipoProducto = '{2}' And IdFactura = '{3}' And [Combo Dinamico] = 1",
                            tNombreCombo.Text, IdEmpresa, tID.Text, teIdFactura.EditValue))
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
                            objnFG.EjecutarComando(String.Format("Delete From ciCatalogoEPCombo Where id_empresa = {0} And IdEquipoProducto = '{1}' And Id = '{2}';",
                                                                    IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEquipoProducto"), gvDatos.GetFocusedRowCellValue("Producto")))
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
            teCantidad.EditValue = 0.00
            teAjuste.EditValue = 0.00
        Else
            tPrecioVenta.EditValue = glueProductos.GetSelectedDataRow("Precio Venta")
        End If
    End Sub

    Private Sub tDesctoPorc_Validating(sender As Object, e As CancelEventArgs) Handles tDesctoPorc.Validating
        tDesctoValor.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))
        tPrecioFinal.EditValue = ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) - ((Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) * Val(tDesctoPorc.EditValue))) + Val(teAjuste.EditValue)
        'Val(tPrecioVenta.EditValue) - (Val(tPrecioVenta.EditValue) * Val(tDesctoPorc.EditValue)) + Val(teAjuste.EditValue)
    End Sub

    Private Sub tDesctoValor_Validating(sender As Object, e As CancelEventArgs) Handles tDesctoValor.Validating
        tPrecioFinal.EditValue = (Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)) - Val(tDesctoValor.EditValue) + +Val(teAjuste.EditValue) 'Val(tPrecioVenta.EditValue) - Val(tDesctoValor.EditValue)
        tDesctoPorc.EditValue = Math.Round(Val(tDesctoValor.EditValue) / (Val(tPrecioVenta.EditValue) * Val(teCantidad.EditValue)), 4) 'Math.Round(Val(tDesctoValor.EditValue) / Val(tPrecioVenta.EditValue), 4)
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
