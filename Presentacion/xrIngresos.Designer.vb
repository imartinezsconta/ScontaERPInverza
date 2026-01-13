<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrIngresos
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
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ghEmpleado = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghPlanilla = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghNomina = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.CAsientoDetalleTableAdapter = New SCONTA.CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter()
        Me.SpImprimirCCTableAdapter = New SCONTA.CentinelaDataSetTableAdapters.spImprimirCCTableAdapter()
        Me.SpImprimirCCTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.spImprimirCCTableAdapter()
        Me.VChequesTableAdapter = New SCONTA.dsChequesTableAdapters.vChequesTableAdapter()
        Me.DsCentinelaME1 = New SCONTA.dsCentinelaME()
        Me.VDetalleIngresosTableAdapter = New SCONTA.dsCentinelaMETableAdapters.vDetalleIngresosTableAdapter()
        Me.VDetalleDeduccionesTableAdapter1 = New SCONTA.dsCentinelaMETableAdapters.vDetalleDeduccionesTableAdapter()
        CType(Me.DsCentinelaME1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel4, Me.XrLabel3, Me.XrLabel2, Me.XrLabel1})
        Me.Detail.HeightF = 23.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrLabel4
        '
        Me.XrLabel4.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel4.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vDetalleIngresos.Total")})
        Me.XrLabel4.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Bold)
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(242.7083!, 0!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(69.79167!, 23.0!)
        Me.XrLabel4.StylePriority.UseBorders = False
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel4.TextFormatString = "{0:n2}"
        '
        'XrLabel3
        '
        Me.XrLabel3.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel3.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vDetalleIngresos.Cantidad", "{0:n2}")})
        Me.XrLabel3.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(202.0833!, 0!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(40.62495!, 23.0!)
        Me.XrLabel3.StylePriority.UseBorders = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "XrLabel3"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel2
        '
        Me.XrLabel2.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel2.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vDetalleIngresos.Ingreso")})
        Me.XrLabel2.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(25.0!, 0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(177.0833!, 23.0!)
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "XrLabel2"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel1
        '
        Me.XrLabel1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel1.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "vDetalleIngresos.IdIngreso")})
        Me.XrLabel1.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 8.0!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(25.0!, 23.0!)
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'ghEmpleado
        '
        Me.ghEmpleado.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdEmpleado", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghEmpleado.HeightF = 0!
        Me.ghEmpleado.Name = "ghEmpleado"
        '
        'ghPlanilla
        '
        Me.ghPlanilla.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdPlanilla", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghPlanilla.HeightF = 0!
        Me.ghPlanilla.Level = 1
        Me.ghPlanilla.Name = "ghPlanilla"
        '
        'ghNomina
        '
        Me.ghNomina.GroupFields.AddRange(New DevExpress.XtraReports.UI.GroupField() {New DevExpress.XtraReports.UI.GroupField("IdNomina", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)})
        Me.ghNomina.HeightF = 0!
        Me.ghNomina.Level = 2
        Me.ghNomina.Name = "ghNomina"
        '
        'CAsientoDetalleTableAdapter
        '
        Me.CAsientoDetalleTableAdapter.ClearBeforeFill = True
        '
        'SpImprimirCCTableAdapter
        '
        Me.SpImprimirCCTableAdapter.ClearBeforeFill = True
        '
        'SpImprimirCCTableAdapter1
        '
        Me.SpImprimirCCTableAdapter1.ClearBeforeFill = True
        '
        'VChequesTableAdapter
        '
        Me.VChequesTableAdapter.ClearBeforeFill = True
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
        'VDetalleDeduccionesTableAdapter1
        '
        Me.VDetalleDeduccionesTableAdapter1.ClearBeforeFill = True
        '
        'xrIngresos
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.ghEmpleado, Me.ghPlanilla, Me.ghNomina})
        Me.ComponentStorage.AddRange(New System.ComponentModel.IComponent() {Me.DsCentinelaME1})
        Me.DataAdapter = Me.VDetalleIngresosTableAdapter
        Me.Font = New DevExpress.Drawing.DXFont("Arial Narrow", 9.75!, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, New DevExpress.Drawing.DXFontAdditionalProperty() {New DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", CType(0, Byte))})
        Me.Margins = New DevExpress.Drawing.DXMargins(50, 478, 0, 0)
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "18.2"
        CType(Me.DsCentinelaME1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    'Friend WithEvents DsReinarDetalleIngresos1 As CentinelaREINARSA.dsReinarDetalleIngresos
    'Friend WithEvents VDetalleIngresosTableAdapter As CentinelaREINARSA.dsReinarDetalleIngresosTableAdapters.vDetalleIngresosTableAdapter
    Friend WithEvents ghEmpleado As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghPlanilla As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghNomina As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents CAsientoDetalleTableAdapter As CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter
    Friend WithEvents SpImprimirCCTableAdapter As CentinelaDataSetTableAdapters.spImprimirCCTableAdapter
    Friend WithEvents SpImprimirCCTableAdapter1 As CentinelaDataSet1TableAdapters.spImprimirCCTableAdapter
    Friend WithEvents VChequesTableAdapter As dsChequesTableAdapters.vChequesTableAdapter
    Friend WithEvents DsCentinelaME1 As dsCentinelaME
    Friend WithEvents VDetalleIngresosTableAdapter As dsCentinelaMETableAdapters.vDetalleIngresosTableAdapter
    Friend WithEvents VDetalleDeduccionesTableAdapter1 As dsCentinelaMETableAdapters.vDetalleDeduccionesTableAdapter
End Class
