Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfSelectBancoAnticipoCompras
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

        'ds = objnFG.Consultas(String.Format("Select Q1.IdProveedor, Q1.RUC, Q1.[Razon Social], Q1.[Gran Contribuyente], Q1.Contacto As [Cheque a Nombre de], Q1.[CC Credito] As [Cuenta Pasivo], " &
        '                                    "Q2.Descripcion From ciProveedores As Q1 Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[CC Credito] = Q2.Cuenta " &
        '                                    "Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
        ds = objnFG.Consultas(String.Format("Select Q3.TipoProveedor, Q3.IdProveedor, Q1.RUC, Q1.[Razon Social], Q1.[Gran Contribuyente], " &
                                            "Q1.Contacto As [Cheque a Nombre de], Q4.[Cuenta Contable] As [Cuenta Pasivo], " &
                                            "Q2.Descripcion As [Nombre Cuenta] From ciProveedoresClasificacion As Q3 " &
                                            "Inner Join ciProveedores As Q1 On Q3.id_empresa = Q1.id_empresa And Q3.IdProveedor = Q1.IdProveedor " &
                                            "Inner Join ciTipoProveedor AS Q4 On Q3.id_empresa = Q4.id_empresa And Q3.IdTipoProveedor = Q4.IdTipoProveedor " &
                                            "Inner Join cCatalogoContable As Q2 On Q4.id_empresa = Q2.id_empresa And Q4.[Cuenta Contable] = Q2.Cuenta " &
                                            "Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "IdProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfSelectBanco_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAuxiliares()

        With Me.glueBanco.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedor.Properties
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
        ElseIf glueProveedor.EditValue = -1 Then
            MsgBox("Debe seleccionar el Proveedor al cual se le hará el Anticipo para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueProveedor.Focus()
        End If
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        If Validar() Then
            CerrarFormulario = True
            Me.Close()
        End If
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        Try
            If glueProveedor.EditValue <> -1 Then
                IdProveedor = glueProveedor.EditValue
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class