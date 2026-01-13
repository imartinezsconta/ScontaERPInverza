Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Repository
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors
Imports System.IO

Public Class xffaCotizacion
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaCotizacion
    Dim objeFacD As New efaCotizacionDetalle
    Dim objnFac As New nCotizacion

    Dim Crear As Boolean = False
    Dim Moneda As String = String.Empty
    Dim TC As Double
    Dim IdBodegaRegalia As Integer
    Dim AplicaDescuento As Boolean = False

    Dim ritCantidad As New RepositoryItemTextEdit
    Dim ritCosto As New RepositoryItemTextEdit
    Dim FilaProductosServicios As DataRowView
    Dim DobleClick As Boolean = False

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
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
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY; 
                                                        DELETE FROM faCotizacion 
                                                        WHERE id_empresa = {2} and IdCotizacion NOT IN (SELECT IdCotizacion FROM faCotizacionDetalle Where id_empresa = {2});
                                                        Select  Q1.IdCotizacion,
                                                                Q1.[Tipo Factura],
                                                                Q1.Fecha,
                                                                Q1.IdCliente,
                                                                Case When Q2.[Razon Social] = 'CLIENTE CONTADO'
                                                                    THEN Q1.[Cliente Contado]
                                                                    ELSE Q2.[Razon Social]
                                                                END AS [Razon Social],
                                                                Q1.IdVendedor,
                                                                Q3.[Nombre Completo],
                                                                Q1.Descripcion,
                                                                Q1.Moneda,
                                                                Case When Q1.Moneda = 'Cordobas' And Q1.Anulada = 0 
                                                                    Then Q1.[Sub Total] Else 0 
                                                                End As [Sub Total C$],
                                                                Case When Q1.Moneda = 'Cordobas' And Q1.Anulada = 0 
                                                                    Then Q1.Descuento Else 0 
                                                                End As [Descuento C$],
                                                                Case When Q1.Moneda = 'Cordobas' And Q1.Anulada = 0 
                                                                    Then Q1.IVA Else 0 
                                                                End As [IVA C$],
                                                                Case When Q1.Moneda = 'Cordobas' And Q1.Anulada = 0 
                                                                    Then Q1.[Total Cotizacion] Else 0 
                                                                End As [Total Cotizacion C$],
                                                                Case When Q1.Moneda = 'Dolares' And Q1.Anulada = 0 
                                                                    Then Q1.[Sub Total USD] Else 0 
                                                                End As [Sub Total USD$],
                                                                Case When Q1.Moneda = 'Dolares' And Q1.Anulada = 0 
                                                                    Then Q1.[Descuento USD] Else 0 
                                                                End As [Descuento USD$],
                                                                Case When Q1.Moneda = 'Dolares' And Q1.Anulada = 0 
                                                                    Then Q1.[IVA USD] Else 0 
                                                                End As [IVA USD$],
                                                                Case When Q1.Moneda = 'Dolares' And Q1.Anulada = 0 
                                                                    Then Q1.[Total Cotizacion USD] Else 0 End 
                                                                As [Total Cotizacion USD$],
                                                                Q1.[Tipo Cambio],
                                                                Q1.[Validez],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.IdBodega,
                                                                Q1.Exportacion,
                                                                Q1.Gravado,
                                                                Q1.Excento,
                                                                Q1.Exonerado,
                                                                Coalesce(Q1.Aprobada,'0') As Aprobada,
                                                                Coalesce(Q1.[Aprobada Por],'') As [Aprobada Por],
                                                                Q1.[Fecha Aprobacion],
                                                                Coalesce(Q1.Anulada,'0') As Anulada,
                                                                Coalesce(Q1.[Anulada Por],'') As [Anulada Por],
                                                                Q1.[Fecha Anulacion],
                                                                Coalesce(Q1.IdFactura,'') As IdFactura,
                                                                Coalesce(Q1.IdDescuento,0) As IdDescuento,
                                                                Coalesce(Q1.[Descuento Global],0.00) As [Descuento Global],
                                                                Q1.uc,
                                                                Q1.fc,
                                                                Q1.um,
                                                                Q1.fm
                                                        From faCotizacion As Q1 
                                                        Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q1.id_empresa = Q2.id_empresa 
                                                        Left Join faVendedores As Q3 On Q1.IdVendedor = Q3.IdVendedor And Q1.id_empresa = Q3.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} Order By Q1.IdCotizacion,Q1.Fecha",
                                                       Fi,
                                                       Ff,
                                                       IdEmpresa), "Cotizaciones")
            If dsm.Tables("Cotizaciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdCotizacion,
                                                                    Q1.IdEquipoProducto,
                                                                    Q1.[Nombre Producto],
                                                                    Q1.Indice,
                                                                    Q2.Descripcion,
                                                                    Q1.[Unidad Medida],
                                                                    Q1.Cantidad,
                                                                    Q1.[Descuento %],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Precio Unitario] Else 0 End As [Precio Unitario C$],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Descuento Valor] Else 0 End As [Descuento Valor C$],
                                                                    Q1.[Excento IVA],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[IVA] Else 0 End As [IVA C$],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Total Cotizacion] Else 0 End As [Total Cotizacion C$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Precio Unitario USD] Else 0 End As [Precio Unitario USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Descuento Valor USD] Else 0 End As [Descuento Valor USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[IVA USD] Else 0 End As [IVA USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Total Cotizacion USD] Else 0 End As [Total Cotizacion USD$],
                                                                    Q1.Anulada,
                                                                    Q1.IdBodega,
                                                                    Coalesce(Q1.Combo,0) As Combo,
                                                                    Coalesce(Q1.[Combo Dinamico],0) As [Combo Dinamico]
                                                           From faCotizacionDetalle As Q1 
                                                           Inner Join ciCatalogoEP Q2 on Q1.IdEquipoProducto = Q2.IdEquipoProducto And Q1.id_empresa = Q2.id_empresa 
                                                           Inner Join faCotizacion As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdCotizacion = Q3.IdCotizacion 
                                                           Where Q1.id_empresa = {0} And Q1.Imprimible = 1", IdEmpresa), "CotizacionDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Cotizaciones").Columns("IdCotizacion"), dsm.Tables("CotizacionDetalle").Columns("IdCotizacion"), False)
                gcRegistros.DataSource = dsm.Tables("Cotizaciones")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento C$").Summary.Add(Data.SummaryItemType.Sum, "Descuento C$", "{0:n2}")
                gvRegistros.Columns.Item("IVA C$").Summary.Add(Data.SummaryItemType.Sum, "IVA C$", "{0:n2}")
                gvRegistros.Columns.Item("Total Cotizacion C$").Summary.Add(Data.SummaryItemType.Sum, "Total Cotizacion C$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento USD$").Summary.Add(Data.SummaryItemType.Sum, "Descuento USD$", "{0:n2}")
                gvRegistros.Columns.Item("IVA USD$").Summary.Add(Data.SummaryItemType.Sum, "IVA USD$", "{0:n2}")
                gvRegistros.Columns.Item("Total Cotizacion USD$").Summary.Add(Data.SummaryItemType.Sum, "Total Cotizacion USD$", "{0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarBodegaRegalia()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,0) From ciBodegas Where id_empresa = {0} And [Bodega Regalias] = 1", IdEmpresa), "ValidaBodega")
            If ds.Tables(0).Rows.Count > 0 Then
                IdBodegaRegalia = ds.Tables(0).Rows(0).Item(0)
            Else
                IdBodegaRegalia = 0
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = "0"
            deFecha.EditValue = Now
            tDescripcion.Text = String.Empty
            glueClientes.EditValue = -1
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueBodegaM.EditValue = -1
            glueVendedor.EditValue = -1
            rgOpc.SelectedIndex = -1
            glueDescuentoGlobal.EditValue = -1
            teDescPorcentaje.EditValue = "0.00"
            ceExportacion.Checked = False
            ceGravado.Checked = False
            ceExcento.Checked = False
            ceExonerado.Checked = False
            seDiasCredito.EditValue = 0
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xffaCotizacion_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ds As New DataSet

        With Me.glueClientes.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueVendedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        ds = objnFG.Consultas(String.Format("Select Case When Count(IdCliente) Is Null Then 0 Else Count(IdCliente) End " &
                                            "From faClientes Where id_empresa = {0}", IdEmpresa), "Clientes")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            MsgBox("No se pueden registrar Facturas porque no hay Clientes grabados, por favor verifique", vbOKOnly, "Advertencia")
            wuiBotones.Buttons(0).Properties.Enabled = False
            wuiBotones.Buttons(1).Properties.Enabled = False
            wuiBotones.Buttons(2).Properties.Enabled = False
            wuiBotones.Buttons(3).Properties.Enabled = False
            wuiBotones.Buttons(4).Properties.Enabled = False
            wuiBotones.Buttons(5).Properties.Enabled = False
            wuiBotones.Buttons(6).Properties.Enabled = False
            wuiBotones.Buttons(7).Properties.Enabled = True
        Else
            wuiBotones.Buttons(0).Properties.Enabled = True
            wuiBotones.Buttons(1).Properties.Enabled = True
            wuiBotones.Buttons(2).Properties.Enabled = True
            wuiBotones.Buttons(3).Properties.Enabled = True
            wuiBotones.Buttons(4).Properties.Enabled = True
            wuiBotones.Buttons(5).Properties.Enabled = True
            wuiBotones.Buttons(6).Properties.Enabled = True
            wuiBotones.Buttons(7).Properties.Enabled = True

            CargarAP()
            Habilitar(True)
            CargarBodegaRegalia()
            ActualizarAP()
            wuiBotones.Buttons(3).Properties.Enabled = True

            With Me.glueBodegaM.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueClientes.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueVendedor.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCentroCosto
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueProductosServicios
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        End If
        'If RegistraVehiculos Then
        '    wuiBotones.Buttons(5).Properties.Visible = True
        'Else
        '    wuiBotones.Buttons(5).Properties.Visible = False
        'End If
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            Dim sRS As New GridColumn

            ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Bodegas")
            gluevBodegaM.Columns.Clear()
            glueBodegaM.Properties.DataSource = ds.Tables(0)
            glueBodegaM.Properties.ValueMember = "IdBodega"
            glueBodegaM.Properties.DisplayMember = "Descripcion"
            gluevBodegaM.OptionsView.ColumnAutoWidth = False
            gluevBodegaM.BestFitColumns()
            glueBodegaM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdCliente,
                                                    Q1.[RUC-Cedula],
                                                    Q1.[Razon Social],
                                                    COALESCE(Q1.[Dias Credito],0) AS [Dias Credito],
                                                    Q1.Celular,
                                                    Q1.[Cuenta Contable]
                                            From faClientes As Q1 
                                            --Left Join faDescuentos As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdDescuento = Q2.IdDescuento 
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")

            glueClientes.Properties.DataSource = ds.Tables(0)
            glueClientes.Properties.ValueMember = "IdCliente"
            glueClientes.Properties.DisplayMember = "Razon Social"

            gcIdCliente.FieldName = "IdCliente"
            gcRUC.FieldName = "RUC-Cedula"
            gcRS.FieldName = "Razon Social"
            gcRS.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains
            gcDC.FieldName = "Dias Credito"
            gcCelular.FieldName = "Celular"
            gcCC.FieldName = "Cuenta Contable"
            'gcIdDescuento.FieldName = "IdDescuento"
            'gcDescripcion.FieldName = "Descripcion"
            'gcVI.FieldName = "Vigencia Inicio"
            'gcVF.FieldName = "Vigencia Fin"

            gluevClientes.OptionsView.ColumnAutoWidth = False
            gluevClientes.BestFitColumns()
            glueClientes.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * From faVendedores Where id_empresa = {0}", IdEmpresa), "Vendedores")
            gluevVendedor.Columns.Clear()
            glueVendedor.Properties.DataSource = ds.Tables(0)
            glueVendedor.Properties.ValueMember = "IdVendedor"
            glueVendedor.Properties.DisplayMember = "Nombre Completo"
            gluevVendedor.OptionsView.ColumnAutoWidth = False
            gluevVendedor.BestFitColumns()
            glueVendedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdDescuento,
                                                        Descripcion,
                                                        (Porcentaje * 100) As Porcentaje,
                                                        Activo
                                                From faDescuentos 
                                                Where id_empresa = {0} And 
                                                Activo = 1;", IdEmpresa), "DescuentoGlobal")
            gluevDescuentoGlobal.Columns.Clear()
            glueDescuentoGlobal.Properties.DataSource = ds.Tables(0)
            glueDescuentoGlobal.Properties.ValueMember = "IdDescuento"
            glueDescuentoGlobal.Properties.DisplayMember = "Descripcion"
            gluevDescuentoGlobal.OptionsView.ColumnAutoWidth = False
            gluevDescuentoGlobal.BestFitColumns()
            glueDescuentoGlobal.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarCatalogo()
        Try
            If glueBodegaM.EditValue.ToString <> "-1" And glueBodegaM.EditValue.ToString <> "" Then
                Dim ds As New DataSet
                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                'If CrearCombo Then
                'Se comentarió esto porque al final para facturar es necesario tener todos los productos creados, tanto sencillos como de combos
                'Isaac Martínez - 2022/05/26

                ds = objnFG.Consultas(String.Format("Update ciCatalogoEp Set [Precio Dolarizado] = 0 Where id_empresa = {1} And [Precio Dolarizado] Is Null;
                                                     SELECT	Id AS IdEquipoProducto,
		                                                    IdGrupo AS IdEPPadre,
		                                                    IIF(COALESCE([Codigo Alterno],'') = '',[Nombre Producto],CONCAT([Codigo Alterno],' - ',[Nombre Producto])) As Descripcion,
		                                                    [Unidad Medida],
		                                                    [Precio Dolarizado],
		                                                    [Precio Venta],
		                                                    [unidadesSaldoFinal] AS Existencia,
		                                                    0 AS Servicio,
		                                                    0 AS Combo,
		                                                    0 AS [Combo Dinamico] 
                                                    FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'','{1}','{2}',{3},'','')
                                                    WHERE [unidadesSaldoFinal] >= 0
                                                    UNION ALL
                                                    Select  Q1.IdEquipoProducto,
                                                            Q1.IdEPPadre,
                                                            IIF(COALESCE(Q1.[Codigo Alterno],'') = '',Q1.Descripcion,CONCAT(Q1.[Codigo Alterno],' - ',Q1.Descripcion)) As Descripcion,
                                                            Q1.[Unidad Medida],
                                                            Q1.[Precio Dolarizado],
                                                            Q1.[Precio Venta],
                                                            0 AS Existencia,
                                                            Q1.Servicio,
                                                            Q1.Combo,
                                                            Q1.[Combo Dinamico]
                                                    From ciCatalogoEP As Q1 
                                                    Where Q1.Activa = 1 And Q1.Transaccional = 1 And 
                                                    Q1.Servicio = 1 And Q1.id_empresa = {0} And Q1.Combo = 0 And Q1.[Combo Dinamico] = 0;",
                                                    IdEmpresa,
                                                    Fecha,
                                                    Fecha,
                                                    IIf(glueBodegaM.EditValue = -1, 0, glueBodegaM.EditValue)), "Equipos")

                riglueProductosServicios.View.Columns.Clear()
                riglueProductosServicios.DataSource = ds.Tables("Equipos")
                riglueProductosServicios.ValueMember = "IdEquipoProducto"
                riglueProductosServicios.DisplayMember = "Descripcion" '"IdEquipoProducto"
                riglueProductosServicios.View.OptionsView.ColumnAutoWidth = False
                riglueProductosServicios.BestFitMode = BestFitMode.BestFitResizePopup
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdCotizacion As String)
        Dim ds As New DataSet

        Try
            CargarAuxiliares()
            If Moneda = "C$" Then
                ds = objnFG.Consultas(String.Format("Select IdCotizacion,
                                                            IdEquipoProducto,
                                                            [Nombre Producto],
                                                            Indice,
                                                            [Unidad Medida],  
                                                            Cantidad,
                                                            [Precio Unitario],
                                                            Case When [Descuento %] Is Null Then 0 Else [Descuento %] End As [Descuento %],
                                                            Case When [Descuento Valor] Is Null Then 0 Else [Descuento Valor] End As [Descuento Valor],
                                                            [Excento IVA],
                                                            IVA,
                                                            [Total Cotizacion],
                                                            Regalia,
                                                            IdBodega,
                                                            Coalesce(Combo,0) As Combo,
                                                            Coalesce([Combo Dinamico],0) As [Combo Dinamico]
                                                    From faCotizacionDetalle Where IdCotizacion = '{0}' And id_empresa = {1} And Imprimible = 1",
                                                    IdCotizacion, IdEmpresa), "CotizacionDetalle")
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)

                gvDetalleEntrada.Columns("IdCotizacion").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Indice").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo Dinamico").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdEquipoProducto").ColumnEdit = riglueProductosServicios
                gvDetalleEntrada.Columns("IdEquipoProducto").Width = 100

                gvDetalleEntrada.Columns("Nombre Producto").Width = 500
                gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Cantidad").Width = 130
                gvDetalleEntrada.Columns("Descuento %").Width = 100
                gvDetalleEntrada.Columns("Descuento Valor").Width = 130
                gvDetalleEntrada.Columns("Precio Unitario").Width = 130
                gvDetalleEntrada.Columns("Total Cotizacion").Width = 180
                gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False

                ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
                ritCantidad.Mask.EditMask = "n2"
                ritCosto.Mask.MaskType = Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n4"
                ritDescuento.Mask.MaskType = Mask.MaskType.Numeric
                ritDescuento.Mask.EditMask = "P6"
                ritDescuentoValor.Mask.MaskType = Mask.MaskType.Numeric
                ritDescuentoValor.Mask.EditMask = "n4"

                gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
                gvDetalleEntrada.Columns("Precio Unitario").ColumnEdit = ritCosto
                gvDetalleEntrada.Columns("Descuento %").ColumnEdit = ritDescuento
                gvDetalleEntrada.Columns("Descuento Valor").ColumnEdit = ritDescuentoValor

                gvDetalleEntrada.Columns("Precio Unitario").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Total Cotizacion").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Descuento Valor").Summary.Add(Data.SummaryItemType.Sum, "Descuento Valor", "{0:n2}")
                gvDetalleEntrada.Columns.Item("IVA").Summary.Add(Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Total Cotizacion").Summary.Add(Data.SummaryItemType.Sum, "Total Cotizacion", "{0:n2}")

                gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            Else
                ds = objnFG.Consultas(String.Format("Select IdCotizacion,
                                                            IdEquipoProducto,
                                                            [Nombre Producto],
                                                            Indice,
                                                            [Unidad Medida],
                                                            Cantidad,
                                                            [Precio Unitario USD],
                                                            Case When [Descuento %] Is Null Then 0 Else [Descuento %] End As [Descuento %],
                                                            Case When [Descuento Valor USD] Is Null Then 0 Else [Descuento Valor USD] End As [Descuento Valor USD],
                                                            [Excento IVA],
                                                            [IVA USD],
                                                            [Total Cotizacion USD],
                                                            Regalia,
                                                            IdBodega,
                                                            Coalesce(Combo,0) As Combo,
                                                            Coalesce([Combo Dinamico],0) As [Combo Dinamico]
                                                    From faCotizacionDetalle Where IdCotizacion = '{0}' And id_empresa = {1} And Imprimible = 1",
                                                IdCotizacion, IdEmpresa), "CotizacionDetalle")
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)
                gvDetalleEntrada.Columns("IdCotizacion").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Indice").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo Dinamico").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdEquipoProducto").ColumnEdit = riglueProductosServicios

                gvDetalleEntrada.Columns("IdEquipoProducto").Width = 100
                gvDetalleEntrada.Columns("Nombre Producto").Width = 500
                gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Cantidad").Width = 130
                gvDetalleEntrada.Columns("Descuento %").Width = 100
                gvDetalleEntrada.Columns("Descuento Valor USD").Width = 130
                gvDetalleEntrada.Columns("Precio Unitario USD").Width = 130
                gvDetalleEntrada.Columns("Total Cotizacion USD").Width = 180
                gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False

                ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
                ritCantidad.Mask.EditMask = "n2"
                ritCosto.Mask.MaskType = Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n4"
                ritDescuento.Mask.MaskType = Mask.MaskType.Numeric
                ritDescuento.Mask.EditMask = "P6"

                gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
                gvDetalleEntrada.Columns("Precio Unitario USD").ColumnEdit = ritCosto
                gvDetalleEntrada.Columns("Descuento %").ColumnEdit = ritDescuento

                gvDetalleEntrada.Columns("Precio Unitario USD").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Total Cotizacion USD").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n4}")
                gvDetalleEntrada.Columns.Item("Descuento Valor USD").Summary.Add(Data.SummaryItemType.Sum, "Descuento Valor USD", "{0:n2}")
                gvDetalleEntrada.Columns.Item("IVA USD").Summary.Add(Data.SummaryItemType.Sum, "IVA USD", "{0:n4}")
                gvDetalleEntrada.Columns.Item("Total Cotizacion USD").Summary.Add(Data.SummaryItemType.Sum, "Total Cotizacion USD", "{0:n4}")

                gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarMaestro()
        Dim FechaAux As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        Dim DescuentoGlobal As Double = 0.00

        If glueDescuentoGlobal.EditValue Is Nothing Then
            DescuentoGlobal = 0.00
        ElseIf glueDescuentoGlobal.EditValue <= 0 Then
            DescuentoGlobal = 0.00
        Else
            DescuentoGlobal = glueDescuentoGlobal.GetSelectedDataRow("Porcentaje")
        End If

        objnFG.EjecutarComando(String.Format("DECLARE @TF AS VARCHAR(50) = '{8}',
		                                              @Porcentaje AS NUMERIC(18,2) = {19};

                                            UPDATE faCotizacionDetalle
                                            SET
                                                [Descuento %] = @Porcentaje
                                            WHERE id_empresa = {11} AND IdCotizacion = '{10}';

                                            UPDATE faCotizacion 
                                            SET 
                                                Descripcion = '{0}',
                                                Fecha = '{2}', 
                                                [Validez] = {4}, 
                                                [Fecha Vencimiento] = DATEADD(DAY,{4},Fecha), 
                                                IdCliente = {5}, 
                                                IdBodega = {6}, 
                                                [Sub Total] = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) FROM faCotizacionDetalle AS cfd  
                                                                WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                Descuento = (SELECT SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle AS cfd  
                                                                WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                IVA = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle AS cfd  
                                                                WHERE cfd.IdCotizacion = '{10}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {11} AND cfd.Imprimible = 1) * 0.15, 
                                                [Total Cotizacion] = (SELECT SUM(cfd.[Total Cotizacion]) FROM faCotizacionDetalle AS cfd  
                                                                    WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                [Sub Total USD] = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) FROM faCotizacionDetalle AS cfd  
                                                                    WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [Descuento USD] = (SELECT SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle AS cfd  
                                                                    WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [IVA USD] = ((SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle AS cfd  
                                                                WHERE cfd.IdCotizacion = '{10}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {11} AND cfd.Imprimible = 1) * 0.15)/{7}, 
                                                [Total Cotizacion USD] = (SELECT SUM(cfd.[Total Cotizacion]) FROM faCotizacionDetalle AS cfd  
                                                                        WHERE cfd.IdCotizacion = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [Tipo Cambio] = {7}, 
                                                [Tipo Factura] = '{8}', 
                                                Moneda = '{12}', 
                                                Exportacion = '{13}',
                                                Gravado = '{14}',
                                                Excento = '{15}',
                                                Exonerado = '{16}',
                                                um = '{9}', 
                                                fm = GETDATE(),
                                                IdVendedor = {17},
                                                [Cliente Contado] = '{18}',
                                                [Descuento Global] = {19},
                                                IdDescuento = {20}
                                            WHERE IdCotizacion = '{10}' AND id_empresa = {11}",
        tDescripcion.Text, "", FechaAux, IIf(rgOpc.SelectedIndex = 0, 0, 1), seDiasCredito.EditValue,
        glueClientes.EditValue, glueBodegaM.EditValue, Val(teTC.EditValue), IIf(rgOpc.SelectedIndex = 0, "Contado", "Crédito"),
        Usuario, tID.EditValue, IdEmpresa, IIf(Moneda = "C$", "Cordobas", "Dolares"), ceExportacion.Checked,
        ceGravado.Checked, ceExcento.Checked, ceExonerado.Checked, glueVendedor.EditValue, teClienteContado.EditValue,
        DescuentoGlobal, glueDescuentoGlobal.EditValue))
    End Sub

    Private Function ObtenerPrecioVentaCatalogo(Id As String) As Double
        Dim dw As New DataSet
        Dim Pv As Double = 0

        Try
            dw = objnFG.Consultas(String.Format("Select [Precio Venta],[Precio Dolarizado] From ciCatalogoEP Where id_empresa = {0} " &
                                                            "And IdEquipoProducto = '{1}'", IdEmpresa, Id), "ValidaP")
            If Moneda = "USD$" And dw.Tables(0).Rows(0).Item(1) Then
                Pv = dw.Tables(0).Rows(0).Item(0)
            ElseIf Moneda = "USD$" And dw.Tables(0).Rows(0).Item(1) = False Then
                Pv = Math.Round(dw.Tables(0).Rows(0).Item(0) / BuscarTC(), 2)
            ElseIf Moneda = "C$" And dw.Tables(0).Rows(0).Item(1) Then
                Pv = Math.Round(dw.Tables(0).Rows(0).Item(0) * BuscarTC(), 2)
            ElseIf Moneda = "C$" And dw.Tables(0).Rows(0).Item(1) = False Then
                Pv = dw.Tables(0).Rows(0).Item(0)
            End If
            Return Pv
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        End Try
    End Function

    Private Sub BuscarProducto(ByRef CodigoAlterno As String, ByRef Id As String, ByRef UM As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Unidad Medida] From ciCatalogoEP Where [Codigo Alterno] = '{0}' and id_empresa = {1}", CodigoAlterno, IdEmpresa), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(1)
        Else
            Id = String.Empty
            UM = String.Empty
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim ds As New DataSet

        Try
            If IsDBNull(gvRegistros.GetFocusedRowCellValue("IdCotizacion")) Then
                MsgBox("Debe seleccionar un Id adecuado para editar, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("IdCotizacion") Is Nothing Then
                MsgBox("Debe seleccionar un Id adecuado para editar, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                MsgBox("Esta Cotización no puede ser modificada porque puede estar Anulada", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                MsgBox("Esta Cotización no puede ser modificada porque esta Anulada", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Aprobada") = True Then
                MsgBox("Esta Cotización no puede ser editada porque ya fue aprobada, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            Habilitar(False)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            CargarAuxiliares()
            DobleClick = True
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdCotizacion")
            rgOpc.SelectedIndex = IIf(gvRegistros.GetFocusedRowCellValue("Credito"), 1, 0)
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
            glueClientes.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
            seDiasCredito.EditValue = gvRegistros.GetFocusedRowCellValue("Validez")
            deFechaVencimiento.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")
            teTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo Cambio")
            glueVendedor.EditValue = gvRegistros.GetFocusedRowCellValue("IdVendedor")
            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                Moneda = "C$"
            Else
                Moneda = "USD$"
            End If
            If gvRegistros.GetFocusedRowCellValue("Tipo Factura") = "Crédito" Then
                rgOpc.SelectedIndex = 1
            Else
                rgOpc.SelectedIndex = 0
            End If
            ceExportacion.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Exportacion")), False, gvRegistros.GetFocusedRowCellValue("Exportacion"))
            ceGravado.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Gravado")), False, gvRegistros.GetFocusedRowCellValue("Gravado"))
            ceExcento.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Excento")), False, gvRegistros.GetFocusedRowCellValue("Excento"))
            ceExonerado.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Exonerado")), False, gvRegistros.GetFocusedRowCellValue("Exonerado"))
            glueDescuentoGlobal.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdDescuento")), -1, gvRegistros.GetFocusedRowCellValue("IdDescuento"))
            teDescPorcentaje.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Descuento Global")), 0.00, gvRegistros.GetFocusedRowCellValue("Descuento Global"))
            deFecha.Enabled = True
            CargarDetalle(tID.EditValue)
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

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "CC"
                    Moneda = "C$"
                    txtRotuloFactura.Text = "Administración y Control de Cotizaciones - Córdobas (C$)"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    DobleClick = False
                    deFecha.Focus()
                    tID.EditValue = 0
                    Crear = True
                    CargarDetalle(tID.Text)
                    IniciarCombos()
                    deFecha.Enabled = True
                    glueBodegaM.Properties.ReadOnly = False
                    ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,1) 
                                                        From ciBodegas 
                                                        Where id_empresa = {0} And 
                                                        [Bodega Principal] = 1;", IdEmpresa), "BP")
                    If ds.Tables(0).Rows.Count = 0 Then
                        glueBodegaM.EditValue = 1
                    Else
                        glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(0)
                    End If
                    ValidarTC()
                Case "CD"
                    Moneda = "USD$"
                    txtRotuloFactura.Text = "Administración y Control de Cotizaciones - Dólares (USD$)"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    deFecha.Focus()
                    tID.EditValue = 0
                    Crear = True
                    DobleClick = False
                    CargarDetalle(tID.Text)
                    IniciarCombos()
                    deFecha.Enabled = True
                    glueBodegaM.Properties.ReadOnly = False
                    ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,1) From ciBodegas Where id_empresa = {0} And [Bodega Principal] = 1;", IdEmpresa), "BP")
                    If ds.Tables(0).Rows.Count = 0 Then
                        glueBodegaM.EditValue = 1
                    Else
                        glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(0)
                    End If
                    ValidarTC()
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        Dim dl As New DataSet
                        Dim dv As New DataSet
                        Dim dt As New DataSet

                        dt = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'",
                                                            Format(gvRegistros.GetFocusedRowCellValue("Fecha"), "dd/MM/yyyy")), "TCDia")

                        Dim Informe As New xrfaCotizacion
                        Dim InformeV As New xrfaCotizacionVehiculo
                        Dim srCuentasBancosCot As New xrCuentasBancosCotiza

                        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        srCuentasBancosCot.DataSource = objnFG.Consultas(String.Format("
                            SELECT [Nombre Banco],COALESCE([C$],'') AS 'C$',COALESCE([U$],'') AS 'U$'
                            FROM
                            (
	                            SELECT	bb.IdBanco, bb.[Nombre Banco], IIF(bbd.ME = 0,'C$','U$') AS ME, bbd.NoCuenta
	                            FROM bcBancos AS bb, bcBancosDetalles AS bbd
	                            WHERE bb.id_empresa = {0} AND 
	                            bbd.id_empresa = bb.id_empresa AND 
	                            bb.IdBanco = bbd.IdBanco AND 
	                            bbd.Activa = 1 AND 
	                            bbd.[Visualiza Cotizacion] = 1
                            ) AS T
                            PIVOT
                            (
	                            MAX(NoCuenta) FOR ME IN ([C$],[U$])	
                            ) AS P;
                        ", IdEmpresa), "SR")

                        Dim Margenes As New Margins(48, 48, 26, 30)

                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrLogo.Image = Nothing
                            Informe.xrlEmpresa.Visible = True
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xrLogo.Image = Image.FromStream(ms)
                                Informe.xrlEmpresa.Visible = False
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        dv = objnFG.Consultas(String.Format("IF EXISTS(
	                                                                SELECT	ffd.IdCotizacion 
	                                                                FROM faCotizacionDetalle AS ffd
	                                                                WHERE ffd.id_empresa = {0} AND 
	                                                                ffd.IdCotizacion = '{1}' AND ffd.IdEquipoProducto IN (
		                                                                SELECT	cce.IdEquipoProducto
		                                                                FROM ciCatalogoEP AS cce
		                                                                WHERE cce.id_empresa = ffd.id_empresa AND 
		                                                                cce.IdEquipoProducto = ffd.IdEquipoProducto AND 
		                                                                cce.Chasis <> '' AND cce.Chasis IS NOT NULL		
	                                                                )	
                                                                )
                                                                BEGIN
	                                                                SELECT 1
                                                                END
                                                                ELSE
                                                                BEGIN
	                                                                SELECT 0	
                                                                END",
                                                                IdEmpresa,
                                                                gvRegistros.GetFocusedRowCellValue("IdCotizacion")), "ValidaFactura")
                        If dv.Tables(0).Rows(0).Item(0) = 1 Then
                            ds = objnFG.Consultas(String.Format("
                                    SELECT	fc.IdCotizacion, 
		                                    fc.IdVendedor,
		                                    fv.[Nombre Completo], 
                                            fv.Correo As [Correo Vendedor],
                                            fv.Celular As [Celular Vendedor],
		                                    fc.Descripcion, 
		                                    fc.Fecha, 
		                                    fc.Validez,
      	                                    fc.[Fecha Vencimiento], 
      	                                    fc.IdCliente, 
      	                                    fc.[Cliente Contado], 
                                            fcc.Direccion,
      	                                    fcc.Correo,
      	                                    fcc.Celular,
      	                                    fc.IdBodega,
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Sub Total USD],fc.[Sub Total]) AS [Sub Total], 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Descuento USD],fc.Descuento) AS Descuento, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[IVA USD],fc.IVA) AS IVA, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Total Cotizacion USD],fc.[Total Cotizacion]) AS [Total Cotizacion],
      	                                    fc.Moneda, 
      	                                    fc.[Tipo Cambio], 
      	                                    fc.[Tipo Factura],
                                            cce.[Codigo Alterno],
      	                                    fcd.IdEquipoProducto, 
      	                                    fcd.Indice, 
      	                                    fcd.[Nombre Producto],
      	                                    fcd.[Unidad Medida], 
      	                                    fcd.Cantidad, 
      	                                    fcd.[Descuento %],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Precio Unitario USD],fcd.[Precio Unitario]) AS [Precio Unitario], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Descuento Valor USD],fcd.[Descuento Valor]) AS [Descuento Valor], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[IVA USD],fcd.IVA) AS [IVA Detalle], 
      	                                    fcd.[Excento IVA],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Total Cotizacion USD],fcd.[Total Cotizacion]) AS [Total Cotizacion Detalle],
      	                                    cce.[Tipo Vehiculo],
      	                                    cce.Marca, 
      	                                    cce.Modelo, 
      	                                    cce.Clase, 
      	                                    cce.Color, 
      	                                    cce.Chasis, 
      	                                    cce.Motor,
      	                                    cce.VIN, 
      	                                    cce.Cilindros, 
      	                                    cce.Cilindraje, 
      	                                    cce.Combustible,
      	                                    cce.[Numero Asiento], 
      	                                    cce.[Numero Pasajeros], 
      	                                    cce.Declaracion, 
      	                                    cce.[Año] As [Año Vehiculo],
      	                                    cce.Velocidades
                                    FROM faCotizacion AS fc
                                    INNER JOIN faCotizacionDetalle AS fcd ON 
	                                    fcd.id_empresa = fc.id_empresa AND 
	                                    fcd.IdCotizacion = fc.IdCotizacion
                                    INNER JOIN ciCatalogoEP AS cce ON 
	                                    cce.id_empresa = fcd.id_empresa AND 
	                                    cce.IdEquipoProducto = fcd.IdEquipoProducto
                                    INNER JOIN faVendedores AS fv ON 
	                                    fv.id_empresa = fc.id_empresa AND 
	                                    fv.IdVendedor = fc.IdVendedor
                                    INNER JOIN faClientes AS fcc ON 
	                                    fcc.id_empresa = fc.id_empresa AND
	                                    fcc.IdCliente = fc.IdCliente
                                    WHERE fcd.id_empresa = {0} AND fcd.IdCotizacion = '{1}';",
                                IdEmpresa,
                                gvRegistros.GetFocusedRowCellValue("IdCotizacion")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeV.xrLogo.Image = Nothing
                                InformeV.xrlEmpresa.Visible = True
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeV.xrLogo.Sizing = PictureSizeMode.Stretch
                                    InformeV.xrLogo.Image = Image.FromStream(ms)
                                    InformeV.xrlEmpresa.Visible = False
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            InformeV.DataSource = Nothing
                            InformeV.DataSource = ds.Tables(0)
                            Informe.xrsrCuentasBancos.ReportSource = srCuentasBancosCot

                            If ds.Tables(0).Rows.Count > 0 Then
                                InformeV.xrlEmpresa.Text = RazonSocial
                                InformeV.xrlDirección.Text = DireccionEmpresa
                                InformeV.xrlSubTitulo.Text = String.Format("RUC: {0} - Teléfono: {1}", RUC, TelefonoEmpresa)
                                Informe.xrlChequeNombre.Text = String.Format("Realizar cheque a nombre de: {0} ó depositar a la cuenta", NombreCheque)
                                InformeV.xrlTC.Text = String.Format("TC: {0}", dt.Tables(0).Rows(0).Item(0))
                                InformeV.xrlValidez.Text = String.Format("PROFORMA VALIDA POR {0} DIAS, SE NOS RETIENE IR Y ALCALDIA", gvRegistros.GetFocusedRowCellValue("Validez"))

                                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                    InformeV.xrtSubTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    InformeV.xrtIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    InformeV.xrtTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Else
                                    InformeV.xrtSubTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    InformeV.xrtIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    InformeV.xrtTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                End If

                                If InformeV.RowCount > 0 Then
                                    Dim Reporte As New xfReportes
                                    Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                    InformeV.Margins = Margenes
                                    InformeV.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    Reporte.ShowDialog()
                                Else
                                    MsgBox("No hay datos para imprimir, por favor verifique", vbOKOnly, "Advertencia")
                                End If
                            End If
                        Else
                            ds = objnFG.Consultas(String.Format("
                                    SELECT	fc.IdCotizacion, 
		                                    fc.IdVendedor,
		                                    fv.[Nombre Completo], 
                                            fv.Correo As [Correo Vendedor],
                                            fv.Celular As [Celular Vendedor],
		                                    fc.Descripcion, 
		                                    fc.Fecha, 
		                                    fc.Validez,
      	                                    fc.[Fecha Vencimiento], 
      	                                    fc.IdCliente, 
      	                                    fc.[Cliente Contado], 
                                            fcc.Direccion,
      	                                    fcc.Correo,
      	                                    fcc.Celular,
      	                                    fc.IdBodega,
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Sub Total USD],fc.[Sub Total]) AS [Sub Total], 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Descuento USD],fc.Descuento) AS Descuento, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[IVA USD],fc.IVA) AS IVA, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Total Cotizacion USD],fc.[Total Cotizacion]) AS [Total Cotizacion],
      	                                    fc.Moneda, 
      	                                    fc.[Tipo Cambio], 
      	                                    fc.[Tipo Factura],
      	                                    fcd.IdEquipoProducto, 
                                            cce.[Codigo Alterno],
      	                                    fcd.Indice, 
      	                                    fcd.[Nombre Producto],
      	                                    fcd.[Unidad Medida], 
      	                                    fcd.Cantidad, 
      	                                    fcd.[Descuento %],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Precio Unitario USD],fcd.[Precio Unitario]) AS [Precio Unitario], 
                                            IIF(fc.Moneda = 'Dolares',(fcd.[Precio Unitario USD] * fcd.Cantidad),(fcd.[Precio Unitario] * fcd.Cantidad)) As [Sub Total Detalle],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Descuento Valor USD],fcd.[Descuento Valor]) AS [Descuento Valor], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[IVA USD],fcd.IVA) AS [IVA Detalle], 
      	                                    fcd.[Excento IVA],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Total Cotizacion USD],fcd.[Total Cotizacion]) AS [Total Cotizacion Detalle]
                                    FROM faCotizacion AS fc
                                    INNER JOIN faCotizacionDetalle AS fcd ON 
	                                    fcd.id_empresa = fc.id_empresa AND 
	                                    fcd.IdCotizacion = fc.IdCotizacion
                                    INNER JOIN ciCatalogoEP AS cce ON 
	                                    cce.id_empresa = fcd.id_empresa AND 
	                                    cce.IdEquipoProducto = fcd.IdEquipoProducto
                                    INNER JOIN faVendedores AS fv ON 
	                                    fv.id_empresa = fc.id_empresa AND 
	                                    fv.IdVendedor = fc.IdVendedor
                                    INNER JOIN faClientes AS fcc ON 
	                                    fcc.id_empresa = fc.id_empresa AND
	                                    fcc.IdCliente = fc.IdCliente
                                    WHERE fcd.id_empresa = {0} AND fcd.IdCotizacion = '{1}';",
                            IdEmpresa,
                            gvRegistros.GetFocusedRowCellValue("IdCotizacion")), "ReporteFactura")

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

                            Informe.DataSource = Nothing
                            Informe.DataSource = ds.Tables(0)
                            Informe.xrsrCuentasBancos.ReportSource = srCuentasBancosCot

                            If ds.Tables(0).Rows.Count > 0 Then
                                Informe.xrlEmpresa.Text = RazonSocial
                                Informe.xrlDirección.Text = DireccionEmpresa
                                Informe.xrlSubTitulo.Text = String.Format("RUC: {0} - Teléfono: {1}", RUC, TelefonoEmpresa)
                                Informe.xrlChequeNombre.Text = String.Format("Realizar cheque a nombre de: {0} ó depositar a la cuenta", NombreCheque)
                                Informe.xrlTC.Text = String.Format("TC: {0}", dt.Tables(0).Rows(0).Item(0))
                                Informe.xrlValidez.Text = String.Format("SE NOS RETIENE IR Y ALCALDIA, PRECIOS SUJETOS A CAMBIO.", gvRegistros.GetFocusedRowCellValue("Validez"))

                                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                    Informe.xrtSubTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Informe.xrtIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Informe.xrtTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Informe.xrlSubTotalDesc.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Else
                                    Informe.xrtSubTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    Informe.xrtIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    Informe.xrtTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    Informe.xrlSubTotalDesc.TextFormatString = "{0:U$###,###,###,##0.00}"
                                End If

                                If Informe.RowCount > 0 Then
                                    Dim Reporte As New xfReportes
                                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                    Informe.Margins = Margenes
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    Reporte.ShowDialog()
                                Else
                                    MsgBox("No hay datos para imprimir, por favor verifique", vbOKOnly, "Advertencia")
                                End If
                            End If
                        End If

                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Aprobar"
                    Dim frmAC As New xffaAprobarCotizacion

                    If gvRegistros.GetFocusedRowCellValue("Anulada") Then
                        MsgBox("No se puede aprobar esta cotización porque esta anulada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("Aprobada") Then
                        MsgBox("Esta cotización ya se encuentra Aprobada", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    frmAC.teIdC.EditValue = gvRegistros.GetFocusedRowCellValue("IdCotizacion")
                    frmAC.deFC.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                    frmAC.deFV.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")
                    frmAC.teValidez.EditValue = gvRegistros.GetFocusedRowCellValue("Validez")
                    frmAC.ShowDialog()

                    ActualizarAP()
                Case "Desaprobar"
                    If gvRegistros.GetFocusedRowCellValue("Anulada") Then
                        MsgBox("No se puede aprobar esta cotización porque esta anulada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("Aprobada") = False Then
                        MsgBox("Esta cotización no esta aprobada para ser desaprobada", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("IdFactura") <> vbNullString Or gvRegistros.GetFocusedRowCellValue("IdFactura") <> "" Then
                        MsgBox("Esta cotización no puede ser desaprobada porque ya tiene generada una Factura en el módulo comercial", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    objnFG.EjecutarComando(String.Format("
                        Update faCotizacion
                        Set
                            Aprobada = 0,
                            [Aprobada Por] = '',
                            [Fecha Aprobacion] = NULL   
                        Where id_empresa = {0} And IdCotizacion = '{1}';
                    ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdCotizacion")))

                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                    ActualizarAP()
                Case "Generar Factura"
                    Dim frmGF As New xffaGenerarFactura
                    Dim dt As New DataSet

                    If gvRegistros.GetFocusedRowCellValue("Aprobada") = False Then
                        MsgBox("La Cotización no puede generar factura en este momento porque no ha sido aprobada", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        MsgBox("La Cotización no puede generar factura porque esta anulada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("IdFactura") <> "" Or gvRegistros.GetFocusedRowCellValue("IdFactura") <> vbNullString Then
                        MsgBox("La Cotización no puede generar factura porque ya tiene asociada un IdFactura existente, verifique o copie la cotización", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    dt = objnFG.Consultas(String.Format("
                        Declare @LongitudFactura    INT = 0;
                        
                        SELECT @LongitudFactura = Coalesce([Longitud Numeracion],0)
                        FROM faPuntoVenta As fpv
                        WHERE fpv.id_empresa = {0} And
                        fpv.IdPuntoVenta IN (
                            SELECT  IdPuntoVenta
                            FROM faVendedores As fv
                            WHERE fv.id_empresa = fpv.id_empresa AND
                            fv.IdVendedor = {1}
                        )
                        
                        SELECT @LongitudFactura;
                    ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdVendedor")), "PV")

                    frmGF.teIdC.EditValue = gvRegistros.GetFocusedRowCellValue("IdCotizacion")
                    frmGF.deFC.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                    frmGF.deFV.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")
                    frmGF.teValidez.EditValue = gvRegistros.GetFocusedRowCellValue("Validez")
                    frmGF.deFA.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Aprobacion")
                    frmGF.teMoneda.EditValue = gvRegistros.GetFocusedRowCellValue("Moneda")
                    frmGF.teIdCliente.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
                    frmGF.teNombreCompleto.EditValue = gvRegistros.GetFocusedRowCellValue("Razon Social")
                    frmGF.teIdVendedor.EditValue = gvRegistros.GetFocusedRowCellValue("IdVendedor")
                    frmGF.TextEdit1.EditValue = gvRegistros.GetFocusedRowCellValue("Nombre Completo")

                    If dt.Tables(0).Rows(0).Item(0) = 0 Then
                        frmGF.teNoFactura.Properties.ReadOnly = False
                    Else
                        frmGF.teNoFactura.Properties.ReadOnly = True
                    End If
                    frmGF.teDescripcion.EditValue = gvRegistros.GetFocusedRowCellValue("Descripcion")

                    frmGF.ShowDialog()
                    ActualizarAP()
                Case "Copiar"
                    Dim frmCC As New xffaCopiarCotizacion

                    If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        MsgBox("La Cotización no puede ser copiada porque esta anulada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    frmCC.teIdC.EditValue = gvRegistros.GetFocusedRowCellValue("IdCotizacion")
                    frmCC.deFC.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                    frmCC.deFV.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")
                    frmCC.teValidez.EditValue = gvRegistros.GetFocusedRowCellValue("Validez")
                    frmCC.ShowDialog()
                    ActualizarAP()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub IniciarCombos()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,0)
                                             From ciBodegas 
                                             Where id_empresa = {0} And [Bodega Principal] = 1", IdEmpresa
                                            ), "BodegaPrincipal")
        If ds Is Nothing Then
            glueBodegaM.EditValue = -1
        Else
            If ds.Tables(0).Rows.Count = 0 Then
                glueBodegaM.EditValue = -1
            Else
                glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(0)
            End If
        End If

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select COALESCE(IdVendedor,0)
                                             From faVendedores 
                                             Where id_empresa = {0} And [Vendedor por Defecto] = 1", IdEmpresa
                                            ), "VendedorPDefecto")
        If ds Is Nothing Then
            glueVendedor.EditValue = -1
        Else
            If ds.Tables(0).Rows.Count = 0 Then
                glueVendedor.EditValue = -1
            Else
                glueVendedor.EditValue = ds.Tables(0).Rows(0).Item(0)
            End If
        End If
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet
            Dim dt As New DataSet

            dt = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(deFecha.EditValue, "dd/MM/yyyy")), "TCDia")

            Select Case tag
                Case "Finalizar e Imprimir"
                    Dim pd As New PrintDocument
                    Dim srCuentasBancosCot As New xrCuentasBancosCotiza

                    Dim st As New PrintDialog
                    Dim IdAsiento As String = ""

                    'objnFG.EjecutarComando(String.Format("Update faFacturas Set IdAsientoContable = '' Where id_empresa = {0} And IdAsientoContable Is NULL", IdEmpresa))

                    If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    ActualizarMaestro()

                    Try
                        If MsgBox("¿Desea Imprimir la Cotización en este momento?", vbYesNo, "Por favor elija la Acción") = vbYes Then

                            Dim dl As New DataSet
                            Dim dv As New DataSet

                            Dim Informe As New xrfaCotizacion
                            Dim InformeV As New xrfaCotizacionVehiculo

                            dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                            srCuentasBancosCot.DataSource = objnFG.Consultas(String.Format("
                                        SELECT [Nombre Banco],COALESCE([C$],'') AS 'C$',COALESCE([U$],'') AS 'U$'
                                        FROM
                                        (
	                                        SELECT	bb.IdBanco, bb.[Nombre Banco], IIF(bbd.ME = 0,'C$','U$') AS ME, bbd.NoCuenta
	                                        FROM bcBancos AS bb, bcBancosDetalles AS bbd
	                                        WHERE bb.id_empresa = {0} AND 
	                                        bbd.id_empresa = bb.id_empresa AND 
	                                        bb.IdBanco = bbd.IdBanco AND 
	                                        bbd.Activa = 1 AND 
	                                        bbd.[Visualiza Cotizacion] = 1
                                        ) AS T
                                        PIVOT
                                        (
	                                        MAX(NoCuenta) FOR ME IN ([C$],[U$])	
                                        ) AS P;
                                    ", IdEmpresa), "SR")

                            Dim Margenes As New Margins(48, 48, 26, 30)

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

                            dv = objnFG.Consultas(String.Format("IF EXISTS(
	                                                                SELECT	ffd.IdCotizacion 
	                                                                FROM faCotizacionDetalle AS ffd
	                                                                WHERE ffd.id_empresa = {0} AND 
	                                                                ffd.IdCotizacion = '{1}' AND ffd.IdEquipoProducto IN (
		                                                                SELECT	cce.IdEquipoProducto
		                                                                FROM ciCatalogoEP AS cce
		                                                                WHERE cce.id_empresa = ffd.id_empresa AND 
		                                                                cce.IdEquipoProducto = ffd.IdEquipoProducto AND 
		                                                                cce.Chasis <> '' AND cce.Chasis IS NOT NULL		
	                                                                )	
                                                                )
                                                                BEGIN
	                                                                SELECT 1
                                                                END
                                                                ELSE
                                                                BEGIN
	                                                                SELECT 0	
                                                                END",
                                                                IdEmpresa,
                                                                tID.EditValue), "ValidaCotizacion")
                            If dv.Tables(0).Rows(0).Item(0) = 1 Then
                                ds = objnFG.Consultas(String.Format("
                                    SELECT	fc.IdCotizacion, 
		                                    fc.IdVendedor,
		                                    fv.[Nombre Completo], 
                                            fv.Correo As [Correo Vendedor],
                                            fv.Celular As [Celular Vendedor],
		                                    fc.Descripcion, 
		                                    fc.Fecha, 
		                                    fc.Validez,
      	                                    fc.[Fecha Vencimiento], 
      	                                    fc.IdCliente, 
      	                                    fc.[Cliente Contado], 
                                            fcc.Direccion,
      	                                    fcc.Correo,
      	                                    fcc.Celular,
      	                                    fc.IdBodega,
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Sub Total USD],fc.[Sub Total]) AS [Sub Total], 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Descuento USD],fc.Descuento) AS Descuento, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[IVA USD],fc.IVA) AS IVA, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Total Cotizacion USD],fc.[Total Cotizacion]) AS [Total Cotizacion],
      	                                    fc.Moneda, 
      	                                    fc.[Tipo Cambio], 
      	                                    fc.[Tipo Factura],
      	                                    fcd.IdEquipoProducto,
                                            cce.[Codigo Alterno],
      	                                    fcd.Indice, 
      	                                    fcd.[Nombre Producto],
      	                                    fcd.[Unidad Medida], 
      	                                    fcd.Cantidad, 
      	                                    fcd.[Descuento %],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Precio Unitario USD],fcd.[Precio Unitario]) AS [Precio Unitario], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Descuento Valor USD],fcd.[Descuento Valor]) AS [Descuento Valor], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[IVA USD],fcd.IVA) AS [IVA Detalle], 
      	                                    fcd.[Excento IVA],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Total Cotizacion USD],fcd.[Total Cotizacion]) AS [Total Cotizacion Detalle],
      	                                    cce.[Tipo Vehiculo],
      	                                    cce.Marca, 
      	                                    cce.Modelo, 
      	                                    cce.Clase, 
      	                                    cce.Color, 
      	                                    cce.Chasis, 
      	                                    cce.Motor,
      	                                    cce.VIN, 
      	                                    cce.Cilindros, 
      	                                    cce.Cilindraje, 
      	                                    cce.Combustible,
      	                                    cce.[Numero Asiento], 
      	                                    cce.[Numero Pasajeros], 
      	                                    cce.Declaracion, 
      	                                    cce.[Año] As [Año Vehiculo],
      	                                    cce.Velocidades
                                    FROM faCotizacion AS fc
                                    INNER JOIN faCotizacionDetalle AS fcd ON 
	                                    fcd.id_empresa = fc.id_empresa AND 
	                                    fcd.IdCotizacion = fc.IdCotizacion
                                    INNER JOIN ciCatalogoEP AS cce ON 
	                                    cce.id_empresa = fcd.id_empresa AND 
	                                    cce.IdEquipoProducto = fcd.IdEquipoProducto
                                    INNER JOIN faVendedores AS fv ON 
	                                    fv.id_empresa = fc.id_empresa AND 
	                                    fv.IdVendedor = fc.IdVendedor
                                    INNER JOIN faClientes AS fcc ON 
	                                    fcc.id_empresa = fc.id_empresa AND
	                                    fcc.IdCliente = fc.IdCliente
                                    WHERE fcd.id_empresa = {0} AND fcd.IdCotizacion = '{1}';",
                                IdEmpresa,
                                tID.EditValue), "ReporteFactura")

                                InformeV.DataSource = Nothing
                                InformeV.DataSource = ds.Tables(0)
                                InformeV.xrsrCuentasBancos.ReportSource = srCuentasBancosCot

                                If ds.Tables(0).Rows.Count > 0 Then
                                    InformeV.xrlEmpresa.Text = RazonSocial
                                    InformeV.xrlDirección.Text = DireccionEmpresa
                                    InformeV.xrlSubTitulo.Text = String.Format("RUC: {0} - Teléfono: {1}", RUC, TelefonoEmpresa)
                                    InformeV.xrlTC.Text = String.Format("TC: {0}", dt.Tables(0).Rows(0).Item(0))
                                    InformeV.xrlValidez.Text = String.Format("PROFORMA VALIDA POR {0} DIAS, SE NOS RETIENE IR Y ALCALDIA", ds.Tables(0).Rows(0).Item(5))

                                    If Moneda = "C$" Then
                                        InformeV.xrtSubTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.xrtIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.xrtTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Else
                                        InformeV.xrtSubTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.xrtIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.xrtTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    End If

                                    If InformeV.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                        InformeV.Margins = Margenes
                                        InformeV.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        Reporte.ShowDialog()
                                    Else
                                        MsgBox("No hay datos para imprimir, por favor verifique", vbOKOnly, "Advertencia")
                                    End If
                                End If
                            Else
                                ds = objnFG.Consultas(String.Format("
                                    SELECT	fc.IdCotizacion, 
		                                    fc.IdVendedor,
		                                    fv.[Nombre Completo], 
                                            fv.Correo As [Correo Vendedor],
                                            fv.Celular As [Celular Vendedor],
		                                    fc.Descripcion, 
		                                    fc.Fecha, 
		                                    fc.Validez,
      	                                    fc.[Fecha Vencimiento], 
      	                                    fc.IdCliente, 
      	                                    fc.[Cliente Contado], 
                                            fcc.Direccion,
      	                                    fcc.Correo,
      	                                    fcc.Celular,
      	                                    fc.IdBodega,
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Sub Total USD],fc.[Sub Total]) AS [Sub Total], 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Descuento USD],fc.Descuento) AS Descuento, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[IVA USD],fc.IVA) AS IVA, 
      	                                    IIF(fc.Moneda = 'Dolares',fc.[Total Cotizacion USD],fc.[Total Cotizacion]) AS [Total Cotizacion],
      	                                    fc.Moneda, 
      	                                    fc.[Tipo Cambio], 
      	                                    fc.[Tipo Factura],
      	                                    fcd.IdEquipoProducto, 
                                            cce.[Codigo Alterno],
      	                                    fcd.Indice, 
      	                                    fcd.[Nombre Producto],
      	                                    fcd.[Unidad Medida], 
      	                                    fcd.Cantidad, 
                                            fcd.[Descuento %],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Precio Unitario USD],fcd.[Precio Unitario]) AS [Precio Unitario], 
                                            IIF(fc.Moneda = 'Dolares',(fcd.[Precio Unitario USD] * fcd.Cantidad),(fcd.[Precio Unitario] * fcd.Cantidad)) AS [Sub Total Detalle], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Descuento Valor USD],fcd.[Descuento Valor]) AS [Descuento Valor], 
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[IVA USD],fcd.IVA) AS [IVA Detalle], 
      	                                    fcd.[Excento IVA],
      	                                    IIF(fc.Moneda = 'Dolares',fcd.[Total Cotizacion USD],fcd.[Total Cotizacion]) AS [Total Cotizacion Detalle]
                                    FROM faCotizacion AS fc
                                    INNER JOIN faCotizacionDetalle AS fcd ON 
	                                    fcd.id_empresa = fc.id_empresa AND 
	                                    fcd.IdCotizacion = fc.IdCotizacion
                                    INNER JOIN ciCatalogoEP As cce ON
                                        cce.id_empresa = fcd.id_empresa AND
                                        cce.IdEquipoProducto = fcd.IdEquipoProducto
                                    INNER JOIN faVendedores AS fv ON 
	                                    fv.id_empresa = fc.id_empresa AND 
	                                    fv.IdVendedor = fc.IdVendedor
                                    INNER JOIN faClientes AS fcc ON 
	                                    fcc.id_empresa = fc.id_empresa AND
	                                    fcc.IdCliente = fc.IdCliente
                                    WHERE fcd.id_empresa = {0} AND fcd.IdCotizacion = '{1}';",
                            IdEmpresa,
                            tID.EditValue), "ReporteFactura")

                                Informe.DataSource = Nothing
                                Informe.DataSource = ds.Tables(0)
                                Informe.xrsrCuentasBancos.ReportSource = srCuentasBancosCot

                                If ds.Tables(0).Rows.Count > 0 Then
                                    Informe.xrlEmpresa.Text = RazonSocial
                                    Informe.xrlDirección.Text = DireccionEmpresa
                                    Informe.xrlSubTitulo.Text = String.Format("RUC: {0} - Teléfono: {1}", RUC, TelefonoEmpresa)
                                    Informe.xrlTC.Text = String.Format("TC: {0}", dt.Tables(0).Rows(0).Item(0))
                                    Informe.xrlValidez.Text = String.Format("SE NOS RETIENE IR Y ALCALDIA, PRECIOS SUJETOS A CAMBIO.", ds.Tables(0).Rows(0).Item(5))

                                    If Moneda = "C$" Then
                                        Informe.xrtSubTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.xrtIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.xrtTotal.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Else
                                        Informe.xrtSubTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.xrtIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.xrtTotal.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    End If

                                    If Informe.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                        Informe.Margins = Margenes
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        Reporte.ShowDialog()
                                    Else
                                        MsgBox("No hay datos para imprimir, por favor verifique", vbOKOnly, "Advertencia")
                                    End If
                                End If
                            End If
                        End If

                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    If MsgBox("¿Desea Eliminar la Cotización actual o Modificarla en otro momento?, elija Si para eliminar y No para modificarla luego", vbYesNo, "Por favor elija la Acción") = vbYes Then
                        CancelarCotizacion()
                    Else
                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    End If
                Case "Borrar"
                    If gvDetalleEntrada.GetFocusedRowCellValue("Anulada") = False And glueBodegaM.EditValue <> -1 Then
                        Try
                            If gvDetalleEntrada.GetFocusedRowCellValue("Combo") Is Nothing Then
                                MsgBox("Debe seleccionar un registro para poder eliminarlo", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            If gvDetalleEntrada.GetFocusedRowCellValue("Combo") Or gvDetalleEntrada.GetFocusedRowCellValue("Combo Dinamico") Then
                                objnFG.EjecutarComando(String.Format("Delete From faCotizacionDetalle 
                                                                      Where IdCotizacion = '{0}' And IdCombo = '{1}' 
                                                                      And id_empresa = {2}; ",
                                                     Val(tID.EditValue), gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"), IdEmpresa))
                                'If gvDetalleEntrada.GetFocusedRowCellValue("Combo Dinamico") Then
                                '    objnFG.EjecutarComando(String.Format("Delete From ciCatalogoEPCombo 
                                '                                          Where IdCotizacion = '{0}' And 
                                '                                          IdEquipoProducto = '{1}' And id_empresa = {2}; ",
                                '                     Val(tID.EditValue), gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"), IdEmpresa))
                                'End If
                            End If
                            objnFG.EjecutarComando(String.Format("Declare @Servicio AS BIT; 
                                                                  Delete From faCotizacionDetalle Where IdCotizacion = '{0}' And 
                                                                  IdEquipoProducto = '{1}' And Indice = {4} And id_empresa = {5};
                                                                  Select @Servicio = Servicio 
                                                                  From ciCatalogoEP Where id_empresa = {5} And IdEquipoProducto = '{1}';
                                                                  If @Servicio = 0 Begin 
                                                                  Update ciEquiposProductosxBodega
                                                                  Set   
                                                                    [Total Salidas] = [Total Salidas] - {2} 
                                                                  Where Id = '{1}' And IdBodega = {3} And 
                                                                  id_empresa = {5} End;",
                                                     tID.EditValue,
                                                     gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"),
                                                     Val(gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")),
                                                     glueBodegaM.EditValue, gvDetalleEntrada.GetFocusedRowCellValue("Indice"), IdEmpresa))

                            ActualizarMaestro()

                            'objnFG.EjecutarComando(String.Format("UPDATE faCotizacion
                            '                                      SET
                            '                                        [Sub Total] = (SELECT SUM(cfd.[Total Cotizacion]) FROM faCotizacionDetalle AS cfd WHERE cfd.IdCotizacion = '{0}' And cfd.id_empresa = {1}) 
                            '                                                        -	(SELECT SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle AS cfd WHERE cfd.IdCotizacion = '{0}' And cfd.id_empresa = {1}), 
                            '                                        Descuento = (Select SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle As cfd WHERE cfd.IdCotizacion = '{0}' And cfd.id_empresa = {1} ),
                            '                                        [Total Cotizacion] = (Select SUM(cfd.[Total Cotizacion]) FROM faCotizacionDetalle As cfd WHERE cfd.IdCotizacion = '{0}'  And cfd.id_empresa = {1}) 
                            '                                                        -	(Select SUM(cfd.[Descuento Valor]) FROM faCotizacionDetalle As cfd WHERE cfd.IdCotizacion = '{0}' And cfd.id_empresa = {1}),
                            '                                        [Descripcion] = REPLACE([Descripcion],'{2}','')
                            '                                     WHERE IdCotizacion = '{0}' And id_empresa = {1}", tID.EditValue, IdEmpresa,
                            '                                                                                    gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")))
                            CargarDetalle(tID.Text)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No es posible eliminar este detalle pues ya fue Anulada o no ha seleccionado la bodega correctamente", vbOKOnly, "Advertencia")
                    End If
                Case "Actualizar"
                    Try
                        If glueVendedor.EditValue <= 0 Then
                            MsgBox("Para actualizar los datos del encabezado debe seleccionar el Vendedor para continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        CargarAuxiliares()
                        ActualizarMaestro()
                        CargarDetalle(tID.EditValue)
                        MsgBox("Actualización Realizada Correctamente", vbOKOnly, "Felicidades")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet

        Validar = True

        If glueVendedor.EditValue = -1 Then
            MsgBox("Es necesario Especificar el Vendedor que realizó la Cotización", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueVendedor.Focus()
        End If

        ds1 = objnFG.Consultas(String.Format("Select COALESCE([Items x Factura],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = {1}", IdEmpresa, glueVendedor.GetSelectedDataRow("IdPuntoVenta")), "IxF")

        If glueBodegaM.EditValue = -1 Then
            MsgBox("Debe seleccionar la bodega a la cual pertenece la Factura del o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBodegaM.Focus()
        ElseIf glueClientes.EditValue = -1 Then
            MsgBox("Es necesario Especificar el Cliente de la Factura que recibe el o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueClientes.Focus()
        ElseIf glueVendedor.EditValue = -1 Then
            MsgBox("Es necesario Especificar el Vendedor que realizó la Factura", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueVendedor.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf IdBodegaRegalia = 0 Then
            Validar = False
            MsgBox("No existe la Bodega de Regalía configurada, por favor verifique", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        ElseIf ds1.Tables(0).Rows(0).Item(0) <= 0 Then
            MsgBox("No se ha definido la Cantidad de productos a permitir por factura, por favor vaya al catálogo de Puntos de Venta y agréguelo para continuar", vbOKOnly, "Advertencia")
            glueVendedor.Focus()
            Validar = False
        ElseIf tID.Text <> vbNullString And tID.Text <> "..." And Val(tID.EditValue) <> 0 Then
            ds2 = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From faCotizacionDetalle Where id_empresa = {0} And IdCotizacion = '{1}'", IdEmpresa, tID.Text), "DxF")
            If ds2.Tables(0).Rows(0).Item(0) >= ds1.Tables(0).Rows(0).Item(0) Then
                MsgBox("La Cantidad de Items a Cotizar permitidos ha sido excedido, por favor verifique, gracias", vbOKOnly, "Advertencia")
                glueVendedor.Focus()
                Validar = False
            End If
        ElseIf ceExportacion.Checked = False And ceGravado.Checked = False And ceExcento.Checked = False And ceExonerado.Checked = False Then
            Validar = False
            MsgBox("Debe Clasificar la Cotización y marcar al menos una opción (Exportación, Gravado, Excento o Exonerado) para poder continuar", vbOKOnly, "Advertencia")
            ceGravado.Focus()
        ElseIf glueDescuentoGlobal.EditValue < 0 And rgOpc.SelectedIndex = 0 Then
            Validar = False
            MsgBox("Debe seleccionar un porcentaje de descuento, en caso de no aplicar se selecciona el porcentaje 0", vbOKOnly, "Advertencia")
            glueDescuentoGlobal.Select()
        End If
    End Function

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Set DATEFORMAT DMY; Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub deFecha_Validating(sender As Object, e As CancelEventArgs) Handles deFecha.Validating
        ValidarTC()
    End Sub

    Private Sub ValidarTC()
        teTC.Text = BuscarTC()
        If Val(teTC.Text) = 0 Or teTC.Text = vbNullString Then
            MsgBox("El Tipo de Cambio de Compra no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar la Factura", vbOKOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
        End If
    End Sub

    Private Sub CancelarCotizacion()
        Try
            objnFG.EjecutarComando(String.Format("  Declare @Error          NVARCHAR(4000),
                                                            @Longitud       INT,
                                                            @IdPuntoVenta   INT,
                                                            @Consecutivo    INT,
                                                            @SerieFactura   VARCHAR(5),
                                                            @Separador      VARCHAR(1),
                                                            @NoFactura      VARCHAR(50),
                                                            @IdCotizacion   VARCHAR(50) = '{0}';
                                                    
                                                    BEGIN TRAN
                                                    BEGIN TRY
                                                        Delete From faCotizacionDetalle Where IdCotizacion = '{0}' And id_empresa = {1};
                                                        Delete From faCotizacion Where IdCotizacion = '{0}' And id_empresa = {1};
                                                        
                                                        COMMIT TRAN
                                                    END TRY
                                                    BEGIN CATCH
                                                        SET @Error = ERROR_MESSAGE()
                                                        RAISERROR(@Error,16,1)
                                                        ROLLBACK TRAN
                                                    END CATCH",
                                                 tID.EditValue,
                                                    IdEmpresa,
                                                    glueVendedor.EditValue))
            MsgBox(String.Format("La Cotizacion: '{0}', ha sido eliminada por haber cancelado la operación", tID.EditValue, vbOKOnly, "Advertencia"))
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

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        Try
            Dim ds As New DataSet
            Dim dv As New DataSet

            If rgOpc.EditValue Is Nothing Then
                Exit Sub
            End If

            dv = objnFG.Consultas(String.Format("
                    Select Coalesce([Aplica Descuento],'0')
                    From faTipoFactura
                    Where id_empresa = {0} And IdTipoFactura = '{1}'
                ", IdEmpresa, rgOpc.EditValue), "Validación")
            AplicaDescuento = dv.Tables(0).Rows(0).Item(0)

            If rgOpc.EditValue = "Contado" Then
                seDiasCredito.Enabled = False
                seDiasCredito.EditValue = 0
                If AplicaDescuento Then
                    glueDescuentoGlobal.Properties.ReadOnly = False
                    glueDescuentoGlobal.Enabled = True
                    If glueDescuentoGlobal.Properties.View.DataRowCount > 0 Then
                        glueDescuentoGlobal.EditValue = 1
                    End If
                Else
                    glueDescuentoGlobal.Properties.ReadOnly = True
                    glueDescuentoGlobal.Enabled = False
                    glueDescuentoGlobal.EditValue = -1
                End If
            ElseIf rgOpc.EditValue = "Crédito" Then
                seDiasCredito.Enabled = True
                'glueDescuentoGlobal.EditValue = -1
                'glueDescuentoGlobal.Properties.ReadOnly = True
                'glueDescuentoGlobal.Enabled = False

                If AplicaDescuento Then
                    glueDescuentoGlobal.Properties.ReadOnly = False
                    glueDescuentoGlobal.Enabled = True
                    If glueDescuentoGlobal.Properties.View.DataRowCount > 0 Then
                        glueDescuentoGlobal.EditValue = 1
                    End If
                Else
                    glueDescuentoGlobal.Properties.ReadOnly = True
                    glueDescuentoGlobal.Enabled = False
                    glueDescuentoGlobal.EditValue = -1
                End If

                If DobleClick = False Then
                    ds = objnFG.Consultas(String.Format("Select COALESCE([Dias Credito],0) From faClientes Where id_empresa = {0} And IdCliente = {1}", IdEmpresa, glueClientes.EditValue), "DC")

                    If ds.Tables(0) Is Nothing Then
                        seDiasCredito.EditValue = 0
                    Else
                        If ds.Tables(0).Rows.Count > 0 Then
                            seDiasCredito.EditValue = IIf(ds.Tables(0).Rows(0).Item(0) = 0, 8, ds.Tables(0).Rows(0).Item(0))
                        Else
                            seDiasCredito.EditValue = 8
                        End If
                    End If
                Else
                    If seDiasCredito.EditValue = 0 Then
                        ds = objnFG.Consultas(String.Format("Select COALESCE([Dias Credito],0) From faClientes Where id_empresa = {0} And IdCliente = {1}", IdEmpresa, glueClientes.EditValue), "DC")
                        If ds.Tables(0) Is Nothing Then
                            seDiasCredito.EditValue = 0
                        Else
                            If ds.Tables(0).Rows.Count > 0 Then
                                seDiasCredito.EditValue = IIf(ds.Tables(0).Rows(0).Item(0) = 0, 8, ds.Tables(0).Rows(0).Item(0))
                            Else
                                seDiasCredito.EditValue = 8
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seDiasCredito_EditValueChanged(sender As Object, e As EventArgs) Handles seDiasCredito.EditValueChanged
        If seDiasCredito.EditValue > 0 Then
            deFechaVencimiento.EditValue = DateAdd(DateInterval.Day, seDiasCredito.EditValue, deFecha.EditValue)
        End If
    End Sub

    Private Sub glueBodegaM_EditValueChanged(sender As Object, e As EventArgs) Handles glueBodegaM.EditValueChanged
        'CargarCatalogo()
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Try
            Dim ds As New DataSet
            Dim dc As New DataSet

            If e.Column.FieldName.ToString = "IdEquipoProducto" Then

                If FilaProductosServicios.Item(7) Then
                    gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                ElseIf FilaProductosServicios.Item(7) = False Then
                    gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = False
                End If

                gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", FilaProductosServicios.Item(3))
                gvDetalleEntrada.SetFocusedRowCellValue("Nombre Producto", FilaProductosServicios.Item(2))

                If Moneda = "C$" Then
                    gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario", IIf(FilaProductosServicios.Item(4), FilaProductosServicios.Item(5) * Val(teTC.EditValue), FilaProductosServicios.Item(5)))
                Else
                    gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario USD", IIf(FilaProductosServicios.Item(4), FilaProductosServicios.Item(5), Math.Round((FilaProductosServicios.Item(5) / Val(teTC.EditValue)), 2)))
                End If

                If ceExportacion.Checked Then
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = False
                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", True)
                ElseIf ceGravado.Checked And ceExcento.Checked = False Then
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = False
                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", False)
                ElseIf ceGravado.Checked = False And ceExcento.Checked Then
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = False
                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", True)
                ElseIf ceExonerado.Checked Then
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = False
                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", True)
                ElseIf ceGravado.Checked And ceExcento.Checked Then
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = True
                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", False)
                End If

                'dc = objnFG.Consultas(String.Format("Select Porcentaje,[Fecha Inicial],[Fecha Final] From faDescuentos Where id_empresa = {1} And IdDescuento = {0}",
                '                                    glueClientes.GetSelectedDataRow("IdDescuento"), IdEmpresa), "ConsultaDescuento")
                'If dc.Tables(0).Rows.Count > 0 Then
                '    If deFecha.EditValue >= dc.Tables(0).Rows(0).Item(1) And deFecha.EditValue <= dc.Tables(0).Rows(0).Item(2) Then
                '        gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", dc.Tables(0).Rows(0).Item(0))
                '    Else
                '        gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", 0)
                '    End If
                'Else
                '    gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", 0)
                'End If

                If rgOpc.SelectedIndex = 0 And glueDescuentoGlobal.EditValue >= 0 Then
                    gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", glueDescuentoGlobal.GetSelectedDataRow("Porcentaje"))
                Else
                    gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", 0)
                End If

                gvDetalleEntrada.SetFocusedRowCellValue("Combo", FilaProductosServicios.Item(7))
                gvDetalleEntrada.SetFocusedRowCellValue("Combo Dinamico", FilaProductosServicios.Item(8))

                gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                If Moneda = "C$" Then
                    gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = False
                Else
                    gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False
                End If

                'If (FilaProductosServicios.Item(8) Or FilaProductosServicios.Item(8)) And Moneda = "C$" Then
                '    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                '    gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = False
                'ElseIf (FilaProductosServicios.Item(8) Or FilaProductosServicios.Item(8)) And Moneda = "USD$" Then
                '    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                '    gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False
                'ElseIf (FilaProductosServicios.Item(8) = False Or FilaProductosServicios.Item(8) = False) And Moneda = "C$" Then
                '    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = True
                '    gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = True
                'ElseIf (FilaProductosServicios.Item(8) = False Or FilaProductosServicios.Item(8) = False) And Moneda = "USD$" Then
                '    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = True
                '    gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = True
                'End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Indice"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Precio Unitario"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Cotizacion"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Descuento %"), 0.00000)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Descuento Valor"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdBodega"), glueBodegaM.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Excento IVA"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IVA"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Regalia"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdBodega"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Combo"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Nombre Producto"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Combo Dinamico"), False)
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            Dim fComboDinamico As New xfProductosComboDinamico
            Dim ds As New DataSet

            Dim sFecha As String = String.Format("{0}/{1}/{2} {3}:{4}", Format(Year(deFecha.EditValue), "0000"),
                                                 Format(Month(deFecha.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Hour(deFecha.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Minute(deFecha.EditValue), "00"))

            If Validar() Then
                ds = objnFG.Consultas(String.Format("   Select COALESCE([Precio Dolarizado],0) 
                                                        From ciCatalogoEp 
                                                        Where id_empresa = {0} And 
                                                        IdEquipoProducto = '{1}'",
                                                        IdEmpresa,
                                                        gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), "Precio")

                objeFac.IdEmpresa = IdEmpresa
                objeFac.IdCotizacion = IIf(tID.Text = "" Or tID.Text = vbNullString, "0", tID.EditValue)
                objeFac.IdVendedor = glueVendedor.EditValue
                objeFac.Descripcion = tDescripcion.Text
                objeFac.Fecha = sFecha
                objeFac.Validez = seDiasCredito.EditValue
                objeFac.IdCliente = glueClientes.EditValue
                objeFac.ClienteContado = teClienteContado.Text
                objeFac.IdBodega = glueBodegaM.EditValue
                objeFac.TipoFactura = IIf(rgOpc.SelectedIndex = 0, "Contado", "Crédito")
                objeFac.Moneda = IIf(Moneda = "C$", "Cordobas", "Dolares")
                objeFac.TipoCambio = Val(teTC.EditValue)
                objeFac.Exportacion = ceExportacion.Checked
                objeFac.Gravado = ceGravado.Checked
                objeFac.Excento = ceExcento.Checked
                objeFac.Exonerado = ceExonerado.Checked
                objeFac.IdDescuento = glueDescuentoGlobal.EditValue
                If rgOpc.SelectedIndex = 1 Then
                    objeFac.DescuentoGlobal = 0.00
                Else
                    objeFac.DescuentoGlobal = IIf(glueDescuentoGlobal.EditValue <= 0, 0.00, glueDescuentoGlobal.GetSelectedDataRow("Porcentaje"))
                End If

                objeFacD.IdEquipoProducto = gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")

                Dim strSubCadena() As String = Split(IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")), BuscarNombreProducto(gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")), "\")

                Dim strCadena As String = ""

                For Each s As String In strSubCadena
                    If strCadena = "" Then
                        strCadena = s
                    Else
                        strCadena = strCadena & vbCrLf & s
                    End If
                Next

                objeFacD.NombreProducto = strCadena 'gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")
                objeFacD.Indice = gvDetalleEntrada.GetFocusedRowCellValue("Indice")

                objeFacD.Cantidad = gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")
                objeFacD.UnidadMedida = gvDetalleEntrada.GetFocusedRowCellValue("Unidad Medida")
                If Moneda = "C$" Then
                    objeFacD.PrecioUnitario = gvDetalleEntrada.GetFocusedRowCellValue("Precio Unitario")
                Else
                    objeFacD.PrecioUnitarioUSD = gvDetalleEntrada.GetFocusedRowCellValue("Precio Unitario USD")
                End If

                objeFacD.DescuentoPorcentaje = gvDetalleEntrada.GetFocusedRowCellValue("Descuento %")
                objeFacD.Excento = gvDetalleEntrada.GetFocusedRowCellValue("Excento IVA")
                objeFacD.Regalia = gvDetalleEntrada.GetFocusedRowCellValue("Regalia")
                objeFacD.Combo = gvDetalleEntrada.GetFocusedRowCellValue("Combo")
                objeFacD.ComboDinamico = gvDetalleEntrada.GetFocusedRowCellValue("Combo Dinamico")

                objeFac.Anulada = False
                objeFac.AnuladaPor = ""
                objeFac.Uc = Usuario

                If Moneda = "C$" Then
                    objnFac.spCotizacion(objeFac, objeFacD)
                Else
                    objnFac.spCotizacionD(objeFac, objeFacD)
                End If
                tID.Text = objeFac.IdCotizacion

                CargarDetalle(tID.Text)
                deFecha.Enabled = False
            Else
                CargarDetalle(tID.Text)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Try
            Dim ds As New DataSet
            Dim dt As New DataSet
            Dim dss As New DataSet
            Dim dsa As New DataSet

            Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

            Dim Existencias As Double = 0.00
            Dim ExistenciasSA As Double = 0.00
            Dim ExistenciasAFuturo As Double = 0.00
            Dim Servicio As Boolean
            Dim Combo As Boolean
            Dim ComboDinamico As Boolean

            Dim Vista As GridView = CType(sender, GridView)
            Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
            Dim cId As GridColumn = Vista.Columns("IdEquipoProducto")
            Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

            Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
            Dim vId As String = CType(Vista.GetRowCellValue(e.RowHandle, cId), String)

            dt = objnFG.Consultas(String.Format("Select Coalesce([Utiliza Centro Costo],0) From mseEmpresas Where id_empresa = {0}", IdEmpresa), "ValidaCCE")

            ds = objnFG.Consultas(String.Format("Select Servicio,Combo,[Combo Dinamico] From ciCatalogoEP Where id_empresa = {0} And IdEquipoProducto = '{1}'", IdEmpresa, gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), "Servicio")
            Combo = ds.Tables(0).Rows(0).Item(1)
            ComboDinamico = ds.Tables(0).Rows(0).Item(2)

            If ds.Tables(0).Rows(0).Item(0) Then
                dss = objnFG.Consultas(String.Format("Select Servicio From ciCatalogoEP Where id_empresa = {0} And IdEquipoProducto = '{1}'", IdEmpresa, vId), "Servicio")
                Servicio = dss.Tables(0).Rows(0).Item(0)
            Else
                ExistenciasSA = 0

                If gvDetalleEntrada.GetFocusedRowCellValue("Regalia") Then
                    ds = objnFG.Consultas(String.Format("Select COALESCE(Existencia,0) From dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'{3}','{4}','{5}');",
                                                        IdEmpresa, Fecha, IdBodegaRegalia, vId, Microsoft.VisualBasic.Left(vId, 2), Microsoft.VisualBasic.Left(vId, 6)), "VerificaSaldo")
                Else
                    ds = objnFG.Consultas(String.Format("Select COALESCE(Existencia,0) From dbo.fExistenciaInventarioAFecha({0},'{1}',{2},'{3}','{4}','{5}');",
                                                        IdEmpresa, Fecha, glueBodegaM.EditValue, vId, Microsoft.VisualBasic.Left(vId, 2), Microsoft.VisualBasic.Left(vId, 6)), "VerificaSaldo")
                End If
                If ds.Tables(0).Rows.Count > 0 Then
                    Existencias = ds.Tables(0).Rows(0).Item(0)
                Else
                    Existencias = 0
                End If
            End If

            If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueVendedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueVendedor.EditValueChanged
        Try
            Dim dt As New DataSet

            If glueVendedor.EditValue Is Nothing Then
                MsgBox("Debe de Asociar al Vendedor a un Punto de Venta para poder Continuar", vbOKOnly, "Advertencia")
                glueVendedor.EditValue = -1
                Exit Sub
            End If
            If glueVendedor.EditValue > 0 Then
                If IsDBNull(glueVendedor.GetSelectedDataRow("IdPuntoVenta")) Then
                    MsgBox("Debe de Asociar al Vendedor a un Punto de Venta para poder Continuar", vbOKOnly, "Advertencia")
                    glueVendedor.EditValue = -1
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceExportacion_CheckedChanged(sender As Object, e As EventArgs) Handles ceExportacion.CheckedChanged
        ceGravado.Checked = False
        ceExcento.Checked = False
        ceExonerado.Checked = False
    End Sub

    Private Sub ceGravado_CheckedChanged(sender As Object, e As EventArgs) Handles ceGravado.CheckedChanged
        ceExportacion.Checked = False
        ceExonerado.Checked = False
    End Sub

    Private Sub ceExcento_CheckedChanged(sender As Object, e As EventArgs) Handles ceExcento.CheckedChanged
        ceExportacion.Checked = False
        ceExonerado.Checked = False
    End Sub

    Private Sub ceExonerado_CheckedChanged(sender As Object, e As EventArgs) Handles ceExonerado.CheckedChanged
        ceExportacion.Checked = False
        ceGravado.Checked = False
        ceExcento.Checked = False
    End Sub

    Private Sub glueClientes_EditValueChanged(sender As Object, e As EventArgs) Handles glueClientes.EditValueChanged
        If glueClientes.EditValue Is Nothing Then
            Exit Sub
        Else
            If glueClientes.EditValue = -1 Then
                'MsgBox("Debe seleccionar un Cliente para cargar los Productos, Servicios y poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                CargarCatalogo()
                If glueClientes.GetSelectedDataRow("Razon Social") = "CLIENTE CONTADO" Or
                    glueClientes.GetSelectedDataRow("Razon Social") = "CLIENTES DE CONTADO" Or
                    glueClientes.GetSelectedDataRow("Razon Social") = "CLIENTES CONTADO" Then
                    teClienteContado.Properties.ReadOnly = False
                    teClienteContado.Enabled = True
                    teClienteContado.Text = glueClientes.GetSelectedDataRow("Razon Social")
                Else
                    teClienteContado.Properties.ReadOnly = True
                    teClienteContado.Enabled = False
                    teClienteContado.Text = glueClientes.GetSelectedDataRow("Razon Social")
                End If
            End If
        End If
    End Sub

    Private Sub riglueProductosServicios_EditValueChanged(sender As Object, e As EventArgs) Handles riglueProductosServicios.EditValueChanged
        Dim vista As GridLookUpEdit = TryCast(sender, GridLookUpEdit)
        FilaProductosServicios = TryCast(vista.Properties.GetRowByKeyValue(vista.EditValue), DataRowView)
    End Sub

    Private Sub riglueProductosServicios_Popup(sender As Object, e As EventArgs) Handles riglueProductosServicios.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function BuscarNombreProducto(Id As String) As String
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Coalesce(Descripcion,'')
                                             From ciCatalogoEP
                                             Where id_empresa = {0} And
                                             IdEquipoProducto = '{1}';", IdEmpresa, Id), "VDP")

            If ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0).Item(0)
            Else
                Return String.Empty
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return String.Empty
        End Try
    End Function

    Private Sub glueDescuentoGlobal_Popup(sender As Object, e As EventArgs) Handles glueDescuentoGlobal.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDescuentoGlobal_EditValueChanged(sender As Object, e As EventArgs) Handles glueDescuentoGlobal.EditValueChanged
        If glueDescuentoGlobal.EditValue Is Nothing Then
            teDescPorcentaje.EditValue = 0.00
            Exit Sub
        ElseIf glueDescuentoGlobal.EditValue <= 0 Then
            teDescPorcentaje.EditValue = 0.00
        Else
            teDescPorcentaje.EditValue = glueDescuentoGlobal.GetSelectedDataRow("Porcentaje")
        End If
    End Sub

    Private Sub glueDesc_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class