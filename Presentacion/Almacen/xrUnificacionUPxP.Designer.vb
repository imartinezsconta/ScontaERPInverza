<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrUnificacionUPxP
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
        Me.xrsrPD100D = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrP100D = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrP000D = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrGeneral = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrResumenD = New DevExpress.XtraReports.UI.XRSubreport()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrResumenD, Me.xrsrPD100D, Me.xrsrP100D, Me.xrsrP000D, Me.xrsrGeneral})
        Me.Detail.HeightF = 178.8334!
        Me.Detail.Name = "Detail"
        '
        'xrsrPD100D
        '
        Me.xrsrPD100D.LocationFloat = New DevExpress.Utils.PointFloat(0!, 145.8334!)
        Me.xrsrPD100D.Name = "xrsrPD100D"
        Me.xrsrPD100D.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrP100D
        '
        Me.xrsrP100D.LocationFloat = New DevExpress.Utils.PointFloat(0!, 108.3334!)
        Me.xrsrP100D.Name = "xrsrP100D"
        Me.xrsrP100D.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrP000D
        '
        Me.xrsrP000D.LocationFloat = New DevExpress.Utils.PointFloat(0!, 71.87503!)
        Me.xrsrP000D.Name = "xrsrP000D"
        Me.xrsrP000D.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrGeneral
        '
        Me.xrsrGeneral.LocationFloat = New DevExpress.Utils.PointFloat(0!, 34.79169!)
        Me.xrsrGeneral.Name = "xrsrGeneral"
        Me.xrsrGeneral.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrResumenD
        '
        Me.xrsrResumenD.LocationFloat = New DevExpress.Utils.PointFloat(325.0!, 0!)
        Me.xrsrResumenD.Name = "xrsrResumenD"
        Me.xrsrResumenD.SizeF = New System.Drawing.SizeF(1203.0!, 23.0!)
        '
        'xrUnificacionUPxP
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Landscape = True
        Me.Margins = New DevExpress.Drawing.DXMargins(38, 34, 0, 0)
        Me.PageHeight = 850
        Me.PageWidth = 1700
        Me.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents xrsrPD100D As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrP100D As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrP000D As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrGeneral As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrResumenD As DevExpress.XtraReports.UI.XRSubreport
End Class
