<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrArqueoCajaResumen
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
        Dim Recipient1 As DevExpress.XtraPrinting.Recipient = New DevExpress.XtraPrinting.Recipient()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrsrCajaDolares = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrCajaCordobas = New DevExpress.XtraReports.UI.XRSubreport()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.xrRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrpbLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.xlPeriodoBC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlRC = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.XrControlStyle1 = New DevExpress.XtraReports.UI.XRControlStyle()
        Me.XrPageBreak1 = New DevExpress.XtraReports.UI.XRPageBreak()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrlAnexo01 = New DevExpress.XtraReports.UI.XRLabel()
        Me.subDetalleDenominacion = New DevExpress.XtraReports.UI.XRSubreport()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.subDetalleDocumentosD = New DevExpress.XtraReports.UI.XRSubreport()
        Me.subDetalleDenominacionD = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrlAnexo02 = New DevExpress.XtraReports.UI.XRLabel()
        Me.subDetalleDocumentos = New DevExpress.XtraReports.UI.XRSubreport()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.xlHoraCierre = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlFechaCierre = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrlTotaROC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrlTC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrlROCAfectados = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo1 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrLabel12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 29.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 42.0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrCajaDolares, Me.xrsrCajaCordobas})
        Me.Detail.Font = New DevExpress.Drawing.DXFont("Arial", 8.0!)
        Me.Detail.HeightF = 44.45832!
        Me.Detail.Name = "Detail"
        Me.Detail.StylePriority.UseFont = False
        '
        'xrsrCajaDolares
        '
        Me.xrsrCajaDolares.CanShrink = True
        Me.xrsrCajaDolares.LocationFloat = New DevExpress.Utils.PointFloat(462.5419!, 0!)
        Me.xrsrCajaDolares.Name = "xrsrCajaDolares"
        Me.xrsrCajaDolares.SizeF = New System.Drawing.SizeF(283.4583!, 44.45832!)
        '
        'xrsrCajaCordobas
        '
        Me.xrsrCajaCordobas.CanShrink = True
        Me.xrsrCajaCordobas.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrsrCajaCordobas.Name = "xrsrCajaCordobas"
        Me.xrsrCajaCordobas.SizeF = New System.Drawing.SizeF(462.5419!, 44.45832!)
        '
        'PageHeader
        '
        Me.PageHeader.HeightF = 9.62518!
        Me.PageHeader.Name = "PageHeader"
        '
        'xrRazonSocial
        '
        Me.xrRazonSocial.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 14.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRazonSocial.ForeColor = System.Drawing.Color.Black
        Me.xrRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrRazonSocial.Name = "xrRazonSocial"
        Me.xrRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRazonSocial.SizeF = New System.Drawing.SizeF(746.0!, 30.0!)
        Me.xrRazonSocial.StylePriority.UseFont = False
        Me.xrRazonSocial.StylePriority.UseForeColor = False
        Me.xrRazonSocial.StylePriority.UseTextAlignment = False
        Me.xrRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrpbLogo
        '
        Me.xrpbLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrpbLogo.Name = "xrpbLogo"
        Me.xrpbLogo.SizeF = New System.Drawing.SizeF(105.7917!, 82.99998!)
        Me.xrpbLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'xlPeriodoBC
        '
        Me.xlPeriodoBC.Font = New DevExpress.Drawing.DXFont("Arial", 12.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlPeriodoBC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 30.0!)
        Me.xlPeriodoBC.Name = "xlPeriodoBC"
        Me.xlPeriodoBC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodoBC.SizeF = New System.Drawing.SizeF(746.0001!, 22.99999!)
        Me.xlPeriodoBC.StylePriority.UseFont = False
        Me.xlPeriodoBC.StylePriority.UseTextAlignment = False
        Me.xlPeriodoBC.Text = "ARQUEO DE CAJA"
        Me.xlPeriodoBC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xlRC
        '
        Me.xlRC.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlRC.ForeColor = System.Drawing.Color.Black
        Me.xlRC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 52.99999!)
        Me.xlRC.Name = "xlRC"
        Me.xlRC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlRC.SizeF = New System.Drawing.SizeF(745.9999!, 23.00002!)
        Me.xlRC.StylePriority.UseFont = False
        Me.xlRC.StylePriority.UseForeColor = False
        Me.xlRC.StylePriority.UseTextAlignment = False
        Me.xlRC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPageInfo1, Me.XrLabel12, Me.XrPageInfo2})
        Me.PageFooter.HeightF = 82.45844!
        Me.PageFooter.Name = "PageFooter"
        '
        'XrControlStyle1
        '
        Me.XrControlStyle1.Name = "XrControlStyle1"
        Me.XrControlStyle1.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        '
        'XrPageBreak1
        '
        Me.XrPageBreak1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrPageBreak1.Name = "XrPageBreak1"
        '
        'XrLabel4
        '
        Me.XrLabel4.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 11.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(248.8126!, 10.00001!)
        Me.XrLabel4.Multiline = True
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(271.875!, 23.0!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "Anexos del Arqueo ( B )"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrlAnexo01
        '
        Me.xrlAnexo01.BackColor = System.Drawing.Color.Black
        Me.xrlAnexo01.BorderColor = System.Drawing.Color.LightGray
        Me.xrlAnexo01.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrlAnexo01.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 11.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlAnexo01.ForeColor = System.Drawing.Color.White
        Me.xrlAnexo01.LocationFloat = New DevExpress.Utils.PointFloat(0!, 56.00002!)
        Me.xrlAnexo01.Multiline = True
        Me.xrlAnexo01.Name = "xrlAnexo01"
        Me.xrlAnexo01.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlAnexo01.SizeF = New System.Drawing.SizeF(746.0002!, 23.0!)
        Me.xrlAnexo01.StylePriority.UseBackColor = False
        Me.xrlAnexo01.StylePriority.UseBorderColor = False
        Me.xrlAnexo01.StylePriority.UseBorders = False
        Me.xrlAnexo01.StylePriority.UseFont = False
        Me.xrlAnexo01.StylePriority.UseForeColor = False
        Me.xrlAnexo01.StylePriority.UseTextAlignment = False
        Me.xrlAnexo01.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'subDetalleDenominacion
        '
        Me.subDetalleDenominacion.LocationFloat = New DevExpress.Utils.PointFloat(0!, 85.0!)
        Me.subDetalleDenominacion.Name = "subDetalleDenominacion"
        Me.subDetalleDenominacion.SizeF = New System.Drawing.SizeF(376.3116!, 23.0!)
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.subDetalleDocumentosD, Me.subDetalleDenominacionD, Me.xrlAnexo02, Me.subDetalleDocumentos, Me.subDetalleDenominacion, Me.xrlAnexo01, Me.XrLabel4, Me.XrPageBreak1})
        Me.ReportFooter.HeightF = 185.3749!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'subDetalleDocumentosD
        '
        Me.subDetalleDocumentosD.CanShrink = True
        Me.subDetalleDocumentosD.LocationFloat = New DevExpress.Utils.PointFloat(376.3116!, 152.3749!)
        Me.subDetalleDocumentosD.Name = "subDetalleDocumentosD"
        Me.subDetalleDocumentosD.SizeF = New System.Drawing.SizeF(376.31!, 22.99998!)
        '
        'subDetalleDenominacionD
        '
        Me.subDetalleDenominacionD.LocationFloat = New DevExpress.Utils.PointFloat(376.3116!, 85.00002!)
        Me.subDetalleDenominacionD.Name = "subDetalleDenominacionD"
        Me.subDetalleDenominacionD.SizeF = New System.Drawing.SizeF(369.6882!, 23.0!)
        '
        'xrlAnexo02
        '
        Me.xrlAnexo02.BackColor = System.Drawing.Color.Black
        Me.xrlAnexo02.BorderColor = System.Drawing.Color.LightGray
        Me.xrlAnexo02.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrlAnexo02.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 11.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlAnexo02.ForeColor = System.Drawing.Color.White
        Me.xrlAnexo02.LocationFloat = New DevExpress.Utils.PointFloat(0!, 124.375!)
        Me.xrlAnexo02.Multiline = True
        Me.xrlAnexo02.Name = "xrlAnexo02"
        Me.xrlAnexo02.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlAnexo02.SizeF = New System.Drawing.SizeF(752.6215!, 22.99998!)
        Me.xrlAnexo02.StylePriority.UseBackColor = False
        Me.xrlAnexo02.StylePriority.UseBorderColor = False
        Me.xrlAnexo02.StylePriority.UseBorders = False
        Me.xrlAnexo02.StylePriority.UseFont = False
        Me.xrlAnexo02.StylePriority.UseForeColor = False
        Me.xrlAnexo02.StylePriority.UseTextAlignment = False
        Me.xrlAnexo02.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'subDetalleDocumentos
        '
        Me.subDetalleDocumentos.CanShrink = True
        Me.subDetalleDocumentos.LocationFloat = New DevExpress.Utils.PointFloat(0!, 152.375!)
        Me.subDetalleDocumentos.Name = "subDetalleDocumentos"
        Me.subDetalleDocumentos.SizeF = New System.Drawing.SizeF(376.3116!, 22.99998!)
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xlHoraCierre, Me.xlFechaCierre, Me.xrRazonSocial, Me.xrpbLogo, Me.xlPeriodoBC, Me.xlRC, Me.xrlTotaROC, Me.xrlTC, Me.xrlROCAfectados})
        Me.ReportHeader.HeightF = 225.4583!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xlHoraCierre
        '
        Me.xlHoraCierre.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlHoraCierre.ForeColor = System.Drawing.Color.Black
        Me.xlHoraCierre.LocationFloat = New DevExpress.Utils.PointFloat(0!, 99.00001!)
        Me.xlHoraCierre.Name = "xlHoraCierre"
        Me.xlHoraCierre.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlHoraCierre.SizeF = New System.Drawing.SizeF(745.9999!, 23.00002!)
        Me.xlHoraCierre.StylePriority.UseFont = False
        Me.xlHoraCierre.StylePriority.UseForeColor = False
        Me.xlHoraCierre.StylePriority.UseTextAlignment = False
        Me.xlHoraCierre.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xlFechaCierre
        '
        Me.xlFechaCierre.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlFechaCierre.ForeColor = System.Drawing.Color.Black
        Me.xlFechaCierre.LocationFloat = New DevExpress.Utils.PointFloat(0!, 75.99999!)
        Me.xlFechaCierre.Name = "xlFechaCierre"
        Me.xlFechaCierre.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlFechaCierre.SizeF = New System.Drawing.SizeF(745.9999!, 23.00002!)
        Me.xlFechaCierre.StylePriority.UseFont = False
        Me.xlFechaCierre.StylePriority.UseForeColor = False
        Me.xlFechaCierre.StylePriority.UseTextAlignment = False
        Me.xlFechaCierre.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrlTotaROC
        '
        Me.xrlTotaROC.BackColor = System.Drawing.Color.Black
        Me.xrlTotaROC.BorderColor = System.Drawing.Color.LightGray
        Me.xrlTotaROC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrlTotaROC.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlTotaROC.ForeColor = System.Drawing.Color.White
        Me.xrlTotaROC.LocationFloat = New DevExpress.Utils.PointFloat(165.4167!, 191.8749!)
        Me.xrlTotaROC.Name = "xrlTotaROC"
        Me.xrlTotaROC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlTotaROC.SizeF = New System.Drawing.SizeF(425.1667!, 23.00002!)
        Me.xrlTotaROC.StylePriority.UseBackColor = False
        Me.xrlTotaROC.StylePriority.UseBorderColor = False
        Me.xrlTotaROC.StylePriority.UseBorders = False
        Me.xrlTotaROC.StylePriority.UseFont = False
        Me.xrlTotaROC.StylePriority.UseForeColor = False
        Me.xrlTotaROC.StylePriority.UseTextAlignment = False
        Me.xrlTotaROC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrlTC
        '
        Me.xrlTC.BorderColor = System.Drawing.Color.LightGray
        Me.xrlTC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrlTC.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlTC.ForeColor = System.Drawing.Color.DodgerBlue
        Me.xrlTC.LocationFloat = New DevExpress.Utils.PointFloat(580.7299!, 122.0!)
        Me.xrlTC.Name = "xrlTC"
        Me.xrlTC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.xrlTC.SizeF = New System.Drawing.SizeF(149.645!, 23.00002!)
        Me.xrlTC.StylePriority.UseBorderColor = False
        Me.xrlTC.StylePriority.UseBorders = False
        Me.xrlTC.StylePriority.UseFont = False
        Me.xrlTC.StylePriority.UseForeColor = False
        Me.xrlTC.StylePriority.UsePadding = False
        Me.xrlTC.StylePriority.UseTextAlignment = False
        Me.xrlTC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrlROCAfectados
        '
        Me.xrlROCAfectados.BackColor = System.Drawing.Color.Black
        Me.xrlROCAfectados.BorderColor = System.Drawing.Color.LightGray
        Me.xrlROCAfectados.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrlROCAfectados.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlROCAfectados.ForeColor = System.Drawing.Color.White
        Me.xrlROCAfectados.LocationFloat = New DevExpress.Utils.PointFloat(165.4165!, 158.0!)
        Me.xrlROCAfectados.Name = "xrlROCAfectados"
        Me.xrlROCAfectados.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 100.0!)
        Me.xrlROCAfectados.SizeF = New System.Drawing.SizeF(425.1669!, 22.1666!)
        Me.xrlROCAfectados.StylePriority.UseBackColor = False
        Me.xrlROCAfectados.StylePriority.UseBorderColor = False
        Me.xrlROCAfectados.StylePriority.UseBorders = False
        Me.xrlROCAfectados.StylePriority.UseFont = False
        Me.xrlROCAfectados.StylePriority.UseForeColor = False
        Me.xrlROCAfectados.StylePriority.UsePadding = False
        Me.xrlROCAfectados.StylePriority.UseTextAlignment = False
        Me.xrlROCAfectados.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrPageInfo1
        '
        Me.XrPageInfo1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo1.LocationFloat = New DevExpress.Utils.PointFloat(376.3116!, 31.33341!)
        Me.XrPageInfo1.Name = "XrPageInfo1"
        Me.XrPageInfo1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo1.SizeF = New System.Drawing.SizeF(99.91678!, 23.0!)
        Me.XrPageInfo1.StylePriority.UseFont = False
        Me.XrPageInfo1.StylePriority.UseTextAlignment = False
        Me.XrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'XrLabel12
        '
        Me.XrLabel12.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel12.LocationFloat = New DevExpress.Utils.PointFloat(0!, 31.33341!)
        Me.XrLabel12.Name = "XrLabel12"
        Me.XrLabel12.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel12.SizeF = New System.Drawing.SizeF(362.5001!, 23.0!)
        Me.XrLabel12.StylePriority.UseFont = False
        Me.XrLabel12.StylePriority.UseTextAlignment = False
        Me.XrLabel12.Text = "ERP/®ScontA - Caja"
        Me.XrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(481.1218!, 31.33341!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(271.4998!, 23.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        Me.XrPageInfo2.StylePriority.UseTextAlignment = False
        Me.XrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.XrPageInfo2.TextFormatString = "{0:dddd, d 'de' MMMM 'de' yyyy HH:mm}"
        '
        'xrArqueoCajaResumen
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.PageHeader, Me.PageFooter, Me.ReportFooter, Me.ReportHeader})
        Recipient1.Address = "fverdes@hotmail.com"
        Recipient1.ContactName = "Carlos Guido"
        Me.ExportOptions.Email.AdditionalRecipients.AddRange(New DevExpress.XtraPrinting.Recipient() {Recipient1})
        Me.ExportOptions.Email.RecipientAddress = "michelborge202@gmail.com"
        Me.ExportOptions.Email.RecipientAddressPrefix = "SMTP: "
        Me.ExportOptions.Email.RecipientName = "Michel Borge"
        Me.ExportOptions.Email.Subject = "Envío de Arqueo de Caja Córdobas y Dólares"
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(44, 50, 29, 42)
        Me.StyleSheet.AddRange(New DevExpress.XtraReports.UI.XRControlStyle() {Me.XrControlStyle1})
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents xrRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrpbLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents xlPeriodoBC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlRC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrControlStyle1 As DevExpress.XtraReports.UI.XRControlStyle
    Friend WithEvents XrPageBreak1 As DevExpress.XtraReports.UI.XRPageBreak
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlAnexo01 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents subDetalleDenominacion As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents xrlAnexo02 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents subDetalleDocumentos As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrCajaDolares As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrCajaCordobas As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents subDetalleDocumentosD As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents subDetalleDenominacionD As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrlTotaROC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlTC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlROCAfectados As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlFechaCierre As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlHoraCierre As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo1 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
End Class
