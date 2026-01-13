Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xfCatalogoBodegas
    Dim objnFG As New nFuncionesGenerales
    Dim objnBodegas As New nBodegas
    Dim objeBodegas As New eBodegas

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From ciBodegas where id_empresa = {0}", IdEmpresa), "Bodegas")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        tResponsable.Text = String.Empty
        tUbicacion.Text = String.Empty
        ceActivo.Checked = False
        ceBP.Checked = False
        ceBodegaRegalias.Checked = False
    End Sub

    Private Sub CargarObjeto()
        objeBodegas.IdBodega = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeBodegas.IdEmpresa = IdEmpresa
        objeBodegas.Descripcion = tDescripcion.Text
        objeBodegas.Responsable = tResponsable.Text
        objeBodegas.Ubicacion = tUbicacion.Text
        objeBodegas.Activa = ceActivo.Checked
        objeBodegas.BodegaPrincipal = ceBP.Checked
        objeBodegas.BodegaRegalias = ceBodegaRegalias.Checked
        objeBodegas.BodegaVenta = ceBodegaVenta.Checked
        objeBodegas.Uc = Usuario
        objeBodegas.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción de la bodega es de carácter obligatorio ingresarla", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        ElseIf tResponsable.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del responsable de la bodega", vbOKOnly, "Advertencia")
            tResponsable.Focus()
        ElseIf tUbicacion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la ubicación de la bodega", vbOKOnly, "Advertencia")
            tUbicacion.Focus()
        ElseIf ceBodegaRegalias.Checked = True And ceBP.Checked = True Then
            Validar = False
            MsgBox("No se puede configurar una Bodega Principal y también de Regalías", vbOKOnly, "Advertencia")
            ceBodegaRegalias.Focus()
        ElseIf ceBodegaRegalias.Checked = True Then
            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(IdBodega),0) From ciBodegas Where id_empresa = {0} And " &
                                                "[Bodega Regalias] = 1", IdEmpresa), "BR")
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                MsgBox("Ya existe una Bodega de Regalías Grabada en el sistema, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                ceBodegaRegalias.Focus()
            End If
        End If
    End Function

    Private Sub xfCatalogoBodegas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdBodega")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        tResponsable.Text = gvDatos.GetFocusedRowCellValue("Responsable")
        tUbicacion.Text = gvDatos.GetFocusedRowCellValue("Ubicacion")
        ceActivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activa")), False, gvDatos.GetFocusedRowCellValue("Activa"))
        ceBP.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Bodega Principal")), False, gvDatos.GetFocusedRowCellValue("Bodega Principal"))
        ceBodegaRegalias.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Bodega Regalias")), False, gvDatos.GetFocusedRowCellValue("Bodega Regalias"))
        ceBodegaVenta.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Bodega Venta Caja")), False, gvDatos.GetFocusedRowCellValue("Bodega Venta Caja"))
        tDescripcion.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Focus()
                Case "Guardar"
                    If Validar() Then
                        CargarObjeto()
                        objnBodegas.acBodegas(objeBodegas)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "ConfigurarCC"
                    'Dim xfCCxB As New xfBodegaCuentas() With {.Bodega = gvDatos.GetFocusedRowCellValue("IdBodega")}
                    Dim xfCCxB As New xfCCxBodega With {.Bodega = gvDatos.GetFocusedRowCellValue("IdBodega")}
                    xfCCxB.ShowDialog()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
