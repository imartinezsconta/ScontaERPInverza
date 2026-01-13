<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrUnificacionUPxPC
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
        Me.xrsrResumenC = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrPD100C = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrP100C = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrP000C = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrGeneralC = New DevExpress.XtraReports.UI.XRSubreport()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrResumenC, Me.xrsrPD100C, Me.xrsrP100C, Me.xrsrP000C, Me.xrsrGeneralC})
        Me.Detail.HeightF = 168.4167!
        Me.Detail.Name = "Detail"
        '
        'xrsrResumenC
        '
        Me.xrsrResumenC.LocationFloat = New DevExpress.Utils.PointFloat(325.0!, 0!)
        Me.xrsrResumenC.Name = "xrsrResumenC"
        Me.xrsrResumenC.SizeF = New System.Drawing.SizeF(1203.0!, 23.0!)
        '
        'xrsrPD100C
        '
        Me.xrsrPD100C.LocationFloat = New DevExpress.Utils.PointFloat(0!, 145.4167!)
        Me.xrsrPD100C.Name = "xrsrPD100C"
        Me.xrsrPD100C.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrP100C
        '
        Me.xrsrP100C.LocationFloat = New DevExpress.Utils.PointFloat(0!, 107.9167!)
        Me.xrsrP100C.Name = "xrsrP100C"
        Me.xrsrP100C.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrP000C
        '
        Me.xrsrP000C.LocationFloat = New DevExpress.Utils.PointFloat(0!, 71.45834!)
        Me.xrsrP000C.Name = "xrsrP000C"
        Me.xrsrP000C.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrsrGeneralC
        '
        Me.xrsrGeneralC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 34.375!)
        Me.xrsrGeneralC.Name = "xrsrGeneralC"
        Me.xrsrGeneralC.SizeF = New System.Drawing.SizeF(1528.0!, 23.0!)
        '
        'xrUnificacionUPxPC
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
    Friend WithEvents xrsrPD100C As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrP100C As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrP000C As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrGeneralC As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrResumenC As DevExpress.XtraReports.UI.XRSubreport
End Class
