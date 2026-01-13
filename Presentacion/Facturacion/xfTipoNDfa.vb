Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfTipoNDfa
    Dim objnFG As New nFuncionesGenerales
    Dim objnTipoNDfa As New nfaTipoND
    Dim objeTipoNDfa As New efaTipoND

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * from faTiposNotasDebito where id_empresa = {0}", IdEmpresa), "TiposND")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where Id_Empresa = '{0}' Order By Cuenta", IdEmpresa), "CatalogoContable")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc

    End Sub

    Private Sub Limpiar()
        tID.Text = "0"
        tDescripcion.Text = String.Empty
        glueCC.EditValue = -1
        ceRevierteIVA.Checked = False
        ceGeneraEntrada.Checked = False
    End Sub

    Private Sub xfTipoNDfa_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeTipoNDfa.IdEmpresa = IdEmpresa
        objeTipoNDfa.IdTipoND = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeTipoNDfa.Descripcion = tDescripcion.Text
        objeTipoNDfa.CuentaContable = glueCC.EditValue.ToString
        objeTipoNDfa.RevierteIVA = ceRevierteIVA.Checked
        objeTipoNDfa.GeneraEntrada = ceGeneraEntrada.Checked
        objeTipoNDfa.Uc = Usuario
        objeTipoNDfa.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción del Tipo de Nota de Débito es de carácter obligatorio ingresarlo", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Se debe Seleccionar la Cuenta Contable asociada al Tipo de Nota de Débito", vbOKOnly, "Advertencia")
            glueCC.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdTipoND")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        ceRevierteIVA.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Revierte IVA")), False, gvDatos.GetFocusedRowCellValue("Revierte IVA"))
        ceGeneraEntrada.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Genera Entrada")), False, gvDatos.GetFocusedRowCellValue("Genera Entrada"))
        tDescripcion.Focus()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs)

        'Informe.DataSource = Nothing
        'Informe.DataSource = objnTD.ImprimirDocumentos

        'If Informe.RowCount > 0 Then
        '    Dim Reporte As New xfReportes
        '    Informe.Margins = Margenes
        '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '    Informe.CreateDocument()
        '    Reporte.WindowState = FormWindowState.Maximized
        '    DialogodeEspera.Close()
        '    Reporte.ShowDialog()
        'Else
        '    DialogodeEspera.Close()
        '    msgbox("No hay datos que imprimir")
        'End If
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_CloseUp(sender As Object, e As DevExpress.XtraEditors.Controls.CloseUpEventArgs) Handles glueCC.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tID.EditValue = "0"
                    tDescripcion.Focus()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTipoNDfa.spfaTiposNotasDebito(objeTipoNDfa)
                            CargarDatos()
                            MsgBox("El Registro se guardó correctamente", vbOKOnly, "Felicidades")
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
                    Dim Margenes As New Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrTipoDocumento
                Case "Salir"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
End Class