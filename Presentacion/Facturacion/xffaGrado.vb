Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xffaGrado
    Dim objnFG As New nFuncionesGenerales
    Dim objnG As New nfaGrado
    Dim objeG As New efaGrado

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.*
                                            From faGrado As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "NA")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
    End Sub

    Private Sub xffaGrado_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeG.IdEmpresa = IdEmpresa
        objeG.IdGrado = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeG.Descripcion = tDescripcion.Text
        objeG.Uc = Usuario
        objeG.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la descripción del Grado para poder continuar", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdGrado")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        tDescripcion.Select()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnG.spfaGrado(objeG)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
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
