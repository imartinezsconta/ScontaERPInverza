Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Public Class xfRetencionesIRAlcaldia
    Dim objnFG As New nFuncionesGenerales
    Dim objnRet As New nfaRetenciones
    Dim objeRet As New efaRetenciones

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select * from faRetenciones " &
                                  "Where id_empresa = {0}", IdEmpresa), "Retenciones")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        teDescripcion.Text = String.Empty
        glueCC.EditValue = -1
        teCodigoDGI.Text = String.Empty
        tePorcentaje.EditValue = "0.00"
        'tePorcentajeA.EditValue = "0.0000"
        'tePorcentajeV.EditValue = "0.0000"
        teMontoMinimo.EditValue = "0.00"
        ceME.Checked = False
        ceAlcaldia.Checked = False
    End Sub

    Private Sub CargarObjeto()
        Try
            objeRet.IdEmpresa = IdEmpresa
            objeRet.IdRetencion = IIf(tID.Text = String.Empty, 0, tID.Text)
            objeRet.CodigoDGI = Val(teCodigoDGI.EditValue)
            objeRet.Descripcion = teDescripcion.Text
            objeRet.Porcentaje = Val(tePorcentaje.EditValue)
            objeRet.MontoMinimo = Val(teMontoMinimo.EditValue)
            objeRet.CuentaContable = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
            objeRet.Efectuadas = ceME.Checked
            objeRet.Alcaldia = ceAlcaldia.Checked
            objeRet.PorcentajeA = Val(tePorcentajeA.EditValue)
            objeRet.PorcentajeV = Val(tePorcentajeV.EditValue)
            objeRet.uc = Usuario
            objeRet.um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la Descripción del Tipo de Ingreso", vbOKOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf (teCodigoDGI.EditValue = vbNullString Or Val(teCodigoDGI.EditValue) = 0) And ceAlcaldia.Checked = False Then
            Validar = False
            MsgBox("Debe ingresar el Código equivalente de la DGI a la retención", vbOKOnly, "Advertencia")
            teCodigoDGI.Focus()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada a la Retención para continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        ElseIf Val(tePorcentaje.EditValue) <= 0 Then
            Validar = False
            MsgBox("No se puede configurar el % de la retención en 0, por favor verifique y corrija", vbOKOnly, "Advertencia")
            tePorcentaje.Focus()
        ElseIf Val(teMontoMinimo.EditValue) <= 0 Then
            Validar = False
            MsgBox("El valor del monto mínimo para la retención no puede ser menor o igual a 0, por favor verifique y corrija", vbOKOnly, "Advertencia")
            teMontoMinimo.Focus()
        End If
    End Function

    Private Sub xfRetencionesIRAlcaldia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Naturaleza From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "CC")
            gluevCC.Columns.Clear()
            gluevCC.OptionsView.ColumnAutoWidth = False
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    teDescripcion.Focus()
                Case "Guardar"
                    If Validar() Then
                        CargarObjeto()
                        objnRet.spfaRetenciones(objeRet)
                        CargarDatos()
                        CargarAuxiliares()
                        Limpiar()
                        Habilitar(True)
                        wuiBotones.Buttons(1).Properties.Enabled = True
                    End If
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

    Private Sub ceAlcaldia_CheckedChanged(sender As Object, e As EventArgs) Handles ceAlcaldia.CheckedChanged
        If ceAlcaldia.Checked Then
            ceME.Checked = False
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            tID.Text = gvDatos.GetFocusedRowCellValue("IdRetencion")
            teCodigoDGI.Text = gvDatos.GetFocusedRowCellValue("CodigoDGI")
            teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            tePorcentaje.EditValue = gvDatos.GetFocusedRowCellValue("Porcentaje")
            glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
            teMontoMinimo.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Monto Minimo")), 0, gvDatos.GetFocusedRowCellValue("Monto Minimo"))
            ceME.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Efectuadas")), False, gvDatos.GetFocusedRowCellValue("Efectuadas"))
            ceAlcaldia.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Alcaldia")), False, gvDatos.GetFocusedRowCellValue("Alcaldia"))
            tePorcentajeA.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Porcentaje Aplicado")), False, gvDatos.GetFocusedRowCellValue("Porcentaje Aplicado"))
            tePorcentajeV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Porcentaje Visual")), False, gvDatos.GetFocusedRowCellValue("Porcentaje Visual"))
            wuiBotones.Buttons(1).Properties.Enabled = False
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
