<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrFacturaDetalle
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Designer
    'It can be modified using the Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.detalle = New DevExpress.XtraReports.UI.DetailBand()
        Me.producto = New DevExpress.XtraReports.UI.XRTable()
        Me.detailTableRow = New DevExpress.XtraReports.UI.XRTableRow()
        Me.quantity = New DevExpress.XtraReports.UI.XRTableCell()
        Me.productName = New DevExpress.XtraReports.UI.XRTableCell()
        Me.unitPrice = New DevExpress.XtraReports.UI.XRTableCell()
        Me.lineTotal = New DevExpress.XtraReports.UI.XRTableCell()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.encabezado = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.direccionCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.credito = New DevExpress.XtraReports.UI.XRLabel()
        Me.plazo = New DevExpress.XtraReports.UI.XRLabel()
        Me.contado = New DevExpress.XtraReports.UI.XRLabel()
        Me.fecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.cliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.baseControlStyle = New DevExpress.XtraReports.UI.XRControlStyle()
        Me.LineTotalCalcField = New DevExpress.XtraReports.UI.CalculatedField()
        Me.InvoiceDateParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.QuantityParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.UnitPriceParameter = New DevExpress.XtraReports.Parameters.Parameter()
        'Me.CentinelaMB1 = New CentinelaME.CentinelaMB()
        'Me.FacturasTableAdapter = New CentinelaME.CentinelaMBTableAdapters.facturasTableAdapter()
        Me.total = New DevExpress.XtraReports.UI.XRLabel()
        Me.pie = New DevExpress.XtraReports.UI.GroupFooterBand()
        CType(Me.producto, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.CentinelaMB1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'detalle
        '
        Me.detalle.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.producto})
        Me.detalle.HeightF = 23.0!
        Me.detalle.KeepTogether = True
        Me.detalle.Name = "detalle"
        Me.detalle.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.detalle.StyleName = "baseControlStyle"
        Me.detalle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'producto
        '
        Me.producto.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.producto.Name = "producto"
        Me.producto.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.detailTableRow})
        Me.producto.SizeF = New System.Drawing.SizeF(774.3749!, 23.0!)
        Me.producto.StylePriority.UseFont = False
        '
        'detailTableRow
        '
        Me.detailTableRow.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.quantity, Me.productName, Me.unitPrice, Me.lineTotal})
        Me.detailTableRow.Name = "detailTableRow"
        Me.detailTableRow.Weight = 10.58R
        '
        'quantity
        '
        Me.quantity.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.quantity.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cantidad]")})
        Me.quantity.Name = "quantity"
        Me.quantity.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 0, 100.0!)
        Me.quantity.StylePriority.UseBorders = False
        Me.quantity.StylePriority.UsePadding = False
        Me.quantity.StylePriority.UseTextAlignment = False
        Me.quantity.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.quantity.Weight = 0.25872026842754409R
        '
        'productName
        '
        Me.productName.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.productName.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion]")})
        Me.productName.Name = "productName"
        Me.productName.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 0, 100.0!)
        Me.productName.StylePriority.UseBorders = False
        Me.productName.StylePriority.UsePadding = False
        Me.productName.StylePriority.UseTextAlignment = False
        Me.productName.Text = "Descripcion"
        Me.productName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.productName.Weight = 1.0597581397912754R
        '
        'unitPrice
        '
        Me.unitPrice.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.unitPrice.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[precioUnitario]")})
        Me.unitPrice.Name = "unitPrice"
        Me.unitPrice.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 0, 100.0!)
        Me.unitPrice.StylePriority.UseBorders = False
        Me.unitPrice.StylePriority.UsePadding = False
        Me.unitPrice.StylePriority.UseTextAlignment = False
        Me.unitPrice.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.unitPrice.TextFormatString = "{0:$0.00}"
        Me.unitPrice.Weight = 0.37313148578567479R
        '
        'lineTotal
        '
        Me.lineTotal.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lineTotal.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[total]")})
        Me.lineTotal.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lineTotal.Name = "lineTotal"
        Me.lineTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 0, 100.0!)
        Me.lineTotal.StylePriority.UseBorders = False
        Me.lineTotal.StylePriority.UseFont = False
        Me.lineTotal.StylePriority.UseForeColor = False
        Me.lineTotal.StylePriority.UsePadding = False
        Me.lineTotal.StylePriority.UseTextAlignment = False
        Me.lineTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lineTotal.TextFormatString = "{0:n2}"
        Me.lineTotal.Weight = 0.35766058168823744R
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.StylePriority.UseBackColor = False
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'encabezado
        '
        Me.encabezado.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.direccionCliente, Me.credito, Me.plazo, Me.contado, Me.fecha, Me.cliente})
        Me.encabezado.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("InvoiceNumber", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.encabezado.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
        Me.encabezado.HeightF = 145.347!
        Me.encabezado.Name = "encabezado"
        Me.encabezado.RepeatEveryPage = True
        Me.encabezado.StyleName = "baseControlStyle"
        Me.encabezado.StylePriority.UseBackColor = False
        '
        'direccionCliente
        '
        Me.direccionCliente.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.direccionCliente.CanShrink = True
        Me.direccionCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion]")})
        Me.direccionCliente.Font = New DevExpress.Drawing.DXFont("Segoe UI", 12.0!)
        Me.direccionCliente.LocationFloat = New DevExpress.Utils.PointFloat(0!, 117.9165!)
        Me.direccionCliente.Name = "direccionCliente"
        Me.direccionCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.direccionCliente.SizeF = New System.Drawing.SizeF(774.3749!, 27.29164!)
        Me.direccionCliente.StylePriority.UseBorders = False
        Me.direccionCliente.StylePriority.UseFont = False
        Me.direccionCliente.StylePriority.UsePadding = False
        Me.direccionCliente.Text = "Direccion"
        '
        'credito
        '
        Me.credito.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.credito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito], 'X', '')")})
        Me.credito.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.credito.LocationFloat = New DevExpress.Utils.PointFloat(584.8706!, 40.62484!)
        Me.credito.Multiline = True
        Me.credito.Name = "credito"
        Me.credito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.credito.SizeF = New System.Drawing.SizeF(31.24997!, 25.0!)
        Me.credito.StylePriority.UseBorders = False
        Me.credito.StylePriority.UseFont = False
        Me.credito.StylePriority.UsePadding = False
        Me.credito.StylePriority.UseTextAlignment = False
        Me.credito.Text = "XrTableCell4"
        Me.credito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'plazo
        '
        Me.plazo.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.plazo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[diaCredito]")})
        Me.plazo.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.plazo.LocationFloat = New DevExpress.Utils.PointFloat(667.9412!, 40.62484!)
        Me.plazo.Multiline = True
        Me.plazo.Name = "plazo"
        Me.plazo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.plazo.SizeF = New System.Drawing.SizeF(106.4337!, 25.0!)
        Me.plazo.StylePriority.UseBorders = False
        Me.plazo.StylePriority.UseFont = False
        Me.plazo.StylePriority.UsePadding = False
        Me.plazo.StylePriority.UseTextAlignment = False
        Me.plazo.Text = "XrTableCell8"
        Me.plazo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'contado
        '
        Me.contado.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.contado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(![Credito], 'X', '')")})
        Me.contado.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.contado.LocationFloat = New DevExpress.Utils.PointFloat(584.8706!, 65.62484!)
        Me.contado.Multiline = True
        Me.contado.Name = "contado"
        Me.contado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.contado.SizeF = New System.Drawing.SizeF(31.24997!, 25.0!)
        Me.contado.StylePriority.UseBorders = False
        Me.contado.StylePriority.UseFont = False
        Me.contado.StylePriority.UsePadding = False
        Me.contado.StylePriority.UseTextAlignment = False
        Me.contado.Text = "XrTableCell2"
        Me.contado.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'fecha
        '
        Me.fecha.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.fecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.fecha.Font = New DevExpress.Drawing.DXFont("Segoe UI", 11.0!)
        Me.fecha.LocationFloat = New DevExpress.Utils.PointFloat(667.9412!, 65.62484!)
        Me.fecha.Multiline = True
        Me.fecha.Name = "fecha"
        Me.fecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.fecha.SizeF = New System.Drawing.SizeF(106.4337!, 25.0!)
        Me.fecha.StylePriority.UseBorders = False
        Me.fecha.StylePriority.UseFont = False
        Me.fecha.StylePriority.UsePadding = False
        Me.fecha.StylePriority.UseTextAlignment = False
        Me.fecha.Text = "XrTableCell7"
        Me.fecha.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        Me.fecha.TextFormatString = "{0:d/M/yy}"
        '
        'cliente
        '
        Me.cliente.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.cliente.CanShrink = True
        Me.cliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[cliente]")})
        Me.cliente.Font = New DevExpress.Drawing.DXFont("Segoe UI", 12.0!)
        Me.cliente.LocationFloat = New DevExpress.Utils.PointFloat(0!, 90.62484!)
        Me.cliente.Name = "cliente"
        Me.cliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.cliente.SizeF = New System.Drawing.SizeF(774.3749!, 27.29165!)
        Me.cliente.StylePriority.UseBorders = False
        Me.cliente.StylePriority.UseFont = False
        Me.cliente.StylePriority.UsePadding = False
        Me.cliente.Text = "cliente"
        '
        'baseControlStyle
        '
        Me.baseControlStyle.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.baseControlStyle.Name = "baseControlStyle"
        Me.baseControlStyle.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        '
        'LineTotalCalcField
        '
        Me.LineTotalCalcField.DisplayName = "LineTotal"
        Me.LineTotalCalcField.Expression = "[Parameters.UnitPriceParameter] * [Parameters.QuantityParameter]"
        Me.LineTotalCalcField.FieldType = DevExpress.XtraReports.UI.FieldType.[Decimal]
        Me.LineTotalCalcField.Name = "LineTotalCalcField"
        '
        'InvoiceDateParameter
        '
        Me.InvoiceDateParameter.Name = "InvoiceDateParameter"
        Me.InvoiceDateParameter.Type = GetType(Date)
        Me.InvoiceDateParameter.ValueInfo = "2020-12-01"
        Me.InvoiceDateParameter.Visible = False
        '
        'QuantityParameter
        '
        Me.QuantityParameter.Name = "QuantityParameter"
        Me.QuantityParameter.Type = GetType(Decimal)
        Me.QuantityParameter.ValueInfo = "1"
        Me.QuantityParameter.Visible = False
        '
        'UnitPriceParameter
        '
        Me.UnitPriceParameter.Name = "UnitPriceParameter"
        Me.UnitPriceParameter.Type = GetType(Decimal)
        Me.UnitPriceParameter.ValueInfo = "5752.94"
        Me.UnitPriceParameter.Visible = False
        '
        'CentinelaMB1
        ''
        'Me.CentinelaMB1.DataSetName = "CentinelaMB"
        'Me.CentinelaMB1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FacturasTableAdapter
        '
        'Me.FacturasTableAdapter.ClearBeforeFill = True
        '
        'total
        '
        Me.total.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.total.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([total])")})
        Me.total.Font = New DevExpress.Drawing.DXFont("Segoe UI", 16.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.total.LocationFloat = New DevExpress.Utils.PointFloat(647.8187!, 10.00001!)
        Me.total.Multiline = True
        Me.total.Name = "total"
        Me.total.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.total.SizeF = New System.Drawing.SizeF(126.5562!, 36.48939!)
        Me.total.StylePriority.UseBorders = False
        Me.total.StylePriority.UseFont = False
        Me.total.StylePriority.UsePadding = False
        Me.total.StylePriority.UseTextAlignment = False
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.total.Summary = XrSummary1
        Me.total.Text = "XrTableCell7"
        Me.total.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        Me.total.TextFormatString = "{0:n2}"
        '
        'pie
        '
        Me.pie.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.total})
        Me.pie.HeightF = 103.9866!
        Me.pie.KeepTogether = True
        Me.pie.Name = "pie"
        Me.pie.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBandExceptLastEntry
        Me.pie.PrintAtBottom = True
        Me.pie.RepeatEveryPage = True
        '
        'xrFacturaDetalle
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.detalle, Me.TopMargin, Me.BottomMargin, Me.encabezado, Me.pie})
        Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.LineTotalCalcField})
        'Me.ComponentStorage.AddRange(New System.ComponentModel.IComponent() {Me.CentinelaMB1})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(0, 0, 0, 0)
        Me.PageHeight = 550
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.InvoiceDateParameter, Me.QuantityParameter, Me.UnitPriceParameter})
        Me.StyleSheet.AddRange(New DevExpress.XtraReports.UI.XRControlStyle() {Me.baseControlStyle})
        Me.Version = "18.2"
        CType(Me.producto, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.CentinelaMB1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents detalle As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents producto As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents detailTableRow As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents quantity As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents productName As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents unitPrice As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents lineTotal As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents baseControlStyle As DevExpress.XtraReports.UI.XRControlStyle
    Friend WithEvents LineTotalCalcField As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents InvoiceDateParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents QuantityParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents UnitPriceParameter As DevExpress.XtraReports.Parameters.Parameter
    'Friend WithEvents CentinelaMB1 As CentinelaMB
    'Friend WithEvents FacturasTableAdapter As CentinelaMBTableAdapters.facturasTableAdapter
    Friend WithEvents encabezado As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents cliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents total As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents pie As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents credito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents plazo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents contado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents fecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents direccionCliente As DevExpress.XtraReports.UI.XRLabel
End Class
