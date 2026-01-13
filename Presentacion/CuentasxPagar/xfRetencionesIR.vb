Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfRetencionesIR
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

    Private Sub Habilitar(ByVal Opc As Boolean)
        Try
            gcControles.Enabled = Not Opc
            sbCrear.Enabled = Opc
            sbCancelar.Enabled = Not Opc
            sbImprimir.Enabled = Opc
            sbGuardar.Enabled = Not Opc
            sbSalir.Enabled = Opc
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            teDescripcion.Text = String.Empty
            glueCC.EditValue = -1
            teCodigoDGI.Text = String.Empty
            tePorcentaje.EditValue = "0.00"
            teMontoMinimo.EditValue = "0.00"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfRetencionesIR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)
            teIdE.Text = IdEmpresa
            teRS.Text = RazonSocial

            With Me.glueCC.Properties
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
            objeRet.IdEmpresa = IdEmpresa
            objeRet.IdRetencion = IIf(tID.Text = String.Empty, 0, tID.Text)
            objeRet.CodigoDGI = Val(teCodigoDGI.EditValue)
            objeRet.Descripcion = teDescripcion.Text
            objeRet.Porcentaje = Val(tePorcentaje.EditValue)
            objeRet.MontoMinimo = Val(teMontoMinimo.EditValue)
            objeRet.CuentaContable = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
            objeRet.Efectuadas = ceME.Checked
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
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar la Descripción del Tipo de Ingreso")
            teDescripcion.Focus()
        ElseIf teCodigoDGI.EditValue = vbNullString Then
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

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            Limpiar()
            Habilitar(False)
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Try
            Limpiar()
            Habilitar(True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnRet.spfaRetenciones(objeRet)
                CargarDatos()
                CargarAuxiliares()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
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
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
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

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs) Handles sbProveedor.Click
        Try
            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class