Imports System.IO
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfSalidasInv
    Dim objnFG As New nFuncionesGenerales
    Dim objeSal As New eSalidas
    Dim objeSalD As New eSalidasDetalle
    Dim objnSal As New nSalidas
    Dim Crear As Boolean = False

    'Dim riglueEquipos As New RepositoryItemGridLookUpEdit
    Dim ritCantidad As New RepositoryItemTextEdit
    Dim ritCosto As New RepositoryItemTextEdit
    Dim riglueMaq As New RepositoryItemGridLookUpEdit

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
                                                        Select  Q1.IdSalida,
                                                                Q1.Contabilizada,
                                                                Q1.IdAsientoContable As [Id Asiento Contable], 
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.IdSolicitud,
                                                                Q1.[Tipo Salida],
                                                                (Select COALESCE(SUM([Total Salida]),0) From ciSalidasDetalle
                                                                    Where id_empresa = Q1.id_empresa And IdSalida = Q1.IdSalida)
                                                                As [Total Salida],
                                                                Q1.Aplicada,
                                                                Q1.Anulada,
                                                                Q1.[Anulada Por],
                                                                Q1.[Fecha Anulacion],
                                                                Q1.IdBodega,
                                                                Q1.IdRequisa,
                                                                Q1.[Entregado Por],
                                                                Q1.[Recibido Por],
                                                                Q1.[Cuenta Contable]
                                                       From ciSalidas As Q1
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And id_empresa = {2} 
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Salidas")
            If dsm.Tables("Salidas").Rows.Count > 0 Then
                If Vercosto Then
                    objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdSalida,
                                                                    Q1.Contador,
                                                                    Q1.Id,
                                                                    Q1.[Codigo Alterno],
                                                                    Q1.[Unidad Medida],
                                                                    Q2.Descripcion,
                                                                    Q1.Cantidad,
                                                                    Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                    Q1.Costo,
                                                                    Q1.[Total Salida],
                                                                    Q1.IdBodega,
                                                                    Q1.Aplicada,
                                                                    Q1.IdEntrada,
                                                                    Q1.[Cantidad Ingresada],
                                                                    Q1.Codigo,
                                                                    Q1.Anulada 
                                                            From ciSalidasDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On Q1.Id = Q2.IdEquipoProducto and Q1.id_empresa = Q2.id_empresa
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "SalidasDetalle")
                Else
                    objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdSalida,
                                                                    Q1.Contador,
                                                                    Q1.Id,
                                                                    Q1.[Codigo Alterno],
                                                                    Q1.[Unidad Medida],
                                                                    Q2.Descripcion,
                                                                    Q1.Cantidad,
                                                                    Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                    0 As Costo,
                                                                    0 As [Total Salida],
                                                                    Q1.IdBodega,
                                                                    Q1.Aplicada,
                                                                    Q1.IdEntrada,
                                                                    Q1.[Cantidad Ingresada],
                                                                    Q1.Codigo,
                                                                    Q1.Anulada 
                                                            From ciSalidasDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On Q1.Id = Q2.IdEquipoProducto and Q1.id_empresa = Q2.id_empresa
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "SalidasDetalle")
                End If
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Salidas").Columns("IdSalida"), dsm.Tables("SalidasDetalle").Columns("IdSalida"), False)
                gcRegistros.DataSource = dsm.Tables("Salidas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False

                If Vercosto = False Then
                    gvRegistros.Columns("Total Salida").Visible = False
                    'gvDetalle.Columns("Costo").Visible = False
                    'gvDetalle.Columns("Total Salida").Visible = False
                Else
                    gvRegistros.Columns("Total Salida").Visible = True
                    gvRegistros.GroupSummary.Add()
                    gvRegistros.Columns.Item("Total Salida").Summary.Add(Data.SummaryItemType.Sum, "Total Salida", "{0:n2}")
                    'gvDetalle.Columns("Costo").Visible = True
                    'gvDetalle.Columns("Total Salida").Visible = True
                End If

                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfSalidasInv_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Me.glueBodegaM.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCC.Properties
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

        ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 and id_empresa = {0}", IdEmpresa), "Bodegas")
        gluevBodegaM.Columns.Clear()
        glueBodegaM.Properties.DataSource = ds.Tables(0)
        glueBodegaM.Properties.ValueMember = "IdBodega"
        glueBodegaM.Properties.DisplayMember = "Descripcion"
        gluevBodegaM.OptionsView.ColumnAutoWidth = False
        gluevBodegaM.BestFitColumns()
        glueBodegaM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Naturaleza,Nivel,Transaccional From cCatalogoContable Where Activa = 1 and id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
            Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT Id,
                                                        [Codigo Alterno],
                                                        COALESCE([Codigo Alterno],' - ',[Nombre Producto]) As [Nombre Producto] FROM 
                                                dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'','','') Order By Id", IdEmpresa, sFecha, glueBodegaM.EditValue), "EcE")
            'riglueEquipos.View.Columns.Clear()
            'riglueEquipos.DataSource = ds.Tables("EcE")
            'riglueEquipos.ValueMember = "Codigo Alterno"
            'riglueEquipos.DisplayMember = "Nombre Producto"
            'riglueEquipos.View.OptionsView.ColumnAutoWidth = False
            'riglueEquipos.View.BestFitColumns()
            'riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup

            risleEquipos.View.Columns.Clear()
            risleEquipos.DataSource = ds.Tables("EcE")
            risleEquipos.ValueMember = "Codigo Alterno"
            risleEquipos.DisplayMember = "Nombre Producto"
            risleEquipos.View.OptionsView.ColumnAutoWidth = False
            risleEquipos.View.BestFitColumns()
            risleEquipos.BestFitMode = BestFitMode.BestFitResizePopup
        End If
    End Sub

    Private Sub CargarDetalle(ByVal IdEntrada As String)
        Dim ds As New DataSet

        CargarAuxiliares()
        ds = objnFG.Consultas(String.Format("Select IdSalida,
                                                    Contador,
                                                    Id,
                                                    [Codigo Alterno],
                                                    [Unidad Medida],
                                                    Cantidad,
                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                    Costo,
                                                    [Total Salida],
                                                    IdBodega,
                                                    Codigo 
                                             From ciSalidasDetalle Where IdSalida = '{0}' and id_empresa = {1}", IdEntrada, IdEmpresa), "SalidasDetalle")
        gvDetalleEntrada.Columns.Clear()
        gcDetalleEntrada.DataSource = ds.Tables(0)
        gvDetalleEntrada.Columns("IdSalida").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Contador").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Id").OptionsColumn.AllowEdit = False
        'gvDetalleEntrada.Columns("Id").ColumnEdit = riglueId
        gvDetalleEntrada.Columns("Id").Width = 100
        gvDetalleEntrada.Columns("Codigo Alterno").ColumnEdit = risleEquipos 'riglueEquipos
        gvDetalleEntrada.Columns("Codigo Alterno").Width = 300
        gvDetalleEntrada.Columns("Cantidad").Width = 130

        gvDetalleEntrada.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
        gvDetalleEntrada.Columns("IdCentroCosto").Width = 90
        gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

        gvDetalleEntrada.Columns("Costo").Width = 130
        gvDetalleEntrada.Columns("Total Salida").Width = 180
        gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Codigo").ColumnEdit = riglueMaq
        gvDetalleEntrada.Columns("Codigo").Width = 200

        ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
        ritCantidad.Mask.EditMask = "n2"
        ritCosto.Mask.MaskType = Mask.MaskType.Numeric
        ritCosto.Mask.EditMask = "n2"
        gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
        gvDetalleEntrada.Columns("Costo").ColumnEdit = ritCosto

        If cbTipoSalida.SelectedText = "SALIDA POR DEVOLUCION DE PRODUCTOS" Then
            gvDetalleEntrada.Columns("Costo").OptionsColumn.AllowEdit = True
        Else
            gvDetalleEntrada.Columns("Costo").OptionsColumn.AllowEdit = False
        End If

        gvDetalleEntrada.Columns("Total Salida").OptionsColumn.AllowEdit = False

        If Vercosto Then
            gvDetalleEntrada.Columns("Costo").Visible = True
            gvDetalleEntrada.Columns("Total Salida").Visible = True
            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n4}")
            gvDetalleEntrada.Columns.Item("Total Salida").Summary.Add(Data.SummaryItemType.Sum, "Total Salida", "{0:n6}")
        Else
            gvDetalleEntrada.Columns("Costo").Visible = False
            gvDetalleEntrada.Columns("Total Salida").Visible = False
            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n4}")
            'gvDetalleEntrada.Columns.Item("Total Salida").Summary.Add(Data.SummaryItemType.Sum, "Total Salida", "{0:n6}")
        End If

        gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            tDescripcion.Text = String.Empty
            teEP.Text = String.Empty
            teRP.Text = String.Empty
            teIdRequisa.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueBodegaM.EditValue = -1
            glueCC.EditValue = "-1"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarMaestro()
        Dim FechaAux As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        objnFG.EjecutarComando(String.Format("Update ciSalidas Set Fecha = '{0}', Descripcion = '{1}', /*IdProyecto = '{2}',*/ [Tipo Salida] = '{3}', IdRequisa = '{4}', IdBodega = {5},
                                             [Recibido Por] = '{6}', [Entregado Por] = '{7}', [Cuenta Contable] = '{10}' Where IdSalida = '{8}' and id_empresa = {9}",
                                             FechaAux, tDescripcion.Text, 0, IIf(glueBodegaM.EditValue <> 1, "Salida a Proyectos", "Salida Local (ADMINISTRACION)"),
                                             teIdRequisa.Text, glueBodegaM.EditValue, teRP.Text, teEP.Text, tID.Text, IdEmpresa, glueCC.EditValue))
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción de la entrada es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueBodegaM.EditValue = -1 Then
            MsgBox("Debe seleccionar la bodega a la cual pertenece la solicitud del o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBodegaM.Focus()
        ElseIf glueCC.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable a la que se cargarán el o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCC.Focus()
        ElseIf teRP.Text = vbNullString Then
            MsgBox("Es necesario Especificar el nombre de la persona que recibe el o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.teRP.Focus()
        ElseIf teRP.Text = vbNullString Then
            Validar = False
            MsgBox("Debe de especificar el nombre de la persona que Recibe los Artículos", vbOKOnly, "Advertencia")
            teRP.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf cbTipoSalida.Text = vbNullString Then
            MsgBox("Es necesario Especificar el tipo de Salida", vbOKOnly, "Advertencia")
            Validar = False
            Me.cbTipoSalida.Focus()
        ElseIf glueCC.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("La Cuenta Contable seleccionada debe ser Transaccional, por favor verifique")
            Validar = False
            Me.glueCC.Focus()
        End If
    End Function

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Dim Id As String = String.Empty
        Dim UM As String = String.Empty
        Dim CA As String = String.Empty

        'If e.Column.FieldName.ToString = "Id" Then
        '    Dim ds As New DataSet
        '    ds = objnFG.Consultas(String.Format("Select [Unidad Medida] From ciCatalogoEP Where IdEquipoProducto = '{0}' and id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("Id"), IdEmpresa), "Consulta")
        '    gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", ds.Tables(0).Rows(0).Item(0))
        'End If
        If e.Column.FieldName.ToString = "Codigo Alterno" Then
            If IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")) Then
                MsgBox(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"))
            Else
                BuscarProducto(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), Id, UM)
            End If
            gvDetalleEntrada.SetFocusedRowCellValue("Id", Id)
            gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", UM)
        End If
    End Sub

    Private Sub BuscarProducto(ByRef CodigoAlterno As String, ByRef Id As String, ByRef UM As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Unidad Medida] From ciCatalogoEP Where [Codigo Alterno] = '{0}' And id_empresa = {1}", CodigoAlterno, IdEmpresa), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(1)
        Else
            Id = String.Empty
            UM = String.Empty
        End If
    End Sub

    Private Sub BuscarProductoId(ByRef IdEP As String, ByRef Id As String, ByRef UM As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Unidad Medida] From ciCatalogoEP Where IdEquipoProducto = '{0}' And id_empresa = {1}", IdEP, IdEmpresa), "Consulta")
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
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Id"), "")
        'Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Codigo Alterno"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Contador"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Salida"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdBodega"), glueBodegaM.EditValue)
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() Then
                objeSal.IdEmpresa = IdEmpresa
                objeSal.IdSalida = IIf(tID.Text = "Esperando...", "Esperando...", tID.Text)
                objeSal.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeSal.Descripcion = tDescripcion.Text
                objeSal.IdProyecto = 0
                objeSal.IdFacturaRenta = ""
                objeSal.IdHojaTrabajo = ""
                objeSal.IdSolicitud = ""
                objeSal.TipoSalida = cbTipoSalida.Text
                objeSal.Aplicada = False
                objeSal.Anulada = False
                objeSal.AnuladaPor = ""
                objeSal.EntregadoPor = teEP.Text
                objeSal.RecibidoPor = teRP.Text
                objeSal.IdBodega = glueBodegaM.EditValue
                objeSal.CuentaContable = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
                objeSal.IdRequisa = teIdRequisa.Text
                objeSal.Uc = Usuario
                objeSal.Um = Usuario

                objeSalD.IdEmpresa = IdEmpresa
                objeSalD.Contador = gvDetalleEntrada.GetFocusedRowCellValue("Contador")
                objeSalD.Id = gvDetalleEntrada.GetFocusedRowCellValue("Id")
                objeSalD.CodigoAlterno = gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")
                objeSalD.UnidadMedida = gvDetalleEntrada.GetFocusedRowCellValue("Unidad Medida")
                objeSalD.Cantidad = gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")

                objeSalD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                objeSalD.Costo = gvDetalleEntrada.GetFocusedRowCellValue("Costo")
                objeSalD.IdBodega = glueBodegaM.EditValue
                objeSalD.Codigo = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Codigo")), "", gvDetalleEntrada.GetFocusedRowCellValue("Codigo"))
                objeSalD.Aplicada = False

                objnSal.acSalidasPC(objeSal, objeSalD)
                tID.Text = objeSal.IdSalida
                CargarDetalle(tID.Text)
                CargarAuxiliares()
                deFecha.Enabled = False
            Else
                CargarDetalle(tID.Text)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)

        Dim ds As New DataSet
        Dim dt As New DataSet

        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
        Dim Linea As GridColumn = Vista.Columns("Contador")
        Dim Existencias As Double
        Dim SinAplicar As Double

        Dim cId As GridColumn = Vista.Columns("Id")
        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        Dim vId As String = CType(Vista.GetRowCellValue(e.RowHandle, cId), String)
        Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
        Dim vLinea As Integer = CType(Vista.GetRowCellValue(e.RowHandle, Linea), Integer)

        ds = objnFG.Consultas(String.Format("Select COALESCE(Existencia,0) From dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'{3}','{4}','{5}');",
                                                        IdEmpresa, Fecha, glueBodegaM.EditValue, vId, Microsoft.VisualBasic.Left(vId, 2), Microsoft.VisualBasic.Left(vId, 6)), "VerificaSaldo")
        If ds.Tables(0).Rows.Count > 0 Then
            Existencias = ds.Tables(0).Rows(0).Item(0)
        Else
            Existencias = 0
        End If

        dt = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Cantidad),0)
                                             From ciSalidas As cs
                                             Inner Join ciSalidasDetalle As csd On 
                                                csd.id_empresa = cs.id_empresa And
                                                csd.IdSalida = cs.IdSalida
                                             Where cs.id_empresa = {0} And 
                                             cs.Fecha <= '{1}' And
                                             csd.Id = '{2}' And 
                                             cs.Aplicada = 0 And 
                                             csd.Id NOT IN (
                                                Select Q1.Id
                                                From ciSalidasDetalle As Q1 
                                                Where Q1.id_empresa = cs.id_empresa And
                                                Q1.Contador = {3}
                                             ); ", IdEmpresa, Fecha, vId, vLinea), "Validar")

        If ds.Tables(0).Rows.Count > 0 Then
            SinAplicar = dt.Tables(0).Rows(0).Item(0)
        Else
            SinAplicar = 0
        End If


        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
        ElseIf (Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) + SinAplicar) > Existencias Then
            e.Valid = False
            If SinAplicar > 0 Then
                Vista.SetColumnError(cCantidad, "La Cantidad solicitada tiene productos sin aplicar y es mayor que la Cantidad de existencia disponible, por favor verifique")
            Else
                Vista.SetColumnError(cCantidad, "La Cantidad solicitada es mayor que la Cantidad de existencia disponible, por favor verifique")
            End If
        ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim ds As New DataSet
        If gvRegistros.GetFocusedRowCellValue("Anulada") = True Or gvRegistros.GetFocusedRowCellValue("Aplicada") = True Then
            MsgBox("Esta entrada no puede ser modificado porque puede estar Aplicada o Anulada", vbOKOnly, "Advertencia")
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
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdSalida")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
        glueCC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Cuenta Contable")), "-1", gvRegistros.GetFocusedRowCellValue("Cuenta Contable"))
        teRP.Text = gvRegistros.GetFocusedRowCellValue("Recibido Por")
        teEP.Text = gvRegistros.GetFocusedRowCellValue("Entregado Por")
        teIdRequisa.Text = gvRegistros.GetFocusedRowCellValue("IdRequisa")
        cbTipoSalida.Text = gvRegistros.GetFocusedRowCellValue("Tipo Salida")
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
        teEP.Text = gluevBodegaM.GetFocusedRowCellValue("Responsable")
        CargarCatalogo()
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
                    teIdRequisa.Focus()
                    tID.Text = "Esperando..."
                    CargarDetalle(tID.Text)
                    Crear = True
                    deFecha.Enabled = True
                    glueBodegaM.EditValue = -1
                    glueCC.EditValue = "-1"
                Case "Desaplicar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizada") = True And gvRegistros.GetFocusedRowCellValue("Id Asiento Contable") <> "" Then
                        MsgBox("La Salida ya se encuentra Contabilizada, por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Or gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        Try
                            objnSal.spciDesaplicarSalidas(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdSalida"), Usuario)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            ActualizarAP()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No se puede desaplicar la Salida porque no esta Aplicada o esta Anulada", vbOKOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrSalidas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                        FROM dbo.fImprimirSalidas({0},'{1}','{2}','')
                                                                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff), "Salidas")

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
                Case "Borrar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            deFecha.Focus()
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Then
                            MsgBox("La Salida no puede ser Borrada porque esta Aplicada, por favor Desaplique primero", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                                objnFG.EjecutarComando(String.Format("  DELETE FROM ciSalidasDetalle WHERE id_empresa = {0} AND IdSalida = '{1}';
                                                                        DELETE FROM ciSalidas WHERE id_empresa = {0} AND IdSalida = '{1}';", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdSalida")))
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
                Case "Impresion Individual"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrSalidas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If Vercosto Then
                        Informe.DataSource = objnFG.Consultas(String.Format("   
                        SELECT  id_empresa, 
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
                        ORDER BY [Nombre Producto];",
                    IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdSalida")), "Salidas")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("   
                        SELECT  id_empresa, 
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
                        ORDER BY [Nombre Producto];",
                    IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdSalida")), "Salidas")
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
                        objnSal.spciDespacharSalidas(tID.Text, Usuario, IdEmpresa)
                        MsgBox(String.Format("Operación Realizada con Exito, El ID de Salida es: '{0}'", tID.Text.ToString), MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Felicidades")
                        Habilitar(True)
                        Limpiar()
                        XtraTabControl1.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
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
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBodegaM_Popup(sender As Object, e As EventArgs) Handles glueBodegaM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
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
End Class
