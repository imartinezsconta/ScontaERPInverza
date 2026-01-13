<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrSituacionFinancieraAMTC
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
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrTable1 = New DevExpress.XtraReports.UI.XRTable()
        Me.XrTableRow1 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.XrTableCell3 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell1 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell2 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.xrAno = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlPeriodoBG = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPeriodo = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrpbLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrAC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrAP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRotRP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrEC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrEP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRotAP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRotEP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrTC = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrPageInfo1 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.xrlDiferencial = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 10.95834!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 12.375!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrTable1})
        Me.Detail.HeightF = 20.0!
        Me.Detail.Name = "Detail"
        '
        'XrTable1
        '
        Me.XrTable1.BorderColor = System.Drawing.Color.Silver
        Me.XrTable1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrTable1.Font = New DevExpress.Drawing.DXFont("Arial", 8.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrTable1.ForeColor = System.Drawing.Color.Navy
        Me.XrTable1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrTable1.Name = "XrTable1"
        Me.XrTable1.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.XrTableRow1})
        Me.XrTable1.SizeF = New System.Drawing.SizeF(734.0!, 20.0!)
        Me.XrTable1.StylePriority.UseBorderColor = False
        Me.XrTable1.StylePriority.UseBorders = False
        Me.XrTable1.StylePriority.UseFont = False
        Me.XrTable1.StylePriority.UseForeColor = False
        Me.XrTable1.StylePriority.UseTextAlignment = False
        Me.XrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrTableRow1
        '
        Me.XrTableRow1.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.XrTableCell3, Me.XrTableCell1, Me.XrTableCell2})
        Me.XrTableRow1.Name = "XrTableRow1"
        Me.XrTableRow1.Weight = 1.0R
        '
        'XrTableCell3
        '
        Me.XrTableCell3.BackColor = System.Drawing.Color.Transparent
        Me.XrTableCell3.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[CuentaReporte]"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel]=1,'Gainsboro' ,'Transparent' )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Rotulo] <> '' Or [Nivel] = 1,9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Rotulo] <> '' Or [Nivel] = 1,true ,iif([Nivel] = 2, true, false) )")})
        Me.XrTableCell3.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell3.Multiline = True
        Me.XrTableCell3.Name = "XrTableCell3"
        Me.XrTableCell3.Padding = New DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100.0!)
        Me.XrTableCell3.StylePriority.UseBackColor = False
        Me.XrTableCell3.StylePriority.UseForeColor = False
        Me.XrTableCell3.StylePriority.UsePadding = False
        Me.XrTableCell3.Weight = 0.5630052727649163R
        '
        'XrTableCell1
        '
        Me.XrTableCell1.BackColor = System.Drawing.Color.Transparent
        Me.XrTableCell1.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion Cuenta]"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel]=1,'Gainsboro' ,'Transparent' )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Rotulo] <> '' Or [Nivel] = 1,9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Rotulo] <> '' Or [Nivel] = 1,true ,iif([Nivel] = 2, true, false) )")})
        Me.XrTableCell1.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell1.Multiline = True
        Me.XrTableCell1.Name = "XrTableCell1"
        Me.XrTableCell1.Padding = New DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100.0!)
        Me.XrTableCell1.StylePriority.UseBackColor = False
        Me.XrTableCell1.StylePriority.UseForeColor = False
        Me.XrTableCell1.StylePriority.UsePadding = False
        Me.XrTableCell1.Weight = 2.869991072257247R
        '
        'XrTableCell2
        '
        Me.XrTableCell2.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel]=1,'Gainsboro' ,'Transparent' )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Rotulo] <> '' Or [Nivel] = 1,9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Rotulo] <> '' Or [Nivel] = 1,true ,iif([Nivel] = 2, true, false) )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "iif([Valor]=0,'',[Valor]) / [TCFinalMes]")})
        Me.XrTableCell2.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell2.Multiline = True
        Me.XrTableCell2.Name = "XrTableCell2"
        Me.XrTableCell2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 8, 0, 0, 100.0!)
        Me.XrTableCell2.StylePriority.UseForeColor = False
        Me.XrTableCell2.StylePriority.UsePadding = False
        Me.XrTableCell2.StylePriority.UseTextAlignment = False
        Me.XrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrTableCell2.TextFormatString = "{0:n2}"
        Me.XrTableCell2.Weight = 0.699462287814176R
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrAno, Me.XrLabel2, Me.xlPeriodoBG, Me.xrPeriodo, Me.XrLabel11, Me.xrRazonSocial, Me.xrpbLogo})
        Me.PageHeader.HeightF = 103.2917!
        Me.PageHeader.Name = "PageHeader"
        '
        'xrAno
        '
        Me.xrAno.BackColor = System.Drawing.Color.Gainsboro
        Me.xrAno.BorderColor = System.Drawing.Color.Silver
        Me.xrAno.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrAno.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrAno.ForeColor = System.Drawing.Color.Black
        Me.xrAno.LocationFloat = New DevExpress.Utils.PointFloat(609.7628!, 83.00001!)
        Me.xrAno.Name = "xrAno"
        Me.xrAno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 10, 0, 0, 100.0!)
        Me.xrAno.SizeF = New System.Drawing.SizeF(124.2372!, 20.29169!)
        Me.xrAno.StylePriority.UseBackColor = False
        Me.xrAno.StylePriority.UseBorderColor = False
        Me.xrAno.StylePriority.UseBorders = False
        Me.xrAno.StylePriority.UseFont = False
        Me.xrAno.StylePriority.UseForeColor = False
        Me.xrAno.StylePriority.UsePadding = False
        Me.xrAno.StylePriority.UseTextAlignment = False
        Me.xrAno.Text = "Total"
        Me.xrAno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel2
        '
        Me.XrLabel2.BackColor = System.Drawing.Color.Gainsboro
        Me.XrLabel2.BorderColor = System.Drawing.Color.Silver
        Me.XrLabel2.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel2.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel2.ForeColor = System.Drawing.Color.White
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(0!, 83.00001!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(609.7628!, 20.29173!)
        Me.XrLabel2.StylePriority.UseBackColor = False
        Me.XrLabel2.StylePriority.UseBorderColor = False
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseForeColor = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xlPeriodoBG
        '
        Me.xlPeriodoBG.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlPeriodoBG.ForeColor = System.Drawing.Color.Black
        Me.xlPeriodoBG.LocationFloat = New DevExpress.Utils.PointFloat(138.0!, 59.99999!)
        Me.xlPeriodoBG.Name = "xlPeriodoBG"
        Me.xlPeriodoBG.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodoBG.SizeF = New System.Drawing.SizeF(462.71!, 23.00002!)
        Me.xlPeriodoBG.StylePriority.UseFont = False
        Me.xlPeriodoBG.StylePriority.UseForeColor = False
        Me.xlPeriodoBG.StylePriority.UseTextAlignment = False
        Me.xlPeriodoBG.Text = "(Cifras expresadas en Dólar)"
        Me.xlPeriodoBG.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrPeriodo
        '
        Me.xrPeriodo.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrPeriodo.ForeColor = System.Drawing.Color.Black
        Me.xrPeriodo.LocationFloat = New DevExpress.Utils.PointFloat(138.0!, 39.99998!)
        Me.xrPeriodo.Name = "xrPeriodo"
        Me.xrPeriodo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrPeriodo.SizeF = New System.Drawing.SizeF(462.71!, 20.0!)
        Me.xrPeriodo.StylePriority.UseFont = False
        Me.xrPeriodo.StylePriority.UseForeColor = False
        Me.xrPeriodo.StylePriority.UseTextAlignment = False
        Me.xrPeriodo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel11
        '
        Me.XrLabel11.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel11.ForeColor = System.Drawing.Color.Black
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(138.0!, 20.0!)
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(462.71!, 20.0!)
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UseForeColor = False
        Me.XrLabel11.StylePriority.UseTextAlignment = False
        Me.XrLabel11.Text = "ESTADO DE SITUACION FINANCIERA"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRazonSocial
        '
        Me.xrRazonSocial.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRazonSocial.ForeColor = System.Drawing.Color.Black
        Me.xrRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(138.0!, 0!)
        Me.xrRazonSocial.Name = "xrRazonSocial"
        Me.xrRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRazonSocial.SizeF = New System.Drawing.SizeF(462.71!, 20.0!)
        Me.xrRazonSocial.StylePriority.UseFont = False
        Me.xrRazonSocial.StylePriority.UseForeColor = False
        Me.xrRazonSocial.StylePriority.UseTextAlignment = False
        Me.xrRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrpbLogo
        '
        Me.xrpbLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrpbLogo.Name = "xrpbLogo"
        Me.xrpbLogo.SizeF = New System.Drawing.SizeF(138.0!, 82.99998!)
        Me.xrpbLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrAC, Me.xrAP, Me.xrRC, Me.xrRP, Me.xrRotRP, Me.xrEC, Me.xrEP, Me.xrRotAP, Me.xrRotEP, Me.xrTC})
        Me.ReportFooter.HeightF = 171.4583!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrAC
        '
        Me.xrAC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrAC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrAC.LocationFloat = New DevExpress.Utils.PointFloat(510.1978!, 146.9169!)
        Me.xrAC.Multiline = True
        Me.xrAC.Name = "xrAC"
        Me.xrAC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrAC.SizeF = New System.Drawing.SizeF(223.8021!, 19.87505!)
        Me.xrAC.StylePriority.UseBorders = False
        Me.xrAC.StylePriority.UseFont = False
        Me.xrAC.StylePriority.UseTextAlignment = False
        Me.xrAC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrAP
        '
        Me.xrAP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrAP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrAP.LocationFloat = New DevExpress.Utils.PointFloat(510.1978!, 127.0418!)
        Me.xrAP.Multiline = True
        Me.xrAP.Name = "xrAP"
        Me.xrAP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrAP.SizeF = New System.Drawing.SizeF(223.8021!, 19.87505!)
        Me.xrAP.StylePriority.UseBorders = False
        Me.xrAP.StylePriority.UseFont = False
        Me.xrAP.StylePriority.UseTextAlignment = False
        Me.xrAP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRC
        '
        Me.xrRC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrRC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRC.LocationFloat = New DevExpress.Utils.PointFloat(254.3334!, 146.9169!)
        Me.xrRC.Multiline = True
        Me.xrRC.Name = "xrRC"
        Me.xrRC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRC.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRC.StylePriority.UseBorders = False
        Me.xrRC.StylePriority.UseFont = False
        Me.xrRC.StylePriority.UseTextAlignment = False
        Me.xrRC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRP
        '
        Me.xrRP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrRP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRP.LocationFloat = New DevExpress.Utils.PointFloat(254.3334!, 127.0418!)
        Me.xrRP.Multiline = True
        Me.xrRP.Name = "xrRP"
        Me.xrRP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRP.StylePriority.UseBorders = False
        Me.xrRP.StylePriority.UseFont = False
        Me.xrRP.StylePriority.UseTextAlignment = False
        Me.xrRP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRotRP
        '
        Me.xrRotRP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotRP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotRP.LocationFloat = New DevExpress.Utils.PointFloat(254.3331!, 107.1668!)
        Me.xrRotRP.Multiline = True
        Me.xrRotRP.Name = "xrRotRP"
        Me.xrRotRP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRotRP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRotRP.StylePriority.UseBorders = False
        Me.xrRotRP.StylePriority.UseFont = False
        Me.xrRotRP.StylePriority.UseTextAlignment = False
        Me.xrRotRP.Text = "REVISADO POR"
        Me.xrRotRP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrEC
        '
        Me.xrEC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrEC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrEC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 146.9169!)
        Me.xrEC.Multiline = True
        Me.xrEC.Name = "xrEC"
        Me.xrEC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrEC.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrEC.StylePriority.UseBorders = False
        Me.xrEC.StylePriority.UseFont = False
        Me.xrEC.StylePriority.UseTextAlignment = False
        Me.xrEC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrEP
        '
        Me.xrEP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrEP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrEP.LocationFloat = New DevExpress.Utils.PointFloat(0.0001271566!, 127.0418!)
        Me.xrEP.Multiline = True
        Me.xrEP.Name = "xrEP"
        Me.xrEP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrEP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrEP.StylePriority.UseBorders = False
        Me.xrEP.StylePriority.UseFont = False
        Me.xrEP.StylePriority.UseTextAlignment = False
        Me.xrEP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRotAP
        '
        Me.xrRotAP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotAP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotAP.LocationFloat = New DevExpress.Utils.PointFloat(510.1977!, 107.1668!)
        Me.xrRotAP.Multiline = True
        Me.xrRotAP.Name = "xrRotAP"
        Me.xrRotAP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRotAP.SizeF = New System.Drawing.SizeF(223.8022!, 19.87505!)
        Me.xrRotAP.StylePriority.UseBorders = False
        Me.xrRotAP.StylePriority.UseFont = False
        Me.xrRotAP.StylePriority.UseTextAlignment = False
        Me.xrRotAP.Text = "AUTORIZADO POR"
        Me.xrRotAP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRotEP
        '
        Me.xrRotEP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotEP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotEP.LocationFloat = New DevExpress.Utils.PointFloat(0!, 107.1668!)
        Me.xrRotEP.Multiline = True
        Me.xrRotEP.Name = "xrRotEP"
        Me.xrRotEP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRotEP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRotEP.StylePriority.UseBorders = False
        Me.xrRotEP.StylePriority.UseFont = False
        Me.xrRotEP.StylePriority.UseTextAlignment = False
        Me.xrRotEP.Text = "ELABORADO POR"
        Me.xrRotEP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrTC
        '
        Me.xrTC.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.xrTC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrTC.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrTC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrTC.Name = "xrTC"
        Me.xrTC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrTC.SizeF = New System.Drawing.SizeF(223.8002!, 23.0!)
        Me.xrTC.StylePriority.UseBackColor = False
        Me.xrTC.StylePriority.UseBorders = False
        Me.xrTC.StylePriority.UseFont = False
        Me.xrTC.StylePriority.UseTextAlignment = False
        Me.xrTC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPageInfo2, Me.XrPageInfo1, Me.XrLabel1})
        Me.PageFooter.HeightF = 57.50001!
        Me.PageFooter.Name = "PageFooter"
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(510.1978!, 18.95822!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(223.8022!, 23.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        Me.XrPageInfo2.StylePriority.UseTextAlignment = False
        Me.XrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.XrPageInfo2.TextFormatString = "{0:dddd, d 'de' MMMM 'de' yyyy HH:mm}"
        '
        'XrPageInfo1
        '
        Me.XrPageInfo1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo1.LocationFloat = New DevExpress.Utils.PointFloat(328.1251!, 18.95822!)
        Me.XrPageInfo1.Name = "XrPageInfo1"
        Me.XrPageInfo1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo1.SizeF = New System.Drawing.SizeF(99.91678!, 23.0!)
        Me.XrPageInfo1.StylePriority.UseFont = False
        Me.XrPageInfo1.StylePriority.UseTextAlignment = False
        Me.XrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'XrLabel1
        '
        Me.XrLabel1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 18.95822!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(223.8!, 23.0!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "ERP/®ScontA - Contabilidad"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrlDiferencial, Me.XrLabel8})
        Me.GroupHeader1.HeightF = 24.95817!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'xrlDiferencial
        '
        Me.xrlDiferencial.BackColor = System.Drawing.Color.White
        Me.xrlDiferencial.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrlDiferencial.BorderWidth = 0!
        Me.xrlDiferencial.Font = New DevExpress.Drawing.DXFont("Arial", 8.25!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrlDiferencial.ForeColor = System.Drawing.Color.Maroon
        Me.xrlDiferencial.LocationFloat = New DevExpress.Utils.PointFloat(609.7628!, 0!)
        Me.xrlDiferencial.Multiline = True
        Me.xrlDiferencial.Name = "xrlDiferencial"
        Me.xrlDiferencial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlDiferencial.SizeF = New System.Drawing.SizeF(124.2371!, 23.0!)
        Me.xrlDiferencial.StylePriority.UseBackColor = False
        Me.xrlDiferencial.StylePriority.UseBorders = False
        Me.xrlDiferencial.StylePriority.UseBorderWidth = False
        Me.xrlDiferencial.StylePriority.UseFont = False
        Me.xrlDiferencial.StylePriority.UseForeColor = False
        Me.xrlDiferencial.StylePriority.UseTextAlignment = False
        Me.xrlDiferencial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrlDiferencial.TextFormatString = "{0:n2}"
        '
        'XrLabel8
        '
        Me.XrLabel8.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(532.1653!, 1.958166!)
        Me.XrLabel8.Multiline = True
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(77.5976!, 23.0!)
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.Text = "Diferencia:"
        '
        'xrSituacionFinancieraAMTC
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.PageHeader, Me.ReportFooter, Me.PageFooter, Me.GroupHeader1})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(55, 61, 11, 12)
        Me.Version = "18.2"
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents xrpbLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents xrRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPeriodo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlPeriodoBG As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrTable1 As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents XrTableRow1 As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents XrTableCell3 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell1 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell2 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents xrTC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRotRP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrEC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrEP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRotAP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRotEP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo1 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlDiferencial As DevExpress.XtraReports.UI.XRLabel
End Class
