Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfFirmas
    Dim objnFG As New nFuncionesGenerales
    Dim objnF As New nmseFirmas
    Dim objeF As New emseFirmas

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            gvDatos.Columns.Clear()
            gvSeccion.Columns.Clear()
            objnFG.ConsultaEspecial(ds, String.Format("Select IdFirma,
                                                              IdModulo, 
                                                              [Elaborado Por], 
                                                              [Elaborado Cargo], 
                                                              [Revisado Por],
                                                              [Revisado Cargo],
                                                              [Autorizado Por],
                                                              [Autorizado Cargo],
                                                              uc, 
                                                              um, 
                                                              fc, 
                                                              fm 
                                                      From mseFirmas Where id_empresa = {0};", IdEmpresa), "Firmas")

            If ds.Tables(0).Rows.Count > 0 Then
                'objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, IdSeccion, Nombre, Alto From msePlantillaSeccion"), "PlantillaSeccion")
                'ds.Relations.Add("Secciones", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaSeccion").Columns("IdArchivo"), False)
                'objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, IdSeccion, IdElemento, Seccion, Nombre, Descripcion, Ancho, [Posicion X], [Posicion Y], Visible, Activo From msePlantillaElementos"), "PlantillaElementos")
                'ds.Relations.Add("Elementos", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaElementos").Columns("IdArchivo"), False)
                gcDatos.DataSource = ds.Tables("Firmas")
                gvDatos.OptionsView.ColumnAutoWidth = False
                gvSeccion.OptionsView.ColumnAutoWidth = False
            End If

            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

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
        tID.Text = String.Empty
        tEP.Text = String.Empty
        tEC.Text = String.Empty
        tRP.Text = String.Empty
        tRC.Text = String.Empty
        tAP.Text = String.Empty
        tAC.Text = String.Empty
        glueModulos.EditValue = -1
    End Sub

    Private Sub xfFirmas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.glueModulos.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeF.IdEmpresa = IdEmpresa
        objeF.IdFirma = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeF.IdModulo = glueModulos.EditValue
        objeF.ElaboradoPor = tEP.Text
        objeF.ElaboradoCargo = tEC.Text
        objeF.RevisadoPor = tRP.Text
        objeF.RevisadoCargo = tRC.Text
        objeF.AutorizadoPor = tAP.Text
        objeF.AutorizadoCargo = tAC.Text
        objeF.Uc = Usuario
        objeF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tEP.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del encargado en la firma", vbOKOnly, "Advertencia")
            tEP.Select()
        ElseIf glueModulos.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir el Módulo al que pertenece la Firma para poder continuar", vbOKOnly, "Advertencia")
            glueModulos.Select()
            'ElseIf tEC.Text = vbNullString Then
            '    Validar = False
            '    MsgBox("El Campo Elaborado Cargo no puede ser vacío", vbOKOnly, "Advertencia")
            '    tEC.Select()
            'ElseIf tRP.Text = vbNullString Then
            '    Validar = False
            '    MsgBox("El Campo Revisado Por no puede ser vacío", vbOKOnly, "Advertencia")
            '    tRP.Select()
            'ElseIf tRC.Text = vbNullString Then
            '    Validar = False
            '    MsgBox("El Campo Revisado Cargo no puede ser vacío", vbOKOnly, "Advertencia")
            '    tRP.Select()
        ElseIf tAP.Text = vbNullString Then
            Validar = False
            MsgBox("El Campo Autorizado Por no puede ser vacío", vbOKOnly, "Advertencia")
            tAP.Select()
            'ElseIf tAC.Text = vbNullString Then
            '    Validar = False
            '    MsgBox("El Campo Autorizado Cargo no puede ser vacío", vbOKOnly, "Advertencia")
            '    tAC.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdFirma")
        glueModulos.EditValue = gvDatos.GetFocusedRowCellValue("IdModulo")
        tEP.Text = gvDatos.GetFocusedRowCellValue("Elaborado Por")
        tEC.Text = gvDatos.GetFocusedRowCellValue("Elaborado Cargo")
        tRP.Text = gvDatos.GetFocusedRowCellValue("Revisado Por")
        tRC.Text = gvDatos.GetFocusedRowCellValue("Revisado Cargo")
        tAP.Text = gvDatos.GetFocusedRowCellValue("Autorizado Por")
        tAC.Text = gvDatos.GetFocusedRowCellValue("Autorizado Cargo")
        tEP.Select()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet
        'Dim ffi As FontFamily
        'Dim sfc As System.Drawing.Text.FontCollection
        'sfc = New System.Drawing.Text.InstalledFontCollection

        'For Each ffi In sfc.Families
        '    cbTipoLetra.Properties.Items.Add(ffi.Name)
        'Next

        ds = objnFG.Consultas(String.Format("Select id_modulo,descripcion,Activo,uc,um,fc,fm From mseModulos Where Activo = 1"), "Modulos")
        gluevModulos.Columns.Clear()
        glueModulos.Properties.DataSource = ds.Tables(0)
        glueModulos.Properties.ValueMember = "id_modulo"
        glueModulos.Properties.DisplayMember = "descripcion"
        gluevModulos.OptionsView.ColumnAutoWidth = False
        gluevModulos.BestFitColumns()
        glueModulos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    glueModulos.Select()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnF.dspmseFirmas(objeF)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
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

    Private Sub glueModulos_Popup(sender As Object, e As EventArgs) Handles glueModulos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
