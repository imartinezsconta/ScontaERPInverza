Imports System.IO
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfInventarioFisico
    Dim objnFG As New nFuncionesGenerales
    Dim objeInv As New eInventarioFisico
    Dim objeInvD As New eInventarioFisicoDetalle
    Dim objnInv As New nInventarioFisico
    Dim Crear As Boolean = False

    Dim ritCantidad As New RepositoryItemTextEdit
    Dim ritCosto As New RepositoryItemTextEdit
    Dim riglueMaq As New RepositoryItemGridLookUpEdit
    Dim FilaProductosServicios As DataRowView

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
        wuiBotones.Buttons(5).Properties.Enabled = Opc
        wuiBotones.Buttons(6).Properties.Enabled = Opc
        wuiBotones.Buttons(7).Properties.Enabled = Opc
        wuiBotones.Buttons(8).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.IdInventario,
                                                                Q1.IdBodega,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.[Primer Conteo],
                                                                Q1.[Segundo Conteo],
                                                                Q1.[CC Sobrante],
                                                                Q1.[CC Faltante],
                                                                Q1.Finalizado,
                                                                Q1.Contabilizado,
                                                                Q1.IdAsientoContable,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                       From ciInventarioFisico As Q1
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And id_empresa = {2} 
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "IF")
            If dsm.Tables("IF").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdInventario,
                                                                    Q1.IdMarbete,
                                                                    Q1.IdEquipoProducto,
                                                                    Q1.[Codigo Alterno],
                                                                    Q1.Producto,
                                                                    Q1.[Primer Conteo]/*,
                                                                    Q1.[Segundo Conteo]*/
                                                            From ciInventarioFisicoDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On 
                                                                Q2.IdEquipoProducto = Q1.IdEquipoProducto And 
                                                                Q2.id_empresa = Q1.id_empresa
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "IFD")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("IF").Columns("IdInventario"), dsm.Tables("IFD").Columns("IdInventario"), False)
                gcRegistros.DataSource = dsm.Tables("IF")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False

                'gvRegistros.GroupSummary.Add()
                'gvRegistros.Columns.Item("Primer Conteo").Summary.Add(Data.SummaryItemType.Sum, "Primer Conteo", "{0:n2}")
                'gvRegistros.Columns.Item("Segundo Conteo").Summary.Add(Data.SummaryItemType.Sum, "Segundo Conteo", "{0:n2}")

                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfInventarioFisico_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Me.glueBodegaM.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCCSobrante.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        CargarAP()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        ActualizarAP()
    End Sub

    Private Function ValidarMesCerrado(Fec As Date) As Boolean
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Cerrado From cPeriodoFiscal Where id_empresa = {2} and Año = {0} And Mes = {1}", Year(Fec), Month(Fec), IdEmpresa), "ValidarCierre")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select * 
                                            From ciBodegas 
                                            Where Activa = 1 and 
                                            id_empresa = {0}", IdEmpresa), "Bodegas")
        gluevBodegaM.Columns.Clear()
        glueBodegaM.Properties.DataSource = ds.Tables(0)
        glueBodegaM.Properties.ValueMember = "IdBodega"
        glueBodegaM.Properties.DisplayMember = "Descripcion"
        gluevBodegaM.OptionsView.ColumnAutoWidth = False
        gluevBodegaM.BestFitColumns()
        glueBodegaM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select 
                                                Cuenta,
                                                Descripcion,
                                                Naturaleza,
                                                Nivel,
                                                Transaccional 
                                            From cCatalogoContable 
                                            Where Activa = 1 And 
                                            id_empresa = {0}", IdEmpresa), "CC")
        gluevCCSobrante.Columns.Clear()
        glueCCSobrante.Properties.DataSource = ds.Tables(0)
        glueCCSobrante.Properties.ValueMember = "Cuenta"
        glueCCSobrante.Properties.DisplayMember = "Descripcion"
        gluevCCSobrante.OptionsView.ColumnAutoWidth = False
        gluevCCSobrante.BestFitColumns()
        glueCCSobrante.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select 
                                                Cuenta,
                                                Descripcion,
                                                Naturaleza,
                                                Nivel,
                                                Transaccional 
                                            From cCatalogoContable 
                                            Where Activa = 1 And 
                                            id_empresa = {0}", IdEmpresa), "CC")
        gluevCCFaltante.Columns.Clear()
        glueCCFaltante.Properties.DataSource = ds.Tables(0)
        glueCCFaltante.Properties.ValueMember = "Cuenta"
        glueCCFaltante.Properties.DisplayMember = "Descripcion"
        gluevCCFaltante.OptionsView.ColumnAutoWidth = False
        gluevCCFaltante.BestFitColumns()
        glueCCFaltante.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From ciEquipos where id_empresa = {0}", IdEmpresa), "EquiposyMaq")
        riglueMaq.View.Columns.Clear()
        riglueMaq.DataSource = ds.Tables("EquiposyMaq")
        riglueMaq.ValueMember = "Codigo"
        riglueMaq.DisplayMember = "Codigo"
        riglueMaq.View.OptionsView.ColumnAutoWidth = False
        riglueMaq.View.BestFitColumns()
        riglueMaq.BestFitMode = BestFitMode.BestFitResizePopup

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
        If glueBodegaM.EditValue <> -1 And glueBodegaM.EditValue <> Nothing Then
            Dim ds As New DataSet
            'Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            'ds = objnFG.Consultas(String.Format("SELECT Id,
            '                                            [Codigo Alterno],
            '                                            COALESCE([Codigo Alterno],' - ',[Nombre Producto]) As [Nombre Producto],
            '                                            Existencia
            '                                    FROM 
            '                                    dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'','','') Order By Id", IdEmpresa, sFecha, glueBodegaM.EditValue), "EcE")

            ds = objnFG.Consultas(String.Format("Update ciCatalogoEp Set [Precio Dolarizado] = 0 Where id_empresa = {1} And [Precio Dolarizado] Is Null;
                                                     SELECT	Id AS IdEquipoProducto,
		                                                    IdGrupo AS IdEPPadre,
		                                                    IIF(COALESCE([Codigo Alterno],'') = '',[Nombre Producto],CONCAT([Codigo Alterno],' - ',[Nombre Producto])) As Descripcion,
                                                            [Codigo Alterno],
		                                                    [Unidad Medida],
		                                                    [Precio Dolarizado],
		                                                    [Precio Venta],
		                                                    [unidadesSaldoFinal] AS Existencia,
		                                                    0 AS Servicio,
		                                                    0 AS Combo,
		                                                    0 AS [Combo Dinamico] 
                                                    FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'','{1}','{2}',{3},'','')
                                                    WHERE [unidadesSaldoFinal] > 0;",
                                                    IdEmpresa,
                                                    Fecha,
                                                    Fecha,
                                                    IIf(glueBodegaM.EditValue = -1, 0, glueBodegaM.EditValue)), "Equipos")

            riglueEquipos.View.Columns.Clear()
            riglueEquipos.DataSource = ds.Tables("Equipos")
            riglueEquipos.ValueMember = "IdEquipoProducto"
            riglueEquipos.DisplayMember = "Descripcion" '"IdEquipoProducto"
            riglueEquipos.View.OptionsView.ColumnAutoWidth = False
            riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup
        End If
    End Sub

    Private Sub CargarDetalle(ByVal IdInventario As Integer)
        Try
            Dim ds As New DataSet
            CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("Select IdInventario,
                                                    IdMarbete,
                                                    IdEquipoProducto,
                                                    [Codigo Alterno],
                                                    Producto,
                                                    Coalesce([Primer Conteo],0) As [Primer Conteo]/*,
                                                    Coalesce([Segundo Conteo],0) As [Segundo Conteo]*/
                                            From ciInventarioFisicoDetalle Where IdInventario = {0} 
                                            And id_empresa = {1}", IdInventario, IdEmpresa), "IFDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("IdInventario").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("IdMarbete").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("IdEquipoProducto").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdEquipoProducto").Width = 150
            gvDetalleEntrada.Columns("IdEquipoProducto").ColumnEdit = riglueEquipos
            gvDetalleEntrada.Columns("Codigo Alterno").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Codigo Alterno").Width = 100
            gvDetalleEntrada.Columns("Producto").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Producto").Width = 350

            gvDetalleEntrada.Columns("Primer Conteo").OptionsColumn.AllowEdit = False
            'gvDetalleEntrada.Columns("Segundo Conteo").OptionsColumn.AllowEdit = False
            'gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Primer Conteo").Summary.Add(Data.SummaryItemType.Sum, "Primer Conteo", "{0:n2}")
            'gvDetalleEntrada.Columns.Item("Segundo Conteo").Summary.Add(Data.SummaryItemType.Sum, "Segundo Conteo", "{0:n2}")

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            glueBodegaM.EditValue = -1
            cePC.Checked = False
            ceSC.Checked = False
            teDescripcion.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueBodegaM.EditValue = -1
            glueCCSobrante.EditValue = "-1"
            glueCCFaltante.EditValue = "-1"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarMaestro()
        Dim FechaAux As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        objnFG.EjecutarComando(String.Format("
                    Update ciInventarioFisico 
                    Set 
                        Fecha = '{0}', 
                        Descripcion = '{1}', 
                        IdBodega = {2},
                        [Primer Conteo] = '{3}', 
                        [Segundo Conteo] = '{4}', 
                        [CC Sobrante] = '{5}', 
                        [CC Faltante] = '{6}'
                    Where IdInventario = '{7}' And 
                    id_empresa = {8};", FechaAux,
                                        teDescripcion.EditValue,
                                        glueBodegaM.EditValue,
                                        cePC.Checked,
                                        ceSC.Checked,
                                        glueCCSobrante.EditValue,
                                        glueCCFaltante.EditValue,
                                        tID.Text,
                                        IdEmpresa))
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.teDescripcion.Text = vbNullString Then
            MsgBox("La Descripción es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.teDescripcion.Select()
        ElseIf glueBodegaM.EditValue = -1 Then
            MsgBox("Debe seleccionar la bodega a la cual pertenece el Inventario de los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBodegaM.Select()
        ElseIf glueCCSobrante.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada al posible sobrante", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCSobrante.Select()
        ElseIf glueCCFaltante.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada al posible faltante", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCFaltante.Select()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
        ElseIf glueCCSobrante.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("La Cuenta Contable seleccionada debe ser Transaccional, por favor verifique")
            Validar = False
            Me.glueCCSobrante.Select()
        ElseIf glueCCFaltante.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("La Cuenta Contable seleccionada debe ser Transaccional, por favor verifique")
            Validar = False
            Me.glueCCFaltante.Select()
        End If
    End Function

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Dim Id As String = String.Empty
        Dim UM As String = String.Empty
        Dim CA As String = String.Empty

        'If e.Column.FieldName.ToString = "Codigo Alterno" Then
        If e.Column.FieldName.ToString = "IdEquipoProducto" Then
            'If IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")) Then
            '    MsgBox(gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"))
            'Else
            '    BuscarProducto(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), Id, UM)
            'End If
            gvDetalleEntrada.SetFocusedRowCellValue("Codigo Alterno", FilaProductosServicios.Item("Codigo Alterno"))
            gvDetalleEntrada.SetFocusedRowCellValue("Producto", FilaProductosServicios.Item("Descripcion"))
        End If
    End Sub

    Private Sub BuscarProducto(ByRef CodigoAlterno As String, ByRef Id As String, ByRef UM As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,
                                                    [Unidad Medida],
                                                    Descripcion
                                            From ciCatalogoEP 
                                            Where [Codigo Alterno] = '{0}' And 
                                            id_empresa = {1}",
                                            CodigoAlterno,
                                            IdEmpresa), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(2)
        Else
            Id = String.Empty
            UM = String.Empty
        End If
    End Sub

    Private Sub BuscarProductoId(ByRef IdEP As String, ByRef Id As String, ByRef UM As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,
                                                    [Unidad Medida] 
                                            From ciCatalogoEP 
                                            Where IdEquipoProducto = '{0}' And 
                                            id_empresa = {1}",
                                            IdEP,
                                            IdEmpresa), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(1)
        Else
            Id = String.Empty
            UM = String.Empty
        End If
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Codigo Alterno"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdMarbete"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Producto"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Primer Conteo"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Segundo Conteo"), 0)
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() Then
                objeInv.IdEmpresa = IdEmpresa
                objeInv.IdInventario = IIf(tID.EditValue = 0, 0, Val(tID.EditValue))
                objeInv.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeInv.Descripcion = teDescripcion.Text
                objeInv.PrimerConteo = cePC.Checked
                objeInv.SegundoConteo = ceSC.Checked
                objeInv.CCSobrante = glueCCSobrante.EditValue
                objeInv.CCFaltante = glueCCFaltante.EditValue
                objeInv.Finalizado = False
                objeInv.Contabilizado = False
                objeInv.IdAsientoContable = ""
                objeInv.IdBodega = glueBodegaM.EditValue
                objeInv.Uc = Usuario
                objeInv.Um = Usuario

                objeInvD.IdEmpresa = IdEmpresa
                objeInvD.IdInventario = Val(tID.EditValue)
                objeInvD.IdMarbete = gvDetalleEntrada.GetFocusedRowCellValue("IdMarbete")
                objeInvD.IdEquipoProducto = gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")
                objeInvD.CodigoAlterno = gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")
                objeInvD.Producto = gvDetalleEntrada.GetFocusedRowCellValue("Producto")
                objeInvD.PrimerConteo = gvDetalleEntrada.GetFocusedRowCellValue("Primer Conteo")
                objeInvD.SegundoConteo = gvDetalleEntrada.GetFocusedRowCellValue("Segundo Conteo")
                objeInvD.Sobrante = 0
                objeInvD.Faltante = 0
                objeInvD.Existencias = 0.00

                objnInv.spciInventarioFisico(objeInv, objeInvD)
                tID.Text = objeInv.IdInventario
                CargarDetalle(Val(tID.EditValue))
                CargarAuxiliares()
                deFecha.Enabled = False
            Else
                CargarDetalle(Val(tID.EditValue))
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        'Dim Vista As GridView = CType(sender, GridView)

        'Dim ds As New DataSet
        'Dim dt As New DataSet

        'Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
        'Dim Linea As GridColumn = Vista.Columns("Contador")
        'Dim Existencias As Double
        'Dim SinAplicar As Double

        'Dim cId As GridColumn = Vista.Columns("Id")
        'Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

        'Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        'Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        'Dim vId As String = CType(Vista.GetRowCellValue(e.RowHandle, cId), String)
        'Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
        'Dim vLinea As Integer = CType(Vista.GetRowCellValue(e.RowHandle, Linea), Integer)

        'ds = objnFG.Consultas(String.Format("Select COALESCE(Existencia,0) From dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'{3}','{4}','{5}');",
        '                                                IdEmpresa, Fecha, glueBodegaM.EditValue, vId, Microsoft.VisualBasic.Left(vId, 2), Microsoft.VisualBasic.Left(vId, 6)), "VerificaSaldo")
        'If ds.Tables(0).Rows.Count > 0 Then
        '    Existencias = ds.Tables(0).Rows(0).Item(0)
        'Else
        '    Existencias = 0
        'End If

        'dt = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Cantidad),0)
        '                                     From ciSalidas As cs
        '                                     Inner Join ciSalidasDetalle As csd On 
        '                                        csd.id_empresa = cs.id_empresa And
        '                                        csd.IdSalida = cs.IdSalida
        '                                     Where cs.id_empresa = {0} And 
        '                                     cs.Fecha <= '{1}' And
        '                                     csd.Id = '{2}' And 
        '                                     cs.Aplicada = 0 And 
        '                                     csd.Id NOT IN (
        '                                        Select Q1.Id
        '                                        From ciSalidasDetalle As Q1 
        '                                        Where Q1.id_empresa = cs.id_empresa And
        '                                        Q1.Contador = {3}
        '                                     ); ", IdEmpresa, Fecha, vId, vLinea), "Validar")

        'If ds.Tables(0).Rows.Count > 0 Then
        '    SinAplicar = dt.Tables(0).Rows(0).Item(0)
        'Else
        '    SinAplicar = 0
        'End If


        'If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
        '    e.Valid = False
        '    Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
        'ElseIf (Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) + SinAplicar) > Existencias Then
        '    e.Valid = False
        '    If SinAplicar > 0 Then
        '        Vista.SetColumnError(cCantidad, "La Cantidad solicitada tiene productos sin aplicar y es mayor que la Cantidad de existencia disponible, por favor verifique")
        '    Else
        '        Vista.SetColumnError(cCantidad, "La Cantidad solicitada es mayor que la Cantidad de existencia disponible, por favor verifique")
        '    End If
        'ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
        '    e.Valid = False
        '    Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
        'End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim ds As New DataSet
        If gvRegistros.GetFocusedRowCellValue("Primer Conteo") = True And gvRegistros.GetFocusedRowCellValue("Segundo Conteo") = True Then
            MsgBox("Este inventario se encuentra enllavado y no puede ser modificado, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        Habilitar(False)
        Limpiar()
        XtraTabControl1.SelectedTabPageIndex = 1
        deFecha.Focus()
        CargarAuxiliares()
        tID.EditValue = gvRegistros.GetFocusedRowCellValue("IdInventario")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
        teDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueCCSobrante.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("CC Sobrante")), "-1", gvRegistros.GetFocusedRowCellValue("CC Sobrante"))
        glueCCFaltante.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("CC Faltante")), "-1", gvRegistros.GetFocusedRowCellValue("CC Faltante"))
        'teRP.Text = gvRegistros.GetFocusedRowCellValue("Recibido Por")
        'teDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Entregado Por")
        'teIdRequisa.Text = gvRegistros.GetFocusedRowCellValue("IdRequisa")
        'cbTipoSalida.Text = gvRegistros.GetFocusedRowCellValue("Tipo Salida")
        CargarAuxiliares()
        deFecha.Enabled = True
        CargarDetalle(tID.Text)
        'sbEliminarDAC.Enabled = True
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueBodegaM_EditValueChanged(sender As Object, e As EventArgs) Handles glueBodegaM.EditValueChanged
        If glueBodegaM.EditValue Is Nothing Then
            Exit Sub
        Else
            If glueBodegaM.EditValue <= 0 Then
                Exit Sub
            Else
                teDescripcion.Text = gluevBodegaM.GetFocusedRowCellValue("Responsable")
                CargarCatalogo()
            End If
        End If
    End Sub

    Private Sub deFecha_LostFocus(sender As Object, e As EventArgs) Handles deFecha.LostFocus
        If ValidarMesCerrado(deFecha.EditValue) = True Then
            MsgBox("El mes contable de la Fecha de Entrada esta cerrado, por favor ingresar la transacción en una fecha posterior", MsgBoxStyle.OkOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
            XtraTabControl1.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
            Crear = False
        End If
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
                    XtraTabControl1.SelectedTabPageIndex = 1
                    tID.EditValue = 0
                    CargarDetalle(tID.Text)
                    Crear = True
                    deFecha.Enabled = True
                    glueBodegaM.EditValue = -1
                    glueCCSobrante.EditValue = "-1"
                    gcDetalleEntrada.Enabled = True
                    wuiBotonesAcciones.Buttons(0).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(1).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
                Case "Generar"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    XtraTabControl1.SelectedTabPageIndex = 1
                    tID.EditValue = 0
                    CargarDetalle(tID.Text)
                    Crear = True
                    deFecha.Enabled = True
                    glueBodegaM.EditValue = -1
                    glueCCSobrante.EditValue = "-1"
                    gcDetalleEntrada.Enabled = False
                    wuiBotonesAcciones.Buttons(0).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(1).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(2).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
                Case "Regresar"
                    Close()
                Case "ImprimirMarbetes"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrMarbetes() With {.DataSource = Nothing}
                    Dim MI As New xrMarbetesImpares With {.DataSource = Nothing}
                    Dim MP As New xrMarbetesPares With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    'Informe.DataSource
                    MI.DataSource = objnFG.Consultas(String.Format("
                        SELECT 
	                        T.Linea, 
	                        T.IdInventario, 
	                        T.IdMarbete,
	                        T.IdEquipoProducto, 
	                        T.[Codigo Alterno],
	                        T.[Unidad Medida], 
	                        T.IdMarca, 
	                        T.Marca, 
	                        T.Producto,
	                        T.IdBodega,
	                        T.Bodega,
	                        T.fc
                        FROM
                        (
	                        SELECT	ROW_NUMBER() OVER (ORDER BY cifd.IdInventario) AS Linea,
			                        cifd.IdInventario, 
			                        cifd.IdMarbete, 
			                        cifd.IdEquipoProducto,
			                        cifd.[Codigo Alterno],
			                        cce.[Unidad Medida],
			                        cce.IdMarca, 
			                        ccm.Marca,
			                        cifd.Producto,
			                        cif.IdBodega,
			                        cb.Descripcion AS Bodega,
			                        cif.fc
	                        FROM ciInventarioFisicoDetalle AS cifd
	                        INNER JOIN ciInventarioFisico AS cif ON 
		                        cif.id_empresa = cifd.id_empresa AND 
		                        cif.IdInventario = cifd.IdInventario
	                        INNER JOIN ciBodegas AS cb ON 
		                        cb.id_empresa = cif.id_empresa AND 
		                        cb.IdBodega = cif.IdBodega
	                        INNER JOIN ciCatalogoEP AS cce ON 
		                        cce.id_empresa = cifd.id_empresa AND 
		                        cce.IdEquipoProducto = cifd.IdEquipoProducto
	                        INNER JOIN ciCatalogoMarcas AS ccm ON 
		                        ccm.id_empresa = cce.id_empresa AND 
		                        ccm.IdMarca = cce.IdMarca
	                        WHERE cifd.id_empresa = {0} AND 
	                        cifd.IdInventario = {1}
                        ) AS T
                        WHERE (T.Linea % 2) <> 0
                        ;", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")), "Salidas")

                    MP.DataSource = objnFG.Consultas(String.Format("
                        SELECT 
	                        T.Linea, 
	                        T.IdInventario, 
	                        T.IdMarbete,
	                        T.IdEquipoProducto, 
	                        T.[Codigo Alterno],
	                        T.[Unidad Medida], 
	                        T.IdMarca, 
	                        T.Marca, 
	                        T.Producto,
	                        T.IdBodega,
	                        T.Bodega,
	                        T.fc
                        FROM
                        (
	                        SELECT	ROW_NUMBER() OVER (ORDER BY cifd.IdInventario) AS Linea,
			                        cifd.IdInventario, 
			                        cifd.IdMarbete, 
			                        cifd.IdEquipoProducto,
			                        cifd.[Codigo Alterno],
			                        cce.[Unidad Medida],
			                        cce.IdMarca, 
			                        ccm.Marca,
			                        cifd.Producto,
			                        cif.IdBodega,
			                        cb.Descripcion AS Bodega,
			                        cif.fc
	                        FROM ciInventarioFisicoDetalle AS cifd
	                        INNER JOIN ciInventarioFisico AS cif ON 
		                        cif.id_empresa = cifd.id_empresa AND 
		                        cif.IdInventario = cifd.IdInventario
	                        INNER JOIN ciBodegas AS cb ON 
		                        cb.id_empresa = cif.id_empresa AND 
		                        cb.IdBodega = cif.IdBodega
	                        INNER JOIN ciCatalogoEP AS cce ON 
		                        cce.id_empresa = cifd.id_empresa AND 
		                        cce.IdEquipoProducto = cifd.IdEquipoProducto
	                        INNER JOIN ciCatalogoMarcas AS ccm ON 
		                        ccm.id_empresa = cce.id_empresa AND 
		                        ccm.IdMarca = cce.IdMarca
	                        WHERE cifd.id_empresa = {0} AND 
	                        cifd.IdInventario = {1}
                        ) AS T
                        WHERE (T.Linea % 2) = 0
                        ;",
                    IdEmpresa,
                    gvRegistros.GetFocusedRowCellValue("IdInventario")), "Salidas")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Dim Reporte As New xfReportes
                    Informe.Margins = Margenes
                    Informe.srsrMI.ReportSource = MI
                    Informe.xrsrMP.ReportSource = MP
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
                Case "ImpresionTotal"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

                    Dim Informe As New xrInventarioFisicoCompleto
                    Dim dl As New DataSet

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT	
                            'CUADRADO' As [Tipo],
                            cifd.id_empresa, 
		                    cifd.IdInventario, 
		                    cifd.IdMarbete, 
		                    cifd.IdEquipoProducto,
      	                    cifd.[Codigo Alterno], 
      	                    cifd.Producto, 
      	                    cifd.[Primer Conteo],
      	                    cifd.[Segundo Conteo], 
      	                    cifd.Sobrante AS Faltante, 
      	                    cifd.Faltante AS Sobrante, 
      	                    cifd.Existencia,
      	                    cifd.uc, 
      	                    cifd.um, 
      	                    cifd.fc, 
      	                    cifd.fm,
      	                    cif.IdBodega, 
      	                    cb.Descripcion AS Bodega,
      	                    cb.Responsable,
      	                    cif.Fecha, 
      	                    cif.Descripcion
                        FROM ciInventarioFisicoDetalle AS cifd
                        INNER JOIN ciInventarioFisico AS cif ON 
	                        cif.id_empresa = cifd.id_empresa AND 
	                        cif.IdInventario = cifd.IdInventario
                        INNER JOIN ciBodegas AS cb ON 
	                        cb.id_empresa = cif.id_empresa AND 
	                        cb.IdBodega = cif.IdBodega
                        WHERE cifd.id_empresa = {0} And cifd.IdInventario = {1} And 
                        cifd.[Sobrante] = 0 And cifd.[Faltante] = 0
                        UNION ALL
                        SELECT	
                            'FALTANTE' As [Tipo],
                            cifd.id_empresa, 
		                    cifd.IdInventario, 
		                    cifd.IdMarbete, 
		                    cifd.IdEquipoProducto,
      	                    cifd.[Codigo Alterno], 
      	                    cifd.Producto, 
      	                    cifd.[Primer Conteo],
      	                    cifd.[Segundo Conteo], 
      	                    cifd.Sobrante AS Faltante, 
      	                    cifd.Faltante AS Sobrante, 
      	                    cifd.Existencia,
      	                    cifd.uc, 
      	                    cifd.um, 
      	                    cifd.fc, 
      	                    cifd.fm,
      	                    cif.IdBodega, 
      	                    cb.Descripcion AS Bodega,
      	                    cb.Responsable,
      	                    cif.Fecha, 
      	                    cif.Descripcion
                        FROM ciInventarioFisicoDetalle AS cifd
                        INNER JOIN ciInventarioFisico AS cif ON 
	                        cif.id_empresa = cifd.id_empresa AND 
	                        cif.IdInventario = cifd.IdInventario
                        INNER JOIN ciBodegas AS cb ON 
	                        cb.id_empresa = cif.id_empresa AND 
	                        cb.IdBodega = cif.IdBodega
                        WHERE cifd.id_empresa = {0} And cifd.IdInventario = {1} And 
                        (cifd.[Sobrante] > 0 Or cifd.[Faltante] > 0)",
                        IdEmpresa,
                        gvRegistros.GetFocusedRowCellValue("IdInventario")), "DPC")

                    Dim Reporte As New xfReportes

                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                    Informe.xrlEmpresa.Text = RazonSocial
                    Informe.xrlSubTitulo.Text = "Inventario Físico Completo"

                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show()
                Case "Borrar"
                    Try
                        Dim db As New DataSet
                        db = objnFG.Consultas(String.Format("
                                DECLARE @PCnumero			INT,
		                                @SCnumero			INT;
		
                                SELECT	@PCnumero = COALESCE(SUM(cifd.[Primer Conteo]),0),
		                                @SCnumero = COALESCE(SUM(cifd.[Segundo Conteo]),0)
                                FROM ciInventarioFisicoDetalle AS cifd
                                WHERE cifd.id_empresa = {0} AND cifd.IdInventario = {1}		

                                SELECT @PCnumero,@SCnumero;",
                        IdEmpresa,
                        gvRegistros.GetFocusedRowCellValue("IdInventario")), "Validar")

                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            deFecha.Focus()
                            Exit Sub
                        End If
                        If (db.Tables(0).Rows(0).Item(0) + db.Tables(0).Rows(0).Item(1)) > 0 Then
                            MsgBox("El Invenario no puede ser Borrado porque ya tiene conteos registrados, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                                objnFG.EjecutarComando(String.Format("  DELETE FROM ciInventarioFisicoDetalle WHERE id_empresa = {0} AND IdInventario = '{1}';
                                                                        DELETE FROM ciInventarioFisico WHERE id_empresa = {0} AND IdInventario = '{1}';",
                                                                     IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                CargarAuxiliares()
                                Limpiar()
                                Habilitar(True)
                                wuiBotones.Buttons(1).Properties.Enabled = True
                                ActualizarAP()
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "PrimerConteo"
                    If MsgBox("¿Esta seguro de enllavar el primer conteo?, recuerde que a partir de este momento no se podrá realizar ninguna actualización", vbYesNo, "Elija una opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                            Update ciInventarioFisico
                            Set
                                [Primer Conteo] = 1
                            Where id_empresa = {0} And IdInventario = {1};
                        ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarAuxiliares()
                        Limpiar()
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                Case "SegundoConteo"
                    Dim dsc As New DataSet

                    dsc = objnFG.Consultas(String.Format("
                        Select Coalesce([Primer Conteo],0)
                        From ciInventarioFisico
                        Where id_empresa = {0} And IdInventario = {1};
                    ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")), "ValPC")

                    If dsc.Tables(0).Rows(0).Item(0) = false Then
                        MsgBox("No puede enllavar el segundo conteo sin antes haber fijado el primero, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("¿Esta seguro de enllavar el segundo conteo?, recuerde que a partir de este momento no se podrá realizar ninguna actualización", vbYesNo, "Elija una opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                            Update ciInventarioFisico
                            Set
                                [Segundo Conteo] = 1
                            Where id_empresa = {0} And IdInventario = {1};
                        ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarAuxiliares()
                        Limpiar()
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                Case "DPC"
                    Dim frmDPc As New xfDiferenciasPC
                    frmDPc.IdInventario = gvRegistros.GetFocusedRowCellValue("IdInventario")
                    frmDPc.ShowDialog()
                Case "Finalizar"
                    If gvRegistros.GetFocusedRowCellValue("Primer Conteo") Then
                        If MsgBox("¿Esta seguro de dar por finalizado el inventario realizado en esta bodega?", vbYesNo, "Por favor elija su respuesta") = vbYes Then
                            objnFG.EjecutarComando(String.Format("
                                Update ciInventarioFisico
                                Set
                                    Finalizado = 1
                                Where id_empresa = {0} And IdInventario = {1};
                            ", IdEmpresa,
                               gvRegistros.GetFocusedRowCellValue("IdInventario")))
                            MsgBox("Operación realizada con éxito", vbOKOnly, "Felicidades")
                        End If
                    Else
                        MsgBox("El primer conteo debe de estar enllavado para poder finalizar el inventario, verifique para continuar", vbOKOnly, "Advertencia")
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim dd As New DataSet

            Select Case tag
                Case "IA"
                    Try
                        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        dd = objnFG.Consultas(String.Format("
                            SELECT	Id AS IdEquipoProducto,
		                            IdGrupo AS IdEPPadre,
		                            IIF(COALESCE([Codigo Alterno],'') = '',[Nombre Producto],CONCAT([Codigo Alterno],' - ',[Nombre Producto])) As Descripcion,
                                    [Codigo Alterno],
		                            [Unidad Medida],
		                            [Precio Dolarizado],
		                            [Precio Venta],
		                            [unidadesSaldoFinal] AS Existencia,
		                            0 AS Servicio,
		                            0 AS Combo,
		                            0 AS [Combo Dinamico] 
                            FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'','{1}','{2}',{3},'','')
                            WHERE [unidadesSaldoFinal] > 0;
                        ", IdEmpresa,
                           Fecha,
                           Fecha,
                           IIf(glueBodegaM.EditValue = -1, 0, glueBodegaM.EditValue)), "Data")

                        If Validar() Then
                            For i = 0 To dd.Tables(0).Rows.Count - 1
                                objeInv.IdEmpresa = IdEmpresa
                                objeInv.IdInventario = IIf(tID.EditValue = 0, 0, Val(tID.EditValue))
                                objeInv.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                objeInv.Descripcion = teDescripcion.Text
                                objeInv.PrimerConteo = cePC.Checked
                                objeInv.SegundoConteo = ceSC.Checked
                                objeInv.CCSobrante = glueCCSobrante.EditValue
                                objeInv.CCFaltante = glueCCFaltante.EditValue
                                objeInv.Finalizado = False
                                objeInv.Contabilizado = False
                                objeInv.IdAsientoContable = ""
                                objeInv.IdBodega = glueBodegaM.EditValue
                                objeInv.Uc = Usuario
                                objeInv.Um = Usuario

                                objeInvD.IdEmpresa = IdEmpresa
                                objeInvD.IdInventario = Val(tID.EditValue)
                                objeInvD.IdMarbete = ""
                                objeInvD.IdEquipoProducto = dd.Tables(0).Rows(i).Item("IdEquipoProducto") 'rigluevEquipos.GetRowCellValue(i, "IdEquipoProducto")
                                objeInvD.CodigoAlterno = dd.Tables(0).Rows(i).Item("Codigo Alterno") 'rigluevEquipos.GetRowCellValue(i, "Codigo Alterno")
                                objeInvD.Producto = dd.Tables(0).Rows(i).Item("Descripcion") 'gvDetalleEntrada.GetFocusedRowCellValue("Descripcion")
                                objeInvD.PrimerConteo = 0
                                objeInvD.SegundoConteo = 0
                                objeInvD.Sobrante = 0
                                objeInvD.Faltante = 0
                                objeInvD.Existencias = 0.00

                                objnInv.spciInventarioFisico(objeInv, objeInvD)
                                If i = 0 Then
                                    tID.Text = objeInv.IdInventario
                                End If
                            Next i
                        End If
                        CargarDetalle(Val(tID.EditValue))
                        CargarAuxiliares()
                        deFecha.Enabled = False
                        'ActualizarMaestro()
                        'MsgBox(String.Format("Operación Realizada con Exito, El ID de Salida es: '{0}'", tID.Text.ToString), MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Felicidades")
                        'Habilitar(True)
                        'Limpiar()
                        'XtraTabControl1.SelectedTabPageIndex = 0
                        'CargarAP()
                        'ActualizarAP()
                        'Crear = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If gvDetalleEntrada.GetFocusedRowCellValue("Anulada") = False And glueBodegaM.EditValue <> -1 Then
                        Try
                            objnFG.EjecutarComando(String.Format("  Delete From ciSalidasDetalle 
                                                                    Where IdSalida = '{0}' And Id = '{1}' 
                                                                    And id_empresa = {4} And Contador = {5}

                                                                    Update ciEquiposProductosxBodega 
                                                                    Set 
                                                                        [Total Salidas] = [Total Salidas] - {2} 
                                                                    Where Id = '{1}' And IdBodega = {3} And 
                                                                    id_empresa = {4}",
                                                                 tID.Text,
                                                                 gvDetalleEntrada.GetFocusedRowCellValue("Id"),
                                                                 Val(gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")),
                                                                 glueBodegaM.EditValue,
                                                                 IdEmpresa,
                                                                 gvDetalleEntrada.GetFocusedRowCellValue("Contador")))
                            CargarDetalle(tID.Text)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No es posible eliminar este detalle pues ya fue Anulada o no ha seleccionado la bodega correctamente", vbOKOnly, "Advertencia")
                    End If
                Case "Actualizar"
                    CargarAuxiliares()
                    CargarCatalogo()
                    ActualizarMaestro()
                Case "Vista Previa"
                    Dim ds As New DataSet
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrSalidas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If Vercosto Then
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT
                                id_empresa, 
		                        IdSalida, 
		                        Fecha, 
		                        IdRequisa,
		                        Descripcion, 
      	                        [Tipo Salida],
      	                        Aplicada, 
      	                        IdBodega, 
      	                        [Bodega],
      	                        [Recibido Por],
      	                        [Cuenta Contable],
      	                        [Nombre Cuenta Contable],
      	                        [Asiento Contable],
      	                        Contador,
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        Costo, 
      	                        [Total Salida] 
                        FROM dbo.fImprimirSalidas({0},'{1}','{2}','{3}')
                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff, tID.Text), "Salidas")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("
                        SELECT
                                id_empresa, 
		                        IdSalida, 
		                        Fecha, 
		                        IdRequisa,
		                        Descripcion, 
      	                        [Tipo Salida],
      	                        Aplicada, 
      	                        IdBodega, 
      	                        [Bodega],
      	                        [Recibido Por],
      	                        [Cuenta Contable],
      	                        [Nombre Cuenta Contable],
      	                        [Asiento Contable],
      	                        Contador,
      	                        Id, 
      	                        [Codigo Alterno],
      	                        [Nombre Producto], 
      	                        [Unidad Medida], 
      	                        Cantidad,
      	                        0 As Costo, 
      	                        0 As [Total Salida] 
                        FROM dbo.fImprimirSalidas({0},'{1}','{2}','{3}')
                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff, tID.Text), "Salidas")
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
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
                Case "Regresar"
                    CargarAP()
                    Habilitar(True)
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                    ActualizarAP()
                    XtraTabControl1.SelectedTabPageIndex = 0
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBodegaM_Popup(sender As Object, e As EventArgs) Handles glueBodegaM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCCSobrante.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueEquipos_Popup(sender As Object, e As EventArgs) Handles riglueEquipos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub risleEquipos_Popup(sender As Object, e As EventArgs) Handles risleEquipos.Popup
        Dim ctrl As SearchLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueEquipos_EditValueChanged(sender As Object, e As EventArgs) Handles riglueEquipos.EditValueChanged
        Dim vista As GridLookUpEdit = TryCast(sender, GridLookUpEdit)
        FilaProductosServicios = TryCast(vista.Properties.GetRowByKeyValue(vista.EditValue), DataRowView)
    End Sub
End Class
