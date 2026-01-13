Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfPlantillaElementos
    Dim objnFG As New nFuncionesGenerales
    Dim objnRE As New nmsePlantillaElementos
    Dim objeRE As New emsePlantillaElementos

    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdArchivo,
                                                    IdSeccion, 
                                                    IdElemento,
                                                    Seccion,
                                                    Nombre, 
                                                    Descripcion,
                                                    Ancho,
                                                    Coalesce(Alto,0) As Alto,
                                                    [Posicion X],
                                                    [Posicion Y],
                                                    Visible,
                                                    Activo,
                                                    uc, 
                                                    um, 
                                                    fc, 
                                                    fm 
                                            From msePlantillaElementos Where IdArchivo = {0};", Val(tID.EditValue)), "Seccion")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        'tID.Text = String.Empty
        'tArchivo.Text = String.Empty
        teIdSeccion.EditValue = 0
        glueSeccion.EditValue = -1
        teIdElemento.EditValue = "0"
        teNombreElemento.Text = String.Empty
        teDescripcion.Text = String.Empty
        teAncho.EditValue = "0.00"
        tePX.EditValue = "0.00"
        tePY.EditValue = "0.00"
        teAlto.EditValue = "0.00"
        ceVisible.Checked = False
        ceActiva.Checked = False
    End Sub

    Private Sub xfPlantillaElementos_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.glueSeccion.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeRE.IdArchivo = Val(tID.EditValue)
        objeRE.IdSeccion = glueSeccion.EditValue
        objeRE.IdElemento = Val(teIdElemento.EditValue)
        objeRE.Seccion = glueSeccion.GetSelectedDataRow("Nombre")
        objeRE.Nombre = teNombreElemento.Text
        objeRE.Descripcion = teDescripcion.Text
        objeRE.Ancho = Val(teAncho.EditValue)
        objeRE.Alto = Val(teAlto.EditValue)
        objeRE.PosicionX = Val(tePX.EditValue)
        objeRE.PosicionY = Val(tePY.EditValue)
        objeRE.Visible = ceVisible.Checked
        objeRE.Activo = ceActiva.Checked
        objeRE.Uc = Usuario
        objeRE.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tArchivo.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Reporte", vbOKOnly, "Advertencia")
            tArchivo.Select()
        ElseIf glueSeccion.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar la Sección en la que se va a ubicar el Elemento, por favor verifique", vbOKOnly, "Advertencia")
            glueSeccion.Select()
        ElseIf teNombreElemento.Text = vbNullString Or teNombreElemento.Text = "" Then
            Validar = False
            MsgBox("El Nombre del Elemento no puede ser vacío, por favor verifique", vbOKOnly, "Advertencia")
            teNombreElemento.Select()
        ElseIf teDescripcion.Text = vbNullString Or teDescripcion.Text = "" Then
            Validar = False
            MsgBox("La Descripción del Elemento no puede ser vacío, por favor verifique", vbOKOnly, "Advertencia")
            teDescripcion.Select()
        ElseIf Val(teAncho.EditValue) <= 0 Then
            Validar = False
            MsgBox("El Valor del Ancho del Elemento no puede ser menor o igual a 0, por favor corrija", vbOKOnly, "Advertencia")
            teAncho.Select()
        ElseIf Val(teAlto.EditValue) < 0 Then
            Validar = False
            MsgBox("El Valor del Alto del Elemento no puede ser menor o igual a 0, por favor corrija", vbOKOnly, "Advertencia")
            teAncho.Select()
        ElseIf Val(tePX.EditValue) < 0 Then
            Validar = False
            MsgBox("La Posición X del elemento no puede ser menor a Cero, por favor verifique", vbOKOnly, "Advertencia")
            tePX.Select()
        ElseIf Val(tePY.EditValue) < 0 Then
            Validar = False
            MsgBox("La Posición Y del elemento no puede ser menor a Cero, por favor verifique", vbOKOnly, "Advertencia")
            tePY.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        teIdSeccion.EditValue = gvDatos.GetFocusedRowCellValue("IdSeccion")
        glueSeccion.EditValue = gvDatos.GetFocusedRowCellValue("IdSeccion")
        teIdElemento.EditValue = gvDatos.GetFocusedRowCellValue("IdElemento")
        teNombreElemento.Text = gvDatos.GetFocusedRowCellValue("Nombre")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        teAncho.EditValue = gvDatos.GetFocusedRowCellValue("Ancho")
        teAlto.EditValue = gvDatos.GetFocusedRowCellValue("Alto")
        tePX.EditValue = gvDatos.GetFocusedRowCellValue("Posicion X")
        tePY.EditValue = gvDatos.GetFocusedRowCellValue("Posicion Y")
        ceActiva.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        ceVisible.Checked = gvDatos.GetFocusedRowCellValue("Visible")
        glueSeccion.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdSeccion,
                                                    Nombre,
                                                    Alto,
                                                    Activo,
                                                    uc,
                                                    um,
                                                    fc,
                                                    fm 
                                            From msePlantillaSeccion 
                                            Where Activo = 1 And 
                                            IdArchivo = {0}", Val(tID.EditValue)), "Seccion")
        gluevSeccion.Columns.Clear()
        glueSeccion.Properties.DataSource = ds.Tables(0)
        glueSeccion.Properties.ValueMember = "IdSeccion"
        glueSeccion.Properties.DisplayMember = "Nombre"
        gluevSeccion.OptionsView.ColumnAutoWidth = False
        gluevSeccion.BestFitColumns()
        glueSeccion.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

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
                            objnRE.spmsePlantillaElementos(objeRE)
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
                Case "Borrar"
                    Try
                        Dim ds As New DataSet

                        If MsgBox("¿Esta seguro que desea Borrar este Elemento de la plantilla?", vbYesNo, "Elija una opción") = vbYes Then
                            ds = objnFG.Consultas(String.Format("SELECT	COALESCE(COUNT(*),0)
                                                                FROM caPlantillaROCElementos AS cpr
                                                                WHERE cpr.IdArchivo = {0} AND 
                                                                cpr.IdSeccion = {1} AND 
                                                                cpr.IdElemento = {2}", gvDatos.GetFocusedRowCellValue("IdArchivo"),
                                                                                      gvDatos.GetFocusedRowCellValue("IdSeccion"),
                                                                                      gvDatos.GetFocusedRowCellValue("IdElemento")), "Validacion")
                            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                                MsgBox("No se puede Borrar este elemento porque ya se encuentra en una plantilla asociada a una empresa, por favor verifique", vbOKOnly, "Advertencia")
                            Else
                                objnFG.EjecutarComando(String.Format("DELETE FROM msePlantillaElementos WHERE IdArchivo = {0} AND
                                                                      IdSeccion = {1} AND IdElemento = {2}",
                                                                     gvDatos.GetFocusedRowCellValue("IdArchivo"),
                                                                     gvDatos.GetFocusedRowCellValue("IdSeccion"),
                                                                     gvDatos.GetFocusedRowCellValue("IdElemento")))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            End If

                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(0).Properties.Enabled = True
                        Else
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueSeccion_Popup(sender As Object, e As EventArgs) Handles glueSeccion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
