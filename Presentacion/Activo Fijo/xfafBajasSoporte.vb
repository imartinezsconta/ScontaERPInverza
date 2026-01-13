Imports DevExpress.Utils
Imports DevExpress.XtraBars
Imports Entidades
Imports Negocio
Imports System.IO

Public Class xfafBajasSoporte
    Dim objnFG As New nFuncionesGenerales
    Dim objeSoporteBajas As New eafBajasSoportes
    Dim objnAFBajas As New nafBajas

#Region "Metodos"
    Private Sub CargarGaleria()
        Dim ds As New DataSet
        Dim i As Integer = 0
        'Dim Activo As Integer = Convert.ToInt32(txtActivo.Text)
        Dim Activo As String = txtActivo.Text
        Dim Grupo As New Ribbon.GalleryItemGroup

        gallcSoportes.Gallery.Groups.Clear()
        ds = objnFG.Consultas(String.Format("Select * From dbo.afBajasSoportes Where id_empresa = {0} And Etiqueta = '{1}'", IdEmpresa, Activo), "Soportes")
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                If Not IsDBNull(ds.Tables(0).Rows(i - 1).Item(5)) Then
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(i - 1).Item(5), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)

                        Grupo.Caption = "Soportes del Activo Fijo"
                        gallcSoportes.Gallery.Groups.Add(Grupo)
                        gallcSoportes.Gallery.ItemImageLayout = Drawing.ImageLayoutMode.Stretch
                        gallcSoportes.Gallery.ImageSize = New Size(120, 440)

                        Grupo.Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Image.FromStream(ms), ds.Tables(0).Rows(i - 1).Item(4), ds.Tables(0).Rows(i - 1).Item(2)))
                    Catch ex As Exception
                        Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                        MsgBox(ex.Message)
                    End Try
                End If
            Next
        End If
    End Sub

    Private Sub Limpiar()
        tDescripcion.Text = String.Empty
        peLogo.Image = Nothing
    End Sub

#End Region

#Region "Acciones"

    Private Sub xfafBajasSoporte_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarGaleria()
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If tDescripcion.Text = vbNullString Then
            MessageBox.Show("El campo descripción es requerido.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tDescripcion.Focus()
            Exit Sub
        ElseIf txtTipoDocumento.Text = vbNullString Then
            MessageBox.Show("El campo Tipo de documento es requerido.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtTipoDocumento.Focus()
            Exit Sub
        ElseIf peLogo.Image Is Nothing Then
            MessageBox.Show("Debe seleccionar una imagen.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            peLogo.Focus()
            Exit Sub
        Else
            objeSoporteBajas.IdEmpresa = IdEmpresa
            objeSoporteBajas.Etiqueta = txtActivo.Text
            objeSoporteBajas.IdSoporte = IIf(tIdSoporte.Text = vbNullString, 0, tIdSoporte.Text)
            objeSoporteBajas.TipoDocumento = txtTipoDocumento.Text
            objeSoporteBajas.Descripcion = tDescripcion.Text
            Dim Data() As Byte
            If Not peLogo.Image Is Nothing Then
                Dim ms As New MemoryStream
                peLogo.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                Data = ms.ToArray
            Else
                Data = Nothing
            End If
            objeSoporteBajas.Imagen = IIf(Data Is Nothing, Nothing, Data)
            objeSoporteBajas.uc = Usuario
            objeSoporteBajas.Um = Usuario
            Try
                objnAFBajas.spafBajasSoportes(objeSoporteBajas)
                Limpiar()
                CargarGaleria()
            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peLogo.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub
    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peLogo.Image = Nothing
    End Sub
    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        CargarGaleria()
    End Sub

    Private Sub GalleryControlGallery1_ItemDoubleClick(sender As Object, e As Ribbon.GalleryItemClickEventArgs) Handles gallcSoportes.Gallery.ItemDoubleClick
        If MsgBox("¿Esta seguro que desea eliminar el soporte de este activo fijo?", vbYesNo, "Advertencia") = vbYes Then
            objnFG.EjecutarComando(String.Format("Delete From afBajasSoportes Where id_empresa = {0} And IdLoteDetalle = '{1}' And IdSoporte = {2}", IdEmpresa, txtActivo.Text, e.Item.Description))
            CargarGaleria()
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub

#End Region

End Class