Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports Negocio

Partial Public Class xfConfiguraDepartamentoIngreso
    Dim objnFG As New nFuncionesGenerales
    Public idDepartamento As Integer
    Public departamento As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfConfiguraDepartamentoIngreso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lcTitulo.Text = "Configurar Cuentas (DEPARTAMENTO " + departamento + ")"
        cargarCuenta()

        With Me.riglueCentroCosto
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub cargarDatosIngreso()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("   INSERT INTO dhDepartamentosIngresos
                                                    (
	                                                    id_empresa,
	                                                    IdDepartamento,
	                                                    IdIngreso,
	                                                    [Cuenta Contable],
	                                                    Activo,
                                                        IdCentroCosto,
	                                                    uc,
	                                                    um,
	                                                    fc,
	                                                    fm
                                                    )
                                                    SELECT
	                                                    di.id_empresa,
	                                                    dd.IdDepartamento,
	                                                    di.IdIngreso,
	                                                    '' AS [Cuenta Contable],
	                                                    1,
                                                        0 As IdCentroCosto,
	                                                    '{2}',
	                                                    NULL,
	                                                    GETDATE(),
	                                                    NULL 
                                                    FROM dhIngresos AS di
                                                    JOIN dhDepartamentos AS dd ON 
	                                                    dd.id_empresa = di.id_empresa
                                                    WHERE di.IdIngreso NOT IN 
							                                                    (
								                                                    SELECT	ddi.IdIngreso
								                                                    FROM dhDepartamentosIngresos AS ddi
								                                                    WHERE ddi.id_empresa = di.id_empresa AND 
								                                                    ddi.IdIngreso = di.IdIngreso	
							                                                    );
                                                                                                        
                                                    Select  din.IdDepartamento As Departamento,
                                                            ing.IdIngreso As Ingreso,
	                                                        ing.descripcion As Descripción,
	                                                        din.[Cuenta Contable],
                                                            din.IdCentroCosto
                                                    From dhDepartamentosIngresos As din
                                                    Right Join dhIngresos As ing On 
                                                        din.id_empresa = ing.id_empresa And 
                                                        din.IdIngreso = ing.idIngreso
                                                    Where din.id_empresa = {0} 
	                                                And IdDepartamento = {1}", IdEmpresa, idDepartamento, Usuario), "Cat")
            gcvIngresoPorDepartamento.Columns.Clear()
            gcIngresoPorDepartamento.DataSource = ds.Tables(0)
            gcvIngresoPorDepartamento.BestFitColumns()
            gcvIngresoPorDepartamento.Columns("Departamento").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Ingreso").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Descripción").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Cuenta Contable").ColumnEdit = glueCC

            gcvIngresoPorDepartamento.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
            gcvIngresoPorDepartamento.Columns("IdCentroCosto").Width = 90
            gcvIngresoPorDepartamento.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gcvIngresoPorDepartamento.Columns("Departamento").Visible = False
            gcvIngresoPorDepartamento.Columns("Ingreso").Visible = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarDatosDeduccion()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                                                    INSERT INTO dhDepartamentosDeducciones
                                                    (
	                                                    id_empresa,
	                                                    IdDepartamento,
	                                                    IdDeduccion,
	                                                    [Cuenta Contable],
	                                                    Activo,
                                                        IdCentroCosto,
	                                                    uc,
	                                                    um,
	                                                    fc,
	                                                    fm
                                                    )
                                                    SELECT
	                                                    dd.id_empresa,
	                                                    dd2.IdDepartamento,
	                                                    dd.IdDeduccion,
	                                                    '' AS [Cuenta Contable],
	                                                    1,
                                                        0 As IdCentroCosto,
	                                                    '{2}',
	                                                    NULL,
	                                                    GETDATE(),
	                                                    NULL 
                                                    FROM dhDeducciones AS dd
                                                    JOIN dhDepartamentos AS dd2 ON 
	                                                    dd2.id_empresa = dd.id_empresa
                                                    WHERE dd.IdDeduccion NOT IN 
							                                                    (
								                                                    SELECT	ddd.IdDeduccion
								                                                    FROM dhDepartamentosDeducciones AS ddd
								                                                    WHERE ddd.id_empresa = dd.id_empresa AND 
								                                                    ddd.IdDeduccion = dd.IdDeduccion	
							                                                    );

                                                    Select  din.IdDepartamento As Departamento,
                                                            ing.IdDeduccion As Deducción,
	                                                        ing.descripcion As Descripción,
	                                                        din.[Cuenta Contable],
                                                            din.IdCentroCosto
                                                    From [dbo].[dhDepartamentosDeducciones] As din
                                                    Right Join dhDeducciones As ing on 
                                                        din.id_empresa = ing.id_empresa And 
                                                        ing.IdDeduccion = din.IdDeduccion
                                                    Where din.id_empresa = {0} 
	                                                And idDepartamento = {1}", IdEmpresa, idDepartamento, Usuario), "Cat")
            gcvIngresoPorDepartamento.Columns.Clear()
            gcIngresoPorDepartamento.DataSource = ds.Tables(0)
            gcvIngresoPorDepartamento.BestFitColumns()
            gcvIngresoPorDepartamento.Columns("Departamento").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Deducción").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Descripción").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Cuenta Contable").ColumnEdit = glueCC

            gcvIngresoPorDepartamento.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
            gcvIngresoPorDepartamento.Columns("IdCentroCosto").Width = 90
            gcvIngresoPorDepartamento.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gcvIngresoPorDepartamento.Columns("Departamento").Visible = False
            gcvIngresoPorDepartamento.Columns("Deducción").Visible = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarCuenta()

        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("
                    Select Cuenta,
                        Descripcion,
                        Naturaleza,
                        Nivel,
                        Transaccional 
                    From cCatalogoContable Where Activa = 1 and id_empresa = {0}", IdEmpresa), "CC")
            glueCC.View.Columns.Clear()
            glueCC.DataSource = ds.Tables("CC")
            glueCC.ValueMember = "Cuenta"
            glueCC.DisplayMember = "Descripcion"
            glueCC.View.OptionsView.ColumnAutoWidth = False
            glueCC.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            riglueCentroCosto.View.Columns.Clear()
            riglueCentroCosto.DataSource = ds.Tables(0)
            riglueCentroCosto.ValueMember = "IdCentroCosto"
            riglueCentroCosto.DisplayMember = "Descripcion"
            riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
            rigluevCentroCosto.BestFitColumns()
            riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub gcvIngresoPorDepartamento_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gcvIngresoPorDepartamento.RowUpdated
        Try
            Dim rowView As DataRowView = (TryCast(glueCC.GetRowByKeyValue(gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cuenta Contable")), DataRowView))
            Dim value As Boolean = rowView.Row("Transaccional")
            Dim tipoOperacion As String = cbTipoOperacion.Text

            If value Then

                If cbTipoOperacion.SelectedIndex <> -1 Then
                    If tipoOperacion = "Ingreso" Then
                        actualizaIngreso()
                    Else
                        actualizaDeduccion()
                    End If
                End If
            Else
                MsgBox("La cuenta no es transaccional", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
                Return
            End If

        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try

    End Sub

    Private Sub actualizaIngreso()
        objnFG.Consultas(String.Format("
                        Update dhDepartamentosIngresos
                        Set 
                            [Cuenta Contable] = '{0}',
                            IdCentroCosto = {4}
                        Where id_empresa = {1}
	                    And IdDepartamento = {2}
	                    And IdIngreso = {3}",
        gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cuenta Contable"),
        IdEmpresa,
        idDepartamento,
        gcvIngresoPorDepartamento.GetFocusedRowCellValue("Ingreso"),
        IIf(UtilizaCC, gcvIngresoPorDepartamento.GetFocusedRowCellValue("IdCentroCosto"), 0)), "CC")

        cargarDatosIngreso()
    End Sub

    Private Sub actualizaDeduccion()
        objnFG.Consultas(String.Format("
                        Update dhDepartamentosDeducciones
                        Set 
                            [Cuenta Contable] = '{0}',
                            IdCentroCosto = {4}
                        Where id_empresa = {1}
	                    And IdDepartamento = {2}
	                    And IdDeduccion = {3}",
        gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cuenta Contable"),
        IdEmpresa,
        idDepartamento,
        gcvIngresoPorDepartamento.GetFocusedRowCellValue("Deducción"),
        IIf(IsDBNull(gcvIngresoPorDepartamento.GetFocusedRowCellValue("IdCentroCosto")), 0, gcvIngresoPorDepartamento.GetFocusedRowCellValue("IdCentroCosto"))), "CC")

        cargarDatosDeduccion()
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As EventArgs) Handles WindowsUIButtonPanel1.Click
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("   SELECT	COALESCE(COUNT(ddi.IdIngreso),0)
                                                FROM dhDepartamentosIngresos AS ddi
                                                WHERE ddi.id_empresa = {0} AND 
                                                (ddi.IdCentroCosto  = 0 OR ddi.IdCentroCosto IS NULL) AND
                                                ddi.IdDepartamento = {1}
                                                UNION ALL
                                                SELECT	COALESCE(COUNT(ddd.IdDeduccion),0)
                                                FROM dhDepartamentosDeducciones AS ddd
                                                WHERE ddd.id_empresa = {0} AND 
                                                (ddd.IdCentroCosto = 0 OR ddd.IdCentroCosto IS NULL) AND
                                                ddd.IdDepartamento = {1}",
                                            IdEmpresa,
                                            idDepartamento), "VCC")

        If UtilizaCC And ds.Tables(0).Rows(0).Item(0) > 0 Then
            MsgBox("No se puede cerrar la pantalla porque esta empresa tiene configurado el uso de Centros de Costos, por favor marque los centros de costos para continuar", vbOKOnly, "Advertencia")
            Exit Sub
        ElseIf UtilizaCC And ds.Tables(0).Rows(1).Item(0) > 0 Then
            MsgBox("No se puede cerrar la pantalla porque esta empresa tiene configurado el uso de Centros de Costos, por favor marque los centros de costos para continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        gcvIngresoPorDepartamento.PostEditor() 'save the cell value to a data source
        gcvIngresoPorDepartamento.UpdateCurrentRow() 'update the row and raise the RowUpdated event
        Dispose()
    End Sub

    Private Sub cbTipoOperacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTipoOperacion.SelectedIndexChanged
        Dim value As String = cbTipoOperacion.Text

        If cbTipoOperacion.SelectedIndex <> -1 Then
            If value = "Ingreso" Then
                cargarDatosIngreso()
            Else
                cargarDatosDeduccion()
            End If
        End If
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gcvIngresoPorDepartamento_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gcvIngresoPorDepartamento.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gcvIngresoPorDepartamento_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gcvIngresoPorDepartamento.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)

        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")
        Dim vIdCC As Integer '= CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)

        If IsDBNull(Vista.GetRowCellValue(e.RowHandle, cIdCC)) Then
            vIdCC = 0
        Else
            vIdCC = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
            If UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
            End If
        End If
    End Sub
End Class
