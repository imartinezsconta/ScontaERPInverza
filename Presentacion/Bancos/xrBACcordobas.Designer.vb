<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrBACcordobas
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
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lbCkHaberU = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCkDebeU = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCkHaberC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCkDebeC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNombreCuenta = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCuenta = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.DsCheques1 = New SCONTA.dsCheques()
        Me.VChequesTableAdapter = New SCONTA.dsChequesTableAdapters.vChequesTableAdapter()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.lbIdDocLabel = New DevExpress.XtraReports.UI.XRLabel()
        Me.idDoc = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.lbConcepto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbMontoLetra = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbMonto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbBeneficiario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbFechaDos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCiudad = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNoCk = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTc = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbFechaUno = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        CType(Me.DsCheques1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbCkHaberU, Me.lbCkDebeU, Me.lbCkHaberC, Me.lbCkDebeC, Me.lbNombreCuenta, Me.lbCuenta})
        Me.Detail.HeightF = 23.95838!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbCkHaberU
        '
        Me.lbCkHaberU.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.HaberU$", "{0:n2}")})
        Me.lbCkHaberU.LocationFloat = New DevExpress.Utils.PointFloat(702.7085!, 0.9583791!)
        Me.lbCkHaberU.Name = "lbCkHaberU"
        Me.lbCkHaberU.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCkHaberU.SizeF = New System.Drawing.SizeF(69.29163!, 23.0!)
        Me.lbCkHaberU.StylePriority.UseTextAlignment = False
        Me.lbCkHaberU.Text = "lbCkHaberU"
        Me.lbCkHaberU.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbCkDebeU
        '
        Me.lbCkDebeU.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.DebeU$", "{0:n2}")})
        Me.lbCkDebeU.LocationFloat = New DevExpress.Utils.PointFloat(632.7084!, 0.9583791!)
        Me.lbCkDebeU.Name = "lbCkDebeU"
        Me.lbCkDebeU.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCkDebeU.SizeF = New System.Drawing.SizeF(70.0!, 23.0!)
        Me.lbCkDebeU.StylePriority.UseTextAlignment = False
        Me.lbCkDebeU.Text = "lbCkDebeU"
        Me.lbCkDebeU.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbCkHaberC
        '
        Me.lbCkHaberC.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.HaberC$", "{0:n2}")})
        Me.lbCkHaberC.LocationFloat = New DevExpress.Utils.PointFloat(562.7085!, 0.9583791!)
        Me.lbCkHaberC.Name = "lbCkHaberC"
        Me.lbCkHaberC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCkHaberC.SizeF = New System.Drawing.SizeF(70.0!, 23.0!)
        Me.lbCkHaberC.StylePriority.UseTextAlignment = False
        Me.lbCkHaberC.Text = "lbCkHaberC"
        Me.lbCkHaberC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCkDebeC
        '
        Me.lbCkDebeC.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.DebeC$", "{0:n2}")})
        Me.lbCkDebeC.LocationFloat = New DevExpress.Utils.PointFloat(481.7084!, 0!)
        Me.lbCkDebeC.Name = "lbCkDebeC"
        Me.lbCkDebeC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCkDebeC.SizeF = New System.Drawing.SizeF(81.00006!, 23.0!)
        Me.lbCkDebeC.StylePriority.UseTextAlignment = False
        Me.lbCkDebeC.Text = "lbCkDebeC"
        Me.lbCkDebeC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbNombreCuenta
        '
        Me.lbNombreCuenta.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.NombreCuenta")})
        Me.lbNombreCuenta.LocationFloat = New DevExpress.Utils.PointFloat(128.125!, 0!)
        Me.lbNombreCuenta.Name = "lbNombreCuenta"
        Me.lbNombreCuenta.Padding = New DevExpress.XtraPrinting.PaddingInfo(3, 2, 0, 0, 100.0!)
        Me.lbNombreCuenta.SizeF = New System.Drawing.SizeF(349.2917!, 23.0!)
        Me.lbNombreCuenta.StylePriority.UsePadding = False
        Me.lbNombreCuenta.StylePriority.UseTextAlignment = False
        Me.lbNombreCuenta.Text = "lbNombreCuenta"
        Me.lbNombreCuenta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCuenta
        '
        Me.lbCuenta.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.CuentaContable")})
        Me.lbCuenta.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lbCuenta.Name = "lbCuenta"
        Me.lbCuenta.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCuenta.SizeF = New System.Drawing.SizeF(115.625!, 23.0!)
        Me.lbCuenta.StylePriority.UseTextAlignment = False
        Me.lbCuenta.Text = "lbCuenta"
        Me.lbCuenta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 59.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 59.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'DsCheques1
        '
        Me.DsCheques1.DataSetName = "dsCheques"
        Me.DsCheques1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VChequesTableAdapter
        '
        Me.VChequesTableAdapter.ClearBeforeFill = True
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbIdDocLabel, Me.idDoc})
        Me.ReportHeader.HeightF = 204.1667!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'lbIdDocLabel
        '
        Me.lbIdDocLabel.LocationFloat = New DevExpress.Utils.PointFloat(253.125!, 24.58334!)
        Me.lbIdDocLabel.Name = "lbIdDocLabel"
        Me.lbIdDocLabel.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbIdDocLabel.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lbIdDocLabel.StylePriority.UseTextAlignment = False
        Me.lbIdDocLabel.Text = "Comprobante :"
        Me.lbIdDocLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'idDoc
        '
        Me.idDoc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.IdDocumento")})
        Me.idDoc.LocationFloat = New DevExpress.Utils.PointFloat(353.125!, 24.58334!)
        Me.idDoc.Name = "idDoc"
        Me.idDoc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.idDoc.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.idDoc.StylePriority.UseTextAlignment = False
        Me.idDoc.Text = "idDoc"
        Me.idDoc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbConcepto, Me.lbMontoLetra, Me.lbMonto, Me.lbBeneficiario, Me.lbFechaDos, Me.lbCiudad, Me.lbNoCk, Me.xrBanco, Me.lbTc, Me.lbFechaUno})
        Me.PageHeader.HeightF = 491.6667!
        Me.PageHeader.Name = "PageHeader"
        '
        'lbConcepto
        '
        Me.lbConcepto.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Concepto de")})
        Me.lbConcepto.LocationFloat = New DevExpress.Utils.PointFloat(104.7083!, 323.2499!)
        Me.lbConcepto.Multiline = True
        Me.lbConcepto.Name = "lbConcepto"
        Me.lbConcepto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbConcepto.SizeF = New System.Drawing.SizeF(657.2917!, 24.04169!)
        Me.lbConcepto.SnapLineMargin = New DevExpress.XtraPrinting.PaddingInfo(1, 1, 1, 1, 100.0!)
        Me.lbConcepto.Text = "lbConcepto"
        '
        'lbMontoLetra
        '
        Me.lbMontoLetra.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Monto en Letras")})
        Me.lbMontoLetra.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lbMontoLetra.LocationFloat = New DevExpress.Utils.PointFloat(116.17!, 180.0!)
        Me.lbMontoLetra.Name = "lbMontoLetra"
        Me.lbMontoLetra.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbMontoLetra.SizeF = New System.Drawing.SizeF(561.5834!, 23.0!)
        Me.lbMontoLetra.StylePriority.UseFont = False
        Me.lbMontoLetra.Text = "lbMontoLetra"
        '
        'lbMonto
        '
        Me.lbMonto.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.MontoC$", "{0:n2}")})
        Me.lbMonto.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lbMonto.LocationFloat = New DevExpress.Utils.PointFloat(669.0417!, 141.25!)
        Me.lbMonto.Name = "lbMonto"
        Me.lbMonto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbMonto.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lbMonto.StylePriority.UseFont = False
        Me.lbMonto.Text = "lbMonto"
        '
        'lbBeneficiario
        '
        Me.lbBeneficiario.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Beneficiario")})
        Me.lbBeneficiario.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lbBeneficiario.LocationFloat = New DevExpress.Utils.PointFloat(154.71!, 140.0!)
        Me.lbBeneficiario.Name = "lbBeneficiario"
        Me.lbBeneficiario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbBeneficiario.SizeF = New System.Drawing.SizeF(465.625!, 23.0!)
        Me.lbBeneficiario.StylePriority.UseFont = False
        Me.lbBeneficiario.Text = "lbBeneficiario"
        '
        'lbFechaDos
        '
        Me.lbFechaDos.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Fecha", "{0:dd         MM           yyyy}")})
        Me.lbFechaDos.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lbFechaDos.LocationFloat = New DevExpress.Utils.PointFloat(611.0416!, 94.74999!)
        Me.lbFechaDos.Name = "lbFechaDos"
        Me.lbFechaDos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbFechaDos.SizeF = New System.Drawing.SizeF(148.0417!, 23.0!)
        Me.lbFechaDos.StylePriority.UseFont = False
        Me.lbFechaDos.Text = "lbFechaDos"
        '
        'lbCiudad
        '
        Me.lbCiudad.Font = New DevExpress.Drawing.DXFont("Cambria", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lbCiudad.LocationFloat = New DevExpress.Utils.PointFloat(493.2499!, 94.74999!)
        Me.lbCiudad.Name = "lbCiudad"
        Me.lbCiudad.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCiudad.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lbCiudad.StylePriority.UseFont = False
        Me.lbCiudad.Text = "Managua, Nic"
        '
        'lbNoCk
        '
        Me.lbNoCk.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.No de Documento")})
        Me.lbNoCk.LocationFloat = New DevExpress.Utils.PointFloat(651.5834!, 0!)
        Me.lbNoCk.Name = "lbNoCk"
        Me.lbNoCk.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNoCk.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lbNoCk.StylePriority.UseTextAlignment = False
        Me.lbNoCk.Text = "lbNoCk"
        Me.lbNoCk.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrBanco
        '
        Me.xrBanco.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Banco")})
        Me.xrBanco.LocationFloat = New DevExpress.Utils.PointFloat(406.25!, 0!)
        Me.xrBanco.Name = "xrBanco"
        Me.xrBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrBanco.SizeF = New System.Drawing.SizeF(198.9583!, 23.0!)
        Me.xrBanco.StylePriority.UseTextAlignment = False
        Me.xrBanco.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbTc
        '
        Me.lbTc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.TC")})
        Me.lbTc.LocationFloat = New DevExpress.Utils.PointFloat(253.125!, 0!)
        Me.lbTc.Name = "lbTc"
        Me.lbTc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbTc.SizeF = New System.Drawing.SizeF(100.0!, 23.0!)
        Me.lbTc.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:n4}"
        Me.lbTc.Summary = XrSummary1
        Me.lbTc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbFechaUno
        '
        Me.lbFechaUno.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vCheques.Fecha", "{0:dd/MM/yyyy}")})
        Me.lbFechaUno.LocationFloat = New DevExpress.Utils.PointFloat(61.45833!, 0!)
        Me.lbFechaUno.Name = "lbFechaUno"
        Me.lbFechaUno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbFechaUno.SizeF = New System.Drawing.SizeF(107.2916!, 23.0!)
        Me.lbFechaUno.StylePriority.UseTextAlignment = False
        Me.lbFechaUno.Text = "lbFechaUno"
        Me.lbFechaUno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'PageFooter
        '
        Me.PageFooter.Name = "PageFooter"
        '
        'xrBACcordobas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.ReportHeader, Me.PageHeader, Me.PageFooter})
        Me.DataAdapter = Me.VChequesTableAdapter
        Me.Margins = New DevExpress.Drawing.DXMargins(39, 39, 59, 59)
        Me.Version = "18.2"
        CType(Me.DsCheques1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents DsCheques1 As SCONTA.dsCheques
    Friend WithEvents VChequesTableAdapter As SCONTA.dsChequesTableAdapters.vChequesTableAdapter
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents lbIdDocLabel As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents idDoc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents lbFechaDos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCiudad As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNoCk As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbFechaUno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCkHaberU As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCkDebeU As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCkHaberC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCkDebeC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNombreCuenta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCuenta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbMontoLetra As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbMonto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbBeneficiario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents lbConcepto As DevExpress.XtraReports.UI.XRLabel
End Class
