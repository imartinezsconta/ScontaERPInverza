<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrEstadoDeResultadoCAACC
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
        Me.XrTableCell1 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell3 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.XrTableCell4 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.xrlCC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrAnoAnterior = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrAnoActual = New DevExpress.XtraReports.UI.XRLabel()
        Me.xlPeriodoBG = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPeriodo = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRazonSocial = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.DsCentinelaME1 = New SCONTA.dsCentinelaME()
        Me.VDetalleIngresosTableAdapter = New SCONTA.dsCentinelaMETableAdapters.vDetalleIngresosTableAdapter()
        Me.VEstadoDeResultadoTableAdapter1 = New SCONTA.dsCentinelaMETableAdapters.vEstadoDeResultadoTableAdapter()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrRotEP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRotAP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrEP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrEC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRotRP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrRC = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrAP = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrAC = New DevExpress.XtraReports.UI.XRLabel()
        Me.DsCentinelaME2 = New SCONTA.dsCentinelaME()
        Me.VEstadoDeResultadoCAATableAdapter1 = New SCONTA.dsCentinelaMETableAdapters.vEstadoDeResultadoCAATableAdapter()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo1 = New DevExpress.XtraReports.UI.XRPageInfo()
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsCentinelaME1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsCentinelaME2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 41.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrTable1})
        Me.Detail.HeightF = 25.0!
        Me.Detail.Name = "Detail"
        '
        'XrTable1
        '
        Me.XrTable1.BorderColor = System.Drawing.Color.Silver
        Me.XrTable1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrTable1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 8.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrTable1.ForeColor = System.Drawing.Color.Navy
        Me.XrTable1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrTable1.Name = "XrTable1"
        Me.XrTable1.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.XrTableRow1})
        Me.XrTable1.SizeF = New System.Drawing.SizeF(739.2498!, 25.0!)
        Me.XrTable1.StylePriority.UseBorderColor = False
        Me.XrTable1.StylePriority.UseBorders = False
        Me.XrTable1.StylePriority.UseFont = False
        Me.XrTable1.StylePriority.UseForeColor = False
        Me.XrTable1.StylePriority.UseTextAlignment = False
        Me.XrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrTableRow1
        '
        Me.XrTableRow1.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.XrTableCell1, Me.XrTableCell3, Me.XrTableCell4})
        Me.XrTableRow1.Name = "XrTableRow1"
        Me.XrTableRow1.Weight = 1.0R
        '
        'XrTableCell1
        '
        Me.XrTableCell1.BackColor = System.Drawing.Color.Transparent
        Me.XrTableCell1.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion Cuenta]"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Nivel] = 1 Or [Rotulo] <> '',true ,iif([Nivel] = 2, true, false) )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Nivel] = 1 Or [Rotulo] <> '',9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel] = 1,'Gainsboro' ,'Transparent' )")})
        Me.XrTableCell1.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell1.Multiline = True
        Me.XrTableCell1.Name = "XrTableCell1"
        Me.XrTableCell1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100.0!)
        Me.XrTableCell1.StylePriority.UseBackColor = False
        Me.XrTableCell1.StylePriority.UseForeColor = False
        Me.XrTableCell1.StylePriority.UsePadding = False
        Me.XrTableCell1.Weight = 5.8464648668766053R
        '
        'XrTableCell3
        '
        Me.XrTableCell3.BackColor = System.Drawing.Color.Transparent
        Me.XrTableCell3.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel] = 1,'Gainsboro' ,'Transparent' )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Nivel] = 1 Or [Rotulo] <> '',9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Nivel] = 1 Or [Rotulo] <> '',true ,iif([Nivel] = 2, true, false) )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Acumulado Actual] = 0,'' ,[Acumulado Actual])")})
        Me.XrTableCell3.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell3.Multiline = True
        Me.XrTableCell3.Name = "XrTableCell3"
        Me.XrTableCell3.Padding = New DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100.0!)
        Me.XrTableCell3.StylePriority.UseBackColor = False
        Me.XrTableCell3.StylePriority.UseForeColor = False
        Me.XrTableCell3.StylePriority.UsePadding = False
        Me.XrTableCell3.StylePriority.UseTextAlignment = False
        Me.XrTableCell3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrTableCell3.TextFormatString = "{0:n2}"
        Me.XrTableCell3.Weight = 1.8833824234400454R
        '
        'XrTableCell4
        '
        Me.XrTableCell4.BackColor = System.Drawing.Color.Transparent
        Me.XrTableCell4.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "BackColor", "Iif([Rotulo] <> '' Or [Nivel] = 1,'Gainsboro' ,'Transparent' )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Size", "iif([Nivel] = 1 Or [Rotulo] <> '',9,iif([Nivel] = 2,9,8))"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "Iif([Nivel] = 1 Or [Rotulo] <> '',true ,iif([Nivel] = 2, true, false) )"), New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Acumulado Anterior] = 0,'' ,[Acumulado Anterior])")})
        Me.XrTableCell4.ForeColor = System.Drawing.Color.Black
        Me.XrTableCell4.Multiline = True
        Me.XrTableCell4.Name = "XrTableCell4"
        Me.XrTableCell4.Padding = New DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100.0!)
        Me.XrTableCell4.StylePriority.UseBackColor = False
        Me.XrTableCell4.StylePriority.UseForeColor = False
        Me.XrTableCell4.StylePriority.UsePadding = False
        Me.XrTableCell4.StylePriority.UseTextAlignment = False
        Me.XrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrTableCell4.TextFormatString = "{0:n2}"
        Me.XrTableCell4.Weight = 1.793472532065937R
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrlCC, Me.xrAnoAnterior, Me.xrAnoActual, Me.xlPeriodoBG, Me.xrPeriodo, Me.XrLabel11, Me.xrRazonSocial, Me.XrLabel2})
        Me.PageHeader.HeightF = 126.2918!
        Me.PageHeader.Name = "PageHeader"
        '
        'xrlCC
        '
        Me.xrlCC.Font = New DevExpress.Drawing.DXFont("Arial", 10.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrlCC.ForeColor = System.Drawing.Color.Black
        Me.xrlCC.LocationFloat = New DevExpress.Utils.PointFloat(36.20831!, 60.00009!)
        Me.xrlCC.Name = "xrlCC"
        Me.xrlCC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrlCC.SizeF = New System.Drawing.SizeF(672.0834!, 23.00002!)
        Me.xrlCC.StylePriority.UseFont = False
        Me.xrlCC.StylePriority.UseForeColor = False
        Me.xrlCC.StylePriority.UseTextAlignment = False
        Me.xrlCC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrAnoAnterior
        '
        Me.xrAnoAnterior.BackColor = System.Drawing.Color.Gainsboro
        Me.xrAnoAnterior.BorderColor = System.Drawing.Color.Silver
        Me.xrAnoAnterior.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrAnoAnterior.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrAnoAnterior.ForeColor = System.Drawing.Color.Black
        Me.xrAnoAnterior.LocationFloat = New DevExpress.Utils.PointFloat(600.0311!, 105.9999!)
        Me.xrAnoAnterior.Name = "xrAnoAnterior"
        Me.xrAnoAnterior.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 10, 0, 0, 100.0!)
        Me.xrAnoAnterior.SizeF = New System.Drawing.SizeF(139.2186!, 20.29169!)
        Me.xrAnoAnterior.StylePriority.UseBackColor = False
        Me.xrAnoAnterior.StylePriority.UseBorderColor = False
        Me.xrAnoAnterior.StylePriority.UseBorders = False
        Me.xrAnoAnterior.StylePriority.UseFont = False
        Me.xrAnoAnterior.StylePriority.UseForeColor = False
        Me.xrAnoAnterior.StylePriority.UsePadding = False
        Me.xrAnoAnterior.StylePriority.UseTextAlignment = False
        Me.xrAnoAnterior.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrAnoActual
        '
        Me.xrAnoActual.BackColor = System.Drawing.Color.Gainsboro
        Me.xrAnoActual.BorderColor = System.Drawing.Color.Silver
        Me.xrAnoActual.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrAnoActual.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrAnoActual.ForeColor = System.Drawing.Color.Black
        Me.xrAnoActual.LocationFloat = New DevExpress.Utils.PointFloat(453.8331!, 106.0001!)
        Me.xrAnoActual.Name = "xrAnoActual"
        Me.xrAnoActual.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 10, 0, 0, 100.0!)
        Me.xrAnoActual.SizeF = New System.Drawing.SizeF(146.198!, 20.29169!)
        Me.xrAnoActual.StylePriority.UseBackColor = False
        Me.xrAnoActual.StylePriority.UseBorderColor = False
        Me.xrAnoActual.StylePriority.UseBorders = False
        Me.xrAnoActual.StylePriority.UseFont = False
        Me.xrAnoActual.StylePriority.UseForeColor = False
        Me.xrAnoActual.StylePriority.UsePadding = False
        Me.xrAnoActual.StylePriority.UseTextAlignment = False
        Me.xrAnoActual.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xlPeriodoBG
        '
        Me.xlPeriodoBG.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 11.25!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xlPeriodoBG.ForeColor = System.Drawing.Color.Navy
        Me.xlPeriodoBG.LocationFloat = New DevExpress.Utils.PointFloat(36.20831!, 83.00011!)
        Me.xlPeriodoBG.Name = "xlPeriodoBG"
        Me.xlPeriodoBG.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xlPeriodoBG.SizeF = New System.Drawing.SizeF(672.0834!, 23.00002!)
        Me.xlPeriodoBG.StylePriority.UseFont = False
        Me.xlPeriodoBG.StylePriority.UseForeColor = False
        Me.xlPeriodoBG.StylePriority.UseTextAlignment = False
        Me.xlPeriodoBG.Text = "(Cifras expresadas en Córdobas)"
        Me.xlPeriodoBG.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrPeriodo
        '
        Me.xrPeriodo.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 11.25!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrPeriodo.ForeColor = System.Drawing.Color.Navy
        Me.xrPeriodo.LocationFloat = New DevExpress.Utils.PointFloat(36.20831!, 39.99999!)
        Me.xrPeriodo.Name = "xrPeriodo"
        Me.xrPeriodo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrPeriodo.SizeF = New System.Drawing.SizeF(672.0834!, 20.0!)
        Me.xrPeriodo.StylePriority.UseFont = False
        Me.xrPeriodo.StylePriority.UseForeColor = False
        Me.xrPeriodo.StylePriority.UseTextAlignment = False
        Me.xrPeriodo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel11
        '
        Me.XrLabel11.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 11.25!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel11.ForeColor = System.Drawing.Color.Navy
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(36.20831!, 20.00001!)
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(672.0834!, 20.0!)
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UseForeColor = False
        Me.XrLabel11.StylePriority.UseTextAlignment = False
        Me.XrLabel11.Text = "ESTADO DE RESULTADO INTEGRAL POR CENTRO DE COSTO"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRazonSocial
        '
        Me.xrRazonSocial.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 11.25!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.xrRazonSocial.ForeColor = System.Drawing.Color.Navy
        Me.xrRazonSocial.LocationFloat = New DevExpress.Utils.PointFloat(36.20831!, 0!)
        Me.xrRazonSocial.Name = "xrRazonSocial"
        Me.xrRazonSocial.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRazonSocial.SizeF = New System.Drawing.SizeF(672.0834!, 20.0!)
        Me.xrRazonSocial.StylePriority.UseFont = False
        Me.xrRazonSocial.StylePriority.UseForeColor = False
        Me.xrRazonSocial.StylePriority.UseTextAlignment = False
        Me.xrRazonSocial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel2
        '
        Me.XrLabel2.BackColor = System.Drawing.Color.Gainsboro
        Me.XrLabel2.BorderColor = System.Drawing.Color.Silver
        Me.XrLabel2.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel2.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel2.ForeColor = System.Drawing.Color.White
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(0!, 106.0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(453.8331!, 20.29173!)
        Me.XrLabel2.StylePriority.UseBackColor = False
        Me.XrLabel2.StylePriority.UseBorderColor = False
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseForeColor = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'DsCentinelaME1
        '
        Me.DsCentinelaME1.DataSetName = "dsCentinelaME"
        Me.DsCentinelaME1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VDetalleIngresosTableAdapter
        '
        Me.VDetalleIngresosTableAdapter.ClearBeforeFill = True
        '
        'VEstadoDeResultadoTableAdapter1
        '
        Me.VEstadoDeResultadoTableAdapter1.ClearBeforeFill = True
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPageInfo2, Me.XrLabel1, Me.XrPageInfo1, Me.xrRotEP, Me.xrRotAP, Me.xrEP, Me.xrEC, Me.xrRotRP, Me.xrRP, Me.xrRC, Me.xrAP, Me.xrAC})
        Me.ReportFooter.HeightF = 149.4995!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrRotEP
        '
        Me.xrRotEP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotEP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotEP.LocationFloat = New DevExpress.Utils.PointFloat(0!, 56.99952!)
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
        'xrRotAP
        '
        Me.xrRotAP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotAP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotAP.LocationFloat = New DevExpress.Utils.PointFloat(515.4477!, 56.99952!)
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
        'xrEP
        '
        Me.xrEP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrEP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrEP.LocationFloat = New DevExpress.Utils.PointFloat(0!, 76.87454!)
        Me.xrEP.Multiline = True
        Me.xrEP.Name = "xrEP"
        Me.xrEP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrEP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrEP.StylePriority.UseBorders = False
        Me.xrEP.StylePriority.UseFont = False
        Me.xrEP.StylePriority.UseTextAlignment = False
        Me.xrEP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrEC
        '
        Me.xrEC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrEC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrEC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 96.74963!)
        Me.xrEC.Multiline = True
        Me.xrEC.Name = "xrEC"
        Me.xrEC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrEC.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrEC.StylePriority.UseBorders = False
        Me.xrEC.StylePriority.UseFont = False
        Me.xrEC.StylePriority.UseTextAlignment = False
        Me.xrEC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRotRP
        '
        Me.xrRotRP.Borders = DevExpress.XtraPrinting.BorderSide.Top
        Me.xrRotRP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRotRP.LocationFloat = New DevExpress.Utils.PointFloat(262.0831!, 56.99952!)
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
        'xrRP
        '
        Me.xrRP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrRP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRP.LocationFloat = New DevExpress.Utils.PointFloat(262.0834!, 76.87454!)
        Me.xrRP.Multiline = True
        Me.xrRP.Name = "xrRP"
        Me.xrRP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRP.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRP.StylePriority.UseBorders = False
        Me.xrRP.StylePriority.UseFont = False
        Me.xrRP.StylePriority.UseTextAlignment = False
        Me.xrRP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrRC
        '
        Me.xrRC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrRC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrRC.LocationFloat = New DevExpress.Utils.PointFloat(262.0834!, 96.74963!)
        Me.xrRC.Multiline = True
        Me.xrRC.Name = "xrRC"
        Me.xrRC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrRC.SizeF = New System.Drawing.SizeF(223.8!, 19.87505!)
        Me.xrRC.StylePriority.UseBorders = False
        Me.xrRC.StylePriority.UseFont = False
        Me.xrRC.StylePriority.UseTextAlignment = False
        Me.xrRC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrAP
        '
        Me.xrAP.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrAP.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrAP.LocationFloat = New DevExpress.Utils.PointFloat(515.4477!, 76.87454!)
        Me.xrAP.Multiline = True
        Me.xrAP.Name = "xrAP"
        Me.xrAP.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrAP.SizeF = New System.Drawing.SizeF(223.8021!, 19.87505!)
        Me.xrAP.StylePriority.UseBorders = False
        Me.xrAP.StylePriority.UseFont = False
        Me.xrAP.StylePriority.UseTextAlignment = False
        Me.xrAP.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrAC
        '
        Me.xrAC.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrAC.Font = New DevExpress.Drawing.DXFont("Cambria", 8.25!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.xrAC.LocationFloat = New DevExpress.Utils.PointFloat(515.4477!, 96.74963!)
        Me.xrAC.Multiline = True
        Me.xrAC.Name = "xrAC"
        Me.xrAC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrAC.SizeF = New System.Drawing.SizeF(223.8021!, 19.87505!)
        Me.xrAC.StylePriority.UseBorders = False
        Me.xrAC.StylePriority.UseFont = False
        Me.xrAC.StylePriority.UseTextAlignment = False
        Me.xrAC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'DsCentinelaME2
        '
        Me.DsCentinelaME2.DataSetName = "dsCentinelaME"
        Me.DsCentinelaME2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VEstadoDeResultadoCAATableAdapter1
        '
        Me.VEstadoDeResultadoCAATableAdapter1.ClearBeforeFill = True
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(467.7499!, 126.4995!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(271.4998!, 23.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        Me.XrPageInfo2.StylePriority.UseTextAlignment = False
        Me.XrPageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.XrPageInfo2.TextFormatString = "{0:dddd, d 'de' MMMM 'de' yyyy HH:mm}"
        '
        'XrLabel1
        '
        Me.XrLabel1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 126.4995!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(362.5001!, 23.0!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "ERP/®ScontA - Contabilidad"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrPageInfo1
        '
        Me.XrPageInfo1.Font = New DevExpress.Drawing.DXFont("Franklin Gothic Book", 9.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrPageInfo1.LocationFloat = New DevExpress.Utils.PointFloat(362.5001!, 126.4995!)
        Me.XrPageInfo1.Name = "XrPageInfo1"
        Me.XrPageInfo1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo1.SizeF = New System.Drawing.SizeF(99.91678!, 23.0!)
        Me.XrPageInfo1.StylePriority.UseFont = False
        Me.XrPageInfo1.StylePriority.UseTextAlignment = False
        Me.XrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrEstadoDeResultadoCAACC
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.PageHeader, Me.ReportFooter})
        Me.ComponentStorage.AddRange(New System.ComponentModel.IComponent() {Me.DsCentinelaME1, Me.DsCentinelaME2})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(51, 59, 41, 100)
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "18.2"
        CType(Me.XrTable1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsCentinelaME1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsCentinelaME2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents xlPeriodoBG As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPeriodo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRazonSocial As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrTable1 As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents XrTableRow1 As DevExpress.XtraReports.UI.XRTableRow
    Friend WithEvents XrTableCell1 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell3 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents XrTableCell4 As DevExpress.XtraReports.UI.XRTableCell
    Friend WithEvents xrAnoAnterior As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAnoActual As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents DsCentinelaME1 As dsCentinelaME
    Friend WithEvents VDetalleIngresosTableAdapter As dsCentinelaMETableAdapters.vDetalleIngresosTableAdapter
    Friend WithEvents VEstadoDeResultadoTableAdapter1 As dsCentinelaMETableAdapters.vEstadoDeResultadoTableAdapter
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents DsCentinelaME2 As dsCentinelaME
    Friend WithEvents VEstadoDeResultadoCAATableAdapter1 As dsCentinelaMETableAdapters.vEstadoDeResultadoCAATableAdapter
    Friend WithEvents xrRotEP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRotAP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrEP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrEC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRotRP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrRC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAP As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrAC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrlCC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo1 As DevExpress.XtraReports.UI.XRPageInfo
End Class
