Imports Entidades
Imports Negocio

Public Class xfTipoCuentaContable
    Dim objnFG As New nFuncionesGenerales
    Dim objnTCC As New nmseTipoCuentaContable
    Dim objeTCC As New emseTipoCuentaContable

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdTipoCuenta, Descripcion, SF, ER, uc, um, fc, fm " &
                                            "from mseTipoCuentaContable"), "Descuentos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceSF.Checked = False
        ceER.Checked = False
    End Sub

    Private Sub xfClientesRentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTCC.IdTipoCuenta = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeTCC.Descripcion = teDescripcion.Text
        objeTCC.SF = ceSF.Checked
        objeTCC.ER = ceER.Checked
        objeTCC.Uc = Usuario
        objeTCC.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar el nombre de la Razon Social del Proveedor")
            teDescripcion.Focus()
            'ElseIf tePorcentaje.Text = vbNullString Or Val(tePorcentaje.EditValue) < 0 Then
            '    Validar = False
            '    MsgBox("El Porcentaje asignado al Descuento no puede ser vacío o menor que 0, por favor verifique", vbOKOnly, "Advertencia")
            '    tePorcentaje.Focus()
        End If
    End Function

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        teDescripcion.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnTCC.spmseTipoCuentaContable(objeTCC)
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdTipoCuenta")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceSF.Checked = gvDatos.GetFocusedRowCellValue("SF")
        ceER.Checked = gvDatos.GetFocusedRowCellValue("ER")
        teDescripcion.Focus()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet

    '    ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Transaccional,Naturaleza From cCatalogoContable Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "CC")
    '    gluevCC.Columns.Clear()
    '    gluevCC.OptionsView.ColumnAutoWidth = False
    '    glueCC.Properties.DataSource = ds.Tables(0)
    '    glueCC.Properties.ValueMember = "Cuenta"
    '    glueCC.Properties.DisplayMember = "Descripcion"
    '    glueCC.Properties.PopupFormSize = New Size(400, 200)
    '    glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    'Private Sub sbProveedor_Click(sender As Object, e As EventArgs)
    '    CargarAuxiliares()
    'End Sub
End Class