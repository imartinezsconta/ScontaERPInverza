Imports DevExpress.Utils
Imports Entidades
Imports Negocio

Public Class xfTipoDocumentos
    Dim objnFG As New nFuncionesGenerales
    Dim objeTD As New e_cDocumentos
    Dim objnTD As New nDocumentos

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From cDocumentos Where id_empresa = {0}", IdEmpresa), "Documentos")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tIdDocumento.Text = String.Empty
        tDescripcion.Text = String.Empty
        ceActiva.Checked = False
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tDescripcion.Focus()
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTD.TipoDocumento = IIf(tIdDocumento.Text = String.Empty, 0, tIdDocumento.Text)
        objeTD.Descripcion = tDescripcion.Text
        objeTD.Activo = ceActiva.Checked
        objeTD.Uc = Usuario
        objeTD.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "La Descripción del Tipo de Documento a utilizar es de carácter obligatorio ingresarla")
            tDescripcion.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnTD.ac_Documentos(objeTD)
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfTipoDocumentos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("TipoDocumento") > 10 Then
            Limpiar()
            Habilitar(False)
            tEmpresa.Text = IdEmpresa
            tIdDocumento.Text = gvRegistros.GetFocusedRowCellValue("TipoDocumento")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            ceActiva.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
            tDescripcion.Focus()
        End If
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrTipoDocumento With {
            .DataSource = Nothing
        }
        Informe.DataSource = objnTD.ImprimirDocumentos

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub
End Class