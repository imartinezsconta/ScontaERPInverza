<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrROC
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.xpLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lblIdROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUCCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCaja = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblConcepto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTasaCambio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTasaCambioParalelo = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMontoROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMontoRetencion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMoneda = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMonedaPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTipoROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdRetencion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblReferencia = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblReferencia, Me.lblIdFactura, Me.lblIdRetencion, Me.lblTipoROC, Me.lblMonedaPago, Me.lblMoneda, Me.lblValorROC, Me.lblMontoRetencion, Me.lblMontoROC, Me.lblTasaCambioParalelo, Me.lblTasaCambio, Me.lblConcepto, Me.lblFecha, Me.lblIdCaja, Me.lblRazonSocial, Me.lblRUCCedula, Me.lblIdCliente, Me.lblROC, Me.lblIdROC, Me.xpLogo})
        Me.Detail.HeightF = 350.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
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
        Me.BottomMargin.HeightF = 42.70833!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xpLogo
        '
        Me.xpLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xpLogo.Name = "xpLogo"
        Me.xpLogo.SizeF = New System.Drawing.SizeF(195.8333!, 91.75!)
        '
        'lblIdROC
        '
        Me.lblIdROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdROC]")})
        Me.lblIdROC.LocationFloat = New DevExpress.Utils.PointFloat(195.8333!, 0!)
        Me.lblIdROC.Multiline = True
        Me.lblIdROC.Name = "lblIdROC"
        Me.lblIdROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdROC.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblIdROC.StylePriority.UseTextAlignment = False
        Me.lblIdROC.Text = "lblIdROC"
        Me.lblIdROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdROC.TextFormatString = "{0:n0}"
        '
        'lblROC
        '
        Me.lblROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ROC]")})
        Me.lblROC.LocationFloat = New DevExpress.Utils.PointFloat(195.8333!, 23.0!)
        Me.lblROC.Multiline = True
        Me.lblROC.Name = "lblROC"
        Me.lblROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblROC.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblROC.StylePriority.UseTextAlignment = False
        Me.lblROC.Text = "lblIdROC"
        Me.lblROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdCliente
        '
        Me.lblIdCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdCliente]")})
        Me.lblIdCliente.LocationFloat = New DevExpress.Utils.PointFloat(195.8333!, 46.0!)
        Me.lblIdCliente.Multiline = True
        Me.lblIdCliente.Name = "lblIdCliente"
        Me.lblIdCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdCliente.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblIdCliente.StylePriority.UseTextAlignment = False
        Me.lblIdCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdCliente.TextFormatString = "{0:n0}"
        '
        'lblRUCCedula
        '
        Me.lblRUCCedula.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC-Cedula]")})
        Me.lblRUCCedula.LocationFloat = New DevExpress.Utils.PointFloat(195.8333!, 68.99999!)
        Me.lblRUCCedula.Multiline = True
        Me.lblRUCCedula.Name = "lblRUCCedula"
        Me.lblRUCCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRUCCedula.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblRUCCedula.StylePriority.UseTextAlignment = False
        Me.lblRUCCedula.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblRUCCedula.TextFormatString = "{0:n0}"
        '
        'lblRazonSocial
        '
        Me.lblRazonSocial.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Razon Social]")})
        Me.lblRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(347.9166!, 0!)
        Me.lblRazonSocial.Multiline = True
        Me.lblRazonSocial.Name = "lblRazonSocial"
        Me.lblRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRazonSocial.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblRazonSocial.StylePriority.UseTextAlignment = False
        Me.lblRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdCaja
        '
        Me.lblIdCaja.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdCaja]")})
        Me.lblIdCaja.LocationFloat = New DevExpress.Utils.PointFloat(347.9166!, 23.0!)
        Me.lblIdCaja.Multiline = True
        Me.lblIdCaja.Name = "lblIdCaja"
        Me.lblIdCaja.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdCaja.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblIdCaja.StylePriority.UseTextAlignment = False
        Me.lblIdCaja.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdCaja.TextFormatString = "{0:n0}"
        '
        'lblFecha
        '
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(347.9166!, 46.0!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblFecha.StylePriority.UseTextAlignment = False
        Me.lblFecha.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblConcepto
        '
        Me.lblConcepto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Concepto]")})
        Me.lblConcepto.LocationFloat = New DevExpress.Utils.PointFloat(347.9166!, 68.99999!)
        Me.lblConcepto.Multiline = True
        Me.lblConcepto.Name = "lblConcepto"
        Me.lblConcepto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblConcepto.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblConcepto.StylePriority.UseTextAlignment = False
        Me.lblConcepto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblTasaCambio
        '
        Me.lblTasaCambio.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tasa Cambio]")})
        Me.lblTasaCambio.LocationFloat = New DevExpress.Utils.PointFloat(499.9999!, 0!)
        Me.lblTasaCambio.Multiline = True
        Me.lblTasaCambio.Name = "lblTasaCambio"
        Me.lblTasaCambio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTasaCambio.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblTasaCambio.StylePriority.UseTextAlignment = False
        Me.lblTasaCambio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblTasaCambio.TextFormatString = "{0:n4}"
        '
        'lblTasaCambioParalelo
        '
        Me.lblTasaCambioParalelo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tasa Cambio Paralelo]")})
        Me.lblTasaCambioParalelo.LocationFloat = New DevExpress.Utils.PointFloat(499.9999!, 23.0!)
        Me.lblTasaCambioParalelo.Multiline = True
        Me.lblTasaCambioParalelo.Name = "lblTasaCambioParalelo"
        Me.lblTasaCambioParalelo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTasaCambioParalelo.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblTasaCambioParalelo.StylePriority.UseTextAlignment = False
        Me.lblTasaCambioParalelo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblTasaCambioParalelo.TextFormatString = "{0:n4}"
        '
        'lblMontoROC
        '
        Me.lblMontoROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Monto ROC]")})
        Me.lblMontoROC.LocationFloat = New DevExpress.Utils.PointFloat(499.9999!, 46.0!)
        Me.lblMontoROC.Multiline = True
        Me.lblMontoROC.Name = "lblMontoROC"
        Me.lblMontoROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMontoROC.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblMontoROC.StylePriority.UseTextAlignment = False
        Me.lblMontoROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblMontoROC.TextFormatString = "{0:n2}"
        '
        'lblMontoRetencion
        '
        Me.lblMontoRetencion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Monto Retencion]")})
        Me.lblMontoRetencion.LocationFloat = New DevExpress.Utils.PointFloat(499.9999!, 69.00001!)
        Me.lblMontoRetencion.Multiline = True
        Me.lblMontoRetencion.Name = "lblMontoRetencion"
        Me.lblMontoRetencion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMontoRetencion.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblMontoRetencion.StylePriority.UseTextAlignment = False
        Me.lblMontoRetencion.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblMontoRetencion.TextFormatString = "{0:n2}"
        '
        'lblValorROC
        '
        Me.lblValorROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor ROC]")})
        Me.lblValorROC.LocationFloat = New DevExpress.Utils.PointFloat(635.4166!, 0!)
        Me.lblValorROC.Multiline = True
        Me.lblValorROC.Name = "lblValorROC"
        Me.lblValorROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblValorROC.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblValorROC.StylePriority.UseTextAlignment = False
        Me.lblValorROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorROC.TextFormatString = "{0:n2}"
        '
        'lblMoneda
        '
        Me.lblMoneda.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMoneda.LocationFloat = New DevExpress.Utils.PointFloat(635.4166!, 23.0!)
        Me.lblMoneda.Multiline = True
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMoneda.SizeF = New System.Drawing.SizeF(135.4166!, 23.0!)
        Me.lblMoneda.StylePriority.UseTextAlignment = False
        Me.lblMoneda.Text = "lblIdROC"
        Me.lblMoneda.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblMonedaPago
        '
        Me.lblMonedaPago.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda Pago]")})
        Me.lblMonedaPago.LocationFloat = New DevExpress.Utils.PointFloat(635.4166!, 46.0!)
        Me.lblMonedaPago.Multiline = True
        Me.lblMonedaPago.Name = "lblMonedaPago"
        Me.lblMonedaPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMonedaPago.SizeF = New System.Drawing.SizeF(135.4166!, 23.0!)
        Me.lblMonedaPago.StylePriority.UseTextAlignment = False
        Me.lblMonedaPago.Text = "lblIdROC"
        Me.lblMonedaPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblTipoROC
        '
        Me.lblTipoROC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tipo ROC]")})
        Me.lblTipoROC.LocationFloat = New DevExpress.Utils.PointFloat(635.4167!, 69.00001!)
        Me.lblTipoROC.Multiline = True
        Me.lblTipoROC.Name = "lblTipoROC"
        Me.lblTipoROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTipoROC.SizeF = New System.Drawing.SizeF(135.4165!, 23.00002!)
        Me.lblTipoROC.StylePriority.UseTextAlignment = False
        Me.lblTipoROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblIdRetencion
        '
        Me.lblIdRetencion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdRetencion]")})
        Me.lblIdRetencion.LocationFloat = New DevExpress.Utils.PointFloat(195.8334!, 91.99999!)
        Me.lblIdRetencion.Multiline = True
        Me.lblIdRetencion.Name = "lblIdRetencion"
        Me.lblIdRetencion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdRetencion.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblIdRetencion.StylePriority.UseTextAlignment = False
        Me.lblIdRetencion.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdRetencion.TextFormatString = "{0:n0}"
        '
        'lblIdFactura
        '
        Me.lblIdFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdFactura]")})
        Me.lblIdFactura.LocationFloat = New DevExpress.Utils.PointFloat(347.9166!, 91.99999!)
        Me.lblIdFactura.Multiline = True
        Me.lblIdFactura.Name = "lblIdFactura"
        Me.lblIdFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdFactura.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.lblIdFactura.StylePriority.UseTextAlignment = False
        Me.lblIdFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lblIdFactura.TextFormatString = "{0:n0}"
        '
        'lblReferencia
        '
        Me.lblReferencia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Referencia]")})
        Me.lblReferencia.LocationFloat = New DevExpress.Utils.PointFloat(499.9999!, 92.00002!)
        Me.lblReferencia.Multiline = True
        Me.lblReferencia.Name = "lblReferencia"
        Me.lblReferencia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblReferencia.SizeF = New System.Drawing.SizeF(135.4167!, 23.0!)
        Me.lblReferencia.StylePriority.UseTextAlignment = False
        Me.lblReferencia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'xrROC
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin})
        Me.Margins = New DevExpress.Drawing.DXMargins(40, 33, 0, 43)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents lblROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xpLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lblIdCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUCCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdCaja As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblConcepto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTasaCambio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTasaCambioParalelo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTipoROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMonedaPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMoneda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMontoRetencion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMontoROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdRetencion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblReferencia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdFactura As DevExpress.XtraReports.UI.XRLabel
End Class
