Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid

Public Class xfLiquidaciondePolizas
    Dim objnFG As New nFuncionesGenerales
    Dim objeMlqPoliza As New eciMLiquidacionPoliza
    Dim objnMlqPoliza As New nciMLiquidacionPoliza
    Dim objeDGastosPoliza As New eDetalleGastosPoliza
    Dim objnDGastosPoliza As New nDetalleGastosPoliza
    Dim Opcion As String
    Dim Crear As Boolean = False
    Dim TC As Double

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    ' ////////////////////////////   POLIZA MODIFICADA 01 DE DICIEMBRE DEL 2022 /////////////////////////////////////////////////////////////////////////

#Region "Consulta"


    ' ////////////////////////////   POLIZA MODIFICADA 29 DE NOVIEMBRE DEL 2022 /////////////////////////////////////////////////////////////////////////

    Private Sub ResultadoConsulta()
        Dim dsm As New DataSet

        Try

            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format(" 
                SET DateFormat DMY; 
                SELECT  DISTINCT 
                        MLP.NumeroPoliza,
                        MLP.id_empresa,
                        MLP.FechaIngreso,                                                                                                
                        MLP.FechaEmision,
                        CONVERT(BIT,Coalesce(MLP.Aplicada,0)) As Aplicada,
                        CONVERT(BIT,Coalesce(MLP.Contabilizada,0)) As Contabilizada,
                        SUM(MLP.[Costo FOB]) AS [Costo FOB U$],
                        SUM(MLP.CIF) AS CIF,
                        SUM(MLP.[Costo Total U$]) AS [Costo Total U$],
                        SUM(MLP.Seguros) AS Seguros,
                        SUM(MLP.Fletes) AS Fletes,
                        (
                            SELECT TOP (1) uc
                            FROM ciMLiquidacionPoliza
                            WHERE id_empresa = MLP.id_empresa AND
                            NumeroPoliza = MLP.NumeroPoliza
                        ) AS uc,
                        (
                            SELECT TOP (1) um
                            FROM ciMLiquidacionPoliza
                            WHERE id_empresa = MLP.id_empresa AND
                            NumeroPoliza = MLP.NumeroPoliza
                            ORDER BY fc ASC
                        ) AS um,
                        (
                            SELECT TOP (1) fc
                            FROM ciMLiquidacionPoliza
                            WHERE id_empresa = MLP.id_empresa AND
                            NumeroPoliza = MLP.NumeroPoliza
                        ) AS fc,
                        (
                            SELECT TOP (1) fm
                            FROM ciMLiquidacionPoliza
                            WHERE id_empresa = MLP.id_empresa AND
                            NumeroPoliza = MLP.NumeroPoliza
                            ORDER BY fm ASC
                        ) AS fm
                FROM ciMLiquidacionPoliza AS MLP 
                INNER JOIN [dbo].[ciCatalogoEP] AS P ON 
                    P.id_empresa = MLP.id_empresa AND 
                    P.IdEquipoProducto = MLP.IdProducto
                INNER JOIN ciBodegas AS BOD ON 
                    BOD.id_empresa = MLP.id_empresa AND 
                    BOD.IdBodega = MLP.IdBodega                                      
                WHERE MLP.id_empresa = {0} And MLP.FechaIngreso >= '{1}' And MLP.FechaIngreso <= '{2}' 
                GROUP BY 
	                MLP.id_empresa,
                    MLP.FechaIngreso,
                    MLP.NumeroPoliza,
	                MLP.FechaEmision,
                    MLP.Aplicada,
                    --MLP.REFFACTURA,
                    MLP.Contabilizada;",
              IdEmpresa, Fi, Ff), "EncabezadoPoliza")
            If dsm.Tables("EncabezadoPoliza").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT MLP.NumeroPoliza,
                                                                   MLP.id_empresa,
                                                                   MLP.IdDMPoliza, 
                                                                   MLP.FechaIngreso, 
                                                                   MLP.IdCompra,
                                                                   MLP.FechaEmision,
                                                                   MLP.REFFACTURA,
                                                                   PROV.[Razon Social] AS Proveedor,
                                                                   MLP.Cantidad,
                                                                   P.[Codigo Alterno],
                                                                   P.Descripcion as Producto,
                                                                   BOD.Descripcion As Bodega,
                                                                   MLP.[Costo Unitario],
                                                                   MLP.[Costo FOB],
                                                                   ROUND( MLP.CIF,2) As CIF,
                                                                   MLP.[Total FOB U$] AS [Total FOB U$],
                                                                   MLP.[Costo Total U$],
                                                                   MLP.Fletes,
                                                                   MLP.Seguros,
                                                                   MLP.TC,
                                                                   MLP.Aplicada,
                                                                   MLP.Contabilizada
                                                            FROM ciMLiquidacionPoliza AS MLP         
                                                            INNER JOIN ciProveedoresClasificacion  AS cipc 
                                                            ON cipc.id_empresa = MLP.id_empresa 
                                                            AND cipc.TipoProveedor = MLP.IdProveedor 
                                                            INNER JOIN ciProveedores AS PROV 
                                                            ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor
                                                            INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                                            ON P.id_empresa = MLP.id_empresa AND p.IdEquipoProducto = MLP.IdProducto 
                                                            INNER JOIN ciBodegas AS BOD 
                                                            ON BOD.id_empresa = MLP.id_empresa AND BOD.IdBodega = MLP.IdBodega
                                                            WHERE MLP.id_empresa = {0}", IdEmpresa), "PolizaDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("EncabezadoPoliza").Columns("NumeroPoliza"), dsm.Tables("PolizaDetalle").Columns("NumeroPoliza"), False)

                riteCostoFob.Mask.MaskType = Mask.MaskType.Numeric
                riteCostoFob.Mask.EditMask = "n2"
                riteCostoFob.DisplayFormat.FormatType = FormatType.Numeric
                riteCostoFob.DisplayFormat.FormatString = "n2"
                riteCostoFob.Mask.UseMaskAsDisplayFormat = True

                riteCif.Mask.MaskType = Mask.MaskType.Numeric
                riteCif.Mask.EditMask = "n2"
                riteCif.DisplayFormat.FormatType = FormatType.Numeric
                riteCif.DisplayFormat.FormatString = "n2"
                riteCif.Mask.UseMaskAsDisplayFormat = True

                riteCostoTotal.Mask.MaskType = Mask.MaskType.Numeric
                riteCostoTotal.Mask.EditMask = "n2"
                riteCostoTotal.DisplayFormat.FormatType = FormatType.Numeric
                riteCostoTotal.DisplayFormat.FormatString = "n2"
                riteCostoTotal.Mask.UseMaskAsDisplayFormat = True

                riteSeguros.Mask.MaskType = Mask.MaskType.Numeric
                riteSeguros.Mask.EditMask = "n2"
                riteSeguros.DisplayFormat.FormatType = FormatType.Numeric
                riteSeguros.DisplayFormat.FormatString = "n2"
                riteSeguros.Mask.UseMaskAsDisplayFormat = True

                riteFletes.Mask.MaskType = Mask.MaskType.Numeric
                riteFletes.Mask.EditMask = "n2"
                riteFletes.DisplayFormat.FormatType = FormatType.Numeric
                riteFletes.DisplayFormat.FormatString = "n2"
                riteFletes.Mask.UseMaskAsDisplayFormat = True

                gcRegistros.DataSource = dsm.Tables("EncabezadoPoliza")
                gvRegistros.Columns("Costo FOB U$").ColumnEdit = riteCostoFob
                gvRegistros.Columns("CIF").ColumnEdit = riteCif
                gvRegistros.Columns("Costo Total U$").ColumnEdit = riteCostoTotal
                gvRegistros.Columns("Seguros").ColumnEdit = riteSeguros
                gvRegistros.Columns("Fletes").ColumnEdit = riteSeguros

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("id_empresa").Visible = False
                gvRegistros.Columns.Item("NumeroPoliza").Visible = True
                gvRegistros.Columns.Item("FechaIngreso").Visible = True
                gvRegistros.Columns.Item("FechaEmision").Visible = True
                gvRegistros.Columns.Item("Aplicada").Visible = True
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub




#End Region
#Region "ContadorRegistro"
    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Count(IdDMPoliza) As Registros From ciMLiquidacionPoliza Where id_empresa = {0}", IdEmpresa), "Liquidacion Poliza")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function
#End Region
#Region "Vista Usada"
    Private Sub CargarConsulta()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format(" SELECT  MLP.id_empresa,
                                                      MLP.IdDMPoliza, 
                                                      MLP.FechaIngreso ,
                                                      MLP.FechaEmision ,
                                                      MLP.NumeroPoliza , 
                                                      MLP.IdProducto,
                                                      MLP.Cantidad,
                                                      P.[Codigo Alterno], 
                                                      P.Descripcion as Producto,
                                                      cipc.TipoProveedor,
                                                      PROV.[Razon Social] AS [Razon Social],
                                                      MLP.IdBodega,
                                                      BOD.Descripcion As Bodega,
                                                      MLP.REFFACTURA, 
                                                      MLP.[Costo Unitario] , 
                                                      MLP.[Costo FOB] , 
                                                      ROUND( MLP.CIF,2) As CIF,
                                                      MLP.[Total FOB U$],
                                                      MLP.[Costo Total U$],
                                                      MLP.[Costo Unitario U$],
                                                      MLP.TC,
                                                      MLP.Fletes,
                                                      MLP.Seguros,
                                                      MLP.uc, 
                                                      MLP.um, 
                                                      MLP.fc,  
                                                      MLP.fm 
                                             FROM ciMLiquidacionPoliza AS MLP 
                                             INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                             ON P.id_empresa = MLP.id_empresa AND P.IdEquipoProducto = MLP.IdProducto 
                                             INNER JOIN ciProveedoresClasificacion  AS cipc 
                                             ON cipc.id_empresa = MLP.id_empresa AND cipc.TipoProveedor  = MLP.IdProveedor
                                             INNER JOIN ciProveedores AS PROV 
                                             ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor                            INNER JOIN ciBodegas AS BOD 
                                             ON BOD.id_empresa = MLP.id_empresa And BOD.IdBodega = MLP.IdBodega 
                                             WHERE MLP.id_empresa = {0} 
                                             GROUP BY 
                                                     MLP.id_empresa, 
                                                     MLP.IdDMPoliza, 
                                                     MLP.FechaIngreso ,
                                                     MLP.FechaEmision,
                                                     MLP.NumeroPoliza , 
                                                     MLP.IdProducto,
                                                     MLP.Cantidad,
                                                     P.[Codigo Alterno], 
                                                     P.Descripcion ,
                                                     cipc.TipoProveedor,
                                                     PROV.[Razon Social] ,
                                                     MLP.IdBodega,
                                                     BOD.Descripcion ,
                                                     MLP.REFFACTURA, 
                                                     MLP.[Costo Unitario] , 
                                                     MLP.[Costo FOB] , 
                                                     MLP.CIF,
                                                     MLP.[Total FOB U$],
                                                     MLP.[Costo Total U$],
                                                     MLP.[Costo Unitario U$],
                                                     MLP.TC, 
                                                     MLP.Fletes, 
                                                     MLP.Seguros,
                                                     MLP.uc, 
                                                     MLP.um,  
                                                     MLP.fc,
                                                     MLP.fm", IdEmpresa), "DetalleLiquidacionPoliza")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.GroupSummary.Add()
        gvRegistros.Columns.Item("NumeroPoliza").GroupIndex = 1
        gvRegistros.Columns.Item("NumeroPoliza").Visible = False
        gvRegistros.Columns.Item("FechaIngreso").GroupIndex = 1
        gvRegistros.Columns.Item("FechaIngreso").Visible = False
        gvRegistros.Columns.Item("IdDMPoliza").Visible = True
        gvRegistros.Columns.Item("id_empresa").Visible = False
        gvRegistros.Columns.Item("FechaEmision").Width = 78
        gvRegistros.Columns.Item("IdProducto").Width = 70
        gvRegistros.Columns.Item("Cantidad").Width = 60
        gvRegistros.Columns.Item("Codigo Alterno").Width = 80
        gvRegistros.Columns.Item("Producto").Width = 210
        gvRegistros.Columns.Item("TipoProveedor").Visible = False
        gvRegistros.Columns.Item("IdBodega").Visible = False
        gvRegistros.Columns.Item("Bodega").Visible = False
        gvRegistros.Columns.Item("REFFACTURA").Width = 130
        gvRegistros.Columns.Item("Costo Unitario").Width = 80

        gvRegistros.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways

        Dim item As GridGroupSummaryItem = New GridGroupSummaryItem()
        item.FieldName = "IdCompra"
        ' item.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvRegistros.GroupSummary.Add(item)

        Dim item8 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item8.FieldName = "Razon Social"
        ' item.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvRegistros.GroupSummary.Add(item8)

        Dim item1 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item1.FieldName = "Costo FOB"
        item1.SummaryType = DevExpress.Data.SummaryItemType.Sum
        item1.DisplayFormat = "{0:c2}"
        item1.ShowInGroupColumnFooter = gvRegistros.Columns("Costo FOB")
        gvRegistros.GroupSummary.Add(item1)

        Dim item2 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item2.FieldName = "CIF"
        item2.SummaryType = DevExpress.Data.SummaryItemType.Sum
        item2.DisplayFormat = "{0:c2}"
        item2.ShowInGroupColumnFooter = gvRegistros.Columns("CIF")
        gvRegistros.GroupSummary.Add(item2)

        Dim item3 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item3.FieldName = "Total FOB U$"
        item3.SummaryType = DevExpress.Data.SummaryItemType.Sum
        item3.DisplayFormat = "{0:c2}"
        item3.ShowInGroupColumnFooter = gvRegistros.Columns("Total FOB U$")
        gvRegistros.GroupSummary.Add(item3)

        Dim item4 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item4.FieldName = "Costo Total U$"
        item4.SummaryType = DevExpress.Data.SummaryItemType.Sum
        item4.DisplayFormat = "{0:c2}"
        item4.ShowInGroupColumnFooter = gvRegistros.Columns("Costo Total U$")
        gvRegistros.GroupSummary.Add(item4)

        Dim item5 As GridGroupSummaryItem = New GridGroupSummaryItem()
        item5.FieldName = "Costo Unitario U$"
        item5.SummaryType = DevExpress.Data.SummaryItemType.Sum
        item5.DisplayFormat = "{0:c2}"
        item5.ShowInGroupColumnFooter = gvRegistros.Columns("Costo Unitario U$")
        gvRegistros.GroupSummary.Add(item5)

        gvRegistros.Columns.Item("Fletes").Width = 90
        gvRegistros.Columns.Item("Seguros").Width = 90
        gvRegistros.Columns.Item("TC").Width = 65
        gvRegistros.Columns.Item("uc").Width = 70
        gvRegistros.Columns.Item("um").Width = 70
        gvRegistros.Columns.Item("fc").Width = 70
        gvRegistros.Columns.Item("fm").Width = 70
        gcRegistros.Text = String.Format("Botones de Accion (Registro Grabados: {0})", ContarRegistros())
        gvRegistros.ExpandAllGroups()
    End Sub
#End Region
#Region "ClearDate"
    Private Sub Limpiar()
        Try
            tIdDMPoliza.EditValue = 0
            glueProducto.EditValue = -1
            glueProveedor.EditValue = -1
            glueBodega.EditValue = -1
            deFechaingreso.EditValue = Format(Now, "dd/MM/yyyy")
            defechaemision.EditValue = Format(Now, "dd/MM/yyyy")
            tcantidad.Text = "0.00"
            tcostounitario.Text = "0.00"
            tfletes.Text = "0.00"
            tseguros.Text = "0.00"
            tcostoFOB.Text = "0.00"
            tCIF.Text = "0.00"
            ttotalFOB.Text = "0.00"
            tcostototal.Text = "0.00"
            tcostount.Text = "0.00"
            tmonto.Text = "0.00"
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Public Sub limpiador()
        tIdDMPoliza.EditValue = 0
        glueProducto.EditValue = -1
        glueProveedor.EditValue = -1
        glueBodega.EditValue = -1
        tcantidad.Text = "0.00"
        tfletes.Text = "0.00"
        tseguros.Text = "0.00"
        tcostoFOB.Text = "0.00"
        tCIF.Text = "0.00"
        ttotalFOB.Text = "0.00"
        tcostototal.Text = "0.00"
        tcostount.Text = "0.00"
        tmonto.Text = "0.00"
        tcantidad.Enabled = True
        tcostoFOB.Enabled = True
        tcostounitario.Enabled = True
        tReferenciaFactura.Enabled = True
        deFechaingreso.Enabled = True
        defechaemision.Enabled = True
    End Sub
#End Region
#Region "CargaDetalle"

    Private Sub CargarDetalleMontoPolizas(ByVal Id_Empresa As Integer)
        Dim ds As New DataSet
        CargarCatalogos()
        ds = objnFG.Consultas(String.Format("SELECT DISTINCT G.id_empresa,
                                                             G.IdCompra,
                                                             TP.Id,
                                                             TP.Descripcion,
                                                             G.DebeU$ AS Monto,
                                                             G.uc,
                                                             G.um,
                                                             G.fc,
                                                             G.fm
                                             FROM faComprasDetalle AS G
                                             INNER JOIN ciTipoGastosPoliza AS TP
                                             ON TP.id_empresa = G.id_empresa AND TP.Id = G.IdTipoPoliza 
                                             WHERE  G.id_empresa ={0} AND G.NumeroPoliza = '{1}' 
                                             GROUP BY
                                             G.id_empresa,
                                             TP.Descripcion, 
                                             G.DebeU$,
                                             G.uc,
                                             G.um,
                                             G.fc,
                                             G.fm,
                                             TP.Id,
                                             G.IdCompra", Id_Empresa, tnpoliza.Text), "DetalleMontoPolizas")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("id_empresa").Visible = False
        gvDatos.Columns("IdCompra").Visible = False
        gvDatos.Columns("Id").Visible = False
        gvDatos.Columns("Descripcion").Width = 180
        gvDatos.Columns.Item("Monto").Summary.Add(Data.SummaryItemType.Sum, "Monto", "{0:n2}")
        gvDatos.Columns("uc").Visible = False
        gvDatos.Columns("um").Visible = False
        gvDatos.Columns("fc").Visible = False
        gvDatos.Columns("fm").Visible = False
        gcdetallemonto.Enabled = True
        gcMaestro.Enabled = True
    End Sub


    Private Sub CargarPolizaDetalle(ByVal Poliza As String)
        Dim ds As New DataSet

        CargarCatalogos()
        ds = objnFG.Consultas(String.Format("Select Q1.IdCompra,
                                                    Q1.IdDMPoliza,
                                                    Q1.NumeroPoliza as Poliza,
                                                    Q1.id_empresa,
                                                    Q1.FechaIngreso,
                                                    Q1.FechaEmision,
                                                    Q1.IdProducto,
                                                    Q1.Cantidad As Cantidad,
                                                    P.[Codigo Alterno],
                                                    P.Descripcion as Producto,
                                                    cipc.TipoProveedor,
                                                    PROV.[Razon Social] As [Razon Social],
                                                    Q1.IdBodega,BOD.Descripcion as Bodega,
                                                    Q1.REFFACTURA as Factura,
                                                    Q1.[Costo Unitario] as [Costo Unitario],
                                                    Q1.[Costo FOB] as [Costo FOB],
                                                    ROUND( Q1.CIF,2) As CIF,
                                                    Q1.[Total FOB U$] AS [Total FOB U$],
                                                    Q1.Fletes, 
                                                    Q1.Seguros, 
                                                    Q1.[Costo Total U$] AS [Costo Total U$],
                                                    Q1.[Costo Unitario U$] AS [Costo Unitario U$],
                                                    Q1.TC,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                             From ciMLiquidacionPoliza As Q1
                                             INNER JOIN [dbo].[ciCatalogoEP] as P ON 
                                                P.id_empresa = Q1.id_empresa And 
                                                P.IdEquipoProducto = Q1.IdProducto
                                             INNER JOIN ciProveedoresClasificacion  as cipc on 
                                                cipc.id_empresa = Q1.id_empresa and 
                                                cipc.TipoProveedor  =  Q1.IdProveedor
                                             INNER JOIN ciProveedores AS PROV ON 
                                                PROV.id_empresa = cipc.id_empresa And 
                                                PROV.IdProveedor = cipc.IdProveedor                            
                                             INNER JOIN ciBodegas AS BOD ON 
                                                BOD.id_empresa = Q1.id_empresa And 
                                                BOD.IdBodega = Q1.IdBodega
                                             WHERE  Q1.NumeroPoliza = '{0}' and  Q1.id_empresa = {1} ", Poliza, IdEmpresa), "detallePolizas")

        gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables("detallePolizas")
        gvdatos1.Columns("IdCompra").Visible = False
        gvdatos1.Columns("IdDMPoliza").Visible = False
        gvdatos1.Columns("Poliza").Width = 60
        gvdatos1.Columns("id_empresa").Visible = False
        gvdatos1.Columns("FechaIngreso").Width = 80
        gvdatos1.Columns("FechaEmision").Width = 80
        gvdatos1.Columns("IdProducto").OptionsColumn.AllowEdit = False
        gvdatos1.Columns("Cantidad").Width = 60
        gvdatos1.Columns("TipoProveedor").Visible = False
        gvdatos1.Columns("Codigo Alterno").Visible = False
        gvdatos1.Columns("Bodega").Width = 80
        gvdatos1.Columns("IdBodega").Visible = False
        gvdatos1.Columns("Razon Social").Width = 80
        gvdatos1.Columns("Factura").Width = 50
        gvdatos1.Columns("Costo Unitario").Width = 80
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns.Item("Costo FOB").Width = 60
        gvdatos1.Columns("Costo Unitario U$").Width = 80
        gvdatos1.Columns("Fletes").Width = 60
        gvdatos1.Columns("Seguros").Width = 60
        gvdatos1.Columns("TC").Width = 60
        gvdatos1.Columns("uc").Width = 60
        gvdatos1.Columns("um").Width = 60
        gvdatos1.Columns("fc").Width = 80
        gvdatos1.Columns("fm").Width = 80
        gcMaestro.Enabled = True
    End Sub


    Private Sub CargarDetalleCARGA()
        Dim ds As New DataSet

        CargarCatalogos()
        ds = objnFG.Consultas(String.Format("SELECT Q1.IdCompra,
                                                    Q1.IdDMPoliza,
                                                    Q1.NumeroPoliza as Poliza,
                                                    Q1.id_empresa,
                                                    Q1.FechaIngreso,
                                                    Q1.FechaEmision,
                                                    Q1.IdProducto,
                                                    Q1.Cantidad As Cantidad,
                                                    P.[Codigo Alterno],
                                                    P.Descripcion as Producto,
                                                    cipc.TipoProveedor,
                                                    PROV.[Razon Social] as [Razon Social],
                                                    Q1.IdBodega,BOD.Descripcion as Bodega,
                                                    Q1.REFFACTURA as Factura,
                                                    Q1.[Costo Unitario] as [Costo Unitario],
                                                    Q1.[Costo FOB] as [Costo FOB],
                                                    ROUND( Q1.CIF,2) As CIF,
                                                    Q1.[Total FOB U$] AS [Total FOB U$],
                                                    Q1.[Costo Total U$] AS [Costo Total U$],
                                                    Q1.[Costo Unitario U$] AS [Costo Unitario U$],
                                                    Q1.Fletes, Q1.Seguros, Q1.TC,Q1.uc,Q1.um,Q1.fc,Q1.fm
                                             FROM ciMLiquidacionPoliza AS Q1
                                             INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                             ON P.id_empresa = Q1.id_empresa AND P.IdEquipoProducto = Q1.IdProducto
                                             INNER JOIN ciProveedoresClasificacion  AS cipc
                                             ON cipc.id_empresa = Q1.id_empresa AND cipc.TipoProveedor  =  Q1.IdProveedor
                                             INNER JOIN ciProveedores AS PROV 
                                             ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor                            INNER JOIN ciBodegas AS BOD 
                                             ON BOD.id_empresa = Q1.id_empresa AND BOD.IdBodega = Q1.IdBodega
                                             WHERE Q1.id_empresa = {0} ", IdEmpresa), "detallePolizas")

        gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables(0)
        gvdatos1.Columns("IdCompra").Visible = False
        gvdatos1.Columns("IdDMPoliza").Visible = False
        gvdatos1.Columns("Poliza").Width = 60
        gvdatos1.Columns("id_empresa").Visible = False
        gvdatos1.Columns("FechaIngreso").Width = 80
        gvdatos1.Columns("FechaEmision").Width = 80
        gvdatos1.Columns("IdProducto").OptionsColumn.AllowEdit = False
        gvdatos1.Columns("Cantidad").Width = 60
        gvdatos1.Columns("TipoProveedor").Visible = False
        gvdatos1.Columns("Codigo Alterno").Visible = False
        gvdatos1.Columns("Bodega").Width = 80
        gvdatos1.Columns("IdBodega").Visible = False
        gvdatos1.Columns("Razon Social").Width = 80
        gvdatos1.Columns("Factura").Width = 50
        gvdatos1.Columns("Costo Unitario").Width = 80
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns.Item("Costo FOB").Width = 60
        gvdatos1.Columns("Costo Unitario U$").Width = 80
        gvdatos1.Columns("Fletes").Width = 60
        gvdatos1.Columns("Seguros").Width = 60
        gvdatos1.Columns("TC").Width = 60
        gvdatos1.Columns("uc").Width = 60
        gvdatos1.Columns("um").Width = 60
        gvdatos1.Columns("fc").Width = 80
        gvdatos1.Columns("fm").Width = 80
        gcMaestro.Enabled = True
    End Sub

    Private Sub Cargar()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT MLP.IdCompra,
                                                    MLP.id_empresa, 
                                                    MLP.IdDMPoliza, 
                                                    MLP.FechaIngreso,
                                                    MLP.FechaEmision,
                                                    MLP.NumeroPoliza as Poliza, 
                                                    MLP.IdProducto,
                                                    MLP.Cantidad,
                                                    P.[Codigo Alterno], 
                                                    P.Descripcion as Producto,
                                                    cipc.TipoProveedor,
                                                    PROV.[Razon Social] AS [Razon Social],
                                                    MLP.IdBodega,
                                                    BOD.Descripcion As Bodega,
                                                    MLP.REFFACTURA as Factura, 
                                                    MLP.[Costo Unitario], 
                                                    MLP.[Costo FOB], 
                                                    ROUND( MLP.CIF,2) As CIF,
                                                    MLP.[Total FOB U$],
                                                    MLP.[Costo Total U$],
                                                    MLP.[Costo Unitario U$],
                                                    MLP.TC,
                                                    MLP.Fletes, 
                                                    MLP.Seguros,
                                                    MLP.uc, 
                                                    MLP.um,  
                                                    MLP.fc,  
                                                    MLP.fm  
                                            FROM ciMLiquidacionPoliza AS MLP  
                                            INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                            ON P.id_empresa = MLP.id_empresa AND P.IdEquipoProducto = MLP.IdProducto 
                                            INNER JOIN ciProveedoresClasificacion AS cipc 
                                            ON cipc.id_empresa = MLP.id_empresa AND cipc.TipoProveedor  =  MLP.IdProveedor 
                                            INNER JOIN ciProveedores AS PROV 
                                            ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor
                                            INNER JOIN ciBodegas AS BOD 
                                            ON BOD.id_empresa = MLP.id_empresa AND BOD.IdBodega = MLP.IdBodega 
                                            WHERE MLP.id_empresa = {0} ", IdEmpresa), "DetalleLiquidacion")

        gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables(0)
        gvdatos1.GroupSummary.Add()
        gvdatos1.Columns.Item("id_empresa").Visible = False
        gvdatos1.Columns.Item("IdCompra").Visible = False
        gvdatos1.Columns.Item("IdDMPoliza").Visible = False
        gvdatos1.Columns.Item("FechaIngreso").Width = 80
        gvdatos1.Columns.Item("FechaEmision").Width = 80
        gvdatos1.Columns.Item("Poliza").Width = 60
        gvdatos1.Columns.Item("IdProducto").Visible = False
        gvdatos1.Columns.Item("Cantidad").Width = 50
        gvdatos1.Columns.Item("Codigo Alterno").Visible = False
        gvdatos1.Columns.Item("Producto").Width = 210
        gvdatos1.Columns.Item("TipoProveedor").Visible = False
        gvdatos1.Columns.Item("Razon Social").Width = 100
        gvdatos1.Columns.Item("IdBodega").Visible = False
        gvdatos1.Columns.Item("Bodega").Width = 100
        gvdatos1.Columns.Item("Factura").Width = 50
        gvdatos1.Columns.Item("Costo Unitario").Width = 80
        gvdatos1.Columns.Item("Costo FOB").Width = 60
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns.Item("Costo Unitario U$").Width = 90
        gvdatos1.Columns.Item("Fletes").Width = 60
        gvdatos1.Columns.Item("Seguros").Width = 60
        gvdatos1.Columns.Item("TC").Width = 60
        gvdatos1.Columns.Item("uc").Width = 60
        gvdatos1.Columns.Item("um").Width = 60
        gvdatos1.Columns.Item("fc").Width = 90
        gvdatos1.Columns.Item("fm").Width = 90
        gcdatos1.Text = String.Format("Botones de Accion (Registro Grabados: {0})", ContarRegistros())
    End Sub

    Private Sub CargarDatos(ByVal IdDMPoliza As Integer)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format(" SELECT MLP.IdCompra,
                                                     MLP.id_empresa,
                                                     MLP.IdDMPoliza, 
                                                     MLP.FechaIngreso,
                                                     MLP.FechaEmision,
                                                     MLP.NumeroPoliza as Poliza, 
                                                     MLP.IdProducto,
                                                     MLP.Cantidad,
                                                     P.[Codigo Alterno], 
                                                     P.Descripcion as Producto,
                                                     cipc.TipoProveedor,
                                                     PROV.[Razon Social] AS [Razon Social],
                                                     MLP.IdBodega,
                                                     BOD.Descripcion As Bodega,
                                                     MLP.REFFACTURA AS Factura, 
                                                     MLP.[Costo Unitario] , 
                                                     MLP.[Costo FOB] ,  
                                                     ROUND( MLP.CIF,2) As CIF,
                                                     MLP.[Total FOB U$],
                                                     MLP.[Costo Total U$],
                                                     MLP.[Costo Unitario U$],
                                                     MLP.TC, 
                                                     MLP.Fletes, 
                                                     MLP.Seguros,
                                                     MLP.uc,
                                                     MLP.um,  
                                                     MLP.fc,  
                                                     MLP.fm 
                                              FROM ciMLiquidacionPoliza AS MLP  
                                              INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                              ON P.id_empresa = MLP.id_empresa AND P.IdEquipoProducto = MLP.IdProducto 
                                              INNER JOIN ciProveedoresClasificacion AS cipc 
                                              ON cipc.id_empresa = MLP.id_empresa AND cipc.TipoProveedor  =  MLP.IdProveedor 
                                              INNER JOIN ciProveedores AS PROV 
                                              ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor
                                              INNER JOIN ciBodegas AS BOD 
                                              ON BOD.id_empresa = MLP.id_empresa AND BOD.IdBodega = MLP.IdBodega 
                                              WHERE  MLP.id_empresa = {0} ", IdEmpresa), "DetalleLiquidacionPoliza")

        gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables(0)
        gvdatos1.GroupSummary.Add()
        gvdatos1.Columns.Item("IdCompra").Visible = False
        gvdatos1.Columns.Item("id_empresa").Visible = False
        gvdatos1.Columns.Item("IdDMPoliza").Visible = False
        gvdatos1.Columns.Item("FechaIngreso").Width = 90
        gvdatos1.Columns.Item("FechaEmision").Width = 90
        gvdatos1.Columns.Item("Poliza").Width = 60
        gvdatos1.Columns.Item("IdProducto").Width = 50
        gvdatos1.Columns.Item("Cantidad").Width = 60
        gvdatos1.Columns.Item("Codigo Alterno").Width = 80
        gvdatos1.Columns.Item("Producto").Width = 100
        gvdatos1.Columns.Item("TipoProveedor").Visible = False
        gvdatos1.Columns.Item("Razon Social").Width = 100
        gvdatos1.Columns.Item("IdBodega").Visible = False
        gvdatos1.Columns.Item("Bodega").Width = 100
        gvdatos1.Columns.Item("Factura").Width = 50
        gvdatos1.Columns.Item("Costo Unitario").Width = 80
        gvdatos1.Columns.Item("Costo FOB").Width = 60
        gvdatos1.Columns("CIF").Width = 60
        'gvdatos1.Columns.Item("CIF").Summary.Add(Data.SummaryItemType.Sum, "CIF", "{0:n2}")
        gvdatos1.Columns.Item("Costo Unitario U$").Width = 90
        gvdatos1.Columns.Item("Fletes").Width = 60
        gvdatos1.Columns.Item("Seguros").Width = 60
        gvdatos1.Columns.Item("TC").Width = 60
        gvdatos1.Columns.Item("uc").Width = 60
        gvdatos1.Columns.Item("um").Width = 60
        gvdatos1.Columns.Item("fc").Width = 90
        gvdatos1.Columns.Item("fm").Width = 90
        gcdatos1.Text = String.Format("Botones de Accion (Registro Grabados: {0})", ContarRegistros())
    End Sub

    Private Sub CargarDetalleId(ByVal IdDMPoliza As String)
        Dim ds As New DataSet
        CargarCatalogos()
        ds = objnFG.Consultas(String.Format("SELECT Q1.Idcompra,
                                                    Q1.IdDMPoliza,
                                                    Q1.NumeroPoliza as Poliza,
                                                    Q1.id_empresa,
                                                    Q1.FechaIngreso,
                                                    Q1.FechaEmision,
                                                    Q1.IdProducto,
                                                    Q1.Cantidad As Cantidad,
                                                    P.[Codigo Alterno],
                                                    P.Descripcion as Producto,
                                                    cipc.TipoProveedor,
                                                    PROV.[Razon Social] ,
                                                    Q1.IdBodega,
                                                    BOD.Descripcion as Bodega,
                                                    Q1.REFFACTURA as Factura,
                                                    Q1.[Costo Unitario] as [Costo Unitario],
                                                    Q1.[Costo FOB] as [Costo FOB],
                                                    ROUND( Q1.CIF,2) As CIF,
                                                    Q1.[Total FOB U$] AS [Total FOB U$],
                                                    Q1.[Costo Total U$] AS [Costo Total U$],
                                                    Q1.[Costo Unitario U$] AS [Costo Unitario U$],
                                                    Q1.Fletes, 
                                                    Q1.Seguros, 
                                                    Q1.TC,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                             FROM ciMLiquidacionPoliza AS Q1
                                             INNER JOIN ciProveedoresClasificacion AS cipc 
                                             ON cipc.id_empresa = Q1.id_empresa AND cipc.TipoProveedor  = Q1.IdProveedor 
                                             INNER JOIN ciProveedores AS PROV 
                                             ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor
                                             INNER JOIN [dbo].[ciCatalogoEP] AS P 
                                             ON P.id_empresa = Q1.id_empresa AND P.IdEquipoProducto = Q1.IdProducto                                  INNER JOIN ciBodegas AS BOD 
                                             ON BOD.id_empresa = Q1.id_empresa AND BOD.IdBodega = Q1.IdBodega
                                             WHERE  Q1.id_empresa = {0} And IdDMPoliza = {0}", IdEmpresa, IdDMPoliza), "detallePolizasid")
        gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables(0)
        gvdatos1.Columns("IdDMPoliza").Visible = False
        gvdatos1.Columns("Idcompra").Visible = False
        gvdatos1.Columns("Poliza").Width = 50
        gvdatos1.Columns("id_empresa").Visible = False
        gvdatos1.Columns("IdBodega").Visible = False
        gvdatos1.Columns("TipoProveedor").Visible = False
        gvdatos1.Columns("FechaIngreso").Width = 70
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns("FechaEmision").Width = 70
        gvdatos1.Columns("IdProducto").OptionsColumn.AllowEdit = False
        gvdatos1.Columns("Cantidad").Width = 60
        gvdatos1.Columns("Codigo Alterno").Visible = False
        gvdatos1.Columns("Bodega").Width = 80
        gvdatos1.Columns("Factura").Width = 50
        gvdatos1.Columns("Costo Unitario").Width = 80
        'gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns.Item("CIF").Summary.Add(Data.SummaryItemType.Sum, "CIF", "{0:n2}")
        gvdatos1.Columns("Costo FOB").Width = 60
        gvdatos1.Columns("Costo Unitario U$").Width = 80
        gvdatos1.Columns("Fletes").Width = 60
        gvdatos1.Columns("Seguros").Width = 60
        gvdatos1.Columns("TC").Width = 60
        gvdatos1.Columns("uc").Width = 60
        gvdatos1.Columns("um").Width = 60
        gvdatos1.Columns("fc").Width = 80
        gvdatos1.Columns("fm").Width = 80
        gcMaestro.Enabled = True
    End Sub

    Private Sub CargarDetalle(NoPoliza As String)
        Dim ds As New DataSet
        CargarCatalogos()
        ds = objnFG.Consultas(String.Format("SELECT  Q1.IdDMPoliza,
                                                     Q1.NumeroPoliza as Poliza,
                                                     Q1.id_empresa,
                                                     Q1.FechaIngreso,
                                                     Q1.FechaEmision,
                                                     Q1.IdProducto,
                                                     Q1.Cantidad As Cantidad,
                                                     P.[Codigo Alterno],
                                                     P.Descripcion as Producto,
                                                     cipc.TipoProveedor,
                                                     PROV.[Razon Social] ,
                                                     Q1.IdBodega,
                                                     BOD.Descripcion as Bodega,
                                                     Q1.REFFACTURA as Factura,
                                                     Q1.[Costo Unitario] as [Costo Unitario],
                                                     Q1.[Costo FOB] as [Costo FOB],
                                                     ROUND( Q1.CIF,2) As CIF,
                                                     Q1.[Total FOB U$] AS [Total FOB U$],
                                                     Q1.[Costo Total U$] AS [Costo Total U$],
                                                     Q1.[Costo Unitario U$] AS [Costo Unitario U$],
                                                     Q1.Fletes, 
                                                     Q1.Seguros,
                                                     Q1.TC,
                                                     Q1.uc,
                                                     Q1.um,
                                                     Q1.fc,
                                                     Q1.fm
                                             FROM ciMLiquidacionPoliza As Q1
                                             INNER JOIN ciProveedoresClasificacion  as cipc 
                                             ON cipc.id_empresa = Q1.id_empresa AND cipc.TipoProveedor  = Q1.IdProveedor 
                                             INNER JOIN ciProveedores AS PROV 
                                             ON PROV.id_empresa = cipc.id_empresa AND PROV.IdProveedor = cipc.IdProveedor
                                             INNER JOIN [dbo].[ciCatalogoEP] as P
                                             ON P.id_empresa = Q1.id_empresa AND P.IdEquipoProducto = Q1.IdProducto                       INNER JOIN ciBodegas AS BOD 
                                             ON BOD.id_empresa = Q1.id_empresa AND BOD.IdBodega = Q1.IdBodega
                                             WHERE  Q1.id_empresa = {0} AND Q1.NumeroPoliza = '{1}';", IdEmpresa, NoPoliza), "detallePolizas")
        ' gvdatos1.Columns.Clear()
        gcdatos1.DataSource = ds.Tables("detallePolizas")
        gvdatos1.Columns("IdDMPoliza").Visible = False
        gvdatos1.Columns("Poliza").Width = 50
        gvdatos1.Columns("id_empresa").Visible = False
        gvdatos1.Columns("IdBodega").Visible = False
        gvdatos1.Columns("TipoProveedor").Visible = False
        gvdatos1.Columns("FechaIngreso").Width = 70
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns("FechaEmision").Width = 70
        gvdatos1.Columns("IdProducto").OptionsColumn.AllowEdit = False
        gvdatos1.Columns("Producto").Width = 200
        gvdatos1.Columns("Cantidad").Width = 60
        gvdatos1.Columns("Codigo Alterno").Visible = False
        gvdatos1.Columns("Bodega").Width = 80
        gvdatos1.Columns("Factura").Width = 150
        gvdatos1.Columns("Costo Unitario").Width = 80
        gvdatos1.Columns("CIF").Width = 60
        gvdatos1.Columns("Costo FOB").Width = 60
        gvdatos1.Columns("Costo Unitario U$").Width = 80
        gvdatos1.Columns("Fletes").Width = 60
        gvdatos1.Columns("Seguros").Width = 60
        gvdatos1.Columns("TC").Width = 60
        gvdatos1.Columns("uc").Width = 60
        gvdatos1.Columns("um").Width = 60
        gvdatos1.Columns("fc").Width = 80
        gvdatos1.Columns("fm").Width = 80
        gcMaestro.Enabled = True
    End Sub
#End Region


#Region "Load"
    Private Sub xfLiquidaciondePolizas_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Me.glueBodega.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProducto.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        If tefactorCIF.Text = " " Then
            objeMlqPoliza.FactorCIF = 0.00

        End If

        If tReferenciaFactura.Text <> " " Then
            glueBodega.Enabled = True
            glueProducto.Enabled = True
            glueProveedor.Enabled = True
        ElseIf tReferenciaFactura.Text = " " Then
            glueBodega.Enabled = False
            glueProducto.Enabled = False
            glueProveedor.Enabled = False
        End If

        tmonto.Text = tmontopoliza.Text
        gvdatos1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways

        If tctotalPoliza.Text = "NaN" Then
            tctotalPoliza.Text = 0.00
        End If

        TOTALES()
        tmontopoliza.BackColor = Color.Azure
        tmontopoliza.Enabled = False
        ttotalcostoFOB.BackColor = Color.Azure
        ttotalcostoFOB.Enabled = False
        tctotalPoliza.BackColor = Color.Azure
        tctotalPoliza.Enabled = False
        Deshabilitado()
        tcostounitario.Enabled = False
        ttotalFOB.Enabled = False
        tcostototal.Enabled = False
        tTC.Enabled = False
        tcostount.Enabled = False
        Limpiar()
        'tsEmpresa.EditValue = IdEmpresa
        'tRS.Text = RazonSocial
        tIdDMPoliza.EditValue = 0
        CargarAP()
        ResultadoConsulta()
    End Sub
#End Region
#Region "ButtonsAccion"


    Public Function MesCerrado(ByRef Ano, ByRef Mes) As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Cerrado From cPeriodoFiscal Where id_empresa = {0} And Año = {1} And Mes = {2}", IdEmpresa, Ano, Mes), "MesCerrado")
            If ds.Tables(0).Rows.Count > 0 Then
                If ds.Tables(0).Rows(0).Item(0) = True Then
                    MesCerrado = True
                Else
                    MesCerrado = False
                End If
            Else
                MesCerrado = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            MesCerrado = False
        End Try
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    ModuloAccesado = 7
                    ResultadoConsulta()
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                    gvRegistros.ExpandAllGroups()
                Case "Nuevo"
                    tIdDMPoliza.Text = 0
                    tefactorCIF.Text = 0.00

                    CargarCatalogos()

                    'Habilitar controles
                    glueBodega.Enabled = True
                    tnpoliza.Enabled = True
                    glueProveedor.Enabled = True
                    glueProducto.Enabled = True
                    deFechaingreso.Enabled = True
                    defechaemision.Enabled = True
                    tcostoFOB.Enabled = True
                    tcantidad.Enabled = True
                    tReferenciaFactura.Enabled = True
                    'tcostounitario.Enabled = True

                    tnpoliza.Text = String.Empty
                    deFechaingreso.EditValue = Format(Now, "dd/MM/yyyy")
                    defechaemision.EditValue = Format(Now, "dd/MM/yyyy")
                    glueBodega.EditValue = -1
                    glueProveedor.EditValue = -1
                    glueProducto.EditValue = -1
                    tcostoFOB.Text = 0.00
                    tcantidad.Text = 0
                    tReferenciaFactura.Text = String.Empty
                    tcostounitario.Text = 0.00
                    tTC.Text = 0.00
                    tseguros.Text = 0.00
                    tfletes.Text = 0.00
                    teTotalCostoFob.Text = 0.00
                    'teTotalFob.Text = 0.00
                    teCostoTotal.Text = 0.00
                    ttotalcif.Text = 0.00
                    tefactorCIF.Text = 0.00

                    gcdatos1.DataSource = Nothing
                    gvdatos1.Columns.Clear()
                    GridView9.Columns.Clear()

                    gcDatos.DataSource = Nothing
                    gvDatos.Columns.Clear()
                    GridView3.Columns.Clear()

                    gcTotalMontoSeguroFletes.DataSource = Nothing
                    gvTotalMontoSeguroFletes.Columns.Clear()
                    GridView5.Columns.Clear()

                    xtcPestañas.SelectedTabPageIndex = 1
                    tReferenciaFactura.Text = String.Empty
                    gcdetallemonto.Enabled = True
                    Limpiar()
                    tnpoliza.Focus()
                    'tsEmpresa.Text = IdEmpresa
                    tIdDMPoliza.Text = Val(tIdDMPoliza.EditValue)

                    wuiBotonesAcciones.Buttons(0).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(1).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(4).Properties.Enabled = True

                    Opcion = "Nuevo"
                Case "Regresar"
                    Close()
                Case "Aplicar Poliza"
                    ModuloAccesado = 7
                    If MesCerrado(Year(defechaemision.EditValue), Month(defechaemision.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    ds = objnFG.Consultas(String.Format("SELECT COUNT(T.TC)
                                                        FROM
                                                        (			
	                                                        SELECT DISTINCT cmp.TC
	                                                        FROM ciMLiquidacionPoliza AS cmp
	                                                        WHERE cmp.id_empresa = {0} AND 
	                                                        cmp.NumeroPoliza = '{1}'	
	                                                        GROUP BY cmp.TC
                                                        ) AS T	", IdEmpresa,
                                                                   gvRegistros.GetFocusedRowCellValue("NumeroPoliza")), "VTC")

                    If ds.Tables(0).Rows(0).Item(0) <> 1 Then
                        MsgBox("Se detecto mas de un tipo de cambio, por favor verifique y actualice para continuar", vbOKOnly, "Validacion")
                        Exit Sub
                    End If

                    If MsgBox("¿Esta seguro que desea aplicar la Poliza?", vbYesNo, "Elija su Opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Execute spLiquidarPolizaImportacion {0},{1},'{2}','{3}'", IdEmpresa, 0, tenumeropoliza.Text, Usuario))

                        ResultadoConsulta()
                    End If
                    MsgBox("Poliza liquidada Exitosamente!!!", vbOKOnly, "Felicidades")
                    CargarDetalle(tnpoliza.Text)
                    gvRegistros.ExpandAllGroups()
                    xtcPestañas.SelectedTabPageIndex = 0
                Case "Desaplicar Poliza"
                    Try
                        ModuloAccesado = 7

                        Dim ValidarPoliza As String
                        ValidarPoliza = ValidarPolizas()
                        TextEdit2.Text = ValidarPoliza

                        If (TextEdit2.Text = -1) Then
                            MsgBox("No es posible Desaplicar esta Poliza ya que aún se encuentra Pagada, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            Exit Sub
                        End If

                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("IdCompra") = " " Then
                            MsgBox("No se puede desaplicar porque la poliza no ha sido aplicada, por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("IdEntrada") = " " Then
                            MsgBox("No se puede desaplicar porque la poliza no ha sido aplicada , por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                            Exit Sub
                        End If

                        If MsgBox("¿Esta seguro que desea Desaplicar la Poliza?", vbYesNo, "Elija su Opción") = vbYes Then

                            If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Then
                                objnFG.EjecutarComando(String.Format("Execute spDesaplicarPolizaImportacion {0},'{1}',{2}", IdEmpresa, tenumeropoliza.Text, Usuario))
                                MsgBox("Poliza Desaplicada Exitosamente!!!", vbOKOnly, "Felicidades")
                            Else
                                MsgBox("La Póliza no se pudo Desaplicar porque no esta Aplicada, por favor verifique", vbOKOnly, "Felicidades")
                            End If
                            ResultadoConsulta()
                        End If
                        ResultadoConsulta()
                        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                        gvRegistros.ExpandAllGroups()
                        xtcPestañas.SelectedTabPageIndex = 0

                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If gvRegistros.GetFocusedRowCellValue("Contabilizada") Then
                        MsgBox("No se puede Borrar el registro porque esta Contabilizada", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("¿Esta Seguro de Eliminar el registro seleccionado : " & gvRegistros.GetFocusedRowCellValue("NumeroPoliza"), vbYesNo, "Por favor elija Si o No para Continuar") = vbYes Then
                        objnMlqPoliza.Sp_delete_PolizaMaster(IdEmpresa, gvRegistros.GetFocusedRowCellValue("NumeroPoliza"), Format(gvRegistros.GetFocusedRowCellValue("FechaIngreso"), "yyyy/MM/dd"))
                        MsgBox("Poliza eliminada con Exito", vbOKOnly, "Felicidades")
                        CargarPolizaDetalle(tnpoliza.Text)
                        tIdDMPoliza.EditValue = 0
                        glueProducto.EditValue = -1
                        glueProveedor.EditValue = -1
                        glueBodega.EditValue = -1
                        tcostoFOB.Text = 0.00
                        tcantidad.Text = 0.00
                        tReferenciaFactura.Text = String.Empty
                        tseguros.Text = 0.00
                        tfletes.Text = 0.00
                        tcostounitario.Text = 0.00
                        tTC.Text = 0.00
                        deFechaingreso.Text = String.Empty
                        defechaemision.Text = String.Empty
                        cargastotales()
                        ResultadoConsulta()
                    Else
                        Exit Sub
                    End If
                Case "Imprimir"
                    ModuloAccesado = 7

                    If rdbReporteDetallePoliza.Checked = False And rdbReporteGPoliza.Checked = False Then
                        MsgBox("Es necesario seleccionar si la impresión se desea a detalle o de forma general para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If (rdbReporteDetallePoliza.Checked = True) Then
                        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                        Dim Margenes As New System.Drawing.Printing.Margins(10, 10, 10, 10)
                        Dim Informe As New xfImpresionPolizas() With {.DataSource = Nothing}

                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"), Format(Month(deFI.EditValue), "00"), Format(Year(deFI.EditValue), "0000"))

                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"), Format(Month(deFF.EditValue), "00"), Format(Year(deFF.EditValue), "0000"))


                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM [dbo].[fImprimirPolizas]({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, tenumeropoliza.Text), "Polizas")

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
                    End If

                    If (rdbReporteGPoliza.Checked = True) Then
                        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                        Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                        Dim Informe As New xfImpresionGPoliza() With {.DataSource = Nothing}

                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"), Format(Month(deFI.EditValue), "00"), Format(Year(deFI.EditValue), "0000"))

                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"), Format(Month(deFF.EditValue), "00"), Format(Year(deFF.EditValue), "0000"))

                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM [dbo].[fImprimirPolizasGral]({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, tenumeropoliza.Text), "Polizas")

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

                    End If
                Case "Integracion"
                    ModuloAccesado = 7

                    If gvRegistros.GetFocusedRowCellValue("NumeroPoliza") = "" Or gvRegistros.GetFocusedRowCellValue("NumeroPoliza") = vbNullString Then
                        MsgBox("Es necesario seleccionar el número de póliza para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrIntegracionCIF() With {.DataSource = Nothing}

                    Informe.DataSource = objnFG.Consultas(String.Format("
                                SELECT * FROM [dbo].[fImprimeIntegracionCIF]({0},'{1}')",
                    IdEmpresa, gvRegistros.GetFocusedRowCellValue("NumeroPoliza")), "Polizas")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")


                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Informe.xlPeriodoBC.Text = RazonSocial
                        Informe.xrlTitulo.Text = String.Format("Póliza número: {0}", gvRegistros.GetFocusedRowCellValue("NumeroPoliza"))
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

#End Region
#Region "Validacion"
    Private Function Validar() As Boolean
        Validar = True
        If Me.tcantidad.Text = vbNullString Then
            MsgBox("La cantidad es un campo obligatorio, por favor ingresar información solicitada", vbOKOnly, "Advertencia")
            Validar = False
            Me.tcantidad.Focus()
        ElseIf Me.tcostoFOB.Text = vbNullString Then
            MsgBox("El costo FOB es un campo obligatorio, por favor ingresar información solicitada", vbOKOnly, "Advertencia")
            Validar = False
            Me.tcostoFOB.Focus()
        ElseIf glueProducto.EditValue = "-1" Then
            MsgBox("Debe seleccionar el Producto...", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueProducto.Focus()
        ElseIf glueProveedor.EditValue = -1 Then
            MsgBox("Debe seleccionar el proveedor...", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueProveedor.Focus()
        ElseIf glueBodega.EditValue = -1 Then
            MsgBox("Debe seleccionar la Bodega...", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBodega.Focus()
        ElseIf Me.tReferenciaFactura.Text = vbNullString Then
            MsgBox("El Numero de Referencia es un campo Obligatorio, favor de ingresar la informacion solicitada", vbOKOnly, "Advertencia")
            Validar = False
            Me.tReferenciaFactura.Focus()
        ElseIf Me.tnpoliza.Text = vbNullString Then
            MsgBox("Debe de ingresar el Nª de Poliza, favor de ingresar la informacion solicitada", vbOKOnly, "Advertencia")
            Validar = False
            Me.tnpoliza.Focus()
        End If
    End Function
#End Region
#Region "Calculos"
    Private Sub calcular()
        Dim resultadoCostoUnitario As String
        resultadoCostoUnitario = tcostoFOB.Text / tcantidad.Text
        tcostounitario.Text = resultadoCostoUnitario
    End Sub

    Private Sub Update_Monto_Poliza()
        Dim MontoTotalPoliza As Decimal
        Dim Flete As Decimal
        Dim Seguro As Decimal
        Dim calculo As Decimal
        Dim Total As Decimal
        MontoTotalPoliza = tmontopoliza.Text
        Flete = tfletes.Text
        Seguro = tseguros.Text
        calculo = Flete + Seguro
        Total = MontoTotalPoliza + calculo
        tmontopoliza.Text = Total
    End Sub

    Private Sub CargarTotales(NoPoliza As String)
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(P.[Costo FOB]),0) AS CostoFOB,
                                                        COALESCE(SUM(P.[Total FOB U$]),0) AS TotalFOB,
                                                        COALESCE(SUM(P.[Costo Total U$]),0) AS CostoTotal,
                                                        COALESCE(SUM(P.CIF),0) + COALESCE(SUM(P.Fletes),0) + COALESCE(SUM(P.Seguros),0) AS CIF
                                                 FROM ciMLiquidacionPoliza as P  
                                                 WHERE P.id_empresa = {0} and P.NumeroPoliza = '{1}';

                                                 SELECT TOP (1)
                                                       P.FactorCIF
                                                 FROM ciMLiquidacionPoliza as P  
                                                 WHERE P.id_empresa = {0} and P.NumeroPoliza = '{1}';",
                                                IdEmpresa,
                                                NoPoliza), "MontoTotalFOB")
            teTotalCostoFob.EditValue = ds.Tables(0).Rows(0).Item(0)
            'teTotalFob.EditValue = ds.Tables(0).Rows(0).Item(1)
            teCostoTotal.EditValue = ds.Tables(0).Rows(0).Item(0) + ds.Tables(0).Rows(0).Item(3) 'ds.Tables(0).Rows(0).Item(2)
            ttotalcif.EditValue = ds.Tables(0).Rows(0).Item(3)
            tefactorCIF.EditValue = ds.Tables(1).Rows(0).Item(0)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region
#Region "CargasCombobox"
    Private Sub CargarProductos()
        Dim ds As New DataSet

        '//// Catalogo de Productos////

        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,
                                                    [Codigo Alterno],
                                                    CONCAT([Codigo Alterno],' - ',Descripcion) As Descripcion 
                                            From [dbo].[ciCatalogoEP] Where id_empresa = {0}", IdEmpresa), "CatalogoProducto")
        gluevProducto.Columns.Clear()
        glueProducto.Properties.DataSource = ds.Tables(0)
        glueProducto.Properties.ValueMember = "IdEquipoProducto"
        glueProducto.Properties.DisplayMember = "Descripcion"
        gluevProducto.OptionsView.ColumnAutoWidth = False
        gluevProducto.BestFitColumns()
        glueProducto.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarBodegas()
        Dim ds As New DataSet

        '//// Catalogo de Bodegas////
        ds = objnFG.Consultas(String.Format("Select IdBodega,Descripcion,Ubicacion From ciBodegas Where Activa = 1 And id_empresa = {0};", IdEmpresa), "Bodegas")
        gluevBodega.Columns.Clear()
        glueBodega.Properties.DataSource = ds.Tables(0)
        glueBodega.Properties.ValueMember = "IdBodega"
        glueBodega.Properties.DisplayMember = "Descripcion"
        gluevBodega.OptionsView.ColumnAutoWidth = False
        gluevBodega.BestFitColumns()
        glueBodega.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarProveedor()
        Dim ds As New DataSet

        '//// Catalogo de Proveedor////
        ds = objnFG.Consultas(String.Format("Select cipc.TipoProveedor ,
                                                    cip.[Razon Social],
                                                    cipc.IdTipoProveedor,
                                                    ctp.Descripcion As [Tipo Proveedor],
                                                    ctp.[Cuenta Contable]
                                             From ciProveedoresClasificacion As cipc 
                                             Inner Join ciProveedores As cip On 
                                                cip.id_empresa = cipc.id_empresa And 
                                                cip.IdProveedor = cipc.IdProveedor
                                             Inner Join ciTipoProveedor As ctp On
                                                ctp.id_empresa = cipc.id_empresa And
                                                ctp.IdTipoProveedor = cipc.IdTipoProveedor
                                             Where cipc.id_empresa = {0};", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "TipoProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarCatalogos()
        CargarProductos()
        CargarBodegas()
        CargarProveedor()
    End Sub

    Private Sub dinamicacombo()
        Dim ReferenciaBodegaP As Integer
        Dim ReferenciaProveedor As Integer
        ReferenciaBodegaP = ReferenciaBodegaPoliza(tnpoliza.Text)
        glueBodega.EditValue = ReferenciaBodegaP
        ReferenciaProveedor = ReferenciaBodegaProveedor(tnpoliza.Text)
        glueProveedor.EditValue = ReferenciaProveedor
    End Sub
#End Region
#Region "BusquedaTipoCambio"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFechaingreso.EditValue = IIf(deFechaingreso.EditValue = Nothing, Now, deFechaingreso.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaingreso.EditValue), "0000"), Format(Month(deFechaingreso.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaingreso.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub deFechaingreso_Validating(sender As Object, e As CancelEventArgs) Handles deFechaingreso.Validating
        tTC.Text = BuscarTC()

        If Val(tTC.Text) = 0 Or tTC.Text = vbNullString Then
            MsgBox("La tasa de cambio no ha sido registrada para esta fecha", vbOKOnly, "Advertencia")
            CargarAP()
            xtcPestañas.SelectedTabPageIndex = 0
        End If
    End Sub

#End Region
#Region "Controles"
    Private Sub ControlesObjeto()
        objeMlqPoliza.IdEmpresa = IdEmpresa
        objeMlqPoliza.IdDMPoliza = Val(tIdDMPoliza.EditValue)
        objeMlqPoliza.FechaIngreso = deFechaingreso.Text
        objeMlqPoliza.FechaEmision = defechaemision.Text
        objeMlqPoliza.NumeroPoliza = tnpoliza.Text
        objeMlqPoliza.REFFACTURA = tReferenciaFactura.Text 'ok
        objeMlqPoliza.IdCompra = tIdCompra.Text
        objeMlqPoliza.CostoUnitario = tcostounitario.EditValue 'ok
        objeMlqPoliza.CostoFOB = tcostoFOB.EditValue 'ok
        objeMlqPoliza.CIF = tCIF.EditValue
        objeMlqPoliza.TotalFOB = ttotalFOB.EditValue
        objeMlqPoliza.CostoTotal = tcostototal.EditValue
        objeMlqPoliza.CostoUnitarioU = (Val(teCostoTotal.EditValue) / Val(tcantidad.EditValue)) 'tcostount.EditValue
        objeMlqPoliza.IdProducto = glueProducto.EditValue.ToString
        objeMlqPoliza.IdBodega = glueBodega.EditValue
        objeMlqPoliza.IdProveedor = glueProveedor.EditValue
        objeMlqPoliza.Cantidad = tcantidad.EditValue 'ok
        objeMlqPoliza.Seguros = tseguros.EditValue 'ok
        objeMlqPoliza.Fletes = tfletes.EditValue 'ok
        objeMlqPoliza.TC = BuscarTC()
        objeMlqPoliza.Uc = Usuario
        objeMlqPoliza.Um = Usuario
        objeMlqPoliza.FactorCIF = 0

        'If tefactorCIF.Text = "" Then
        '    tefactorCIF.Text = 0.00
        'Else
        '    objeMlqPoliza.FactorCIF = tefactorCIF.Text
        'End If
    End Sub

    Private Sub Controles()
        objeMlqPoliza.IdEmpresa = IdEmpresa
        If tctotalPoliza.Text = "NaN" Then
            objeMlqPoliza.TotalPoliza = 0.00
        Else
            objeMlqPoliza.TotalPoliza = Convert.ToDecimal(tctotalPoliza.Text)
        End If
        objeMlqPoliza.NumeroPoliza = tnpoliza.Text
        objeMlqPoliza.Seguros = tseguros.Text
        objeMlqPoliza.Fletes = tfletes.Text
    End Sub
#End Region
#Region "Totales"

    Private Function MontoSeguroFlete() As Decimal
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("   SELECT COALESCE(SUM(cc.Seguros),0) + COALESCE(SUM(cc.Fletes), 0) 
                                                FROM ciMLiquidacionPoliza  as cc 
                                                WHERE cc.id_empresa = {0} AND 
                                                cc.NumeroPoliza ='{1}'", IdEmpresa, tnpoliza.Text), "MontoSeguroflete")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function


    Private Function MontoTotalPoliza() As Decimal
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("   SELECT COALESCE(SUM(DebeU$),0) AS Monto 
                                                FROM faComprasDetalle  
                                                WHERE id_empresa = {0} AND 
                                                NumeroPoliza ='{1}' AND
                                                IdTipoPoliza <> 0;", IdEmpresa, tnpoliza.Text), "MontoTotalPoliza")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function TotalPoliza() As Decimal
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("   SELECT isnull (SUM (G.DebeU$)/ SUM(MP.[Costo FOB]),0)  AS Resultado
                                                FROM ciMLiquidacionPoliza AS MP 
                                                INNER JOIN faComprasDetalle AS G 
                                                ON MP.id_empresa = G.id_empresa  
                                                WHERE MP.id_empresa = {0}", IdEmpresa), "TotalPoliza")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function TotalSeguros() As Decimal
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("   SELECT isnull (SUM (G.DebeU$),0) AS Seguros 
                                                FROM  faComprasDetalle as G
                                                INNER JOIN ciMLiquidacionPoliza AS MLP 
                                                ON MLP.id_empresa = G.id_empresa  
                                                WHERE MLP.id_empresa = {0} AND G.IdTipoGastosP = 4", IdEmpresa), "Seguros")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function TotalTiposPolizas()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("   SELECT COALESCE(SUM(fcd.[DebeU$]),0)
                                                FROM faCompras AS fc 
                                                INNER JOIN faComprasDetalle AS fcd ON 
		                                        fcd.id_empresa = fc.id_empresa AND 
		                                        fcd.IdCompra = fc.IdCompra
                                                WHERE MP.id_empresa = {0} AND 
                                                MP.NumeroPoliza ='{1}' and fcd.IdTipoPoliza <> 0  AND fc.Contabilizado = 1  ", IdEmpresa, tnpoliza.Text), "MontoTipoPoliza")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function


    Private Sub TOTALES()
        Dim resultado2 As Decimal
        Dim Subresultado As Decimal
        Dim resultado As Decimal


        resultado2 = MontoTotalPoliza()
        Subresultado = Val(tseguros.Text) + Val(tfletes.Text)
        resultado = resultado2 + Subresultado
        tmontopoliza.Text = resultado

        Dim resultado3 As String
        resultado3 = MontoTotalFOB()
        ttotalcostoFOB.Text = resultado3

        Dim resultado4 As String
        If tctotalPoliza.Text = "" Then
            tctotalPoliza.Text = 0.00
        Else
            resultado4 = tmontopoliza.Text / ttotalcostoFOB.Text
            tctotalPoliza.Text = resultado4
        End If
    End Sub

    Private Sub cargastotales()
        Dim resultadoCFOB As String
        resultadoCFOB = MontoCostoTotalFOB(tnpoliza.Text)
        teTotalCostoFob.Text = resultadoCFOB

        Dim resultadoCIF As String
        resultadoCIF = MontoCostoTotalCIF(tnpoliza.Text)
        teTotalCIF.Text = resultadoCIF

        'Dim resultadoTOTALFOB As String
        'resultadoTOTALFOB = MontoCostoTOTALFOBU(tnpoliza.Text)
        'teTotalFob.Text = resultadoTOTALFOB

        Dim resultadoCOSTOTOTAL As String
        resultadoCOSTOTOTAL = MontoCostoTOTALU(tnpoliza.Text)
        teCostoTotal.Text = resultadoCOSTOTOTAL

        Dim resultadoTOTALSEGUROS As String
        resultadoTOTALSEGUROS = MontoTOTALSEGUROS(tnpoliza.Text)
        ttotalseguros.Text = resultadoTOTALSEGUROS

        Dim resultadoTOTALFLETES As String
        resultadoTOTALFLETES = MontoTOTALFLETES(tnpoliza.Text)
        ttotalfletes.Text = resultadoTOTALFLETES


        '/// OPERACION RESULTADO FINAL TOTAL POLIZA = FLETES +  SEGUROS + MONTOPOLIZA'

        Dim resultadoTOTALPOLIZA As String
        Dim sumafleteseguro As String
        Dim resultadofinal As String
        Dim totalfletes As Decimal
        Dim totalseguros As Decimal
        Dim promedio As String

        totalfletes = ttotalfletes.Text
        totalseguros = ttotalseguros.Text
        resultadoTOTALPOLIZA = MontoTOTALPOLIZA(tnpoliza.Text)
        tmontopoliza.Text = resultadoTOTALPOLIZA
        sumafleteseguro = Val(totalseguros) + Val(totalfletes)
        resultadofinal = Val(sumafleteseguro) + Val(tmontopoliza.Text)
        ttotalcif.Text = resultadofinal
        promedio = ttotalcif.Text / teTotalCostoFob.Text
        tefactorCIF.Text = promedio
    End Sub

    Private Function MontoTotalFOB() As Decimal
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM([Costo FOB]),0) AS CostoFOB   
                                             FROM ciMLiquidacionPoliza  
                                             WHERE id_empresa = {0} AND NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTotalFOB")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function ValidarPolizas() As Integer
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT fc.Pagada 
                                             FROM faCompras  as fc
                                             INNER JOIN faComprasDetalle AS fcd ON 
                                                fc.id_empresa = fcd.id_empresa AND 
                                                fc.IdCompra = fcd.IdCompra
                                             WHERE fc.id_empresa = {0} AND fcd.NumeroPoliza = '{1}' 
                                             AND CONVERT(varchar,fc.[Fecha Emision],103) = '{2}' AND 
                                             fc.Poliza = 1 And fc.Pagada = 1 OR FC.Pagada = 0 ", IdEmpresa, tenumeropoliza.Text, dtpfechaemision.Text), "ValidarPolizas")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoCostoTotalFOB(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(P.[Costo FOB]),0) AS CostoFOB   
                                             FROM ciMLiquidacionPoliza as P  
                                             WHERE P.id_empresa = {0} and P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTotalFOB")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoCostoTotalCIF(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(P.CIF),0) AS CIF   
                                             FROM ciMLiquidacionPoliza AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTotalCIF")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoCostoTOTALFOBU(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(P.[Total FOB U$]),0)  AS [Total FOB U$]  
                                             FROM ciMLiquidacionPoliza AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "TotalFOBU$")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoCostoTOTALU(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(P.[Costo Total U$]),0) AS [Costo Total U$]  
                                             FROM ciMLiquidacionPoliza AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "CostoTotalU$")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoTOTALPOLIZA(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(DebeU$),0) AS Monto  
                                             FROM faComprasDetalle AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTOTALPOLIZA")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoTOTALCIF(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(fcd.[DebeU$]),0) 
                                             FROM faCompras  AS fc
                                             INNER JOIN faComprasDetalle AS fcd
                                             ON fcd.id_empresa = fc.id_empresa AND fcd.IdCompra = fc.IdCompra
                                             WHERE fcd.id_empresa = {0} AND fcd.NumeroPoliza = '{1}' and                        fcd.IdTipoPoliza <> 0 AND  fc.Fecha <= fc.[Fecha Emision] ", IdEmpresa, tnpoliza.Text), "MontoTOTALPOLIZA")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoFactorCIF(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(ROUND(CIF,2)),0) AS CIF  
                                             FROM ciMLiquidacionPoliza AS P 
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTOTALPOLIZA")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoTOTALSEGUROS(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(Seguros),0) AS Seguros  
                                             FROM ciMLiquidacionPoliza AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTOTALPOLIZA")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function MontoTOTALFLETES(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT COALESCE(SUM(Fletes),0) AS Fletes  
                                             FROM ciMLiquidacionPoliza AS P  
                                             WHERE P.id_empresa = {0} AND P.NumeroPoliza = '{1}'", IdEmpresa, tnpoliza.Text), "MontoTOTALPOLIZA")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

#End Region
#Region "Referencias"
    Private Function ReferenciaCompra() As String
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT DISTINCT IdCompra 
                                             FROM faComprasDetalle 
                                             WHERE id_empresa = {0} AND NumeroPoliza = '{1}' GROUP BY IdCompra", IdEmpresa, tnpoliza.Text), "ReferenciaFactura")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function ReferenciaBodegaPoliza(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT DISTINCT Q1.IdBodega 
                                             FROM  ciMLiquidacionPoliza AS Q1  
                                             INNER JOIN ciBodegas AS BOD 
                                               ON BOD.id_empresa = Q1.id_empresa AND BOD.IdBodega = Q1.IdBodega 
                                             WHERE Q1.id_empresa = {0} AND Q1.NumeroPoliza = '{1}'", IdEmpresa, NumeroPoliza), "ReferenciaBodega")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function ReferenciaBodegaProveedor(ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT DISTINCT Q1.IdProveedor 
                                            FROM  ciMLiquidacionPoliza AS Q1 
                                            INNER JOIN ciProveedores AS PROV 
                                            ON PROV.id_empresa = Q1.id_empresa AND PROV.IdProveedor = Q1.IdProveedor 
                                            INNER JOIN ciProveedoresClasificacion AS cipc 
                                            ON cipc.id_empresa = Q1.id_empresa AND cipc.TipoProveedor  = Q1.IdProveedor   
                                            WHERE Q1.id_empresa = {0} AND Q1.NumeroPoliza = '{1}'", IdEmpresa, NumeroPoliza), "ReferenciaBodega")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function
#End Region
#Region "Habilitar_Deshabilitar"
    Private Sub Deshabilitado()
        deFechaingreso.Enabled = False
        defechaemision.Enabled = False
        tnpoliza.Enabled = False
        glueProducto.Enabled = False
        glueProveedor.Enabled = False
        glueBodega.Enabled = False
        tcantidad.Enabled = False
        tcostoFOB.Enabled = False
        tCIF.Enabled = False
        tReferenciaFactura.Enabled = False
        'btncalcular.Enabled = True
        tmonto.Enabled = False
    End Sub
    Private Sub Habilitar()
        deFechaingreso.Enabled = True
        defechaemision.Enabled = True
        tnpoliza.Enabled = True
        glueProducto.Enabled = True
        glueBodega.Enabled = True
        glueProveedor.Enabled = True
        tcantidad.Enabled = True
        tcostoFOB.Enabled = True
        tReferenciaFactura.Enabled = True
        tcostounitario.Enabled = False

        tfletes.Enabled = True
        tseguros.Enabled = True
        BtnProducto.Enabled = True
        'btncalcular.Enabled = True
        tmonto.Enabled = True
        gcMaestro.Enabled = True
        gcdetallemonto.Enabled = True
    End Sub

#End Region
#Region "glueProveedor"
    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs)
        CargarProveedor()
    End Sub

    Private Sub glueProveedor_Popup_1(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
#End Region
#Region "glueProducto"

    Private Sub glueProducto_Popup(sender As Object, e As EventArgs) Handles glueProducto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProducto_Enter(sender As Object, e As EventArgs) Handles glueProducto.Enter
        CargarProductos()
    End Sub
#End Region
#Region "BuscarProveedor"
    Private Sub BuscarProveedor()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT cip.IdProveedor ,cip.[Razon Social] 
                                             From faCompras as faa
                                             Inner join ciProveedoresClasificacion as cipc on cipc.id_empresa = faa.id_empresa and cipc.TipoProveedor = faa.IdProveedor 
                                             Inner Join ciProveedores as cip on cip.id_empresa = cipc.id_empresa And cip.IdProveedor = cipc.IdProveedor 
                                             Where faa.id_empresa = {0} group by cip.IdProveedor,cip.[Razon Social];", IdEmpresa), "ProveedorES")
        gluevproveedores.Columns.Clear()
        glueProveedores.Properties.DataSource = ds.Tables(0)
        glueProveedores.Properties.ValueMember = "IdProveedor"
        glueProveedores.Properties.DisplayMember = "Razon Social"
        gluevproveedores.OptionsView.ColumnAutoWidth = False
        gluevproveedores.BestFitColumns()
        glueProveedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub
#End Region

    Public Overridable Property ShowChildrenInGroupPanel As Boolean
    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs)
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs)
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueBodegaM_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded_1(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub BtnProducto_Click(sender As Object, e As EventArgs) Handles BtnProducto.Click
        Dim Bodega As Form = New xfCatalogoBodegas()
        Bodega.ShowDialog()
    End Sub

    Private Sub gcdatos1_Click(sender As Object, e As EventArgs) Handles gcdatos1.Click
        tnpoliza.Text = gvdatos1.GetFocusedRowCellValue("Poliza")
        tIdDMPoliza.Text = gvdatos1.GetFocusedRowCellValue("IdDMPoliza")
        'tsEmpresa.Text = gvdatos1.GetFocusedRowCellValue("id_empresa")
        deFechaingreso.Text = gvdatos1.GetFocusedRowCellValue("FechaIngreso")
        defechaemision.Text = gvdatos1.GetFocusedRowCellValue("FechaEmision")
        tIdCompra.Text = gvdatos1.GetFocusedRowCellValue("IdCompra")
        glueProducto.EditValue = gvdatos1.GetFocusedRowCellValue("IdProducto")
        glueBodega.EditValue = gvdatos1.GetFocusedRowCellValue("IdBodega")
        glueProveedor.EditValue = gvdatos1.GetFocusedRowCellValue("TipoProveedor")
        tcantidad.Text = gvdatos1.GetFocusedRowCellValue("Cantidad")
        tReferenciaFactura.Text = gvdatos1.GetFocusedRowCellValue("Factura")
        tcostounitario.Text = gvdatos1.GetFocusedRowCellValue("Costo Unitario")
        tcostoFOB.Text = gvdatos1.GetFocusedRowCellValue("Costo FOB")
        tCIF.Text = gvdatos1.GetFocusedRowCellValue("CIF")
        ttotalFOB.Text = gvdatos1.GetFocusedRowCellValue("Total FOB U$")
        tcostototal.Text = gvdatos1.GetFocusedRowCellValue("Costo Total U$")
        tcostount.Text = gvdatos1.GetFocusedRowCellValue("Costo Unitario U$")
        tfletes.Text = gvdatos1.GetFocusedRowCellValue("Fletes")
        tseguros.Text = gvdatos1.GetFocusedRowCellValue("Seguros")
        tTC.Text = gvdatos1.GetFocusedRowCellValue("TC")
        glueProducto.Enabled = False
        glueProveedor.Enabled = False
        glueBodega.Enabled = False

        tcostoFOB.Enabled = True
        tcantidad.Enabled = True
        tReferenciaFactura.Enabled = True
        tcostounitario.Enabled = False
        tseguros.Enabled = True
        tfletes.Enabled = True
        defechaemision.Enabled = True
        deFechaingreso.Enabled = True

        wuiBotonesAcciones.Buttons(0).Properties.Enabled = True
        wuiBotonesAcciones.Buttons(1).Properties.Enabled = True
        wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
        wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
        wuiBotonesAcciones.Buttons(4).Properties.Enabled = True
    End Sub

    Private Sub btnproveedor_Click(sender As Object, e As EventArgs) Handles btnproveedor.Click
        Dim Proveedor As Form = New xfCatalogoProveedores()
        Proveedor.ShowDialog()
    End Sub


    Private Sub gcRegistros_DoubleClick_1(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick

        Dim ds As New DataSet
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("FechaIngreso")), Month(gvRegistros.GetFocusedRowCellValue("FechaIngreso"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizada") = True Then
                MsgBox("Esta Poliza no puede ser modificado porque puede estar Aplicada o Contabilizada")
                Exit Sub
            End If

            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 1
            CargarCatalogos()

            'tsEmpresa.Text = gvRegistros.GetFocusedRowCellValue("id_empresa")
            tIdDMPoliza.Text = gvRegistros.GetFocusedRowCellValue("IdDMPoliza")
            tnpoliza.Text = gvRegistros.GetFocusedRowCellValue("NumeroPoliza")
            tcantidad.Text = gvRegistros.GetFocusedRowCellValue("Cantidad")
            tReferenciaFactura.Text = gvRegistros.GetFocusedRowCellValue("REFFACTURA")
            tCIF.Text = gvRegistros.GetFocusedRowCellValue("CIF")
            tcostoFOB.Text = gvRegistros.GetFocusedRowCellValue("Costo FOB")
            tIdCompra.Text = gvRegistros.GetFocusedRowCellValue("IdCompra")
            deFechaingreso.Text = gvRegistros.GetFocusedRowCellValue("FechaIngreso")
            defechaemision.Text = gvRegistros.GetFocusedRowCellValue("FechaEmision")
            tcostototal.Text = gvRegistros.GetFocusedRowCellValue("Costo Total U$")
            tcostount.Text = gvRegistros.GetFocusedRowCellValue("Costo Unitario U$")
            ttotalFOB.Text = gvRegistros.GetFocusedRowCellValue("Total FOB U$")
            tcostounitario.Text = gvRegistros.GetFocusedRowCellValue("Costo Unitario")
            glueProducto.EditValue = gvRegistros.GetFocusedRowCellValue("IdProducto")
            glueBodega.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
            glueProveedor.EditValue = gvRegistros.GetFocusedRowCellValue("TipoProveedor")
            tTC.Text = gvRegistros.GetFocusedRowCellValue("TC")
            tfletes.Text = gvRegistros.GetFocusedRowCellValue("Fletes")
            tseguros.Text = gvRegistros.GetFocusedRowCellValue("Seguros")
            gcMaestro.Enabled = True
            BtnProducto.Enabled = True
            'btncalcular.Enabled = True
            glueProducto.Enabled = False
            glueProveedor.Enabled = False
            glueBodega.Enabled = False
            tReferenciaFactura.Enabled = True
            ttotalFOB.Enabled = True
            tcostount.Enabled = True
            tcostounitario.Enabled = False
            deFechaingreso.Enabled = True
            defechaemision.Enabled = True
            tcostoFOB.Enabled = True
            tCIF.Enabled = True
            tseguros.Enabled = True
            tfletes.Enabled = True
            tcantidad.Enabled = True
            tmonto.Enabled = True
            CargarTotales(gvRegistros.GetFocusedRowCellValue("NumeroPoliza"))
            CargarDetalle(gvRegistros.GetFocusedRowCellValue("NumeroPoliza"))
            'CargarDetalleMontoPolizas(tsEmpresa.Text)
            'cargastotales()
            gcDatos.Enabled = True

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueProveedores_Enter(sender As Object, e As EventArgs) Handles glueProveedores.Enter
        BuscarProveedor()
    End Sub

    Private Sub gcRegistros_Click(sender As Object, e As EventArgs) Handles gcRegistros.Click
        tenumeropoliza.Text = gvRegistros.GetFocusedRowCellValue("NumeroPoliza")
        'tsEmpresa.Text = gvRegistros.GetFocusedRowCellValue("id_empresa")
        'deFI.Text = gvRegistros.GetFocusedRowCellValue("FechaIngreso")
        'dtpfechaemision.Text = gvRegistros.GetFocusedRowCellValue("FechaEmision")
    End Sub

    Private Sub CargarDatosDetalleTipoPoliza(ByVal IdEmpresa As Integer, ByVal NumeroPoliza As String)

        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT CD.IdCompra ,
                                                    CD.[Fecha Emision],
                                                    CD.NumeroPoliza,
                                                    TP.Descripcion as TipoPoliza,
                                                    CD.DebeU$ AS Monto  
                                                    FROM faComprasDetalle AS CD 
                                                    INNER JOIN ciTipoGastosPoliza AS TP 
                                                    ON TP.id_empresa = CD.id_empresa AND CD.IdTipoPoliza = TP.Id 
                                                    WHERE CD.id_empresa = {0} AND CD.NumeroPoliza = '{1}' AND CD.IdTipoPoliza <> '' AND CD.NumeroPoliza <> '' AND CD.IdTipoPoliza <> '0' AND CD.NumeroPoliza <> '0' ", IdEmpresa, NumeroPoliza), "DetalleTipoGastosPoliza")

        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("IdCompra").Visible = False
        gvDatos.Columns.Item("Fecha Emision").Visible = False
        gvDatos.Columns.Item("NumeroPoliza").Visible = False
        gvDatos.Columns.Item("TipoPoliza").Visible = True
        gvDatos.Columns.Item("TipoPoliza").Width = 200
        gvDatos.Columns.Item("Monto").Summary.Add(Data.SummaryItemType.Sum, "Monto", "{0:n2}")
    End Sub
    Private Sub ControlesGastosPoliza()
        objeDGastosPoliza.IdEmpresa = IdEmpresa
        objeDGastosPoliza.NumeroPoliza = tnpoliza.Text
        objeDGastosPoliza.Monto = tmonto.Text
        objeDGastosPoliza.Uc = Usuario
        objeDGastosPoliza.Um = Usuario
    End Sub

    Private Sub tnpoliza_KeyDown(sender As Object, e As KeyEventArgs) Handles tnpoliza.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter : SendKeys.Send("{TAB}") : e.SuppressKeyPress = True
                ControlesObjeto()
                CargarDatosDetalleTipoPoliza(IdEmpresa, tnpoliza.Text)
                objeMlqPoliza.NumeroPoliza = tnpoliza.Text
                cargastotales()
        End Select
    End Sub


    Private Sub btnbodega_Click(sender As Object, e As EventArgs) Handles btnbodega.Click
        Dim Producto As Form = New xfCatalogoProductos()
        Producto.ShowDialog()
    End Sub


    Sub MoverValor()
        xfConsultasMontos.tenumeropolizas.Text = tnpoliza.Text
    End Sub
    Public Shared Montos As New xfConsultasMontos()

    Private Sub btndetallemontos_Click(sender As Object, e As EventArgs) Handles btndetallemontos.Click
        NPoliza = tnpoliza.Text
        Dim Montos As New xfConsultasMontos()
        Montos.FechaIngreso = deFechaingreso.EditValue
        Montos.ShowDialog()
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Limpiar()

                    teTotalCostoFob.Text = "0.00"
                    'teTotalFob.Text = "0.00"
                    teCostoTotal.Text = "0.00"
                    ttotalcif.Text = "0.00"
                    tefactorCIF.Text = "0.00"
                    tnpoliza.Text = String.Empty

                    Deshabilitado()
                    gvdatos1.Columns.Clear()
                    xtcPestañas.SelectedTabPageIndex = 0
                    gvRegistros.ExpandAllGroups()
                    ResultadoConsulta()
                Case "Añadir"
                    limpiador()
                    glueProveedor.Enabled = True
                    deFechaingreso.Enabled = True
                    defechaemision.Enabled = True
                    tcostounitario.Text = "0.00"
                    glueProducto.Enabled = True
                    glueBodega.Enabled = False
                    dinamicacombo()
                    tnpoliza.Enabled = True
                    'btncalcular.Enabled = True
                    wuiBotonesAcciones.Buttons(0).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(1).Properties.Enabled = True
                    wuiBotonesAcciones.Buttons(2).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(3).Properties.Enabled = False
                    wuiBotonesAcciones.Buttons(4).Properties.Enabled = False
                    tIdDMPoliza.EditValue = 0
                    gcdatos1.Enabled = True

                Case "Borrar Detalle"
                    Try
                        If MsgBox("¿Esta Seguro de Eliminar el registro seleccionado : " & gvdatos1.GetFocusedRowCellValue("IdDMPoliza"), vbYesNo, "Por favor elija Si o No para Continuar") = vbYes Then
                            objnMlqPoliza.SPDELETEPOLIZA(IdEmpresa, gvdatos1.GetFocusedRowCellValue("IdDMPoliza"), gvdatos1.GetFocusedRowCellValue("Poliza"))
                            'TOTALES()
                            'CargarPolizaDetalle(objeMlqPoliza.NumeroPoliza)
                            'calcular()
                            CargarTotales(tnpoliza.Text)
                            CargarPolizaDetalle(tnpoliza.Text)
                            tIdDMPoliza.EditValue = 0
                            glueProducto.EditValue = -1
                            glueProveedor.EditValue = -1
                            glueBodega.EditValue = -1
                            tcostoFOB.Text = 0.00
                            tcantidad.Text = 0.00
                            tReferenciaFactura.Text = String.Empty
                            tseguros.Text = 0.00
                            tfletes.Text = 0.00
                            tcostounitario.Text = 0.00
                            tTC.Text = 0.00
                            deFechaingreso.Text = String.Empty
                            defechaemision.Text = String.Empty
                            'cargastotales()
                            'ResultadoConsulta()
                        Else
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cambiar Producto"
                    Try
                        Dim fCambiaProducto As New xfCambiarProductoPoliza

                        fCambiaProducto.Linea = gvdatos1.GetFocusedRowCellValue("IdDMPoliza")
                        fCambiaProducto.Producto = gvdatos1.GetFocusedRowCellValue("IdProducto")
                        fCambiaProducto.NombreProducto = gvdatos1.GetFocusedRowCellValue("Producto")
                        fCambiaProducto.IdProveedor = glueProveedor.EditValue
                        fCambiaProducto.Proveedor = gvdatos1.GetFocusedRowCellValue("Razon Social")
                        fCambiaProducto.Poliza = gvdatos1.GetFocusedRowCellValue("Poliza")

                        fCambiaProducto.ShowDialog()
                        CargarTotales(tnpoliza.Text)
                        CargarPolizaDetalle(tnpoliza.Text)
                        tIdDMPoliza.EditValue = 0
                        glueProducto.EditValue = -1
                        glueProveedor.EditValue = -1
                        glueBodega.EditValue = -1
                        tcostoFOB.Text = 0.00
                        tcantidad.Text = 0.00
                        tReferenciaFactura.Text = String.Empty
                        tseguros.Text = 0.00
                        tfletes.Text = 0.00
                        tcostounitario.Text = 0.00
                        tTC.Text = 0.00
                        deFechaingreso.Text = String.Empty
                        defechaemision.Text = String.Empty
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Guardar"
                    Try
                        If Validar() Then
                            tcostounitario.EditValue = Val(tcostoFOB.EditValue) / Val(tcantidad.EditValue)
                            ControlesObjeto()
                            objnMlqPoliza.abciMLiquidacionPoliza(objeMlqPoliza)
                            CargarTotales(objeMlqPoliza.NumeroPoliza)
                            tefactorCIF.EditValue = objeMlqPoliza.FactorCIF
                            CargarPolizaDetalle(objeMlqPoliza.NumeroPoliza)
                            Controles()
                            limpiador()
                            Deshabilitado()
                            Opcion = String.Empty
                            gvRegistros.ExpandAllGroups()
                            tfletes.Text = "0.00"
                            tseguros.Text = "0.00"
                            tcostounitario.Text = "0.00"
                            gcdatos1.Enabled = True
                            tcostounitario.Enabled = False

                            wuiBotonesAcciones.Buttons(0).Properties.Enabled = True
                            wuiBotonesAcciones.Buttons(1).Properties.Enabled = False
                            wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
                            wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
                            wuiBotonesAcciones.Buttons(4).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class