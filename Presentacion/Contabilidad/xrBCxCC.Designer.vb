<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrBCxCC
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
        Me.XrTable1 = New DevExpress.XtraReports.UI.XRTable()
        Me.XrTableRow1 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.XrTableCell1 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell2 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.dSaldoInicial = New DevExpress.XtraReports.UI.XRTableCell()
        Me.dDebe = New DevExpress.XtraReports.UI.XRTableCell()
        Me.dHaber = New DevExpress.XtraReports.UI.XRTableCell()
        Me.dSaldoFinal = New DevExpress.XtraReports.UI.XRTableCell()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlPeriodoBC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlPeriodoBG = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrpbLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.ghCC = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLabel9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.gfCC = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrTable2 = New DevExpress.XtraReports.UI.XRTable()
        Me.XrTableRow2 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.XrTableCell3 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell4 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.gSaldoInicial = New DevExpress.XtraReports.UI.XRTableCell()
        Me.gDebe = New DevExpress.XtraReports.UI.XRTableCell()
        Me.gHaber = New DevExpress.XtraReports.UI.XRTableCell()
        Me.gSaldoFinal = New DevExpress.XtraReports.UI.XRTableCell()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.XrTable3 = New DevExpress.XtraReports.UI.XRTable()
        Me.XrTableRow3 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.XrTableCell5 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell7 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.rSaldoInicial = New DevExpress.XtraReports.UI.XRTableCell()
        Me.rDebe = New DevExpress.XtraReports.UI.XRTableCell()
        Me.rHaber = New DevExpress.XtraReports.UI.XRTableCell()
        Me.rSaldoFinal = New DevExpress.XtraReports.UI.XRTableCell()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo1 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XrTable2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XrTable3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrTable1})
        Me.Detail.HeightF = 25.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrTable1
        '
        Me.XrTable1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!)
        Me.XrTable1.LocationFloat = New DevExpress.Utils.PointFloat(1.000015!, 0!)
        Me.XrTable1.Name = "XrTable1"
        Me.XrTable1.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.XrTableRow1})
        Me.XrTable1.SizeF = New System.Drawing.SizeF(762.0001!, 25.0!)
        Me.XrTable1.StylePriority.UseFont = False
        Me.XrTable1.StylePriority.UseTextAlignment = False
        Me.XrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrTableRow1
        '
        Me.XrTableRow1.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.XrTableCell1, Me.XrTableCell2, Me.dSaldoInicial, Me.dDebe, Me.dHaber, Me.dSaldoFinal})
        Me.XrTableRow1.Name = "XrTableRow1"
        Me.XrTableRow1.Weight = 1.0R
        '
        'XrTableCell1
        '
        Me.XrTableCell1.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cuenta Formal]")})
        Me.XrTableCell1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.XrTableCell1.Multiline = True
        Me.XrTableCell1.Name = "XrTableCell1"
        Me.XrTableCell1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrTableCell1.StylePriority.UseFont = False
        Me.XrTableCell1.StylePriority.UsePadding = False
        Me.XrTableCell1.Weight = 1.0R
        '
        'XrTableCell2
        '
        Me.XrTableCell2.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Nombre Cuenta]")})
        Me.XrTableCell2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.XrTableCell2.Multiline = True
        Me.XrTableCell2.Name = "XrTableCell2"
        Me.XrTableCell2.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrTableCell2.StylePriority.UseFont = False
        Me.XrTableCell2.StylePriority.UsePadding = False
        Me.XrTableCell2.Weight = 2.707085806910591R
        '
        'dSaldoInicial
        '
        Me.dSaldoInicial.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.dSaldoInicial.Multiline = True
        Me.dSaldoInicial.Name = "dSaldoInicial"
        Me.dSaldoInicial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.dSaldoInicial.StylePriority.UseFont = False
        Me.dSaldoInicial.StylePriority.UsePadding = False
        Me.dSaldoInicial.StylePriority.UseTextAlignment = False
        Me.dSaldoInicial.Text = "dSaldoInicial"
        Me.dSaldoInicial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.dSaldoInicial.Weight = 0.98958404583454862R
        '
        'dDebe
        '
        Me.dDebe.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.dDebe.Multiline = True
        Me.dDebe.Name = "dDebe"
        Me.dDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.dDebe.StylePriority.UseFont = False
        Me.dDebe.StylePriority.UsePadding = False
        Me.dDebe.StylePriority.UseTextAlignment = False
        Me.dDebe.Text = "dDebe"
        Me.dDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.dDebe.Weight = 0.91543060647307639R
        '
        'dHaber
        '
        Me.dHaber.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.dHaber.Multiline = True
        Me.dHaber.Name = "dHaber"
        Me.dHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.dHaber.StylePriority.UseFont = False
        Me.dHaber.StylePriority.UsePadding = False
        Me.dHaber.StylePriority.UseTextAlignment = False
        Me.dHaber.Text = "dHaber"
        Me.dHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.dHaber.Weight = 0.9687329114302099R
        '
        'dSaldoFinal
        '
        Me.dSaldoFinal.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 7.0!)
        Me.dSaldoFinal.Multiline = True
        Me.dSaldoFinal.Name = "dSaldoFinal"
        Me.dSaldoFinal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.dSaldoFinal.StylePriority.UseFont = False
        Me.dSaldoFinal.StylePriority.UsePadding = False
        Me.dSaldoFinal.StylePriority.UseTextAlignment = False
        Me.dSaldoFinal.Text = "dSaldoFinal"
        Me.dSaldoFinal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.dSaldoFinal.Weight = 1.0391669292305035R
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 30.20833!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 28.125!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel3, Me.xrRazonSocial, Me.xlPeriodoBC, Me.xlPeriodoBG, Me.XrLabel1, Me.XrLabel2, Me.XrLabel6, Me.XrLabel5, Me.XrLabel4, Me.xrpbLogo})
        Me.PageHeader.HeightF = 110.8333!
        Me.PageHeader.Name = "PageHeader"
        '
        'XrLabel3
        '
        Me.XrLabel3.BackColor = System.Drawing.Color.Empty
        Me.XrLabel3.BorderColor = System.Drawing.Color.White
        Me.XrLabel3.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel3.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel3.ForeColor = System.Drawing.Color.Black
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(659.0834!, 87.83334!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(103.9167!, 23.0!)
        Me.XrLabel3.StylePriority.UseBackColor = False
        Me.XrLabel3.StylePriority.UseBorderColor = False
        Me.XrLabel3.StylePriority.UseBorders = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseForeColor = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "Saldo Final"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrRazonSocial
        '
        Me.xrRazonSocial.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRazonSocial.ForeColor = System.Drawing.Color.Black
        Me.xrRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(143.645!, 1.499939!)
        Me.xrRazonSocial.Name = "xrRazonSocial"
        Me.xrRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRazonSocial.Scripts.OnBeforePrint = "xrRazonSocial_BeforePrint"
        Me.xrRazonSocial.SizeF = New System.Drawing.SizeF(462.71!, 20.0!)
        Me.xrRazonSocial.StylePriority.UseFont = False
        Me.xrRazonSocial.StylePriority.UseForeColor = False
        Me.xrRazonSocial.StylePriority.UseTextAlignment = False
        Me.xrRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xlPeriodoBC
        '
        Me.xlPeriodoBC.Font = New DevExpress.Drawing.DXFont("Arial", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xlPeriodoBC.LocationFloat = New DevExpress.Utils.PointFloat(85.75983!, 21.49995!)
        Me.xlPeriodoBC.Name = "xlPeriodoBC"
        Me.xlPeriodoBC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodoBC.SizeF = New System.Drawing.SizeF(591.4803!, 22.99999!)
        Me.xlPeriodoBC.StylePriority.UseFont = False
        Me.xlPeriodoBC.StylePriority.UseTextAlignment = False
        Me.xlPeriodoBC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xlPeriodoBG
        '
        Me.xlPeriodoBG.Font = New DevExpress.Drawing.DXFont("Arial", 8.25!)
        Me.xlPeriodoBG.ForeColor = System.Drawing.Color.Black
        Me.xlPeriodoBG.LocationFloat = New DevExpress.Utils.PointFloat(143.645!, 44.49994!)
        Me.xlPeriodoBG.Name = "xlPeriodoBG"
        Me.xlPeriodoBG.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodoBG.SizeF = New System.Drawing.SizeF(462.71!, 23.00002!)
        Me.xlPeriodoBG.StylePriority.UseFont = False
        Me.xlPeriodoBG.StylePriority.UseForeColor = False
        Me.xlPeriodoBG.StylePriority.UseTextAlignment = False
        Me.xlPeriodoBG.Text = "(Cifras expresadas en Córdobas)"
        Me.xlPeriodoBG.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.Empty
        Me.XrLabel1.BorderColor = System.Drawing.Color.White
        Me.XrLabel1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel1.ForeColor = System.Drawing.Color.Black
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(1.000015!, 87.83334!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(104.7917!, 23.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseBorderColor = False
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseForeColor = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Cuenta"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel2
        '
        Me.XrLabel2.BackColor = System.Drawing.Color.Empty
        Me.XrLabel2.BorderColor = System.Drawing.Color.White
        Me.XrLabel2.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel2.ForeColor = System.Drawing.Color.Black
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(105.7917!, 87.83334!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(265.9169!, 23.0!)
        Me.XrLabel2.StylePriority.UseBackColor = False
        Me.XrLabel2.StylePriority.UseBorderColor = False
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseForeColor = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Descripción"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel6
        '
        Me.XrLabel6.BackColor = System.Drawing.Color.Empty
        Me.XrLabel6.BorderColor = System.Drawing.Color.White
        Me.XrLabel6.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel6.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel6.ForeColor = System.Drawing.Color.Black
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(371.7086!, 87.83334!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(98.9584!, 23.0!)
        Me.XrLabel6.StylePriority.UseBackColor = False
        Me.XrLabel6.StylePriority.UseBorderColor = False
        Me.XrLabel6.StylePriority.UseBorders = False
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UseForeColor = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Text = "Saldo Inicial"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel5
        '
        Me.XrLabel5.BackColor = System.Drawing.Color.Empty
        Me.XrLabel5.BorderColor = System.Drawing.Color.White
        Me.XrLabel5.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel5.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel5.ForeColor = System.Drawing.Color.Black
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(470.667!, 87.83334!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(91.54312!, 23.0!)
        Me.XrLabel5.StylePriority.UseBackColor = False
        Me.XrLabel5.StylePriority.UseBorderColor = False
        Me.XrLabel5.StylePriority.UseBorders = False
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UseForeColor = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Text = "Debe"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel4
        '
        Me.XrLabel4.BackColor = System.Drawing.Color.Empty
        Me.XrLabel4.BorderColor = System.Drawing.Color.White
        Me.XrLabel4.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel4.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel4.ForeColor = System.Drawing.Color.Black
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(562.2101!, 87.83334!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(96.87329!, 23.0!)
        Me.XrLabel4.StylePriority.UseBackColor = False
        Me.XrLabel4.StylePriority.UseBorderColor = False
        Me.XrLabel4.StylePriority.UseBorders = False
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UseForeColor = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "Haber"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrpbLogo
        '
        Me.xrpbLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrpbLogo.Name = "xrpbLogo"
        Me.xrpbLogo.SizeF = New System.Drawing.SizeF(105.7917!, 82.99998!)
        Me.xrpbLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'ghCC
        '
        Me.ghCC.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel9, Me.XrLabel8})
        Me.ghCC.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdCC", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghCC.HeightF = 42.29164!
        Me.ghCC.Name = "ghCC"
        Me.ghCC.RepeatEveryPage = True
        '
        'XrLabel9
        '
        Me.XrLabel9.BackColor = System.Drawing.Color.LightGray
        Me.XrLabel9.BorderColor = System.Drawing.Color.Gray
        Me.XrLabel9.Borders = CType((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel9.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion]")})
        Me.XrLabel9.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel9.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 9.999974!)
        Me.XrLabel9.Multiline = True
        Me.XrLabel9.Name = "XrLabel9"
        Me.XrLabel9.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrLabel9.SizeF = New System.Drawing.SizeF(663.0001!, 23.0!)
        Me.XrLabel9.StylePriority.UseBackColor = False
        Me.XrLabel9.StylePriority.UseBorderColor = False
        Me.XrLabel9.StylePriority.UseBorders = False
        Me.XrLabel9.StylePriority.UseFont = False
        Me.XrLabel9.StylePriority.UsePadding = False
        Me.XrLabel9.StylePriority.UseTextAlignment = False
        Me.XrLabel9.Text = "Centro de Costo:"
        Me.XrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel8
        '
        Me.XrLabel8.BackColor = System.Drawing.Color.LightGray
        Me.XrLabel8.BorderColor = System.Drawing.Color.Gray
        Me.XrLabel8.Borders = CType((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel8.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(0!, 10.00001!)
        Me.XrLabel8.Multiline = True
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.XrLabel8.StylePriority.UseBackColor = False
        Me.XrLabel8.StylePriority.UseBorderColor = False
        Me.XrLabel8.StylePriority.UseBorders = False
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UsePadding = False
        Me.XrLabel8.StylePriority.UseTextAlignment = False
        Me.XrLabel8.Text = "Centro de Costo:"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'gfCC
        '
        Me.gfCC.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrTable2})
        Me.gfCC.HeightF = 37.50006!
        Me.gfCC.KeepTogether = True
        Me.gfCC.Name = "gfCC"
        Me.gfCC.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
        '
        'XrTable2
        '
        Me.XrTable2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!)
        Me.XrTable2.LocationFloat = New DevExpress.Utils.PointFloat(0.9998779!, 0!)
        Me.XrTable2.Name = "XrTable2"
        Me.XrTable2.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.XrTableRow2})
        Me.XrTable2.SizeF = New System.Drawing.SizeF(762.0001!, 25.0!)
        Me.XrTable2.StylePriority.UseFont = False
        Me.XrTable2.StylePriority.UseTextAlignment = False
        Me.XrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrTableRow2
        '
        Me.XrTableRow2.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.XrTableCell3, Me.XrTableCell4, Me.gSaldoInicial, Me.gDebe, Me.gHaber, Me.gSaldoFinal})
        Me.XrTableRow2.Name = "XrTableRow2"
        Me.XrTableRow2.Weight = 1.0R
        '
        'XrTableCell3
        '
        Me.XrTableCell3.Multiline = True
        Me.XrTableCell3.Name = "XrTableCell3"
        Me.XrTableCell3.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrTableCell3.StylePriority.UsePadding = False
        Me.XrTableCell3.Weight = 1.0R
        '
        'XrTableCell4
        '
        Me.XrTableCell4.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrTableCell4.Multiline = True
        Me.XrTableCell4.Name = "XrTableCell4"
        Me.XrTableCell4.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 100.0!)
        Me.XrTableCell4.StylePriority.UseFont = False
        Me.XrTableCell4.StylePriority.UsePadding = False
        Me.XrTableCell4.StylePriority.UseTextAlignment = False
        Me.XrTableCell4.Text = "Totales por Centro de Costo:"
        Me.XrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrTableCell4.Weight = 2.707085806910591R
        '
        'gSaldoInicial
        '
        Me.gSaldoInicial.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.gSaldoInicial.Multiline = True
        Me.gSaldoInicial.Name = "gSaldoInicial"
        Me.gSaldoInicial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.gSaldoInicial.StylePriority.UseFont = False
        Me.gSaldoInicial.StylePriority.UsePadding = False
        Me.gSaldoInicial.StylePriority.UseTextAlignment = False
        Me.gSaldoInicial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.gSaldoInicial.Weight = 0.98958404583454862R
        '
        'gDebe
        '
        Me.gDebe.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.gDebe.Multiline = True
        Me.gDebe.Name = "gDebe"
        Me.gDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.gDebe.StylePriority.UseFont = False
        Me.gDebe.StylePriority.UsePadding = False
        Me.gDebe.StylePriority.UseTextAlignment = False
        Me.gDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.gDebe.Weight = 0.91543060647307639R
        '
        'gHaber
        '
        Me.gHaber.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.gHaber.Multiline = True
        Me.gHaber.Name = "gHaber"
        Me.gHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.gHaber.StylePriority.UseFont = False
        Me.gHaber.StylePriority.UsePadding = False
        Me.gHaber.StylePriority.UseTextAlignment = False
        Me.gHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.gHaber.Weight = 0.9687329114302099R
        '
        'gSaldoFinal
        '
        Me.gSaldoFinal.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.gSaldoFinal.Multiline = True
        Me.gSaldoFinal.Name = "gSaldoFinal"
        Me.gSaldoFinal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.gSaldoFinal.StylePriority.UseFont = False
        Me.gSaldoFinal.StylePriority.UsePadding = False
        Me.gSaldoFinal.StylePriority.UseTextAlignment = False
        Me.gSaldoFinal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.gSaldoFinal.Weight = 1.0391669292305035R
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrTable3})
        Me.ReportFooter.HeightF = 37.5!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'XrTable3
        '
        Me.XrTable3.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!)
        Me.XrTable3.LocationFloat = New DevExpress.Utils.PointFloat(0.9998779!, 0!)
        Me.XrTable3.Name = "XrTable3"
        Me.XrTable3.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.XrTableRow3})
        Me.XrTable3.SizeF = New System.Drawing.SizeF(762.0001!, 25.0!)
        Me.XrTable3.StylePriority.UseFont = False
        Me.XrTable3.StylePriority.UseTextAlignment = False
        Me.XrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrTableRow3
        '
        Me.XrTableRow3.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.XrTableCell5, Me.XrTableCell7, Me.rSaldoInicial, Me.rDebe, Me.rHaber, Me.rSaldoFinal})
        Me.XrTableRow3.Name = "XrTableRow3"
        Me.XrTableRow3.Weight = 1.0R
        '
        'XrTableCell5
        '
        Me.XrTableCell5.Multiline = True
        Me.XrTableCell5.Name = "XrTableCell5"
        Me.XrTableCell5.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrTableCell5.StylePriority.UsePadding = False
        Me.XrTableCell5.Weight = 1.0R
        '
        'XrTableCell7
        '
        Me.XrTableCell7.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrTableCell7.Multiline = True
        Me.XrTableCell7.Name = "XrTableCell7"
        Me.XrTableCell7.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 100.0!)
        Me.XrTableCell7.StylePriority.UseFont = False
        Me.XrTableCell7.StylePriority.UsePadding = False
        Me.XrTableCell7.StylePriority.UseTextAlignment = False
        Me.XrTableCell7.Text = "Totales Generales:"
        Me.XrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrTableCell7.Weight = 2.707085806910591R
        '
        'rSaldoInicial
        '
        Me.rSaldoInicial.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rSaldoInicial.Multiline = True
        Me.rSaldoInicial.Name = "rSaldoInicial"
        Me.rSaldoInicial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.rSaldoInicial.StylePriority.UseFont = False
        Me.rSaldoInicial.StylePriority.UsePadding = False
        Me.rSaldoInicial.StylePriority.UseTextAlignment = False
        Me.rSaldoInicial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.rSaldoInicial.Weight = 0.98958404583454862R
        '
        'rDebe
        '
        Me.rDebe.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rDebe.Multiline = True
        Me.rDebe.Name = "rDebe"
        Me.rDebe.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.rDebe.StylePriority.UseFont = False
        Me.rDebe.StylePriority.UsePadding = False
        Me.rDebe.StylePriority.UseTextAlignment = False
        Me.rDebe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.rDebe.Weight = 0.91543060647307639R
        '
        'rHaber
        '
        Me.rHaber.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rHaber.Multiline = True
        Me.rHaber.Name = "rHaber"
        Me.rHaber.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.rHaber.StylePriority.UseFont = False
        Me.rHaber.StylePriority.UsePadding = False
        Me.rHaber.StylePriority.UseTextAlignment = False
        Me.rHaber.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.rHaber.Weight = 0.9687329114302099R
        '
        'rSaldoFinal
        '
        Me.rSaldoFinal.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rSaldoFinal.Multiline = True
        Me.rSaldoFinal.Name = "rSaldoFinal"
        Me.rSaldoFinal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.rSaldoFinal.StylePriority.UseFont = False
        Me.rSaldoFinal.StylePriority.UsePadding = False
        Me.rSaldoFinal.StylePriority.UseTextAlignment = False
        Me.rSaldoFinal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.rSaldoFinal.Weight = 1.0391669292305035R
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel7, Me.XrPageInfo1, Me.XrPageInfo2})
        Me.PageFooter.HeightF = 59.99997!
        Me.PageFooter.Name = "PageFooter"
        '
        'XrLabel7
        '
        Me.XrLabel7.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(0!, 10.75004!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(337.5001!, 23.0!)
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UseTextAlignment = False
        Me.XrLabel7.Text = "ERP/®ScontA - Contabilidad"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrPageInfo1
        '
        Me.XrPageInfo1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo1.LocationFloat = New DevExpress.Utils.PointFloat(358.7085!, 10.75004!)
        Me.XrPageInfo1.Name = "XrPageInfo1"
        Me.XrPageInfo1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo1.SizeF = New System.Drawing.SizeF(99.91678!, 23.0!)
        Me.XrPageInfo1.StylePriority.UseFont = False
        Me.XrPageInfo1.StylePriority.UseTextAlignment = False
        Me.XrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(478.5001!, 10.00001!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(271.4998!, 23.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        Me.XrPageInfo2.StylePriority.UseTextAlignment = False
        Me.XrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.XrPageInfo2.TextFormatString = "{0:dddd, d 'de' MMMM 'de' yyyy HH:mm}"
        '
        'xrBCxCC
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.ghCC, Me.gfCC, Me.ReportFooter, Me.PageFooter})
        Me.Margins = New DevExpress.Drawing.DXMargins(47, 40, 30, 28)
        Me.Version = "18.2"
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XrTable2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XrTable3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents ghCC As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents gfCC As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlPeriodoBC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xlPeriodoBG As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrpbLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo1 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel9 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrTable1 As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents XrTableRow1 As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents XrTableCell1 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell2 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents dSaldoInicial As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents dDebe As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents dHaber As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents dSaldoFinal As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTable2 As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents XrTableRow2 As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents XrTableCell3 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell4 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents gSaldoInicial As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents gDebe As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents gHaber As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents gSaldoFinal As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTable3 As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents XrTableRow3 As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents XrTableCell5 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell7 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents rSaldoInicial As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents rDebe As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents rHaber As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents rSaldoFinal As DevExpress.XtraReports.UI.XRTableCell
End Class
