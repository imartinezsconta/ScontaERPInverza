
Imports DevExpress.Utils
Imports Entidades
Imports Negocio


Public Class xfBeneficiariosBancos
    Dim objnFG As New nFuncionesGenerales
    Dim objeBB As New eBeneficiarioBancos
    Dim objnBB As New nBeneficiariosBanco

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From bcBeneficiarios Where id_empresa = {0}", IdEmpresa), "Beneficiarios")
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
        tRUC.Text = String.Empty
        tCelular.Text = String.Empty
        tDireccion.Text = String.Empty
        tDescripcion.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tDescripcion.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        tRUC.Focus()
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeBB.IdEmpresa = IdEmpresa
        objeBB.IdBeneficiario = IIf(tIdDocumento.Text = String.Empty, 0, tIdDocumento.Text)
        objeBB.Cedula = tRUC.Text
        objeBB.NombreCompleto = tDescripcion.Text
        objeBB.Celular = tCelular.Text
        objeBB.Direccion = tDireccion.Text
        objeBB.Activo = ceActivo.Checked
        objeBB.Uc = Usuario
        objeBB.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "El Nombre del Beneficiario es de carácter obligatorio")
            tDescripcion.Focus()
        ElseIf tDireccion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "La Dirección del Beneficiario es de carácter obligatorio")
            tDireccion.Focus()
        ElseIf tRUC.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "El número de Cédula es de carácter obligatorio")
            tRUC.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnBB.spbcBeneficiarios(objeBB)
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

    Private Sub xfBeneficiariosBancos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("TipoAsiento") > 4 Then
            Limpiar()
            Habilitar(False)
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            tIdDocumento.Text = gvRegistros.GetFocusedRowCellValue("IdBeneficiario")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("NombreCompleto")
            tCelular.Text = gvRegistros.GetFocusedRowCellValue("Celular")
            tDireccion.Text = gvRegistros.GetFocusedRowCellValue("Direccion")
            tRUC.Text = gvRegistros.GetFocusedRowCellValue("Cedula")
            ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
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