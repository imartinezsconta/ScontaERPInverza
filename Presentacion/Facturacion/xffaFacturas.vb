Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Repository
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors
Imports System.IO

Public Class xffaFacturas
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaFacturas
    Dim objeFacD As New efaFacturasDetalle
    Dim objnFac As New nfaFacturas
    Dim objnAsientos As New nAsientos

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
                                                        DELETE FROM faFacturas 
                                                        WHERE id_empresa = {2} and IdFactura NOT IN (SELECT IdFactura FROM faFacturasDetalle Where id_empresa = {2});
                                                        Select  Q1.IdFactura,
                                                                Q1.IdAsientoContable,
                                                                Q1.NoFactura,
                                                                Q1.[Tipo Factura],
                                                                Q1.Anulada,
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
                                                                    Then Q1.[Total Factura] Else 0 
                                                                End As [Total Factura C$],
                                                                Case When Q1.Moneda = 'Cordobas' And Q1.Anulada = 0 
                                                                    Then Q1.[Total Factura Pagada] Else 0 
                                                                End As [Total Factura C$ Pagada],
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
                                                                    Then Q1.[Total Factura USD] Else 0 End 
                                                                As [Total Factura USD$],
                                                                Case When Q1.Moneda = 'Dolares' And Q1.Anulada = 0 
                                                                    Then Q1.[Total Factura USD Pagada] Else 0 
                                                                End As [Total Factura USD$ Pagada],
                                                                Q1.[Tipo Cambio],
                                                                Q1.Pagada,
                                                                Q1.Aplicada,
                                                                Q1.Contabilizada,
                                                                Q1.Credito,
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.IdBodega,
                                                                Q1.Exportacion,
                                                                Q1.Gravado,
                                                                Q1.Excento,
                                                                Q1.Exonerado,
                                                                Coalesce(Q1.[Generado Caja],0) As [Generado Caja],
                                                                Coalesce(Q1.IdROC,0) As IdROC,
                                                                Coalesce(Q1.IdDescuento,0) As IdDescuento,
                                                                Coalesce(Q1.[Descuento Global],0.00) As [Descuento Global],
                                                                Q1.uc,
                                                                Q1.fc,
                                                                Q1.um,
                                                                Q1.fm
                                                        From faFacturas As Q1 
                                                        Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q1.id_empresa = Q2.id_empresa 
                                                        Left Join faVendedores As Q3 On Q1.IdVendedor = Q3.IdVendedor And Q1.id_empresa = Q3.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} Order By Q1.NoFactura,Q1.Fecha", Fi, Ff, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdFactura,
                                                                    Q1.IdEquipoProducto,
                                                                    Q1.[Nombre Producto],
                                                                    Q1.Indice,
                                                                    Q2.Descripcion,
                                                                    Q1.[Unidad Medida],
                                                                    Q1.IdCentroCosto,
                                                                    Q1.Cantidad,
                                                                    Q1.[Descuento %],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Precio Unitario] Else 0 End As [Precio Unitario C$],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Sub Total] Else 0 End As [Sub Total C$],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Descuento Valor] Else 0 End As [Descuento Valor C$],
                                                                    Q1.[Excento IVA],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[IVA] Else 0 End As [IVA C$],
                                                                    Case When Q3.Moneda = 'Cordobas' Then Q1.[Total Factura] Else 0 End As [Total Factura C$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Precio Unitario USD] Else 0 End As [Precio Unitario USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Sub Total USD] Else 0 End As [Sub Total USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Descuento Valor USD] Else 0 End As [Descuento Valor USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[IVA USD] Else 0 End As [IVA USD$],
                                                                    Case When Q3.Moneda = 'Dolares' Then Q1.[Total Factura USD] Else 0 End As [Total Factura USD$],
                                                                    Q1.Anulada,
                                                                    Q1.Regalia,
                                                                    Q1.IdBodega,
                                                                    Coalesce(Q1.Combo,0) As Combo,
                                                                    Coalesce(Q1.[Combo Dinamico],0) As [Combo Dinamico]
                                                           From faFacturasDetalle As Q1 
                                                           Inner Join ciCatalogoEP Q2 on Q1.IdEquipoProducto = Q2.IdEquipoProducto And Q1.id_empresa = Q2.id_empresa 
                                                           Inner Join faFacturas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdFactura = Q3.IdFactura 
                                                           Where Q1.id_empresa = {0} And Q1.Imprimible = 1", IdEmpresa), "FacturasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Facturas").Columns("IdFactura"), dsm.Tables("FacturasDetalle").Columns("IdFactura"), False)
                gcRegistros.DataSource = dsm.Tables("Facturas")

                gvRegistros.Columns("IdFactura").Width = 150
                gvRegistros.Columns("IdAsientoContable").Width = 120
                gvRegistros.Columns("NoFactura").Width = 120
                gvRegistros.Columns("Tipo Factura").Width = 120
                gvRegistros.Columns("Anulada").Width = 100
                gvRegistros.Columns("Fecha").Width = 100
                gvRegistros.Columns("IdCliente").Width = 100
                gvRegistros.Columns("Razon Social").Width = 250
                gvRegistros.Columns("IdVendedor").Width = 100
                gvRegistros.Columns("Nombre Completo").Width = 250
                gvRegistros.Columns("Descripcion").Width = 450
                gvRegistros.Columns("Moneda").Width = 100
                gvRegistros.Columns("Sub Total C$").Width = 150
                gvRegistros.Columns("Descuento C$").Width = 150
                gvRegistros.Columns("IVA C$").Width = 150
                gvRegistros.Columns("Total Factura C$").Width = 150
                gvRegistros.Columns("Total Factura C$ Pagada").Width = 150
                gvRegistros.Columns("Sub Total USD$").Width = 250
                gvRegistros.Columns("Descuento USD$").Width = 250
                gvRegistros.Columns("IVA USD$").Width = 200
                gvRegistros.Columns("Total Factura USD$").Width = 250
                gvRegistros.Columns("Total Factura USD$ Pagada").Width = 250
                gvRegistros.Columns("Tipo Cambio").Width = 120
                gvRegistros.Columns("Pagada").Width = 100
                gvRegistros.Columns("Aplicada").Width = 120
                gvRegistros.Columns("Contabilizada").Width = 120
                gvRegistros.Columns("Credito").Width = 100
                gvRegistros.Columns("Dias Credito").Width = 150
                gvRegistros.Columns("Fecha Vencimiento").Width = 100
                gvRegistros.Columns("IdBodega").Width = 100
                gvRegistros.Columns("Gravado").Width = 100
                gvRegistros.Columns("Exportacion").Width = 90
                gvRegistros.Columns("Exonerado").Width = 90
                gvRegistros.Columns("Excento").Width = 90
                gvRegistros.Columns("Exonerado").Width = 90
                gvRegistros.Columns("Generado Caja").Width = 120
                gvRegistros.Columns("IdROC").Width = 150
                gvRegistros.Columns("IdDescuento").Width = 100
                gvRegistros.Columns("Descuento Global").Width = 150
                gvRegistros.Columns("uc").Width = 100
                gvRegistros.Columns("um").Width = 100
                gvRegistros.Columns("fc").Width = 100
                gvRegistros.Columns("fm").Width = 100


                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento C$").Summary.Add(Data.SummaryItemType.Sum, "Descuento C$", "{0:n2}")
                gvRegistros.Columns.Item("IVA C$").Summary.Add(Data.SummaryItemType.Sum, "IVA C$", "{0:n2}")
                gvRegistros.Columns.Item("Total Factura C$").Summary.Add(Data.SummaryItemType.Sum, "Total Factura C$", "{0:n2}")
                gvRegistros.Columns.Item("Total Factura C$ Pagada").Summary.Add(Data.SummaryItemType.Sum, "Total Factura C$ Pagada", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento USD$").Summary.Add(Data.SummaryItemType.Sum, "Descuento USD$", "{0:n2}")
                gvRegistros.Columns.Item("IVA USD$").Summary.Add(Data.SummaryItemType.Sum, "IVA USD$", "{0:n2}")
                gvRegistros.Columns.Item("Total Factura USD$").Summary.Add(Data.SummaryItemType.Sum, "Total Factura USD$", "{0:n2}")
                gvRegistros.Columns.Item("Total Factura USD$ Pagada").Summary.Add(Data.SummaryItemType.Sum, "Total Factura USD$ Pagada", "{0:n2}")

                'gvRegistros.OptionsView.ColumnAutoWidth = False
                'gvRegistros.BestFitColumns()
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
            teFactura.Text = String.Empty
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

    Private Sub xffaFacturas_Load(sender As Object, e As EventArgs) Handles Me.Load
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
            wuiBotones.Buttons(6).Properties.Enabled = True
        Else
            wuiBotones.Buttons(0).Properties.Enabled = True
            wuiBotones.Buttons(1).Properties.Enabled = True
            wuiBotones.Buttons(2).Properties.Enabled = True
            wuiBotones.Buttons(3).Properties.Enabled = False
            wuiBotones.Buttons(6).Properties.Enabled = True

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

            With Me.glueDescuentoGlobal.Properties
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

        If RegistraVehiculos Then
            wuiBotones.Buttons(5).Properties.Visible = True
        Else
            wuiBotones.Buttons(5).Properties.Visible = False
        End If
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet
        Dim dt As New DataSet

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
                                                Where Q1.id_empresa = {0} And Activo = 1;", IdEmpresa), "Clientes")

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

            ds = objnFG.Consultas(String.Format("Select * 
                                                From faVendedores 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "Vendedores")
            gluevVendedor.Columns.Clear()
            glueVendedor.Properties.DataSource = ds.Tables(0)
            glueVendedor.Properties.ValueMember = "IdVendedor"
            glueVendedor.Properties.DisplayMember = "Nombre Completo"
            gluevVendedor.OptionsView.ColumnAutoWidth = False
            gluevVendedor.BestFitColumns()
            glueVendedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            dt = objnFG.Consultas(String.Format("Select IdDescuento,
                                                        Descripcion,
                                                        Porcentaje,
                                                        Activo
                                                From faDescuentos 
                                                Where id_empresa = {0} And 
                                                Activo = 1;", IdEmpresa), "DescuentoGlobal")
            gluevDescuentoGlobal.Columns.Clear()
            glueDescuentoGlobal.Properties.DataSource = dt.Tables(0)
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
                                                    WHERE [unidadesSaldoFinal] > 0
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

    Private Sub CargarDetalle(ByVal IdFactura As String)
        Dim ds As New DataSet

        Try
            CargarAuxiliares()
            If Moneda = "C$" Then
                ds = objnFG.Consultas(String.Format("Select IdFactura,
                                                            IdEquipoProducto,
                                                            [Nombre Producto],
                                                            Indice,
                                                            [Unidad Medida],  
                                                            Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                            Cantidad,
                                                            [Precio Unitario],
                                                            [Sub Total],
                                                            Case When [Descuento %] Is Null Then 0 Else [Descuento %] End As [Descuento %],
                                                            Case When [Descuento Valor] Is Null Then 0 Else [Descuento Valor] End As [Descuento Valor],
                                                            [Excento IVA],
                                                            IVA,
                                                            [Total Factura],
                                                            Regalia,
                                                            IdBodega,
                                                            Coalesce(Combo,0) As Combo,
                                                            Coalesce([Combo Dinamico],0) As [Combo Dinamico]
                                                    From faFacturasDetalle Where IdFactura = '{0}' And id_empresa = {1} And Imprimible = 1",
                                                    IdFactura, IdEmpresa), "FacturasDetalle")
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)

                gvDetalleEntrada.Columns("IdFactura").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Indice").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Sub Total").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo Dinamico").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdEquipoProducto").ColumnEdit = riglueProductosServicios
                gvDetalleEntrada.Columns("IdEquipoProducto").Width = 100

                gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvDetalleEntrada.Columns("IdCentroCosto").Width = 80

                gvDetalleEntrada.Columns("Nombre Producto").Width = 500
                gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Cantidad").Width = 130
                gvDetalleEntrada.Columns("Descuento %").Width = 100
                gvDetalleEntrada.Columns("Descuento Valor").Width = 130
                gvDetalleEntrada.Columns("Precio Unitario").Width = 130
                gvDetalleEntrada.Columns("Total Factura").Width = 180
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
                If ModificaDescuento Then
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = True
                Else
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                End If
                gvDetalleEntrada.Columns("Descuento Valor").ColumnEdit = ritDescuentoValor

                gvDetalleEntrada.Columns("Precio Unitario").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Total Factura").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Sub Total").Summary.Add(Data.SummaryItemType.Sum, "Sub Total", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Descuento Valor").Summary.Add(Data.SummaryItemType.Sum, "Descuento Valor", "{0:n2}")
                gvDetalleEntrada.Columns.Item("IVA").Summary.Add(Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Total Factura").Summary.Add(Data.SummaryItemType.Sum, "Total Factura", "{0:n2}")

                gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            Else
                ds = objnFG.Consultas(String.Format("Select IdFactura,
                                                            IdEquipoProducto,
                                                            [Nombre Producto],
                                                            Indice,
                                                            [Unidad Medida],
                                                            Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                            Cantidad,
                                                            [Precio Unitario USD],
                                                            [Sub Total USD],
                                                            Case When [Descuento %] Is Null Then 0 Else [Descuento %] End As [Descuento %],
                                                            Case When [Descuento Valor USD] Is Null Then 0 Else [Descuento Valor USD] End As [Descuento Valor USD],
                                                            [Excento IVA],
                                                            [IVA USD],
                                                            [Total Factura USD],
                                                            Regalia,
                                                            IdBodega,
                                                            Coalesce(Combo,0) As Combo,
                                                            Coalesce([Combo Dinamico],0) As [Combo Dinamico]
                                                    From faFacturasDetalle Where IdFactura = '{0}' And id_empresa = {1} And Imprimible = 1",
                                                IdFactura, IdEmpresa), "FacturasDetalle")
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)
                gvDetalleEntrada.Columns("IdFactura").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Indice").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Sub Total USD").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Combo Dinamico").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdEquipoProducto").ColumnEdit = riglueProductosServicios

                gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvDetalleEntrada.Columns("IdCentroCosto").Width = 80

                gvDetalleEntrada.Columns("IdEquipoProducto").Width = 100
                gvDetalleEntrada.Columns("Nombre Producto").Width = 500
                gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Cantidad").Width = 130
                gvDetalleEntrada.Columns("Descuento %").Width = 100
                gvDetalleEntrada.Columns("Descuento Valor USD").Width = 130
                gvDetalleEntrada.Columns("Precio Unitario USD").Width = 130
                gvDetalleEntrada.Columns("Total Factura USD").Width = 180
                gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False

                ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
                ritCantidad.Mask.EditMask = "n2"
                ritCosto.Mask.MaskType = Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n4"
                ritDescuento.Mask.MaskType = Mask.MaskType.Numeric
                ritDescuento.Mask.EditMask = "P6"
                If ModificaDescuento Then
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = True
                Else
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                End If

                gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
                gvDetalleEntrada.Columns("Precio Unitario USD").ColumnEdit = ritCosto
                gvDetalleEntrada.Columns("Descuento %").ColumnEdit = ritDescuento

                gvDetalleEntrada.Columns("Precio Unitario USD").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Total Factura USD").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n4}")
                gvDetalleEntrada.Columns.Item("Sub Total USD").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD", "{0:n2}")
                gvDetalleEntrada.Columns.Item("Descuento Valor USD").Summary.Add(Data.SummaryItemType.Sum, "Descuento Valor USD", "{0:n2}")
                gvDetalleEntrada.Columns.Item("IVA USD").Summary.Add(Data.SummaryItemType.Sum, "IVA USD", "{0:n4}")
                gvDetalleEntrada.Columns.Item("Total Factura USD").Summary.Add(Data.SummaryItemType.Sum, "Total Factura USD", "{0:n4}")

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

                                            UPDATE faFacturasDetalle
                                            SET
                                                [Descuento %] = (@Porcentaje * 100)
                                            WHERE id_empresa = {11} AND IdFactura = '{10}';

                                            UPDATE faFacturas 
                                            SET 
                                                /*Descripcion = '{0}',*/ 
                                                NoFactura = '{1}', 
                                                Fecha = '{2}', 
                                                Credito = {3}, 
                                                [Dias Credito] = {4}, 
                                                [Fecha Vencimiento] = DATEADD(DAY,{4},Fecha), 
                                                IdCliente = {5}, 
                                                IdBodega = {6}, 
                                                [Sub Total] = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) FROM faFacturasDetalle AS cfd  
                                                                WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                Descuento = (SELECT SUM(cfd.[Descuento Valor]) FROM faFacturasDetalle AS cfd  
                                                                WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                IVA = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) FROM faFacturasDetalle AS cfd  
                                                                WHERE cfd.IdFactura = '{10}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {11} AND cfd.Imprimible = 1) * 0.15, 
                                                [Total Factura] = (SELECT SUM(cfd.[Total Factura]) FROM faFacturasDetalle AS cfd  
                                                                    WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1), 
                                                [Total Factura Pagada] = Case When @TF = 'Crédito'
                                                                            Then
                                                                                0
                                                                            Else
                                                                                (SELECT SUM(cfd.[Total Factura]) FROM faFacturasDetalle AS cfd  
                                                                                WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)
                                                                            End,
                                                [Sub Total USD] = (SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) FROM faFacturasDetalle AS cfd  
                                                                    WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [Descuento USD] = (SELECT SUM(cfd.[Descuento Valor]) FROM faFacturasDetalle AS cfd  
                                                                    WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [IVA USD] = ((SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) FROM faFacturasDetalle AS cfd  
                                                                WHERE cfd.IdFactura = '{10}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {11} AND cfd.Imprimible = 1) * 0.15)/{7}, 
                                                [Total Factura USD] = (SELECT SUM(cfd.[Total Factura]) FROM faFacturasDetalle AS cfd  
                                                                        WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}, 
                                                [Total Factura USD Pagada] = Case When @TF = 'Crédito' 
                                                                                Then
                                                                                    0
                                                                                Else
                                                                                    (SELECT SUM(cfd.[Total Factura]) FROM faFacturasDetalle AS cfd  
                                                                                    WHERE cfd.IdFactura = '{10}' AND cfd.id_empresa = {11} AND cfd.Imprimible = 1)/{7}
                                                                                End,
                                                [Pagada] =  Case When @TF = 'Crédito' 
                                                                Then
                                                                    0
                                                                Else
                                                                    1
                                                                End,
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
                                            WHERE IdFactura = '{10}' AND id_empresa = {11}",
        tDescripcion.Text, teFactura.Text, FechaAux,
        IIf(rgOpc.SelectedIndex = 0, 0, 1), seDiasCredito.EditValue,
        glueClientes.EditValue, glueBodegaM.EditValue, Val(teTC.EditValue),
        IIf(rgOpc.SelectedIndex = 0, "Contado", "Crédito"),
        Usuario, tID.EditValue, IdEmpresa, IIf(Moneda = "C$", "Cordobas", "Dolares"),
        ceExportacion.Checked, ceGravado.Checked, ceExcento.Checked,
        ceExonerado.Checked, glueVendedor.EditValue, teClienteContado.EditValue,
        DescuentoGlobal, glueDescuentoGlobal.EditValue))
    End Sub

    Private Function ObtenerPrecioVentaCatalogo(Id As String) As Double
        Dim dw As New DataSet
        Dim Pv As Double = 0

        Try
            dw = objnFG.Consultas(String.Format("
                                                Select  [Precio Venta],
                                                        [Precio Dolarizado] 
                                                From ciCatalogoEP Where id_empresa = {0}
                                                And IdEquipoProducto = '{1}'", IdEmpresa, Id), "ValidaP")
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
            If IsDBNull(gvRegistros.GetFocusedRowCellValue("IdFactura")) Then
                MsgBox("Debe seleccionar un Id adecuado para editar, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("IdFactura") Is Nothing Then
                MsgBox("Debe seleccionar un Id adecuado para editar, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulada") = True Or gvRegistros.GetFocusedRowCellValue("Aplicada") = True Or gvRegistros.GetFocusedRowCellValue("Pagada") = True Then
                If gvRegistros.GetFocusedRowCellValue("Pagada") = True And gvRegistros.GetFocusedRowCellValue("Tipo Factura") <> "Contado" Then
                    MsgBox("Esta Factura no puede ser modificado porque puede estar Aplicada, Anulada o Pagada", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If
            If gvRegistros.GetFocusedRowCellValue("Contabilizada") = True Then
                MsgBox("Esta Factura no puede ser modificada porque esta Contabilizada", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Then
                MsgBox("Esta Factura no puede ser modificada porque esta Aplicada", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                MsgBox("Esta Factura no puede ser modificada porque esta Anulada", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            Habilitar(False)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            CargarAuxiliares()
            DobleClick = True
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdFactura")
            teFactura.EditValue = gvRegistros.GetFocusedRowCellValue("NoFactura")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
            glueClientes.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
            teClienteContado.EditValue = gvRegistros.GetFocusedRowCellValue("Razon Social")
            seDiasCredito.EditValue = gvRegistros.GetFocusedRowCellValue("Dias Credito")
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
            glueDescuentoGlobal.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdDescuento")), -1, gvRegistros.GetFocusedRowCellValue("IdDescuento"))
            teDescPorcentaje.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Descuento Global")), 0.00, (gvRegistros.GetFocusedRowCellValue("Descuento Global") * 100))
            ceExportacion.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Exportacion")), False, gvRegistros.GetFocusedRowCellValue("Exportacion"))
            ceGravado.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Gravado")), False, gvRegistros.GetFocusedRowCellValue("Gravado"))
            ceExcento.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Excento")), False, gvRegistros.GetFocusedRowCellValue("Excento"))
            ceExonerado.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Exonerado")), False, gvRegistros.GetFocusedRowCellValue("Exonerado"))
            rgOpc.SelectedIndex = IIf(gvRegistros.GetFocusedRowCellValue("Credito"), 1, 0)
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
                Case "FC"
                    Moneda = "C$"
                    txtRotuloFactura.Text = "Administración y Control de Facturas x Venta - Córdobas (C$)"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    DobleClick = False
                    deFecha.Focus()
                    tID.EditValue = 0
                    Crear = True
                    DobleClick = False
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
                Case "FD"
                    Moneda = "USD$"
                    txtRotuloFactura.Text = "Administración y Control de Facturas x Venta - Dólares (USD$)"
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
                Case "Desaplicar"
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos para Desaplicar Factura, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizada") Then
                        MsgBox("No se puede Desaplicar esta Factura porque ya se encuentra Contabilizada, por favor Descontabilice y luego reintentelo")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        MsgBox("No se puede desaplicar esta factura porque se encuentra Anulada, si quiere modificarla primero deberá reactivarla", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

                    If RegistrosSeleccionados.Length > 0 Then
                        Dim FilaSeleccionada As DataRow
                        For Each Fila As Integer In RegistrosSeleccionados
                            FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                            If FilaSeleccionada.Item(24) = True Or FilaSeleccionada.Item(4) = True Or FilaSeleccionada.Item(23) = False Then
                                objnFac.spDesaplicaFacturas(IdEmpresa, FilaSeleccionada.Item(0), Usuario)
                            End If
                        Next
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                        ActualizarAP()
                    Else
                        MsgBox("No ha seleccionado ningún registro para Desaplicar", MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    If gvRegistros.GetFocusedRowCellValue("Aplicada") = False And gvRegistros.GetFocusedRowCellValue("Contabilizada") = False Then
                        MsgBox("No se puede imprimir la factura mientras no esté Aplicada y Contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    ds = objnFG.Consultas(String.Format("Select Q1.IdArchivoPlantilla,
                                                                Q2.Voucher 
                                                        From faTipoFactura As Q1
                                                        Inner Join faReporteFactura As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdArchivoPlantilla = Q2.IdArchivo
                                                        Where Q1.id_empresa = {0} And Q1.IdTipoFactura = '{1}'",
                                                          IdEmpresa, gvRegistros.GetFocusedRowCellValue("Tipo Factura")), "Plantilla")
                    Dim dl As New DataSet
                    Dim Informe As New PlantillaFactura
                    Dim InformeP As New PlantillaFacturaParalela
                    Dim InformeV As New PlantillaFacturaVoucher
                    Dim srEF As New srEncabezadoFactura
                    Dim srDF As New srDetalleFactura

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Dim fCF As New xfConfigurarPlantillaFactura

                    Dim Margenes As New Margins(0, 0, 0, 0)

                    If ds.Tables(0).Rows.Count > 0 Then

                        If ds.Tables(0).Rows(0).Item(1) = False And (ds.Tables(0).Rows(0).Item(0) = 1 Or ds.Tables(0).Rows(0).Item(0) = 2) Then
                            Informe = fCF.ConfigurarFactura(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            Informe.DataSource = Nothing

                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                                gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                Informe.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                    Informe.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblPrecioConDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalconDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblPrecioConDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalconDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.Margins = Margenes

                                Informe.CreateDocument()
                                If gvRegistros.GetFocusedRowCellValue("Anulada") Then
                                    For i = 0 To Informe.Pages.Count - 1
                                        Informe.Pages(i).AssignWatermark(CrearMarcadeAgua(Informe, "FACTURA ANULADA"))
                                    Next i
                                End If
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        ElseIf ds.Tables(0).Rows(0).Item(1) = False And ds.Tables(0).Rows(0).Item(0) = 5 Then
                            InformeP = fCF.ConfigurarFactura(InformeP, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            srEF = fCF.ConfigurarEF(srEF, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            srDF = fCF.ConfigurarDF(srDF, IdEmpresa, ds.Tables(0).Rows(0).Item(0))

                            InformeP.DataSource = Nothing
                            srEF.DataSource = Nothing
                            srDF.DataSource = Nothing

                            InformeP.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                                 gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")
                            srEF.DataSource = objnFG.Consultas(String.Format("Select Distinct IdFactura,Fecha,Credito From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                             gvRegistros.GetFocusedRowCellValue("IdFactura")), "EF")
                            srDF.DataSource = objnFG.Consultas(String.Format("Select Cantidad,Producto,[Precio con Descuento],[Sub Total con Descuento] From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                             gvRegistros.GetFocusedRowCellValue("IdFactura")), "DF")
                            InformeP.xrsrEF.ReportSource = srEF
                            InformeP.xrsrDF.ReportSource = srDF

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeP.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeP.xpLogo.Sizing = PictureSizeMode.Stretch
                                    InformeP.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If
                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                InformeP.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                srDF.lblPrecioConDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                srDF.lblSubTotalconDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeP.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                InformeP.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                srDF.lblPrecioConDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                srDF.lblSubTotalconDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeP.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If
                            InformeP.lblValorFacturaCordobas.TextFormatString = "{0:C$###,###,###,##0.00}"
                            InformeP.lblValorFacturaDolares.TextFormatString = "{0:U$###,###,###,##0.00}"

                            If InformeP.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformeP.PrintingSystem
                                InformeP.Margins = Margenes
                                InformeP.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        Else
                            InformeV = fCF.ConfigurarFactura(InformeV, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            InformeV.DataSource = Nothing
                            InformeV.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                                 gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeV.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeV.xpLogo.Sizing = PictureSizeMode.Stretch
                                    InformeV.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If InformeV.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                InformeV.Margins = Margenes
                                InformeV.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        End If
                    End If
                Case "Vehiculo"
                    Dim Informe As New PlantillaFacturaVehicular
                    Dim fCF As New xfConfigurarPlantillaFactura
                    Dim Margenes As New Margins(0, 0, 0, 0)
                    Dim dv As New DataSet

                    dv = objnFG.Consultas(String.Format("
                        IF EXISTS(
	                        SELECT	ffd.IdFactura 
	                        FROM faFacturasDetalle AS ffd
	                        WHERE ffd.id_empresa = {0} AND 
	                        ffd.IdFactura = '{1}' AND ffd.IdEquipoProducto IN (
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
                        END
                    ", IdEmpresa,
                       gvRegistros.GetFocusedRowCellValue("IdFactura")), "Valida")

                    If dv.Tables(0).Rows(0).Item(0) = 0 Then
                        MsgBox("Esta factura no corresponde a la venta de vehículo, por favor verifique y utilice la opción de impresión normal para continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Informe = fCF.ConfigurarFactura(Informe, IdEmpresa, 8)
                    Informe.DataSource = Nothing

                    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                            gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFacturaVehicular")

                    If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                        Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblPrecioConDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblSubTotalconDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                        Informe.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                    Else
                        Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblPrecioConDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblSubTotalconDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                        Informe.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.Margins = Margenes
                        Informe.CreateDocument()
                        If gvRegistros.GetFocusedRowCellValue("Anulada") Then
                            For i = 0 To Informe.Pages.Count - 1
                                Informe.Pages(i).AssignWatermark(CrearMarcadeAgua(Informe, "FACTURA ANULADA"))
                            Next i
                        End If
                        Reporte.WindowState = FormWindowState.Maximized
                        Reporte.ShowDialog()
                    Else
                        MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                    End If
                Case "Descontabilizar Factura"
                    Try
                        Dim dt As New DataSet
                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Descontabilizar Factura, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                            MsgBox("No se puede desaplicar esta factura porque se encuentra Anulada, si quiere modificarla primero deberá reactivarla", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                                If FilaSeleccionada.Item(1) <> vbNullString Then

                                    If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    ElseIf FilaSeleccionada.Item("Pagada") And FilaSeleccionada.Item("Tipo Factura") <> "Contado" Then
                                        MsgBox("No se puede Descontabilizar esta Factura porque se encuentra Pagada, por favor verifique", vbOKOnly, "Advertencia")
                                    ElseIf FilaSeleccionada.Item("Anulada") Then
                                        MsgBox("No se puede Descontabilizar esta Factura porque se encuentra Anulada, por favor verifique", vbOKOnly, "Advertencia")
                                    Else
                                        dt = objnFG.Consultas(String.Format("   SELECT	COALESCE(COUNT(*),0)
                                                                                FROM faFacturasPagos AS ffp
                                                                                WHERE ffp.id_empresa = {0} AND 
                                                                                ffp.IdFactura = '{1}';",
                                                            IdEmpresa,
                                                            FilaSeleccionada.Item("IdFactura")), "Valida")
                                        If dt.Tables(0).Rows(0).Item(0) = 0 Then
                                            objnFG.EjecutarComando(String.Format("Execute spDescontabilizarFacturas {0},'{1}','{2}','{3}'", IdEmpresa,
                                                             FilaSeleccionada.Item(0), FilaSeleccionada.Item(1), Usuario))
                                        Else
                                            MsgBox(String.Format("La Factura: '{0}', no se puede Descontabilizar pues tiene pagos asociados", FilaSeleccionada.Item("IdFactura")), vbOKOnly, "Advertencia")
                                        End If
                                    End If
                                    IdAsiento = vbNullString
                                End If
                            Next
                            'MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Descontabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If

                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Reactivar Factura"
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos para Reactivar Factura, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If MsgBox("¿Esta Seguro que quiere Reactivar la Factura: " & gvRegistros.GetFocusedRowCellValue("IdFactura") & " ?", vbYesNo, "Por favor elija su Opción") = vbYes Then
                            objnFG.EjecutarComando(String.Format("  DECLARE @Error      NVARCHAR(4000),
                                                                            @IdAsiento  VARCHAR(50) = '',
                                                                            @IdAsientoR VARCHAR(50) = '';
                                                                                    
                                                                    BEGIN TRAN
                                                                    BEGIN TRY
                                                                        UPDATE faFacturas   
                                                                        SET
                                                                            Anulada = 0,
                                                                            [Anulada Por] = '',
                                                                            [Fecha Anulacion] = NULL
                                                                        WHERE IdFactura = '{0}' And id_empresa = {1};

                                                                        UPDATE faFacturasDetalle
                                                                        SET 
                                                                            Anulada = 0
                                                                        WHERE IdFactura = '{0}' 
                                                                        And id_empresa = {1}

                                                                        SELECT  @IdAsiento = COALESCE(IdAsientoContable,'')
                                                                        FROM faFacturas
                                                                        WHERE id_empresa = {1} AND
                                                                        IdFactura = '{0}';

                                                                        IF @IdAsiento <> ''
                                                                        BEGIN
                                                                            SELECT  @IdAsientoR = COALESCE(IdAsiento,'')
                                                                            FROM cAsientoMaestro
                                                                            WHERE id_empresa = {1} AND
                                                                            AsientoReversion = @IdAsiento;

                                                                            DELETE FROM cAsientoSoportes WHERE id_empresa = {1} AND IdAsiento = @IdAsientoR; 
                                                                            DELETE FROM cAsientoDetalle WHERE id_empresa = {1} AND IdAsiento = @IdAsientoR; 
                                                                            DELETE FROM cAsientoMaestro WHERE id_empresa = {1} AND IdAsiento = @IdAsientoR;

                                                                            UPDATE cAsientoMaestro
                                                                            SET
                                                                                Revertido = 0,
                                                                                FechaReversion = NULL,
                                                                                AsientoReversion = ''
                                                                            WHERE id_empresa = {1} AND IdAsiento = @IdAsiento;
                                                                        END

                                                                        COMMIT TRAN
                                                                    END TRY
                                                                    BEGIN CATCH
                                                                        SET @Error = Error_Message()
                                                                        RAISERROR(@Error,16,1)
                                                                        ROLLBACK TRAN
                                                                    END CATCH",
                                                                 gvRegistros.GetFocusedRowCellValue("IdFactura"),
                                                                 IdEmpresa))
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    Else
                        MsgBox("Esta Factura no esta Anulada, por lo tanto no se puede Reactivar, por favor verifique", vbOKOnly, "Advertencia")
                    End If
                Case "Contabilizar Facturas"
                    Try
                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Desaplicar Factura, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Contabilizada") Then
                            MsgBox("No se puede Contabilizar esta Factura porque se encuentra Contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Aplicada") = False Then
                            MsgBox("No se puede Contabilizar esta factura si no está aplicada, por favor edita la factura y aplíquela para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                                If FilaSeleccionada.Item(1) = vbNullString Or FilaSeleccionada.Item(1) = "" Then
                                    objnFG.EjecutarComando(String.Format("Execute spContabilizarFacturasCredito {0},'{1}','{2}','{3}'", IdEmpresa,
                                                             FilaSeleccionada.Item(0), FilaSeleccionada.Item(1), Usuario))
                                    IdAsiento = vbNullString
                                End If
                            Next
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If

                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Copiar Factura"
                    Dim dt As New DataSet
                    Dim frmCC As New xffaCopiarFactura

                    If gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        MsgBox("La Factura no puede ser copiada porque esta anulada, por favor verifique", vbOKOnly, "Advertencia")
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

                    frmCC.CargarAuxiliares()
                    frmCC.teIdF.EditValue = gvRegistros.GetFocusedRowCellValue("IdFactura")
                    frmCC.deFf.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                    frmCC.deFV.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")
                    frmCC.teValidez.EditValue = gvRegistros.GetFocusedRowCellValue("Dias Credito")
                    frmCC.glueClientes.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
                    frmCC.glueVendedor.EditValue = gvRegistros.GetFocusedRowCellValue("IdVendedor")
                    frmCC.teMoneda.EditValue = gvRegistros.GetFocusedRowCellValue("Moneda")

                    If dt.Tables(0).Rows(0).Item(0) = 0 Then
                        frmCC.teNoFactura.Properties.ReadOnly = False
                    Else
                        frmCC.teNoFactura.Properties.ReadOnly = True
                    End If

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

            Select Case tag
                Case "Aplicar e Imprimir"
                    Dim pd As New PrintDocument

                    Dim st As New PrintDialog
                    Dim IdAsiento As String = ""

                    objnFG.EjecutarComando(String.Format("Update faFacturas Set IdAsientoContable = '' Where id_empresa = {0} And IdAsientoContable Is NULL", IdEmpresa))

                    If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    ActualizarMaestro()

                    Try
                        objnFac.spAplicarFacturas(IdEmpresa, tID.Text, Usuario)
                        MsgBox(String.Format("Operación Realizada con Exito, El ID de Factura es '{0}'", tID.Text.ToString), MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)

                        objnAsientos.spContabilizarFacturasCredito(IdEmpresa, tID.EditValue.ToString, IdAsiento, Usuario)
                        MsgBox(String.Format("Contabilización Realizada con Exito, IdAsiento: '{0}'", IdAsiento), MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Felicidades")

                        If MsgBox("¿Desea Imprimir la Factura en este momento?", vbYesNo, "Por favor elija la Acción") = vbYes Then
                            ds = objnFG.Consultas(String.Format("Select Q1.IdArchivoPlantilla,
                                                                        Q2.Voucher 
                                                                From faTipoFactura As Q1
                                                                Inner Join faReporteFactura As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdArchivoPlantilla = Q2.IdArchivo
                                                                Where Q1.id_empresa = {0} And Q1.IdTipoFactura = '{1}'",
                                                          IdEmpresa, IIf(rgOpc.SelectedIndex = 0, "Contado", "Crédito")), "Plantilla")
                            Dim fCF As New xfConfigurarPlantillaFactura

                            Dim dl As New DataSet
                            Dim Informe As New PlantillaFactura
                            Dim InformeP As New PlantillaFacturaParalela
                            Dim InformeV As New PlantillaFacturaVoucher
                            Dim srEF As New srEncabezadoFactura
                            Dim srDF As New srDetalleFactura

                            dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                            Dim Margenes As New Margins(0, 0, 0, 0)

                            If ds.Tables(0).Rows.Count > 0 Then

                                If ds.Tables(0).Rows(0).Item(1) = False And (ds.Tables(0).Rows(0).Item(0) = 1 Or ds.Tables(0).Rows(0).Item(0) = 2) Then
                                    Informe = fCF.ConfigurarFactura(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                                    Informe.DataSource = Nothing
                                    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa, tID.EditValue), "ReporteFactura")

                                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                        Informe.xpLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                            Informe.xpLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    If Moneda = "C$" Then
                                        Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblPrecioConDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblSubTotalconDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        Informe.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Else
                                        Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblPrecioConDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblSubTotalconDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        Informe.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    End If

                                    If Informe.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                        Informe.Margins = Margenes
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        Reporte.ShowDialog()
                                    Else
                                        MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                                    End If
                                ElseIf ds.Tables(0).Rows(0).Item(1) = False And ds.Tables(0).Rows(0).Item(0) = 5 Then
                                    InformeP = fCF.ConfigurarFactura(InformeP, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                                    srEF = fCF.ConfigurarEF(srEF, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                                    srDF = fCF.ConfigurarDF(srDF, IdEmpresa, ds.Tables(0).Rows(0).Item(0))

                                    InformeP.DataSource = Nothing
                                    srEF.DataSource = Nothing
                                    srDF.DataSource = Nothing

                                    InformeP.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                                         tID.EditValue), "ReporteFactura")
                                    srEF.DataSource = objnFG.Consultas(String.Format("Select Distinct IdFactura,Fecha,Credito From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa,
                                                                                     tID.EditValue), "EF")
                                    srDF.DataSource = objnFG.Consultas(String.Format("Select Cantidad,Producto,[Precio con Descuento],[Sub Total con Descuento] From dbo.[fImprimirFacturas]({0},'{1}')",
                                                                                     IdEmpresa, tID.EditValue), "DF")
                                    InformeP.xrsrEF.ReportSource = srEF
                                    InformeP.xrsrDF.ReportSource = srDF

                                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                        InformeP.xpLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeP.xpLogo.Sizing = PictureSizeMode.Stretch
                                            InformeP.xpLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If
                                    If Moneda = "C$" Then
                                        InformeP.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        srDF.lblPrecioConDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        srDF.lblSubTotalconDescuento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeP.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Else
                                        InformeP.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        srDF.lblPrecioConDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        srDF.lblSubTotalconDescuento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeP.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    End If
                                    InformeP.lblValorFacturaCordobas.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    InformeP.lblValorFacturaDolares.TextFormatString = "{0:U$###,###,###,##0.00}"

                                    If InformeP.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = InformeP.PrintingSystem
                                        InformeP.Margins = Margenes
                                        InformeP.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        Reporte.ShowDialog()
                                    Else
                                        MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                                    End If
                                Else
                                    InformeV = fCF.ConfigurarFactura(InformeV, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                                    InformeV.DataSource = Nothing
                                    InformeV.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},'{1}')", IdEmpresa, tID.EditValue), "ReporteFactura")

                                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                        InformeV.xpLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeV.xpLogo.Sizing = PictureSizeMode.Stretch
                                            InformeV.xpLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    If Moneda = "C$" Then
                                        InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                        InformeV.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                    Else
                                        InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                        InformeV.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                    End If

                                    If InformeV.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                        InformeV.Margins = Margenes
                                        InformeV.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        Reporte.ShowDialog()
                                    Else
                                        MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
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
                    If MsgBox("¿Desea Eliminar la Factura actual o Modificarla en otro momento?, elija Si para eliminar y No para modificarla luego", vbYesNo, "Por favor elija la Acción") = vbYes Then
                        CancelarFactura()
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
                                objnFG.EjecutarComando(String.Format("Delete From faFacturasDetalle 
                                                                      Where IdFactura = '{0}' And IdCombo = '{1}' 
                                                                      And id_empresa = {2}; ",
                                                     Val(tID.EditValue), gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"), IdEmpresa))
                                If gvDetalleEntrada.GetFocusedRowCellValue("Combo Dinamico") Then
                                    objnFG.EjecutarComando(String.Format("Delete From ciCatalogoEPCombo 
                                                                          Where IdFactura = '{0}' And 
                                                                          IdEquipoProducto = '{1}' And id_empresa = {2}; ",
                                                     Val(tID.EditValue), gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"), IdEmpresa))
                                End If
                            End If
                            objnFG.EjecutarComando(String.Format("Declare @Servicio AS BIT; 
                                                                  Delete From faFacturasDetalle Where IdFactura = '{0}' And 
                                                                  IdEquipoProducto = '{1}' And Indice = {4} And id_empresa = {5};
                                                                  Select @Servicio = Servicio 
                                                                  From ciCatalogoEP Where id_empresa = {5} And IdEquipoProducto = '{1}';
                                                                  If @Servicio = 0 Begin 
                                                                  Update ciEquiposProductosxBodega
                                                                  Set   
                                                                    [Total Salidas] = [Total Salidas] - {2} 
                                                                  Where Id = '{1}' And IdBodega = {3} And 
                                                                  id_empresa = {5} End;",
                                                     tID.EditValue, gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto"), Val(gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")),
                                                     glueBodegaM.EditValue, gvDetalleEntrada.GetFocusedRowCellValue("Indice"), IdEmpresa))

                            objnFG.EjecutarComando(String.Format("UPDATE faFacturas
                                                                  SET
                                                                    [Sub Total] =		(SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1),
			                                                        Descuento =			(SELECT SUM(cfd.[Descuento Valor]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1),
			                                                        IVA =				(SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {1} AND cfd.Imprimible = 1) * 0.15,
			                                                        [Total Factura] =	(SELECT SUM(cfd.[Total Factura]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1),
			                                                        [Total Factura Pagada] = 
								                                                        CASE WHEN '{3}' = 'Crédito' 
									                                                        THEN
										                                                        0
									                                                        ELSE
										                                                        (SELECT SUM(cfd.[Total Factura]) 
										                                                        FROM faFacturasDetalle AS cfd 
										                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1)
								                                                        END,
			                                                        [Sub Total USD] =	(SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1)/{4},
			                                                        [Descuento USD] =	(SELECT SUM(cfd.[Descuento Valor]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1)/{4},
			                                                        [IVA USD] =			((SELECT SUM(cfd.Cantidad * cfd.[Precio Unitario]) - SUM(cfd.[Descuento Valor]) 
								                                                        FROM faFacturasDetalle AS cfd 
								                                                        WHERE cfd.IdFactura = '{0}' AND cfd.[Excento IVA] = 0 AND cfd.id_empresa = {1} AND cfd.Imprimible = 1) * 0.15)/{4},
			                                                        [Total Factura USD] = (SELECT SUM(cfd.[Total Factura]) 
			                                                                               FROM faFacturasDetalle AS cfd 
			                                                                               WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1)/{4},
			                                                        [Total Factura USD Pagada] = 
								                                                        CASE WHEN '{3}' = 'Crédito'
									                                                        THEN
										                                                        0
									                                                        ELSE
										                                                        ((SELECT SUM(cfd.[Total Factura]) 
										                                                        FROM faFacturasDetalle AS cfd 
										                                                        WHERE cfd.IdFactura = '{0}' AND cfd.id_empresa = {1} AND cfd.Imprimible = 1)/{4})
								                                                        END,
			                                                        Pagada = CASE WHEN '{3}' = 'Crédito' THEN 0 ELSE 1 END,
			                                                        [Fecha Pago] = CASE WHEN '{3}' = 'Crédito' THEN NULL ELSE CONVERT(DATETIME2,'{5}') END
                                                                 WHERE IdFactura = '{0}' And id_empresa = {1}",
                                                                 tID.EditValue,
                                                                 IdEmpresa,
                                                                 gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto"),
                                                                 IIf(rgOpc.SelectedIndex = 0, "Contado", "Crédito"),
                                                                 Val(teTC.EditValue),
                                                                 String.Format(deFecha.EditValue, "yyyy/MM/dd")))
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

                        If glueClientes.EditValue Is Nothing Then
                            Exit Sub
                        Else
                            If glueClientes.EditValue <= 0 Then
                                Exit Sub
                            Else
                                CargarCatalogo()
                            End If
                        End If
                        MsgBox("Actualización Realizada Correctamente", vbOKOnly, "Felicidades")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function PuedeFacturar() As Boolean
        Dim ds As New DataSet
        Dim dt As New DataSet
        Dim da As New DataSet

        Dim dAntiguedadSaldos As Double = 0.0000
        Dim dTotalCotizacion As Double = 0.0000

        Try
            da = objnFG.Consultas(String.Format("
                IF EXISTS(SELECT ff.IdFactura
                            FROM faFacturas AS ff WHERE ff.id_empresa = {0} AND ff.IdFactura = '{1}')
                BEGIN
	                SELECT	COALESCE(SUM(ffd.[Total Factura]),0)
	                FROM faFacturasDetalle AS ffd
	                WHERE ffd.id_empresa = {0} AND ffd.IdFactura = '{1}'
                END
                ELSE
                BEGIN
	                SELECT 0
                END
            ", IdEmpresa, tID.EditValue), "ValidaDetalle")
            dTotalCotizacion = da.Tables(0).Rows(0).Item(0)

            ds = objnFG.Consultas(String.Format("
                        Select  Coalesce(flc.IdLimiteCredito,0),
                                Coalesce(flc.[Monto Limite C$],0)
                        From faClientes As fc
                        Left Outer Join faLimitedeCredito As flc On
                            flc.id_empresa = fc.id_empresa And
                            flc.IdLimiteCredito = fc.IdLimiteCredito
                        Where fc.id_empresa = {0} And
                        fc.IdCliente = {1};
                    ",
            IdEmpresa, Val(glueClientes.EditValue)), "Valida")

            If ds.Tables(0).Rows(0).Item(0) > 0 And rgOpc.SelectedIndex = 1 Then
                dt = objnFG.Consultas(String.Format("
                            SELECT	COALESCE(fascm.Saldo,0)
                            FROM dbo.fAntiguedadSaldosClientesMN({0},'{1}') AS fascm
                            WHERE fascm.IdCliente = {2}
                        ", IdEmpresa,
                               Format(deFecha.EditValue, "yyyy/MM/dd"),
                               Val(glueClientes.EditValue)), "Valida")

                If dt.Tables(0).Rows.Count > 0 Then
                    dAntiguedadSaldos = dt.Tables(0).Rows(0).Item(0)
                Else
                    dAntiguedadSaldos = 0
                End If

                dTotalCotizacion = dTotalCotizacion + (gvDetalleEntrada.GetFocusedRowCellValue("Cantidad") * gvDetalleEntrada.GetFocusedRowCellValue("Precio Unitario"))

                If (dAntiguedadSaldos + dTotalCotizacion) > ds.Tables(0).Rows(0).Item(1) Then
                    MsgBox("No se puede generar factura para este cliente ya que el límite de crédito fue superado, por favor verifique", vbOKOnly, "Advertencia")
                    Return False
                Else
                    Return True
                End If
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function Validar() As Boolean
        Dim ds1 As New DataSet
        Dim ds2 As New DataSet

        Validar = True

        ds1 = objnFG.Consultas(String.Format("Select COALESCE([Items x Factura],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = {1}", IdEmpresa, glueVendedor.GetSelectedDataRow("IdPuntoVenta")), "IxF")
        ds2 = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From faFacturasDetalle Where id_empresa = {0} And IdFactura = '{1}'", IdEmpresa, tID.Text), "DxF")

        If glueBodegaM.EditValue = -1 Then
            MsgBox("Debe seleccionar la bodega a la cual pertenece la Factura del o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBodegaM.Select()
        ElseIf glueClientes.EditValue = -1 Then
            MsgBox("Es necesario Especificar el Cliente de la Factura que recibe el o los Artículos", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueClientes.Select()
        ElseIf glueVendedor.EditValue = -1 Then
            MsgBox("Es necesario Especificar el Vendedor que realizó la Factura", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueVendedor.Select()
        ElseIf MesCerrado(Year(Format(deFecha.EditValue, "yyyy/MM/dd")), Month(Format(deFecha.EditValue, "yyyy/MM/dd"))) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
        ElseIf (teFactura.Text = vbNullString Or teFactura.Text = "") And glueVendedor.GetSelectedDataRow("IdPuntoVenta") = 0 Then
            Validar = False
            MsgBox("Debe ingresar el Número de Factura para poder continuar", vbOKOnly, "Advertencia")
            teFactura.Select()
        ElseIf IdBodegaRegalia = 0 Then
            Validar = False
            MsgBox("No existe la Bodega de Regalía configurada, por favor verifique", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf ds1.Tables(0).Rows(0).Item(0) <= 0 Then
            MsgBox("No se ha definido la Cantidad de productos a permitir por factura, por favor vaya al catálogo de Puntos de Venta y agréguelo para continuar", vbOKOnly, "Advertencia")
            glueVendedor.Select()
            Validar = False
        ElseIf tID.Text <> vbNullString And tID.Text <> "..." And ds1.Tables(0).Rows(0).Item(0) < ds2.Tables(0).Rows(0).Item(0) Then
            MsgBox("La Cantidad de Items a Facturar permitidos ha sido excedido, por favor verifique, gracias", vbOKOnly, "Advertencia")
            glueVendedor.Select()
            Validar = False
        ElseIf ceExportacion.Checked = False And ceGravado.Checked = False And ceExcento.Checked = False And ceExonerado.Checked = False Then
            Validar = False
            MsgBox("Debe Clasificar la Factura y marcar al menos una opción (Exportación, Gravado, Excento o Exonerado) para poder continuar", vbOKOnly, "Advertencia")
            ceGravado.Select()
        ElseIf PuedeFacturar() = False Then
            Validar = False
            glueClientes.Select()
        ElseIf glueDescuentoGlobal.EditValue < 0 And AplicaDescuento Then
            Validar = False
            MsgBox("Debe seleccionar un porcentaje de descuento, en caso de no aplicar se selecciona el porcentaje 0", vbOKOnly, "Advertencia")
            glueDescuentoGlobal.Select()
        ElseIf seDiasCredito.EditValue = 0 And rgOpc.EditValue = "Crédito" Then
            Validar = False
            MsgBox("Esta factura es de crédito, pero los días son iguales a cero, por favor vaya al catálogo de clientes y asigne los días para poder continuar", vbOKOnly, "Advertencia")
            rgOpc.Select()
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

    Private Sub CancelarFactura()
        Try
            objnFG.EjecutarComando(String.Format("  Declare @Error          NVARCHAR(4000),
                                                            @Longitud       INT,
                                                            @IdPuntoVenta   INT,
                                                            @Consecutivo    INT,
                                                            @SerieFactura   VARCHAR(5),
                                                            @Separador      VARCHAR(1),
                                                            @NoFactura      VARCHAR(50),
                                                            @IdFactura      VARCHAR(50) = '{0}';
                                                    
                                                    BEGIN TRAN
                                                    BEGIN TRY
                                                        IF @IdFactura <> '0'
                                                        BEGIN
                                                            SELECT @IdPuntoVenta = COALESCE(fv.IdPuntoVenta,0)
	                                                        FROM faVendedores AS fv WHERE fv.id_empresa = {1}
	                                                        AND fv.IdVendedor = {2};

                                                            SELECT	@SerieFactura = fpv.[Serie Factura],
						                                            @Separador =  LTRIM(RTRIM(fpv.Separador)),
						                                            @Longitud = fpv.[Longitud Numeracion]
				                                            FROM faPuntoVenta AS fpv
				                                            WHERE fpv.id_empresa = {1} AND fpv.IdPuntoVenta = @IdPuntoVenta

                                                            If @Longitud > 0 And @IdFactura <> ''
                                                            BEGIN
                                                                SET @Consecutivo = CONVERT(INT,RIGHT('{3}',@Longitud)) - 1
                                                                SET @NoFactura =    LTRIM(@SerieFactura + @Separador + 
						                                                            REPLICATE('0', @Longitud - LEN(CONVERT(VARCHAR,@Consecutivo))) + 
						                                                            CONVERT(VARCHAR,@Consecutivo))

                                                                UPDATE faPuntoVenta
			                                                    SET
				                                                    [Ultima Factura] = @NoFactura
			                                                    WHERE id_empresa = {1} AND IdPuntoVenta = @IdPuntoVenta
                                                            END
                                                        END                                                        

                                                        Delete From faFacturasDetalle Where IdFactura = '{0}' And id_empresa = {1};
                                                        Delete From faFacturas Where IdFactura = '{0}' And id_empresa = {1};
                                                        Delete From ciCatalogoEPCombo Where IdFactura = '{0}' And id_empresa = {1};
                                                        Update faCotizacion
                                                        Set
                                                            IdFactura = ''
                                                        Where id_empresa = {1} And IdFactura = '{0}';

                                                        COMMIT TRAN
                                                    END TRY
                                                    BEGIN CATCH
                                                        SET @Error = ERROR_MESSAGE()
                                                        RAISERROR(@Error,16,1)
                                                        ROLLBACK TRAN
                                                    END CATCH",
                                                 tID.EditValue,
                                                    IdEmpresa,
                                                    glueVendedor.EditValue,
                                                    teFactura.EditValue))
            MsgBox(String.Format("La Factura: '{0}', ha sido eliminada por haber cancelado la operación", tID.EditValue, vbOKOnly, "Advertencia"))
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

    Private Sub imprimir(idFactura As String)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim reporteConfigurado As New xfConfiguraReporteCk
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select idReporte From bcReporte Where id_empresa = {0} and archivo = 'xrFacturaDetalle' ", IdEmpresa), "Logo")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                MsgBox("La empresa no tiene un registro de factura asignado")
            Else
                Dim idReporte
                idReporte = ds.Tables(0).Rows(0).Item(0)

                Dim informe As New xrFacturaDetalle()

                informe = reporteConfigurado.configuraReporte(informe, IdEmpresa, idReporte)
                informe.DataSource = Nothing
                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                    informe.unitPrice.TextFormatString = "{0:C$0.00}"
                    informe.lineTotal.TextFormatString = "{0:C$0.00}"
                    informe.total.TextFormatString = "{0:C$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario] + coalesce(q1.[IVA], 0) as precioUnitario,
	                        q1.[Total Factura] as totalProducto,
	                        SUM(q1.[Total Factura]) total
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario],
                            q1.[IVA],
	                        q1.[Total Factura],
	                        fac.NoFactura", idFactura, IdEmpresa), "fac")
                Else
                    informe.unitPrice.TextFormatString = "{0:$0.00}"
                    informe.lineTotal.TextFormatString = "{0:$0.00}"
                    informe.total.TextFormatString = "{0:$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD] + coalesce(q1.[IVA USD], 0) as precioUnitario,
	                        q1.[Total Factura USD] as totalProducto,
	                        SUM(q1.[Total Factura USD]) total,
                            Coalesce(Q1.IdCentroCosto,0) IdCentroCosto
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD],
                            q1.[IVA USD],
	                        q1.[Total Factura USD],
	                        fac.NoFactura,
                            Q1.IdCentroCosto", idFactura, IdEmpresa), "fac")
                End If
                If informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    'Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = informe.PrintingSystem
                    informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
                Else
                    DialogodeEspera.Close()
                    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                End If
            End If
            DialogodeEspera.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        Try
            Dim ds As New DataSet
            Dim dt As New DataSet
            Dim dv As New DataSet

            If rgOpc.SelectedIndex >= 0 Then
                dv = objnFG.Consultas(String.Format("
                    If Not Exists(
                        Select Coalesce([Aplica Descuento],'0')
                        From faTipoFactura
                        Where id_empresa = {0} And IdTipoFactura = '{1}'
                    )
                    Begin
                        Select 0
                    End
                    Else
                    Begin
                        Select Coalesce([Aplica Descuento],'0')
                        From faTipoFactura
                        Where id_empresa = {0} And IdTipoFactura = '{1}';
                    End

                    SELECT	COALESCE(MIN(fd.IdDescuento),-1)
                    FROM faDescuentos AS fd
                    WHERE fd.id_empresa = {0} AND fd.Activo = 1
                ", IdEmpresa, rgOpc.EditValue), "Validación")
                AplicaDescuento = dv.Tables(0).Rows(0).Item(0)
            End If

            If rgOpc.EditValue = "Contado" Then
                seDiasCredito.Enabled = False
                seDiasCredito.EditValue = 0
                If AplicaDescuento Then
                    glueDescuentoGlobal.Properties.ReadOnly = False
                    glueDescuentoGlobal.Enabled = True
                    If glueDescuentoGlobal.Properties.View.DataRowCount > 0 Then
                        glueDescuentoGlobal.EditValue = dv.Tables(1).Rows(0).Item(0)
                    End If
                Else
                    glueDescuentoGlobal.Properties.ReadOnly = True
                    glueDescuentoGlobal.Enabled = False
                    glueDescuentoGlobal.EditValue = -1
                End If
            ElseIf rgOpc.EditValue = "Crédito" Then
                If DobleClick Then
                    dt = objnFG.Consultas(String.Format("Select COALESCE(SUM([Descuento]),0) 
                                                         From faFacturas 
                                                         Where id_empresa = {0} And IdFactura = '{1}';", IdEmpresa, tID.EditValue), "FC")
                    If dt.Tables(0).Rows.Count > 0 Then
                        If dt.Tables(0).Rows(0).Item(0) > 0 And AplicaDescuento = False Then
                            MsgBox("El tipo de factura no permite descuentos y ya tiene un monto aplicado, por favor elimine los descuentos y vuelva a intentarlo", vbOKOnly, "Advertencia")
                            If rgOpc.SelectedIndex = 0 Then
                                rgOpc.SelectedIndex = 1
                            Else
                                rgOpc.SelectedIndex = 0
                            End If
                            Exit Sub
                        End If
                    End If
                End If
                seDiasCredito.Enabled = True
                'glueDescuentoGlobal.EditValue = -1
                'glueDescuentoGlobal.Properties.ReadOnly = True
                'glueDescuentoGlobal.Enabled = False
                If AplicaDescuento Then
                    glueDescuentoGlobal.Properties.ReadOnly = False
                    glueDescuentoGlobal.Enabled = True
                    If glueDescuentoGlobal.Properties.View.DataRowCount > 0 Then
                        glueDescuentoGlobal.EditValue = dv.Tables(1).Rows(0).Item(0)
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
                            seDiasCredito.EditValue = ds.Tables(0).Rows(0).Item(0)
                        Else
                            seDiasCredito.EditValue = 0
                        End If
                    End If
                Else
                    If seDiasCredito.EditValue = 0 Then
                        ds = objnFG.Consultas(String.Format("Select COALESCE([Dias Credito],0) From faClientes Where id_empresa = {0} And IdCliente = {1}", IdEmpresa, glueClientes.EditValue), "DC")
                        If ds.Tables(0) Is Nothing Then
                            seDiasCredito.EditValue = 0
                        Else
                            If ds.Tables(0).Rows.Count > 0 Then
                                seDiasCredito.EditValue = ds.Tables(0).Rows(0).Item(0)
                            Else
                                seDiasCredito.EditValue = 30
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
            Dim dn As New DataSet

            If ModifcarPV Then
                If Moneda = "C$" Then
                    gvDetalleEntrada.Columns("Precio Unitario").OptionsColumn.AllowEdit = True
                Else
                    gvDetalleEntrada.Columns("Precio Unitario USD").OptionsColumn.AllowEdit = True
                End If
            Else
                If Moneda = "C$" Then
                    gvDetalleEntrada.Columns("Precio Unitario").OptionsColumn.AllowEdit = False
                Else
                    gvDetalleEntrada.Columns("Precio Unitario USD").OptionsColumn.AllowEdit = False
                End If
            End If

            If e.Column.FieldName.ToString = "IdEquipoProducto" Then

                If FilaProductosServicios.Item("Servicio") Then
                    gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = True
                ElseIf FilaProductosServicios.Item("Servicio") = False Then
                    gvDetalleEntrada.Columns("Nombre Producto").OptionsColumn.AllowEdit = False
                End If

                If UtilizaCC Then
                    ds = objnFG.Consultas(String.Format("Select Coalesce(IdCentroCosto,0)
                                                     From ciCatalogoEP Where IdEquipoProducto = '{0}' And id_empresa = {1} And Nivel = 1;",
                                                    Microsoft.VisualBasic.Left(FilaProductosServicios.Item("IdEquipoProducto"), 2),
                                                    IdEmpresa), "Consulta")
                    gvDetalleEntrada.SetFocusedRowCellValue("IdCentroCosto", ds.Tables(0).Rows(0).Item(0))
                End If

                gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", FilaProductosServicios.Item("Unidad Medida"))
                gvDetalleEntrada.SetFocusedRowCellValue("Nombre Producto", FilaProductosServicios.Item("Descripcion"))

                dn = objnFG.Consultas(String.Format("
                        Select  fcps.[Precio Final],
                                fcps.[Precio Dolarizado]
                        From faClientesProductosServicios AS fcps
                        Where fcps.id_empresa = {0} And fcps.IdCliente = {1}
                        And fcps.IdEquipoProducto = '{2}' And fcps.Activo = 1
                    ", IdEmpresa,
                       glueClientes.EditValue,
                       FilaProductosServicios.Item("IdEquipoProducto")), "BPC")

                If Moneda = "C$" Then
                    If dn.Tables(0).Rows.Count > 0 Then
                        gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario", IIf(dn.Tables(0).Rows(0).Item(1), dn.Tables(0).Rows(0).Item(0) * Val(teTC.EditValue), dn.Tables(0).Rows(0).Item(0)))
                    Else
                        gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario", IIf(FilaProductosServicios.Item("Precio Dolarizado"), FilaProductosServicios.Item("Precio Venta") * Val(teTC.EditValue), FilaProductosServicios.Item("Precio Venta")))
                    End If
                Else
                    If dn.Tables(0).Rows.Count > 0 Then
                        gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario USD", IIf(dn.Tables(0).Rows(0).Item(1), dn.Tables(0).Rows(0).Item(0), Math.Round((dn.Tables(0).Rows(0).Item(0) / Val(teTC.EditValue)), 2)))
                    Else
                        gvDetalleEntrada.SetFocusedRowCellValue("Precio Unitario USD", IIf(FilaProductosServicios.Item("Precio Dolarizado"), FilaProductosServicios.Item("Precio Venta"), Math.Round((FilaProductosServicios.Item("Precio Venta") / Val(teTC.EditValue)), 2)))
                    End If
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

                'dc = objnFG.Consultas(String.Format("Select Porcentaje From faDescuentos Where id_empresa = {1} And IdDescuento = {0}",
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

                'If rgOpc.SelectedIndex = 0 And glueDescuentoGlobal.EditValue >= 0 Then
                gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", Val(teDescPorcentaje.EditValue))
                'Else
                '    gvDetalleEntrada.SetFocusedRowCellValue("Descuento %", 0)
                'End If

                gvDetalleEntrada.SetFocusedRowCellValue("Combo", FilaProductosServicios.Item("Combo"))
                gvDetalleEntrada.SetFocusedRowCellValue("Combo Dinamico", FilaProductosServicios.Item("Combo Dinamico"))

                If ModificaDescuento Then
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = True
                Else
                    gvDetalleEntrada.Columns("Descuento %").OptionsColumn.AllowEdit = False
                End If

                If Moneda = "C$" Then
                    gvDetalleEntrada.Columns("Descuento Valor").OptionsColumn.AllowEdit = False
                Else
                    gvDetalleEntrada.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Indice"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Precio Unitario"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Factura"), 0)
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
                objeFac.IdFactura = tID.Text
                objeFac.NoFactura = teFactura.EditValue
                objeFac.IdVendedor = glueVendedor.EditValue
                objeFac.Descripcion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")), BuscarNombreProducto(gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")) 'String.Empty 'tDescripcion.Text
                objeFac.Fecha = sFecha
                objeFac.Credito = IIf(rgOpc.SelectedIndex = 0, False, True)
                objeFac.DiasCredito = seDiasCredito.EditValue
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

                'If rgOpc.SelectedIndex = 1 Then
                '    objeFac.DescuentoGlobal = 0.00
                'Else
                '    objeFac.DescuentoGlobal = IIf(glueDescuentoGlobal.EditValue <= 0, 0.00, glueDescuentoGlobal.GetSelectedDataRow("Porcentaje"))
                'End If
                If AplicaDescuento Then
                    objeFac.IdDescuento = IIf(glueDescuentoGlobal.EditValue <= 0, 0, glueDescuentoGlobal.EditValue)
                    objeFac.DescuentoGlobal = IIf(glueDescuentoGlobal.EditValue <= 0, 0.00, glueDescuentoGlobal.GetSelectedDataRow("Porcentaje"))
                Else
                    objeFac.DescuentoGlobal = 0.00
                    objeFac.IdDescuento = 0
                End If

                objeFacD.IdEquipoProducto = gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")

                Dim strSubCadena() As String = Split(IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")), BuscarNombreProducto(gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto")), "\")

                'Split(gvDetalleEntrada.GetFocusedRowCellValue("Nombre Producto"), "\")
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
                objeFacD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")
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

                objeFac.Aplicada = False
                objeFac.Anulada = False
                objeFac.AnuladaPor = ""
                objeFac.Uc = Usuario

                If Moneda = "C$" Then
                    objnFac.spFacturas(objeFac, objeFacD)
                Else
                    objnFac.spFacturasD(objeFac, objeFacD)
                End If
                tID.Text = objeFac.IdFactura
                teFactura.Text = objeFac.NoFactura

                If objeFacD.ComboDinamico Then

                    fComboDinamico.tID.Text = objeFacD.IdEquipoProducto
                    fComboDinamico.tNombreCombo.Text = objeFacD.NombreProducto
                    fComboDinamico.tBodega.Text = objeFac.IdBodega
                    fComboDinamico.tNombreBodega.Text = glueBodegaM.Properties.DisplayMember
                    fComboDinamico.PrecioDolarizado = ds.Tables(0).Rows(0).Item(0)
                    fComboDinamico.teIdFactura.Text = objeFac.IdFactura
                    fComboDinamico.ShowDialog()

                    objnFG.EjecutarComando(String.Format("Execute spfaFacturasComboDinamico {0},'{1}','{2}',{3},'{4}','{5}',{6},'{7}',{8},'{9}',{10},'{11}','{12}','{13}',{14}",
                                                                                        IdEmpresa,
                                                                                        objeFac.IdFactura,
                                                                                        sFecha,
                                                                                        objeFac.IdBodega,
                                                                                        objeFacD.IdEquipoProducto,
                                                                                        objeFacD.NombreProducto,
                                                                                        objeFacD.Indice,
                                                                                        objeFacD.UnidadMedida,
                                                                                        objeFacD.Cantidad,
                                                                                        objeFacD.Excento,
                                                                                        objeFac.TipoCambio,
                                                                                        objeFac.Moneda,
                                                                                        objeFacD.Regalia,
                                                                                        Usuario,
                                                                                        objeFacD.IdCentroCosto))
                End If

                CargarDetalle(tID.Text)
                'Inicializarritglu()
                'CargarAuxiliares()
                'CargarCatalogo()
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
            Dim dsp As New DataSet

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
            Dim cIndice As GridColumn = Vista.Columns("Indice")

            Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
            Dim vId As String = CType(Vista.GetRowCellValue(e.RowHandle, cId), String)
            Dim vIndice As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIndice), Integer)

            dt = objnFG.Consultas(String.Format("Select Coalesce([Utiliza Centro Costo],0) From mseEmpresas Where id_empresa = {0}", IdEmpresa), "ValidaCCE")

            ds = objnFG.Consultas(String.Format("Select Servicio,Combo,[Combo Dinamico] From ciCatalogoEP Where id_empresa = {0} And IdEquipoProducto = '{1}'", IdEmpresa, gvDetalleEntrada.GetFocusedRowCellValue("IdEquipoProducto")), "Servicio")
            Combo = ds.Tables(0).Rows(0).Item(1)
            ComboDinamico = ds.Tables(0).Rows(0).Item(2)

            dsp = objnFG.Consultas(String.Format("
                IF EXISTS(
	                SELECT	ffd.IdEquipoProducto
	                FROM faFacturasDetalle AS ffd
	                WHERE ffd.id_empresa = {0} AND 
	                ffd.IdFactura = '{1}' AND 
	                ffd.IdEquipoProducto = '{2}' AND 
	                ffd.IdEquipoProducto IN (
		                SELECT	cce.IdEquipoProducto
		                FROM ciCatalogoEP AS cce
		                WHERE cce.id_empresa = ffd.id_empresa AND 
		                cce.Servicio = 0	
	                )
                )
                BEGIN
	                SELECT 1
                END
                ELSE
                BEGIN
	                SELECT 0
                END
            ", IdEmpresa, tID.EditValue, vId), "PR")

            If ds.Tables(0).Rows(0).Item(0) Then
                dss = objnFG.Consultas(String.Format("Select Servicio From ciCatalogoEP Where id_empresa = {0} And IdEquipoProducto = '{1}'", IdEmpresa, vId), "Servicio")
                Servicio = dss.Tables(0).Rows(0).Item(0)
            Else
                ExistenciasSA = 0 'dsa.Tables(0).Rows(0).Item(0)

                dsa = objnFG.Consultas(String.Format("
                                                    DECLARE @VentasAF       NUMERIC(18,4),
                                                            @FechaMaxima    DATE,
                                                            @ExistenciaAF   NUMERIC(18,4),
                                                            @CantidadReq    NUMERIC(18,4) = {4};

                                                    SELECT @VentasAF = COALESCE(SUM(ffd.Cantidad),0)
		                                            FROM faFacturas AS ff
		                                            INNER JOIN faFacturasDetalle AS ffd ON ffd.id_empresa = ff.id_empresa AND ffd.IdFactura = ff.IdFactura
		                                            WHERE ffd.id_empresa = {0} AND ffd.IdEquipoProducto = '{1}' AND ff.Aplicada = 1 And ff.Anulada = 0 
                                                    AND ff.Fecha > CONVERT(DATE,'{2}') And ff.IdBodega = {3};

                                                    IF @VentasAF > 0
                                                    BEGIN
                                                        SELECT @FechaMaxima = COALESCE(MAX(ff.Fecha),NULL)
		                                                FROM faFacturas AS ff
		                                                INNER JOIN faFacturasDetalle AS ffd ON ffd.id_empresa = ff.id_empresa AND ffd.IdFactura = ff.IdFactura
		                                                WHERE ffd.id_empresa = {0} AND ffd.IdEquipoProducto = '{1}' AND ff.Aplicada = 1 And ff.Anulada = 0 
                                                        AND ff.Fecha > CONVERT(DATE,'{2}') And ff.IdBodega = {3};

                                                        SELECT  @ExistenciaAF = Existencia
                                                        FROM dbo.fExistenciaInventarioAFecha({0},@FechaMaxima,{3},'{1}','','');

                                                        IF @ExistenciaAF >= @CantidadReq
                                                        BEGIN
                                                            SELECT 0
                                                        END
                                                        ELSE
                                                        BEGIN
                                                            SELECT 1
                                                        END
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        SELECT 0
                                                    END",
                                                    IdEmpresa, vId, Fecha, glueBodegaM.EditValue, gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")), "ESA")
                ExistenciasAFuturo = dsa.Tables(0).Rows(0).Item(0)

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

            If dsp.Tables(0).Rows(0).Item(0) = 1 And Servicio = False And vIndice = 0 Then
                e.Valid = False
                Vista.SetColumnError(cId, "El producto seleccionado ya existe en la factura, por favor si desea aumentar o disminuir la cantidad facturada actualicelo para poder continuar")
            ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
                'ElseIf (Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) + ExistenciasSA + ExistenciasAFuturo) > Existencias And Servicio = False And Combo = False And ComboDinamico = False Then
            ElseIf ExistenciasSA > 0 And Servicio = False And Combo = False And ComboDinamico = False Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "Existen facturas para este producto que no están aplicadas, por favor verifique apliquelas para poder validar correctamente la existencia y luego lo vuelve a intentar")
            ElseIf (Val(Vista.GetRowCellValue(e.RowHandle, cCantidad))) > Existencias And Servicio = False And Combo = False And ComboDinamico = False Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "La Cantidad solicitada es mayor que la Cantidad de existencia disponible, por favor verifique")
            ElseIf (Val(Vista.GetRowCellValue(e.RowHandle, cCantidad))) <= Existencias And ExistenciasAFuturo = 1 And Servicio = False And Combo = False And ComboDinamico = False Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "Existen facturas a futuro que no cubren la existencia para esta transacción, por favor consulte las existencias a esa fecha para poder continuar")
            ElseIf dt.Tables(0).Rows(0).Item(0) And Val(Vista.GetRowCellValue(e.RowHandle, cIdCC)) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Esta empresa requiere seleccionar el Centro de Costo para continuar, por favor verifique")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueVendedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueVendedor.EditValueChanged
        Try
            Dim dt As New DataSet

            If glueVendedor.EditValue <> -1 Then
                If IsDBNull(glueVendedor.GetSelectedDataRow("IdPuntoVenta")) Then
                    MsgBox("Debe de Asociar al Vendedor a un Punto de Venta para poder Continuar", vbOKOnly, "Advertencia")
                    glueVendedor.EditValue = -1
                    Exit Sub
                End If

                glueBodegaM.EditValue = glueVendedor.GetSelectedDataRow("IdBodega")

                If glueVendedor.GetSelectedDataRow("IdPuntoVenta") <> 0 And tID.EditValue = "0" Then
                    teFactura.Text = vbNullString
                    dt = objnFG.Consultas(String.Format("Select COALESCE([Longitud Numeracion],0)
                                                        From faPuntoVenta 
                                                        Where id_empresa = {0};", IdEmpresa), "BP")
                    If dt.Tables(0).Rows(0).Item(0) = 0 Then
                        teFactura.Properties.ReadOnly = False
                        teFactura.Enabled = True
                    Else
                        teFactura.EditValue = vbNullString
                        teFactura.Properties.ReadOnly = True
                    End If
                ElseIf glueVendedor.GetSelectedDataRow("IdPuntoVenta") <> 0 And tID.EditValue <> "0" Then
                    teFactura.Properties.ReadOnly = True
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
            If glueClientes.EditValue <= 0 Then
                'MsgBox("Debe seleccionar un Cliente para cargar los Productos, Servicios y poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                CargarCatalogo()
                If DobleClick = False Then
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

    Private Sub LayoutControlItem13_DoubleClick(sender As Object, e As EventArgs) Handles LayoutControlItem13.DoubleClick
        Dim frmClientes As New xffaClientes
        frmClientes.StartPosition = FormStartPosition.CenterScreen
        frmClientes.ShowDialog()
        CargarAuxiliares()
    End Sub

    Private Sub glueDescuentoGlobal_Popup(sender As Object, e As EventArgs) Handles glueDescuentoGlobal.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDescuentoGlobal_EditValueChanged(sender As Object, e As EventArgs) Handles glueDescuentoGlobal.EditValueChanged
        'If DobleClick Then
        '    Exit Sub
        'End If
        If glueDescuentoGlobal.EditValue Is Nothing Then
            teDescPorcentaje.EditValue = 0.00
            Exit Sub
        ElseIf glueDescuentoGlobal.EditValue <= 0 Then
            teDescPorcentaje.EditValue = 0.00
        Else
            teDescPorcentaje.EditValue = glueDescuentoGlobal.GetSelectedDataRow("Porcentaje") * 100
        End If
    End Sub

    Private Sub glueDesc_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class