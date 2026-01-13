<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class srEncabezadoFactura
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
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblMarcaContado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcaCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.ghFactura = New DevExpress.XtraReports.UI.GroupHeaderBand()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblMarcaContado, Me.lblAño, Me.lblMes, Me.lblDia, Me.lblMarcaCredito, Me.lblFecha})
        Me.Detail.HeightF = 111.4583!
        Me.Detail.Name = "Detail"
        '
        'lblMarcaContado
        '
        Me.lblMarcaContado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = false, 'X', '')")})
        Me.lblMarcaContado.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaContado.LocationFloat = New DevExpress.Utils.PointFloat(44.79167!, 5.0!)
        Me.lblMarcaContado.Multiline = True
        Me.lblMarcaContado.Name = "lblMarcaContado"
        Me.lblMarcaContado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMarcaContado.SizeF = New System.Drawing.SizeF(31.25!, 23.0!)
        Me.lblMarcaContado.StylePriority.UseFont = False
        Me.lblMarcaContado.Text = "Contado"
        '
        'lblAño
        '
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "GetYear([Fecha])")})
        Me.lblAño.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(219.0!, 41.0!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(61.45837!, 23.0!)
        Me.lblAño.StylePriority.UseFont = False
        Me.lblAño.TextFormatString = "{0:0000}"
        '
        'lblMes
        '
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "GetMonth([Fecha])")})
        Me.lblMes.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(177.0!, 41.0!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(30.20834!, 23.0!)
        Me.lblMes.StylePriority.UseFont = False
        Me.lblMes.TextFormatString = "{0:00}"
        '
        'lblDia
        '
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "GetDay([Fecha])")})
        Me.lblDia.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(139.0!, 41.0!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(27.08333!, 23.0!)
        Me.lblDia.StylePriority.UseFont = False
        Me.lblDia.TextFormatString = "{0:00}"
        '
        'lblMarcaCredito
        '
        Me.lblMarcaCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = true, 'X', '')")})
        Me.lblMarcaCredito.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaCredito.LocationFloat = New DevExpress.Utils.PointFloat(45.0!, 45.0!)
        Me.lblMarcaCredito.Multiline = True
        Me.lblMarcaCredito.Name = "lblMarcaCredito"
        Me.lblMarcaCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMarcaCredito.SizeF = New System.Drawing.SizeF(31.25!, 23.0!)
        Me.lblMarcaCredito.StylePriority.UseFont = False
        Me.lblMarcaCredito.Text = "Credito"
        '
        'lblFecha
        '
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(31.25!, 23.0!)
        Me.lblFecha.StylePriority.UseFont = False
        Me.lblFecha.Text = "Fecha"
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        Me.lblFecha.Visible = False
        '
        'ghFactura
        '
        Me.ghFactura.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdFactura", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghFactura.HeightF = 0!
        Me.ghFactura.Name = "ghFactura"
        '
        'srEncabezadoFactura
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.ghFactura})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(100, 454, 0, 0)
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaContado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ghFactura As DevExpress.XtraReports.UI.GroupHeaderBand
End Class
