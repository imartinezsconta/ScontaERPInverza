Imports DevExpress.Utils
Imports DevExpress.XtraBars
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports System.IO

Public Class xffaClienteSoportes
    Dim objnFG As New nFuncionesGenerales
    Dim objeRS As New efaClienteSoportes
    Dim objnRS As New nfaClienteSoportes

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If tDescripcion.Text = vbNullString Then
            MsgBox("Debe de digitar una descripción para este campo diferente de vacío", vbOKOnly, "Advertencia")
            tDescripcion.Select()
            Exit Sub
        ElseIf peLogo.Image Is Nothing Then
            MsgBox("Debe elegir una imagen para guardar, este campo no puede ser vacío", vbOKOnly, "Advertencia")
            peLogo.Select()
            Exit Sub
        ElseIf glueCSC.EditValue < 0 Then
            MsgBox("Debe seleccionar el Tipo de soporte que se esta ingresando para poder continuar", vbOKOnly, "Advertencia")
            glueCSC.Select()
            Exit Sub
        Else
            objeRS.IdEmpresa = IdEmpresa
            objeRS.IdCliente = Val(tIdCliente.EditValue)
            objeRS.IdSoporteCliente = glueCSC.EditValue
            objeRS.IdSoporte = IIf(tIdSoporte.Text = vbNullString, 0, Val(tIdSoporte.EditValue))
            objeRS.Descripcion = tDescripcion.Text
            objeRS.NombreArchivo = tNA.Text
            Dim Data() As Byte
            If Not peLogo.Image Is Nothing Then
                Dim ms As New MemoryStream
                peLogo.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                Data = ms.ToArray
            Else
                Data = Nothing
            End If
            objeRS.ImagenSoporte = IIf(Data Is Nothing, Nothing, Data)
            objeRS.Uc = Usuario
            objeRS.Um = Usuario
            Try
                objnRS.spfaClienteSoportes(objeRS)
                Limpiar()
                CargarGaleria()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select IdSoporteCliente,[Nombre Soporte],Activo From faCatalogoSoporteClientes Where id_empresa = {0} And Activo = 1", IdEmpresa), "CC")
            gluevCSC.Columns.Clear()
            glueCSC.Properties.DataSource = ds.Tables(0)
            glueCSC.Properties.ValueMember = "IdSoporteCliente"
            glueCSC.Properties.DisplayMember = "Nombre Soporte"
            gluevCSC.OptionsView.ColumnAutoWidth = False
            gluevCSC.BestFitColumns()
            glueCSC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peLogo.Image = Image.FromFile(Buscar.FileName)
            tNA.Text = Buscar.FileName
        End If
    End Sub

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peLogo.Image = Nothing
    End Sub

    Private Sub Limpiar()
        tDescripcion.Text = String.Empty
        tNA.Text = String.Empty
        peLogo.Image = Nothing
        glueCSC.EditValue = -1
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xffaClienteSoportes_Load(sender As Object, e As EventArgs) Handles Me.Load
        Limpiar()
        CargarAuxiliares()
        CargarGaleria()
        tEmpresa.EditValue = IdEmpresa
        teRazonSocial.EditValue = RazonSocial

        With Me.glueCSC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarGaleria()
        Dim ds As New DataSet
        Dim i As Integer = 0
        Dim Asiento As String = Val(tIdCliente.EditValue)
        Dim Grupo As New Ribbon.GalleryItemGroup

        gallcSoportes.Gallery.Groups.Clear()
        ds = objnFG.Consultas(String.Format("Select * From faClienteSoportes Where id_empresa = {0} And IdCliente = '{1}'", IdEmpresa, Asiento), "Soportes")
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                If Not IsDBNull(ds.Tables(0).Rows(i - 1).Item(6)) Then
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(i - 1).Item(6), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)

                        Grupo.Caption = "Soportes del Cliente"
                        gallcSoportes.Gallery.Groups.Add(Grupo)
                        gallcSoportes.Gallery.ItemImageLayout = Drawing.ImageLayoutMode.Stretch
                        gallcSoportes.Gallery.ImageSize = New Size(120, 440)

                        Grupo.Items.Add(New Ribbon.GalleryItem(Image.FromStream(ms), ds.Tables(0).Rows(i - 1).Item(4), ds.Tables(0).Rows(i - 1).Item(2)))
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                End If
            Next
        End If
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        CargarGaleria()
    End Sub

    Private Sub GalleryControlGallery1_ItemDoubleClick(sender As Object, e As Ribbon.GalleryItemClickEventArgs) Handles gallcSoportes.Gallery.ItemDoubleClick
        If MsgBox("¿Esta seguro que desea eliminar el soporte de este ROC?", vbYesNo, "Advertencia") = vbYes Then
            objnFG.EjecutarComando(String.Format("Delete From cROCSoportes Where id_empresa = {0} And IdROC = {1} And IdSoporte = {2}", IdEmpresa, Val(tIdCliente.EditValue), e.Item.Description))
            CargarGaleria()
        End If
    End Sub

    Private Sub glueCSC_Popup(sender As Object, e As EventArgs) Handles glueCSC.Popup
        Dim ctrl As DevExpress.XtraEditors.GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    'Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
    '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
    '    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
    '    Dim Informe As New xrAsientoSoportes With {.DataSource = Nothing}

    '    Informe.DataSource = objnFG.Consultas(String.Format("Select * From vAsientoSoportes Where id_empresa = {0} And IdAsiento = {1}", IdEmpresa, tIdROC.Text), "vAS")

    '    If Informe.RowCount > 0 Then
    '        Dim Reporte As New xfReportes
    '        Informe.Margins = Margenes
    '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
    '        Informe.xrTitulo.Text = "Impresión de Asientos Contables"
    '        Informe.CreateDocument()
    '        Reporte.WindowState = FormWindowState.Maximized
    '        DialogodeEspera.Close()
    '        Reporte.ShowDialog()
    '    Else
    '        DialogodeEspera.Close()
    '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
    '    End If
    'End Sub
End Class
