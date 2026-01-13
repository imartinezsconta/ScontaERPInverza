Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xffaPuntosVenta
    Dim objNegFG As New nFuncionesGenerales
    Dim objnPV As New nfaPuntoVenta
    Dim objePV As New efaPuntoVenta

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select * From faPuntoVenta Where id_empresa = {0}", IdEmpresa), "PV")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.Columns.Item("IdPuntoVenta").Width = 60
            gvDatos.Columns.Item("Responsable").Width = 200
            gvDatos.Columns.Item("Ubicacion").Width = 200
            gvDatos.Columns.Item("Serie Factura").Width = 60
            gvDatos.Columns.Item("Separador").Width = 60
            gvDatos.Columns.Item("Longitud Numeracion").Width = 60
            gvDatos.Columns.Item("Ultima Factura").Width = 100
            gvDatos.Columns.Item("Serie ROC").Width = 60
            gvDatos.Columns.Item("Separador ROC").Width = 60
            gvDatos.Columns.Item("Longitud ROC").Width = 60
            gvDatos.Columns.Item("Ultimo ROC").Width = 100
            gvDatos.Columns.Item("Items x Factura").Width = 100

            gvDatos.Columns.Item("Serie NC").Width = 60
            gvDatos.Columns.Item("Separador NC").Width = 60
            gvDatos.Columns.Item("Longitud NC").Width = 60
            gvDatos.Columns.Item("Ultima NC").Width = 100

            gvDatos.Columns.Item("Serie ND").Width = 60
            gvDatos.Columns.Item("Separador ND").Width = 60
            gvDatos.Columns.Item("Longitud ND").Width = 60
            gvDatos.Columns.Item("Ultima ND").Width = 100

            gvDatos.Columns.Item("Activo").Width = 50
            gvDatos.Columns.Item("uc").Width = 60
            gvDatos.Columns.Item("um").Width = 60
            gvDatos.Columns.Item("fc").Width = 100
            gvDatos.Columns.Item("fm").Width = 100
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        teUbicacion.Text = String.Empty
        teResponsable.Text = String.Empty
        teSerie.Text = String.Empty
        teSeparador.Text = String.Empty
        seLongitud.Text = "0"
        seIxF.Text = "0"
        teUltimaFactura.Text = String.Empty
        teSerieROC.Text = String.Empty
        teSeparadorROC.Text = String.Empty
        seLongitudROC.Text = "0"
        teUltimoROC.Text = String.Empty

        teSerieNC.Text = String.Empty
        teSeparadorNC.Text = String.Empty
        seLongitudNC.Text = "0"
        teUltimaNC.Text = String.Empty

        teSerieND.Text = String.Empty
        teSeparadorND.Text = String.Empty
        seLongitudND.Text = "0"
        teUltimaND.Text = String.Empty

        ceActivo.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objePV.IdEmpresa = IdEmpresa
        objePV.IdPuntoVenta = IIf(Val(tID.EditValue) = 0, 0, Val(tID.EditValue))
        objePV.Ubicacion = teUbicacion.Text
        objePV.Activo = ceActivo.Checked
        objePV.Responsable = teResponsable.Text
        objePV.SerieFactura = Trim(teSerie.Text)
        objePV.Separador = teSeparador.Text
        objePV.Longitud = seLongitud.EditValue
        objePV.UltimaFactura = teUltimaFactura.Text
        objePV.SerieROC = teSerieROC.Text
        objePV.SeparadorROC = teSeparadorROC.Text
        objePV.LongitudROC = seLongitudROC.EditValue
        objePV.UltimoROC = teUltimoROC.Text
        objePV.ItemsxFactura = seIxF.EditValue

        objePV.SerieNC = IIf(teSerieNC.EditValue Is Nothing, "", teSerieNC.EditValue)
        objePV.SeparadorNC = IIf(teSeparadorNC.EditValue Is Nothing, "", teSeparadorNC.EditValue)
        objePV.LongitudNC = IIf(seLongitudNC.EditValue Is Nothing, 0, seLongitudNC.EditValue)
        objePV.UltimaNC = IIf(teUltimaNC.EditValue Is Nothing, "", teUltimaNC.EditValue)
        objePV.SerieND = IIf(teSerieND.EditValue Is Nothing, "", teSerieND.EditValue)
        objePV.SeparadorND = IIf(teSeparadorND.EditValue Is Nothing, "", teSeparadorND.EditValue)
        objePV.LongitudND = IIf(seLongitudND.EditValue Is Nothing, 0, seLongitudND.EditValue)
        objePV.UltimaND = IIf(teUltimaND.EditValue Is Nothing, "", teUltimaND.EditValue)

        objePV.Uc = Usuario
        objePV.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teUbicacion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Ubicación no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teUbicacion.Focus()
        ElseIf teResponsable.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Responsable no puede ser vacío", MsgBoxStyle.Critical + vbOKOnly, "Advertencia")
            teResponsable.Focus()
        ElseIf seIxF.EditValue <= 0 Then
            Validar = False
            MsgBox("Se debe especificar la cantidad de Items x Factura se van a poder registrar", vbOKOnly, "Advertencia")
            seIxF.Focus()
        End If
    End Function

    Private Sub xffaPuntosVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = IdEmpresa
        tID.Text = gvDatos.GetFocusedRowCellValue("IdPuntoVenta")
        teUbicacion.Text = gvDatos.GetFocusedRowCellValue("Ubicacion")
        teResponsable.Text = gvDatos.GetFocusedRowCellValue("Responsable")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        teSerie.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Serie Factura")), "", gvDatos.GetFocusedRowCellValue("Serie Factura"))
        teSeparador.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Separador")), "", gvDatos.GetFocusedRowCellValue("Separador"))
        seLongitud.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Longitud Numeracion")), 0, gvDatos.GetFocusedRowCellValue("Longitud Numeracion"))
        teUltimaFactura.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Ultima Factura")), "", gvDatos.GetFocusedRowCellValue("Ultima Factura"))
        teSerieROC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Serie ROC")), "", gvDatos.GetFocusedRowCellValue("Serie ROC"))
        teSeparadorROC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Separador ROC")), "", gvDatos.GetFocusedRowCellValue("Separador ROC"))
        seLongitudROC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Longitud ROC")), 0, gvDatos.GetFocusedRowCellValue("Longitud ROC"))
        teUltimoROC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Ultimo ROC")), "", gvDatos.GetFocusedRowCellValue("Ultimo ROC"))

        teSerieNC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Serie NC")), "", gvDatos.GetFocusedRowCellValue("Serie NC"))
        teSeparadorNC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Separador NC")), "", gvDatos.GetFocusedRowCellValue("Separador NC"))
        seLongitudNC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Longitud NC")), 0, gvDatos.GetFocusedRowCellValue("Longitud NC"))
        teUltimaNC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Ultima NC")), "", gvDatos.GetFocusedRowCellValue("Ultima NC"))

        teSerieND.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Serie ND")), "", gvDatos.GetFocusedRowCellValue("Serie ND"))
        teSeparadorND.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Separador ND")), "", gvDatos.GetFocusedRowCellValue("Separador ND"))
        seLongitudND.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Longitud ND")), 0, gvDatos.GetFocusedRowCellValue("Longitud ND"))
        teUltimaND.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Ultima ND")), "", gvDatos.GetFocusedRowCellValue("Ultima ND"))

        seIxF.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Items x Factura")), 0, gvDatos.GetFocusedRowCellValue("Items x Factura"))
        teUbicacion.Focus()
        wuiBotones.Buttons(1).Properties.Enabled = True
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teUbicacion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objnPV.spcaPuntoVenta(objePV)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
