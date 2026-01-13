<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrInformeDinamicoPlanillas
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
        Dim XrGroupSortingSummary1 As DevExpress.XtraReports.UI.XRGroupSortingSummary = New DevExpress.XtraReports.UI.XRGroupSortingSummary()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.xlPeriodo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrpbLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrlAutorizo = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel118 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel117 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrlReviso = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel115 = New DevExpress.XtraReports.UI.XRLabel()
        Me.gfDepartamento = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.ghDepartamento = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrLabel31 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo1 = New DevExpress.XtraReports.UI.XRPageInfo()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 33.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.HeightF = 23.0!
        Me.Detail.Name = "Detail"
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xlPeriodo, Me.xrRazonSocial, Me.XrLabel11, Me.xrpbLogo})
        Me.PageHeader.HeightF = 137.6666!
        Me.PageHeader.Name = "PageHeader"
        '
        'xlPeriodo
        '
        Me.xlPeriodo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat('Del: ',FormatString('{0:dd/MM/yyyy}',[Fecha Inicio]),' Al: ',FormatString" &
                    "('{0:dd/MM/yyyy}',[Fecha Fin]))")})
        Me.xlPeriodo.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlPeriodo.ForeColor = System.Drawing.Color.Black
        Me.xlPeriodo.LocationFloat = New DevExpress.Utils.PointFloat(656.604!, 40.00001!)
        Me.xlPeriodo.Name = "xlPeriodo"
        Me.xlPeriodo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodo.SizeF = New System.Drawing.SizeF(789.792!, 20.0!)
        Me.xlPeriodo.StylePriority.UseFont = False
        Me.xlPeriodo.StylePriority.UseForeColor = False
        Me.xlPeriodo.StylePriority.UseTextAlignment = False
        Me.xlPeriodo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRazonSocial
        '
        Me.xrRazonSocial.Font = New DevExpress.Drawing.DXFont("Arial", 11.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRazonSocial.ForeColor = System.Drawing.Color.Black
        Me.xrRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(656.604!, 0!)
        Me.xrRazonSocial.Name = "xrRazonSocial"
        Me.xrRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRazonSocial.SizeF = New System.Drawing.SizeF(789.7919!, 20.0!)
        Me.xrRazonSocial.StylePriority.UseFont = False
        Me.xrRazonSocial.StylePriority.UseForeColor = False
        Me.xrRazonSocial.StylePriority.UseTextAlignment = False
        Me.xrRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel11
        '
        Me.XrLabel11.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel11.ForeColor = System.Drawing.Color.Black
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(656.604!, 20.00001!)
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(789.7919!, 20.0!)
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UseForeColor = False
        Me.XrLabel11.StylePriority.UseTextAlignment = False
        Me.XrLabel11.Text = "Nómina de Pago Detallada"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrpbLogo
        '
        Me.xrpbLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrpbLogo.Name = "xrpbLogo"
        Me.xrpbLogo.SizeF = New System.Drawing.SizeF(142.7083!, 95.99997!)
        Me.xrpbLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPageInfo2, Me.XrLabel31, Me.XrPageInfo1})
        Me.PageFooter.HeightF = 70.83334!
        Me.PageFooter.Name = "PageFooter"
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrlAutorizo, Me.XrLabel118, Me.XrLabel117, Me.xrlReviso, Me.XrLabel115})
        Me.ReportFooter.HeightF = 187.5!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrlAutorizo
        '
        Me.xrlAutorizo.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrlAutorizo.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlAutorizo.LocationFloat = New DevExpress.Utils.PointFloat(1707.75!, 128.3333!)
        Me.xrlAutorizo.Multiline = True
        Me.xrlAutorizo.Name = "xrlAutorizo"
        Me.xrlAutorizo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlAutorizo.SizeF = New System.Drawing.SizeF(471.25!, 25.20834!)
        Me.xrlAutorizo.StylePriority.UseBorders = False
        Me.xrlAutorizo.StylePriority.UseFont = False
        Me.xrlAutorizo.StylePriority.UseTextAlignment = False
        Me.xrlAutorizo.Text = "Revisó"
        Me.xrlAutorizo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel118
        '
        Me.XrLabel118.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel118.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel118.LocationFloat = New DevExpress.Utils.PointFloat(1707.75!, 153.5417!)
        Me.XrLabel118.Multiline = True
        Me.XrLabel118.Name = "XrLabel118"
        Me.XrLabel118.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel118.SizeF = New System.Drawing.SizeF(471.25!, 25.20834!)
        Me.XrLabel118.StylePriority.UseBorders = False
        Me.XrLabel118.StylePriority.UseFont = False
        Me.XrLabel118.StylePriority.UseTextAlignment = False
        Me.XrLabel118.Text = "(firma) Autorizó"
        Me.XrLabel118.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel117
        '
        Me.XrLabel117.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel117.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel117.LocationFloat = New DevExpress.Utils.PointFloat(858.875!, 153.5417!)
        Me.XrLabel117.Multiline = True
        Me.XrLabel117.Name = "XrLabel117"
        Me.XrLabel117.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel117.SizeF = New System.Drawing.SizeF(471.25!, 25.20834!)
        Me.XrLabel117.StylePriority.UseBorders = False
        Me.XrLabel117.StylePriority.UseFont = False
        Me.XrLabel117.StylePriority.UseTextAlignment = False
        Me.XrLabel117.Text = "(firma) Revisó"
        Me.XrLabel117.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrlReviso
        '
        Me.xrlReviso.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrlReviso.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlReviso.LocationFloat = New DevExpress.Utils.PointFloat(858.875!, 128.3333!)
        Me.xrlReviso.Multiline = True
        Me.xrlReviso.Name = "xrlReviso"
        Me.xrlReviso.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlReviso.SizeF = New System.Drawing.SizeF(471.25!, 25.20834!)
        Me.xrlReviso.StylePriority.UseBorders = False
        Me.xrlReviso.StylePriority.UseFont = False
        Me.xrlReviso.StylePriority.UseTextAlignment = False
        Me.xrlReviso.Text = "Revisó"
        Me.xrlReviso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel115
        '
        Me.XrLabel115.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.XrLabel115.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel115.LocationFloat = New DevExpress.Utils.PointFloat(10.00001!, 128.3333!)
        Me.XrLabel115.Multiline = True
        Me.XrLabel115.Name = "XrLabel115"
        Me.XrLabel115.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel115.SizeF = New System.Drawing.SizeF(471.25!, 46.04169!)
        Me.XrLabel115.StylePriority.UseBorders = False
        Me.XrLabel115.StylePriority.UseFont = False
        Me.XrLabel115.StylePriority.UseTextAlignment = False
        Me.XrLabel115.Text = "Elaboró" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(Firma)"
        Me.XrLabel115.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'gfDepartamento
        '
        Me.gfDepartamento.HeightF = 48.87502!
        Me.gfDepartamento.Name = "gfDepartamento"
        '
        'ghDepartamento
        '
        Me.ghDepartamento.HeightF = 46.70836!
        Me.ghDepartamento.Name = "ghDepartamento"
        XrGroupSortingSummary1.Enabled = True
        Me.ghDepartamento.SortingSummary = XrGroupSortingSummary1
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(471.5003!, 25.83334!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(271.4998!, 23.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        Me.XrPageInfo2.StylePriority.UseTextAlignment = False
        Me.XrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.XrPageInfo2.TextFormatString = "{0:dddd, d 'de' MMMM 'de' yyyy HH:mm}"
        '
        'XrLabel31
        '
        Me.XrLabel31.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel31.LocationFloat = New DevExpress.Utils.PointFloat(0.00006357829!, 25.83334!)
        Me.XrLabel31.Name = "XrLabel31"
        Me.XrLabel31.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel31.SizeF = New System.Drawing.SizeF(362.5001!, 23.0!)
        Me.XrLabel31.StylePriority.UseFont = False
        Me.XrLabel31.StylePriority.UseTextAlignment = False
        Me.XrLabel31.Text = "ERP/®ScontA - Capital Humano"
        Me.XrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrPageInfo1
        '
        Me.XrPageInfo1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo1.LocationFloat = New DevExpress.Utils.PointFloat(362.5002!, 25.83334!)
        Me.XrPageInfo1.Name = "XrPageInfo1"
        Me.XrPageInfo1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo1.SizeF = New System.Drawing.SizeF(99.91678!, 23.0!)
        Me.XrPageInfo1.StylePriority.UseFont = False
        Me.XrPageInfo1.StylePriority.UseTextAlignment = False
        Me.XrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrInformeDinamicoPlanillas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.PageHeader, Me.PageFooter, Me.ghDepartamento, Me.gfDepartamento, Me.ReportFooter})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(0, 48, 33, 0)
        Me.PageHeight = 2000
        Me.PageWidth = 2697
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    'Friend WithEvents DsBancosCentinelaME1 As dsBancosCentinelaME
    'Friend WithEvents VDisponibilidadBancariaTableAdapter As dsBancosCentinelaMETableAdapters.vDisponibilidadBancariaTableAdapter
    'Friend WithEvents FImprimirPlanillaTableAdapter1 As dsBancosCentinelaMETableAdapters.fImprimirPlanillaTableAdapter
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents xrpbLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents xrRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlPeriodo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents xrlAutorizo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel118 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel117 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlReviso As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel115 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents gfDepartamento As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents ghDepartamento As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel31 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo1 As DevExpress.XtraReports.UI.XRPageInfo
End Class
