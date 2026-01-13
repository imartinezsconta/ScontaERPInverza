Imports System.IO
Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Partial Public Class xfTrasladosInv
    Dim objnFG As New nFuncionesGenerales
    Dim objeT As New eTraslados
    Dim objeTD As New eTrasladosDetalle
    Dim objnT As New nTraslados
    Dim Crear As Boolean = False

    Dim ritCantidad As New Repository.RepositoryItemTextEdit
    Dim ritCosto As New Repository.RepositoryItemTextEdit

    Dim bER As Boolean

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("    SET DATEFORMAT DMY; 
                                                            Select  Q1.IdTraslado,
                                                                    Q1.Fecha,
                                                                    Q1.Descripcion,
                                                                    Q1.IdBodegaOrigen,
                                                                    Q1.[Responsable Bodega Origen],
                                                                    Q1.IdBodegaDestino,
                                                                    Q1.[Responsable Bodega Destino],
                                                                    Q1.Aplicado,
                                                                    Q1.Anulado,
                                                                    Q1.[Anulado Por],
                                                                    Q1.[Fecha Anulacion],
                                                                    Q1.uc,
                                                                    Q1.um,
                                                                    Q1.fc,
                                                                    Q1.fm 
                                                            From ciTraslados As Q1 
                                                            Where Q1.Fecha >= '{0}' And 
                                                            Q1.Fecha <= '{1}' And 
                                                            Q1.id_empresa = {2} 
                                                            Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Traslados")
            If dsm.Tables("Traslados").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdTraslado,
                                                                    [Codigo Alterno],
                                                                    Id,
                                                                    [Unidad Medida],
                                                                    Cantidad,
                                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                                    Aplicado 
                                                            From ciTrasladosDetalle
                                                            where id_empresa = {0}", IdEmpresa), "TrasladosDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Traslados").Columns("IdTraslado"), dsm.Tables("TrasladosDetalle").Columns("IdTraslado"), False)
                gcRegistros.DataSource = dsm.Tables("Traslados")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfTrasladosInv_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Me.glueBD.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueBodegaM.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        CargarAP()
        ActualizarAP()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Bodegas")
        gluevBodegaM.Columns.Clear()
        glueBodegaM.Properties.DataSource = ds.Tables(0)
        glueBodegaM.Properties.ValueMember = "IdBodega"
        glueBodegaM.Properties.DisplayMember = "Descripcion"
        gluevBodegaM.OptionsView.ColumnAutoWidth = False
        gluevBodegaM.BestFitColumns()
        glueBodegaM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
    End Sub

    Private Sub CargarCatalogo()
        Try
            If glueBodegaM.EditValue <> -1 And glueBodegaM.EditValue <> Nothing Then
                Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                Dim ds As New DataSet

                ds = objnFG.Consultas(String.Format("SELECT Id,
                                                            [Codigo Alterno],
                                                            CONCAT([Codigo Alterno],' - ',[Nombre Producto]) As [Nombre Producto],
                                                            Existencia
                                                    FROM 
                                                    dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'','','')
                                                    Where Existencia > 0;", IdEmpresa, sFecha, glueBodegaM.EditValue), "EcE")
                riglueEquipos.View.Columns.Clear()
                riglueEquipos.DataSource = ds.Tables("EcE")
                riglueEquipos.ValueMember = "Codigo Alterno"
                riglueEquipos.DisplayMember = "Nombre Producto"
                riglueEquipos.View.OptionsView.ColumnAutoWidth = False
                riglueEquipos.View.BestFitColumns()
                riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            tDescripcion.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueBD.EditValue = -1
            glueBodegaM.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdTraslado As String)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Id,
                                                    [Codigo Alterno],
                                                    [Unidad Medida],
                                                    Cantidad,
                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                    Costo,
                                                    [Total Traslado],
                                                    Aplicado 
                                             From ciTrasladosDetalle 
                                             Where IdTraslado = '{0}' and id_empresa = {1}", IdTraslado, IdEmpresa), "TrasladosDetalle")
        gvDetalleEntrada.Columns.Clear()
        gcDetalleEntrada.DataSource = ds.Tables(0)
        gvDetalleEntrada.Columns("Id").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Id").Width = 300
        gvDetalleEntrada.Columns("Codigo Alterno").ColumnEdit = riglueEquipos
        gvDetalleEntrada.Columns("Codigo Alterno").Width = 300
        gvDetalleEntrada.Columns("Cantidad").Width = 160

        gvDetalleEntrada.Columns("IdCentroCosto").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("IdCentroCosto").Width = 90
        gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

        gvDetalleEntrada.Columns("Costo").Width = 160
        gvDetalleEntrada.Columns("Total Traslado").Width = 200
        gvDetalleEntrada.Columns("Total Traslado").OptionsColumn.AllowEdit = False

        gvDetalleEntrada.Columns("Costo").OptionsColumn.AllowEdit = False


        gvDetalleEntrada.Columns("Aplicado").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Aplicado").Width = 100

        ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
        ritCantidad.Mask.EditMask = "n2"
        ritCosto.Mask.MaskType = Mask.MaskType.Numeric
        ritCosto.Mask.EditMask = "n2"
        gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
        gvDetalleEntrada.Columns("Costo").ColumnEdit = ritCosto

        If Vercosto Then
            gvDetalleEntrada.Columns("Costo").Visible = True
            gvDetalleEntrada.Columns("Total Traslado").Visible = True
            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad")
            gvDetalleEntrada.Columns.Item("Total Traslado").Summary.Add(Data.SummaryItemType.Sum, "Total Traslado", "{0:n6}")
        Else
            gvDetalleEntrada.Columns("Costo").Visible = False
            gvDetalleEntrada.Columns("Total Traslado").Visible = False
            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad")
        End If

        gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Dim Id As String = String.Empty
        Dim UM As String = String.Empty
        Dim Costo As Double = 0
        Dim IdCC As Integer = 0

        If e.Column.FieldName.ToString = "Codigo Alterno" Then
            BuscarProducto(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), Id, UM, Costo, IdCC)
            'Dim ds As New DataSet
            'ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Unidad Medida] From ciCatalogoEP Where [Codigo Alterno] = '{0}' and id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), IdEmpresa), "Consulta")
            gvDetalleEntrada.SetFocusedRowCellValue("Id", Id)
            gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", UM)
            gvDetalleEntrada.SetFocusedRowCellValue("Costo", Costo)
            gvDetalleEntrada.SetFocusedRowCellValue("IdCentroCosto", IdCC)
        End If
    End Sub

    Private Sub BuscarProducto(ByRef CodigoAlterno As String, ByRef Id As String, ByRef UM As String, ByRef Costo As Double, ByRef IdCC As Integer)
        Dim ds As New DataSet
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        ds = objnFG.Consultas(String.Format("Select	ccep.IdEquipoProducto,
		                                            ccep.[Unidad Medida],
                                                    dbo.fCostoPromedioxEmpresaxBodega(ccep.id_empresa,'{2}',{3},ccep.IdEquipoProducto) AS Costo,
		                                            COALESCE((
			                                            SELECT	cce.IdCentroCosto
			                                            FROM ciCatalogoEP AS cce
			                                            WHERE cce.id_empresa = ccep.id_empresa AND 
			                                            cce.IdEquipoProducto = LEFT(ccep.IdEquipoProducto,2) AND 
			                                            cce.Nivel = 1	
                                                    ),'') AS IdCentroCosto
                                            From ciCatalogoEP AS ccep 
                                            Where ccep.[Codigo Alterno] = '{0}' and ccep.id_empresa = {1}", CodigoAlterno, IdEmpresa, sFecha, glueBodegaM.EditValue), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(1)
            Costo = IIf(IsDBNull(ds.Tables(0).Rows(0).Item(2)), 0.00, ds.Tables(0).Rows(0).Item(2))
            IdCC = IIf(IsDBNull(ds.Tables(0).Rows(0).Item(3)), 0, ds.Tables(0).Rows(0).Item(3))
        Else
            Id = String.Empty
            UM = String.Empty
            IdCC = 0
        End If
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Traslado"), 0)
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción de la entrada es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueBodegaM.EditValue = -1 Then
            MsgBox("Debe seleccionar una Bodega Origen", vbOKOnly, "Advertencia")
            Validar = False
            glueBodegaM.Focus()
        ElseIf glueBD.EditValue = -1 Then
            MsgBox("Debe seleccionar una bodega destino", vbOKOnly, "Advertencia")
            Validar = False
            glueBD.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() Then
                objeT.IdEmpresa = IdEmpresa
                objeT.IdTraslado = IIf(tID.Text = vbNullString, "", tID.Text)
                objeT.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeT.Descripcion = tDescripcion.Text

                objeT.Uc = Usuario
                objeT.Um = Usuario
                objeTD.Id = gvDetalleEntrada.GetFocusedRowCellValue("Id")
                objeTD.CodigoAlterno = gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")
                objeTD.UnidadMedida = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Unidad Medida")), "", gvDetalleEntrada.GetFocusedRowCellValue("Unidad Medida"))
                objeTD.Cantidad = gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")

                objeTD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                objeTD.Costo = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Costo")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Costo"))
                objeTD.IdBodegaOrigen = glueBodegaM.EditValue
                objeTD.IdBodegaDestino = glueBD.EditValue
                objeT.IdBodegaOrigen = glueBodegaM.EditValue
                objeT.ResponsableBodegaOrigen = teRespBO.Text
                objeT.IdBodegaDestino = glueBD.EditValue
                objeT.ResponsableBodegaDestino = teRespBD.Text
                objeT.Aplicado = False

                objeTD.Um = Usuario
                objeTD.IdEmpresa = IdEmpresa
                objnT.acTraslados(objeT, objeTD)
                tID.Text = objeT.IdTraslado
                CargarDetalle(tID.Text)
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim ds As New DataSet
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
        Dim cId As GridColumn = Vista.Columns("Id")
        Dim cExistencias As Double = 0
        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        Dim vId As String = CType(Vista.GetRowCellValue(e.RowHandle, cId), String)
        Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)

        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        ds = objnFG.Consultas(String.Format("Select COALESCE(Existencia,0) From dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'{3}','{4}','{5}');",
                                                        IdEmpresa, Fecha, glueBodegaM.EditValue, vId, Microsoft.VisualBasic.Left(vId, 2), Microsoft.VisualBasic.Left(vId, 6)), "VerificaSaldo")
        If ds.Tables(0).Rows.Count > 0 Then
            cExistencias = ds.Tables(0).Rows(0).Item(0)
        Else
            cExistencias = 0
        End If

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
        ElseIf cExistencias <= 0 Then
            e.Valid = False
            Vista.SetColumnError(cId, "Este Artículo no puede despacharse porque no tiene Existencia, por favor verifique")
        ElseIf cExistencias < vCantidad Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La Cantidad a despachar excede las Existencias disponibles, por favor verifique")
        ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Aplicado") = True Then
            MsgBox("Este traslado no puede ser modificado porque puede estar Aplicado o Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdTraslado")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodegaOrigen")
        teRespBO.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Responsable Bodega Origen")), "", gvRegistros.GetFocusedRowCellValue("Responsable Bodega Origen"))
        glueBD.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodegaDestino")
        teRespBD.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Responsable Bodega Destino")), "", gvRegistros.GetFocusedRowCellValue("Responsable Bodega Destino"))
        deFecha.Enabled = True
        CargarDetalle(tID.Text)
    End Sub

    Private Sub glueBodegaM_EditValueChanged(sender As Object, e As EventArgs) Handles glueBodegaM.EditValueChanged
        Try
            If glueBodegaM.EditValue <> -1 Then
                Dim ds As New DataSet
                ds = objnFG.Consultas(String.Format("Select Responsable From ciBodegas Where IdBodega = {0} and id_empresa = {1}", glueBodegaM.EditValue, IdEmpresa), "RespBO")
                teRespBO.Text = ds.Tables(0).Rows(0).Item(0).ToString

                ds = Nothing
                ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where IdBodega <> {0} And Activa = 1 and id_empresa = {1}", glueBodegaM.EditValue, IdEmpresa), "BodegaD")
                gluevBD.Columns.Clear()

                glueBD.Properties.DataSource = ds.Tables(0)
                glueBD.Properties.ValueMember = "IdBodega"
                glueBD.Properties.DisplayMember = "Descripcion"
                gluevBD.OptionsView.ColumnAutoWidth = False
                gluevBD.BestFitColumns()
                glueBD.Properties.BestFitMode = BestFitMode.BestFitResizePopup

                CargarCatalogo()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBD_EditValueChanged(sender As Object, e As EventArgs) Handles glueBD.EditValueChanged
        Try
            Dim ds As New DataSet
            If glueBD.EditValue <> -1 Then
                ds = objnFG.Consultas(String.Format("Select Responsable From ciBodegas Where IdBodega = {0} and id_empresa = {1}", glueBD.EditValue, IdEmpresa), "RespBD")
                teRespBD.Text = ds.Tables(0).Rows(0).Item(0)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarMaestro()
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        objnFG.EjecutarComando(String.Format("  Update ciTraslados 
                                                Set 
                                                    Fecha = '{0}',
                                                    Descripcion = '{1}',
                                                    IdBodegaOrigen = {2},
                                                    [Responsable Bodega Origen] = '{3}',
                                                    IdBodegaDestino = {4},
                                                    [Responsable Bodega Destino] = '{5}',
                                                    um = '{6}' 
                                                Where IdTraslado = '{7}' and id_empresa = {8}; 
                                                Update ciTrasladosDetalle 
                                                Set 
                                                    IdBodegaOrigen = {2}, 
                                                    IdBodegaDestino = {4}, 
                                                    fm = GETDATE() 
                                                Where IdTraslado = '{7}' and id_empresa = {8};",
                                             Ff,
                                             tDescripcion.Text,
                                             glueBodegaM.EditValue,
                                             teRespBO.Text.ToString,
                                             glueBD.EditValue.ToString,
                                             teRespBD.Text.ToString,
                                             Usuario,
                                             tID.Text,
                                             IdEmpresa))
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 7
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    deFecha.Focus()
                    tID.Text = "Esperando..."
                    CargarDetalle(tID.Text)
                    Crear = True
                    deFecha.Enabled = True
                Case "Desaplicar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Aplicado") = True And gvRegistros.GetFocusedRowCellValue("Anulado") = 0 Then
                            objnFG.EjecutarComando(String.Format("Execute spDesaplicarTraslados {2},'{0}','{1}'", gvRegistros.GetFocusedRowCellValue("IdTraslado"), Usuario, IdEmpresa))
                            MsgBox("Traslado Desaplicado Exitosamente", vbOKOnly, "Advertencia")
                            ActualizarAP()
                        Else
                            MsgBox("El Traslado no esta Aplicado o se encuentra Anulado, por favor verifique e intentelo nuevamente", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrTraslados() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If Vercosto Then
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT  id_empresa, 
		                        IdTraslado, 
		                        Fecha, 
		                        Descripcion, 
      	                        Aplicado, 
      	                        IdBodegaOrigen, 
      	                        [Bodega Origen],
      	                        [Responsable Bodega Origen],
      	                        IdBodegaDestino,
      	                        [Bodega Destino],
      	                        [Responsable Bodega Destino],
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        Costo, 
      	                        [Total Traslado] 
                        FROM dbo.fImprimirTraslados({0},'{1}','{2}','')
                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff), "Traslados")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT  id_empresa, 
		                        IdTraslado, 
		                        Fecha, 
		                        Descripcion, 
      	                        Aplicado, 
      	                        IdBodegaOrigen, 
      	                        [Bodega Origen],
      	                        [Responsable Bodega Origen],
      	                        IdBodegaDestino,
      	                        [Bodega Destino],
      	                        [Responsable Bodega Destino],
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        0 As Costo, 
      	                        0 As [Total Traslado] 
                        FROM dbo.fImprimirTraslados({0},'{1}','{2}','')
                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff), "Traslados")
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        If Vercosto = False Then
                            Informe.xrRotCosto.Visible = False
                            Informe.xrRotTotalTraslado.Visible = False
                            Informe.xdCosto.Visible = False
                            Informe.xdTotalTraslado.Visible = False
                            Informe.xdsTotalTraslado.Visible = False
                        End If
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "ImprimirIndividual"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrTraslados() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If Vercosto Then
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT  id_empresa, 
		                        IdTraslado, 
		                        Fecha, 
		                        Descripcion, 
      	                        Aplicado, 
      	                        IdBodegaOrigen, 
      	                        [Bodega Origen],
      	                        [Responsable Bodega Origen],
      	                        IdBodegaDestino,
      	                        [Bodega Destino],
      	                        [Responsable Bodega Destino],
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        Costo, 
      	                        [Total Traslado] 
                        FROM dbo.fImprimirTraslados({0},'{1}','{2}','{3}')
                        ORDER BY [Nombre Producto];",
                        IdEmpresa,
                        Fi,
                        Ff,
                        gvRegistros.GetFocusedRowCellValue("IdTraslado")), "Traslados")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT  id_empresa, 
		                        IdTraslado, 
		                        Fecha, 
		                        Descripcion, 
      	                        Aplicado, 
      	                        IdBodegaOrigen, 
      	                        [Bodega Origen],
      	                        [Responsable Bodega Origen],
      	                        IdBodegaDestino,
      	                        [Bodega Destino],
      	                        [Responsable Bodega Destino],
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        0 As Costo, 
      	                        0 As [Total Traslado] 
                        FROM dbo.fImprimirTraslados({0},'{1}','{2}','{3}')
                        ORDER BY [Nombre Producto];",
                        IdEmpresa,
                        Fi,
                        Ff,
                        gvRegistros.GetFocusedRowCellValue("IdTraslado")), "Traslados")
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        If Vercosto = False Then
                            Informe.xrRotCosto.Visible = False
                            Informe.xrRotTotalTraslado.Visible = False
                            Informe.xdCosto.Visible = False
                            Informe.xdTotalTraslado.Visible = False
                            Informe.xdsTotalTraslado.Visible = False
                        End If
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Aplicar"
                    Try
                        ActualizarMaestro()
                        objnFG.EjecutarComando(String.Format("Execute spAplicarTraslados {2},'{0}','{1}'", tID.Text, Usuario, IdEmpresa))
                        CargarDetalle(tID.Text)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If gvDetalleEntrada.GetFocusedRowCellValue("Aplicada") = False Then
                        Try
                            objnFG.EjecutarComando(String.Format("Delete From ciTrasladosDetalle Where IdTraslado = '{0}' And Id = '{1}' And Aplicado = 0 and id_empresa = {2};",
                                                                 tID.Text,
                                                                 gvDetalleEntrada.GetFocusedRowCellValue("Id"),
                                                                 IdEmpresa))
                            CargarDetalle(tID.Text)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No es posible eliminar este detalle pues ya fue aplicado a las existencias", vbOKOnly, "Advertencia")
                    End If
                Case "Actualizar"
                    CargarAuxiliares()
                    ActualizarMaestro()
                Case "Vista Previa"
                    Dim ds As New DataSet
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrTraslados() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                         FROM dbo.fImprimirTraslados({0},'{1}','{2}','{3}')
                                                                         ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff, tID.Text), "Traslados")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        If Vercosto = False Then
                            Informe.xrRotCosto.Visible = False
                            Informe.xrRotTotalTraslado.Visible = False
                            Informe.xdCosto.Visible = False
                            Informe.xdTotalTraslado.Visible = False
                            Informe.xdsTotalTraslado.Visible = False
                        End If
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Cancelar"
                    If MsgBox("¿Desea Eliminar el Traslado actual o Modificarlo en otro momento?, elija Si para eliminar y No para modificarla luego", vbYesNo, "Por favor elija la Acción") = vbYes Then
                        CancelarFactura()
                    Else
                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    End If
                Case "Finalizar"
                    Dim ds As New DataSet

                    ds = objnFG.Consultas(String.Format("Select Case When Count(Id) Is Null Then 0 Else Count(Id) End 
                                             From ciTrasladosDetalle 
                                             Where IdTraslado = '{0}' And Aplicado = 0 /*And Anulado = 0*/ and id_empresa = {1}", tID.Text, IdEmpresa), "Validar")

                    If ds.Tables(0).Rows(0).Item(0) <> 0 Then
                        If MsgBox("El Traslado no se ha Aplicado, desea hacerlo más tarde o continuar editando la transacción?, Si=Aplicar mas tarde y Salir, No=Continuar la Transaccion", vbYesNo, "Por favor Elija una Opción") = vbYes Then
                            Habilitar(True)
                            Limpiar()
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                            Crear = False
                        Else
                            Exit Sub
                        End If
                    Else
                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CancelarFactura()
        Try
            objnFG.EjecutarComando(String.Format("Delete From ciTrasladosDetalle Where IdTraslado = '{0}' And id_empresa = {1};
                                                  Delete From ciTraslados Where IdTraslado = '{0}' And id_empresa = {1};
                                                  Delete From ciHistorialCostoPromedioxBodega Where IdEntrada = '{0}' And id_empresa = {1} And IdBodega = {2};",
                                                 tID.EditValue,
                                                 IdEmpresa,
                                                 glueBD.EditValue))
            MsgBox(String.Format("El Traslado: '{0}', ha sido eliminado por haber cancelado la operación", tID.EditValue, vbOKOnly, "Advertencia"))
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
            Crear = False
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

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        CargarCatalogo()
    End Sub

    Private Sub glueBD_Popup(sender As Object, e As EventArgs) Handles glueBD.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueBodegaM_Popup(sender As Object, e As EventArgs) Handles glueBodegaM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
