Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfPlantilla
    Dim objnFG As New nFuncionesGenerales
    Dim objnR As New nmsePlantilla
    Dim objeR As New emsePlantilla

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            gvDatos.Columns.Clear()
            gvSeccion.Columns.Clear()
            objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo,
                                                              IdModulo, 
                                                              Archivo, 
                                                              Papel, 
                                                              Orientacion,
                                                              Letra,
                                                              Voucher,
                                                              uc, 
                                                              um, 
                                                              fc, 
                                                              fm 
                                                      from msePlantilla;", IdEmpresa, ModuloAccesado), "Plantilla")

            If ds.Tables(0).Rows.Count > 0 Then
                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, IdSeccion, Nombre, Alto From msePlantillaSeccion"), "PlantillaSeccion")
                ds.Relations.Add("Secciones", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaSeccion").Columns("IdArchivo"), False)
                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, IdSeccion, IdElemento, Seccion, Nombre, Descripcion, Ancho, [Posicion X], [Posicion Y], Visible, Activo From msePlantillaElementos"), "PlantillaElementos")
                ds.Relations.Add("Elementos", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaElementos").Columns("IdArchivo"), False)
                gcDatos.DataSource = ds.Tables("Plantilla")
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
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tArchivo.Text = String.Empty
        glueModulos.EditValue = -1
        cbOrientacion.EditValue = String.Empty
        cbTipoLetra.EditValue = String.Empty
        ceVoucher.Checked = False
        cbTipoPapel.EditValue = ""
    End Sub

    Private Sub xfPlantilla_Load(sender As Object, e As EventArgs) Handles Me.Load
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
        objeR.IdArchivo = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeR.IdModulo = glueModulos.EditValue
        objeR.Archivo = tArchivo.Text
        objeR.Papel = cbTipoPapel.EditValue
        objeR.Orientacion = cbOrientacion.EditValue
        objeR.Letra = cbTipoLetra.EditValue
        objeR.Voucher = ceVoucher.Checked
        objeR.Uc = Usuario
        objeR.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tArchivo.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Reporte", vbOKOnly, "Advertencia")
            tArchivo.Focus()
        ElseIf glueModulos.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir el Módulo al que pertenece el Reporte para poder continuar", vbOKOnly, "Advertencia")
            glueModulos.Focus()
        ElseIf cbTipoPapel.EditValue = "" Or cbTipoPapel.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Papel para el Reporte", vbOKOnly, "Advertencia")
            cbTipoPapel.Focus()
        ElseIf cbOrientacion.EditValue = "" Or cbOrientacion.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar la Orientación del Reporte", vbOKOnly, "Advertencia")
            cbOrientacion.Focus()
        ElseIf cbTipoLetra.EditValue = "" Or cbTipoLetra.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Letra del Reporte", vbOKOnly, "Advertencia")
            cbTipoLetra.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdArchivo")
        tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
        glueModulos.EditValue = gvDatos.GetFocusedRowCellValue("IdModulo")
        ceVoucher.Checked = gvDatos.GetFocusedRowCellValue("Voucher")
        cbTipoPapel.EditValue = gvDatos.GetFocusedRowCellValue("Papel")
        cbOrientacion.EditValue = gvDatos.GetFocusedRowCellValue("Orientacion")
        cbTipoLetra.EditValue = gvDatos.GetFocusedRowCellValue("Letra")
        tArchivo.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet
        Dim ffi As FontFamily
        Dim sfc As System.Drawing.Text.FontCollection
        sfc = New System.Drawing.Text.InstalledFontCollection

        For Each ffi In sfc.Families
            cbTipoLetra.Properties.Items.Add(ffi.Name)
        Next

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
                    tArchivo.Focus()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnR.spmsePlantilla(objeR)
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
                Case "Secciones"
                    Dim fPS As New xfPlantillaSeccion
                    fPS.tID.EditValue = gvDatos.GetFocusedRowCellValue("IdArchivo")
                    fPS.tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
                    fPS.CargarDatos()
                    fPS.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Elementos"
                    Dim ds As New DataSet
                    Dim fPE As New xfPlantillaElementos

                    ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0) From msePlantillaSeccion Where Activo = 1 And IdArchivo = {0}", gvDatos.GetFocusedRowCellValue("IdArchivo")), "Secciones")
                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        fPE.tID.EditValue = gvDatos.GetFocusedRowCellValue("IdArchivo")
                        fPE.tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
                        fPE.CargarDatos()
                        fPE.ShowDialog()
                        CargarAuxiliares()
                        CargarDatos()
                    Else
                        MsgBox("No hay ninguna Sección grabada, por favor ingrese las Secciones para poder continuar", vbOKOnly, "Advertencia")
                    End If
                Case "Distribuir"
                    objnFG.EjecutarComando(String.Format("Execute spDistribuirPlantillaReportes {0}", Usuario))
                    MsgBox("Distribución y Actualización de Plantilla Exitoso", vbOKOnly, "Felicidades")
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
