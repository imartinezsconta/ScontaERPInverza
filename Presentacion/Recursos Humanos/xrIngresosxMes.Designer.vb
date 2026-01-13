<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrIngresosxMes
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
        Me.xrsrIngresosxMesM = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrIngresosxMesC = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrsrIngresosxMesQ = New DevExpress.XtraReports.UI.XRSubreport()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrsrIngresosxMesM, Me.xrsrIngresosxMesC, Me.xrsrIngresosxMesQ})
        Me.Detail.HeightF = 69.0!
        Me.Detail.Name = "Detail"
        '
        'xrsrIngresosxMesM
        '
        Me.xrsrIngresosxMesM.CanShrink = True
        Me.xrsrIngresosxMesM.LocationFloat = New DevExpress.Utils.PointFloat(0.00003973643!, 46.0!)
        Me.xrsrIngresosxMesM.Name = "xrsrIngresosxMesM"
        Me.xrsrIngresosxMesM.Scripts.OnBeforePrint = "xrsrTipoPrestamoM_BeforePrint"
        Me.xrsrIngresosxMesM.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrsrIngresosxMesC
        '
        Me.xrsrIngresosxMesC.CanShrink = True
        Me.xrsrIngresosxMesC.LocationFloat = New DevExpress.Utils.PointFloat(0!, 23.0!)
        Me.xrsrIngresosxMesC.Name = "xrsrIngresosxMesC"
        Me.xrsrIngresosxMesC.Scripts.OnBeforePrint = "xrsrTipoPrestamoC_BeforePrint"
        Me.xrsrIngresosxMesC.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrsrIngresosxMesQ
        '
        Me.xrsrIngresosxMesQ.CanShrink = True
        Me.xrsrIngresosxMesQ.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrsrIngresosxMesQ.Name = "xrsrIngresosxMesQ"
        Me.xrsrIngresosxMesQ.SizeF = New System.Drawing.SizeF(772.9999!, 23.0!)
        '
        'xrIngresosxMes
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
    Friend WithEvents xrsrIngresosxMesM As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrIngresosxMesC As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrsrIngresosxMesQ As DevExpress.XtraReports.UI.XRSubreport
End Class
