Imports DevExpress
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns

Public Class xfBancosCuentas
    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nBancos
    Dim objeBancos As New eBancos
    Dim objeBancosDetalle As New eBancosD

    Private Sub xfBancosCuentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Habilitar(True)
        ActualizarAP()
        tEmpresa.EditValue = IdEmpresa
        teRazonSocial.EditValue = RazonSocial
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tID.Text = String.Empty
            tDescripcion.Text = String.Empty
            gvBancosDetalle.Columns.Clear()
            gcBancosDetalle.DataSource = Nothing
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try

    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select IdBanco, [Nombre Banco], Activo, uc, um, fc, fm From bcBancos Where id_empresa = {0}", IdEmpresa), "Bancos")
            If dsm.Tables("Bancos").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select IdBanco,IdCuenta,NoCuenta,[Nombre de Cuenta],CuentaContable,ME,SaldoInicial,Activa " &
                                        "From bcBancosDetalles Where id_empresa = {0}", IdEmpresa), "BancosDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Bancos").Columns("IdBanco"), dsm.Tables("BancosDetalle").Columns("IdBanco"), False)
                gcRegistros.DataSource = dsm.Tables("Bancos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = {0} /*And Transaccional = 1*/ Order By Cuenta", IdEmpresa), "CatalogoContable")
        riglueCC.View.Columns.Clear()
        riglueCC.DataSource = ds.Tables(0)
        riglueCC.ValueMember = "Cuenta"
        riglueCC.DisplayMember = "Descripcion"
        riglueCC.View.OptionsView.ColumnAutoWidth = False
        riglueCC.View.BestFitColumns()
        riglueCC.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal IdBanco As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdCuenta,NoCuenta,[Nombre de Cuenta],CuentaContable,ME,SaldoInicial,Activa," &
                                            "NoCheque From bcBancosDetalles Where id_empresa = {0} And IdBanco = {1}", IdEmpresa, Val(tID.Text)), "BancosDetalle")
        gvBancosDetalle.Columns.Clear()
        gcBancosDetalle.DataSource = ds.Tables(0)
        gvBancosDetalle.Columns("IdCuenta").OptionsColumn.AllowEdit = False
        gvBancosDetalle.Columns("NoCuenta").OptionsColumn.AllowEdit = True
        gvBancosDetalle.Columns("CuentaContable").ColumnEdit = riglueCC
        gvBancosDetalle.Columns("NoCuenta").Width = 130
        gvBancosDetalle.Columns("Nombre de Cuenta").Width = 300

        riteSI.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        riteSI.Mask.EditMask = "n2"
        riteSI.Mask.UseMaskAsDisplayFormat = True

        gvBancosDetalle.Columns("ME").ColumnEdit = riceME
        gvBancosDetalle.Columns("Activa").ColumnEdit = riceActiva
        gvBancosDetalle.Columns("SaldoInicial").ColumnEdit = riteSI
        gvBancosDetalle.Columns("NoCheque").ColumnEdit = riteNoCheque

        gvBancosDetalle.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        tID.Text = "0"
        tDescripcion.Focus()
        CargarDetalle(IdEmpresa, Val(tID.Text))
        teRazonSocial.Text = RazonSocial
        tEmpresa.Text = IdEmpresa
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Try
            MsgBox("Operación Finalizada con éxito", MsgBoxStyle.OkOnly, "Felicidades")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            ActualizarAP()
        Catch ex As Exception
            MsgBox("Advertencia", ex.Message, vbOKOnly)
        End Try
    End Sub

    Private Sub gvBancosDetalle_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvBancosDetalle.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCuenta"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoCuenta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Nombre de Cuenta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("CuentaContable"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("SaldoInicial"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("ME"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Activa"), True)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoCheque"), 0)
    End Sub

    Private Sub gvBancosDetalle_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvBancosDetalle.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "El Nombre del Banco es un campo obligatorio, por favor ingresar información válida")
            Validar = False
            Me.tDescripcion.Focus()
        End If
    End Function

    Private Sub gvBancosDetalle_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvBancosDetalle.RowUpdated
        Try
            If Validar() Then
                objeBancos.IdEmpresa = IdEmpresa
                objeBancos.IdBanco = IIf(tID.Text = vbNullString, 0, Val(tID.Text))
                objeBancos.NombreBanco = tDescripcion.Text
                objeBancos.Activo = ceAutorizado.Checked
                objeBancos.Uc = Usuario
                objeBancos.Um = Usuario

                objeBancosDetalle.IdEmpresa = IdEmpresa
                objeBancosDetalle.IdBanco = IIf(tID.Text = vbNullString, 0, Val(tID.Text))
                objeBancosDetalle.IdCuenta = gvBancosDetalle.GetFocusedRowCellValue("IdCuenta")
                objeBancosDetalle.NoCuenta = gvBancosDetalle.GetFocusedRowCellValue("NoCuenta")
                objeBancosDetalle.NombreCuenta = gvBancosDetalle.GetFocusedRowCellValue("Nombre de Cuenta")
                objeBancosDetalle.CuentaContable = gvBancosDetalle.GetFocusedRowCellValue("CuentaContable")
                objeBancosDetalle.MonedaE = gvBancosDetalle.GetFocusedRowCellValue("ME")
                objeBancosDetalle.SaldoInicial = gvBancosDetalle.GetFocusedRowCellValue("SaldoInicial")
                objeBancosDetalle.Activa = gvBancosDetalle.GetFocusedRowCellValue("Activa")
                objeBancosDetalle.NoCheque = Val(gvBancosDetalle.GetFocusedRowCellValue("NoCheque"))

                objeBancosDetalle.Uc = Usuario
                objeBancosDetalle.Um = Usuario
                objnBancos.acBancos(objeBancos, objeBancosDetalle)
                tID.Text = objeBancos.IdBanco
                CargarDetalle(IdEmpresa, Val(tID.Text))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub gvBancosDetalle_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvBancosDetalle.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim cNoCuenta As GridColumn = Vista.Columns("NoCuenta")
            Dim cNombreCuenta As GridColumn = Vista.Columns("Nombre de Cuenta")
            Dim cCuentaContable As GridColumn = Vista.Columns("CuentaContable")
            Dim cSI As GridColumn = Vista.Columns("SaldoInicial")
            Dim cNoCheque As GridColumn = Vista.Columns("NoCheque")

            Dim vSI As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSI), Double)
            Dim vNoCheque As Double = CType(Vista.GetRowCellValue(e.RowHandle, cNoCheque), Integer)

            If Vista.GetRowCellValue(e.RowHandle, cNoCuenta) = "" Or Vista.GetRowCellValue(e.RowHandle, cNoCuenta) = vbNullString Then
                e.Valid = False
                Vista.SetColumnError(cNoCuenta, "Debe digitar el número de cuenta asociado al banco")
            ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCuentaContable)) Then
                e.Valid = False
                Vista.SetColumnError(cCuentaContable, "Debe seleccionar una cuenta contable transaccional")
            ElseIf Vista.GetRowCellValue(e.RowHandle, cNombreCuenta) = "" Or Vista.GetRowCellValue(e.RowHandle, cNombreCuenta) = vbNullString Then
                e.Valid = False
                Vista.SetColumnError(cCuentaContable, "Debe digitar el Nombre de la Cuenta asociada al Banco")
            ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cSI)) < 0 Then
                e.Valid = False
                Vista.SetColumnError(cSI, "El valor del Saldo Inicial de la Cuenta no puede ser menor que 0")
            ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cNoCheque)) < 0 Then
                e.Valid = False
                Vista.SetColumnError(cNoCheque, "El consecutivo de los números de cheques para esta cuenta no puede ser menor o igual que 0")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCC_Click(sender As Object, e As EventArgs) Handles sbCC.Click
        CargarAuxiliares()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            tDescripcion.Focus()
            tEmpresa.Text = IdEmpresa 'gvRegistros.GetFocusedRowCellValue("id_empresa")
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdBanco")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Nombre Banco")
            ceAutorizado.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
            CargarDetalle(IdEmpresa, Val(tID.Text))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class