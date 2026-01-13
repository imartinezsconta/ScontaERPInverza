<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrPlantillaCheque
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
        Dim ShapeRectangle1 As DevExpress.XtraPrinting.Shape.ShapeRectangle = New DevExpress.XtraPrinting.Shape.ShapeRectangle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrPlantillaCheque))
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.DetalleCheque = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblHaber = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDebe = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNombreCuenta = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCuentaContable = New DevExpress.XtraReports.UI.XRLabel()
        Me.EncabezadoCheque = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.lblNoChequeEncabezado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMoneda = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xpLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lblRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.EncabezadoPagina = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.lblMontoLetras = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblBeneficiario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblConcepto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRazonSocialProv = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUC = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotConcepto = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotAutorizadoPorCentral = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotRevisadoPorCentral = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotElaboradoPorCentral = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotHaber = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotDebe = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotNCC = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotIdCC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNoCuenta = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMonto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMonedaEP = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNoCheque = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTCParalelo = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFechaMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotPaisCiudad = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcoCheque = New DevExpress.XtraReports.UI.XRShape()
        Me.XrPictureBox1 = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.PiePagina = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.rotFechaEntrega = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotFirma = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotNombreCompleto = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotRecibidoBeneficiario = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotAutorizadoPor = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotRevisadoPor = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotElaboradoPor = New DevExpress.XtraReports.UI.XRLabel()
        Me.PieReporte = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.lblTotalHaber = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTotalDebe = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotSumasIguales = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 59.0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'DetalleCheque
        '
        Me.DetalleCheque.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblHaber, Me.lblDebe, Me.lblNombreCuenta, Me.lblCuentaContable})
        Me.DetalleCheque.HeightF = 14.00001!
        Me.DetalleCheque.Name = "DetalleCheque"
        '
        'lblHaber
        '
        Me.lblHaber.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Haber]")})
        Me.lblHaber.LocationFloat = New DevExpress.Utils.PointFloat(523.9583!, 0!)
        Me.lblHaber.Multiline = True
        Me.lblHaber.Name = "lblHaber"
        Me.lblHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblHaber.SizeF = New System.Drawing.SizeF(126.0417!, 14.00001!)
        Me.lblHaber.StylePriority.UseTextAlignment = False
        Me.lblHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lblHaber.TextFormatString = "{0:n2}"
        '
        'lblDebe
        '
        Me.lblDebe.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Debe]")})
        Me.lblDebe.LocationFloat = New DevExpress.Utils.PointFloat(397.9167!, 0!)
        Me.lblDebe.Multiline = True
        Me.lblDebe.Name = "lblDebe"
        Me.lblDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDebe.SizeF = New System.Drawing.SizeF(126.0417!, 14.00001!)
        Me.lblDebe.StylePriority.UseTextAlignment = False
        Me.lblDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lblDebe.TextFormatString = "{0:n2}"
        '
        'lblNombreCuenta
        '
        Me.lblNombreCuenta.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NombreCuenta]")})
        Me.lblNombreCuenta.LocationFloat = New DevExpress.Utils.PointFloat(122.9167!, 0!)
        Me.lblNombreCuenta.Multiline = True
        Me.lblNombreCuenta.Name = "lblNombreCuenta"
        Me.lblNombreCuenta.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNombreCuenta.SizeF = New System.Drawing.SizeF(274.9999!, 14.0!)
        '
        'lblCuentaContable
        '
        Me.lblCuentaContable.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[CuentaContable]")})
        Me.lblCuentaContable.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblCuentaContable.Multiline = True
        Me.lblCuentaContable.Name = "lblCuentaContable"
        Me.lblCuentaContable.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCuentaContable.SizeF = New System.Drawing.SizeF(122.9167!, 14.0!)
        '
        'EncabezadoCheque
        '
        Me.EncabezadoCheque.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblNoChequeEncabezado, Me.lblMoneda, Me.lblIdDocumento, Me.rotDocumento, Me.rotTitulo, Me.xpLogo, Me.lblRazonSocial})
        Me.EncabezadoCheque.HeightF = 204.1667!
        Me.EncabezadoCheque.Name = "EncabezadoCheque"
        '
        'lblNoChequeEncabezado
        '
        Me.lblNoChequeEncabezado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoDocumento]")})
        Me.lblNoChequeEncabezado.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.00002!)
        Me.lblNoChequeEncabezado.Multiline = True
        Me.lblNoChequeEncabezado.Name = "lblNoChequeEncabezado"
        Me.lblNoChequeEncabezado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNoChequeEncabezado.SizeF = New System.Drawing.SizeF(102.0833!, 23.0!)
        '
        'lblMoneda
        '
        Me.lblMoneda.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMoneda.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 68.99998!)
        Me.lblMoneda.Multiline = True
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMoneda.SizeF = New System.Drawing.SizeF(122.9167!, 22.99999!)
        Me.lblMoneda.Text = "lblMoneda"
        '
        'lblIdDocumento
        '
        Me.lblIdDocumento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdDocumento]")})
        Me.lblIdDocumento.LocationFloat = New DevExpress.Utils.PointFloat(222.9167!, 45.99999!)
        Me.lblIdDocumento.Multiline = True
        Me.lblIdDocumento.Name = "lblIdDocumento"
        Me.lblIdDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblIdDocumento.SizeF = New System.Drawing.SizeF(247.9167!, 23.0!)
        Me.lblIdDocumento.Text = "lblRazonSocial"
        '
        'rotDocumento
        '
        Me.rotDocumento.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 45.99999!)
        Me.rotDocumento.Multiline = True
        Me.rotDocumento.Name = "rotDocumento"
        Me.rotDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotDocumento.SizeF = New System.Drawing.SizeF(122.9167!, 22.99999!)
        Me.rotDocumento.StylePriority.UseTextAlignment = False
        Me.rotDocumento.Text = "COMPROBANTE:"
        Me.rotDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'rotTitulo
        '
        Me.rotTitulo.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 23.0!)
        Me.rotTitulo.Multiline = True
        Me.rotTitulo.Name = "rotTitulo"
        Me.rotTitulo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotTitulo.SizeF = New System.Drawing.SizeF(370.8333!, 22.99999!)
        Me.rotTitulo.StylePriority.UseTextAlignment = False
        Me.rotTitulo.Text = "COMPROBANTE DE CHEQUE"
        Me.rotTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xpLogo
        '
        Me.xpLogo.LocationFloat = New DevExpress.Utils.PointFloat(470.8335!, 23.00002!)
        Me.xpLogo.Name = "xpLogo"
        Me.xpLogo.SizeF = New System.Drawing.SizeF(146.875!, 83.5833!)
        '
        'lblRazonSocial
        '
        Me.lblRazonSocial.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[razon_social]")})
        Me.lblRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblRazonSocial.Multiline = True
        Me.lblRazonSocial.Name = "lblRazonSocial"
        Me.lblRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRazonSocial.SizeF = New System.Drawing.SizeF(650.0!, 23.0!)
        Me.lblRazonSocial.Text = "lblRazonSocial"
        '
        'EncabezadoPagina
        '
        Me.EncabezadoPagina.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblMontoLetras, Me.lblBeneficiario, Me.lblConcepto, Me.lblRazonSocialProv, Me.lblRUC, Me.rotConcepto, Me.rotAutorizadoPorCentral, Me.rotRevisadoPorCentral, Me.rotElaboradoPorCentral, Me.rotHaber, Me.rotDebe, Me.rotNCC, Me.rotIdCC, Me.lblNoCuenta, Me.lblMonto, Me.lblMonedaEP, Me.lblNoCheque, Me.lblBanco, Me.lblTCParalelo, Me.lblTC, Me.lblDia, Me.lblMes, Me.lblAño, Me.lblFechaMes, Me.rotPaisCiudad, Me.lblFecha, Me.lblMarcoCheque, Me.XrPictureBox1})
        Me.EncabezadoPagina.HeightF = 492.7083!
        Me.EncabezadoPagina.Name = "EncabezadoPagina"
        '
        'lblMontoLetras
        '
        Me.lblMontoLetras.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[MontoLetras]")})
        Me.lblMontoLetras.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 359.7917!)
        Me.lblMontoLetras.Multiline = True
        Me.lblMontoLetras.Name = "lblMontoLetras"
        Me.lblMontoLetras.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMontoLetras.SizeF = New System.Drawing.SizeF(650.0!, 23.0!)
        '
        'lblBeneficiario
        '
        Me.lblBeneficiario.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Beneficiario]")})
        Me.lblBeneficiario.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 336.7917!)
        Me.lblBeneficiario.Multiline = True
        Me.lblBeneficiario.Name = "lblBeneficiario"
        Me.lblBeneficiario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblBeneficiario.SizeF = New System.Drawing.SizeF(650.0!, 23.0!)
        '
        'lblConcepto
        '
        Me.lblConcepto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Concepto]")})
        Me.lblConcepto.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 313.7917!)
        Me.lblConcepto.Multiline = True
        Me.lblConcepto.Name = "lblConcepto"
        Me.lblConcepto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblConcepto.SizeF = New System.Drawing.SizeF(650.0!, 23.0!)
        '
        'lblRazonSocialProv
        '
        Me.lblRazonSocialProv.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Razon Social]")})
        Me.lblRazonSocialProv.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 405.7917!)
        Me.lblRazonSocialProv.Multiline = True
        Me.lblRazonSocialProv.Name = "lblRazonSocialProv"
        Me.lblRazonSocialProv.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRazonSocialProv.SizeF = New System.Drawing.SizeF(200.0!, 23.0!)
        '
        'lblRUC
        '
        Me.lblRUC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC Proveedor]")})
        Me.lblRUC.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 405.7917!)
        Me.lblRUC.Multiline = True
        Me.lblRUC.Name = "lblRUC"
        Me.lblRUC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRUC.SizeF = New System.Drawing.SizeF(200.0!, 23.0!)
        '
        'rotConcepto
        '
        Me.rotConcepto.BorderColor = System.Drawing.Color.LightGray
        Me.rotConcepto.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.rotConcepto.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotConcepto.LocationFloat = New DevExpress.Utils.PointFloat(2.083302!, 405.7917!)
        Me.rotConcepto.Multiline = True
        Me.rotConcepto.Name = "rotConcepto"
        Me.rotConcepto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotConcepto.SizeF = New System.Drawing.SizeF(97.9167!, 23.0!)
        Me.rotConcepto.StylePriority.UseBorderColor = False
        Me.rotConcepto.StylePriority.UseBorders = False
        Me.rotConcepto.StylePriority.UseFont = False
        Me.rotConcepto.Text = "Concepto"
        '
        'rotAutorizadoPorCentral
        '
        Me.rotAutorizadoPorCentral.BorderColor = System.Drawing.Color.LightGray
        Me.rotAutorizadoPorCentral.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.rotAutorizadoPorCentral.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotAutorizadoPorCentral.LocationFloat = New DevExpress.Utils.PointFloat(200.0!, 382.7917!)
        Me.rotAutorizadoPorCentral.Multiline = True
        Me.rotAutorizadoPorCentral.Name = "rotAutorizadoPorCentral"
        Me.rotAutorizadoPorCentral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotAutorizadoPorCentral.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotAutorizadoPorCentral.StylePriority.UseBorderColor = False
        Me.rotAutorizadoPorCentral.StylePriority.UseBorders = False
        Me.rotAutorizadoPorCentral.StylePriority.UseFont = False
        Me.rotAutorizadoPorCentral.Text = "AUTORIZADO POR"
        '
        'rotRevisadoPorCentral
        '
        Me.rotRevisadoPorCentral.BorderColor = System.Drawing.Color.LightGray
        Me.rotRevisadoPorCentral.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.rotRevisadoPorCentral.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotRevisadoPorCentral.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 382.7917!)
        Me.rotRevisadoPorCentral.Multiline = True
        Me.rotRevisadoPorCentral.Name = "rotRevisadoPorCentral"
        Me.rotRevisadoPorCentral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotRevisadoPorCentral.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotRevisadoPorCentral.StylePriority.UseBorderColor = False
        Me.rotRevisadoPorCentral.StylePriority.UseBorders = False
        Me.rotRevisadoPorCentral.StylePriority.UseFont = False
        Me.rotRevisadoPorCentral.Text = "REVISADO POR"
        '
        'rotElaboradoPorCentral
        '
        Me.rotElaboradoPorCentral.BorderColor = System.Drawing.Color.LightGray
        Me.rotElaboradoPorCentral.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.rotElaboradoPorCentral.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotElaboradoPorCentral.LocationFloat = New DevExpress.Utils.PointFloat(0!, 382.7917!)
        Me.rotElaboradoPorCentral.Multiline = True
        Me.rotElaboradoPorCentral.Name = "rotElaboradoPorCentral"
        Me.rotElaboradoPorCentral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotElaboradoPorCentral.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotElaboradoPorCentral.StylePriority.UseBorderColor = False
        Me.rotElaboradoPorCentral.StylePriority.UseBorders = False
        Me.rotElaboradoPorCentral.StylePriority.UseFont = False
        Me.rotElaboradoPorCentral.Text = "ELABORADO"
        '
        'rotHaber
        '
        Me.rotHaber.BorderColor = System.Drawing.Color.LightGray
        Me.rotHaber.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotHaber.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotHaber.LocationFloat = New DevExpress.Utils.PointFloat(523.9583!, 468.6667!)
        Me.rotHaber.Multiline = True
        Me.rotHaber.Name = "rotHaber"
        Me.rotHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotHaber.SizeF = New System.Drawing.SizeF(126.0417!, 23.0!)
        Me.rotHaber.StylePriority.UseBorderColor = False
        Me.rotHaber.StylePriority.UseBorders = False
        Me.rotHaber.StylePriority.UseFont = False
        Me.rotHaber.StylePriority.UseTextAlignment = False
        Me.rotHaber.Text = "Haber"
        Me.rotHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotDebe
        '
        Me.rotDebe.BorderColor = System.Drawing.Color.LightGray
        Me.rotDebe.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotDebe.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotDebe.LocationFloat = New DevExpress.Utils.PointFloat(397.9167!, 468.6667!)
        Me.rotDebe.Multiline = True
        Me.rotDebe.Name = "rotDebe"
        Me.rotDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotDebe.SizeF = New System.Drawing.SizeF(126.0417!, 23.0!)
        Me.rotDebe.StylePriority.UseBorderColor = False
        Me.rotDebe.StylePriority.UseBorders = False
        Me.rotDebe.StylePriority.UseFont = False
        Me.rotDebe.StylePriority.UseTextAlignment = False
        Me.rotDebe.Text = "Debe"
        Me.rotDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotNCC
        '
        Me.rotNCC.BorderColor = System.Drawing.Color.LightGray
        Me.rotNCC.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotNCC.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotNCC.LocationFloat = New DevExpress.Utils.PointFloat(122.9167!, 468.6667!)
        Me.rotNCC.Multiline = True
        Me.rotNCC.Name = "rotNCC"
        Me.rotNCC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotNCC.SizeF = New System.Drawing.SizeF(275.0!, 23.0!)
        Me.rotNCC.StylePriority.UseBorderColor = False
        Me.rotNCC.StylePriority.UseBorders = False
        Me.rotNCC.StylePriority.UseFont = False
        Me.rotNCC.StylePriority.UseTextAlignment = False
        Me.rotNCC.Text = "Nombre Cuenta"
        Me.rotNCC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotIdCC
        '
        Me.rotIdCC.BorderColor = System.Drawing.Color.LightGray
        Me.rotIdCC.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotIdCC.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotIdCC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 468.6667!)
        Me.rotIdCC.Multiline = True
        Me.rotIdCC.Name = "rotIdCC"
        Me.rotIdCC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotIdCC.SizeF = New System.Drawing.SizeF(122.9167!, 23.0!)
        Me.rotIdCC.StylePriority.UseBorderColor = False
        Me.rotIdCC.StylePriority.UseBorders = False
        Me.rotIdCC.StylePriority.UseFont = False
        Me.rotIdCC.StylePriority.UseTextAlignment = False
        Me.rotIdCC.Text = "Id Cuenta"
        Me.rotIdCC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lblNoCuenta
        '
        Me.lblNoCuenta.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoCuenta]")})
        Me.lblNoCuenta.LocationFloat = New DevExpress.Utils.PointFloat(428.125!, 267.7917!)
        Me.lblNoCuenta.Multiline = True
        Me.lblNoCuenta.Name = "lblNoCuenta"
        Me.lblNoCuenta.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNoCuenta.SizeF = New System.Drawing.SizeF(122.9167!, 23.0!)
        '
        'lblMonto
        '
        Me.lblMonto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Monto]")})
        Me.lblMonto.LocationFloat = New DevExpress.Utils.PointFloat(352.0833!, 267.7917!)
        Me.lblMonto.Multiline = True
        Me.lblMonto.Name = "lblMonto"
        Me.lblMonto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMonto.SizeF = New System.Drawing.SizeF(76.04167!, 23.0!)
        Me.lblMonto.StylePriority.UseTextAlignment = False
        Me.lblMonto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lblMonto.TextFormatString = "{0:n2}"
        '
        'lblMonedaEP
        '
        Me.lblMonedaEP.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMonedaEP.LocationFloat = New DevExpress.Utils.PointFloat(173.9583!, 290.7917!)
        Me.lblMonedaEP.Multiline = True
        Me.lblMonedaEP.Name = "lblMonedaEP"
        Me.lblMonedaEP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMonedaEP.SizeF = New System.Drawing.SizeF(122.9167!, 22.99999!)
        Me.lblMonedaEP.Text = "lblMoneda"
        '
        'lblNoCheque
        '
        Me.lblNoCheque.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoDocumento]")})
        Me.lblNoCheque.LocationFloat = New DevExpress.Utils.PointFloat(250.0!, 267.7917!)
        Me.lblNoCheque.Multiline = True
        Me.lblNoCheque.Name = "lblNoCheque"
        Me.lblNoCheque.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNoCheque.SizeF = New System.Drawing.SizeF(102.0833!, 23.0!)
        '
        'lblBanco
        '
        Me.lblBanco.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Banco]")})
        Me.lblBanco.LocationFloat = New DevExpress.Utils.PointFloat(250.0!, 244.7917!)
        Me.lblBanco.Multiline = True
        Me.lblBanco.Name = "lblBanco"
        Me.lblBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblBanco.SizeF = New System.Drawing.SizeF(301.0417!, 23.0!)
        '
        'lblTCParalelo
        '
        Me.lblTCParalelo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TCParalelo]")})
        Me.lblTCParalelo.LocationFloat = New DevExpress.Utils.PointFloat(173.9583!, 267.7917!)
        Me.lblTCParalelo.Multiline = True
        Me.lblTCParalelo.Name = "lblTCParalelo"
        Me.lblTCParalelo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTCParalelo.SizeF = New System.Drawing.SizeF(76.04167!, 23.0!)
        Me.lblTCParalelo.StylePriority.UseTextAlignment = False
        Me.lblTCParalelo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        Me.lblTCParalelo.TextFormatString = "{0:n4}"
        '
        'lblTC
        '
        Me.lblTC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TC]")})
        Me.lblTC.LocationFloat = New DevExpress.Utils.PointFloat(173.9583!, 244.7917!)
        Me.lblTC.Multiline = True
        Me.lblTC.Name = "lblTC"
        Me.lblTC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTC.SizeF = New System.Drawing.SizeF(76.04167!, 23.0!)
        Me.lblTC.StylePriority.UseTextAlignment = False
        Me.lblTC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        Me.lblTC.TextFormatString = "{0:n4}"
        '
        'lblDia
        '
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dia]")})
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(127.0833!, 290.7917!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(46.87499!, 23.0!)
        '
        'lblMes
        '
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Mes]")})
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(127.0833!, 267.7917!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(46.87499!, 23.0!)
        Me.lblMes.Text = "lblFecha"
        '
        'lblAño
        '
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Año]")})
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(127.0833!, 244.7917!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(46.87499!, 23.0!)
        Me.lblAño.Text = "lblFecha"
        '
        'lblFechaMes
        '
        Me.lblFechaMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha Mes]")})
        Me.lblFechaMes.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 290.7917!)
        Me.lblFechaMes.Multiline = True
        Me.lblFechaMes.Name = "lblFechaMes"
        Me.lblFechaMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFechaMes.SizeF = New System.Drawing.SizeF(127.0833!, 23.0!)
        Me.lblFechaMes.Text = "lblFecha"
        '
        'rotPaisCiudad
        '
        Me.rotPaisCiudad.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 267.7917!)
        Me.rotPaisCiudad.Multiline = True
        Me.rotPaisCiudad.Name = "rotPaisCiudad"
        Me.rotPaisCiudad.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotPaisCiudad.SizeF = New System.Drawing.SizeF(127.0833!, 22.99998!)
        Me.rotPaisCiudad.StylePriority.UseTextAlignment = False
        Me.rotPaisCiudad.Text = "Managua, Nic"
        Me.rotPaisCiudad.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lblFecha
        '
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 244.7917!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(127.0833!, 23.0!)
        Me.lblFecha.Text = "lblFecha"
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblMarcoCheque
        '
        Me.lblMarcoCheque.BorderColor = System.Drawing.Color.LightGray
        Me.lblMarcoCheque.ForeColor = System.Drawing.Color.LightGray
        Me.lblMarcoCheque.LocationFloat = New DevExpress.Utils.PointFloat(0.00001589457!, 0!)
        Me.lblMarcoCheque.Name = "lblMarcoCheque"
        Me.lblMarcoCheque.Shape = ShapeRectangle1
        Me.lblMarcoCheque.SizeF = New System.Drawing.SizeF(650.0!, 223.9583!)
        Me.lblMarcoCheque.StylePriority.UseBorderColor = False
        Me.lblMarcoCheque.StylePriority.UseForeColor = False
        '
        'XrPictureBox1
        '
        Me.XrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter
        Me.XrPictureBox1.ImageSource = New DevExpress.XtraPrinting.Drawing.ImageSource("img", resources.GetString("XrPictureBox1.ImageSource"))
        Me.XrPictureBox1.LocationFloat = New DevExpress.Utils.PointFloat(70.41664!, 108.25!)
        Me.XrPictureBox1.Name = "XrPictureBox1"
        Me.XrPictureBox1.SizeF = New System.Drawing.SizeF(707.2917!, 360.4167!)
        Me.XrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Squeeze
        Me.XrPictureBox1.Visible = False
        '
        'PiePagina
        '
        Me.PiePagina.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.rotFechaEntrega, Me.rotFirma, Me.rotCedula, Me.rotNombreCompleto, Me.rotRecibidoBeneficiario, Me.rotAutorizadoPor, Me.rotRevisadoPor, Me.rotElaboradoPor})
        Me.PiePagina.HeightF = 88.87501!
        Me.PiePagina.Name = "PiePagina"
        '
        'rotFechaEntrega
        '
        Me.rotFechaEntrega.BorderColor = System.Drawing.Color.LightGray
        Me.rotFechaEntrega.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotFechaEntrega.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotFechaEntrega.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 46.00003!)
        Me.rotFechaEntrega.Multiline = True
        Me.rotFechaEntrega.Name = "rotFechaEntrega"
        Me.rotFechaEntrega.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotFechaEntrega.SizeF = New System.Drawing.SizeF(152.0833!, 23.0!)
        Me.rotFechaEntrega.StylePriority.UseBorderColor = False
        Me.rotFechaEntrega.StylePriority.UseBorders = False
        Me.rotFechaEntrega.StylePriority.UseFont = False
        Me.rotFechaEntrega.StylePriority.UseTextAlignment = False
        Me.rotFechaEntrega.Text = "FECHA DE ENTREGA"
        Me.rotFechaEntrega.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotFirma
        '
        Me.rotFirma.BorderColor = System.Drawing.Color.LightGray
        Me.rotFirma.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotFirma.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotFirma.LocationFloat = New DevExpress.Utils.PointFloat(200.0!, 46.00003!)
        Me.rotFirma.Multiline = True
        Me.rotFirma.Name = "rotFirma"
        Me.rotFirma.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotFirma.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotFirma.StylePriority.UseBorderColor = False
        Me.rotFirma.StylePriority.UseBorders = False
        Me.rotFirma.StylePriority.UseFont = False
        Me.rotFirma.StylePriority.UseTextAlignment = False
        Me.rotFirma.Text = "FIRMA"
        Me.rotFirma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotCedula
        '
        Me.rotCedula.BorderColor = System.Drawing.Color.LightGray
        Me.rotCedula.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotCedula.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotCedula.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 46.00003!)
        Me.rotCedula.Multiline = True
        Me.rotCedula.Name = "rotCedula"
        Me.rotCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotCedula.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotCedula.StylePriority.UseBorderColor = False
        Me.rotCedula.StylePriority.UseBorders = False
        Me.rotCedula.StylePriority.UseFont = False
        Me.rotCedula.Text = "CEDULA DE IDENTIDAD"
        '
        'rotNombreCompleto
        '
        Me.rotNombreCompleto.BorderColor = System.Drawing.Color.LightGray
        Me.rotNombreCompleto.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotNombreCompleto.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotNombreCompleto.LocationFloat = New DevExpress.Utils.PointFloat(0!, 46.00003!)
        Me.rotNombreCompleto.Multiline = True
        Me.rotNombreCompleto.Name = "rotNombreCompleto"
        Me.rotNombreCompleto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotNombreCompleto.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotNombreCompleto.StylePriority.UseBorderColor = False
        Me.rotNombreCompleto.StylePriority.UseBorders = False
        Me.rotNombreCompleto.StylePriority.UseFont = False
        Me.rotNombreCompleto.Text = "NOMBRES Y APELLIDOS"
        '
        'rotRecibidoBeneficiario
        '
        Me.rotRecibidoBeneficiario.BorderColor = System.Drawing.Color.LightGray
        Me.rotRecibidoBeneficiario.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotRecibidoBeneficiario.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotRecibidoBeneficiario.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.00002!)
        Me.rotRecibidoBeneficiario.Multiline = True
        Me.rotRecibidoBeneficiario.Name = "rotRecibidoBeneficiario"
        Me.rotRecibidoBeneficiario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotRecibidoBeneficiario.SizeF = New System.Drawing.SizeF(300.0!, 23.0!)
        Me.rotRecibidoBeneficiario.StylePriority.UseBorderColor = False
        Me.rotRecibidoBeneficiario.StylePriority.UseBorders = False
        Me.rotRecibidoBeneficiario.StylePriority.UseFont = False
        Me.rotRecibidoBeneficiario.StylePriority.UseTextAlignment = False
        Me.rotRecibidoBeneficiario.Text = "RECIBIDO POR BENEFICIARIO"
        Me.rotRecibidoBeneficiario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'rotAutorizadoPor
        '
        Me.rotAutorizadoPor.BorderColor = System.Drawing.Color.LightGray
        Me.rotAutorizadoPor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotAutorizadoPor.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotAutorizadoPor.LocationFloat = New DevExpress.Utils.PointFloat(200.0!, 0!)
        Me.rotAutorizadoPor.Multiline = True
        Me.rotAutorizadoPor.Name = "rotAutorizadoPor"
        Me.rotAutorizadoPor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotAutorizadoPor.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotAutorizadoPor.StylePriority.UseBorderColor = False
        Me.rotAutorizadoPor.StylePriority.UseBorders = False
        Me.rotAutorizadoPor.StylePriority.UseFont = False
        Me.rotAutorizadoPor.Text = "AUTORIZADO POR"
        '
        'rotRevisadoPor
        '
        Me.rotRevisadoPor.BorderColor = System.Drawing.Color.LightGray
        Me.rotRevisadoPor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotRevisadoPor.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotRevisadoPor.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 0!)
        Me.rotRevisadoPor.Multiline = True
        Me.rotRevisadoPor.Name = "rotRevisadoPor"
        Me.rotRevisadoPor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotRevisadoPor.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotRevisadoPor.StylePriority.UseBorderColor = False
        Me.rotRevisadoPor.StylePriority.UseBorders = False
        Me.rotRevisadoPor.StylePriority.UseFont = False
        Me.rotRevisadoPor.Text = "REVISADO POR"
        '
        'rotElaboradoPor
        '
        Me.rotElaboradoPor.BorderColor = System.Drawing.Color.LightGray
        Me.rotElaboradoPor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotElaboradoPor.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotElaboradoPor.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.rotElaboradoPor.Multiline = True
        Me.rotElaboradoPor.Name = "rotElaboradoPor"
        Me.rotElaboradoPor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotElaboradoPor.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.rotElaboradoPor.StylePriority.UseBorderColor = False
        Me.rotElaboradoPor.StylePriority.UseBorders = False
        Me.rotElaboradoPor.StylePriority.UseFont = False
        Me.rotElaboradoPor.Text = "ELABORADO"
        '
        'PieReporte
        '
        Me.PieReporte.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblTotalHaber, Me.lblTotalDebe, Me.rotSumasIguales})
        Me.PieReporte.HeightF = 36.41663!
        Me.PieReporte.Name = "PieReporte"
        Me.PieReporte.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
        '
        'lblTotalHaber
        '
        Me.lblTotalHaber.BorderColor = System.Drawing.Color.LightGray
        Me.lblTotalHaber.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblTotalHaber.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Haber])")})
        Me.lblTotalHaber.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTotalHaber.LocationFloat = New DevExpress.Utils.PointFloat(523.9583!, 0!)
        Me.lblTotalHaber.Multiline = True
        Me.lblTotalHaber.Name = "lblTotalHaber"
        Me.lblTotalHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTotalHaber.SizeF = New System.Drawing.SizeF(126.0417!, 23.0!)
        Me.lblTotalHaber.StylePriority.UseBorderColor = False
        Me.lblTotalHaber.StylePriority.UseBorders = False
        Me.lblTotalHaber.StylePriority.UseFont = False
        Me.lblTotalHaber.StylePriority.UseTextAlignment = False
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.lblTotalHaber.Summary = XrSummary1
        Me.lblTotalHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lblTotalHaber.TextFormatString = "{0:n2}"
        '
        'lblTotalDebe
        '
        Me.lblTotalDebe.BorderColor = System.Drawing.Color.LightGray
        Me.lblTotalDebe.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblTotalDebe.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Debe])")})
        Me.lblTotalDebe.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTotalDebe.LocationFloat = New DevExpress.Utils.PointFloat(397.9167!, 0!)
        Me.lblTotalDebe.Multiline = True
        Me.lblTotalDebe.Name = "lblTotalDebe"
        Me.lblTotalDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTotalDebe.SizeF = New System.Drawing.SizeF(126.0417!, 23.0!)
        Me.lblTotalDebe.StylePriority.UseBorderColor = False
        Me.lblTotalDebe.StylePriority.UseBorders = False
        Me.lblTotalDebe.StylePriority.UseFont = False
        Me.lblTotalDebe.StylePriority.UseTextAlignment = False
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.lblTotalDebe.Summary = XrSummary2
        Me.lblTotalDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lblTotalDebe.TextFormatString = "{0:n2}"
        '
        'rotSumasIguales
        '
        Me.rotSumasIguales.BorderColor = System.Drawing.Color.LightGray
        Me.rotSumasIguales.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.rotSumasIguales.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotSumasIguales.LocationFloat = New DevExpress.Utils.PointFloat(122.9167!, 0!)
        Me.rotSumasIguales.Multiline = True
        Me.rotSumasIguales.Name = "rotSumasIguales"
        Me.rotSumasIguales.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.rotSumasIguales.SizeF = New System.Drawing.SizeF(274.9999!, 23.0!)
        Me.rotSumasIguales.StylePriority.UseBorderColor = False
        Me.rotSumasIguales.StylePriority.UseBorders = False
        Me.rotSumasIguales.StylePriority.UseFont = False
        Me.rotSumasIguales.StylePriority.UseTextAlignment = False
        Me.rotSumasIguales.Text = "SUMAS IGUALES"
        Me.rotSumasIguales.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrPlantillaCheque
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.DetalleCheque, Me.EncabezadoCheque, Me.EncabezadoPagina, Me.PiePagina, Me.PieReporte})
        Me.DrawWatermark = True
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(100, 100, 0, 59)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents DetalleCheque As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents EncabezadoCheque As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents rotTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xpLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lblRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMoneda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents EncabezadoPagina As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents lblMarcoCheque As DevExpress.XtraReports.UI.XRShape
    Friend WithEvents rotPaisCiudad As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFechaMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTCParalelo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMonedaEP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNoCheque As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblConcepto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMontoLetras As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblBeneficiario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMonto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PiePagina As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents rotFechaEntrega As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotFirma As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotNombreCompleto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotRecibidoBeneficiario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotAutorizadoPor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotRevisadoPor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotElaboradoPor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCuentaContable As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PieReporte As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents lblHaber As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDebe As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNombreCuenta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalDebe As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotSumasIguales As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalHaber As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNoCuenta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotHaber As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotDebe As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotNCC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotIdCC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNoChequeEncabezado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotAutorizadoPorCentral As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotRevisadoPorCentral As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotElaboradoPorCentral As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRazonSocialProv As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotConcepto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPictureBox1 As DevExpress.XtraReports.UI.XRPictureBox
End Class
