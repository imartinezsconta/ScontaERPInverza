Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Public Class xfcCatalogoContable
    Dim objnFG As New nFuncionesGenerales
    Dim objeCC As New e_cCatalogoContable
    Dim objnCC As New nCatalogoContable
    Dim Busqueda As String

    Private Sub Limpiar()
        tCuenta.Text = String.Empty
        glueCuentaPadre.EditValue = -1
        glueCuentaPadre.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceNaturaleza.Checked = False
        ceTransaccional.Checked = False
        ceDolarizada.Checked = False
        ceER.Checked = False
        ceBG.Checked = False
        ceRegulada.Checked = False
        glueTCC.EditValue = -1
        cbeTC.EditValue = ""
        teRenglonDA.EditValue = 0
        teRenglonDA.Enabled = False
        teRenglonDA.Properties.ReadOnly = True
    End Sub

    Private Function CargarCatalogo() As DataSet
        Dim ds As New DataSet

        objnFG.ConsultaEspecial(ds, (String.Format("Select * from cCatalogoContable Where id_empresa = {0} order by Cuenta", IdEmpresa)), "cCatalogoContable")
        Return ds
    End Function

    Private Sub CargarCuentasPadres()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    CuentaPadre,
                                                    Nivel,
                                                    Descripcion,
                                                    Naturaleza,
                                                    Transaccional,
                                                    Activa,
                                                    Dolarizada,
                                                    BG,
                                                    ER,
                                                    IdTipoCuenta,
                                                    TipoConversion,
                                                    Regulada,
                                                    [Renglon DA]
                                            From cCatalogoContable 
                                            Where Transaccional = 0 And id_empresa = {0} Order By Cuenta", IdEmpresa), "Catalogo")
        glueCuentaPadre.Properties.View.OptionsView.ColumnAutoWidth = False
        glueCuentaPadre.Properties.View.Columns.Clear()
        glueCuentaPadre.Properties.DataSource = ds.Tables(0)
        glueCuentaPadre.Properties.ValueMember = "Cuenta"
        glueCuentaPadre.Properties.DisplayMember = "Descripcion"
        glueCuentaPadre.Properties.View.OptionsView.ColumnAutoWidth = False
        gluevCuentaPadre.BestFitColumns()
        glueCuentaPadre.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    [Cuenta Formal],
                                                    CuentaPadre,
                                                    Nivel,
                                                    Descripcion,
                                                    Naturaleza,
                                                    Transaccional,
                                                    Activa,
                                                    BG,
                                                    ER,
                                                    IdTipoCuenta,
                                                    TipoConversion,
                                                    Regulada,
                                                    [Renglon DA]
                                            From cCatalogoContable 
                                            Where id_empresa = {0} Order By Cuenta", IdEmpresa), "Cat")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()

        ds = objnFG.Consultas("Select IdTipoCuenta,
                                      Descripcion,
                                      SF,
                                      ER,
                                      uc,
                                      um,
                                      fc,
                                      fm 
                                From mseTipoCuentaContable", "TipoCuentaContable")
        glueTCC.Properties.DataSource = ds.Tables(0)
        glueTCC.Properties.ValueMember = "IdTipoCuenta"
        glueTCC.Properties.DisplayMember = "Descripcion"
        gluevTCC.OptionsView.ColumnAutoWidth = False
        gluevTCC.BestFitColumns()
        glueTCC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub cargardatos()
        Try
            TreeList1.DataSource = CargarCatalogo()
            TreeList1.CollapseAll()
            TreeList1.FocusedNode = Nothing
            CargarCuentasPadres()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcDetalles.Enabled = Not Opc

        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Not Opc
        wuiBotones.Buttons(4).Properties.Enabled = Not Opc
        wuiBotones.Buttons(5).Properties.Enabled = Not Opc
        wuiBotones.Buttons(6).Properties.Enabled = Opc

        TreeList1.Enabled = Opc
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Crear"
                    Dim node As DevExpress.XtraTreeList.Nodes.TreeListNode
                    'Dim ds As New DataSet

                    If xtcCC.SelectedTabPageIndex = 1 Then
                        MsgBox("Debe seleccionar la pestaña de Estructura de Catálogo Contable", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    node = TreeList1.FocusedNode
                    Try
                        If node Is Nothing Then
                            Limpiar()
                            Habilitar(False)
                            tCuenta.Text = ""
                            glueCuentaPadre.EditValue = ""
                            teDescripcion.Text = ""
                            ceNaturaleza.Checked = False
                            ceDolarizada.Checked = False
                            ceBG.Checked = False
                            ceER.Checked = False
                            teDescripcion.Focus()
                            tCuenta.Enabled = True
                            glueCuentaPadre.Enabled = True
                            ceTransaccional.Checked = True
                            ceTransaccional.Enabled = True
                            glueTCC.EditValue = -1
                            cbeTC.EditValue = ""
                            teConsecutivo.EditValue = 0
                        Else
                            If node.GetValue(colTransaccional) = True Then
                                MsgBox("No se Puede Crear otro Sub nivel de Cuenta")
                            Else
                                Limpiar()
                                Habilitar(False)
                                tCuenta.Text = ""
                                glueCuentaPadre.EditValue = node.GetValue(CuentaC)
                                teDescripcion.Text = ""
                                If node.GetValue(colNaturaleza) = "A" Then
                                    ceNaturaleza.Checked = False
                                ElseIf node.GetValue(colNaturaleza) = "D" Then
                                    ceNaturaleza.Checked = True
                                End If
                                ceDolarizada.Checked = node.GetValue(colDolarizada)
                                ceBG.Checked = node.GetValue(colBG)
                                ceER.Checked = node.GetValue(colER)
                                teDescripcion.Focus()
                                tCuenta.Enabled = True
                                glueCuentaPadre.Enabled = True
                                ceTransaccional.Checked = True
                                ceTransaccional.Enabled = True
                                glueTCC.EditValue = IIf(IsDBNull(node.GetValue(colIdTCC)), -1, node.GetValue(colIdTCC))
                                cbeTC.EditValue = IIf(IsDBNull(node.GetValue(colTipoConversion)), "No Aplica", node.GetValue(colTipoConversion))
                                teRenglonDA.EditValue = IIf(IsDBNull(node.GetValue(colRenglonDA)), 0, node.GetValue(colRenglonDA))

                                Select Case node.GetValue(colNivel) + 1
                                    Case 2
                                        ds = objnFG.Consultas(String.Format("Select Nivel02 From cConfiguracionCatalogoContable Where " &
                                                                    "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                                        teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                                        teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                                    Case 3
                                        ds = objnFG.Consultas(String.Format("Select Nivel03 From cConfiguracionCatalogoContable Where " &
                                                                    "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                                        teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                                        teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                                    Case 4
                                        ds = objnFG.Consultas(String.Format("Select Nivel04 From cConfiguracionCatalogoContable Where " &
                                                                    "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                                        teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                                        teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                                    Case 5
                                        ds = objnFG.Consultas(String.Format("Select Nivel05 From cConfiguracionCatalogoContable Where " &
                                                                    "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                                        teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                                        teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                                    Case Else
                                        ds = objnFG.Consultas(String.Format("Select Nivel06 From cConfiguracionCatalogoContable Where " &
                                                                    "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                                        teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                                        teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                                End Select
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Crear N1"
                    Try
                        If xtcCC.SelectedTabPageIndex = 1 Then
                            MsgBox("Debe seleccionar la pestaña de Estructura de Catálogo Contable", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Limpiar()
                        Habilitar(False)
                        tCuenta.Enabled = False
                        tCuenta.Text = String.Empty
                        glueCuentaPadre.EditValue = -1
                        glueTCC.EditValue = -1
                        cbeTC.EditValue = ""
                        glueCuentaPadre.Enabled = False
                        ceTransaccional.Checked = False
                        ceTransaccional.Enabled = False
                        teConsecutivo.EditValue = 0
                        teDescripcion.Focus()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Guardar"
                    If Validar() Then
                        Try
                            CargarObjeto()
                            objnCC.acCatalogoContable(objeCC, teConsecutivo.EditValue.ToString)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            Busqueda = objeCC.Cuenta.ToString
                            cargardatos()
                            Limpiar()
                            Habilitar(True)
                            TreeList1.ExpandAll()
                            TreeList1.FocusedNode = TreeList1.FindNodeByFieldValue("Cuenta", Busqueda.ToString)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Trasladar"
                    If Validar() Then
                        Try
                            CargarObjeto()
                            objnCC.acTrasladarCC(objeCC)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            cargardatos()
                            Limpiar()
                            Habilitar(True)
                            'sbCrear.Focus()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Eliminar"
                    If tCuenta.Text <> vbNullString Then
                        Try
                            If MsgBox("¿Esta Seguro que desea Eliminar esta Cuenta: " & tCuenta.Text, vbYesNo, "Por favor elija su opción") = vbYes Then
                                objnCC.dCatalogoContable(IdEmpresa, tCuenta.Text)
                            End If
                            cargardatos()
                            Limpiar()
                            Habilitar(True)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("Debe especificar la Cuenta Contable que desea Remover")
                    End If
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(40, 40, 50, 50)
                    Dim Informe As New xrCatalogoContable() With {.DataSource = objnCC.ImprimirCC(IdEmpresa)}

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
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

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción de la Cuenta Contable es requerida, por favor, ingrese un valor adecuado", vbOKOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf ceRegulada.Checked And teConsecutivo.EditValue = vbNullString Then
            Validar = False
            MsgBox("La Cuenta es Regulada, por tal razón debe especificar el consecutivo de la misma del último nivel", vbOKOnly, "Advertencia")
            teConsecutivo.Focus()
        ElseIf glueTCC.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Cuenta Contable para poder continuar, esto le permitirá al Sistema configurar los Estados Financieros correctamente", vbOKOnly, "Advertencia")
            glueTCC.Focus()
        ElseIf cbeTC.EditValue = String.Empty Or cbeTC.EditValue = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Conversión a Utilizar para la cuenta", vbOKOnly, "Advertencia")
            cbeTC.Focus()
        End If
    End Function

    Private Sub CargarObjeto()
        objeCC.IdEmpresa = IdEmpresa
        objeCC.Cuenta = tCuenta.Text
        objeCC.CuentaPadre = IIf(glueCuentaPadre.EditValue.ToString = "-1", String.Empty, glueCuentaPadre.EditValue.ToString)
        objeCC.Nivel = 0
        objeCC.Descripcion = teDescripcion.Text
        objeCC.Naturaleza = IIf(ceNaturaleza.Checked = True, "D", "A")
        objeCC.Transaccional = ceTransaccional.Checked
        objeCC.Activa = True
        objeCC.Dolarizada = ceDolarizada.Checked
        objeCC.BG = ceBG.Checked
        objeCC.ER = ceER.Checked
        objeCC.IdTipoCuenta = glueTCC.EditValue
        objeCC.TipoConversion = cbeTC.EditValue
        objeCC.Uc = Usuario
        objeCC.Um = Usuario
        objeCC.Regulada = ceRegulada.Checked
        objeCC.RenglonDA = teRenglonDA.EditValue
    End Sub

    Private Sub TreeList1_DoubleClick(sender As Object, e As EventArgs) Handles TreeList1.DoubleClick
        Try
            Limpiar()
            Habilitar(False)

            Dim ds As New DataSet
            Dim node As DevExpress.XtraTreeList.Nodes.TreeListNode

            node = sender.focusednode
            tCuenta.Text = node.GetValue(CuentaC)
            glueCuentaPadre.EditValue = node.GetValue(CuentaP)
            teDescripcion.Text = node.GetValue(colDescripcion)
            If node.GetValue(colNaturaleza) = "A" Then
                ceNaturaleza.Checked = False
            ElseIf node.GetValue(colNaturaleza) = "D" Then
                ceNaturaleza.Checked = True
            End If
            ceDolarizada.Checked = node.GetValue(colDolarizada)
            ceBG.Checked = node.GetValue(colBG)
            ceER.Checked = node.GetValue(colER)
            ceTransaccional.Checked = node.GetValue(colTransaccional)
            ceRegulada.Checked = IIf(IsDBNull(node.GetValue(colRegulada)), False, node.GetValue(colRegulada))
            glueTCC.EditValue = IIf(IsDBNull(node.GetValue(colIdTCC)), -1, node.GetValue(colIdTCC))
            cbeTC.EditValue = IIf(IsDBNull(node.GetValue(colTipoConversion)), "No Aplica", node.GetValue(colTipoConversion))
            teRenglonDA.EditValue = IIf(IsDBNull(node.GetValue(colRenglonDA)), 0, node.GetValue(colRenglonDA))
            teRenglonDA.Enabled = True
            teRenglonDA.Properties.ReadOnly = False

            Select Case node.GetValue(colNivel) + 1
                Case 2
                    ds = objnFG.Consultas(String.Format("Select Nivel02 From cConfiguracionCatalogoContable Where " &
                                                                        "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                    teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                    teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                Case 3
                    ds = objnFG.Consultas(String.Format("Select Nivel03 From cConfiguracionCatalogoContable Where " &
                                                                        "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                    teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                    teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                Case 4
                    ds = objnFG.Consultas(String.Format("Select Nivel04 From cConfiguracionCatalogoContable Where " &
                                                                        "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                    teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                    teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                Case 5
                    ds = objnFG.Consultas(String.Format("Select Nivel05 From cConfiguracionCatalogoContable Where " &
                                                                        "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                    teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                    teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
                Case Else
                    ds = objnFG.Consultas(String.Format("Select Nivel06 From cConfiguracionCatalogoContable Where " &
                                                                        "id_empresa = {0}", IdEmpresa), "LongitudPermitida")
                    teConsecutivo.Properties.MaxLength = ds.Tables(0).Rows(0).Item(0)
                    teConsecutivo.EditValue = StrDup(ds.Tables(0).Rows(0).Item(0), "0")
            End Select
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceRegulada_CheckedChanged(sender As Object, e As EventArgs) Handles ceRegulada.CheckedChanged
        If ceRegulada.Checked Then
            teConsecutivo.Enabled = True
        Else
            teConsecutivo.EditValue = ""
            teConsecutivo.Enabled = False
        End If
    End Sub

    Private Sub xfcCatalogoContable_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            With Me.glueCuentaPadre.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
            cargardatos()
            Habilitar(True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCuentaPadre_Popup(sender As Object, e As EventArgs) Handles glueCuentaPadre.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTCC_Popup(sender As Object, e As EventArgs) Handles glueTCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
