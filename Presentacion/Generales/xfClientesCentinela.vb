Imports Entidades
Imports Negocio

Public Class xfClientesCentinela
    Dim objnFG As New nFuncionesGenerales
    Dim objnCxR As New nClientesApp
    Dim objeCxR As New eClientesApp

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select id_cliente, ruc, razon_social, gerente_general, direccion, telefono, celular, correo, uc, um, fc, fm from mseClientes", "Clientes")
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
        tRUC.Text = String.Empty
        tRazonSocial.Text = String.Empty
        tGerenteGeneral.Text = String.Empty
        tCorreo.Text = String.Empty
        tDireccion.Text = String.Empty
        tTelefono.Text = String.Empty
        tCelular.Text = String.Empty
    End Sub

    Private Sub xfClientesCentinela_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeCxR.IdCliente = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeCxR.RUCCedula = tRUC.Text
        objeCxR.RazonSocial = tRazonSocial.Text
        objeCxR.GerenteGeneral = tGerenteGeneral.Text
        objeCxR.Correo = tCorreo.Text
        objeCxR.Direccion = tDireccion.Text
        objeCxR.Telefono = tTelefono.Text
        objeCxR.Celular = tCelular.Text
        objeCxR.Uc = IIf(Usuario = vbNullString, "imartinez", Usuario)
        objeCxR.Um = IIf(Usuario = vbNullString, "imartinez", Usuario)
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tRUC.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "El Numero RUC o de Cédula del Cliente es de carácter obligatorio ingresarlo")
            tRUC.Focus()
        ElseIf tRazonSocial.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar el nombre de la Razon Social del Cliente")
            tRazonSocial.Focus()
        ElseIf tGerenteGeneral.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar el nombre del Gerente General")
            tGerenteGeneral.Focus()
        End If
    End Function

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tRUC.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnCxR.spClientesRentas(objeCxR)
                MsgBox("Operación Realizada con Exito")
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
        tID.Text = gvDatos.GetFocusedRowCellValue("id_cliente")
        tRUC.Text = gvDatos.GetFocusedRowCellValue("ruc")
        tRazonSocial.Text = gvDatos.GetFocusedRowCellValue("razon_social")
        tGerenteGeneral.Text = gvDatos.GetFocusedRowCellValue("gerente_general")
        tCorreo.Text = gvDatos.GetFocusedRowCellValue("correo")
        tDireccion.Text = gvDatos.GetFocusedRowCellValue("direccion")
        tTelefono.Text = gvDatos.GetFocusedRowCellValue("telefono")
        tCelular.Text = gvDatos.GetFocusedRowCellValue("celular")
        tRUC.Focus()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub
End Class