<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class PlantillaFacturaParalela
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
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.EncabezadoFactura = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.PieFactura = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.lblLineaGranTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSumTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescuentoFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIVA = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTotalExcento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalFacturaDos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorLetras = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotDescuentoValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorFacturaCordobas = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorFacturaDolares = New DevExpress.XtraReports.UI.XRLabel()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrsrDF = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrEF = New DevExpress.XtraReports.UI.XRSubreport()
        Me.ghFactura = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.xpLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lblNoFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdVendedor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblVendedor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescripcion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDiasCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFechaVencimiento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUCCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTelefono = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCelular = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdDepartamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccionEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdMunicipio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMunicipio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMoneda = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRucCedulaEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcaContado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTelefonoEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblGerenteGeneral = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAutorizacionDGI = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcaCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDepartamento = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'EncabezadoFactura
        '
        Me.EncabezadoFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblMarcaCredito, Me.lblMarcaContado, Me.lblDia, Me.lblAño, Me.lblMes, Me.lblDiasCredito, Me.lblTelefono, Me.lblFecha, Me.lblRUCCedula, Me.lblMunicipio, Me.lblAutorizacionDGI, Me.lblGerenteGeneral, Me.lblIdEmpresa, Me.lblDepartamento, Me.lblEmpresa, Me.lblRucCedulaEmpresa, Me.lblDireccionEmpresa, Me.lblIdDepartamento, Me.lblTelefonoEmpresa, Me.lblCelular, Me.lblFechaVencimiento, Me.lblDireccion, Me.lblDescripcion, Me.lblIdVendedor, Me.lblMoneda, Me.lblIdMunicipio, Me.lblVendedor, Me.lblCredito, Me.lblIdCliente, Me.lblIdFactura, Me.lblCliente, Me.lblNoFactura, Me.xpLogo})
        Me.EncabezadoFactura.HeightF = 69.00003!
        Me.EncabezadoFactura.Name = "EncabezadoFactura"
        '
        'PieFactura
        '
        Me.PieFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblLineaGranTotal, Me.lblSumTotalFactura, Me.lblSubTotalFactura, Me.lblDescuentoFactura, Me.lblIVA, Me.lblTotalExcento, Me.lblSubTotalFacturaDos, Me.lblValorLetras, Me.rotDescuentoValor, Me.lblValorFacturaCordobas, Me.lblValorFacturaDolares})
        Me.PieFactura.Name = "PieFactura"
        '
        'lblLineaGranTotal
        '
        Me.lblLineaGranTotal.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat('GRAN TOTAL C$ ', FormatString('{0:n2}',[Valor Factura Cordobas]), ' TC: '" &
                    ", [Tipo Cambio])")})
        Me.lblLineaGranTotal.Font = New DevExpress.Drawing.DXFont("Times New Roman", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblLineaGranTotal.LocationFloat = New DevExpress.Utils.PointFloat(245.8332!, 23.00002!)
        Me.lblLineaGranTotal.Multiline = True
        Me.lblLineaGranTotal.Name = "lblLineaGranTotal"
        Me.lblLineaGranTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblLineaGranTotal.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblLineaGranTotal.StylePriority.UseFont = False
        '
        'lblSumTotalFactura
        '
        Me.lblSumTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Total Factura]) + [IVA] - Sum([Descuento Valor])")})
        Me.lblSumTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSumTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(545.8333!, 0!)
        Me.lblSumTotalFactura.Multiline = True
        Me.lblSumTotalFactura.Name = "lblSumTotalFactura"
        Me.lblSumTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSumTotalFactura.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblSumTotalFactura.StylePriority.UseFont = False
        Me.lblSumTotalFactura.StylePriority.UseTextAlignment = False
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lblSumTotalFactura.Summary = XrSummary1
        Me.lblSumTotalFactura.Text = "lblSumTotalFactura"
        Me.lblSumTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSumTotalFactura.TextFormatString = "{0:$0.00}"
        '
        'lblSubTotalFactura
        '
        Me.lblSubTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total Factura]")})
        Me.lblSubTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(445.8334!, 0!)
        Me.lblSubTotalFactura.Multiline = True
        Me.lblSubTotalFactura.Name = "lblSubTotalFactura"
        Me.lblSubTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSubTotalFactura.SizeF = New System.Drawing.SizeF(99.99994!, 23.0!)
        Me.lblSubTotalFactura.StylePriority.UseFont = False
        Me.lblSubTotalFactura.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFactura.Text = "lblSubTotalFactura"
        Me.lblSubTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFactura.TextFormatString = "{0:n2}"
        '
        'lblDescuentoFactura
        '
        Me.lblDescuentoFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Descuento Valor])")})
        Me.lblDescuentoFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblDescuentoFactura.LocationFloat = New DevExpress.Utils.PointFloat(345.8333!, 0!)
        Me.lblDescuentoFactura.Multiline = True
        Me.lblDescuentoFactura.Name = "lblDescuentoFactura"
        Me.lblDescuentoFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDescuentoFactura.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblDescuentoFactura.StylePriority.UseFont = False
        Me.lblDescuentoFactura.StylePriority.UseTextAlignment = False
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lblDescuentoFactura.Summary = XrSummary2
        Me.lblDescuentoFactura.Text = "lblDescuentoFactura"
        Me.lblDescuentoFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblDescuentoFactura.TextFormatString = "{0:n2}"
        '
        'lblIVA
        '
        Me.lblIVA.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IVA]")})
        Me.lblIVA.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblIVA.LocationFloat = New DevExpress.Utils.PointFloat(245.8332!, 0!)
        Me.lblIVA.Multiline = True
        Me.lblIVA.Name = "lblIVA"
        Me.lblIVA.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIVA.SizeF = New System.Drawing.SizeF(99.99997!, 23.0!)
        Me.lblIVA.StylePriority.UseFont = False
        Me.lblIVA.StylePriority.UseTextAlignment = False
        Me.lblIVA.Text = "[IVA]"
        Me.lblIVA.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblIVA.TextFormatString = "{0:n2}"
        '
        'lblTotalExcento
        '
        Me.lblTotalExcento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total Excento]")})
        Me.lblTotalExcento.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTotalExcento.LocationFloat = New DevExpress.Utils.PointFloat(145.8333!, 0!)
        Me.lblTotalExcento.Multiline = True
        Me.lblTotalExcento.Name = "lblTotalExcento"
        Me.lblTotalExcento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTotalExcento.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblTotalExcento.StylePriority.UseFont = False
        Me.lblTotalExcento.StylePriority.UseTextAlignment = False
        Me.lblTotalExcento.Text = "lblTotalExcento"
        Me.lblTotalExcento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTotalExcento.TextFormatString = "{0:n2}"
        '
        'lblSubTotalFacturaDos
        '
        Me.lblSubTotalFacturaDos.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total 2]")})
        Me.lblSubTotalFacturaDos.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFacturaDos.LocationFloat = New DevExpress.Utils.PointFloat(45.83333!, 0!)
        Me.lblSubTotalFacturaDos.Multiline = True
        Me.lblSubTotalFacturaDos.Name = "lblSubTotalFacturaDos"
        Me.lblSubTotalFacturaDos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSubTotalFacturaDos.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblSubTotalFacturaDos.StylePriority.UseFont = False
        Me.lblSubTotalFacturaDos.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFacturaDos.Text = "lblSubTotalFacturaDos"
        Me.lblSubTotalFacturaDos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFacturaDos.TextFormatString = "{0:n2}"
        '
        'lblValorLetras
        '
        Me.lblValorLetras.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Letras]")})
        Me.lblValorLetras.LocationFloat = New DevExpress.Utils.PointFloat(645.8333!, 0!)
        Me.lblValorLetras.Multiline = True
        Me.lblValorLetras.Name = "lblValorLetras"
        Me.lblValorLetras.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblValorLetras.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblValorLetras.Text = "lblValorLetras"
        '
        'rotDescuentoValor
        '
        Me.rotDescuentoValor.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotDescuentoValor.LocationFloat = New DevExpress.Utils.PointFloat(345.8333!, 22.99999!)
        Me.rotDescuentoValor.Multiline = True
        Me.rotDescuentoValor.Name = "rotDescuentoValor"
        Me.rotDescuentoValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotDescuentoValor.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotDescuentoValor.StylePriority.UseFont = False
        Me.rotDescuentoValor.StylePriority.UseTextAlignment = False
        Me.rotDescuentoValor.Text = "Descuento Aplicado:"
        Me.rotDescuentoValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblValorFacturaCordobas
        '
        Me.lblValorFacturaCordobas.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Factura Cordobas]")})
        Me.lblValorFacturaCordobas.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblValorFacturaCordobas.LocationFloat = New DevExpress.Utils.PointFloat(445.8333!, 22.99999!)
        Me.lblValorFacturaCordobas.Multiline = True
        Me.lblValorFacturaCordobas.Name = "lblValorFacturaCordobas"
        Me.lblValorFacturaCordobas.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblValorFacturaCordobas.SizeF = New System.Drawing.SizeF(99.99994!, 23.0!)
        Me.lblValorFacturaCordobas.StylePriority.UseFont = False
        Me.lblValorFacturaCordobas.StylePriority.UseTextAlignment = False
        Me.lblValorFacturaCordobas.Text = "lblValorFacturaCordobas"
        Me.lblValorFacturaCordobas.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorFacturaCordobas.TextFormatString = "{0:n2}"
        '
        'lblValorFacturaDolares
        '
        Me.lblValorFacturaDolares.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Factura Dolares]")})
        Me.lblValorFacturaDolares.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblValorFacturaDolares.LocationFloat = New DevExpress.Utils.PointFloat(545.8333!, 22.99999!)
        Me.lblValorFacturaDolares.Multiline = True
        Me.lblValorFacturaDolares.Name = "lblValorFacturaDolares"
        Me.lblValorFacturaDolares.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblValorFacturaDolares.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblValorFacturaDolares.StylePriority.UseFont = False
        Me.lblValorFacturaDolares.StylePriority.UseTextAlignment = False
        Me.lblValorFacturaDolares.Text = "lblValorFacturaCordobas"
        Me.lblValorFacturaDolares.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorFacturaDolares.TextFormatString = "{0:n2}"
        '
        'Detail
        '
        Me.Detail.HeightF = 0!
        Me.Detail.Name = "Detail"
        '
        'xrsrDF
        '
        Me.xrsrDF.CanShrink = True
        Me.xrsrDF.LocationFloat = New DevExpress.Utils.PointFloat(245.8332!, 0!)
        Me.xrsrDF.Name = "xrsrDF"
        Me.xrsrDF.SizeF = New System.Drawing.SizeF(564.1666!, 23.0!)
        '
        'xrsrEF
        '
        Me.xrsrEF.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrsrEF.Name = "xrsrEF"
        Me.xrsrEF.SizeF = New System.Drawing.SizeF(245.8332!, 23.0!)
        '
        'ghFactura
        '
        Me.ghFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrDF, Me.xrsrEF})
        Me.ghFactura.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("[IdFactura]", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghFactura.HeightF = 23.0!
        Me.ghFactura.Name = "ghFactura"
        '
        'xpLogo
        '
        Me.xpLogo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageSource", "[logo]")})
        Me.xpLogo.LocationFloat = New DevExpress.Utils.PointFloat(740.6251!, 0!)
        Me.xpLogo.Name = "xpLogo"
        Me.xpLogo.SizeF = New System.Drawing.SizeF(69.37482!, 41.99998!)
        Me.xpLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'lblNoFactura
        '
        Me.lblNoFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoFactura]")})
        Me.lblNoFactura.LocationFloat = New DevExpress.Utils.PointFloat(585.4165!, 0!)
        Me.lblNoFactura.Multiline = True
        Me.lblNoFactura.Name = "lblNoFactura"
        Me.lblNoFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNoFactura.SizeF = New System.Drawing.SizeF(62.5!, 23.0!)
        Me.lblNoFactura.StylePriority.UseTextAlignment = False
        Me.lblNoFactura.Text = "NoFactura"
        Me.lblNoFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lblIdVendedor
        '
        Me.lblIdVendedor.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdVendedor]")})
        Me.lblIdVendedor.LocationFloat = New DevExpress.Utils.PointFloat(647.9165!, 0!)
        Me.lblIdVendedor.Multiline = True
        Me.lblIdVendedor.Name = "lblIdVendedor"
        Me.lblIdVendedor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdVendedor.SizeF = New System.Drawing.SizeF(76.04165!, 23.0!)
        Me.lblIdVendedor.Text = "IdVendedor"
        '
        'lblVendedor
        '
        Me.lblVendedor.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Vendedor]")})
        Me.lblVendedor.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblVendedor.Multiline = True
        Me.lblVendedor.Name = "lblVendedor"
        Me.lblVendedor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblVendedor.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblVendedor.Text = "Vendedor"
        '
        'lblDescripcion
        '
        Me.lblDescripcion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion]")})
        Me.lblDescripcion.LocationFloat = New DevExpress.Utils.PointFloat(153.1249!, 23.00002!)
        Me.lblDescripcion.Multiline = True
        Me.lblDescripcion.Name = "lblDescripcion"
        Me.lblDescripcion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDescripcion.SizeF = New System.Drawing.SizeF(77.08316!, 23.0!)
        Me.lblDescripcion.Text = "Descripcion"
        '
        'lblFecha
        '
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(565.0008!, 45.99999!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(69.79181!, 23.0!)
        Me.lblFecha.Text = "Fecha"
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblCredito
        '
        Me.lblCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Credito]")})
        Me.lblCredito.LocationFloat = New DevExpress.Utils.PointFloat(230.2081!, 0!)
        Me.lblCredito.Multiline = True
        Me.lblCredito.Name = "lblCredito"
        Me.lblCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCredito.SizeF = New System.Drawing.SizeF(94.79166!, 23.0!)
        Me.lblCredito.Text = "Credito"
        '
        'lblDiasCredito
        '
        Me.lblDiasCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dias Credito]")})
        Me.lblDiasCredito.LocationFloat = New DevExpress.Utils.PointFloat(702.501!, 46.00003!)
        Me.lblDiasCredito.Multiline = True
        Me.lblDiasCredito.Name = "lblDiasCredito"
        Me.lblDiasCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDiasCredito.SizeF = New System.Drawing.SizeF(63.54187!, 23.0!)
        Me.lblDiasCredito.Text = "[Dias Credito]"
        '
        'lblFechaVencimiento
        '
        Me.lblFechaVencimiento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha Vencimiento]")})
        Me.lblFechaVencimiento.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.0!)
        Me.lblFechaVencimiento.Multiline = True
        Me.lblFechaVencimiento.Name = "lblFechaVencimiento"
        Me.lblFechaVencimiento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFechaVencimiento.SizeF = New System.Drawing.SizeF(78.12495!, 23.0!)
        Me.lblFechaVencimiento.Text = "[Fecha Vencimiento]"
        Me.lblFechaVencimiento.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblIdCliente
        '
        Me.lblIdCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdCliente]")})
        Me.lblIdCliente.LocationFloat = New DevExpress.Utils.PointFloat(324.9998!, 0!)
        Me.lblIdCliente.Multiline = True
        Me.lblIdCliente.Name = "lblIdCliente"
        Me.lblIdCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdCliente.SizeF = New System.Drawing.SizeF(94.79164!, 23.0!)
        Me.lblIdCliente.Text = "IdCliente"
        '
        'lblCliente
        '
        Me.lblCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cliente]")})
        Me.lblCliente.LocationFloat = New DevExpress.Utils.PointFloat(519.7913!, 0!)
        Me.lblCliente.Multiline = True
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCliente.SizeF = New System.Drawing.SizeF(65.62518!, 23.0!)
        Me.lblCliente.Text = "[Cliente]"
        '
        'lblDireccion
        '
        Me.lblDireccion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion]")})
        Me.lblDireccion.LocationFloat = New DevExpress.Utils.PointFloat(230.2081!, 23.0!)
        Me.lblDireccion.Multiline = True
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDireccion.SizeF = New System.Drawing.SizeF(76.04166!, 23.00001!)
        Me.lblDireccion.Text = "[Direccion]"
        '
        'lblRUCCedula
        '
        Me.lblRUCCedula.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC-Cedula]")})
        Me.lblRUCCedula.LocationFloat = New DevExpress.Utils.PointFloat(491.0422!, 46.00002!)
        Me.lblRUCCedula.Multiline = True
        Me.lblRUCCedula.Name = "lblRUCCedula"
        Me.lblRUCCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRUCCedula.SizeF = New System.Drawing.SizeF(73.9586!, 23.0!)
        Me.lblRUCCedula.Text = "[RUC-Cedula]"
        '
        'lblTelefono
        '
        Me.lblTelefono.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Telefono]")})
        Me.lblTelefono.LocationFloat = New DevExpress.Utils.PointFloat(634.7927!, 46.00003!)
        Me.lblTelefono.Multiline = True
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTelefono.SizeF = New System.Drawing.SizeF(67.70831!, 23.0!)
        Me.lblTelefono.Text = "[Telefono]"
        '
        'lblCelular
        '
        Me.lblCelular.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Celular]")})
        Me.lblCelular.LocationFloat = New DevExpress.Utils.PointFloat(78.12495!, 23.0!)
        Me.lblCelular.Multiline = True
        Me.lblCelular.Name = "lblCelular"
        Me.lblCelular.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCelular.SizeF = New System.Drawing.SizeF(74.99998!, 23.0!)
        Me.lblCelular.Text = "[Celular]"
        '
        'lblIdDepartamento
        '
        Me.lblIdDepartamento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdDepartamento]")})
        Me.lblIdDepartamento.LocationFloat = New DevExpress.Utils.PointFloat(384.3744!, 23.00002!)
        Me.lblIdDepartamento.Multiline = True
        Me.lblIdDepartamento.Name = "lblIdDepartamento"
        Me.lblIdDepartamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdDepartamento.SizeF = New System.Drawing.SizeF(73.95837!, 23.0!)
        Me.lblIdDepartamento.Text = "[IdDepartamento]"
        '
        'lblDireccionEmpresa
        '
        Me.lblDireccionEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion Empresa]")})
        Me.lblDireccionEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(458.3328!, 23.00002!)
        Me.lblDireccionEmpresa.Multiline = True
        Me.lblDireccionEmpresa.Name = "lblDireccionEmpresa"
        Me.lblDireccionEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDireccionEmpresa.SizeF = New System.Drawing.SizeF(61.45856!, 23.0!)
        Me.lblDireccionEmpresa.Text = "lblDireccionEmpresa"
        '
        'lblIdMunicipio
        '
        Me.lblIdMunicipio.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdMunicipio]")})
        Me.lblIdMunicipio.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 0!)
        Me.lblIdMunicipio.Multiline = True
        Me.lblIdMunicipio.Name = "lblIdMunicipio"
        Me.lblIdMunicipio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdMunicipio.SizeF = New System.Drawing.SizeF(53.12494!, 23.0!)
        Me.lblIdMunicipio.Text = "[IdMunicipio]"
        '
        'lblMunicipio
        '
        Me.lblMunicipio.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Municipio]")})
        Me.lblMunicipio.LocationFloat = New DevExpress.Utils.PointFloat(428.5422!, 46.00002!)
        Me.lblMunicipio.Multiline = True
        Me.lblMunicipio.Name = "lblMunicipio"
        Me.lblMunicipio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMunicipio.SizeF = New System.Drawing.SizeF(62.5!, 23.0!)
        Me.lblMunicipio.Text = "[Municipio]"
        '
        'lblMoneda
        '
        Me.lblMoneda.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMoneda.LocationFloat = New DevExpress.Utils.PointFloat(153.1249!, 0!)
        Me.lblMoneda.Multiline = True
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMoneda.SizeF = New System.Drawing.SizeF(77.08315!, 23.0!)
        Me.lblMoneda.Text = "[Moneda]"
        '
        'lblIdFactura
        '
        Me.lblIdFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdFactura]")})
        Me.lblIdFactura.LocationFloat = New DevExpress.Utils.PointFloat(419.7914!, 0!)
        Me.lblIdFactura.Multiline = True
        Me.lblIdFactura.Name = "lblIdFactura"
        Me.lblIdFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdFactura.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblIdFactura.Text = "IdFactura"
        '
        'lblIdEmpresa
        '
        Me.lblIdEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[id_empresa]")})
        Me.lblIdEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(168.7501!, 46.0!)
        Me.lblIdEmpresa.Multiline = True
        Me.lblIdEmpresa.Name = "lblIdEmpresa"
        Me.lblIdEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdEmpresa.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lblIdEmpresa.Text = "id_empresa"
        '
        'lblRucCedulaEmpresa
        '
        Me.lblRucCedulaEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ruc-cedula-empresa ]")})
        Me.lblRucCedulaEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(519.7912!, 23.0!)
        Me.lblRucCedulaEmpresa.Multiline = True
        Me.lblRucCedulaEmpresa.Name = "lblRucCedulaEmpresa"
        Me.lblRucCedulaEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRucCedulaEmpresa.SizeF = New System.Drawing.SizeF(85.41675!, 23.0!)
        Me.lblRucCedulaEmpresa.Text = "lblRucCedulaEmpresa"
        '
        'lblEmpresa
        '
        Me.lblEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Empresa]")})
        Me.lblEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(0!, 46.0!)
        Me.lblEmpresa.Multiline = True
        Me.lblEmpresa.Name = "lblEmpresa"
        Me.lblEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEmpresa.SizeF = New System.Drawing.SizeF(100.0!, 22.99998!)
        Me.lblEmpresa.Text = "lblEmpresa"
        '
        'lblMarcaContado
        '
        Me.lblMarcaContado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = false, 'X', '')")})
        Me.lblMarcaContado.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaContado.LocationFloat = New DevExpress.Utils.PointFloat(673.9579!, 23.00005!)
        Me.lblMarcaContado.Multiline = True
        Me.lblMarcaContado.Name = "lblMarcaContado"
        Me.lblMarcaContado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMarcaContado.SizeF = New System.Drawing.SizeF(31.25!, 22.99999!)
        Me.lblMarcaContado.StylePriority.UseFont = False
        Me.lblMarcaContado.Text = "Contado"
        Me.lblMarcaContado.Visible = False
        '
        'lblTelefonoEmpresa
        '
        Me.lblTelefonoEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Telefono Empresa]")})
        Me.lblTelefonoEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(306.2498!, 23.00002!)
        Me.lblTelefonoEmpresa.Multiline = True
        Me.lblTelefonoEmpresa.Name = "lblTelefonoEmpresa"
        Me.lblTelefonoEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTelefonoEmpresa.SizeF = New System.Drawing.SizeF(78.12469!, 23.0!)
        Me.lblTelefonoEmpresa.Text = "lblTelefonoEmpresa"
        '
        'lblGerenteGeneral
        '
        Me.lblGerenteGeneral.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[gerente_general]")})
        Me.lblGerenteGeneral.LocationFloat = New DevExpress.Utils.PointFloat(268.7501!, 46.0!)
        Me.lblGerenteGeneral.Multiline = True
        Me.lblGerenteGeneral.Name = "lblGerenteGeneral"
        Me.lblGerenteGeneral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblGerenteGeneral.SizeF = New System.Drawing.SizeF(90.00024!, 23.00002!)
        Me.lblGerenteGeneral.Text = "lblGerenteGeneral"
        '
        'lblAutorizacionDGI
        '
        Me.lblAutorizacionDGI.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Autorizacion DGI]")})
        Me.lblAutorizacionDGI.LocationFloat = New DevExpress.Utils.PointFloat(358.7503!, 46.00002!)
        Me.lblAutorizacionDGI.Multiline = True
        Me.lblAutorizacionDGI.Name = "lblAutorizacionDGI"
        Me.lblAutorizacionDGI.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblAutorizacionDGI.SizeF = New System.Drawing.SizeF(69.79187!, 23.0!)
        Me.lblAutorizacionDGI.Text = "lblAutorizacionDGI"
        '
        'lblDia
        '
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dia]")})
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(651.0413!, 23.00005!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(22.91663!, 22.99999!)
        Me.lblDia.Text = "[Dia]"
        Me.lblDia.TextFormatString = "{0:00}"
        Me.lblDia.Visible = False
        '
        'lblMes
        '
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Mes]")})
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(605.2079!, 22.99999!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(22.91663!, 23.0!)
        Me.lblMes.Text = "[Mes]"
        Me.lblMes.TextFormatString = "{0:00}"
        Me.lblMes.Visible = False
        '
        'lblAño
        '
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Año]")})
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(628.1246!, 23.00002!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(22.91663!, 23.00002!)
        Me.lblAño.Text = "[Año]"
        Me.lblAño.TextFormatString = "{0:0000}"
        Me.lblAño.Visible = False
        '
        'lblMarcaCredito
        '
        Me.lblMarcaCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = true, 'X', '')")})
        Me.lblMarcaCredito.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaCredito.LocationFloat = New DevExpress.Utils.PointFloat(705.2079!, 23.00005!)
        Me.lblMarcaCredito.Multiline = True
        Me.lblMarcaCredito.Name = "lblMarcaCredito"
        Me.lblMarcaCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMarcaCredito.SizeF = New System.Drawing.SizeF(31.25!, 23.0!)
        Me.lblMarcaCredito.StylePriority.UseFont = False
        Me.lblMarcaCredito.Text = "Credito"
        Me.lblMarcaCredito.Visible = False
        '
        'lblDepartamento
        '
        Me.lblDepartamento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Departamento]")})
        Me.lblDepartamento.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 46.0!)
        Me.lblDepartamento.Multiline = True
        Me.lblDepartamento.Name = "lblDepartamento"
        Me.lblDepartamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDepartamento.SizeF = New System.Drawing.SizeF(68.75014!, 23.0!)
        Me.lblDepartamento.Text = "[Departamento]"
        '
        'PlantillaFacturaParalela
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.EncabezadoFactura, Me.PieFactura, Me.Detail, Me.ghFactura})
        Me.Margins = New DevExpress.Drawing.DXMargins(23, 17, 0, 0)
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents EncabezadoFactura As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents PieFactura As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents xrsrDF As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrEF As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents ghFactura As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents lblSumTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDescuentoFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIVA As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalExcento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalFacturaDos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorLetras As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotDescuentoValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorFacturaCordobas As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorFacturaDolares As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblLineaGranTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xpLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lblNoFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdVendedor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblVendedor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDescripcion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDiasCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFechaVencimiento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDireccion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUCCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTelefono As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCelular As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdDepartamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDireccionEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdMunicipio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMunicipio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMoneda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRucCedulaEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaContado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTelefonoEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblGerenteGeneral As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAutorizacionDGI As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDepartamento As DevExpress.XtraReports.UI.XRLabel
End Class
