Imports DevExpress.Utils
Imports Entidades
Imports Negocio
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class xfEquiposMaq
    Dim objnFG As New nFuncionesGenerales
    Dim objnEquipos As New nEquipos
    Dim objeEquipos As New eEquipos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Codigo, Equipo, Marca, Modelo, Serie, Placa, Circulacion, uc, um, fc, fm 
                                             from ciEquipos where id_empresa = {0}", IdEmpresa), "Equipos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        'sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tCodigo.Text = String.Empty
        tEquipo.Text = String.Empty
        tMarca.Text = String.Empty
        tModelo.Text = String.Empty
        tEquipo.Text = String.Empty
        tPlaca.Text = String.Empty
        peFoto.Image = Nothing
        tSerie.Text = String.Empty
    End Sub

    Private Sub xfProveedores_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub CargarObjeto()
        objeEquipos.IdEmpresa = IdEmpresa
        objeEquipos.Codigo = IIf(tCodigo.Text = String.Empty, 0, tCodigo.Text)
        objeEquipos.Equipo = tEquipo.Text
        objeEquipos.Marca = tMarca.Text
        objeEquipos.Modelo = tModelo.Text
        objeEquipos.Serie = tSerie.Text
        objeEquipos.Placa = tEquipo.Text
        Dim Data() As Byte
        If Not peFoto.Image Is Nothing Then
            Dim ms As New MemoryStream
            peFoto.Image.Save(ms, Imaging.ImageFormat.Jpeg)
            Data = ms.ToArray
        Else
            Data = Nothing
        End If
        objeEquipos.Circulacion = IIf(Data Is Nothing, Nothing, Data)
        objeEquipos.Uc = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tCodigo.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "El Código del Equipo o Maquinaria es de carácter obligatorio")
            tCodigo.Focus()
        ElseIf tMarca.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar la Marca del Equipo o Maquinaria")
            tMarca.Focus()
        ElseIf tEquipo.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar la descripción del Equipo")
            tEquipo.Focus()
        End If
    End Function

    Private Sub sbCrear_Click_1(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tCodigo.Focus()
    End Sub

    Private Sub sbCancelar_Click1(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnEquipos.spciEquipos(objeEquipos)
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        'If gvDatos.GetFocusedRowCellValue("NoProveedor") <> "00001" Then
        Limpiar()
        Habilitar(False)
        tCodigo.Text = gvDatos.GetFocusedRowCellValue("Codigo")
        tMarca.Text = gvDatos.GetFocusedRowCellValue("Marca")
        tModelo.Text = gvDatos.GetFocusedRowCellValue("Modelo")
        tEquipo.Text = gvDatos.GetFocusedRowCellValue("Equipo")
        tPlaca.Text = gvDatos.GetFocusedRowCellValue("Telefono")
        tSerie.Text = gvDatos.GetFocusedRowCellValue("Serie")
        If IsDBNull(gvDatos.GetFocusedRowCellValue("Circulacion")) Then
            peFoto.Image = Nothing
        Else
            Dim Img() As Byte = Nothing
            Img = CType(gvDatos.GetFocusedRowCellValue("Circulacion"), Byte())
            Try
                Dim ms As New MemoryStream(Img)
                peFoto.Properties.SizeMode = PictureSizeMode.Stretch
                peFoto.Image = Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
        tCodigo.Focus()
        'End If
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) 
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrTipoDocumento

        'Informe.DataSource = Nothing
        'Informe.DataSource = objnTD.ImprimirDocumentos

        'If Informe.RowCount > 0 Then
        '    Dim Reporte As New xfReportes
        '    Informe.Margins = Margenes
        '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '    Informe.CreateDocument()
        '    Reporte.WindowState = FormWindowState.Maximized
        '    DialogodeEspera.Close()
        '    Reporte.ShowDialog()
        'Else
        '    DialogodeEspera.Close()
        '    acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        'End If
    End Sub

    Private Sub sbSalir_Click1(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peFoto.Image = Nothing
    End Sub
End Class