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
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfEntradasInv
    Dim objnFG As New nFuncionesGenerales
    Dim objeEnt As New eEntradas
    Dim objeEntD As New eEntradasDetalle
    Dim objnEnt As New nEntradas

    Dim Crear As Boolean = False
    Dim Moneda As String = String.Empty
    Dim TC As Double

    Dim bER As Boolean

    Dim BodegaRegalia As Integer

    Private Sub CargarAP()
        ModuloAccesado = 7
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
														DELETE FROM ciEntradas 
														WHERE id_empresa = {2} and IdEntrada NOT IN (SELECT IdEntrada FROM ciEntradasDetalle Where id_empresa = {2});
                                                        
                                                        Select  Q1.IdEntrada,
                                                                Q1.Contabilizada,
                                                                Q1.IdAsientoContable As [Id Asiento Contable],
                                                                COALESCE(Q1.IdCompra,'0') AS IdCompra,
                                                                Q1.Fecha,
                                                                Q1.[Numero Referencia],
                                                                Q1.[Fecha Factura],
                                                                Q1.Aplicada,
                                                                Q1.[Orden Compra],
                                                                Q1.[Recibido Por],
                                                                Q1.IdBodega,
                                                                Q1.Descripcion,
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q1.[Retencion IR],
                                                                Q1.[Retencion Alcaldia],
                                                                Q1.Moneda,
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then Q1.[Sub Total] 
                                                                    Else 0 
                                                                End As [Sub Total C$],
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then Q1.Descuento 
                                                                    Else 0 
                                                                End As [Descuento C$],
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then Q1.IVA 
                                                                    Else 0 
                                                                End As [IVA C$],
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then Q1.[Total Entrada] 
                                                                    Else 0 
                                                                End As [Total Entrada C$],
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then COALESCE(Q1.[Monto Retencion IR],0) 
                                                                    Else 0 
                                                                End As [Retencion IR C$],
                                                                Case When Q1.Moneda = 'C$' 
                                                                    Then COALESCE(Q1.[Monto Retencion Alcaldia],0) 
                                                                    Else 0 
                                                                End As [Retencion Alcaldia C$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then Q1.[Sub Total USD$] 
                                                                    Else 0 
                                                                End As [Sub Total USD$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then Q1.[Descuento USD$] 
                                                                    Else 0 
                                                                End As [Descuento USD$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then Q1.[IVA USD$] 
                                                                    Else 0 
                                                                End As [IVA USD$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then Q1.[Total Entrada USD$] 
                                                                    Else 0 
                                                                End As [Total Entrada USD$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then COALESCE(Q1.[Monto Retencion IR USD$],0) 
                                                                    Else 0 
                                                                End As [Retencion IR USD$],
                                                                Case When Q1.Moneda = 'USD$' 
                                                                    Then COALESCE(Q1.[Monto Retencion Alcaldia USD$],0) 
                                                                    Else 0 
                                                                End As [Retencion Alcaldia USD$],
                                                                Q1.[Contacto Compra],
                                                                Q1.[Tipo Entrada],
                                                                Q1.Credito,
                                                                Q1.[Dias Credito],
                                                                Coalesce(Q1.IdPago,0) As IdPago,
                                                                Q1.[Cuenta Contable],
                                                                Q4.Descripcion As [Nombre Cuenta Contable],
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        From ciEntradas As Q1 
                                                        Left Outer Join cCatalogoContable As Q4 On
                                                            Q4.id_empresa = Q1.id_empresa And
                                                            Q4.Cuenta = Q1.[Cuenta Contable]
                                                        Inner Join ciProveedoresClasificacion As Q3 On 
                                                            Q3.id_empresa = Q1.id_empresa And 
                                                            Q3.TipoProveedor = Q1.IdProveedor
                                                        Inner Join ciProveedores As Q2 On 
                                                            Q2.IdProveedor = Q3.IdProveedor And 
                                                            Q2.id_empresa = Q3.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' and Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Entradas")
            If dsm.Tables("Entradas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdEntrada,
                                                                    Q1.Id as Codigo,
                                                                    Q1.[Codigo Alterno],
                                                                    Q1.Linea,
                                                                    Q1.[Unidad Medida],
                                                                    Q2.Descripcion,
                                                                    Q1.Cantidad,
                                                                    Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                    Case When Q3.Moneda = 'C$' 
                                                                        Then Q1.Costo 
                                                                        Else 0 
                                                                    End As [Costo C$],
                                                                    Case When Q3.Moneda = 'C$' 
                                                                        Then Q1.[Sub Total Detalle] 
                                                                        Else 0 
                                                                    End As [Sub Total Detalle C$],
                                                                    Q1.[Descuento Porcentaje],
                                                                    Q1.[Excento IVA],
                                                                    Case When Q3.Moneda = 'C$' 
                                                                        Then Q1.[Descuento Valor] 
                                                                        Else 0 
                                                                    End As [Descuento Valor C$],
                                                                    Case When Q3.Moneda = 'C$' 
                                                                        Then Q1.[Total Entrada] 
                                                                        Else 0 
                                                                    End As [Total Entrada C$],
                                                                    Case When Q3.Moneda = 'USD$' 
                                                                        Then Q1.[Costo USD$] 
                                                                        Else 0 
                                                                    End As [Costo USD$],
                                                                    Case When Q3.Moneda = 'USD$' 
                                                                        Then Q1.[Sub Total Detalle USD$] 
                                                                        Else 0 
                                                                    End As [Sub Total Detalle USD$],
                                                                    Case When Q3.Moneda = 'USD$' 
                                                                        Then Q1.[Descuento Valor USD$] 
                                                                        Else 0 
                                                                    End As [Descuento Valor USD$],
                                                                    Case When Q3.Moneda = 'USD$' 
                                                                        Then Q1.[Total Entrada USD$] 
                                                                        Else 0 
                                                                    End As [Total Entrada USD$],
                                                                    Q1.Aplicada,
                                                                    Q1.IdBodega 
                                                            From ciEntradasDetalle As Q1
                                                            Inner Join ciCatalogoEP Q2 on Q1.Id = Q2.IdEquipoProducto And Q1.id_empresa = Q2.id_empresa
                                                            Inner Join ciEntradas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdEntrada = Q3.IdEntrada
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "EntradasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Entradas").Columns("IdEntrada"), dsm.Tables("EntradasDetalle").Columns("IdEntrada"), False)
                gcRegistros.DataSource = dsm.Tables("Entradas")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento C$").Summary.Add(Data.SummaryItemType.Sum, "Descuento C$", "{0:n2}")
                gvRegistros.Columns.Item("IVA C$").Summary.Add(Data.SummaryItemType.Sum, "IVA C$", "{0:n2}")
                gvRegistros.Columns.Item("Total Entrada C$").Summary.Add(Data.SummaryItemType.Sum, "Total Entrada C$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Descuento USD$").Summary.Add(Data.SummaryItemType.Sum, "Descuento USD$", "{0:n2}")
                gvRegistros.Columns.Item("IVA USD$").Summary.Add(Data.SummaryItemType.Sum, "IVA USD$", "{0:n2}")
                gvRegistros.Columns.Item("Total Entrada USD$").Summary.Add(Data.SummaryItemType.Sum, "Total Entrada USD$", "{0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Format(Now, "yyyy/MM/dd")
            tDescripcion.Text = String.Empty
            tReferencia.Text = String.Empty
            glueProveedor.EditValue = -1
            cbTipoEntrada.EditValue = vbNullString
            tContactoC.Text = String.Empty
            ceActivo.Checked = False
            tDCredito.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            tSubTotal.Text = String.Empty
            tTotalDescuento.Text = String.Empty
            tIVA.Text = String.Empty
            tTotalEntrada.Text = String.Empty
            deFechaFactura.EditValue = Format(Now, "yyyy/MM/dd")
            teOC.Text = String.Empty
            glueBodegaM.EditValue = -1
            glueRIR.EditValue = -1
            glueRAL.EditValue = -1
            teRecibidoPor.Text = String.Empty
            ceRegalias.Checked = False
            teRIR.EditValue = "0.00"
            teRAL.EditValue = "0.00"
            glueCC.EditValue = "-1"
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub xfEntradasInv_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ds As New DataSet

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

        With Me.glueProveedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueRAL.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueRIR.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        ds = objnFG.Consultas(String.Format("Select COALESCE(Count(IdProveedor),0)
                                            From ciProveedores Where id_empresa = {0}", IdEmpresa), "Proveedores")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            MsgBox("No se pueden registrar Entradas porque no hay Proveedores grabados, por favor verifique", vbOKOnly, "Advertencia")
            wuiBotones.Buttons(0).Properties.Enabled = False
            wuiBotones.Buttons(1).Properties.Enabled = False
            wuiBotones.Buttons(2).Properties.Enabled = False
            wuiBotones.Buttons(3).Properties.Enabled = False
            wuiBotones.Buttons(4).Properties.Enabled = False
            wuiBotones.Buttons(5).Properties.Enabled = True
        Else
            wuiBotones.Buttons(0).Properties.Enabled = True
            wuiBotones.Buttons(1).Properties.Enabled = True
            wuiBotones.Buttons(2).Properties.Enabled = True
            wuiBotones.Buttons(3).Properties.Enabled = False
            wuiBotones.Buttons(5).Properties.Enabled = True

            CargarAP()
            Habilitar(True)
            ActualizarAP()
            wuiBotones.Buttons(3).Properties.Enabled = True
        End If
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select     Q1.TipoProveedor,
                                                        Q1.IdTipoProveedor,
                                                        Q3.Descripcion As [Tipo Proveedor],
                                                        Q2.* 
                                            From ciProveedoresClasificacion As Q1
                                            Inner Join ciProveedores As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdProveedor = Q2.IdProveedor
                                            Inner Join ciTipoProveedor As Q3 On Q1.IdTipoProveedor = Q3.IdTipoProveedor And Q1.id_empresa = Q3.id_empresa
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "TipoProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Update ciCatalogoEP 
                                             Set 
                                                [Codigo Alterno] = IdEquipoProducto 
                                             Where id_empresa = {0} And 
                                             ([Codigo Alterno] Is Null Or [Codigo Alterno] = ''); 

                                             Select Q1.[Codigo Alterno],
                                                    Q1.IdEquipoProducto,
                                                    Q1.[Unidad Medida],
                                                    CONCAT(Q1.[Codigo Alterno],' - ',Q1.Descripcion) As Descripcion,
                                                    Q1.IdInventario,
                                                    Q1.IdVenta,
                                                    Q2.Descripcion As Bodega 
							                From ciCatalogoEP As Q1 
							                Inner Join ciBodegas As Q2 On Q1.IdBodegaPermanente = Q2.IdBodega And Q1.id_empresa = Q2.id_empresa 
							                Where   Q1.Activa = 1 
									                And Q1.transaccional = 1 
									                And Q1.IdEquipoProducto NOT IN (
                                                                                        Select ID 
                                                                                        FROM ciEntradasDetalle 
                                                                                        Where id_empresa = {0} And 
                                                                                        Anulada = 0 And 
                                                                                        Aplicada = 1
                                                                                    ) 
									                And Q1.EsActivo = 1 
									                And Q1.id_empresa = {0}
									                And Q1.Servicio = 0
							                UNION 
							                Select  Q1.[Codigo Alterno],
                                                    Q1.IdEquipoProducto,
                                                    Q1.[Unidad Medida],
                                                    CONCAT(Q1.[Codigo Alterno],' - ',Q1.Descripcion) As Descripcion,
                                                    Q1.IdInventario,
                                                    Q1.IdVenta,
                                                    Q2.Descripcion As Bodega 
							                From ciCatalogoEP As Q1 
							                Inner Join ciBodegas as Q2 on 
                                                Q1.IdBodegaPermanente = Q2.IdBodega And 
                                                Q1.id_empresa = Q2.id_empresa 
							                Where Q1.id_empresa = {0} And 
                                            Q1.Activa = 1 And Q1.Transaccional = 1 And 
                                            Q1.EsActivo = 0 And Q1.Servicio = 0", IdEmpresa), "Equipos")
        riglueEquipos.View.Columns.Clear()
        riglueEquipos.DataSource = ds.Tables(0)
        riglueEquipos.ValueMember = "Codigo Alterno"
        riglueEquipos.DisplayMember = "Descripcion"
        riglueEquipos.View.OptionsView.ColumnAutoWidth = False
        rigluevEquipos.BestFitColumns()
        riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup
        rigluevBodegas.OptionsView.ShowAutoFilterRow = True

        ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 and id_empresa = {0};", IdEmpresa), "Bodegas")
        gluevBodegaM.Columns.Clear()
        glueBodegaM.Properties.DataSource = ds.Tables(0)
        glueBodegaM.Properties.ValueMember = "IdBodega"
        glueBodegaM.Properties.DisplayMember = "Descripcion"
        gluevBodegaM.OptionsView.ColumnAutoWidth = False
        gluevBodegaM.BestFitColumns()
        glueBodegaM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From faRetenciones Where Efectuadas = 0 And id_empresa = {0} And (Alcaldia = 0 Or Alcaldia Is Null);", IdEmpresa), "RIR")
        gluevRIR.Columns.Clear()
        glueRIR.Properties.DataSource = ds.Tables(0)
        glueRIR.Properties.ValueMember = "IdRetencion"
        glueRIR.Properties.DisplayMember = "Descripcion"
        gluevRIR.OptionsView.ColumnAutoWidth = False
        gluevRIR.BestFitColumns()
        glueRIR.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From faRetenciones Where Efectuadas = 0 and id_empresa = {0} And Alcaldia = 1;", IdEmpresa), "RIL")
        gluevRAL.Columns.Clear()
        glueRAL.Properties.DataSource = ds.Tables(0)
        glueRAL.Properties.ValueMember = "IdRetencion"
        glueRAL.Properties.DisplayMember = "Descripcion"
        gluevRAL.OptionsView.ColumnAutoWidth = False
        gluevRAL.BestFitColumns()
        glueRAL.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = {0} Order By Cuenta", IdEmpresa), "CatalogoContable")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * 
                                            From cCentrosCostos 
                                            Where id_empresa = {0}  And Activo = 1;", IdEmpresa), "CatalogoCC")
        riglueCentroCosto.View.Columns.Clear()
        riglueCentroCosto.DataSource = ds.Tables(0)
        riglueCentroCosto.ValueMember = "IdCentroCosto"
        riglueCentroCosto.DisplayMember = "Descripcion"
        riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
        rigluevCentroCosto.BestFitColumns()
        riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarProductosRegalias()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,0) From ciBodegas Where id_empresa = {0} And [Bodega Regalias] = 1", IdEmpresa), "ValidaBodega")
            If ds.Tables(0).Rows.Count > 0 Then
                BodegaRegalia = ds.Tables(0).Rows(0).Item(0)
            Else
                BodegaRegalia = 0
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEntrada As String)
        Dim ds As New DataSet

        CargarAuxiliares()

        ritCantidad.Mask.MaskType = Mask.MaskType.Numeric
        ritCantidad.Mask.EditMask = "n2"
        ritCantidad.DisplayFormat.FormatType = FormatType.Numeric
        ritCantidad.DisplayFormat.FormatString = "n2"
        ritCantidad.EditFormat.FormatType = FormatType.Numeric
        ritCantidad.EditFormat.FormatString = "n2"
        ritCosto.Mask.MaskType = Mask.MaskType.Numeric
        ritCosto.Mask.EditMask = "n2"
        ritCosto.DisplayFormat.FormatType = FormatType.Numeric
        ritCosto.DisplayFormat.FormatString = "n2"
        ritCosto.EditFormat.FormatType = FormatType.Numeric
        ritCosto.EditFormat.FormatString = "n2"
        ritDescuentoPorcentaje.Mask.MaskType = Mask.MaskType.Numeric
        ritDescuentoPorcentaje.Mask.EditMask = "p"
        ritDescuentoPorcentaje.DisplayFormat.FormatType = FormatType.Numeric
        ritDescuentoPorcentaje.DisplayFormat.FormatString = "p"
        ritDescuentoPorcentaje.EditFormat.FormatType = FormatType.Numeric
        ritDescuentoPorcentaje.EditFormat.FormatString = "p"
        ritDescuentoValor.Mask.MaskType = Mask.MaskType.Numeric
        ritDescuentoValor.Mask.EditMask = "n2"
        ritDescuentoValor.DisplayFormat.FormatType = FormatType.Numeric
        ritDescuentoValor.DisplayFormat.FormatString = "n2"
        ritDescuentoValor.EditFormat.FormatType = FormatType.Numeric
        ritDescuentoValor.EditFormat.FormatString = "n2"

        If Moneda = "C$" Then
            ds = objnFG.Consultas(String.Format("Select Linea,
                                                        Id,
                                                        [Codigo Alterno],
                                                        [Unidad Medida],
                                                        Cantidad,
                                                        Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                        [Sub Total Detalle],
                                                        Costo,
                                                        [Descuento Porcentaje],
                                                        [Descuento Valor],
                                                        [Excento IVA],
                                                        [Total Entrada],
                                                        Aplicada,
                                                        IdBodega
                                                From ciEntradasDetalle 
                                                Where id_empresa = {1} And IdEntrada = '{0}'", IdEntrada, IdEmpresa), "EntradasDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Codigo Alterno").ColumnEdit = riglueEquipos
            gvDetalleEntrada.Columns("Cantidad").Width = 130

            gvDetalleEntrada.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdCentroCosto").Width = 90
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gvDetalleEntrada.Columns("Costo").Width = 130
            gvDetalleEntrada.Columns("Costo").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Descuento Porcentaje").Width = 200
            gvDetalleEntrada.Columns("Descuento Porcentaje").ColumnEdit = ritDescuentoPorcentaje
            gvDetalleEntrada.Columns("Descuento Valor").Width = 200
            gvDetalleEntrada.Columns("Descuento Valor").ColumnEdit = ritDescuentoValor

            If gvRegistros.GetFocusedRowCellValue("Aplicada") = True And Crear = False Then
                gvDetalleEntrada.Columns("Cantidad").OptionsColumn.AllowEdit = False
            Else
                gvDetalleEntrada.Columns("Cantidad").OptionsColumn.AllowEdit = True
            End If
            gvDetalleEntrada.Columns("Sub Total Detalle").Width = 200
            gvDetalleEntrada.Columns("Sub Total Detalle").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("Total Entrada").Width = 200
            gvDetalleEntrada.Columns("Total Entrada").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Aplicada").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Aplicada").Width = 100

            gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
            gvDetalleEntrada.Columns("Costo").ColumnEdit = ritCosto
            gvDetalleEntrada.Columns("Excento IVA").ColumnEdit = riceExentoIVA

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False

            ds = objnFG.Consultas(String.Format("Select [Numero Referencia],
                                                        Descripcion,
                                                        [Sub Total],
                                                        Descuento,
                                                        IVA,
                                                        [Total Entrada],
                                                        [Contacto Compra],
                                                        [Dias Credito],
                                                        Credito,
                                                        [Orden Compra],
                                                        [Fecha Factura],
                                                        [Recibido Por],
                                                        IdBodega,
                                                        [Retencion IR],
                                                        [Retencion Alcaldia],
                                                        IdProveedor,
                                                        [Monto Retencion IR],
                                                        [Monto Retencion Alcaldia],
                                                        COALESCE([Cuenta Contable],'')
                                                From ciEntradas Where IdEntrada = '{0}' and id_empresa = {1}", tID.EditValue, IdEmpresa), "Maestro")
            If ds.Tables(0).Rows.Count > 0 Then
                tReferencia.Text = ds.Tables(0).Rows(0).Item(0).ToString
                tDescripcion.Text = ds.Tables(0).Rows(0).Item(1).ToString
                tSubTotal.EditValue = ds.Tables(0).Rows(0).Item(2)
                tTotalDescuento.EditValue = ds.Tables(0).Rows(0).Item(3)
                tIVA.EditValue = ds.Tables(0).Rows(0).Item(4)
                tTotalEntrada.EditValue = ds.Tables(0).Rows(0).Item(5)
                tContactoC.Text = ds.Tables(0).Rows(0).Item(6).ToString
                ceActivo.Checked = ds.Tables(0).Rows(0).Item(8)
                tDCredito.EditValue = ds.Tables(0).Rows(0).Item(7)
                teOC.EditValue = ds.Tables(0).Rows(0).Item(9)
                deFechaFactura.EditValue = ds.Tables(0).Rows(0).Item(10)
                teRecibidoPor.EditValue = ds.Tables(0).Rows(0).Item(11)
                glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(12)
                glueRIR.EditValue = ds.Tables(0).Rows(0).Item(13)
                glueRAL.EditValue = ds.Tables(0).Rows(0).Item(14)
                glueProveedor.EditValue = ds.Tables(0).Rows(0).Item(15)
                teRIR.EditValue = ds.Tables(0).Rows(0).Item(16)
                teRAL.EditValue = ds.Tables(0).Rows(0).Item(17)
                'glueCC.EditValue = ds.Tables(0).Rows(0).Item(18)
            End If
        Else
            ds = objnFG.Consultas(String.Format("Select Linea,
                                                        Id,
                                                        [Codigo Alterno],
                                                        [Unidad Medida],
                                                        Cantidad,
                                                        Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                        [Sub Total Detalle USD$],
                                                        [Costo USD$],
                                                        [Descuento Porcentaje],
                                                        [Descuento Valor USD$],
                                                        [Excento IVA],
                                                        [Total Entrada USD$],
                                                        Aplicada,
                                                        IdBodega 
                                                From ciEntradasDetalle 
                                                Where id_empresa = {1} And IdEntrada = '{0}'", IdEntrada, IdEmpresa), "EntradasDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Unidad Medida").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Id").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("IdBodega").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Codigo Alterno").ColumnEdit = riglueEquipos
            gvDetalleEntrada.Columns("Cantidad").Width = 130

            gvDetalleEntrada.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdCentroCosto").Width = 90
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gvDetalleEntrada.Columns("Costo USD$").Width = 130
            gvDetalleEntrada.Columns("Costo USD$").OptionsColumn.AllowEdit = False
            If gvRegistros.GetFocusedRowCellValue("Aplicada") = True And Crear = False Then
                gvDetalleEntrada.Columns("Cantidad").OptionsColumn.AllowEdit = False
            Else
                gvDetalleEntrada.Columns("Cantidad").OptionsColumn.AllowEdit = True
            End If

            gvDetalleEntrada.Columns("Descuento Porcentaje").Width = 200
            gvDetalleEntrada.Columns("Descuento Porcentaje").ColumnEdit = ritDescuentoPorcentaje
            gvDetalleEntrada.Columns("Descuento Valor USD$").Width = 200
            gvDetalleEntrada.Columns("Descuento Valor USD$").ColumnEdit = ritDescuentoValor

            gvDetalleEntrada.Columns("Sub Total Detalle USD$").Width = 200
            gvDetalleEntrada.Columns("Sub Total Detalle USD$").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("Total Entrada USD$").Width = 200
            gvDetalleEntrada.Columns("Total Entrada USD$").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Aplicada").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Aplicada").Width = 100

            gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad
            gvDetalleEntrada.Columns("Costo USD$").ColumnEdit = ritCosto
            gvDetalleEntrada.Columns("Excento IVA").ColumnEdit = riceExentoIVA

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = True

            ds = objnFG.Consultas(String.Format("Select [Numero Referencia],
                                                        Descripcion,
                                                        [Sub Total USD$],
                                                        [Descuento USD$],
                                                        [IVA USD$],
                                                        [Total Entrada USD$],
                                                        [Contacto Compra],
                                                        [Dias Credito],
                                                        Credito,
                                                        [Orden Compra],
                                                        [Fecha Factura],
                                                        [Recibido Por],
                                                        IdBodega,
                                                        [Retencion IR],
                                                        [Retencion Alcaldia],
                                                        IdProveedor,
                                                        [Monto Retencion IR USD$],
                                                        [Monto Retencion Alcaldia USD$],
                                                        COALESCE([Cuenta Contable],'')
                                                From ciEntradas 
                                                Where IdEntrada = '{0}' and id_empresa = {1}", tID.EditValue, IdEmpresa), "Maestro")
            If ds.Tables(0).Rows.Count > 0 Then
                tReferencia.Text = ds.Tables(0).Rows(0).Item(0).ToString
                tDescripcion.Text = ds.Tables(0).Rows(0).Item(1).ToString
                tSubTotal.EditValue = ds.Tables(0).Rows(0).Item(2)
                tTotalDescuento.EditValue = ds.Tables(0).Rows(0).Item(3)
                tIVA.EditValue = ds.Tables(0).Rows(0).Item(4)
                tTotalEntrada.EditValue = ds.Tables(0).Rows(0).Item(5)
                tContactoC.Text = ds.Tables(0).Rows(0).Item(6).ToString
                ceActivo.Checked = ds.Tables(0).Rows(0).Item(8)
                tDCredito.EditValue = ds.Tables(0).Rows(0).Item(7)
                teOC.EditValue = ds.Tables(0).Rows(0).Item(9)
                deFechaFactura.EditValue = ds.Tables(0).Rows(0).Item(10)
                teRecibidoPor.EditValue = ds.Tables(0).Rows(0).Item(11)
                glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(12)
                glueRIR.EditValue = ds.Tables(0).Rows(0).Item(13)
                glueRAL.EditValue = ds.Tables(0).Rows(0).Item(14)
                glueProveedor.EditValue = ds.Tables(0).Rows(0).Item(15)
                teRIR.EditValue = ds.Tables(0).Rows(0).Item(16)
                teRAL.EditValue = ds.Tables(0).Rows(0).Item(17)
                'glueCC.EditValue = ds.Tables(0).Rows(0).Item(18)
            End If
        End If
    End Sub

    Private Function ObtenerPrecioVentaCatalogo(Id As String) As Double
        Dim dw As New DataSet
        Dim Pv As Double = 0

        Try
            dw = objnFG.Consultas(String.Format("Select [Precio Venta],[Precio Dolarizado] From ciCatalogoEP Where id_empresa = {0}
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

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Try
            Dim Id As String = String.Empty
            Dim UM As String = String.Empty

            If e.Column.FieldName.ToString = "Codigo Alterno" Then
                BuscarProducto(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), Id, UM)
                'Dim ds As New DataSet
                'ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Unidad Medida] From ciCatalogoEP Where [Codigo Alterno] = '{0}' and id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), IdEmpresa), "Consulta")
                gvDetalleEntrada.SetFocusedRowCellValue("Id", Id)
                gvDetalleEntrada.SetFocusedRowCellValue("Unidad Medida", UM)
            End If
            'If e.Column.FieldName.ToString = "Descuento Porcentaje" And IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Descuento Porcentaje")) = False Then
            '    If gvDetalleEntrada.GetFocusedRowCellValue("Descuento Porcentaje") > 0 Then
            '        If Moneda = "C$" Then
            '            gvDetalleEntrada.SetFocusedRowCellValue("Descuento Valor", 0)
            '        Else
            '            gvDetalleEntrada.SetFocusedRowCellValue("Descuento Valor USD$", 0)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName.ToString = "Descuento Valor" And IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor")) = False Then
            '    If gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor") > 0 Then
            '        gvDetalleEntrada.SetFocusedRowCellValue("Descuento Porcentaje", 0)
            '    End If
            'End If
            'If e.Column.FieldName.ToString = "Descuento Valor USD$" And IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor USD$")) = False Then
            '    If gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor USD$") > 0 Then
            '        gvDetalleEntrada.SetFocusedRowCellValue("Descuento Porcentaje", 0)
            '    End If
            'End If
            If e.Column.FieldName.ToString = "Cantidad" Then
                If cbTipoEntrada.Text = "ENTRADA POR AJUSTE" And gvDetalleEntrada.GetFocusedRowCellValue("Cantidad") > 0 Then
                    Dim dt As New DataSet


                    Dim Fec As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    BuscarProducto(gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno"), Id, UM)

                    dt = objnFG.Consultas(String.Format("SELECT TOP (1) COALESCE(chcpb.[Costo Actual],0)
														FROM ciHistorialCostoPromedioxBodega AS chcpb 
														WHERE chcpb.id_empresa = {0} AND 
														chcpb.Id = '{1}' AND 
														chcpb.IdBodega = {2} AND chcpb.Fecha <= '{3}' Order By chcpb.fc DESC", IdEmpresa, Id,
                                          glueBodegaM.EditValue, Fec), "Consulta")
                    If dt.Tables(0).Rows.Count = 0 Then
                        gvDetalleEntrada.SetFocusedRowCellValue("Costo", ObtenerPrecioVentaCatalogo(Id))
                    ElseIf dt.Tables(0).Rows(0).Item(0) = 0 Then
                        gvDetalleEntrada.SetFocusedRowCellValue("Costo", ObtenerPrecioVentaCatalogo(Id))
                    Else
                        gvDetalleEntrada.SetFocusedRowCellValue("Costo", dt.Tables(0).Rows(0).Item(0))
                    End If
                    gvDetalleEntrada.SetFocusedRowCellValue("Total Entrada", gvDetalleEntrada.GetFocusedRowCellValue("Costo") * gvDetalleEntrada.GetFocusedRowCellValue("Cantidad"))

                    gvDetalleEntrada.SetFocusedRowCellValue("Excento IVA", True)
                    gvDetalleEntrada.Columns("Costo").OptionsColumn.AllowEdit = False
                    'gvDetalleEntrada.Columns("Total Entrada").OptionsColumn.AllowEdit = False
                    If Moneda = "C$" Then
                        gvDetalleEntrada.SetFocusedRowCellValue("Sub Total Detalle", gvDetalleEntrada.GetFocusedRowCellValue("Costo") * gvDetalleEntrada.GetFocusedRowCellValue("Cantidad"))
                        gvDetalleEntrada.Columns("Sub Total Detalle").OptionsColumn.AllowEdit = False
                    Else
                        gvDetalleEntrada.SetFocusedRowCellValue("Sub Total Detalle USD$", gvDetalleEntrada.GetFocusedRowCellValue("Costo") * gvDetalleEntrada.GetFocusedRowCellValue("Cantidad"))
                        gvDetalleEntrada.Columns("Sub Total Detalle USD$").OptionsColumn.AllowEdit = False
                    End If
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = False
                ElseIf cbTipoEntrada.Text <> "ENTRADA POR AJUSTE" And gvDetalleEntrada.GetFocusedRowCellValue("Cantidad") > 0 And Moneda = "C$" Then
                    'gvDetalleEntrada.Columns("Total Entrada").OptionsColumn.AllowEdit = True
                    gvDetalleEntrada.Columns("Sub Total Detalle").OptionsColumn.AllowEdit = True
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = True
                ElseIf cbTipoEntrada.Text <> "ENTRADA POR AJUSTE" And gvDetalleEntrada.GetFocusedRowCellValue("Cantidad") > 0 And Moneda = "USD$" Then
                    'gvDetalleEntrada.Columns("Total Entrada USD$").OptionsColumn.AllowEdit = True
                    gvDetalleEntrada.Columns("Sub Total Detalle USD$").OptionsColumn.AllowEdit = True
                    gvDetalleEntrada.Columns("Excento IVA").OptionsColumn.AllowEdit = True
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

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

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Unidad Medida"), "")
        'Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Codigo Alterno"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Id"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdBodega"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)

        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)

        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Excento IVA"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Descuento Porcentaje"), 0)
        If Moneda = "C$" Then
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Descuento Valor"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Entrada"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total Detalle"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo"), 0)
        Else
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Descuento Valor USD$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Entrada USD$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total Detalle USD$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo USD$"), 0)
        End If
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() = True Then
                objeEnt.IdEmpresa = IdEmpresa
                objeEnt.IdEntrada = IIf(tID.Text = vbNullString, "", tID.Text)
                objeEnt.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeEnt.FechaFactura = String.Format("{0}/{1}/{2}", Format(Year(deFechaFactura.EditValue), "0000"), Format(Month(deFechaFactura.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFactura.EditValue), "00"))
                objeEnt.OrdenCompra = teOC.Text
                objeEnt.IdBodega = glueBodegaM.EditValue
                objeEnt.RecibidoPor = teRecibidoPor.Text
                objeEnt.Descripcion = tDescripcion.Text
                objeEnt.NumeroReferencia = tReferencia.Text
                objeEnt.IdProveedor = glueProveedor.EditValue
                objeEnt.ContactoCompra = tContactoC.Text
                objeEnt.TipoEntrada = cbTipoEntrada.EditValue
                objeEnt.Credito = ceActivo.Checked
                objeEnt.DiasCredito = IIf(tDCredito.Text = vbNullString, 0, Val(tDCredito.Text))
                objeEnt.Aplicada = False
                objeEnt.Anulada = False
                objeEnt.AnuladaPor = ""
                objeEnt.Moneda = Moneda
                objeEnt.Uc = Usuario
                objeEnt.DescuentoGeneral = False 'ceDescuento.Checked
                objeEnt.DescuentoGeneralValor = IIf(tTotalDescuento.EditValue Is vbNullString, 0, Val(tTotalDescuento.EditValue))
                If cbTipoEntrada.Text = "ENTRADA POR AJUSTE" Then
                    objeEnt.CuentaContable = glueCC.EditValue
                Else
                    glueCC.EditValue = "-1"
                    objeEnt.CuentaContable = ""
                End If
                objeEnt.Um = Usuario
                objeEnt.TasaCambio = TC
                If glueRIR.EditValue Is Nothing Then
                    objeEnt.RetencionIR = 0
                Else
                    If glueRIR.Enabled = True And Not IsDBNull(glueRIR.EditValue) Then
                        objeEnt.RetencionIR = glueRIR.EditValue
                    Else
                        objeEnt.RetencionIR = 0
                    End If
                End If
                If glueRAL.EditValue Is Nothing Then
                    objeEnt.RetencionAL = 0
                Else
                    If glueRAL.Enabled = True And Not IsDBNull(glueRAL.EditValue) Then
                        objeEnt.RetencionAL = glueRAL.EditValue
                    Else
                        objeEnt.RetencionAL = 0
                    End If
                End If

                objeEntD.IdEmpresa = IdEmpresa
                objeEntD.Id = gvDetalleEntrada.GetFocusedRowCellValue("Id")
                objeEntD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                objeEntD.UnidadMedida = gvDetalleEntrada.GetFocusedRowCellValue("Unidad Medida")
                objeEntD.CodigoAlterno = gvDetalleEntrada.GetFocusedRowCellValue("Codigo Alterno")
                objeEntD.Cantidad = gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")

                objeEntD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                objeEntD.ExcentoIVA = gvDetalleEntrada.GetFocusedRowCellValue("Excento IVA")
                If Moneda = "C$" Then
                    objeEntD.SubTotalDetalle = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total Detalle")
                    objeEntD.TotalEntrada = gvDetalleEntrada.GetFocusedRowCellValue("Total Entrada")
                    objeEntD.DescuentoPor = gvDetalleEntrada.GetFocusedRowCellValue("Descuento Porcentaje")
                    objeEntD.DescuentoValor = gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor")
                    objeEntD.DescuentoValorD = 0

                    objeEntD.SubTotalDetalleD = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("Sub Total Detalle") / TC), 2)
                    objeEntD.TotalEntradaD = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("Total Entrada") / TC), 2)
                Else
                    objeEntD.SubTotalDetalleD = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total Detalle USD$")
                    objeEntD.TotalEntradaD = gvDetalleEntrada.GetFocusedRowCellValue("Total Entrada USD$")
                    objeEntD.DescuentoPor = gvDetalleEntrada.GetFocusedRowCellValue("Descuento Porcentaje")
                    objeEntD.DescuentoValorD = gvDetalleEntrada.GetFocusedRowCellValue("Descuento Valor USD$")
                    objeEntD.DescuentoValor = 0

                    objeEntD.SubTotalDetalle = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("Sub Total Detalle USD$") * TC), 2)
                    objeEntD.TotalEntrada = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("Total Entrada USD$") * TC), 2)
                End If

                If ceRegalias.Checked = True Then
                    objeEntD.IdBodega = BodegaRegalia
                Else
                    objeEntD.IdBodega = glueBodegaM.EditValue
                End If

                objeEnt.Aplicada = False

                objeEntD.Um = Usuario
                objnEnt.acEntradas(objeEnt, objeEntD)
                tID.Text = objeEnt.IdEntrada
                glueBodegaM.Properties.ReadOnly = True
                CargarDetalle(tID.Text)
                CargarAuxiliares()
                deFecha.Enabled = True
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
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
        Dim cCosto As GridColumn = Vista.Columns("Total Entrada")
        Dim cCostoD As GridColumn = Vista.Columns("Total Entrada USD$")
        Dim cDetalleCosto As GridColumn = Vista.Columns("Sub Total Detalle")
        Dim cDetalleCostoD As GridColumn = Vista.Columns("Sub Total Detalle USD$")

        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        Dim vCosto As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCosto), Double)
        Dim vCostoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCostoD), Double)
        Dim vDetalleCosto As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDetalleCosto), Double)
        Dim vDetalleCostoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDetalleCostoD), Double)

        Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
            'ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCosto)) Or Val(Vista.GetRowCellValue(e.RowHandle, cCosto)) = 0 And Moneda = "C$" Then
            '    e.Valid = False
            '    Vista.SetColumnError(cCosto, "El total de entrada en valor para este artículo debe ser mayor que cero para poder continuar, por favor verifique")
            'ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCostoD)) Or Val(Vista.GetRowCellValue(e.RowHandle, cCostoD)) = 0 And Moneda = "USD$" Then
            '    e.Valid = False
            '    Vista.SetColumnError(cCosto, "El total de entrada en valor para este artículo debe ser mayor que cero para poder continuar, por favor verifique")
        ElseIf (IsDBNull(Vista.GetRowCellValue(e.RowHandle, cDetalleCosto)) Or Val(Vista.GetRowCellValue(e.RowHandle, cDetalleCosto)) = 0) And Moneda = "C$" And cbTipoEntrada.EditValue <> "ENTRADA POR AJUSTE" Then
            e.Valid = False
            Vista.SetColumnError(cDetalleCosto, "El total de entrada en valor para este artículo debe ser mayor que cero para poder continuar, por favor verifique")
        ElseIf (IsDBNull(Vista.GetRowCellValue(e.RowHandle, cDetalleCostoD)) Or Val(Vista.GetRowCellValue(e.RowHandle, cDetalleCostoD)) = 0) And Moneda = "USD$" And cbTipoEntrada.EditValue <> "ENTRADA POR AJUSTE" Then
            e.Valid = False
            Vista.SetColumnError(cDetalleCostoD, "El total de entrada en valor para este artículo debe ser mayor que cero para poder continuar, por favor verifique")
        ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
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
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFechaFactura.Focus()
        Crear = False
        Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")
        If gvRegistros.GetFocusedRowCellValue("Moneda") = "USD$" Then
            Me.Text = "Administración y Control de Entradas de Inventario - Factura en Dólares (USD$)"
            tTotalDescuento.EditValue = gvRegistros.GetFocusedRowCellValue("Descuento USD$")
            tSubTotal.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total USD$")
            tIVA.EditValue = gvRegistros.GetFocusedRowCellValue("IVA USD$")
            tTotalEntrada.EditValue = gvRegistros.GetFocusedRowCellValue("Total Entrada USD$")
        Else
            Me.Text = "Administración y Control de Entradas de Inventario - Factura en Córdobas (C$)"
            tTotalDescuento.EditValue = gvRegistros.GetFocusedRowCellValue("Descuento")
            tSubTotal.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total")
            tIVA.EditValue = gvRegistros.GetFocusedRowCellValue("IVA")
            tTotalEntrada.EditValue = gvRegistros.GetFocusedRowCellValue("Total Entrada")
        End If
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdEntrada")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        deFechaFactura.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Factura")
        tReferencia.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueProveedor.EditValue = gvRegistros.GetFocusedRowCellValue("IdProveedor")
        tContactoC.Text = gvRegistros.GetFocusedRowCellValue("Contacto Compra")
        cbTipoEntrada.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo Entrada")
        ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("Credito")
        tDCredito.Text = gvRegistros.GetFocusedRowCellValue("Dias Credito")
        glueBodegaM.EditValue = gvRegistros.GetFocusedRowCellValue("IdBodega")
        If glueProveedor.GetSelectedDataRow("Pago Retenciones") = "RETENER AL FACTURAR" Then
            glueRIR.Enabled = True
            glueRAL.Enabled = True
            glueRIR.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion IR")), -1, gvRegistros.GetFocusedRowCellValue("Retencion IR"))
            glueRAL.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion IR")), -1, gvRegistros.GetFocusedRowCellValue("Retencion IR"))
        Else
            glueRIR.EditValue = -1
            glueRAL.EditValue = -1
            glueRIR.Enabled = False
            glueRAL.Enabled = False
        End If
        glueCC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Cuenta Contable")), "-1", gvRegistros.GetFocusedRowCellValue("Cuenta Contable"))
        If cbTipoEntrada.Text = "ENTRADA POR AJUSTE" Then
            glueCC.Enabled = True
        Else
            glueCC.Enabled = False
        End If
        glueBodegaM.Properties.ReadOnly = True

        deFecha.Enabled = False
        CargarDetalle(tID.Text)
        If gvRegistros.GetFocusedRowCellValue("Desaplicable") = True Then
            gcDetalle.Enabled = False
        Else
            gcDetalle.Enabled = True
        End If
    End Sub

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueProveedor.Enter
        CargarAuxiliares()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        Try
            If ceActivo.Checked And glueProveedor.EditValue > 0 And tID.Text = "Esperando..." Then
                Dim ds As New DataSet

                ds = objnFG.Consultas(String.Format("Select [Dias Credito],COALESCE([Pago Retenciones],'') From ciProveedores
                                                    Where IdProveedor = {0} and id_empresa = {1}", glueProveedor.GetSelectedDataRow("IdProveedor"), IdEmpresa), "Credito")
                If ds.Tables(0).Rows.Count > 0 Then
                    tDCredito.EditValue = ds.Tables(0).Rows(0).Item(0)
                End If
                If ds.Tables(0).Rows(0).Item(1) = "RETENER AL FACTURAR" Then
                    glueRAL.Enabled = True
                    glueRIR.Enabled = True
                Else
                    glueRAL.Enabled = False
                    glueRIR.Enabled = False
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceActivo_CheckedChanged(sender As Object, e As EventArgs) Handles ceActivo.CheckedChanged
        If ceActivo.Checked = False Then
            tDCredito.EditValue = 0
            tDCredito.Enabled = False
        Else
            tDCredito.Enabled = True
        End If
    End Sub

    Private Sub cbTipoEntrada_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTipoEntrada.SelectedIndexChanged
        If cbTipoEntrada.Text = "COMPRA DE CREDITO" Then
            ceActivo.Enabled = True
            ceActivo.Checked = True
            teOC.Enabled = True
            tDCredito.Enabled = True
            glueProveedor.Enabled = True
            tDCredito.EditValue = 1
            glueCC.EditValue = "-1"
            glueCC.Enabled = False
        Else
            If cbTipoEntrada.Text = "ENTRADA POR AJUSTE" Then
                glueCC.Enabled = True
            Else
                glueCC.Enabled = False
                glueCC.EditValue = "-1"
            End If
            ceActivo.Enabled = False
            ceActivo.Checked = False
            teOC.Enabled = False
            tDCredito.EditValue = 0
            tDCredito.Enabled = False
            glueProveedor.Enabled = True
        End If
    End Sub

    Private Sub glueBodegaM_EditValueChanged(sender As Object, e As EventArgs) Handles glueBodegaM.EditValueChanged
        If glueBodegaM.EditValue <> -1 Then
            teRecibidoPor.Text = glueBodegaM.GetSelectedDataRow("Responsable")
        End If
    End Sub

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFechaFactura.EditValueChanged
        deFecha.EditValue = deFechaFactura.EditValue
    End Sub

    Private Sub deFechaFactura_LostFocus(sender As Object, e As EventArgs) Handles deFechaFactura.LostFocus
        If MesCerrado(Year(deFechaFactura.EditValue), Month(deFechaFactura.EditValue)) = True Then
            MsgBox("El mes contable de la Fecha de Entrada esta cerrado, por favor ingresar la transacción en una fecha posterior", MsgBoxStyle.OkOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
            Crear = False
        End If
    End Sub

    Private Sub tDCredito_EditValueChanged(sender As Object, e As EventArgs) Handles tDCredito.EditValueChanged
        deFechaVencimiento.EditValue = DateAdd(DateInterval.Day, Val(tDCredito.EditValue), deFecha.EditValue)
    End Sub

    Private Sub deFechaFactura_Validating(sender As Object, e As CancelEventArgs) Handles deFechaFactura.Validating
        TC = BuscarTC()
        If TC = 0 Or TC = vbNullString Then
            MsgBox("La tasa de cambio no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar esta Transacción", vbOKOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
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
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "FC"
                    Moneda = "C$"
                    'lblMonedaFactura.Text = "Administración y Control de Entradas de Inventario - Factura en Córdobas (C$)"
                    Me.Text = "Administración y Control de Entradas de Inventario - Factura en Córdobas (C$)"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    deFecha.Focus()
                    tID.Text = "Esperando..."
                    tTotalDescuento.Text = 0
                    Crear = True
                    CargarDetalle(tID.Text)
                    deFecha.Enabled = False
                    glueBodegaM.Properties.ReadOnly = False
                    cbTipoEntrada.Properties.Items.Clear()
                    cbTipoEntrada.Properties.Items.Add("SALDOS INICIALES")
                    cbTipoEntrada.Properties.Items.Add("COMPRA DE CONTADO")
                    cbTipoEntrada.Properties.Items.Add("COMPRA DE CREDITO")
                    cbTipoEntrada.Properties.Items.Add("ENTRADA POR AJUSTE")
                    cbTipoEntrada.Properties.Items.Add("ENTRADA POR DEVOLUCION")
                Case "FD"
                    Moneda = "USD$"
                    'lblMonedaFactura.Text = "Administración y Control de Entradas de Inventario - Factura en Dólares (USD$)"
                    Me.Text = "Administración y Control de Entradas de Inventario - Factura en Dólares (USD$)"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    deFecha.Focus()
                    tID.Text = "Esperando..."
                    tTotalDescuento.Text = 0
                    Crear = True
                    CargarDetalle(tID.Text)
                    deFecha.Enabled = False
                    glueBodegaM.Properties.ReadOnly = False
                    cbTipoEntrada.Properties.Items.Clear()
                    cbTipoEntrada.Properties.Items.Add("SALDOS INICIALES")
                    cbTipoEntrada.Properties.Items.Add("COMPRA DE CONTADO")
                    cbTipoEntrada.Properties.Items.Add("COMPRA DE CREDITO")
                Case "Desaplicar"
                    If gvRegistros.GetFocusedRowCellValue("Contabilizada") Then
                        MsgBox("Antes de desaplicar la entrada debe descontabilizarla para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("IdPago") <> 0 Then
                        MsgBox("La Entrada no puede ser Desaplicada porque se encuentra asociada a una devolución de productos, para desaplicarla se debe hacer desde el módulo de Clientes y Desaprobar dicha devolución", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("IdCompra") <> "0" And gvRegistros.GetFocusedRowCellValue("IdCompra") <> "" Then
                        MsgBox("La Entrada no puede ser Desaplicada porque esta asociada a una Cuenta x Pagar, por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    'If Not PermiteDesaplicarEntradavsSalida(gvRegistros.GetFocusedRowCellValue("IdEntrada")) Then
                    '    MsgBox("Existen Productos que ya Salieron y que pertenecen a esta Entrada, por favor desaplique primero las Salidas para poder continuar !!!", vbOKOnly, "Advertencia")
                    '    Exit Sub
                    'End If
                    If Not PermiteDesaplicarEntradavsTraslados(gvRegistros.GetFocusedRowCellValue("IdEntrada")) Then
                        MsgBox("Existen Productos que se Trasladaron y que pertenecen a esta Entrada, por favor desaplique primero los Traslados para poder continuar !!!", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Or gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
                        Try
                            objnFG.EjecutarComando(String.Format("Execute spDesaplicarEntradas '{0}','{1}',{2}", gvRegistros.GetFocusedRowCellValue("IdEntrada"), Usuario, IdEmpresa))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                            ActualizarAP()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No se puede desaplicar la entrada porque no esta Aplicada o esta Anulada", vbOKOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                         FROM [dbo].[fImprimirEntradas]({0},'{1}','{2}','')
                                                                         ORDER BY [Nombre Producto]", IdEmpresa, Fi, Ff), "Entradas")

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
                Case "ImpresionIndividual"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                         FROM [dbo].[fImprimirEntradas]({0},'{1}','{2}','{3}')
                                                                         ORDER BY [Nombre Producto]",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        gvRegistros.GetFocusedRowCellValue("IdEntrada")), "Entradas")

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
                Case "Generar CxP"
                    Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), "0000"),
                                                        Format(Month(gvRegistros.GetFocusedRowCellValue("Fecha")), "00"),
                                                        Format(Microsoft.VisualBasic.Day(gvRegistros.GetFocusedRowCellValue("Fecha")), "00"))

                    ds = objnFG.Consultas(String.Format("Select Coalesce(NoFactura,'') From faCompras Where id_empresa = {0} " &
                                                        "And IdProveedor = {1} And NoFactura = '{2}'; ", IdEmpresa,
                                                                                                         gvRegistros.GetFocusedRowCellValue("IdProveedor"),
                                                                                                         gvRegistros.GetFocusedRowCellValue("Numero Referencia")), "Valida NR")
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item(0) <> "" Then
                            MsgBox("No se puede Generar la CxP ya que el Documento de Referencia " &
                                   "o No de Factura ya existe, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If

                    If gvRegistros.GetFocusedRowCellValue("Tipo Entrada") = "COMPRA DE CONTADO" Or gvRegistros.GetFocusedRowCellValue("Tipo Entrada") = "COMPRA DE CREDITO" Then
                        If gvRegistros.GetFocusedRowCellValue("IdCompra") <> "0" Then
                            MsgBox("No se puede Generar la CxP porque ya esta creada, por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                            Exit Sub
                        End If
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Aplicada") = True And gvRegistros.GetFocusedRowCellValue("Anulada") = False Then
                            Try
                                Dim IdCompra As String = "0"
                                If MsgBox("¿Esta seguro de Generar la CxP?", vbYesNo, "Elija su Opción") = vbYes Then
                                    objnEnt.spCrearCuentaxPagarEntradas(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdEntrada"), IdCompra, Usuario)
                                    MsgBox("Operación Realizada con Exito, el Id de la Compra Generado es: " & IdCompra, vbOKOnly, "Advertencia")
                                    If IdCompra <> "0" Then
                                        objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                             IdCompra, Fecha, gvRegistros.GetFocusedRowCellValue("Descripcion"), Usuario))
                                        MsgBox("Se contabilizó la Transacción Exitosamente", vbOKOnly, "Felicidades")
                                    End If
                                End If
                                ActualizarAP()
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        Else
                            MsgBox("No se puede desaplicar la entrada porque no esta Aplicada o esta Anulada", vbOKOnly, "Advertencia")
                        End If
                    Else
                        MsgBox("El Tipo de Entrada no genera una CxP, por favor verifique", vbOKOnly, "Advertencia")
                    End If
                Case "Borrar Entrada"
                    If gvRegistros.GetFocusedRowCellValue("IdPago") <> 0 Then
                        MsgBox("La Entrada no puede ser Desaplicada porque se encuentra asociada a una devolución de productos, para desaplicarla se debe hacer desde el módulo de Clientes y Desaprobar dicha devolución", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Aplicada") = False And gvRegistros.GetFocusedRowCellValue("IdCompra") = "0" Then
                        Try
                            If MsgBox("¿Esta Seguro de Eliminar la Entrada: " & gvRegistros.GetFocusedRowCellValue("IdEntrada"), vbYesNo, "Por favor elija Si o No para Continuar") = vbYes Then
                                objnFG.EjecutarComando(String.Format("Delete From ciEntradasDetalle Where IdEntrada = '{0}' And Aplicada = 0 And id_empresa = {1}; " &
                                                                     "Delete From ciEntradas Where IdEntrada = '{0}' And Aplicada = 0 And id_empresa = {1}; " &
                                                                     "Delete From ciHistorialCostoPromedioxBodega Where IdEntrada = '{0}' And id_empresa = {1}; ",
                                                                  gvRegistros.GetFocusedRowCellValue("IdEntrada"), IdEmpresa))
                                ActualizarAP()
                            Else
                                Exit Sub
                            End If
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No es posible eliminar este detalle pues ya fue aplicado a las existencias o tiene asociado una Transacción en CxP", vbOKOnly, "Advertencia")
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
                Case "Terminar"
                    Dim ds As New DataSet

                    If tID.Text <> "Esperando..." Then
                        ds = objnFG.Consultas(String.Format("Select Case When Count(Id) Is Null Then 0 Else Count(Id) End From ciEntradasDetalle Where IdEntrada = '{0}' And Aplicada = 0 And Anulada = 0 and id_empresa = {1}", tID.Text, IdEmpresa), "Validar")
                        If ds.Tables(0).Rows(0).Item(0) <> 0 Then
                            If MsgBox("La Entrada no ha sido APLICADA, ¿Desea Salir y Finalizar la Entrada posteriormente?", MsgBoxStyle.YesNo, "Advertencia") = vbYes Then
                                Habilitar(True)
                                ActualizarMaestro()
                                Limpiar()
                                xtcPestañas.SelectedTabPageIndex = 0
                                CargarAP()
                                ActualizarAP()
                                Crear = False
                                Exit Sub
                            Else
                                Exit Sub
                            End If
                        End If
                        Habilitar(True)
                        ActualizarMaestro()
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    Else
                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    End If
                Case "Aplicar"
                    Dim ds As New DataSet
                    Dim IdCompra As String = "0"
                    Dim Fecha As String = String.Format("{0}/{1}/{2}",
                                                        Format(Year(deFecha.EditValue), "0000"),
                                                        Format(Month(deFecha.EditValue), "00"),
                                                        Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    Try
                        ActualizarMaestro()

                        ds = objnFG.Consultas(String.Format("Select Coalesce(NoFactura,'') From faCompras Where id_empresa = {0} " &
                                                        "And IdProveedor = {1} And NoFactura = '{2}'; ", IdEmpresa,
                                                                                                         glueProveedor.EditValue,
                                                                                                         tReferencia.Text), "Valida NR")
                        If ds.Tables(0).Rows.Count > 0 Then
                            If ds.Tables(0).Rows(0).Item(0) <> "" Then
                                MsgBox("No se puede Generar la CxP ya que el Documento de Referencia " &
                                   "o No de Factura ya existe, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                        End If

                        objnFG.EjecutarComando(String.Format("Execute spAplicarEntradas '{0}',{1},'{2}',{3}", tID.Text, Val(tTotalDescuento.EditValue), Usuario, IdEmpresa))
                        If cbTipoEntrada.Text = "COMPRA DE CONTADO" Or cbTipoEntrada.Text = "COMPRA DE CREDITO" Then
                            objnEnt.spCrearCuentaxPagarEntradas(IdEmpresa, tID.Text, IdCompra, Usuario)
                            MsgBox("Operación Realizada con Exito, el Id de la Compra Generado es: " & IdCompra, vbOKOnly, "Advertencia")
                            If IdCompra <> "0" Then
                                objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                     IdCompra, Fecha, tDescripcion.Text, Usuario))
                                MsgBox("Se contabilizó la Transacción Exitosamente", vbOKOnly, "Felicidades")
                            End If
                        End If
                        CargarDetalle(tID.Text)
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Dim PRIR As Double
                    Dim PRAL As Double

                    If Not IsDBNull(glueRIR.EditValue) Then
                        If glueRIR.EditValue = -1 Then
                            PRIR = 0
                        ElseIf glueRIR.EditValue > 0 Then
                            PRIR = glueRIR.GetSelectedDataRow("Porcentaje") / 100
                        End If
                    End If

                    If Not IsDBNull(glueRAL.EditValue) Then
                        If glueRAL.EditValue = -1 Then
                            PRAL = 0
                        ElseIf glueRAL.EditValue > 0 Then
                            PRAL = glueRAL.GetSelectedDataRow("Porcentaje") / 100
                        End If
                    End If

                    If gvDetalleEntrada.GetFocusedRowCellValue("Aplicada") = False Then
                        Try
                            If MsgBox("¿Esta Seguro de Eliminar la Línea: " & Val(gvDetalleEntrada.GetFocusedRowCellValue("Linea")) & " del Detalle", vbYesNo, "Por favor elija Si o No para Continuar") = vbYes Then
                                objnFG.EjecutarComando(String.Format("Delete From ciEntradasDetalle Where IdEntrada = '{0}' And Id = '{1}' And Aplicada = 0 And Linea = {2} and id_empresa = {3};
                                                                      Delete From ciHistorialCostoPromedioxBodega Where IdEntrada = '{0}' And Id = '{1}' And id_empresa = {3};
                                                                      Update ciEntradas
																	  Set
																			[Sub Total] = (Select	COALESCE(SUM([Sub Total]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}),
																			[Sub Total USD$] = (Select	COALESCE(SUM([Sub Total USD$]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}),
																			Descuento = (Select	COALESCE(SUM([Descuento Valor]),0) + COALESCE(SUM([Sub Total] * [Descuento Porcentaje]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}),
																			[Descuento USD$] = (Select	COALESCE(SUM([Descuento Valor USD$]),0)  + COALESCE(SUM([Sub Total USD$] * [Descuento Porcentaje]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}),
																			IVA = (Select	COALESCE(SUM([Total Entrada]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}  And [Excento IVA] = 0),
																			[IVA USD$] = (Select	COALESCE(SUM([Total Entrada USD$]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}  And [Excento IVA] = 0),
																			[Total Entrada] = (Select COALESCE(SUM([Total Entrada]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) + 
																								(Select	COALESCE(SUM([Total Entrada]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0),
                                                                            [Monto Retencion IR] = ROUND(((Select COALESCE(SUM([Total Entrada]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) + 
																								(Select	COALESCE(SUM([Total Entrada]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0)) * {4},2),
                                                                            [Monto Retencion IR USD$] = ROUND(((Select	COALESCE(SUM([Total Entrada USD$]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) +
																								(Select	COALESCE(SUM([Total Entrada USD$]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0)) * {4},2),
                                                                            [Monto Retencion Alcaldia] = ROUND(((Select COALESCE(SUM([Total Entrada]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) + 
																								(Select	COALESCE(SUM([Total Entrada]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0)) * {5},2),
                                                                            [Monto Retencion Alcaldia USD$] = ROUND(((Select	COALESCE(SUM([Total Entrada USD$]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) +
																								(Select	COALESCE(SUM([Total Entrada USD$]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0)) * {5},2),
																			[Total Entrada USD$] = (Select	COALESCE(SUM([Total Entrada USD$]),0) From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3}) +
																								(Select	COALESCE(SUM([Total Entrada USD$]),0) * 0.15 From ciEntradasDetalle Where IdEntrada = '{0}' and id_empresa = {3} And [Excento IVA] = 0)
																	 Where IdEntrada = '{0}' And Anulada = 0 and id_empresa = {3}",
                                                                 tID.Text, gvDetalleEntrada.GetFocusedRowCellValue("Id"), Val(gvDetalleEntrada.GetFocusedRowCellValue("Linea")), IdEmpresa,
                                                                 PRIR, PRAL))
                                CargarDetalle(tID.Text)
                            Else
                                Exit Sub
                            End If
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("No es posible eliminar este detalle pues ya fue aplicado a las existencias", vbOKOnly, "Advertencia")
                    End If
                Case "Actualizar"
                    ActualizarMaestro()
                    CargarAuxiliares()
                    Dim ds As New DataSet

                    ds = objnFG.Consultas(String.Format("Select q1.IdEquipoProducto,q1.Descripcion,q1.IdInventario,q1.IdVenta,q1.[Codigo Alterno],Q2.Descripcion as Bodega 
											 From ciCatalogoEP As Q1 
											 inner join ciBodegas as q2 on q1.IdBodegaPermanente = q2.IdBodega and q1.id_empresa = q2.id_empresa 
											 Where  Q1.Activa = 1 and Q1.transaccional = 1 
											 And Q1.IdEquipoProducto NOT IN (Select ID	FROM ciEntradasDetalle where Anulada=0 and Aplicada = 1 and id_empresa = {0}) 
											 AND Q1.EsActivo = 1 and Q1.id_empresa = {0}
											 UNION 
											 Select q1.IdEquipoProducto,q1.Descripcion,q1.IdInventario, q1.IdVenta,q1.[Codigo Alterno],Q2.Descripcion as Bodega 
											 From ciCatalogoEP As Q1 
											 inner join ciBodegas as q2 on q1.IdBodegaPermanente=q2.IdBodega and q1.id_empresa=q2.id_empresa 
											 Where  Q1.Activa = 1 and Q1.transaccional = 1  AND Q1.EsActivo = 0 and Q1.id_empresa = {0}", IdEmpresa), "Equipos")
                    riglueEquipos.View.Columns.Clear()
                    riglueEquipos.DataSource = ds.Tables(0)
                    riglueEquipos.ValueMember = "Codigo Alterno"
                    riglueEquipos.DisplayMember = "Descripcion"
                    riglueEquipos.View.OptionsView.ColumnAutoWidth = False
                    rigluevEquipos.BestFitColumns()
                    riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup
                    rigluevBodegas.OptionsView.ShowAutoFilterRow = True
                Case "Vista Previa"
                    Dim ds As New DataSet
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                        FROM [dbo].[fImprimirEntradas]({0},'{1}','{2}','{3}')
                                                                        ORDER BY [Nombre Producto];", IdEmpresa, Fi, Ff, tID.Text), "Entradas")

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

    Private Sub ActualizarMaestro()
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFactura.EditValue), "0000"), Format(Month(deFechaFactura.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFactura.EditValue), "00"))
        If cbTipoEntrada.Text = "ENTRADA POR AJUSTE" Then
            objnFG.EjecutarComando(String.Format("  Update ciEntradas 
                                                    Set 
                                                        Fecha = '{2}',
                                                        [Numero Referencia] = '{0}',
                                                        [Orden Compra] = '{1}',
                                                        [Fecha Factura] = '{2}',
                                                        Descripcion = '{3}',
                                                        IdProveedor = '{4}',
                                                        IdBodega = {5}, 
                                                        um = '{6}', 
                                                        [Tipo Entrada] = '{8}', 
                                                        Credito = {9}, 
                                                        [Dias Credito] = {10}, 
                                                        [Recibido Por] = '{11}',
                                                        [Retencion IR] = 0, 
                                                        [Retencion Alcaldia] = 0
                                                    Where IdEntrada = '{7}' And 
                                                    id_empresa = {12};", tReferencia.Text,
                                                                         teOC.Text,
                                                                         Ff,
                                                                         tDescripcion.Text,
                                                                         glueProveedor.EditValue.ToString,
                                                                         glueBodegaM.EditValue,
                                                                         Usuario,
                                                                         tID.Text,
                                                                         cbTipoEntrada.EditValue,
                                                                         IIf(ceActivo.Checked = True, 1, 0),
                                                                         tDCredito.EditValue,
                                                                         teRecibidoPor.Text,
                                                                         IdEmpresa))
        Else
            objnFG.EjecutarComando(String.Format("  Update ciEntradas 
                                                    Set 
                                                        Fecha = '{2}',
                                                        [Numero Referencia] = '{0}',
                                                        [Orden Compra] = '{1}',
                                                        [Fecha Factura] = '{2}',
                                                        Descripcion = '{3}',
                                                        IdProveedor = '{4}',
                                                        IdBodega = {5}, 
                                                        um = '{6}', 
                                                        [Tipo Entrada] = '{8}', 
                                                        Credito = {9}, 
                                                        [Dias Credito] = {10}, 
                                                        [Recibido Por] = '{11}',
                                                        [Retencion IR] = {13}, 
                                                        [Retencion Alcaldia] = {14}
                                                    Where IdEntrada = '{7}' And id_empresa = {12};",
                                                 tReferencia.Text,
                                                 teOC.Text,
                                                 Ff,
                                                 tDescripcion.Text,
                                                 glueProveedor.EditValue.ToString,
                                                 glueBodegaM.EditValue,
                                                 Usuario,
                                                 tID.Text,
                                                 cbTipoEntrada.EditValue,
                                                 IIf(ceActivo.Checked = True, 1, 0),
                                                 tDCredito.EditValue,
                                                 teRecibidoPor.Text, IdEmpresa,
                                                 IIf(glueRIR.EditValue Is Nothing, 0, IIf(IsDBNull(glueRIR.EditValue), 0, IIf(glueRIR.EditValue = -1, 0, glueRIR.EditValue))),
                                                                                              IIf(glueRAL.EditValue Is Nothing, 0, IIf(IsDBNull(glueRAL.EditValue), 0, IIf(glueRAL.EditValue = -1, 0, glueRAL.EditValue)))))
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción de la entrada es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueProveedor.EditValue = -1 And cbTipoEntrada.SelectedText = "COMPRA DE CONTADO" Then
            MsgBox("Debe seleccionar el proveedor...", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueProveedor.Focus()
        ElseIf glueProveedor.EditValue = -1 And cbTipoEntrada.SelectedText = "COMPRA DE CREDITO" Then
            MsgBox("Debe seleccionar el proveedor al cual se le adjudicó la factura de entrada", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueProveedor.Focus()
        ElseIf cbTipoEntrada.SelectedText = "COMPRA DE CREDITO" And glueProveedor.Text = "PROVEEDORES DE CONTADO" Then
            MsgBox("No puede seleccionar este proveedor si el tipo de Entrada es de Crédito", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueProveedor.Focus()
        ElseIf cbTipoEntrada.SelectedText = "COMPRA DE CREDITO" And tDCredito.EditValue = 0 Then
            MsgBox("No se puede otorgar CRÉDITOS con días = 0, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDCredito.Focus()
        ElseIf cbTipoEntrada.Text = vbNullString Then
            MsgBox("Es necesario Especificar el tipo de Entrada")
            Validar = False
            Me.cbTipoEntrada.Focus()
        ElseIf ceActivo.Checked = True And teOC.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar la Orden de Compra si la Entrada es de Crédito", vbOKOnly, "Advertencia")
            teOC.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf glueBodegaM.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar la Bodega donde se van a registrar los productos, por favor verifique", vbOKOnly, "Advertencia")
            glueBodegaM.Focus()
        ElseIf cbTipoEntrada.Text = "ENTRADA POR AJUSTE" And glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable si la entrada es por Ajuste, por favor verifique", vbOKOnly, "Advertencia")
            glueCC.Focus()
        ElseIf cbTipoEntrada.Text = "ENTRADA POR AJUSTE" And glueCC.EditValue <> "-1" Then
            If glueCC.GetSelectedDataRow("Transaccional") = False Then
                Validar = False
                MsgBox("Debe seleccionar una Cuenta Contable transaccional para poder continuar, por favor verifique", vbOKOnly, "Advertencia")
                glueCC.Focus()
            End If
        End If
    End Function

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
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

    'Private Function PermiteDesaplicarEntradavsSalida(IdEntrada As String) As Boolean
    '    Dim ds As New DataSet

    '    Try
    '        ds = objnFG.Consultas(String.Format("SELECT COALESCE(COUNT(ced.Id),0) FROM ciEntradasDetalle AS ced
    '                                            INNER JOIN ciEntradas AS ce ON ce.id_empresa = ced.id_empresa AND ce.IdEntrada = ced.IdEntrada
    '                                            WHERE ced.id_empresa = {0} AND ced.IdEntrada = '{1}'
    '                                            AND ced.Id IN (SELECT csd.Id FROM ciSalidasDetalle AS csd INNER JOIN ciSalidas AS cs ON csd.id_empresa = cs.id_empresa AND 
    '                                            csd.IdSalida = cs.IdSalida WHERE ce.id_empresa = ce.id_empresa
    '                                            AND cs.Fecha >= ce.Fecha And cs.Aplicada = 1)", IdEmpresa, IdEntrada), "ValidaSalidas")
    '        If ds.Tables(0).Rows(0).Item(0) > 0 Then
    '            Return False
    '        Else
    '            Return True
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '        Return False
    '    End Try
    'End Function

    Private Function PermiteDesaplicarEntradavsTraslados(IdEntrada As String) As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("SELECT COALESCE(COUNT(ced.Id),0) 
                                                 FROM ciEntradasDetalle AS ced
												 INNER JOIN ciEntradas AS ce ON 
                                                    ce.id_empresa = ced.id_empresa AND 
                                                    ce.IdEntrada = ced.IdEntrada
												 WHERE ced.id_empresa = {0} AND ced.IdEntrada = '{1}'
												 AND ced.Id IN (
                                                                    SELECT ctd.Id 
                                                                    FROM ciTrasladosDetalle AS ctd 
                                                                    INNER JOIN ciTraslados AS ct ON 
                                                                        ctd.id_empresa = ct.id_empresa AND 
												                        ctd.IdTraslado = ct.IdTraslado 
                                                                    WHERE ctd.id_empresa = ce.id_empresa
												                    AND ct.Fecha >= ce.Fecha 
                                                                    And ct.Aplicado = 1
                                                                )", IdEmpresa, IdEntrada), "ValidaTraslados")
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub ceRegalias_CheckedChanged(sender As Object, e As EventArgs) Handles ceRegalias.CheckedChanged
        If ceRegalias.Checked = True Then
            CargarProductosRegalias()
        Else
            BodegaRegalia = 0
            glueBodegaM.EditValue = AsignarBodegaPrincipal()
        End If
    End Sub

    Private Function AsignarBodegaPrincipal() As Integer
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select COALESCE(IdBodega,1) From ciBodegas Where id_empresa = {0} And [Bodega Principal] = 1", IdEmpresa), "BP")
        If ds Is Nothing Then
            Return 1
        ElseIf ds.Tables(0).Rows.Count = 0 Then
            Return 1
        Else
            Return ds.Tables(0).Rows(0).Item(0)
        End If
    End Function

    Private Sub glueBodegaM_Popup(sender As Object, e As EventArgs) Handles glueBodegaM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRAL_Popup(sender As Object, e As EventArgs) Handles glueRAL.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRIR_Popup(sender As Object, e As EventArgs) Handles glueRIR.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub GridLookUpEdit1_Popup(sender As Object, e As EventArgs) Handles GridLookUpEdit1.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class