Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Partial Public Class xfEditarDetallePrestamo
    Dim objnFG As New nFuncionesGenerales
    Public IdPrestamo As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfEditarDetallePrestamo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarDatos(IdPrestamo)
    End Sub

    Public Sub cargarDatos(IdPrestamo As Integer)

        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                    SELECT	dcp.IdPrestamo, 
		                    dcp.IdDeduccion, 
                            dd.Descripcion As [Deduccion],
		                    dcp.IdEmpleado,
		                    dc.[Nombre Completo], 
		                    dcp.IdTipoPrestamo, 
                            dtp.Descripcion As [Tipo Prestamo],
      	                    dcp.TipoCuota, 
      	                    dcp.[Fecha Prestamo],
      	                    dcp.[Monto Prestamo], 
      	                    dcp.[Cantidad Cuotas], 
      	                    dcp.Moneda,
      	                    dcpp.Id, 
      	                    dcpp.[Fecha Pago],
      	                    dcpp.[Monto Pagado],
      	                    dcpp.[Monto Cuota],
                            (
      		                    dcp.[Monto Prestamo] - 
      		                    (
      			                    SELECT COALESCE(SUM(dcpp2.[Monto Pagado]),0)
      			                    FROM dhColaboradorPrestamoPagos AS dcpp2
      			                    WHERE dcpp2.id_empresa = dcp.id_empresa AND 
      			                    dcpp2.IdPrestamo = dcp.IdPrestamo
      		                    )	
      	                    ) AS [Saldo Prestamo],
                            dcp.[Monto Cuotas]
                    FROM dhColaboradorPrestamo AS dcp
                    INNER JOIN dhDeducciones AS dd ON
                        dd.id_empresa = dcp.id_empresa AND
                        dd.IdDeduccion = dcp.IdDeduccion
                    INNER JOIN dhTiposPrestamo AS dtp ON
                        dtp.id_empresa = dcp.id_empresa AND
                        dtp.IdTipoPrestamo = dcp.IdTipoPrestamo
                    INNER JOIN dhColaborador AS dc ON 
	                    dc.id_empresa = dcp.id_empresa AND 
	                    dc.IdEmpleado = dcp.IdEmpleado
                    INNER JOIN dhColaboradorPrestamoPagos AS dcpp ON 
	                    dcpp.id_empresa = dcp.id_empresa AND 
	                    dcpp.IdPrestamo = dcp.IdPrestamo AND 
	                    dcpp.IdEmpleado = dcp.IdEmpleado
                    WHERE dcpp.id_empresa = {0} AND 
                    dcpp.IdPrestamo = {1};", IdEmpresa, IdPrestamo), "CC")

            gcvDetallePrestamo.Columns.Clear()
            gcDetallePrestamo.DataSource = ds.Tables(0)

            gcvDetallePrestamo.BestFitColumns()

            riteMontoCuota.Mask.MaskType = Mask.MaskType.Numeric
            riteMontoCuota.EditFormat.FormatType = Utils.FormatType.Numeric
            riteMontoCuota.EditFormat.FormatString = "n2"
            riteMontoCuota.DisplayFormat.FormatType = Utils.FormatType.Numeric
            riteMontoCuota.DisplayFormat.FormatString = "n2"
            riteMontoCuota.Mask.EditMask = "n2"

            gcvDetallePrestamo.Columns("Monto Cuota").ColumnEdit = riteMontoCuota

            gcvDetallePrestamo.Columns("IdPrestamo").Visible = False
            gcvDetallePrestamo.Columns("IdDeduccion").Visible = False
            gcvDetallePrestamo.Columns("IdTipoPrestamo").Visible = False
            gcvDetallePrestamo.Columns("TipoCuota").Visible = False
            gcvDetallePrestamo.Columns("IdEmpleado").Visible = False
            gcvDetallePrestamo.Columns("Nombre Completo").Visible = False
            gcvDetallePrestamo.Columns("Monto Prestamo").Visible = False
            gcvDetallePrestamo.Columns("Fecha Prestamo").Visible = False
            gcvDetallePrestamo.Columns("Deduccion").Visible = False
            gcvDetallePrestamo.Columns("Tipo Prestamo").Visible = False
            gcvDetallePrestamo.Columns("Saldo Prestamo").Visible = False
            gcvDetallePrestamo.Columns("Cantidad Cuotas").Visible = False
            gcvDetallePrestamo.Columns("Moneda").Visible = False
            gcvDetallePrestamo.Columns("Monto Cuotas").Visible = False

            teIdPrestamo.EditValue = ds.Tables(0).Rows(0).Item(0)
            teDeduccion.EditValue = ds.Tables(0).Rows(0).Item(2)
            teIdColaborador.EditValue = ds.Tables(0).Rows(0).Item(3)
            teNombreCompleto.EditValue = ds.Tables(0).Rows(0).Item(4)
            teTipoPrestamo.EditValue = ds.Tables(0).Rows(0).Item(6)
            deFechaPrestamo.EditValue = ds.Tables(0).Rows(0).Item(8)
            teTipoCuota.EditValue = ds.Tables(0).Rows(0).Item(7)
            teMoneda.EditValue = ds.Tables(0).Rows(0).Item(11)
            teMontoPrestamo.EditValue = ds.Tables(0).Rows(0).Item(9)
            teSaldoPrestamo.EditValue = ds.Tables(0).Rows(0).Item(16)
            teMontoCuotas.EditValue = ds.Tables(0).Rows(0).Item(17)

            gcvDetallePrestamo.Columns("Id").OptionsColumn.AllowEdit = False
            gcvDetallePrestamo.Columns("Fecha Pago").OptionsColumn.AllowEdit = False
            gcvDetallePrestamo.Columns("Monto Pagado").OptionsColumn.AllowEdit = False
            gcvDetallePrestamo.Columns("Monto Cuota").OptionsColumn.AllowEdit = True

            gcvDetallePrestamo.OptionsView.ColumnAutoWidth = False
            gcvDetallePrestamo.BestFitColumns()
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub gcvDetallePrestamo_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gcvDetallePrestamo.RowUpdated
        Try
            If gcvDetallePrestamo.GetFocusedRowCellValue("Monto Pagado") = 0 Then
                objnFG.EjecutarComando(String.Format("  
                                                        Declare @Error  NVARCHAR(4000);

                                                        Begin Tran
                                                        Begin Try
                                                            Update dhColaboradorPrestamoPagos
                                                            Set
                                                                [Monto Cuota] = {0}
                                                            Where id_empresa = {1} And
                                                            IdPrestamo = {2} And
                                                            IdEmpleado = {3} And
                                                            Id = {4};

                                                            Update dhColaboradorPrestamo
                                                            Set
                                                                [Monto Prestamo] =  (
                                                                                        SELECT COALESCE(SUM(dcpp2.[Monto Cuota]),0)
      			                                                                        FROM dhColaboradorPrestamoPagos AS dcpp2
      			                                                                        WHERE dcpp2.id_empresa = {1} AND 
      			                                                                        dcpp2.IdPrestamo = {2}
                                                                                    )
                                                            Where id_empresa = {1} And 
                                                            IdPrestamo = {2} And
                                                            IdEmpleado = {3};

                                                            Commit Tran
                                                        End Try
                                                        Begin Catch
                                                            Set @Error = Error_Message()
                                                            Raiserror(@Error,16,1)
                                                            RollBack Tran
                                                        End Catch
                                                    ", gcvDetallePrestamo.GetFocusedRowCellValue("Monto Cuota"),
                                                       IdEmpresa,
                                                       Val(teIdPrestamo.EditValue),
                                                       Val(teIdColaborador.EditValue),
                                                       gcvDetallePrestamo.GetFocusedRowCellValue("Id")))
            End If
            cargarDatos(IdPrestamo)
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try

    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As EventArgs) Handles WindowsUIButtonPanel1.Click
        gcvDetallePrestamo.PostEditor() 'save the cell value to a data source
        gcvDetallePrestamo.UpdateCurrentRow() 'update the row and raise the RowUpdated event
        Dispose()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gcvIngresoPorDepartamento_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gcvDetallePrestamo.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gcvDetallePrestamo_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gcvDetallePrestamo.ValidateRow
        'Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)

        Dim Vista As GridView = CType(sender, GridView)
        Dim cMontoC As GridColumn = Vista.Columns("Monto Cuota")
        Dim cMontoP As GridColumn = Vista.Columns("Monto Pagado")

        Dim vMontoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cMontoC), Double)
        Dim vMontoP As Double = CType(Vista.GetRowCellValue(e.RowHandle, cMontoP), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cMontoP)) > 0 Then
            e.Valid = False
            Vista.SetColumnError(cMontoC, "Esta cuota no puede ser modificada porque ya tiene relacionado algún pago, por favor verifique para poder continuar")
        End If
    End Sub
End Class
