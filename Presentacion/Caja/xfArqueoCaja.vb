Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfArqueoCaja
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select [Id Caja],[Fecha Apertura],
                                                        Usuario,
                                                        [SI Cordobas] As [Saldo Inicial Cordoba],
                                                        [SI Dolares] As [Saldo Inicial Dolares],
                                                        [IN Cordobas] As [Ingresos Cordobas],
                                                        [IN Dolares] As [Ingresos Dolares],
                                                        [SA Cordobas] As [Gastos Cordobas],
                                                        [SA Dolares] As [Gastos Dolares],
                                                        [Fecha Cierre],
                                                        Cerrada,
                                                        Arqueada 
                                                From caCajas
                                                Where Cerrada = 1 And id_empresa = {0}", IdEmpresa), "Cajas")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()

            ds = objnFG.Consultas(String.Format("Select [Id Caja],[Fecha Apertura],Usuario From caCajas Where Cerrada = 0 And id_empresa = {0}", IdEmpresa), "CajasAbiertas")

            gluevCaja.Columns.Clear()
            gluevCaja.OptionsView.ColumnAutoWidth = False
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            glueCaja.Properties.PopupFormSize = New Size(600, 200)
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalleCaja(IdCaja As Integer)
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select [Id Caja],[Fecha Apertura],Usuario,[SI Cordobas] As [Saldo Inicial Cordoba]," &
                              "[SI Dolares] As [Saldo Inicial Dolares],[IN Cordobas] As [Ingresos Cordobas]," &
                              "[IN Dolares] As [Ingresos Dolares],[SA Cordobas] As [Gastos Cordobas],[SA Dolares] As [Gastos Dolares],[Fecha Cierre],Cerrada,Arqueada " &
                              "From caCajas Where Cerrada = 1 And [Id Caja] = {0} And id_empresa = {1}", IdCaja, IdEmpresa), "Cajas")
            If ds.Tables(0).Rows.Count > 0 Then
                tIdCaja.Text = ds.Tables(0).Rows(0).Item(0)
                deFechaApertura.EditValue = ds.Tables(0).Rows(0).Item(1)
                tCajero.Text = ds.Tables(0).Rows(0).Item(2)
                tSIC.EditValue = ds.Tables(0).Rows(0).Item(3)
                tSID.EditValue = ds.Tables(0).Rows(0).Item(4)
                tIngresosC.EditValue = ds.Tables(0).Rows(0).Item(5)
                tIngresosD.EditValue = ds.Tables(0).Rows(0).Item(6)
                tGastosC.EditValue = ds.Tables(0).Rows(0).Item(7)
                tGastosD.EditValue = ds.Tables(0).Rows(0).Item(8)
                deFechaCierre.EditValue = ds.Tables(0).Rows(0).Item(9)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        Try
            glueCaja.EditValue = -1
            deFechaApertura.Text = String.Empty
            tCajero.Text = String.Empty
            tSIC.Text = String.Empty
            tSID.Text = String.Empty
            tIdCaja.Text = String.Empty
            tIngresosC.Text = String.Empty
            tIngresosD.Text = String.Empty
            tGastosC.Text = String.Empty
            tGastosD.Text = String.Empty
            deFechaCierre.Text = String.Empty
            CargarDatos()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub xfArqueoCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            Habilitar(True)
            glueCaja.Enabled = True
            teIdE.Text = IdEmpresa
            teRS.Text = RazonSocial

            With Me.glueCaja.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            If glueCaja.EditValue <> -1 Then
                If (objnFG.EjecutarComando(String.Format("Execute spCierreCaja {0},{1},'{2}'", IdEmpresa, glueCaja.EditValue, Usuario))) <> 0 Then
                    MsgBox("Cierre de Caja Realizado Exitosamente", vbOKOnly, "Felicidades")
                End If
                CargarDetalleCaja(glueCaja.EditValue)
                CargarDatos()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        'CerrarCaja = True
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    'Private Function Validar() As Boolean
    '    Dim ds As New DataSet
    '    ds = objnFG.Consultas("Select Case When Max([Id Caja]) Is Null Then 0 Else Max([Id Caja]) End From caCajas Where Cerrada = 0", "Cajas Abiertas")

    '    Validar = True
    '    If tCajero.Text = vbNullString Then
    '        Validar = False
    '        acMensajes.Show(Me, "Nuevo Mensaje", "Se debe registrar el nombre del Cajero")
    '        tCajero.Focus()
    '    ElseIf tSIC.Text.ToString = vbNullString Then
    '        Validar = False
    '        acMensajes.Show(Me, "Nuevo Mensaje", "El valor del Saldo Inicial en Córdobas no puede ser vació, ponga un valor >= 0")
    '        tSIC.Focus()
    '    ElseIf tSID.Text.ToString = vbNullString Then
    '        Validar = False
    '        acMensajes.Show(Me, "Nuevo Mensaje", "El valor del Saldo Inicial en Dólares no puede ser vació, ponga un valor >= 0")
    '        tSIC.Focus()
    '        'ElseIf ds.Tables(0).Rows(0).Item(0) > 0 And ds.Tables(0).Rows(0).Item(0) <> Val(tID.Text) Then
    '        '    Validar = False
    '        '    acMensajes.Show(Me, "Mensaje de Validación", "No se puede Abrir una Caja mientras alguna de las Cajas Grabadas esté abierta, cierre las Cajas y luego intentelo de nuevo")
    '        '    tCajero.Focus()
    '    End If
    'End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            teIdE.Text = IdEmpresa
            teRS.Text = RazonSocial
            CargarDetalleCaja(gvDatos.GetFocusedRowCellValue("Id Caja"))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click1(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class