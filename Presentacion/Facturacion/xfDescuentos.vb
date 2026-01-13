Imports Entidades
Imports Negocio

Public Class xfDescuentos
    Dim objnFG As New nFuncionesGenerales
    Dim objnDes As New nfaDescuentos
    Dim objeDes As New efaDescuentos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdDescuento, 
                                                    Descripcion, 
                                                    Porcentaje, 
                                                    Coalesce(Activo,'0') As Activo, 
                                                    uc, 
                                                    um, 
                                                    fc, 
                                                    fm 
                                            From faDescuentos Where id_empresa = {0}", IdEmpresa), "Descuentos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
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
        tID.Text = String.Empty
        teDescripcion.Text = String.Empty
        tePorcentaje.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub xfClientesRentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        Habilitar(True)
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub CargarObjeto()
        objeDes.IdEmpresa = IdEmpresa
        objeDes.IdDescuento = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeDes.Descripcion = teDescripcion.Text
        objeDes.Porcentaje = IIf(tePorcentaje.Text = String.Empty, 0, Val(tePorcentaje.EditValue))
        objeDes.Activo = ceActivo.Checked
        objeDes.Uc = Usuario
        objeDes.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre de la Razon Social del Proveedor", vbOKOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf Val(tePorcentaje.EditValue) < 0 Then
            Validar = False
            MsgBox("El Porcentaje asignado al Descuento no puede ser vacío o menor que 0, por favor verifique", vbOKOnly, "Advertencia")
            tePorcentaje.Focus()
        End If
    End Function

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        teDescripcion.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnDes.spfaDescuentos(objeDes)
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdDescuento")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        tePorcentaje.Text = gvDatos.GetFocusedRowCellValue("Porcentaje")
        ceActivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activo")), False, gvDatos.GetFocusedRowCellValue("Activo"))
        teDescripcion.Focus()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub
End Class