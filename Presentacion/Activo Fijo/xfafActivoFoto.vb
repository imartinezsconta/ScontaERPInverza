Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports System.IO

Public Class xfafActivoFoto
    Dim objnFG As New nFuncionesGenerales
    Dim objnAFD As New nActivoFijo
    Dim objeAFD As New eActivoFijoDetalle

#Region "Metodos"
    Private Sub Limpiar()
        peLogo.Image = Nothing
    End Sub

    Private Sub CargarFoto()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Imagen From afActivosFijosDetalle Where id_empresa = {0} And Etiqueta = '{1}'", IdEmpresa, txtActivo.EditValue), "CF")

        If IsDBNull(ds.Tables(0).Rows(0).Item("Imagen")) Then
            peLogo.Image = Nothing
        Else
            Dim Img() As Byte = Nothing
            Img = CType(ds.Tables(0).Rows(0).Item("Imagen"), Byte())
            Try
                Dim ms As New MemoryStream(Img)
                peLogo.Properties.SizeMode = PictureSizeMode.Stretch
                peLogo.Image = Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
#End Region

#Region "Acciones"

    Private Sub xfafActivoFoto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarFoto()
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If peLogo.Image Is Nothing Then
            MessageBox.Show("Debe seleccionar una imagen.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            peLogo.Focus()
            Exit Sub
        Else
            Dim Data() As Byte

            Try
                If Not peLogo.Image Is Nothing Then
                    Dim ms As New MemoryStream
                    peLogo.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                    Data = ms.ToArray
                Else
                    Data = Nothing
                End If

                objeAFD.IdEmpresa = IdEmpresa
                objeAFD.Etiqueta = txtActivo.EditValue
                objeAFD.Imagen = IIf(Data Is Nothing, Nothing, Data)
                objeAFD.uc = Usuario

                objnAFD.spActualizarImagenActivoFijo(objeAFD)
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                'objnFG.EjecutarComando(String.Format("Update afActivosFijosDetalle
                '                                      Set
                '                                            Imagen = '{0}'
                '                                      Where id_empresa = {1} And Etiqueta = '{2}';",
                '                                     Data,
                '                                     IdEmpresa,
                '                                     txtActivo.EditValue))
                CargarFoto()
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

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub

#End Region

End Class