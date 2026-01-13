Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraBars.Docking2010
Imports System.IO

Partial Public Class xfbcBancosDetalles
    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nBancos
    Dim objeBancos As New eBancos
    Dim objeBancosDetalle As New eBancosD

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tID.Text = String.Empty
            tDescripcion.Text = String.Empty
            gvBancosDetalle.Columns.Clear()
            gcBancosDetalle.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco, 
                                                                [Nombre Banco], 
                                                                Activo, 
                                                                uc, 
                                                                um, 
                                                                fc, 
                                                                fm 
                                                        From bcBancos 
                                                        Where id_empresa = {0}", IdEmpresa), "Bancos")
            If dsm.Tables("Bancos").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco,
                                                                    IdCuenta,
                                                                    NoCuenta,
                                                                    [Nombre de Cuenta],
                                                                    CuentaContable,
                                                                    ME,
                                                                    [Fecha Saldo Inicial],
                                                                    SaldoInicial,
                                                                    NoCheque,
                                                                    Logo,
                                                                    Activa,
                                                                    Coalesce([Visualiza Cotizacion],'0') As [Visualiza Cotizacion],
                                                                    Coalesce(IdCentroCosto,0) AS IdCentroCosto,
                                                                    uc,
                                                                    um,
                                                                    fc,
                                                                    fm
                                                            From bcBancosDetalles 
                                                            Where id_empresa = {0}", IdEmpresa), "BancosDetalle")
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
        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    Descripcion,
                                                    Transaccional 
                                            From cCatalogoContable 
                                            Where id_empresa = {0} Order By Cuenta", IdEmpresa), "CatalogoContable")
        riglueCC.View.Columns.Clear()
        riglueCC.DataSource = ds.Tables(0)
        riglueCC.ValueMember = "Cuenta"
        riglueCC.DisplayMember = "Descripcion"
        riglueCC.View.OptionsView.ColumnAutoWidth = False
        riglueCC.View.BestFitColumns()
        riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("SELECT * 
                                            FROM cCentrosCostos 
                                            WHERE id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
        riglueCentroCosto.View.Columns.Clear()
        riglueCentroCosto.DataSource = ds.Tables(0)
        riglueCentroCosto.ValueMember = "IdCentroCosto"
        riglueCentroCosto.DisplayMember = "Descripcion"
        riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
        rigluevCentroCosto.BestFitColumns()
        riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal IdBanco As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdCuenta,
                                                    NoCuenta,
                                                    [Nombre de Cuenta],
                                                    CuentaContable,
                                                    ME,
                                                    [Fecha Saldo Inicial],
                                                    SaldoInicial,
                                                    Activa,
                                                    NoCheque,
                                                    Logo,
                                                    NULL AS [Agregar Logo],
                                                    NULL AS [Quitar Logo],
                                                    Coalesce([Visualiza Cotizacion],'0') As [Visualiza Cotizacion],
                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                    uc,
                                                    um,
                                                    fc,
                                                    fm
                                            From bcBancosDetalles 
                                            Where id_empresa = {0} And 
                                            IdBanco = {1};",
                            IdEmpresa,
                            Val(tID.EditValue)), "BancosDetalle")
        gvBancosDetalle.Columns.Clear()
        gcBancosDetalle.DataSource = ds.Tables(0)
        gvBancosDetalle.Columns("IdCuenta").OptionsColumn.AllowEdit = False
        gvBancosDetalle.Columns("NoCuenta").OptionsColumn.AllowEdit = True

        gvBancosDetalle.Columns("Logo").OptionsColumn.AllowEdit = True
        gvBancosDetalle.Columns("Logo").ColumnEdit = ripeLogo

        gvBancosDetalle.Columns("Agregar Logo").OptionsColumn.AllowEdit = True
        gvBancosDetalle.Columns("Agregar Logo").ColumnEdit = ribeCargarImagen

        gvBancosDetalle.Columns("Quitar Logo").OptionsColumn.AllowEdit = True
        gvBancosDetalle.Columns("Quitar Logo").ColumnEdit = ribeQuitarImagen

        gvBancosDetalle.Columns("CuentaContable").ColumnEdit = riglueCC
        gvBancosDetalle.Columns("NoCuenta").Width = 130
        gvBancosDetalle.Columns("Nombre de Cuenta").Width = 300

        gvBancosDetalle.Columns("NoCuenta").Width = 130

        riteSI.Mask.MaskType = Mask.MaskType.Numeric
        riteSI.Mask.EditMask = "n2"
        riteSI.Mask.UseMaskAsDisplayFormat = True

        gvBancosDetalle.Columns("ME").ColumnEdit = riceME
        gvBancosDetalle.Columns("Activa").ColumnEdit = riceActiva
        gvBancosDetalle.Columns("Visualiza Cotizacion").ColumnEdit = riceActiva

        rideFecha.Mask.MaskType = Mask.MaskType.DateTime
        rideFecha.Mask.EditMask = "d"
        rideFecha.Mask.UseMaskAsDisplayFormat = True

        gvBancosDetalle.Columns("Fecha Saldo Inicial").ColumnEdit = rideFecha

        gvBancosDetalle.Columns("SaldoInicial").ColumnEdit = riteSI
        gvBancosDetalle.Columns("NoCheque").ColumnEdit = riteNoCheque

        gvBancosDetalle.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
        gvBancosDetalle.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
        gvBancosDetalle.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gvBancosDetalle_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvBancosDetalle.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCuenta"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoCuenta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Nombre de Cuenta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("CuentaContable"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Saldo Inicial"), Now)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("SaldoInicial"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("ME"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Activa"), True)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoCheque"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Logo"), Nothing)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Visualiza Cotizacion"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
    End Sub

    Private Sub gvBancosDetalle_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvBancosDetalle.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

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
                objeBancosDetalle.Fecha = gvBancosDetalle.GetFocusedRowCellValue("Fecha Saldo Inicial")
                objeBancosDetalle.SaldoInicial = gvBancosDetalle.GetFocusedRowCellValue("SaldoInicial")
                objeBancosDetalle.Activa = gvBancosDetalle.GetFocusedRowCellValue("Activa")
                objeBancosDetalle.NoCheque = Val(gvBancosDetalle.GetFocusedRowCellValue("NoCheque"))
                objeBancosDetalle.VisualizaCotizacion = IIf(IsDBNull(gvBancosDetalle.GetFocusedRowCellValue("Visualiza Cotizacion")), False, gvBancosDetalle.GetFocusedRowCellValue("Visualiza Cotizacion"))

                objeBancosDetalle.Logo = IIf(IsDBNull(gvBancosDetalle.GetFocusedRowCellValue("Logo")), Nothing, gvBancosDetalle.GetFocusedRowCellValue("Logo")) 'IIf(Data Is Nothing, Nothing, Data)
                objeBancosDetalle.IdCentroCosto = IIf(UtilizaCC, gvBancosDetalle.GetFocusedRowCellValue("IdCentroCosto"), 0)

                objeBancosDetalle.Uc = Usuario
                objeBancosDetalle.Um = Usuario
                objnBancos.acBancos(objeBancos, objeBancosDetalle)
                tID.Text = objeBancos.IdBanco
                CargarDetalle(IdEmpresa, Val(tID.Text))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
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
            Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

            Dim vSI As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSI), Double)
            Dim vNoCheque As Double = CType(Vista.GetRowCellValue(e.RowHandle, cNoCheque), Integer)
            Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)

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
            ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para este registro")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    tID.Text = "0"
                    tDescripcion.Focus()
                    CargarDetalle(IdEmpresa, Val(tID.Text))
                    teRazonSocial.Text = RazonSocial
                    tEmpresa.Text = IdEmpresa
                'Case "Guardar"
                '    If Validar() Then
                '        ControlesObjeto()
                '        objnCM.spCatalogoMarcas(objeCM)
                '        CargarDatos()
                '        Limpiar()
                '        Habilitar(True)
                '    End If
                Case "Actualizar"
                    CargarAuxiliares()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim ds As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Finalizar"
                    objnFG.EjecutarComando(String.Format("  UPDATE bcBancos
			                                                Set
				                                                [Nombre Banco] = '{2}',
				                                                Activo = '{3}',
				                                                um = '{4}',
				                                                fm = GETDATE()
			                                                Where IdBanco = {0} AND id_empresa = {1};",
                                                         Val(tID.EditValue),
                                                         IdEmpresa,
                                                         tDescripcion.EditValue,
                                                         ceAutorizado.Checked,
                                                         Usuario))
                    MsgBox("Operación Finalizada con éxito", MsgBoxStyle.OkOnly, "Felicidades")
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    ActualizarAP()
                Case "Borrar Cuenta"
                    If MsgBox("¿Esta seguro que desea eliminar este No de Cuenta", vbYesNo, "Escoja por favor") = vbYes Then
                        ds = objnFG.Consultas(String.Format("Select COALESCE(COUNT(*),0) 
                                                             From bcDocumentos 
                                                             Where id_empresa = {0} And 
                                                             IdBanco = {1} And 
                                                             IdCuenta = {2};", IdEmpresa,
                                                                               Val(tID.EditValue),
                                                                               gvBancosDetalle.GetFocusedRowCellValue("IdCuenta")), "BorraCuenta")
                        If ds.Tables(0).Rows(0).Item(0) > 0 Then
                            MsgBox("Esta Cuenta de Banco no puede ser eliminada porque tiene transacciones asociadas", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            objnFG.EjecutarComando(String.Format("Delete From bcBancosDetalles 
                                                                  Where id_empresa = {0} And 
                                                                  IdBanco = {1} And IdCuenta = {2};", IdEmpresa,
                                                                                                     Val(tID.EditValue),
                                                                                                     gvBancosDetalle.GetFocusedRowCellValue("IdCuenta")))
                            CargarDetalle(IdEmpresa, Val(tID.Text))
                            CargarAuxiliares()
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcBancosDetalles_Load(sender As Object, e As EventArgs) Handles Me.Load
        Habilitar(True)
        ActualizarAP()

        With Me.riglueCC
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueCentroCosto
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        tEmpresa.EditValue = IdEmpresa
        teRazonSocial.EditValue = RazonSocial
    End Sub

    Private Sub ribeCargarImagen_Click(sender As Object, e As EventArgs) Handles ribeCargarImagen.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            ripeLogo.Appearance.Image = Image.FromFile(Buscar.FileName)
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
                    objeBancosDetalle.Fecha = gvBancosDetalle.GetFocusedRowCellValue("Fecha Saldo Inicial")
                    objeBancosDetalle.SaldoInicial = gvBancosDetalle.GetFocusedRowCellValue("SaldoInicial")
                    objeBancosDetalle.Activa = gvBancosDetalle.GetFocusedRowCellValue("Activa")
                    objeBancosDetalle.NoCheque = Val(gvBancosDetalle.GetFocusedRowCellValue("NoCheque"))
                    objeBancosDetalle.VisualizaCotizacion = gvBancosDetalle.GetFocusedRowCellValue("Visualiza Cotizacion")

                    Dim Data() As Byte
                    If Not ripeLogo.Appearance.Image Is Nothing Then
                        Dim ms As New MemoryStream
                        ripeLogo.Appearance.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                        Data = ms.ToArray
                    Else
                        Data = Nothing
                    End If
                    objeBancosDetalle.Logo = IIf(Data Is Nothing, Nothing, Data)

                    objeBancosDetalle.Uc = Usuario
                    objeBancosDetalle.Um = Usuario
                    objnBancos.acBancos(objeBancos, objeBancosDetalle)
                    tID.Text = objeBancos.IdBanco
                    CargarDetalle(IdEmpresa, Val(tID.Text))
                    CargarAuxiliares()
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub ribeQuitarImagen_Click(sender As Object, e As EventArgs) Handles ribeQuitarImagen.Click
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
                objeBancosDetalle.Fecha = gvBancosDetalle.GetFocusedRowCellValue("Fecha Saldo Inicial")
                objeBancosDetalle.SaldoInicial = gvBancosDetalle.GetFocusedRowCellValue("SaldoInicial")
                objeBancosDetalle.Activa = gvBancosDetalle.GetFocusedRowCellValue("Activa")
                objeBancosDetalle.NoCheque = Val(gvBancosDetalle.GetFocusedRowCellValue("NoCheque"))

                Dim Data() As Byte
                Data = Nothing
                objeBancosDetalle.Logo = Data

                objeBancosDetalle.Uc = Usuario
                objeBancosDetalle.Um = Usuario
                objnBancos.acBancos(objeBancos, objeBancosDetalle)
                tID.Text = objeBancos.IdBanco
                CargarDetalle(IdEmpresa, Val(tID.Text))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("El Nombre del Banco es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        End If
    End Function
End Class
