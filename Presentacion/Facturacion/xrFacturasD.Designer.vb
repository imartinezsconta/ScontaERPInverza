<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrFacturasD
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
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.CentinelaDataSet11 = New SCONTA.CentinelaDataSet1()
        Me.CAsientoDetalleTableAdapter = New SCONTA.CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter()
        Me.SpfaImprimirFacturasCTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.spfaImprimirFacturasCTableAdapter()
        Me.xrsrFacturasDetalle = New DevExpress.XtraReports.UI.XRSubreport()
        Me.ghFactura = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.xrckCredito = New DevExpress.XtraReports.UI.XRCheckBox()
        Me.xrckTramiteCk = New DevExpress.XtraReports.UI.XRCheckBox()
        Me.xrckEfectivo = New DevExpress.XtraReports.UI.XRCheckBox()
        Me.xrckContado = New DevExpress.XtraReports.UI.XRCheckBox()
        Me.ghDetalle = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.VfaImprimirFacturasDTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.vfaImprimirFacturasDTableAdapter()
        Me.SpfaImprimirFacturasDTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.spfaImprimirFacturasDTableAdapter()
        CType(Me.CentinelaDataSet11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.HeightF = 0!
        Me.Detail.Name = "Detail"
        '
        'XrLabel4
        '
        Me.XrLabel4.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion]")})
        Me.XrLabel4.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(72.79167!, 405.1249!)
        Me.XrLabel4.Multiline = True
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(401.0417!, 23.0!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "XrLabel4"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel3
        '
        Me.XrLabel3.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion]")})
        Me.XrLabel3.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(84.25001!, 286.5834!)
        Me.XrLabel3.Multiline = True
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(286.4584!, 46.95834!)
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "XrLabel3"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel2
        '
        Me.XrLabel2.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC-Cedula]")})
        Me.XrLabel2.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(72.79167!, 247.2086!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(297.9167!, 23.0!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "XrLabel2"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel1
        '
        Me.XrLabel1.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Razon Social]")})
        Me.XrLabel1.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(72.79167!, 220.2086!)
        Me.XrLabel1.Multiline = True
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(297.9167!, 23.0!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "XrLabel1"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel8, Me.XrLabel7, Me.XrLabel6, Me.XrLabel5})
        Me.ReportFooter.HeightF = 129.4167!
        Me.ReportFooter.KeepTogether = True
        Me.ReportFooter.Name = "ReportFooter"
        '
        'XrLabel8
        '
        Me.XrLabel8.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total Factura USD]")})
        Me.XrLabel8.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(607.5!, 101.4167!)
        Me.XrLabel8.Multiline = True
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(137.5!, 23.0!)
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UsePadding = False
        Me.XrLabel8.StylePriority.UseTextAlignment = False
        Me.XrLabel8.Text = "XrLabel8"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel8.TextFormatString = "{0:n2}"
        '
        'XrLabel7
        '
        Me.XrLabel7.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IVA USD]")})
        Me.XrLabel7.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(607.5!, 74.41668!)
        Me.XrLabel7.Multiline = True
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(137.5!, 23.0!)
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UsePadding = False
        Me.XrLabel7.StylePriority.UseTextAlignment = False
        Me.XrLabel7.Text = "XrLabel7"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel7.TextFormatString = "{0:n2}"
        '
        'XrLabel6
        '
        Me.XrLabel6.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total USD]")})
        Me.XrLabel6.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(607.5!, 48.41666!)
        Me.XrLabel6.Multiline = True
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(137.5!, 23.0!)
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UsePadding = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Text = "XrLabel5"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel6.TextFormatString = "{0:n2}"
        '
        'XrLabel5
        '
        Me.XrLabel5.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total USD]")})
        Me.XrLabel5.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(607.5!, 23.41664!)
        Me.XrLabel5.Multiline = True
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 5, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(137.5!, 23.0!)
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UsePadding = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Text = "XrLabel5"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel5.TextFormatString = "{0:n2}"
        '
        'CentinelaDataSet11
        '
        Me.CentinelaDataSet11.DataSetName = "CentinelaDataSet1"
        Me.CentinelaDataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CAsientoDetalleTableAdapter
        '
        Me.CAsientoDetalleTableAdapter.ClearBeforeFill = True
        '
        'SpfaImprimirFacturasCTableAdapter1
        '
        Me.SpfaImprimirFacturasCTableAdapter1.ClearBeforeFill = True
        '
        'xrsrFacturasDetalle
        '
        Me.xrsrFacturasDetalle.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrsrFacturasDetalle.Name = "xrsrFacturasDetalle"
        Me.xrsrFacturasDetalle.SizeF = New System.Drawing.SizeF(745.0!, 385.4168!)
        '
        'ghFactura
        '
        Me.ghFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrckCredito, Me.xrckTramiteCk, Me.xrckEfectivo, Me.xrckContado, Me.XrLabel4, Me.XrLabel1, Me.XrLabel2, Me.XrLabel3})
        Me.ghFactura.HeightF = 428.1249!
        Me.ghFactura.Level = 1
        Me.ghFactura.Name = "ghFactura"
        '
        'xrckCredito
        '
        Me.xrckCredito.LocationFloat = New DevExpress.Utils.PointFloat(393.7917!, 324.9584!)
        Me.xrckCredito.Name = "xrckCredito"
        Me.xrckCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrckCredito.SizeF = New System.Drawing.SizeF(86.45831!, 23.0!)
        '
        'xrckTramiteCk
        '
        Me.xrckTramiteCk.LocationFloat = New DevExpress.Utils.PointFloat(587.7083!, 297.0001!)
        Me.xrckTramiteCk.Name = "xrckTramiteCk"
        Me.xrckTramiteCk.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrckTramiteCk.SizeF = New System.Drawing.SizeF(86.45831!, 23.0!)
        '
        'xrckEfectivo
        '
        Me.xrckEfectivo.LocationFloat = New DevExpress.Utils.PointFloat(490.25!, 297.0001!)
        Me.xrckEfectivo.Name = "xrckEfectivo"
        Me.xrckEfectivo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrckEfectivo.SizeF = New System.Drawing.SizeF(86.45831!, 23.0!)
        '
        'xrckContado
        '
        Me.xrckContado.LocationFloat = New DevExpress.Utils.PointFloat(393.7917!, 297.0001!)
        Me.xrckContado.Name = "xrckContado"
        Me.xrckContado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrckContado.SizeF = New System.Drawing.SizeF(86.45831!, 23.0!)
        '
        'ghDetalle
        '
        Me.ghDetalle.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrFacturasDetalle})
        Me.ghDetalle.HeightF = 385.4168!
        Me.ghDetalle.Name = "ghDetalle"
        '
        'VfaImprimirFacturasDTableAdapter1
        '
        Me.VfaImprimirFacturasDTableAdapter1.ClearBeforeFill = True
        '
        'SpfaImprimirFacturasDTableAdapter1
        '
        Me.SpfaImprimirFacturasDTableAdapter1.ClearBeforeFill = True
        '
        'xrFacturasD
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.ReportFooter, Me.ghFactura, Me.ghDetalle})
        Me.ComponentStorage.AddRange(New System.ComponentModel.IComponent() {Me.CentinelaDataSet11})
        Me.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.Margins = New DevExpress.Drawing.DXMargins(45, 57, 0, 0)
        Me.Version = "18.2"
        CType(Me.CentinelaDataSet11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents CentinelaDataSet11 As CentinelaDataSet1
    Friend WithEvents CAsientoDetalleTableAdapter As CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter
    Friend WithEvents SpfaImprimirFacturasCTableAdapter1 As CentinelaDataSet1TableAdapters.spfaImprimirFacturasCTableAdapter
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrsrFacturasDetalle As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents ghFactura As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghDetalle As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents xrckCredito As DevExpress.XtraReports.UI.XRCheckBox
    Friend WithEvents xrckTramiteCk As DevExpress.XtraReports.UI.XRCheckBox
    Friend WithEvents xrckEfectivo As DevExpress.XtraReports.UI.XRCheckBox
    Friend WithEvents xrckContado As DevExpress.XtraReports.UI.XRCheckBox
    Friend WithEvents VfaImprimirFacturasDTableAdapter1 As CentinelaDataSet1TableAdapters.vfaImprimirFacturasDTableAdapter
    Friend WithEvents SpfaImprimirFacturasDTableAdapter1 As CentinelaDataSet1TableAdapters.spfaImprimirFacturasDTableAdapter
End Class
