Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfZonaGeografica
    Dim objnFG As New nFuncionesGenerales
    Dim objnTF As New nfaZonaGeografica
    Dim objeTF As New efaZonaGeografica

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,                                                   
                                                    Q3.[razon_social],
                                                    Q1.IdZonaGeografica,
                                                    Q1.ZonaGeografica,
                                                    Q1.Descripcion,                                               
                                                    Q1.Activo,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From    faZonaGeografica As Q1                                              
                                            INNER JOIN mseEmpresas AS Q3 ON Q3.id_empresa = Q1.id_empresa
                                               Where   Q1.id_empresa = {0}", IdEmpresa), "ZonasGeografica")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Visible = False
        gvDatos.Columns.Item("razon_social").Visible = False
        gvDatos.Columns.Item("Activo").Visible = False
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
        tIDZonaGeografica.Text = "0"
        tIDZonaGeografica.Enabled = False
        tZonaGrafica.Text = String.Empty
        mdescripcion.Text = String.Empty
        ChkEstado.Checked = False
    End Sub

    Private Sub xfZonaGeografica_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTF.IdEmpresa = IdEmpresa
        objeTF.IdZonaGeografica = IIf(tIDZonaGeografica.Text = String.Empty, 0, Val(tIDZonaGeografica.EditValue))
        objeTF.ZonaGeografica = tZonaGrafica.Text
        objeTF.Descripcion = mdescripcion.Text
        If ChkEstado.Checked = True Then
            objeTF.Activo = True
        Else
            objeTF.Activo = False
        End If
        objeTF.Uc = Usuario
        objeTF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tZonaGrafica.Text = vbNullString Then
            Validar = False
            MsgBox("La zona grafica no puede ser vacío", vbOKOnly, "Advertencia")
            tZonaGrafica.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        tRS.Text = gvDatos.GetFocusedRowCellValue("razon_social")
        tIDZonaGeografica.Text = gvDatos.GetFocusedRowCellValue("IdZonaGeografica")
        tZonaGrafica.Text = gvDatos.GetFocusedRowCellValue("ZonaGeografica")
        mdescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ChkEstado.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        tIDZonaGeografica.Enabled = False
        tZonaGrafica.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tZonaGrafica.Focus()
                    tEmpresa.Text = IdEmpresa
                    tIDZonaGeografica.EditValue = "0"
                    tRS.Text = RazonSocial
                    ChkEstado.Checked = True
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTF.acZonaGeografica(objeTF)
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

    Private Sub glueArchivo_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
