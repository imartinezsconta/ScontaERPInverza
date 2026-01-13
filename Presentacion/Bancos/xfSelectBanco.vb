Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfSelectBanco
    Dim objnFG As New nFuncionesGenerales


    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,Q1.IdCuenta,Q2.[Nombre Banco],Q1.[Nombre de Cuenta],Q1.NoCuenta,Q1.CuentaContable,Q3.Descripcion As NombreCuenta," &
                                            "Q1.ME as MonedaExtranjera,Q1.SaldoInicial,Q1.NoCheque From bcBancosDetalles As Q1 Inner Join bcBancos As Q2 On Q1.IdBanco = Q2.IdBanco " &
                                            "And Q2.id_empresa = {0} Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0} " &
                                            "Where Q1.id_empresa = {0}", IdEmpresa), "Bancos")
        gluevBanco.Columns.Clear()
        glueBanco.Properties.DataSource = ds.Tables(0)
        glueBanco.Properties.ValueMember = "CuentaContable"
        glueBanco.Properties.DisplayMember = "Nombre Banco"

        gluevBanco.OptionsView.ColumnAutoWidth = False
        gluevBanco.BestFitColumns()
        glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfSelectBanco_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAuxiliares()

        With Me.glueBanco.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub Limpiar()
        glueBanco.EditValue = String.Empty
        tCuentaB.Text = String.Empty
        tCuentaC.Text = String.Empty
        tMoneda.Text = String.Empty
    End Sub

    Private Sub glueBanco_EditValueChanged(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
        tCuentaB.Text = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        CuentaC = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        tCuentaC.Text = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        CuentaB = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        Banco = gluevBanco.GetFocusedRowCellValue("Nombre de Cuenta")
        NombreCuenta = gluevBanco.GetFocusedRowCellValue("NombreCuenta")
        IDBanco = gluevBanco.GetFocusedRowCellValue("IdBanco")
        IdCuenta = gluevBanco.GetFocusedRowCellValue("IdCuenta")
        If gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = True Then
            tMoneda.Text = "DOLARES"
            Moneda = "DOLARES"
        ElseIf gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = False Then
            tMoneda.Text = "CORDOBAS"
            Moneda = "CORDOBAS"
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        CerrarFormulario = False
        Me.Close()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.glueBanco.EditValue = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe Espeificar Cuenta Banacaria")
            Validar = False
            Me.glueBanco.Focus()
        End If
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        If Validar() = True Then
            CerrarFormulario = True
            Me.Close()
        End If
    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class