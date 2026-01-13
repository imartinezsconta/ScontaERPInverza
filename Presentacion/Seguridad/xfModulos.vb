Imports Entidades
Imports Negocio

Public Class xfModulos
    Dim objnFG As New nFuncionesGenerales
    Dim objnModulos As New nModulos
    Dim objeModulos As New cModulos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select * From mseModulos", "Modulos")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        teIdModulo.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub xfModulos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        teDescripcion.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeModulos.IdModulo = IIf(teIdModulo.Text = vbNullString, 0, Val(teIdModulo.EditValue.ToString))
        objeModulos.Descripcion = teDescripcion.Text
        objeModulos.Activo = ceActivo.Checked
        objeModulos.Uc = Usuario
        objeModulos.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "El campo Descripción no puede ser vacío, por favor verifique e ingrese un valor adecuado")
            teDescripcion.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            objnModulos.spModulos(objeModulos)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Limpiar()
        Habilitar(False)
        teIdModulo.Text = gvRegistros.GetFocusedRowCellValue("id_modulo")
        teDescripcion.Text = gvRegistros.GetFocusedRowCellValue("descripcion")
        ceActivo.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("activo")), False, gvRegistros.GetFocusedRowCellValue("activo"))
        teDescripcion.Focus()
    End Sub
End Class