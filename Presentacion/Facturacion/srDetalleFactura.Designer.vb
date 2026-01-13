<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class srDetalleFactura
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
        Me.lblSubTotalconDescuento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblProducto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblPrecioConDescuento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCantidad = New DevExpress.XtraReports.UI.XRLabel()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblSubTotalconDescuento, Me.lblProducto, Me.lblPrecioConDescuento, Me.lblCantidad})
        Me.Detail.HeightF = 15.625!
        Me.Detail.Name = "Detail"
        '
        'lblSubTotalconDescuento
        '
        Me.lblSubTotalconDescuento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total con Descuento]")})
        Me.lblSubTotalconDescuento.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalconDescuento.LocationFloat = New DevExpress.Utils.PointFloat(475.3335!, 0!)
        Me.lblSubTotalconDescuento.Multiline = True
        Me.lblSubTotalconDescuento.Name = "lblSubTotalconDescuento"
        Me.lblSubTotalconDescuento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSubTotalconDescuento.SizeF = New System.Drawing.SizeF(110.4166!, 15.625!)
        Me.lblSubTotalconDescuento.StylePriority.UseFont = False
        Me.lblSubTotalconDescuento.StylePriority.UseTextAlignment = False
        Me.lblSubTotalconDescuento.Text = "[Sub Total con Descuento]"
        Me.lblSubTotalconDescuento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalconDescuento.TextFormatString = "{0:n2}"
        '
        'lblProducto
        '
        Me.lblProducto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Producto]")})
        Me.lblProducto.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblProducto.LocationFloat = New DevExpress.Utils.PointFloat(48.95835!, 0!)
        Me.lblProducto.Multiline = True
        Me.lblProducto.Name = "lblProducto"
        Me.lblProducto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblProducto.SizeF = New System.Drawing.SizeF(315.9586!, 15.625!)
        Me.lblProducto.StylePriority.UseFont = False
        Me.lblProducto.StylePriority.UseTextAlignment = False
        Me.lblProducto.Text = "[Producto]"
        Me.lblProducto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblPrecioConDescuento
        '
        Me.lblPrecioConDescuento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Precio con Descuento]")})
        Me.lblPrecioConDescuento.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblPrecioConDescuento.LocationFloat = New DevExpress.Utils.PointFloat(364.9169!, 0!)
        Me.lblPrecioConDescuento.Multiline = True
        Me.lblPrecioConDescuento.Name = "lblPrecioConDescuento"
        Me.lblPrecioConDescuento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblPrecioConDescuento.SizeF = New System.Drawing.SizeF(110.4166!, 15.625!)
        Me.lblPrecioConDescuento.StylePriority.UseFont = False
        Me.lblPrecioConDescuento.StylePriority.UseTextAlignment = False
        Me.lblPrecioConDescuento.Text = "[Precio con Descuento]"
        Me.lblPrecioConDescuento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblPrecioConDescuento.TextFormatString = "{0:n2}"
        '
        'lblCantidad
        '
        Me.lblCantidad.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cantidad]")})
        Me.lblCantidad.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblCantidad.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblCantidad.Multiline = True
        Me.lblCantidad.Name = "lblCantidad"
        Me.lblCantidad.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCantidad.SizeF = New System.Drawing.SizeF(48.95835!, 15.625!)
        Me.lblCantidad.StylePriority.UseFont = False
        Me.lblCantidad.StylePriority.UseTextAlignment = False
        Me.lblCantidad.Text = "[Cantidad]"
        Me.lblCantidad.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblCantidad.TextFormatString = "{0:n2}"
        '
        'srDetalleFactura
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(0, 6, 0, 0)
        Me.PageHeight = 23
        Me.PageWidth = 564
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents lblSubTotalconDescuento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblProducto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblPrecioConDescuento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCantidad As DevExpress.XtraReports.UI.XRLabel
End Class
