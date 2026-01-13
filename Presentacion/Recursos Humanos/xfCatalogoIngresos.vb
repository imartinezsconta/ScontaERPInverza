Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xfCatalogoIngresos
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegIngresos As New N_Ingresos
    Dim objEntIngresos As New E_Ingresos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhIngresos Where id_empresa = {0}", IdEmpresa), "Ingresos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdIngreso").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 300
        gvDatos.Columns.Item("Activo").Width = 60
        gvDatos.Columns.Item("Sujeto INSS").Width = 50
        gvDatos.Columns.Item("Sujeto IR").Width = 50
        gvDatos.Columns.Item("Sujeto Aguinaldo").Width = 50
        gvDatos.Columns.Item("AP").Width = 50
        gvDatos.Columns.Item("Proporcion").Width = 80
        gvDatos.Columns.Item("Resta Dias Trabajados").Width = 120
        gvDatos.Columns.Item("Clasificacion").Width = 120
        gvDatos.Columns.Item("Excluir Salario Promedio").Width = 120
        gvDatos.Columns.Item("Acumula Vacaciones").Width = 120
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdIngreso.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceAplicada.Checked = False
        ceSujetoINSS.Checked = False
        ceSujetoIR.Checked = False
        ceAAP.Checked = False
        teProporcion.Text = String.Empty
        cbeClasificacion.Text = String.Empty
        ceExcluirSalarioProm.Checked = False
        ceAcumulaVacaciones.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objEntIngresos.IdEmpresa = IdEmpresa
        objEntIngresos.IdIngreso = IIf(Val(teIdIngreso.Text) = 0, 0, Val(teIdIngreso.Text))
        objEntIngresos.Descripcion = teDescripcion.Text
        objEntIngresos.Activo = ceAplicada.Checked
        objEntIngresos.SujetoINSS = ceSujetoINSS.Checked
        objEntIngresos.SujetoIR = ceSujetoIR.Checked
        objEntIngresos.SujetoAguinaldo = ceSujetoAguinaldo.Checked
        objEntIngresos.AP = ceAAP.Checked
        objEntIngresos.Proporcion = IIf(teProporcion.Text = vbNullString, 0, Val(teProporcion.Text))
        objEntIngresos.RestaDiasTrabajados = ceRDT.Checked
        objEntIngresos.Clasificacion = cbeClasificacion.Text
        objEntIngresos.ExcluirSalarioProm = ceExcluirSalarioProm.Checked
        objEntIngresos.AcumulaVacaciones = ceAcumulaVacaciones.Checked
        objEntIngresos.Uc = Usuario
        objEntIngresos.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf cbeClasificacion.Text = String.Empty Or cbeClasificacion.Text = "" Then
            Validar = False
            MsgBox("Debe seleccionar la Clasificación del Tipo de Deducción", vbOKOnly, "Advertencia")
            cbeClasificacion.Focus()
        End If
    End Function

    Private Sub xfCatalogoIngresos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            Habilitar(True)
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdIngreso.Text = gvDatos.GetFocusedRowCellValue("IdIngreso")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceAplicada.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        ceSujetoINSS.Checked = gvDatos.GetFocusedRowCellValue("Sujeto INSS")
        ceSujetoIR.Checked = gvDatos.GetFocusedRowCellValue("Sujeto IR")
        ceAAP.Checked = gvDatos.GetFocusedRowCellValue("AP")
        teProporcion.Text = gvDatos.GetFocusedRowCellValue("Proporcion")
        ceRDT.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Resta Dias Trabajados")), False, gvDatos.GetFocusedRowCellValue("Resta Dias Trabajados"))
        ceSujetoAguinaldo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Sujeto Aguinaldo")), False, gvDatos.GetFocusedRowCellValue("Sujeto Aguinaldo"))
        cbeClasificacion.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Clasificacion")), "", gvDatos.GetFocusedRowCellValue("Clasificacion"))
        ceExcluirSalarioProm.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Excluir Salario Promedio")), False, gvDatos.GetFocusedRowCellValue("Excluir Salario Promedio"))
        ceAcumulaVacaciones.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Acumula Vacaciones")), False, gvDatos.GetFocusedRowCellValue("Acumula Vacaciones"))
        teDescripcion.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegIngresos.abIngresos(objEntIngresos)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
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
