<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCheque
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
        Me.xrSRPlantillaDos = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrSRPlantillaUno = New DevExpress.XtraReports.UI.XRSubreport()
        Me.XrPageBreak1 = New DevExpress.XtraReports.UI.XRPageBreak()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPageBreak1, Me.xrSRPlantillaDos, Me.xrSRPlantillaUno})
        Me.Detail.HeightF = 45.99998!
        Me.Detail.Name = "Detail"
        '
        'xrSRPlantillaDos
        '
        Me.xrSRPlantillaDos.LocationFloat = New DevExpress.Utils.PointFloat(0!, 22.99999!)
        Me.xrSRPlantillaDos.Name = "xrSRPlantillaDos"
        Me.xrSRPlantillaDos.SizeF = New System.Drawing.SizeF(760.0!, 23.0!)
        '
        'xrSRPlantillaUno
        '
        Me.xrSRPlantillaUno.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrSRPlantillaUno.Name = "xrSRPlantillaUno"
        Me.xrSRPlantillaUno.SizeF = New System.Drawing.SizeF(760.0!, 23.0!)
        '
        'XrPageBreak1
        '
        Me.XrPageBreak1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.00002!)
        Me.XrPageBreak1.Name = "XrPageBreak1"
        '
        'xrCheque
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(46, 44, 0, 0)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents xrSRPlantillaDos As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrSRPlantillaUno As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents XrPageBreak1 As DevExpress.XtraReports.UI.XRPageBreak
End Class
