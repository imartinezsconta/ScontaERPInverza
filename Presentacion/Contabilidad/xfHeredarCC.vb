Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfHeredarCC
    Dim objnFG As New nFuncionesGenerales
    Dim objnCC As New nCatalogoContable

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarNivel()
        Dim ds As New DataSet

        ds = objnFG.Consultas("Select Case When Max(Nivel) Is Null Then 0 Else Max(Nivel) End From cCatalogoContable Where id_empresa = " & IdEmpresa, "Nivel")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            seNivel.Enabled = False
            seNivel.Value = 0
        Else
            seNivel.Enabled = True
            seNivel.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Sub CargarEmpresas()
        Dim ds As New DataSet

        ds = objnFG.Consultas("Select id_empresa,razon_social,gerente_general,factor_ir From mseEmpresas Where id_empresa <> " & IdEmpresa, "Empresas")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevEmpresas.Columns.Clear()
            glueEmpresas.Properties.DataSource = ds.Tables(0)
            glueEmpresas.Properties.ValueMember = "id_empresa"
            glueEmpresas.Properties.DisplayMember = "razon_social"
            gluevEmpresas.OptionsView.ColumnAutoWidth = False
            gluevEmpresas.BestFitColumns()
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "No existen más empresas para mostrar")
            Close()
        End If
    End Sub

    Private Sub xfHeredarCC_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarEmpresas()
        CargarNivel()
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial

        With Me.glueEmpresas.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        If glueEmpresas.EditValue = -1 Then
            MsgBox("Debe elegir una empresa donde copiar el contenido del Catálogo", vbOKOnly, "Advertencia")
            glueEmpresas.Focus()
        ElseIf seNivel.Value <= 0 Then
            MsgBox("El nivel para copiar el Catálogo debe ser mayor o igual a 1", vbOKOnly, "Advertencia")
            seNivel.Focus()
        Else
            Try
                objnCC.acHeredarCatalogo(IdEmpresa, glueEmpresas.EditValue, Val(seNivel.Value), Usuario)
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub glueEmpresas_Popup(sender As Object, e As EventArgs) Handles glueEmpresas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class