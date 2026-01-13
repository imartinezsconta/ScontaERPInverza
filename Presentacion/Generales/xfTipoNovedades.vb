Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfTipoNovedades
    Dim objnFG As New nFuncionesGenerales
    Dim objnTF As New nmseTipoNovedad
    Dim objeTF As New emseTipoNovedad

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.TipoNovedad, 
                                                    Q1.Descripcion, 
                                                    Q1.Activa,
                                                    Convert(Bit,Coalesce(Q1.Alta,0)) As Alta,
                                                    Convert(Bit,Coalesce(Q1.Baja,0)) As Baja,
                                                    Convert(Bit,Coalesce(Q1.Normal,0)) As Normal,
                                                    Convert(Bit,Coalesce(Q1.Salida,0)) As Salida,
                                                    Convert(Bit,Coalesce(Q1.Subsidio,0)) As Subsidio,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From mseTipoNovedad As Q1;"), "TF")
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
        ceAlta.Checked = False
        ceBaja.Checked = False
        ceNormal.Checked = False
        ceSalida.Checked = False
        ceSubsidio.Checked = False
    End Sub

    Private Sub xfTipoNovedades_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTF.TipoNovedad = IIf(tID.Text = String.Empty, "", tID.EditValue)
        objeTF.Descripcion = tDescripcion.Text
        objeTF.Activa = ceActivo.Checked
        objeTF.Alta = ceAlta.Checked
        objeTF.Baja = ceBaja.Checked
        objeTF.Normal = ceNormal.Checked
        objeTF.Salida = ceSalida.Checked
        objeTF.Subsidio = ceSubsidio.Checked
        objeTF.Uc = Usuario
        objeTF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El Rubro de la Clasificación no puede ser vacío", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf tID.EditValue = "" Or tID.EditValue = String.Empty Then
            Validar = False
            MsgBox("Debe de especificar el Id del Tipo de Novedad para continaur", vbOKOnly, "Advertencia")
            tID.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("TipoNovedad")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activa")
        ceAlta.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Alta")), False, gvDatos.GetFocusedRowCellValue("Alta"))
        ceBaja.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Baja")), False, gvDatos.GetFocusedRowCellValue("Baja"))
        ceNormal.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Normal")), False, gvDatos.GetFocusedRowCellValue("Normal"))
        ceSalida.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Salida")), False, gvDatos.GetFocusedRowCellValue("Salida"))
        ceSubsidio.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Subsidio")), False, gvDatos.GetFocusedRowCellValue("Subsidio"))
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
                            objnTF.spmseTipoNovedad(objeTF)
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
