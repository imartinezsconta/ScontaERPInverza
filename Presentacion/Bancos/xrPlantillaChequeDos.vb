
Imports System.Drawing
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrinting.Drawing
Imports DevExpress.Drawing
Imports DevExpress.XtraReports.UI

Public Class xrPlantillaChequeDos

    Private Sub XrPictureBox1_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrPictureBox1.BeforePrint
        Dim pictureBox As XRPictureBox = TryCast(sender, XRPictureBox)
        Dim bmp As Bitmap = New Bitmap(pictureBox.ImageSource.Image)
        bmp.MakeTransparent()
        pictureBox.ImageSource = New DevExpress.XtraPrinting.Drawing.ImageSource(bmp)
    End Sub
End Class