Imports DevExpress
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xffaValidaPadron
    Dim objnFG As New nFuncionesGenerales
    Dim objnCPS As New nfaClientesPS
    Dim objeCPS As New efaClientesPS
    Public PrecioDolarizado As Boolean

    Public Sub CargarDatos()
        Dim ds As New DataSet
        Dim sqlCadena As String = ""

        If tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = "ci <> '' And ci Is Not NULL;"
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%';", tePA.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And sapell Like '%{1}%';", tePA.EditValue,
                                      teSA.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And sapell Like '%{1}%' And pnom Like '%{2}%';", tePA.EditValue,
                                      teSA.EditValue,
                                      tePN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And sapell Like '%{1}%' And pnom Like '%{2}%' And snom Like '%{3}%';", tePA.EditValue,
                                      teSA.EditValue,
                                      tePN.EditValue,
                                      teSN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue <> vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And sapell Like '%{1}%' And pnom Like '%{2}%' And snom Like '%{3}%' And ci Like '%{4}%';", tePA.EditValue,
                                      teSA.EditValue,
                                      tePN.EditValue,
                                      teSN.EditValue,
                                      teCedula.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("sapell Like '%{0}%';", teSA.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("pnom Like '%{0}%';", tePN.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("snom Like '%{0}%';", teSN.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue <> vbNullString Then
            sqlCadena = String.Format("ci Like '%{0}%';", teCedula.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("pnom Like '%{0}%' And snom Like '%{1}%';", tePN.EditValue,
                                      teSN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue = vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And pnom Like '%{1}%';", tePA.EditValue,
                                      tePN.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue = vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("sapell Like '%{0}%' And snom Like '%{1}%';", teSA.EditValue,
                                      teSN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue = vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And sapell Like '%{1}%' And snom Like '%{2}%';", tePA.EditValue,
                                      teSA.EditValue,
                                      teSN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And snom Like '%{1}%';", tePA.EditValue,
                                      teSN.EditValue)
        ElseIf tePA.EditValue = vbNullString And teSA.EditValue <> vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("sapell Like '%{0}%' And pnom Like '%{1}%';", teSA.EditValue,
                                      tePN.EditValue)
        ElseIf tePA.EditValue <> vbNullString And teSA.EditValue = vbNullString And tePN.EditValue <> vbNullString And teSN.EditValue <> vbNullString And teCedula.EditValue = vbNullString Then
            sqlCadena = String.Format("papell Like '%{0}%' And pnom Like '%{2}%' And snom Like '%{1}%';", tePA.EditValue,
                                      teSN.EditValue, tePN.EditValue)
        End If

        ds = objnFG.Consultas(String.Format("Select ci As [No Cedula],
                                                    pnom As [Primer Nombre],
                                                    snom As [Segundo Nombre],
                                                    papell As [Primer Apellido],
                                                    sapell As [Segundo Apellido], 
                                                    cod_mun As [Codigo Municipio],
                                                    domicilio As Direccion
                                            From SCONTAPE.dbo.msePadronElectoral
                                            Where {0}", sqlCadena), "CPS")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("No Cedula").Summary.Add(Data.SummaryItemType.Count, "No Cedula", "{0:n}")
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tePN.EditValue = String.Empty
        teSN.EditValue = String.Empty
        tePA.EditValue = String.Empty
        teSA.EditValue = String.Empty
        teCedula.EditValue = String.Empty
        tePN.Select()
    End Sub

    Private Sub xffaValidaPadron_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        Limpiar()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tePA.EditValue = vbNullString And teSA.EditValue = vbNullString And tePN.EditValue = vbNullString And teSN.EditValue = vbNullString And teCedula.EditValue = vbNullString Then
            Validar = False
            MsgBox("No se puede ejecutar la Consulta porque no hay criterio de búsqueda", vbOKOnly, "Advertencia")
            tePA.Focus()
        End If
    End Function

    'Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
    '    Try
    '        Limpiar()
    '        Habilitar(True)
    '        tPrecioVenta.EditValue = gvDatos.GetFocusedRowCellValue("Precio Venta")
    '        teCantidad.EditValue = gvDatos.GetFocusedRowCellValue("Cantidad")
    '        tPrecioFinal.EditValue = gvDatos.GetFocusedRowCellValue("Precio Final")
    '        teAjuste.EditValue = gvDatos.GetFocusedRowCellValue("Ajuste")
    '        glueProductos.EditValue = gvDatos.GetFocusedRowCellValue("IdEquipoProducto")
    '        tDesctoPorc.EditValue = gvDatos.GetFocusedRowCellValue("Descuento %")
    '        tDesctoValor.EditValue = gvDatos.GetFocusedRowCellValue("Descuento Valor")
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet

    '    Try
    '        ds = objnFG.Consultas(String.Format("Select Q1.IdEquipoProducto,
    '                                                Q1.[Codigo Alterno],
    '                                                Q1.Descripcion,
    '                                                Q1.[Unidad Medida],
    '                                                Q1.[Codigo SAC],
    '                                                Q1.[Precio Venta],
    '                                                Q1.[Precio Dolarizado],
    '                                                Q1.Servicio,
    '                                                Q1.IdBodegaPermanente,
    '                                                Q2.Descripcion As [Nombre Bodega],
    '                                                Q1.[Tipo Producto]
    '                                         From ciCatalogoEP As Q1 
    '                                         Inner Join ciBodegas As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdBodegaPermanente = Q2.IdBodega
    '                                         Where Q1.Transaccional = 1 And Q1.id_empresa = {0}
    '                                         And Q1.[Precio Dolarizado] = '{1}' And Q1.[Combo Dinamico] = 0", IdEmpresa, PrecioDolarizado), "CInv")
    '        gluevProductos.Columns.Clear()
    '        glueProductos.Properties.DataSource = ds.Tables(0)
    '        glueProductos.Properties.ValueMember = "IdEquipoProducto"
    '        glueProductos.Properties.DisplayMember = "Descripcion"
    '        gluevProductos.OptionsView.ColumnAutoWidth = False
    '        gluevProductos.BestFitColumns()
    '        glueProductos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Buscar"
                    CargarDatos()
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
