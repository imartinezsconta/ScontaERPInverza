Imports DevExpress.Utils
Imports DevExpress.XtraBars
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports System.IO

Public Class xfafActivosSoporte
    Dim objnFG As New nFuncionesGenerales
    Dim objeSoporteActivos As New eafActivosSoportes
    Dim objnAF As New nActivoFijo

#Region "Metodos"
    Private Sub CargarGaleria()
        Dim ds As New DataSet
        Dim i As Integer = 0
        'Dim Activo As Integer = Convert.ToInt32(txtActivo.Text)
        Dim Activo As String = txtActivo.Text
        Dim Grupo As New Ribbon.GalleryItemGroup

        gallcSoportes.Gallery.Groups.Clear()
        ds = objnFG.Consultas(String.Format("Select * From dbo.afActivosSoportes Where id_empresa = {0} And Etiqueta = '{1}'", IdEmpresa, Activo), "Soportes")
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                If Not IsDBNull(ds.Tables(0).Rows(i - 1).Item(11)) Then
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(i - 1).Item(11), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)

                        Grupo.Caption = "Soportes del Activo Fijo"
                        gallcSoportes.Gallery.Groups.Add(Grupo)
                        gallcSoportes.Gallery.ItemImageLayout = Drawing.ImageLayoutMode.Stretch
                        gallcSoportes.Gallery.ImageSize = New Size(120, 440)

                        Grupo.Items.Add(New DevExpress.XtraBars.Ribbon.GalleryItem(Image.FromStream(ms),
                                                               String.Format("Etiqueta: {0}", ds.Tables(0).Rows(i - 1).Item(3)),
                                                               String.Format("Descripción: {0} - Valor C$: {1} - Valor USD$: {2} - Tipo de Cambio: {3}",
                                                                                ds.Tables(0).Rows(i - 1).Item(7),
                                                                                ds.Tables(0).Rows(i - 1).Item(9),
                                                                                ds.Tables(0).Rows(i - 1).Item(10),
                                                                                ds.Tables(0).Rows(i - 1).Item(8))))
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
        'teIdLoteActivo.EditValue = vbNullString
        'teIdLoteDetalle.EditValue = vbNullString
        teTC.EditValue = vbNullString
        teVC.EditValue = 0.0000
        teVD.EditValue = 0.0000
        peLogo.Image = Nothing
    End Sub

#End Region

#Region "Acciones"

    Private Sub xfafActivosSoporte_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Limpiar()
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
            objeSoporteActivos.IdEmpresa = IdEmpresa
            objeSoporteActivos.IdLoteActivo = Val(teIdLoteActivo.EditValue)
            objeSoporteActivos.IdLoteDetalle = Val(teIdLoteDetalle.EditValue)
            objeSoporteActivos.Etiqueta = txtActivo.Text
            objeSoporteActivos.IdSoporte = IIf(tIdSoporte.Text = vbNullString, 0, tIdSoporte.Text)
            objeSoporteActivos.Fecha = Format(deFechaCompra.EditValue, "yyyy/MM/dd")
            objeSoporteActivos.TipoDocumento = txtTipoDocumento.Text
            objeSoporteActivos.Descripcion = tDescripcion.Text
            objeSoporteActivos.TipoCambio = Val(teTC.EditValue)
            objeSoporteActivos.ValorCordobas = Val(teVC.EditValue)
            objeSoporteActivos.ValorDolares = Val(teVD.EditValue)
            Dim Data() As Byte
            If Not peLogo.Image Is Nothing Then
                Dim ms As New MemoryStream
                peLogo.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                Data = ms.ToArray
            Else
                Data = Nothing
            End If
            objeSoporteActivos.Imagen = IIf(Data Is Nothing, Nothing, Data)
            objeSoporteActivos.uc = Usuario
            objeSoporteActivos.um = Usuario
            Try
                objnAF.spafActivosSoportes(objeSoporteActivos)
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
        Try
            Dim strEtiqueta As String = e.Item.Caption
            strEtiqueta = Trim(strEtiqueta.Replace("Etiqueta:", ""))
            If MsgBox("¿Esta seguro que desea eliminar el soporte de este activo fijo?", vbYesNo, "Advertencia") = vbYes Then
                objnFG.EjecutarComando(String.Format("Delete From afActivosSoportes Where id_empresa = {0} And Etiqueta = '{1}';", IdEmpresa, strEtiqueta))
                CargarGaleria()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub

    Private Sub deFechaCompra_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles deFechaCompra.Validating
        Dim TC As Double = objnFG.BuscarTC(Format(deFechaCompra.EditValue, "yyyy/MM/dd"))
        If (TC = 0) Then
            MessageBox.Show("No existe tasa de cambio para la fecha indicada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.Cancel = True
            'deFechaCompra.Select()
        Else
            teTC.EditValue = TC
        End If
    End Sub

    Private Sub teVC_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles teVC.Validating
        If Val(teVC.EditValue) > 0 Then
            teVD.EditValue = (Val(teVC.EditValue) / Val(teTC.EditValue))
        End If
    End Sub

    Private Sub teVD_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles teVD.Validating
        If Val(teVD.EditValue) > 0 Then
            teVC.EditValue = (Val(teVD.EditValue) * Val(teTC.EditValue))
        End If
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
        Dim Informe As New xrBitacoraActivosFijos With {.DataSource = Nothing}
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Informe.DataSource = objnFG.Consultas(String.Format("SELECT	aas.IdLoteActivo,
		                                                            aas.IdLoteDetalle,
		                                                            aas.Etiqueta,
                                                                    aas.IdSoporte,
		                                                            aafd.Descripcion AS [Nombre Activo],
		                                                            aafd.Clasificacion,
		                                                            ac.Descripcion AS [Nombre Clasificacion],
		                                                            aas.[Valor C$],
		                                                            aas.[Valor USD$],
		                                                            aas.[Tipo Cambio],
		                                                            aas.[Tipo Documento],
		                                                            aas.Descripcion,
		                                                            aas.Imagen
                                                            FROM afActivosSoportes AS aas
                                                            INNER JOIN afActivosFijosDetalle AS aafd ON 
	                                                            aafd.id_empresa = aas.id_empresa AND 
	                                                            aafd.IdLoteActivo = aas.IdLoteActivo AND 
	                                                            aafd.IdLoteDetalle = aas.IdLoteDetalle AND 
	                                                            aafd.Etiqueta = aas.Etiqueta
                                                            INNER JOIN afClasificacion AS ac ON 
	                                                            ac.Clasificacion = aafd.Clasificacion AND 
	                                                            ac.id_empresa = aafd.id_empresa
                                                            INNER JOIN afActivosFijos AS aaf ON 
	                                                            aaf.id_empresa = aafd.id_empresa AND 
	                                                            aaf.IdLoteActivo = aafd.IdLoteActivo
                                                            WHERE aas.id_empresa = {0} AND aafd.Etiqueta = '{1}'", IdEmpresa, txtActivo.EditValue), "vAS")

        If Informe.RowCount > 0 Then
            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xprLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xprLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xprLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrRazonSocial.Text = RazonSocial
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            MessageBox.Show("No hay datos que Imprimir", "Por favor verifique", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
#End Region

End Class