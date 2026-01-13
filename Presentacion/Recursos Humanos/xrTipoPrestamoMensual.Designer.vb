<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrTipoPrestamoMensual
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
        Me.xrsrTipoPrestamoM = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrTipoPrestamoC = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrTipoPrestamoQ = New DevExpress.XtraReports.UI.XRSubreport()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 39.58333!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 41.41668!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrTipoPrestamoM, Me.xrsrTipoPrestamoC, Me.xrsrTipoPrestamoQ})
        Me.Detail.HeightF = 69.0!
        Me.Detail.Name = "Detail"
        '
        'xrsrTipoPrestamoM
        '
        Me.xrsrTipoPrestamoM.CanShrink = True
        Me.xrsrTipoPrestamoM.LocationFloat = New DevExpress.Utils.PointFloat(0.00003973643!, 46.0!)
        Me.xrsrTipoPrestamoM.Name = "xrsrTipoPrestamoM"
        Me.xrsrTipoPrestamoM.Scripts.OnBeforePrint = "xrsrTipoPrestamoM_BeforePrint"
        Me.xrsrTipoPrestamoM.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrsrTipoPrestamoC
        '
        Me.xrsrTipoPrestamoC.CanShrink = True
        Me.xrsrTipoPrestamoC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.0!)
        Me.xrsrTipoPrestamoC.Name = "xrsrTipoPrestamoC"
        Me.xrsrTipoPrestamoC.Scripts.OnBeforePrint = "xrsrTipoPrestamoC_BeforePrint"
        Me.xrsrTipoPrestamoC.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrsrTipoPrestamoQ
        '
        Me.xrsrTipoPrestamoQ.CanShrink = True
        Me.xrsrTipoPrestamoQ.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrsrTipoPrestamoQ.Name = "xrsrTipoPrestamoQ"
        Me.xrsrTipoPrestamoQ.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrTipoPrestamoMensual
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.BottomMargin, Me.Detail})
        Me.Font = New DevExpress.Drawing.DXFont("Arial", 9.75!)
        Me.Margins = New DevExpress.Drawing.DXMargins(36, 41, 40, 41)
        Me.Version = "18.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents xrsrTipoPrestamoM As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrTipoPrestamoC As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrTipoPrestamoQ As DevExpress.XtraReports.UI.XRSubreport
End Class
