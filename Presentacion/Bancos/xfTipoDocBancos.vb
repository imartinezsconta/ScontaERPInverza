
Imports DevExpress.Utils
Imports Entidades
Imports Negocio


Public Class xfTipoDocBancos
    Dim objnFG As New nFuncionesGenerales
    Dim objeTDB As New eTipoDocumentosBancarios
    Dim objnTDB As New nTipoDocumentosBancarios

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From bcTipoDocumento Where id_empresa = {0}", IdEmpresa), "TipoDocumentoBancario")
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
        ceActivo.Checked = False
        ceTipoTrans.Checked = False
        ceCheque.Checked = False
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tDescripcion.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTDB.IdEmpresa = IdEmpresa
        objeTDB.IdTipoDocumento = IIf(tIdDocumento.Text = String.Empty, 0, tIdDocumento.Text)
        objeTDB.Descripcion = tDescripcion.Text
        objeTDB.Activo = ceActivo.Checked
        objeTDB.Ingreso = ceTipoTrans.Checked
        objeTDB.Cheque = ceCheque.Checked
        objeTDB.Uc = Usuario
        objeTDB.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción del Tipo de Documento Bancario a utilizar es de carácter obligatorio", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnTDB.spTipoDocumentosBancos(objeTDB)
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfDocBancos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") > 0 Then
            Limpiar()
            Habilitar(False)
            tEmpresa.Text = IdEmpresa
            tIdDocumento.Text = gvRegistros.GetFocusedRowCellValue("IdTipoDocumento")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
            ceTipoTrans.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Ingreso")), False, gvRegistros.GetFocusedRowCellValue("Ingreso"))
            ceCheque.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Cheque")), False, gvRegistros.GetFocusedRowCellValue("Cheque"))
            tDescripcion.Focus()
        End If
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrTipoAsiento() 'With {.DataSource = objnTDB.ImprimirTA}

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub
End Class