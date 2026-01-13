Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils
Imports DevExpress.XtraEditors

Public Class xfdhHojaNoAccidentes
    Dim objNegFG As New nFuncionesGenerales
    Dim objNHNA As New ndhHojaNoAccidentes
    Dim objEHNA As New edhHojaNoAccidentes

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select Q1.*,
                                                      Q2.Descripcion As Departamento, 
                                                      Q3.Descripcion As Municipio
                                               From dhHojaNoAccidentes As Q1
                                               Inner Join mseDepartamento As Q2 ON Q1.IdDepartamento = Q2.IdDepartamento
                                               Inner Join mseMunicipio As Q3 ON Q1.IdMunicipio = Q3.IdMunicipio And Q1.IdDepartamento = Q3.IdDepartamento
                                               Where Q1.id_empresa = {0}", IdEmpresa), "HNA")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.Columns.Item("id_empresa").Width = 50
            gvDatos.Columns.Item("IdHojaNoAccidentes").Width = 50
            gvDatos.Columns.Item("Mes").Width = 50
            gvDatos.Columns.Item("Año").Width = 50
            gvDatos.Columns.Item("Fecha").Width = 80
            gvDatos.Columns.Item("Codigo Empresa").Width = 50
            gvDatos.Columns.Item("Razon Social").Width = 300
            gvDatos.Columns.Item("Direccion").Width = 400
            gvDatos.Columns.Item("Trabajadores").Width = 80
            gvDatos.Columns.Item("Trabajadoras").Width = 80
            gvDatos.Columns.Item("Departamento").Width = 120
            gvDatos.Columns.Item("Municipio").Width = 120
            gvDatos.Columns.Item("Representante Legal").Width = 300
            gvDatos.Columns.Item("Cargo Empresa").Width = 300
            gvDatos.Columns.Item("uc").Width = 60
            gvDatos.Columns.Item("um").Width = 60
            gvDatos.Columns.Item("fc").Width = 60
            gvDatos.Columns.Item("fm").Width = 60
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdHNA.EditValue = 0
        teMes.EditValue = 0
        teAno.EditValue = 0
        teCE.Text = String.Empty
        teRS.Text = String.Empty
        teDireccion.Text = String.Empty
        teTrabajadores.EditValue = 0
        teTrabajadoras.EditValue = 0
        glueDepartameno.EditValue = -1
        glueMunicipio.EditValue = -1
        teRepresentanteLegal.Text = String.Empty
        teCargoEmpresa.Text = String.Empty
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select   *
                                               From mseDepartamento"), "Departamento")
            gluevDepartamento.Columns.Clear()
            glueDepartameno.Properties.DataSource = ds.Tables(0)
            glueDepartameno.Properties.ValueMember = "IdDepartamento"
            glueDepartameno.Properties.DisplayMember = "Descripcion"
            gluevDepartamento.OptionsView.ColumnAutoWidth = False
            gluevDepartamento.BestFitColumns()
            glueDepartameno.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ControlesObjeto()
        objEHNA.IdEmpresa = IdEmpresa
        objEHNA.IdHojaNA = IIf(Val(teIdHNA.Text) = 0, 0, Val(teIdHNA.Text))
        objEHNA.Mes = Val(teMes.EditValue)
        objEHNA.Ano = Val(teAno.EditValue)
        objEHNA.Fecha = deFecha.EditValue
        objEHNA.CodigoEmpresa = teCE.Text
        objEHNA.RazonSocial = teRS.Text
        objEHNA.Direccion = teDireccion.Text
        objEHNA.Trabajadores = Val(teTrabajadores.EditValue)
        objEHNA.Trabajadoras = Val(teTrabajadoras.EditValue)
        objEHNA.IdDepartamento = glueDepartameno.EditValue
        objEHNA.IdMunicipio = glueMunicipio.EditValue
        objEHNA.RepresentanteLegal = teRepresentanteLegal.Text
        objEHNA.CargoEmpresa = teCargoEmpresa.Text
        objEHNA.Uc = Usuario
        objEHNA.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teCE.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Código de Empresa no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teCE.Focus()
        ElseIf glueDepartameno.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Departamento para poder continuar", vbOKOnly, "Advertencia")
            glueDepartameno.Focus()
        ElseIf glueMunicipio.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Municipio para poder continuar", vbOKOnly, "Advertencia")
            glueMunicipio.Focus()
        ElseIf teCargoEmpresa.Text = vbNullString Then
            Validar = False
            MsgBox("El cargo del representante legal en la empresa no puede ser vacío", vbOKOnly, "Advertencia")
            teCargoEmpresa.Focus()
        End If
    End Function

    Private Sub xfdhHojaNoAccidentes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            Habilitar(True)
            Limpiar()
            CargarAuxiliares()

            With Me.glueDepartameno.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueMunicipio.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        teIdHNA.Text = gvDatos.GetFocusedRowCellValue("IdHojaNoAccidentes")
        deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
        teCE.Text = gvDatos.GetFocusedRowCellValue("Codigo Empresa")
        teRS.Text = gvDatos.GetFocusedRowCellValue("Razon Social")
        teDireccion.Text = gvDatos.GetFocusedRowCellValue("Direccion")
        teTrabajadores.EditValue = gvDatos.GetFocusedRowCellValue("Trabajadores")
        teTrabajadoras.EditValue = gvDatos.GetFocusedRowCellValue("Trabajadoras")
        glueDepartameno.EditValue = gvDatos.GetFocusedRowCellValue("IdDepartamento")
        glueMunicipio.EditValue = gvDatos.GetFocusedRowCellValue("IdMunicipio")
        teRepresentanteLegal.Text = gvDatos.GetFocusedRowCellValue("Representante Legal")
        teCargoEmpresa.Text = gvDatos.GetFocusedRowCellValue("Cargo Empresa")
        deFecha.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim Texto As String = String.Empty

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Dim ds As New DataSet

                    ds = objNegFG.Consultas(String.Format("Select razon_social,direccion,gerente_general From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Empresa")
                    Habilitar(False)
                    Limpiar()
                    deFecha.Focus()
                    teRS.Text = RazonSocial
                    teCargoEmpresa.Text = "REPRESENTANTE LEGAL"
                    teDireccion.Text = ds.Tables(0).Rows(0).Item(1)
                    teRepresentanteLegal.Text = ds.Tables(0).Rows(0).Item(2)
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNHNA.spdhHojaNoAccidentes(objEHNA)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(35, 35, 35, 35)

                    Dim Informe = New xrHojaNoAccidentes
                    Dim dt As New DataSet

                    Texto = Informe.XrRichText1.Rtf

                    'If dt.Tables(0).Rows.Count > 0 Then
                    Dim Reporte As New xfReportes

                    Texto = Replace(Texto, "[Codigo Empresa]", "")
                    Texto = Replace(Texto, "[Razon Social]", gvDatos.GetFocusedRowCellValue("Razon Social"))
                    Texto = Replace(Texto, "[Direccion]", gvDatos.GetFocusedRowCellValue("Direccion"))
                    Texto = Replace(Texto, "[Mes]", gvDatos.GetFocusedRowCellValue("Mes"))
                    Texto = Replace(Texto, "[Ano]", gvDatos.GetFocusedRowCellValue("Año"))
                    Texto = Replace(Texto, "[Trabajadores]", gvDatos.GetFocusedRowCellValue("Trabajadores"))
                    Texto = Replace(Texto, "[Trabajadoras]", gvDatos.GetFocusedRowCellValue("Trabajadoras"))
                    Texto = Replace(Texto, "[Total T]", gvDatos.GetFocusedRowCellValue("Trabajadores") + gvDatos.GetFocusedRowCellValue("Trabajadoras"))
                    Texto = Replace(Texto, "[Departamento]", gvDatos.GetFocusedRowCellValue("Departamento"))
                    Texto = Replace(Texto, "[Municipio]", gvDatos.GetFocusedRowCellValue("Municipio"))
                    Texto = Replace(Texto, "[Nombre Completo]", gvDatos.GetFocusedRowCellValue("Representante Legal"))
                    Texto = Replace(Texto, "[Cargo Empresa]", gvDatos.GetFocusedRowCellValue("Cargo Empresa"))
                    Texto = Replace(Texto, "[Fecha]", gvDatos.GetFocusedRowCellValue("Fecha"))


                    Informe.XrRichText1.Rtf = Texto

                    Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                    'Else
                    '    DialogodeEspera.Close()
                    '    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    'End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        teMes.EditValue = Month(deFecha.EditValue)
        teAno.EditValue = Year(deFecha.EditValue)
    End Sub

    Private Sub glueDepartameno_EditValueChanged(sender As Object, e As EventArgs) Handles glueDepartameno.EditValueChanged
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select   *
                                               From mseMunicipio
                                               Where IdDepartamento = {0}", glueDepartameno.EditValue), "Departamento")
            gluevMunicipio.Columns.Clear()
            glueMunicipio.Properties.DataSource = ds.Tables(0)
            glueMunicipio.Properties.ValueMember = "IdMunicipio"
            glueMunicipio.Properties.DisplayMember = "Descripcion"
            gluevMunicipio.OptionsView.ColumnAutoWidth = False
            gluevMunicipio.BestFitColumns()
            glueMunicipio.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueDepartameno_Popup(sender As Object, e As EventArgs) Handles glueDepartameno.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueMunicipio_Popup(sender As Object, e As EventArgs) Handles glueMunicipio.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
