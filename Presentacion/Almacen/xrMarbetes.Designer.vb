<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrMarbetes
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
        Me.xrsrMP = New DevExpress.XtraReports.UI.XRSubreport()
        Me.srsrMI = New DevExpress.XtraReports.UI.XRSubreport()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 27.08333!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 32.29167!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrMP, Me.srsrMI})
        Me.Detail.HeightF = 26.04167!
        Me.Detail.Name = "Detail"
        '
        'xrsrMP
        '
        Me.xrsrMP.LocationFloat = New DevExpress.Utils.PointFloat(391.2917!, 0!)
        Me.xrsrMP.Name = "xrsrMP"
        Me.xrsrMP.SizeF = New System.Drawing.SizeF(392.7083!, 23.0!)
        '
        'srsrMI
        '
        Me.srsrMI.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.srsrMI.Name = "srsrMI"
        Me.srsrMI.SizeF = New System.Drawing.SizeF(391.2917!, 23.0!)
        '
        'xrMarbetes
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(34, 32, 27, 32)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents xrsrMP As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents srsrMI As DevExpress.XtraReports.UI.XRSubreport
End Class
