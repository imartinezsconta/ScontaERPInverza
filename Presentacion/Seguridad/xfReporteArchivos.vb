Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfReporteArchivos
    Dim objnFG As New nFuncionesGenerales
    Dim objnRA As New nReporteArchivos
    Dim objeRA As New eReporteArchivos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdArchivo, Q1.Modulo, Q2.descripcion As [Nombre Modulo], Q1.Archivo, " &
                                            "Q1.uc, Q1.um, Q1.fc, Q1.fm " &
                                            "from mseReporteArchivos As Q1 " &
                                            "Inner Join mseModulos As Q2 On Q1.Modulo = Q2.id_modulo " &
                                            "Where Q1.id_empresa = {0}", IdEmpresa), "RA")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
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
        tID.Text = String.Empty
        tRazonSocial.Text = String.Empty
        gluePV.EditValue = -1
    End Sub

    Private Sub xffaVendedores_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.gluePV.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeRA.IdEmpresa = IdEmpresa
        objeRA.IdArchivo = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeRA.Modulo = gluePV.EditValue
        objeRA.Archivo = tRazonSocial.Text
        objeRA.Uc = Usuario
        objeRA.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRazonSocial.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Archivo", vbOKOnly, "Advertencia")
            tRazonSocial.Focus()
        ElseIf gluePV.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir el Módulo para poder continuar", vbOKOnly, "Advertencia")
            gluePV.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdArchivo")
        tRazonSocial.Text = gvDatos.GetFocusedRowCellValue("Archivo")
        gluePV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Modulo")), -1, gvDatos.GetFocusedRowCellValue("Modulo"))
        tRazonSocial.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select id_modulo,descripcion,activo,uc,um,fc,fm From mseModulos Where activo = 1", IdEmpresa), "Modulos")
        gluevPV.Columns.Clear()
        gluePV.Properties.DataSource = ds.Tables(0)
        gluePV.Properties.ValueMember = "id_modulo"
        gluePV.Properties.DisplayMember = "descripcion"
        gluevPV.OptionsView.ColumnAutoWidth = False
        gluevPV.BestFitColumns()
        gluePV.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                    tRazonSocial.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnRA.spReporteArchivos(objeRA)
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

    Private Sub gluePV_Paint(sender As Object, e As PaintEventArgs) Handles gluePV.Paint
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
