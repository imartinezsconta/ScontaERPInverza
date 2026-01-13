Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xffaClasificacionClientes
    Dim objnFG As New nFuncionesGenerales
    Dim objnTF As New nfaClasificacionClientes
    Dim objeTF As New efaClasificacionClientes

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdClasificacion, 
                                                    Q1.Rubro, 
                                                    Q1.Activo,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From faClasificacionClientes As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "TF")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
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
        ceActivo.Checked = False
    End Sub

    Private Sub xffaClasificacionClientes_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTF.IdEmpresa = IdEmpresa
        objeTF.IdClasificacion = IIf(tID.Text = String.Empty, "0", Val(tID.EditValue))
        objeTF.Rubro = tDescripcion.Text
        objeTF.Uc = Usuario
        objeTF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El Rubro de la Clasificación no puede ser vacío", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdClasificacion")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Rubro")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        tID.Select()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tID.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTF.dfaClasificacionClientes(objeTF)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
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
