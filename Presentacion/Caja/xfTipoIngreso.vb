Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfTipoIngreso
    Dim objnFG As New nFuncionesGenerales
    Dim objnTipoIngreso As New ncaTipoIngreso
    Dim objeTipoIngreso As New ecaTipoIngreso


    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select [Id Tipo Ingreso], Descripcion, uc, um, fc, fm from [caTipo Ingreso] " &
                                  "Where id_empresa = {0}", IdEmpresa), "TipoIngreso")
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
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfTipoIngreso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            objeTipoIngreso.IdEmpresa = IdEmpresa
            objeTipoIngreso.IdTipoIngreso = IIf(tID.Text = String.Empty, 0, tID.Text)
            objeTipoIngreso.Descripcion = teDescripcion.Text
            objeTipoIngreso.CuentaCredito = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
            objeTipoIngreso.Uc = Usuario
            objeTipoIngreso.Um = Usuario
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
                objnTipoIngreso.CaTipoIngreso(objeTipoIngreso)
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
            tID.Text = gvDatos.GetFocusedRowCellValue("Id Tipo Ingreso")
            teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            glueCC.EditValue = gvDatos.GetFocusedRowCellValue("CC Haber")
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

            ds = objnFG.Consultas("Select Cuenta,Descripcion,Nivel,Naturaleza From cCatalogoContable", "CC")
            gluevCC.Columns.Clear()
            gluevCC.OptionsView.ColumnAutoWidth = False
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            glueCC.Properties.PopupFormSize = New Size(400, 200)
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