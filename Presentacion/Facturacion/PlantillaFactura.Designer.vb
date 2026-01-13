<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class PlantillaFactura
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
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.DetalleFactura = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblCodigoAlterno = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalconDescuento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblPrecioConDescuento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdEquipoProducto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIndice = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblUnidadMedida = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescuentoValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblPrecioUnitario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblProducto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCantidad = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.EncabezadoFactura = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lblBodega = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTipoPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcaContado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMarcaCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblAutorizacionDGI = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblGerenteGeneral = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTelefonoEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccionEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRucCedulaEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.xpLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lblMoneda = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMunicipio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdMunicipio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDepartamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdDepartamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCelular = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTelefono = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUCCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFechaVencimiento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDiasCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblFecha = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescripcion = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblVendedor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdVendedor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNoFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIdFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblIVA = New DevExpress.XtraReports.UI.XRLabel()
        Me.baseControlStyle = New DevExpress.XtraReports.UI.XRControlStyle()
        Me.LineTotalCalcField = New DevExpress.XtraReports.UI.CalculatedField()
        Me.InvoiceDateParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.QuantityParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.UnitPriceParameter = New DevExpress.XtraReports.Parameters.Parameter()
        Me.PieFactura = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lblSubTotalFacturaDos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalFacturaTres = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorFacturaDolares = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorFacturaCordobas = New DevExpress.XtraReports.UI.XRLabel()
        Me.rotDescuentoValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorLetras = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTotalExcento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescuentoFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSumTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'DetalleFactura
        '
        Me.DetalleFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblCodigoAlterno, Me.lblSubTotalconDescuento, Me.lblPrecioConDescuento, Me.lblIdEquipoProducto, Me.lblTotalFactura, Me.lblIndice, Me.lblUnidadMedida, Me.lblDescuentoValor, Me.lblPrecioUnitario, Me.lblProducto, Me.lblCantidad})
        Me.DetalleFactura.Dpi = 96.0!
        Me.DetalleFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.DetalleFactura.HeightF = 15.0!
        Me.DetalleFactura.KeepTogether = True
        Me.DetalleFactura.Name = "DetalleFactura"
        Me.DetalleFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.DetalleFactura.StyleName = "baseControlStyle"
        Me.DetalleFactura.StylePriority.UseFont = False
        Me.DetalleFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lblCodigoAlterno
        '
        Me.lblCodigoAlterno.Dpi = 96.0!
        Me.lblCodigoAlterno.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Codigo Alterno]")})
        Me.lblCodigoAlterno.LocationFloat = New DevExpress.Utils.PointFloat(609.0!, 0!)
        Me.lblCodigoAlterno.Multiline = True
        Me.lblCodigoAlterno.Name = "lblCodigoAlterno"
        Me.lblCodigoAlterno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCodigoAlterno.SizeF = New System.Drawing.SizeF(91.0!, 15.0!)
        Me.lblCodigoAlterno.StylePriority.UseTextAlignment = False
        Me.lblCodigoAlterno.Text = "[Codigo Alterno]"
        Me.lblCodigoAlterno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblSubTotalconDescuento
        '
        Me.lblSubTotalconDescuento.Dpi = 96.0!
        Me.lblSubTotalconDescuento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total con Descuento]")})
        Me.lblSubTotalconDescuento.LocationFloat = New DevExpress.Utils.PointFloat(553.0!, 0!)
        Me.lblSubTotalconDescuento.Multiline = True
        Me.lblSubTotalconDescuento.Name = "lblSubTotalconDescuento"
        Me.lblSubTotalconDescuento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblSubTotalconDescuento.SizeF = New System.Drawing.SizeF(55.99997!, 15.0!)
        Me.lblSubTotalconDescuento.StylePriority.UseTextAlignment = False
        Me.lblSubTotalconDescuento.Text = "[Sub Total con Descuento]"
        Me.lblSubTotalconDescuento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblPrecioConDescuento
        '
        Me.lblPrecioConDescuento.Dpi = 96.0!
        Me.lblPrecioConDescuento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Precio con Descuento]")})
        Me.lblPrecioConDescuento.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 0!)
        Me.lblPrecioConDescuento.Multiline = True
        Me.lblPrecioConDescuento.Name = "lblPrecioConDescuento"
        Me.lblPrecioConDescuento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblPrecioConDescuento.SizeF = New System.Drawing.SizeF(55.99997!, 15.0!)
        Me.lblPrecioConDescuento.StylePriority.UseTextAlignment = False
        Me.lblPrecioConDescuento.Text = "[Precio con Descuento]"
        Me.lblPrecioConDescuento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblIdEquipoProducto
        '
        Me.lblIdEquipoProducto.Dpi = 96.0!
        Me.lblIdEquipoProducto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdEquipoProducto]")})
        Me.lblIdEquipoProducto.LocationFloat = New DevExpress.Utils.PointFloat(441.0!, 0!)
        Me.lblIdEquipoProducto.Multiline = True
        Me.lblIdEquipoProducto.Name = "lblIdEquipoProducto"
        Me.lblIdEquipoProducto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdEquipoProducto.SizeF = New System.Drawing.SizeF(55.99997!, 15.0!)
        Me.lblIdEquipoProducto.StylePriority.UseTextAlignment = False
        Me.lblIdEquipoProducto.Text = "[IdEquipoProducto]"
        Me.lblIdEquipoProducto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblTotalFactura
        '
        Me.lblTotalFactura.Dpi = 96.0!
        Me.lblTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total Factura]")})
        Me.lblTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(371.0!, 0!)
        Me.lblTotalFactura.Multiline = True
        Me.lblTotalFactura.Name = "lblTotalFactura"
        Me.lblTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTotalFactura.SizeF = New System.Drawing.SizeF(70.0!, 15.0!)
        Me.lblTotalFactura.StylePriority.UseTextAlignment = False
        Me.lblTotalFactura.Text = "[Total Factura]"
        Me.lblTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTotalFactura.TextFormatString = "{0:n2}"
        '
        'lblIndice
        '
        Me.lblIndice.Dpi = 96.0!
        Me.lblIndice.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Indice]")})
        Me.lblIndice.LocationFloat = New DevExpress.Utils.PointFloat(310.0!, 0!)
        Me.lblIndice.Multiline = True
        Me.lblIndice.Name = "lblIndice"
        Me.lblIndice.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIndice.SizeF = New System.Drawing.SizeF(61.00003!, 15.0!)
        Me.lblIndice.StylePriority.UseTextAlignment = False
        Me.lblIndice.Text = "[Indice]"
        Me.lblIndice.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblUnidadMedida
        '
        Me.lblUnidadMedida.Dpi = 96.0!
        Me.lblUnidadMedida.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Unidad Medida]")})
        Me.lblUnidadMedida.LocationFloat = New DevExpress.Utils.PointFloat(236.0!, 0!)
        Me.lblUnidadMedida.Multiline = True
        Me.lblUnidadMedida.Name = "lblUnidadMedida"
        Me.lblUnidadMedida.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblUnidadMedida.SizeF = New System.Drawing.SizeF(74.0!, 15.0!)
        Me.lblUnidadMedida.StylePriority.UseTextAlignment = False
        Me.lblUnidadMedida.Text = "lblUnidadMedida"
        Me.lblUnidadMedida.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblDescuentoValor
        '
        Me.lblDescuentoValor.Dpi = 96.0!
        Me.lblDescuentoValor.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descuento Valor]")})
        Me.lblDescuentoValor.LocationFloat = New DevExpress.Utils.PointFloat(173.0!, 0!)
        Me.lblDescuentoValor.Multiline = True
        Me.lblDescuentoValor.Name = "lblDescuentoValor"
        Me.lblDescuentoValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDescuentoValor.SizeF = New System.Drawing.SizeF(63.0!, 15.0!)
        Me.lblDescuentoValor.StylePriority.UseTextAlignment = False
        Me.lblDescuentoValor.Text = "[Descuento Valor]"
        Me.lblDescuentoValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblDescuentoValor.TextFormatString = "{0:n2}"
        '
        'lblPrecioUnitario
        '
        Me.lblPrecioUnitario.Dpi = 96.0!
        Me.lblPrecioUnitario.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Precio Unitario]")})
        Me.lblPrecioUnitario.LocationFloat = New DevExpress.Utils.PointFloat(109.0!, 0!)
        Me.lblPrecioUnitario.Multiline = True
        Me.lblPrecioUnitario.Name = "lblPrecioUnitario"
        Me.lblPrecioUnitario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblPrecioUnitario.SizeF = New System.Drawing.SizeF(64.0!, 15.0!)
        Me.lblPrecioUnitario.StylePriority.UseTextAlignment = False
        Me.lblPrecioUnitario.Text = "[Precio Unitario]"
        Me.lblPrecioUnitario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblPrecioUnitario.TextFormatString = "{0:n2}"
        '
        'lblProducto
        '
        Me.lblProducto.AutoWidth = True
        Me.lblProducto.Dpi = 96.0!
        Me.lblProducto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Producto]")})
        Me.lblProducto.LocationFloat = New DevExpress.Utils.PointFloat(44.0!, 0!)
        Me.lblProducto.Multiline = True
        Me.lblProducto.Name = "lblProducto"
        Me.lblProducto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblProducto.SizeF = New System.Drawing.SizeF(65.0!, 15.0!)
        Me.lblProducto.StylePriority.UseTextAlignment = False
        Me.lblProducto.Text = "[Producto]"
        Me.lblProducto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblCantidad
        '
        Me.lblCantidad.Dpi = 96.0!
        Me.lblCantidad.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cantidad]")})
        Me.lblCantidad.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblCantidad.Multiline = True
        Me.lblCantidad.Name = "lblCantidad"
        Me.lblCantidad.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCantidad.SizeF = New System.Drawing.SizeF(44.0!, 15.0!)
        Me.lblCantidad.StylePriority.UseTextAlignment = False
        Me.lblCantidad.Text = "[Cantidad]"
        Me.lblCantidad.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblCantidad.TextFormatString = "{0:n2}"
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 96.0!
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.TopMargin.StylePriority.UseBackColor = False
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 96.0!
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'EncabezadoFactura
        '
        Me.EncabezadoFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblBodega, Me.lblTipoPago, Me.lblMarcaContado, Me.lblMarcaCredito, Me.lblAño, Me.lblMes, Me.lblDia, Me.lblAutorizacionDGI, Me.lblGerenteGeneral, Me.lblTelefonoEmpresa, Me.lblDireccionEmpresa, Me.lblEmpresa, Me.lblRucCedulaEmpresa, Me.lblIdEmpresa, Me.xpLogo, Me.lblMoneda, Me.lblMunicipio, Me.lblIdMunicipio, Me.lblDepartamento, Me.lblIdDepartamento, Me.lblCelular, Me.lblTelefono, Me.lblRUCCedula, Me.lblDireccion, Me.lblCliente, Me.lblIdCliente, Me.lblFechaVencimiento, Me.lblDiasCredito, Me.lblCredito, Me.lblFecha, Me.lblDescripcion, Me.lblVendedor, Me.lblIdVendedor, Me.lblNoFactura, Me.lblIdFactura})
        Me.EncabezadoFactura.Dpi = 96.0!
        Me.EncabezadoFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.EncabezadoFactura.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdFactura", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.EncabezadoFactura.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
        Me.EncabezadoFactura.HeightF = 132.48!
        Me.EncabezadoFactura.Name = "EncabezadoFactura"
        Me.EncabezadoFactura.RepeatEveryPage = True
        Me.EncabezadoFactura.StyleName = "baseControlStyle"
        Me.EncabezadoFactura.StylePriority.UseBackColor = False
        Me.EncabezadoFactura.StylePriority.UseFont = False
        '
        'lblBodega
        '
        Me.lblBodega.Dpi = 96.0!
        Me.lblBodega.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Bodega]")})
        Me.lblBodega.LocationFloat = New DevExpress.Utils.PointFloat(371.0!, 110.4!)
        Me.lblBodega.Multiline = True
        Me.lblBodega.Name = "lblBodega"
        Me.lblBodega.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblBodega.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblBodega.Text = "[Bodega]"
        '
        'lblTipoPago
        '
        Me.lblTipoPago.Dpi = 96.0!
        Me.lblTipoPago.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tipo Pago]")})
        Me.lblTipoPago.LocationFloat = New DevExpress.Utils.PointFloat(371.0!, 88.32001!)
        Me.lblTipoPago.Multiline = True
        Me.lblTipoPago.Name = "lblTipoPago"
        Me.lblTipoPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTipoPago.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTipoPago.Text = "[Tipo Pago]"
        '
        'lblMarcaContado
        '
        Me.lblMarcaContado.Dpi = 96.0!
        Me.lblMarcaContado.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = false, 'X', '')")})
        Me.lblMarcaContado.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaContado.LocationFloat = New DevExpress.Utils.PointFloat(371.0!, 44.16!)
        Me.lblMarcaContado.Multiline = True
        Me.lblMarcaContado.Name = "lblMarcaContado"
        Me.lblMarcaContado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMarcaContado.SizeF = New System.Drawing.SizeF(95.0!, 22.08!)
        Me.lblMarcaContado.StylePriority.UseFont = False
        Me.lblMarcaContado.Text = "Contado"
        '
        'lblMarcaCredito
        '
        Me.lblMarcaCredito.Dpi = 96.0!
        Me.lblMarcaCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([Credito] = true, 'X', '')")})
        Me.lblMarcaCredito.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblMarcaCredito.LocationFloat = New DevExpress.Utils.PointFloat(371.0!, 66.23999!)
        Me.lblMarcaCredito.Multiline = True
        Me.lblMarcaCredito.Name = "lblMarcaCredito"
        Me.lblMarcaCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMarcaCredito.SizeF = New System.Drawing.SizeF(95.0!, 22.08!)
        Me.lblMarcaCredito.StylePriority.UseFont = False
        Me.lblMarcaCredito.Text = "Credito"
        '
        'lblAño
        '
        Me.lblAño.Dpi = 96.0!
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Año]")})
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(288.0!, 88.32001!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(83.00003!, 22.08!)
        Me.lblAño.Text = "[Año]"
        Me.lblAño.TextFormatString = "{0:0000}"
        Me.lblAño.Visible = False
        '
        'lblMes
        '
        Me.lblMes.Dpi = 96.0!
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Mes]")})
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(288.0!, 66.24002!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(83.0!, 22.08!)
        Me.lblMes.Text = "[Mes]"
        Me.lblMes.TextFormatString = "{0:00}"
        Me.lblMes.Visible = False
        '
        'lblDia
        '
        Me.lblDia.Dpi = 96.0!
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dia]")})
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(288.0!, 44.16!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(83.0!, 22.08!)
        Me.lblDia.Text = "[Dia]"
        Me.lblDia.TextFormatString = "{0:00}"
        Me.lblDia.Visible = False
        '
        'lblAutorizacionDGI
        '
        Me.lblAutorizacionDGI.Dpi = 96.0!
        Me.lblAutorizacionDGI.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Autorizacion DGI]")})
        Me.lblAutorizacionDGI.LocationFloat = New DevExpress.Utils.PointFloat(401.0!, 0!)
        Me.lblAutorizacionDGI.Multiline = True
        Me.lblAutorizacionDGI.Name = "lblAutorizacionDGI"
        Me.lblAutorizacionDGI.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblAutorizacionDGI.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblAutorizacionDGI.Text = "lblAutorizacionDGI"
        '
        'lblGerenteGeneral
        '
        Me.lblGerenteGeneral.Dpi = 96.0!
        Me.lblGerenteGeneral.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[gerente_general]")})
        Me.lblGerenteGeneral.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 110.4!)
        Me.lblGerenteGeneral.Multiline = True
        Me.lblGerenteGeneral.Name = "lblGerenteGeneral"
        Me.lblGerenteGeneral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblGerenteGeneral.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblGerenteGeneral.Text = "lblGerenteGeneral"
        '
        'lblTelefonoEmpresa
        '
        Me.lblTelefonoEmpresa.Dpi = 96.0!
        Me.lblTelefonoEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Telefono Empresa]")})
        Me.lblTelefonoEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 88.31999!)
        Me.lblTelefonoEmpresa.Multiline = True
        Me.lblTelefonoEmpresa.Name = "lblTelefonoEmpresa"
        Me.lblTelefonoEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTelefonoEmpresa.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTelefonoEmpresa.Text = "lblTelefonoEmpresa"
        '
        'lblDireccionEmpresa
        '
        Me.lblDireccionEmpresa.Dpi = 96.0!
        Me.lblDireccionEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion Empresa]")})
        Me.lblDireccionEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 66.23999!)
        Me.lblDireccionEmpresa.Multiline = True
        Me.lblDireccionEmpresa.Name = "lblDireccionEmpresa"
        Me.lblDireccionEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDireccionEmpresa.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDireccionEmpresa.Text = "lblDireccionEmpresa"
        '
        'lblEmpresa
        '
        Me.lblEmpresa.Dpi = 96.0!
        Me.lblEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Empresa]")})
        Me.lblEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 44.16!)
        Me.lblEmpresa.Multiline = True
        Me.lblEmpresa.Name = "lblEmpresa"
        Me.lblEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblEmpresa.SizeF = New System.Drawing.SizeF(96.0!, 22.07999!)
        Me.lblEmpresa.Text = "lblEmpresa"
        '
        'lblRucCedulaEmpresa
        '
        Me.lblRucCedulaEmpresa.Dpi = 96.0!
        Me.lblRucCedulaEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ruc-cedula-empresa ]")})
        Me.lblRucCedulaEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 22.08!)
        Me.lblRucCedulaEmpresa.Multiline = True
        Me.lblRucCedulaEmpresa.Name = "lblRucCedulaEmpresa"
        Me.lblRucCedulaEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblRucCedulaEmpresa.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblRucCedulaEmpresa.Text = "lblRucCedulaEmpresa"
        '
        'lblIdEmpresa
        '
        Me.lblIdEmpresa.Dpi = 96.0!
        Me.lblIdEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[id_empresa]")})
        Me.lblIdEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(497.0!, 0!)
        Me.lblIdEmpresa.Multiline = True
        Me.lblIdEmpresa.Name = "lblIdEmpresa"
        Me.lblIdEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdEmpresa.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdEmpresa.Text = "id_empresa"
        '
        'xpLogo
        '
        Me.xpLogo.Dpi = 96.0!
        Me.xpLogo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageSource", "[logo]")})
        Me.xpLogo.LocationFloat = New DevExpress.Utils.PointFloat(593.0!, 0!)
        Me.xpLogo.Name = "xpLogo"
        Me.xpLogo.SizeF = New System.Drawing.SizeF(96.0!, 88.31999!)
        Me.xpLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'lblMoneda
        '
        Me.lblMoneda.Dpi = 96.0!
        Me.lblMoneda.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Moneda]")})
        Me.lblMoneda.LocationFloat = New DevExpress.Utils.PointFloat(288.0!, 22.08!)
        Me.lblMoneda.Multiline = True
        Me.lblMoneda.Name = "lblMoneda"
        Me.lblMoneda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMoneda.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblMoneda.Text = "[Moneda]"
        '
        'lblMunicipio
        '
        Me.lblMunicipio.Dpi = 96.0!
        Me.lblMunicipio.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Municipio]")})
        Me.lblMunicipio.LocationFloat = New DevExpress.Utils.PointFloat(288.0!, 0!)
        Me.lblMunicipio.Multiline = True
        Me.lblMunicipio.Name = "lblMunicipio"
        Me.lblMunicipio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblMunicipio.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblMunicipio.Text = "[Municipio]"
        '
        'lblIdMunicipio
        '
        Me.lblIdMunicipio.Dpi = 96.0!
        Me.lblIdMunicipio.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdMunicipio]")})
        Me.lblIdMunicipio.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 110.4!)
        Me.lblIdMunicipio.Multiline = True
        Me.lblIdMunicipio.Name = "lblIdMunicipio"
        Me.lblIdMunicipio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdMunicipio.SizeF = New System.Drawing.SizeF(96.0!, 22.07999!)
        Me.lblIdMunicipio.Text = "[IdMunicipio]"
        '
        'lblDepartamento
        '
        Me.lblDepartamento.Dpi = 96.0!
        Me.lblDepartamento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Departamento]")})
        Me.lblDepartamento.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 88.31999!)
        Me.lblDepartamento.Multiline = True
        Me.lblDepartamento.Name = "lblDepartamento"
        Me.lblDepartamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDepartamento.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDepartamento.Text = "[Departamento]"
        '
        'lblIdDepartamento
        '
        Me.lblIdDepartamento.Dpi = 96.0!
        Me.lblIdDepartamento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdDepartamento]")})
        Me.lblIdDepartamento.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 66.23999!)
        Me.lblIdDepartamento.Multiline = True
        Me.lblIdDepartamento.Name = "lblIdDepartamento"
        Me.lblIdDepartamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdDepartamento.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdDepartamento.Text = "[IdDepartamento]"
        '
        'lblCelular
        '
        Me.lblCelular.Dpi = 96.0!
        Me.lblCelular.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Celular]")})
        Me.lblCelular.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 44.16!)
        Me.lblCelular.Multiline = True
        Me.lblCelular.Name = "lblCelular"
        Me.lblCelular.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCelular.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblCelular.Text = "[Celular]"
        '
        'lblTelefono
        '
        Me.lblTelefono.Dpi = 96.0!
        Me.lblTelefono.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Telefono]")})
        Me.lblTelefono.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 22.08!)
        Me.lblTelefono.Multiline = True
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTelefono.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTelefono.Text = "[Telefono]"
        '
        'lblRUCCedula
        '
        Me.lblRUCCedula.Dpi = 96.0!
        Me.lblRUCCedula.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[RUC-Cedula]")})
        Me.lblRUCCedula.LocationFloat = New DevExpress.Utils.PointFloat(192.0!, 0!)
        Me.lblRUCCedula.Multiline = True
        Me.lblRUCCedula.Name = "lblRUCCedula"
        Me.lblRUCCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblRUCCedula.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblRUCCedula.Text = "[RUC-Cedula]"
        '
        'lblDireccion
        '
        Me.lblDireccion.Dpi = 96.0!
        Me.lblDireccion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion]")})
        Me.lblDireccion.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 110.4!)
        Me.lblDireccion.Multiline = True
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDireccion.SizeF = New System.Drawing.SizeF(96.0!, 22.07999!)
        Me.lblDireccion.Text = "[Direccion]"
        '
        'lblCliente
        '
        Me.lblCliente.Dpi = 96.0!
        Me.lblCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cliente]")})
        Me.lblCliente.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 88.31999!)
        Me.lblCliente.Multiline = True
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCliente.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblCliente.Text = "[Cliente]"
        '
        'lblIdCliente
        '
        Me.lblIdCliente.Dpi = 96.0!
        Me.lblIdCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdCliente]")})
        Me.lblIdCliente.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 66.23999!)
        Me.lblIdCliente.Multiline = True
        Me.lblIdCliente.Name = "lblIdCliente"
        Me.lblIdCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdCliente.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdCliente.Text = "IdCliente"
        '
        'lblFechaVencimiento
        '
        Me.lblFechaVencimiento.Dpi = 96.0!
        Me.lblFechaVencimiento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha Vencimiento]")})
        Me.lblFechaVencimiento.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 44.16!)
        Me.lblFechaVencimiento.Multiline = True
        Me.lblFechaVencimiento.Name = "lblFechaVencimiento"
        Me.lblFechaVencimiento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblFechaVencimiento.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblFechaVencimiento.Text = "[Fecha Vencimiento]"
        Me.lblFechaVencimiento.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblDiasCredito
        '
        Me.lblDiasCredito.Dpi = 96.0!
        Me.lblDiasCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dias Credito]")})
        Me.lblDiasCredito.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 22.08!)
        Me.lblDiasCredito.Multiline = True
        Me.lblDiasCredito.Name = "lblDiasCredito"
        Me.lblDiasCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDiasCredito.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDiasCredito.Text = "[Dias Credito]"
        '
        'lblCredito
        '
        Me.lblCredito.Dpi = 96.0!
        Me.lblCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Credito]")})
        Me.lblCredito.LocationFloat = New DevExpress.Utils.PointFloat(96.0!, 0!)
        Me.lblCredito.Multiline = True
        Me.lblCredito.Name = "lblCredito"
        Me.lblCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblCredito.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblCredito.Text = "Credito"
        '
        'lblFecha
        '
        Me.lblFecha.Dpi = 96.0!
        Me.lblFecha.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Fecha]")})
        Me.lblFecha.LocationFloat = New DevExpress.Utils.PointFloat(0!, 110.4!)
        Me.lblFecha.Multiline = True
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblFecha.SizeF = New System.Drawing.SizeF(96.0!, 22.07999!)
        Me.lblFecha.Text = "Fecha"
        Me.lblFecha.TextFormatString = "{0:dd/MM/yyyy}"
        '
        'lblDescripcion
        '
        Me.lblDescripcion.Dpi = 96.0!
        Me.lblDescripcion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Descripcion]")})
        Me.lblDescripcion.LocationFloat = New DevExpress.Utils.PointFloat(0!, 88.31999!)
        Me.lblDescripcion.Multiline = True
        Me.lblDescripcion.Name = "lblDescripcion"
        Me.lblDescripcion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDescripcion.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDescripcion.Text = "Descripcion"
        '
        'lblVendedor
        '
        Me.lblVendedor.Dpi = 96.0!
        Me.lblVendedor.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Vendedor]")})
        Me.lblVendedor.LocationFloat = New DevExpress.Utils.PointFloat(0!, 66.23999!)
        Me.lblVendedor.Multiline = True
        Me.lblVendedor.Name = "lblVendedor"
        Me.lblVendedor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblVendedor.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblVendedor.Text = "Vendedor"
        '
        'lblIdVendedor
        '
        Me.lblIdVendedor.Dpi = 96.0!
        Me.lblIdVendedor.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdVendedor]")})
        Me.lblIdVendedor.LocationFloat = New DevExpress.Utils.PointFloat(0!, 44.16!)
        Me.lblIdVendedor.Multiline = True
        Me.lblIdVendedor.Name = "lblIdVendedor"
        Me.lblIdVendedor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdVendedor.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdVendedor.Text = "IdVendedor"
        '
        'lblNoFactura
        '
        Me.lblNoFactura.Dpi = 96.0!
        Me.lblNoFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoFactura]")})
        Me.lblNoFactura.LocationFloat = New DevExpress.Utils.PointFloat(0!, 22.08!)
        Me.lblNoFactura.Multiline = True
        Me.lblNoFactura.Name = "lblNoFactura"
        Me.lblNoFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblNoFactura.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblNoFactura.Text = "NoFactura"
        '
        'lblIdFactura
        '
        Me.lblIdFactura.Dpi = 96.0!
        Me.lblIdFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IdFactura]")})
        Me.lblIdFactura.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lblIdFactura.Multiline = True
        Me.lblIdFactura.Name = "lblIdFactura"
        Me.lblIdFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIdFactura.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIdFactura.Text = "IdFactura"
        '
        'lblIVA
        '
        Me.lblIVA.Dpi = 96.0!
        Me.lblIVA.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[IVA]")})
        Me.lblIVA.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblIVA.LocationFloat = New DevExpress.Utils.PointFloat(235.9999!, 0!)
        Me.lblIVA.Multiline = True
        Me.lblIVA.Name = "lblIVA"
        Me.lblIVA.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblIVA.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblIVA.StylePriority.UseFont = False
        Me.lblIVA.StylePriority.UseTextAlignment = False
        Me.lblIVA.Text = "[IVA]"
        Me.lblIVA.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblIVA.TextFormatString = "{0:n2}"
        '
        'baseControlStyle
        '
        Me.baseControlStyle.Font = New DevExpress.Drawing.DXFont("Segoe UI", 9.75!)
        Me.baseControlStyle.Name = "baseControlStyle"
        Me.baseControlStyle.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        '
        'LineTotalCalcField
        '
        Me.LineTotalCalcField.DisplayName = "LineTotal"
        Me.LineTotalCalcField.Expression = "[Parameters.UnitPriceParameter] * [Parameters.QuantityParameter]"
        Me.LineTotalCalcField.FieldType = DevExpress.XtraReports.UI.FieldType.[Decimal]
        Me.LineTotalCalcField.Name = "LineTotalCalcField"
        '
        'InvoiceDateParameter
        '
        Me.InvoiceDateParameter.Name = "InvoiceDateParameter"
        Me.InvoiceDateParameter.Type = GetType(Date)
        Me.InvoiceDateParameter.ValueInfo = "2020-12-01"
        Me.InvoiceDateParameter.Visible = False
        '
        'QuantityParameter
        '
        Me.QuantityParameter.Name = "QuantityParameter"
        Me.QuantityParameter.Type = GetType(Decimal)
        Me.QuantityParameter.ValueInfo = "1"
        Me.QuantityParameter.Visible = False
        '
        'UnitPriceParameter
        '
        Me.UnitPriceParameter.Name = "UnitPriceParameter"
        Me.UnitPriceParameter.Type = GetType(Decimal)
        Me.UnitPriceParameter.ValueInfo = "5752.94"
        Me.UnitPriceParameter.Visible = False
        '
        'PieFactura
        '
        Me.PieFactura.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblSubTotalFacturaDos, Me.lblSubTotalFacturaTres, Me.lblValorFacturaDolares, Me.lblValorFacturaCordobas, Me.rotDescuentoValor, Me.lblValorLetras, Me.lblTotalExcento, Me.lblIVA, Me.lblDescuentoFactura, Me.lblSubTotalFactura, Me.lblSumTotalFactura})
        Me.PieFactura.Dpi = 96.0!
        Me.PieFactura.HeightF = 98.88!
        Me.PieFactura.KeepTogether = True
        Me.PieFactura.Name = "PieFactura"
        Me.PieFactura.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBandExceptLastEntry
        Me.PieFactura.PrintAtBottom = True
        Me.PieFactura.RepeatEveryPage = True
        '
        'lblSubTotalFacturaDos
        '
        Me.lblSubTotalFacturaDos.Dpi = 96.0!
        Me.lblSubTotalFacturaDos.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total 2]")})
        Me.lblSubTotalFacturaDos.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFacturaDos.LocationFloat = New DevExpress.Utils.PointFloat(140.0!, 22.07999!)
        Me.lblSubTotalFacturaDos.Multiline = True
        Me.lblSubTotalFacturaDos.Name = "lblSubTotalFacturaDos"
        Me.lblSubTotalFacturaDos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblSubTotalFacturaDos.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblSubTotalFacturaDos.StylePriority.UseFont = False
        Me.lblSubTotalFacturaDos.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFacturaDos.Text = "lblSubTotalFacturaDos"
        Me.lblSubTotalFacturaDos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFacturaDos.TextFormatString = "{0:n2}"
        Me.lblSubTotalFacturaDos.Visible = False
        '
        'lblSubTotalFacturaTres
        '
        Me.lblSubTotalFacturaTres.Dpi = 96.0!
        Me.lblSubTotalFacturaTres.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total 3]")})
        Me.lblSubTotalFacturaTres.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFacturaTres.LocationFloat = New DevExpress.Utils.PointFloat(44.0!, 22.07999!)
        Me.lblSubTotalFacturaTres.Multiline = True
        Me.lblSubTotalFacturaTres.Name = "lblSubTotalFacturaTres"
        Me.lblSubTotalFacturaTres.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblSubTotalFacturaTres.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblSubTotalFacturaTres.StylePriority.UseFont = False
        Me.lblSubTotalFacturaTres.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFacturaTres.Text = "lblSubTotalFacturaTres"
        Me.lblSubTotalFacturaTres.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFacturaTres.TextFormatString = "{0:n2}"
        '
        'lblValorFacturaDolares
        '
        Me.lblValorFacturaDolares.Dpi = 96.0!
        Me.lblValorFacturaDolares.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Factura Dolares]")})
        Me.lblValorFacturaDolares.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblValorFacturaDolares.LocationFloat = New DevExpress.Utils.PointFloat(524.0!, 22.07999!)
        Me.lblValorFacturaDolares.Multiline = True
        Me.lblValorFacturaDolares.Name = "lblValorFacturaDolares"
        Me.lblValorFacturaDolares.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblValorFacturaDolares.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblValorFacturaDolares.StylePriority.UseFont = False
        Me.lblValorFacturaDolares.StylePriority.UseTextAlignment = False
        Me.lblValorFacturaDolares.Text = "lblValorFacturaCordobas"
        Me.lblValorFacturaDolares.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorFacturaDolares.TextFormatString = "{0:n2}"
        '
        'lblValorFacturaCordobas
        '
        Me.lblValorFacturaCordobas.Dpi = 96.0!
        Me.lblValorFacturaCordobas.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Factura Cordobas]")})
        Me.lblValorFacturaCordobas.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblValorFacturaCordobas.LocationFloat = New DevExpress.Utils.PointFloat(427.9999!, 22.07999!)
        Me.lblValorFacturaCordobas.Multiline = True
        Me.lblValorFacturaCordobas.Name = "lblValorFacturaCordobas"
        Me.lblValorFacturaCordobas.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblValorFacturaCordobas.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblValorFacturaCordobas.StylePriority.UseFont = False
        Me.lblValorFacturaCordobas.StylePriority.UseTextAlignment = False
        Me.lblValorFacturaCordobas.Text = "lblValorFacturaCordobas"
        Me.lblValorFacturaCordobas.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblValorFacturaCordobas.TextFormatString = "{0:n2}"
        '
        'rotDescuentoValor
        '
        Me.rotDescuentoValor.Dpi = 96.0!
        Me.rotDescuentoValor.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.rotDescuentoValor.LocationFloat = New DevExpress.Utils.PointFloat(331.9999!, 22.07999!)
        Me.rotDescuentoValor.Multiline = True
        Me.rotDescuentoValor.Name = "rotDescuentoValor"
        Me.rotDescuentoValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.rotDescuentoValor.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.rotDescuentoValor.StylePriority.UseFont = False
        Me.rotDescuentoValor.StylePriority.UseTextAlignment = False
        Me.rotDescuentoValor.Text = "Descuento Aplicado:"
        Me.rotDescuentoValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblValorLetras
        '
        Me.lblValorLetras.Dpi = 96.0!
        Me.lblValorLetras.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Letras]")})
        Me.lblValorLetras.LocationFloat = New DevExpress.Utils.PointFloat(620.0!, 0!)
        Me.lblValorLetras.Multiline = True
        Me.lblValorLetras.Name = "lblValorLetras"
        Me.lblValorLetras.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblValorLetras.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblValorLetras.Text = "lblValorLetras"
        '
        'lblTotalExcento
        '
        Me.lblTotalExcento.Dpi = 96.0!
        Me.lblTotalExcento.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Total Excento]")})
        Me.lblTotalExcento.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblTotalExcento.LocationFloat = New DevExpress.Utils.PointFloat(140.0!, 0!)
        Me.lblTotalExcento.Multiline = True
        Me.lblTotalExcento.Name = "lblTotalExcento"
        Me.lblTotalExcento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblTotalExcento.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblTotalExcento.StylePriority.UseFont = False
        Me.lblTotalExcento.StylePriority.UseTextAlignment = False
        Me.lblTotalExcento.Text = "lblTotalExcento"
        Me.lblTotalExcento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTotalExcento.TextFormatString = "{0:n2}"
        '
        'lblDescuentoFactura
        '
        Me.lblDescuentoFactura.Dpi = 96.0!
        Me.lblDescuentoFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Descuento Valor])")})
        Me.lblDescuentoFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblDescuentoFactura.LocationFloat = New DevExpress.Utils.PointFloat(332.0!, 0!)
        Me.lblDescuentoFactura.Multiline = True
        Me.lblDescuentoFactura.Name = "lblDescuentoFactura"
        Me.lblDescuentoFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblDescuentoFactura.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblDescuentoFactura.StylePriority.UseFont = False
        Me.lblDescuentoFactura.StylePriority.UseTextAlignment = False
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lblDescuentoFactura.Summary = XrSummary1
        Me.lblDescuentoFactura.Text = "lblDescuentoFactura"
        Me.lblDescuentoFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblDescuentoFactura.TextFormatString = "{0:n2}"
        '
        'lblSubTotalFactura
        '
        Me.lblSubTotalFactura.Dpi = 96.0!
        Me.lblSubTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total Factura]")})
        Me.lblSubTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(428.0!, 0!)
        Me.lblSubTotalFactura.Multiline = True
        Me.lblSubTotalFactura.Name = "lblSubTotalFactura"
        Me.lblSubTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblSubTotalFactura.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblSubTotalFactura.StylePriority.UseFont = False
        Me.lblSubTotalFactura.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFactura.Text = "lblSubTotalFactura"
        Me.lblSubTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFactura.TextFormatString = "{0:n2}"
        '
        'lblSumTotalFactura
        '
        Me.lblSumTotalFactura.Dpi = 96.0!
        Me.lblSumTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Total Factura]) + [IVA] - Sum([Descuento Valor])")})
        Me.lblSumTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSumTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(524.0!, 0!)
        Me.lblSumTotalFactura.Multiline = True
        Me.lblSumTotalFactura.Name = "lblSumTotalFactura"
        Me.lblSumTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 96.0!)
        Me.lblSumTotalFactura.SizeF = New System.Drawing.SizeF(96.0!, 22.08!)
        Me.lblSumTotalFactura.StylePriority.UseFont = False
        Me.lblSumTotalFactura.StylePriority.UseTextAlignment = False
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lblSumTotalFactura.Summary = XrSummary2
        Me.lblSumTotalFactura.Text = "lblSumTotalFactura"
        Me.lblSumTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSumTotalFactura.TextFormatString = "{0:$0.00}"
        '
        'PlantillaFactura
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.DetalleFactura, Me.TopMargin, Me.BottomMargin, Me.EncabezadoFactura, Me.PieFactura})
        Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.LineTotalCalcField})
        Me.Dpi = 96.0!
        Me.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!)
        Me.Margins = New DevExpress.Drawing.DXMargins(0, 0, 0, 0)
        Me.PageHeight = 511
        Me.PageWidth = 802
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.InvoiceDateParameter, Me.QuantityParameter, Me.UnitPriceParameter})
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.Pixels
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.SnapGridSize = 12.5!
        Me.StyleSheet.AddRange(New DevExpress.XtraReports.UI.XRControlStyle() {Me.baseControlStyle})
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents DetalleFactura As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents baseControlStyle As DevExpress.XtraReports.UI.XRControlStyle
    Friend WithEvents LineTotalCalcField As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents InvoiceDateParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents QuantityParameter As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents UnitPriceParameter As DevExpress.XtraReports.Parameters.Parameter
    'Friend WithEvents CentinelaMB1 As CentinelaMB
    'Friend WithEvents FacturasTableAdapter As CentinelaMBTableAdapters.facturasTableAdapter
    Friend WithEvents EncabezadoFactura As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents PieFactura As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lblDireccion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFechaVencimiento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDiasCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblFecha As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDescripcion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblVendedor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdVendedor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNoFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCantidad As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMoneda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMunicipio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdMunicipio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDepartamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdDepartamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCelular As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTelefono As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUCCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblProducto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIndice As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblUnidadMedida As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDescuentoValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblPrecioUnitario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIVA As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSumTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdEquipoProducto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAutorizacionDGI As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblGerenteGeneral As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTelefonoEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDireccionEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRucCedulaEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblIdEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xpLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lblSubTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDescuentoFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalExcento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalFacturaDos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorLetras As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalconDescuento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblPrecioConDescuento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rotDescuentoValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorFacturaDolares As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorFacturaCordobas As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaContado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMarcaCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalFacturaTres As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCodigoAlterno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblBodega As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTipoPago As DevExpress.XtraReports.UI.XRLabel
End Class
