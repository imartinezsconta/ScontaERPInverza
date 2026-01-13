<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrAutorizacionPago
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrAutorizacionPago))
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrRichText1 = New DevExpress.XtraReports.UI.XRRichText()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.CentinelaDataSet11 = New SCONTA.CentinelaDataSet1()
        Me.CAsientoDetalleTableAdapter = New SCONTA.CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter()
        Me.CentinelaDataSet1 = New SCONTA.CentinelaDataSet()
        Me.SpImprimirCCTableAdapter = New SCONTA.CentinelaDataSetTableAdapters.spImprimirCCTableAdapter()
        Me.SpImprimirCCTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.spImprimirCCTableAdapter()
        Me.DsCheques1 = New SCONTA.dsCheques()
        Me.VChequesTableAdapter = New SCONTA.dsChequesTableAdapters.vChequesTableAdapter()
        Me.CentinelaDataSet12 = New SCONTA.CentinelaDataSet1()
        Me.CentinelaDataSet13 = New SCONTA.CentinelaDataSet1()
        Me.FImprimirAutorizacionPagoTableAdapter1 = New SCONTA.CentinelaDataSet1TableAdapters.fImprimirAutorizacionPagoTableAdapter()
        CType(Me.XrRichText1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CentinelaDataSet11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CentinelaDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsCheques1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CentinelaDataSet12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CentinelaDataSet13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 55.54168!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 99.25009!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrRichText1})
        Me.Detail.HeightF = 65.37501!
        Me.Detail.Name = "Detail"
        '
        'XrRichText1
        '
        Me.XrRichText1.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.XrRichText1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrRichText1.Name = "XrRichText1"
        Me.XrRichText1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrRichText1.SerializableRtfString = resources.GetString("XrRichText1.SerializableRtfString")
        Me.XrRichText1.SizeF = New System.Drawing.SizeF(747.0!, 65.37501!)
        '
        'PageHeader
        '
        Me.PageHeader.HeightF = 0!
        Me.PageHeader.Name = "PageHeader"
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
        'CentinelaDataSet1
        '
        Me.CentinelaDataSet1.DataSetName = "CentinelaDataSet"
        Me.CentinelaDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SpImprimirCCTableAdapter
        '
        Me.SpImprimirCCTableAdapter.ClearBeforeFill = True
        '
        'SpImprimirCCTableAdapter1
        '
        Me.SpImprimirCCTableAdapter1.ClearBeforeFill = True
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
        'CentinelaDataSet12
        '
        Me.CentinelaDataSet12.DataSetName = "CentinelaDataSet1"
        Me.CentinelaDataSet12.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CentinelaDataSet13
        '
        Me.CentinelaDataSet13.DataSetName = "CentinelaDataSet1"
        Me.CentinelaDataSet13.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FImprimirAutorizacionPagoTableAdapter1
        '
        Me.FImprimirAutorizacionPagoTableAdapter1.ClearBeforeFill = True
        '
        'xrAutorizacionPago
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail, Me.PageHeader})
        Me.ComponentStorage.AddRange(New System.ComponentModel.IComponent() {Me.CentinelaDataSet11, Me.CentinelaDataSet1, Me.DsCheques1, Me.CentinelaDataSet12, Me.CentinelaDataSet13})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(52, 51, 56, 99)
        Me.Version = "18.2"
        CType(Me.XrRichText1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CentinelaDataSet11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CentinelaDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsCheques1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CentinelaDataSet12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CentinelaDataSet13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents CentinelaDataSet11 As CentinelaDataSet1
    Friend WithEvents CAsientoDetalleTableAdapter As CentinelaDataSet1TableAdapters.cAsientoDetalleTableAdapter
    Friend WithEvents CentinelaDataSet1 As CentinelaDataSet
    Friend WithEvents SpImprimirCCTableAdapter As CentinelaDataSetTableAdapters.spImprimirCCTableAdapter
    Friend WithEvents SpImprimirCCTableAdapter1 As CentinelaDataSet1TableAdapters.spImprimirCCTableAdapter
    Friend WithEvents DsCheques1 As dsCheques
    Friend WithEvents VChequesTableAdapter As dsChequesTableAdapters.vChequesTableAdapter
    Friend WithEvents CentinelaDataSet12 As CentinelaDataSet1
    Friend WithEvents CentinelaDataSet13 As CentinelaDataSet1
    Friend WithEvents FImprimirAutorizacionPagoTableAdapter1 As CentinelaDataSet1TableAdapters.fImprimirAutorizacionPagoTableAdapter
    Friend WithEvents XrRichText1 As DevExpress.XtraReports.UI.XRRichText
End Class
