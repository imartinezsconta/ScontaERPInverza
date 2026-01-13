<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class PlantillaNC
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
        Me.Detalle = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTC = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblProducto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNumeroFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.xpLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lblAño = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccionEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.EncabezadoNC = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lblRucCedulaEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadoNotaCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNotaCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadoTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadoPrecioUnitario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadoCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadoNFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblEncabezadotitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDireccion = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblRUCCedula = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblValorLetras = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSumTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblSubTotalFactura = New DevExpress.XtraReports.UI.XRLabel()
        Me.PieNC = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.lblPieTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblpieSubtotal = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detalle
        '
        Me.Detalle.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblTotalFactura, Me.lblTC, Me.lblProducto, Me.lbNumeroFactura})
        Me.Detalle.HeightF = 17.41664!
        Me.Detalle.KeepTogether = True
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detalle.StylePriority.UseFont = False
        Me.Detalle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lblTotalFactura
        '
        Me.lblTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Sub Total Factura]")})
        Me.lblTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(693.2086!, 0!)
        Me.lblTotalFactura.Multiline = True
        Me.lblTotalFactura.Name = "lblTotalFactura"
        Me.lblTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTotalFactura.SizeF = New System.Drawing.SizeF(85.79138!, 15.625!)
        Me.lblTotalFactura.StylePriority.UseTextAlignment = False
        Me.lblTotalFactura.Text = "[Total Factura]"
        Me.lblTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTotalFactura.TextFormatString = "{0:n2}"
        '
        'lblTC
        '
        Me.lblTC.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Tasa Cambio]")})
        Me.lblTC.LocationFloat = New DevExpress.Utils.PointFloat(596.3336!, 0!)
        Me.lblTC.Multiline = True
        Me.lblTC.Name = "lblTC"
        Me.lblTC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblTC.SizeF = New System.Drawing.SizeF(96.87494!, 15.625!)
        Me.lblTC.StylePriority.UseTextAlignment = False
        Me.lblTC.Text = "[Precio Unitario]"
        Me.lblTC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblTC.TextFormatString = "{0:n4}"
        '
        'lblProducto
        '
        Me.lblProducto.AutoWidth = True
        Me.lblProducto.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cliente]")})
        Me.lblProducto.LocationFloat = New DevExpress.Utils.PointFloat(120.4167!, 0!)
        Me.lblProducto.Multiline = True
        Me.lblProducto.Name = "lblProducto"
        Me.lblProducto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblProducto.SizeF = New System.Drawing.SizeF(475.9169!, 15.625!)
        Me.lblProducto.StylePriority.UseTextAlignment = False
        Me.lblProducto.Text = "[Producto]"
        Me.lblProducto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbNumeroFactura
        '
        Me.lbNumeroFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NoFactura]")})
        Me.lbNumeroFactura.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 0!)
        Me.lbNumeroFactura.Multiline = True
        Me.lbNumeroFactura.Name = "lbNumeroFactura"
        Me.lbNumeroFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumeroFactura.SizeF = New System.Drawing.SizeF(81.87502!, 15.625!)
        Me.lbNumeroFactura.StylePriority.UseTextAlignment = False
        Me.lbNumeroFactura.Text = "[Cantidad]"
        Me.lbNumeroFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbNumeroFactura.TextFormatString = "{0:n2}"
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 9.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 13.58337!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xpLogo
        '
        Me.xpLogo.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageSource", "[logo]")})
        Me.xpLogo.LocationFloat = New DevExpress.Utils.PointFloat(28.12504!, 30.37508!)
        Me.xpLogo.Name = "xpLogo"
        Me.xpLogo.SizeF = New System.Drawing.SizeF(100.0!, 103.4583!)
        Me.xpLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'lblAño
        '
        Me.lblAño.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Año]")})
        Me.lblAño.LocationFloat = New DevExpress.Utils.PointFloat(733.1667!, 107.125!)
        Me.lblAño.Multiline = True
        Me.lblAño.Name = "lblAño"
        Me.lblAño.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblAño.SizeF = New System.Drawing.SizeF(45.83319!, 23.0!)
        Me.lblAño.Text = "[Año]"
        Me.lblAño.TextFormatString = "{0:0000}"
        Me.lblAño.Visible = False
        '
        'lblMes
        '
        Me.lblMes.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Mes]")})
        Me.lblMes.LocationFloat = New DevExpress.Utils.PointFloat(710.2501!, 107.125!)
        Me.lblMes.Multiline = True
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMes.SizeF = New System.Drawing.SizeF(22.91666!, 23.0!)
        Me.lblMes.Text = "[Mes]"
        Me.lblMes.TextFormatString = "{0:00}"
        Me.lblMes.Visible = False
        '
        'lblDia
        '
        Me.lblDia.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Dia]")})
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(684.2082!, 107.125!)
        Me.lblDia.Multiline = True
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDia.SizeF = New System.Drawing.SizeF(26.04193!, 23.0!)
        Me.lblDia.Text = "[Dia]"
        Me.lblDia.TextFormatString = "{0:00}"
        Me.lblDia.Visible = False
        '
        'lblEmpresa
        '
        Me.lblEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Empresa]")})
        Me.lblEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(128.125!, 30.37508!)
        Me.lblEmpresa.Multiline = True
        Me.lblEmpresa.Name = "lblEmpresa"
        Me.lblEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEmpresa.SizeF = New System.Drawing.SizeF(542.3336!, 22.99999!)
        Me.lblEmpresa.StylePriority.UseTextAlignment = False
        Me.lblEmpresa.Text = "lblEmpresa"
        Me.lblEmpresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblDireccionEmpresa
        '
        Me.lblDireccionEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion Empresa]")})
        Me.lblDireccionEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(128.125!, 53.37502!)
        Me.lblDireccionEmpresa.Multiline = True
        Me.lblDireccionEmpresa.Name = "lblDireccionEmpresa"
        Me.lblDireccionEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDireccionEmpresa.SizeF = New System.Drawing.SizeF(542.3336!, 53.74998!)
        Me.lblDireccionEmpresa.StylePriority.UseTextAlignment = False
        Me.lblDireccionEmpresa.Text = "lblDireccionEmpresa"
        Me.lblDireccionEmpresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'EncabezadoNC
        '
        Me.EncabezadoNC.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblRucCedulaEmpresa, Me.lblEncabezadoNotaCredito, Me.lblNotaCredito, Me.lblEncabezadoTotal, Me.lblEncabezadoPrecioUnitario, Me.lblEncabezadoCliente, Me.lblEncabezadoNFactura, Me.lblEncabezadotitulo, Me.XrLabel3, Me.lblDireccion, Me.XrLabel2, Me.lblRUCCedula, Me.XrLabel1, Me.lblCliente, Me.lblDia, Me.lblMes, Me.lblAño, Me.lblEmpresa, Me.lblDireccionEmpresa, Me.xpLogo})
        Me.EncabezadoNC.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
        Me.EncabezadoNC.HeightF = 285.7917!
        Me.EncabezadoNC.Name = "EncabezadoNC"
        Me.EncabezadoNC.RepeatEveryPage = True
        '
        'lblRucCedulaEmpresa
        '
        Me.lblRucCedulaEmpresa.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ruc-cedula-empresa]")})
        Me.lblRucCedulaEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(128.125!, 107.125!)
        Me.lblRucCedulaEmpresa.Multiline = True
        Me.lblRucCedulaEmpresa.Name = "lblRucCedulaEmpresa"
        Me.lblRucCedulaEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRucCedulaEmpresa.SizeF = New System.Drawing.SizeF(542.3336!, 23.0!)
        Me.lblRucCedulaEmpresa.StylePriority.UseTextAlignment = False
        Me.lblRucCedulaEmpresa.Text = "lblEmpresa"
        Me.lblRucCedulaEmpresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblEncabezadoNotaCredito
        '
        Me.lblEncabezadoNotaCredito.LocationFloat = New DevExpress.Utils.PointFloat(680.4159!, 30.37502!)
        Me.lblEncabezadoNotaCredito.Multiline = True
        Me.lblEncabezadoNotaCredito.Name = "lblEncabezadoNotaCredito"
        Me.lblEncabezadoNotaCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadoNotaCredito.SizeF = New System.Drawing.SizeF(98.58411!, 22.99999!)
        Me.lblEncabezadoNotaCredito.Text = "Nota de Credito"
        '
        'lblNotaCredito
        '
        Me.lblNotaCredito.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Referencia]")})
        Me.lblNotaCredito.LocationFloat = New DevExpress.Utils.PointFloat(680.4159!, 53.37502!)
        Me.lblNotaCredito.Multiline = True
        Me.lblNotaCredito.Name = "lblNotaCredito"
        Me.lblNotaCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNotaCredito.SizeF = New System.Drawing.SizeF(98.58405!, 22.99999!)
        Me.lblNotaCredito.StylePriority.UseTextAlignment = False
        Me.lblNotaCredito.Text = "lblEmpresa"
        Me.lblNotaCredito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblEncabezadoTotal
        '
        Me.lblEncabezadoTotal.LocationFloat = New DevExpress.Utils.PointFloat(693.2086!, 262.7917!)
        Me.lblEncabezadoTotal.Multiline = True
        Me.lblEncabezadoTotal.Name = "lblEncabezadoTotal"
        Me.lblEncabezadoTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadoTotal.SizeF = New System.Drawing.SizeF(85.79138!, 23.0!)
        Me.lblEncabezadoTotal.StylePriority.UseTextAlignment = False
        Me.lblEncabezadoTotal.Text = "Total"
        Me.lblEncabezadoTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblEncabezadoPrecioUnitario
        '
        Me.lblEncabezadoPrecioUnitario.LocationFloat = New DevExpress.Utils.PointFloat(596.3336!, 261.7916!)
        Me.lblEncabezadoPrecioUnitario.Multiline = True
        Me.lblEncabezadoPrecioUnitario.Name = "lblEncabezadoPrecioUnitario"
        Me.lblEncabezadoPrecioUnitario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadoPrecioUnitario.SizeF = New System.Drawing.SizeF(96.87497!, 23.0!)
        Me.lblEncabezadoPrecioUnitario.StylePriority.UseTextAlignment = False
        Me.lblEncabezadoPrecioUnitario.Text = "Tasa Cambio"
        Me.lblEncabezadoPrecioUnitario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lblEncabezadoCliente
        '
        Me.lblEncabezadoCliente.LocationFloat = New DevExpress.Utils.PointFloat(110.0!, 261.7916!)
        Me.lblEncabezadoCliente.Multiline = True
        Me.lblEncabezadoCliente.Name = "lblEncabezadoCliente"
        Me.lblEncabezadoCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadoCliente.SizeF = New System.Drawing.SizeF(486.3336!, 23.0!)
        Me.lblEncabezadoCliente.StylePriority.UseTextAlignment = False
        Me.lblEncabezadoCliente.Text = "Cliente"
        Me.lblEncabezadoCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblEncabezadoNFactura
        '
        Me.lblEncabezadoNFactura.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 261.7916!)
        Me.lblEncabezadoNFactura.Multiline = True
        Me.lblEncabezadoNFactura.Name = "lblEncabezadoNFactura"
        Me.lblEncabezadoNFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadoNFactura.SizeF = New System.Drawing.SizeF(81.875!, 23.0!)
        Me.lblEncabezadoNFactura.StylePriority.UseTextAlignment = False
        Me.lblEncabezadoNFactura.Text = "N° Factura"
        Me.lblEncabezadoNFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lblEncabezadotitulo
        '
        Me.lblEncabezadotitulo.Font = New DevExpress.Drawing.DXFont("Times New Roman", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lblEncabezadotitulo.LocationFloat = New DevExpress.Utils.PointFloat(28.12504!, 225.2499!)
        Me.lblEncabezadotitulo.Multiline = True
        Me.lblEncabezadotitulo.Name = "lblEncabezadotitulo"
        Me.lblEncabezadotitulo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblEncabezadotitulo.SizeF = New System.Drawing.SizeF(750.8749!, 23.0!)
        Me.lblEncabezadotitulo.StylePriority.UseFont = False
        Me.lblEncabezadotitulo.Text = "EN ESTA FECHA HEMOS ACREDITADO A SU APRECIABLE CUENTA LA CANTIDAD DE :"
        '
        'XrLabel3
        '
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 202.25!)
        Me.XrLabel3.Multiline = True
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(71.87501!, 22.99998!)
        Me.XrLabel3.Text = "Direccion"
        '
        'lblDireccion
        '
        Me.lblDireccion.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Direccion Empresa]")})
        Me.lblDireccion.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 202.25!)
        Me.lblDireccion.Multiline = True
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblDireccion.SizeF = New System.Drawing.SizeF(678.9999!, 22.99997!)
        Me.lblDireccion.Text = "[Direccion]"
        '
        'XrLabel2
        '
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 179.2499!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(71.87501!, 23.0!)
        Me.XrLabel2.Text = "RUC"
        '
        'lblRUCCedula
        '
        Me.lblRUCCedula.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ruc-cedula-empresa]")})
        Me.lblRUCCedula.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 179.2499!)
        Me.lblRUCCedula.Multiline = True
        Me.lblRUCCedula.Name = "lblRUCCedula"
        Me.lblRUCCedula.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblRUCCedula.SizeF = New System.Drawing.SizeF(350.0!, 23.0!)
        Me.lblRUCCedula.Text = "[RUC-Cedula]"
        '
        'XrLabel1
        '
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 156.25!)
        Me.XrLabel1.Multiline = True
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(71.87501!, 22.99999!)
        Me.XrLabel1.Text = "Cliente"
        '
        'lblCliente
        '
        Me.lblCliente.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Cliente]")})
        Me.lblCliente.LocationFloat = New DevExpress.Utils.PointFloat(100.0!, 156.25!)
        Me.lblCliente.Multiline = True
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblCliente.SizeF = New System.Drawing.SizeF(350.0!, 23.0!)
        Me.lblCliente.Text = "[Cliente]"
        '
        'lblValorLetras
        '
        Me.lblValorLetras.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Valor Letras]")})
        Me.lblValorLetras.LocationFloat = New DevExpress.Utils.PointFloat(28.125!, 10.00001!)
        Me.lblValorLetras.Multiline = True
        Me.lblValorLetras.Name = "lblValorLetras"
        Me.lblValorLetras.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblValorLetras.SizeF = New System.Drawing.SizeF(568.2086!, 46.0!)
        Me.lblValorLetras.Text = "lblValorLetras"
        '
        'lblSumTotalFactura
        '
        Me.lblSumTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Sub Total Factura])")})
        Me.lblSumTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSumTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(693.2086!, 33.00002!)
        Me.lblSumTotalFactura.Multiline = True
        Me.lblSumTotalFactura.Name = "lblSumTotalFactura"
        Me.lblSumTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSumTotalFactura.SizeF = New System.Drawing.SizeF(85.79132!, 23.0!)
        Me.lblSumTotalFactura.StylePriority.UseFont = False
        Me.lblSumTotalFactura.StylePriority.UseTextAlignment = False
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lblSumTotalFactura.Summary = XrSummary1
        Me.lblSumTotalFactura.Text = "lblSumTotalFactura"
        Me.lblSumTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSumTotalFactura.TextFormatString = "{0:n2}"
        '
        'lblSubTotalFactura
        '
        Me.lblSubTotalFactura.ExpressionBindings.AddRange(New DevExpress.XtraReports.UI.ExpressionBinding() {New DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Sub Total Factura])")})
        Me.lblSubTotalFactura.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.lblSubTotalFactura.LocationFloat = New DevExpress.Utils.PointFloat(693.2086!, 10.00001!)
        Me.lblSubTotalFactura.Multiline = True
        Me.lblSubTotalFactura.Name = "lblSubTotalFactura"
        Me.lblSubTotalFactura.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSubTotalFactura.SizeF = New System.Drawing.SizeF(85.79132!, 23.0!)
        Me.lblSubTotalFactura.StylePriority.UseFont = False
        Me.lblSubTotalFactura.StylePriority.UseTextAlignment = False
        Me.lblSubTotalFactura.Text = "lblSubTotalFactura"
        Me.lblSubTotalFactura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lblSubTotalFactura.TextFormatString = "{0:n2}"
        '
        'PieNC
        '
        Me.PieNC.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblPieTotal, Me.lblpieSubtotal, Me.lblSumTotalFactura, Me.lblSubTotalFactura, Me.lblValorLetras})
        Me.PieNC.HeightF = 62.04173!
        Me.PieNC.Name = "PieNC"
        '
        'lblPieTotal
        '
        Me.lblPieTotal.Font = New DevExpress.Drawing.DXFont("Times New Roman", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lblPieTotal.LocationFloat = New DevExpress.Utils.PointFloat(621.3336!, 33.00002!)
        Me.lblPieTotal.Multiline = True
        Me.lblPieTotal.Name = "lblPieTotal"
        Me.lblPieTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblPieTotal.SizeF = New System.Drawing.SizeF(71.87501!, 22.99999!)
        Me.lblPieTotal.StylePriority.UseFont = False
        Me.lblPieTotal.StylePriority.UseTextAlignment = False
        Me.lblPieTotal.Text = "Total"
        Me.lblPieTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblpieSubtotal
        '
        Me.lblpieSubtotal.Font = New DevExpress.Drawing.DXFont("Times New Roman", 9.75!, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.lblpieSubtotal.LocationFloat = New DevExpress.Utils.PointFloat(621.3336!, 10.00004!)
        Me.lblpieSubtotal.Multiline = True
        Me.lblpieSubtotal.Name = "lblpieSubtotal"
        Me.lblpieSubtotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblpieSubtotal.SizeF = New System.Drawing.SizeF(71.87501!, 22.99999!)
        Me.lblpieSubtotal.StylePriority.UseFont = False
        Me.lblpieSubtotal.StylePriority.UseTextAlignment = False
        Me.lblpieSubtotal.Text = "Subtotal"
        Me.lblpieSubtotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'PlantillaNC
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detalle, Me.TopMargin, Me.BottomMargin, Me.EncabezadoNC, Me.PieNC})
        Me.Margins = New DevExpress.Drawing.DXMargins(42, 19, 9, 14)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detalle As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents xpLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lblAño As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDireccionEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents EncabezadoNC As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRUCCedula As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblDireccion As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadotitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNumeroFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblProducto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSubTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSumTotalFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblValorLetras As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadoNFactura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadoCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadoPrecioUnitario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadoTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PieNC As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents lblpieSubtotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblPieTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNotaCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblEncabezadoNotaCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblRucCedulaEmpresa As DevExpress.XtraReports.UI.XRLabel
End Class
