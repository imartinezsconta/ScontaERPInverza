<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class PlantillaROCDolares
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
        Me.DetalleROC = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblMontoROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMontoRetencion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblConcepto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTransferencia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblALMA = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.EncabezadoROC = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lblCordobas = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDolares = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblReferencia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMoneda = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUCCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblClienteContado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTipoROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCaja = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTCP = New DevExpress.XtraReports.UI.XRLabel()
        Me.baseControlStyle = New DevExpress.XtraReports.UI.XRControlStyle()
        Me.LineTotalCalcField = New DevExpress.XtraReports.UI.CalculatedField()
        Me.InvoiceDateParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.QuantityParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.UnitPriceParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.PieROC = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lblCheque = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTarjeta = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEfectivo = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorLetras = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIR = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'DetalleROC
        '
        Me.DetalleROC.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblValorLetras, Me.lblAño, Me.lblMes, Me.lblDia, Me.lblDolares, Me.lblCordobas, Me.lblIR, Me.lblALMA, Me.lblReferencia, Me.lblTarjeta, Me.lblEfectivo, Me.lblTransferencia, Me.lblCheque, Me.lblTipoROC, Me.lblMoneda, Me.lblTC, Me.lblTCP, Me.lblFecha, Me.lblIdCaja, Me.lblClienteContado, Me.lblRUCCedula, Me.lblIdCliente, Me.lblROC, Me.lblIdROC, Me.lblMontoROC, Me.lblMontoRetencion, Me.lblValorROC, Me.lblConcepto})
        Me.DetalleROC.Dpi = 96.0!
        Me.DetalleROC.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.DetalleROC.HeightF = 186.84!
        Me.DetalleROC.KeepTogether = True
        Me.DetalleROC.Name = "DetalleROC"
        Me.DetalleROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.DetalleROC.StyleName = "baseControlStyle"
        Me.DetalleROC.StylePriority.UseFont = False
        Me.DetalleROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lblMontoROC
        '
        Me.lblMontoROC.Dpi = 96.0!
        Me.lblMontoROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Monto ROC]")})
        Me.lblMontoROC.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 88.32004!)
        Me.lblMontoROC.Multiline = True
        Me.lblMontoROC.Name = "lblMontoROC"
        Me.lblMontoROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMontoROC.SizeF = New System.Drawing.SizeF(96.0!, 22.08002!)
        Me.lblMontoROC.StylePriority.UseTextAlignment = False
        Me.lblMontoROC.Text = "[Monto ROC]"
        Me.lblMontoROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblMontoROC.TextFormatString = "{0:n2}"
        '
        'lblMontoRetencion
        '
        Me.lblMontoRetencion.Dpi = 96.0!
        Me.lblMontoRetencion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Monto Retencion]")})
        Me.lblMontoRetencion.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 110.4001!)
        Me.lblMontoRetencion.Multiline = True
        Me.lblMontoRetencion.Name = "lblMontoRetencion"
        Me.lblMontoRetencion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMontoRetencion.SizeF = New System.Drawing.SizeF(96.0!, 22.08002!)
        Me.lblMontoRetencion.StylePriority.UseTextAlignment = False
        Me.lblMontoRetencion.Text = "[Monto Retencion]"
        Me.lblMontoRetencion.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblMontoRetencion.TextFormatString = "{0:n2}"
        '
        'lblValorROC
        '
        Me.lblValorROC.Dpi = 96.0!
        Me.lblValorROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor ROC]")})
        Me.lblValorROC.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 0!)
        Me.lblValorROC.Multiline = True
        Me.lblValorROC.Name = "lblValorROC"
        Me.lblValorROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblValorROC.SizeF = New System.Drawing.SizeF(107.9999!, 22.07999!)
        Me.lblValorROC.StylePriority.UseTextAlignment = False
        Me.lblValorROC.Text = "[Valor ROC]"
        Me.lblValorROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorROC.TextFormatString = "{0:n2}"
        '
        'lblConcepto
        '
        Me.lblConcepto.Dpi = 96.0!
        Me.lblConcepto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Concepto]")})
        Me.lblConcepto.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 22.07999!)
        Me.lblConcepto.Multiline = True
        Me.lblConcepto.Name = "lblConcepto"
        Me.lblConcepto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblConcepto.SizeF = New System.Drawing.SizeF(96.0!, 22.08002!)
        Me.lblConcepto.StylePriority.UseTextAlignment = False
        Me.lblConcepto.Text = "Concepto"
        Me.lblConcepto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblTransferencia
        '
        Me.lblTransferencia.Dpi = 96.0!
        Me.lblTransferencia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Transferencia]")})
        Me.lblTransferencia.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 88.32004!)
        Me.lblTransferencia.Multiline = True
        Me.lblTransferencia.Name = "lblTransferencia"
        Me.lblTransferencia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTransferencia.SizeF = New System.Drawing.SizeF(107.9999!, 22.08002!)
        Me.lblTransferencia.StylePriority.UseTextAlignment = False
        Me.lblTransferencia.Text = "Transferencia"
        Me.lblTransferencia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblALMA
        '
        Me.lblALMA.Dpi = 96.0!
        Me.lblALMA.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ALMA]")})
        Me.lblALMA.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 44.16!)
        Me.lblALMA.Multiline = True
        Me.lblALMA.Name = "lblALMA"
        Me.lblALMA.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblALMA.SizeF = New System.Drawing.SizeF(96.0!, 22.08002!)
        Me.lblALMA.StylePriority.UseTextAlignment = False
        Me.lblALMA.Text = "ALMA"
        Me.lblALMA.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblALMA.TextFormatString = "{0:n2}"
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 96.0!
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.TopMargin.StylePriority.UseBackColor = False
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 96.0!
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'EncabezadoROC
        '
        Me.EncabezadoROC.Dpi = 96.0!
        Me.EncabezadoROC.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.EncabezadoROC.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdROC", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.EncabezadoROC.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
        Me.EncabezadoROC.HeightF = 0!
        Me.EncabezadoROC.Name = "EncabezadoROC"
        Me.EncabezadoROC.RepeatEveryPage = True
        Me.EncabezadoROC.StyleName = "baseControlStyle"
        Me.EncabezadoROC.StylePriority.UseBackColor = False
        Me.EncabezadoROC.StylePriority.UseFont = False
        '
        'lblCordobas
        '
        Me.lblCordobas.Dpi = 96.0!
        Me.lblCordobas.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cordobas]")})
        Me.lblCordobas.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblCordobas.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 88.32004!)
        Me.lblCordobas.Multiline = True
        Me.lblCordobas.Name = "lblCordobas"
        Me.lblCordobas.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCordobas.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblCordobas.StylePriority.UseFont = False
        Me.lblCordobas.Text = "Cordobas"
        Me.lblCordobas.Visible = False
        '
        'lblDolares
        '
        Me.lblDolares.Dpi = 96.0!
        Me.lblDolares.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dolares]")})
        Me.lblDolares.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblDolares.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 110.4001!)
        Me.lblDolares.Multiline = True
        Me.lblDolares.Name = "lblDolares"
        Me.lblDolares.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDolares.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDolares.StylePriority.UseFont = False
        Me.lblDolares.Text = "Dolares"
        Me.lblDolares.Visible = False
        '
        'lblAño
        '
        Me.lblAño.Dpi = 96.0!
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Año]")})
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(395.9999!, 44.16!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(55.0!, 22.08!)
        Me.lblAño.StylePriority.UseTextAlignment = False
        Me.lblAño.Text = "[Año]"
        Me.lblAño.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblAño.TextFormatString = "{0:0000}"
        Me.lblAño.Visible = False
        '
        'lblMes
        '
        Me.lblMes.Dpi = 96.0!
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Mes]")})
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(395.9999!, 22.08002!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(55.0!, 22.08!)
        Me.lblMes.StylePriority.UseTextAlignment = False
        Me.lblMes.Text = "[Mes]"
        Me.lblMes.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblMes.TextFormatString = "{0:00}"
        Me.lblMes.Visible = False
        '
        'lblDia
        '
        Me.lblDia.Dpi = 96.0!
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dia]")})
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(395.9999!, 0!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(55.0!, 22.08!)
        Me.lblDia.StylePriority.UseTextAlignment = False
        Me.lblDia.Text = "[Dia]"
        Me.lblDia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblDia.TextFormatString = "{0:00}"
        Me.lblDia.Visible = False
        '
        'lblReferencia
        '
        Me.lblReferencia.Dpi = 96.0!
        Me.lblReferencia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Referencia]")})
        Me.lblReferencia.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 22.08002!)
        Me.lblReferencia.Multiline = True
        Me.lblReferencia.Name = "lblReferencia"
        Me.lblReferencia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblReferencia.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblReferencia.StylePriority.UseTextAlignment = False
        Me.lblReferencia.Text = "[Referencia]"
        Me.lblReferencia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblMoneda
        '
        Me.lblMoneda.Dpi = 96.0!
        Me.lblMoneda.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMoneda.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 22.08002!)
        Me.lblMoneda.Multiline = True
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMoneda.SizeF = New System.Drawing.SizeF(107.9999!, 22.08!)
        Me.lblMoneda.StylePriority.UseTextAlignment = False
        Me.lblMoneda.Text = "[Moneda]"
        Me.lblMoneda.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblMoneda.Visible = False
        '
        'lblRUCCedula
        '
        Me.lblRUCCedula.Dpi = 96.0!
        Me.lblRUCCedula.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC-Cedula]")})
        Me.lblRUCCedula.LocationFloat = New DevExpress.Utils.PointFloat(0!, 66.24002!)
        Me.lblRUCCedula.Multiline = True
        Me.lblRUCCedula.Name = "lblRUCCedula"
        Me.lblRUCCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblRUCCedula.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblRUCCedula.StylePriority.UseTextAlignment = False
        Me.lblRUCCedula.Text = "[RUC-Cedula]"
        Me.lblRUCCedula.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblRUCCedula.Visible = False
        '
        'lblClienteContado
        '
        Me.lblClienteContado.Dpi = 96.0!
        Me.lblClienteContado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Razon Social]")})
        Me.lblClienteContado.LocationFloat = New DevExpress.Utils.PointFloat(0!, 88.32004!)
        Me.lblClienteContado.Multiline = True
        Me.lblClienteContado.Name = "lblClienteContado"
        Me.lblClienteContado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblClienteContado.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblClienteContado.StylePriority.UseTextAlignment = False
        Me.lblClienteContado.Text = "[Cliente Contado]"
        Me.lblClienteContado.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdCliente
        '
        Me.lblIdCliente.Dpi = 96.0!
        Me.lblIdCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdCliente]")})
        Me.lblIdCliente.LocationFloat = New DevExpress.Utils.PointFloat(0!, 44.16!)
        Me.lblIdCliente.Multiline = True
        Me.lblIdCliente.Name = "lblIdCliente"
        Me.lblIdCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdCliente.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdCliente.StylePriority.UseTextAlignment = False
        Me.lblIdCliente.Text = "IdCliente"
        Me.lblIdCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblFecha
        '
        Me.lblFecha.Dpi = 96.0!
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 0!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(96.0!, 22.07999!)
        Me.lblFecha.StylePriority.UseTextAlignment = False
        Me.lblFecha.Text = "Fecha"
        Me.lblFecha.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblTipoROC
        '
        Me.lblTipoROC.Dpi = 96.0!
        Me.lblTipoROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tipo ROC]")})
        Me.lblTipoROC.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 44.16!)
        Me.lblTipoROC.Multiline = True
        Me.lblTipoROC.Name = "lblTipoROC"
        Me.lblTipoROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTipoROC.SizeF = New System.Drawing.SizeF(107.9999!, 22.08!)
        Me.lblTipoROC.StylePriority.UseTextAlignment = False
        Me.lblTipoROC.Text = "[Tipo ROC]"
        Me.lblTipoROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdCaja
        '
        Me.lblIdCaja.Dpi = 96.0!
        Me.lblIdCaja.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdVendedor]")})
        Me.lblIdCaja.LocationFloat = New DevExpress.Utils.PointFloat(0!, 110.4001!)
        Me.lblIdCaja.Multiline = True
        Me.lblIdCaja.Name = "lblIdCaja"
        Me.lblIdCaja.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdCaja.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdCaja.StylePriority.UseTextAlignment = False
        Me.lblIdCaja.Text = "IdVendedor"
        Me.lblIdCaja.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblROC
        '
        Me.lblROC.Dpi = 96.0!
        Me.lblROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ROC]")})
        Me.lblROC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 22.07999!)
        Me.lblROC.Multiline = True
        Me.lblROC.Name = "lblROC"
        Me.lblROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblROC.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblROC.StylePriority.UseTextAlignment = False
        Me.lblROC.Text = "ROC"
        Me.lblROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdROC
        '
        Me.lblIdROC.Dpi = 96.0!
        Me.lblIdROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdROC]")})
        Me.lblIdROC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblIdROC.Multiline = True
        Me.lblIdROC.Name = "lblIdROC"
        Me.lblIdROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdROC.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdROC.StylePriority.UseTextAlignment = False
        Me.lblIdROC.Text = "IdROC"
        Me.lblIdROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdROC.Visible = False
        '
        'lblTCP
        '
        Me.lblTCP.Dpi = 96.0!
        Me.lblTCP.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tasa Cambio Paralelo]")})
        Me.lblTCP.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTCP.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 66.24002!)
        Me.lblTCP.Multiline = True
        Me.lblTCP.Name = "lblTCP"
        Me.lblTCP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTCP.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTCP.StylePriority.UseFont = False
        Me.lblTCP.StylePriority.UseTextAlignment = False
        Me.lblTCP.Text = "TCP"
        Me.lblTCP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTCP.TextFormatString = "{0:n2}"
        '
        'baseControlStyle
        '
        Me.baseControlStyle.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.baseControlStyle.Name = "baseControlStyle"
        Me.baseControlStyle.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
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
        'PieROC
        '
        Me.PieROC.Dpi = 96.0!
        Me.PieROC.HeightF = 0!
        Me.PieROC.KeepTogether = True
        Me.PieROC.Name = "PieROC"
        Me.PieROC.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBandExceptLastEntry
        Me.PieROC.PrintAtBottom = True
        Me.PieROC.RepeatEveryPage = True
        '
        'lblCheque
        '
        Me.lblCheque.Dpi = 96.0!
        Me.lblCheque.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cheque]")})
        Me.lblCheque.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 66.24002!)
        Me.lblCheque.Multiline = True
        Me.lblCheque.Name = "lblCheque"
        Me.lblCheque.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCheque.SizeF = New System.Drawing.SizeF(107.9999!, 22.08!)
        Me.lblCheque.StylePriority.UseTextAlignment = False
        Me.lblCheque.Text = "lblCheque"
        Me.lblCheque.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblCheque.Visible = False
        '
        'lblTarjeta
        '
        Me.lblTarjeta.Dpi = 96.0!
        Me.lblTarjeta.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tarjeta]")})
        Me.lblTarjeta.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 0!)
        Me.lblTarjeta.Multiline = True
        Me.lblTarjeta.Name = "lblTarjeta"
        Me.lblTarjeta.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTarjeta.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTarjeta.Text = "lblTarjeta"
        Me.lblTarjeta.Visible = False
        '
        'lblEfectivo
        '
        Me.lblEfectivo.Dpi = 96.0!
        Me.lblEfectivo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Efectivo]")})
        Me.lblEfectivo.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 110.4001!)
        Me.lblEfectivo.Multiline = True
        Me.lblEfectivo.Name = "lblEfectivo"
        Me.lblEfectivo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblEfectivo.SizeF = New System.Drawing.SizeF(107.9999!, 22.08!)
        Me.lblEfectivo.Text = "lblEfectivo"
        Me.lblEfectivo.Visible = False
        '
        'lblValorLetras
        '
        Me.lblValorLetras.Dpi = 96.0!
        Me.lblValorLetras.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Letras]")})
        Me.lblValorLetras.LocationFloat = New DevExpress.Utils.PointFloat(395.9999!, 66.24002!)
        Me.lblValorLetras.Multiline = True
        Me.lblValorLetras.Name = "lblValorLetras"
        Me.lblValorLetras.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblValorLetras.SizeF = New System.Drawing.SizeF(55.0!, 22.08!)
        Me.lblValorLetras.StylePriority.UseTextAlignment = False
        Me.lblValorLetras.Text = "lblValorLetras"
        Me.lblValorLetras.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblValorLetras.Visible = False
        '
        'lblTC
        '
        Me.lblTC.Dpi = 96.0!
        Me.lblTC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tasa Cambio]")})
        Me.lblTC.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTC.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 44.16!)
        Me.lblTC.Multiline = True
        Me.lblTC.Name = "lblTC"
        Me.lblTC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTC.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTC.StylePriority.UseFont = False
        Me.lblTC.StylePriority.UseTextAlignment = False
        Me.lblTC.Text = "TCP"
        Me.lblTC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTC.TextFormatString = "{0:n2}"
        '
        'lblIR
        '
        Me.lblIR.Dpi = 96.0!
        Me.lblIR.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IR]")})
        Me.lblIR.LocationFloat = New DevExpress.Utils.PointFloat(299.9999!, 66.24002!)
        Me.lblIR.Multiline = True
        Me.lblIR.Name = "lblIR"
        Me.lblIR.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIR.SizeF = New System.Drawing.SizeF(96.0!, 22.08002!)
        Me.lblIR.StylePriority.UseTextAlignment = False
        Me.lblIR.Text = "IR"
        Me.lblIR.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblIR.TextFormatString = "{0:n2}"
        '
        'PlantillaROCDolares
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.DetalleROC, Me.TopMargin, Me.BottomMargin, Me.EncabezadoROC, Me.PieROC})
        Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.LineTotalCalcField})
        Me.Dpi = 96.0!
        Me.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.Margins = New DevExpress.Drawing.DXMargins(0, 0, 0, 0)
        Me.PageHeight = 511
        Me.PageWidth = 802
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.InvoiceDateParameter, Me.QuantityParameter, Me.UnitPriceParameter})
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.Pixels
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.SnapGridSize = 12.5!
        Me.StyleSheet.AddRange(New DevExpress.XtraReports.UI.XRControlStyle() {Me.baseControlStyle})
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents DetalleROC As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents baseControlStyle As DevExpress.XtraReports.UI.XRControlStyle
    Friend WithEvents LineTotalCalcField As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents InvoiceDateParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents QuantityParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents UnitPriceParameter As DevExpress.XtraReports.Parameters.Parameter
    'Friend WithEvents CentinelaMB1 As CentinelaMB
    'Friend WithEvents FacturasTableAdapter As CentinelaMBTableAdapters.facturasTableAdapter
    Friend WithEvents EncabezadoROC As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents PieROC As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lblClienteContado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTipoROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMoneda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUCCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblConcepto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTransferencia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblALMA As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTCP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblReferencia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorLetras As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMontoROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMontoRetencion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCordobas As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDolares As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdCaja As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCheque As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTarjeta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEfectivo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIR As DevExpress.XtraReports.UI.XRLabel
End Class
