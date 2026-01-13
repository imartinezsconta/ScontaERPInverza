Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfPlantillaSeccion
    Dim objnFG As New nFuncionesGenerales
    Dim objnRS As New nmsePlantillaSeccion
    Dim objeRS As New emsePlantillaSeccion

    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdArchivo,
                                                    IdSeccion, 
                                                    Nombre, 
                                                    Alto, 
                                                    Activo,
                                                    uc, 
                                                    um, 
                                                    fc, 
                                                    fm 
                                            from msePlantillaSeccion Where IdArchivo = {0};", Val(tID.EditValue)), "Seccion")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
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
        'tID.Text = String.Empty
        'tArchivo.Text = String.Empty
        teIdSeccion.EditValue = 0
        teSeccion.Text = String.Empty
        teAlto.EditValue = "0.00"
        ceActiva.Checked = False
    End Sub

    Private Sub xfPlantillaSeccion_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeRS.IdArchivo = Val(tID.EditValue)
        objeRS.IdSeccion = IIf(teIdSeccion.Text = String.Empty, 0, Val(teIdSeccion.EditValue))
        objeRS.Nombre = teSeccion.Text
        objeRS.Alto = Val(teAlto.EditValue)
        objeRS.Activo = True
        objeRS.Uc = Usuario
        objeRS.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tArchivo.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Reporte", vbOKOnly, "Advertencia")
            tArchivo.Focus()
        ElseIf teSeccion.Text = "" Or teSeccion.Text = vbNullString Then
            Validar = False
            MsgBox("El Nombre de la Sección no debe ser un campo vacío, digite un valor adecuado para poder continuar", vbOKOnly, "Advertencia")
            teSeccion.Focus()
        ElseIf Val(teAlto.EditValue) <= 0 Then
            Validar = False
            MsgBox("El Alto de la sección no puede ser menor o igual a Cero, por favor verifique", vbOKOnly, "Advertencia")
            teAlto.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        'tID.Text = gvDatos.GetFocusedRowCellValue("IdArchivo")
        'tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
        teIdSeccion.EditValue = gvDatos.GetFocusedRowCellValue("IdSeccion")
        teSeccion.EditValue = gvDatos.GetFocusedRowCellValue("Nombre")
        ceActiva.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        teAlto.EditValue = gvDatos.GetFocusedRowCellValue("Alto")
        teSeccion.Focus()
    End Sub

    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet
    '    Dim ffi As FontFamily
    '    Dim sfc As System.Drawing.Text.FontCollection
    '    sfc = New System.Drawing.Text.InstalledFontCollection

    '    For Each ffi In sfc.Families
    '        cbTipoLetra.Properties.Items.Add(ffi.Name)
    '    Next

    '    ds = objnFG.Consultas(String.Format("Select id_modulo,descripcion,Activo,uc,um,fc,fm From mseModulos Where Activo = 1"), "Modulos")
    '    gluevModulos.Columns.Clear()
    '    glueModulos.Properties.DataSource = ds.Tables(0)
    '    glueModulos.Properties.ValueMember = "id_modulo"
    '    glueModulos.Properties.DisplayMember = "descripcion"
    '    gluevModulos.OptionsView.ColumnAutoWidth = False
    '    gluevModulos.BestFitColumns()
    '    glueModulos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tArchivo.Focus()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnRS.spmsePlantillaSeccion(objeRS)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(0).Properties.Enabled = True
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
