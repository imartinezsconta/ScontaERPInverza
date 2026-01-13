Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xffaTrasladarClientesaVendedor
    Dim objnFG As New nFuncionesGenerales

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub

#Region "LOAD"
    Private Sub xffaTrasladarClientesaVendedor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
    End Sub
#End Region

#Region "Aceptar"
    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            If Validar() Then
                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "Id Vendedor Asignado") <> 0 And gvRegistros.GetRowCellValue(i, "Id Vendedor Asignado") = Val(tIdVendedor.EditValue) Then
                        objnFG.EjecutarComando(String.Format("
                        Declare @Error          NVARCHAR(4000);

                        BEGIN TRAN
                        BEGIN TRY
                            UPDATE faClientes
                            SET
                                IdVendedor = {0}
                            WHERE id_empresa = {1} And IdCliente = {2}
                            COMMIT TRAN
                        END TRY
                        BEGIN CATCH
                            SET @Error = ERROR_MESSAGE()
                            RAISERROR(16,1,@Error)
                            ROLLBACK TRAN
                        END CATCH
                    ", Val(tIdVendedor.EditValue), IdEmpresa, gvRegistros.GetRowCellValue(i, "IdCliente")))
                    End If
                Next i
                MsgBox("Operación realizada con éxito", vbOKOnly, "Felicidades")
                CargarClientes()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Limpiar"

    Private Sub Limpiar()
        gvRegistros.Columns.Clear()
        glueVendedores.EditValue = -1
    End Sub

#End Region

#Region "Validaciones"
    Private Function Validar() As Boolean
        Validar = True
        If tIdVendedor.EditValue = vbNullString Or Val(tIdVendedor.EditValue) = 0 Then
            MsgBox("Debe Espeificar el Id del Vendedor a asignar a los Clientes, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tIdVendedor.Select()
        End If
    End Function
#End Region

#Region "CargarAuxiliares"
    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select
                                                    IdVendedor,
                                                    IdEmpleado,
                                                    IdPuntoVenta,
                                                    Cedula,
                                                    [Nombre Completo],
                                                    Correo,
                                                    Direccion,
                                                    IdZonaGeografica
                                                From faVendedores Where id_empresa = {0} And 
                                                IdVendedor <> {1}", IdEmpresa, Val(tIdVendedor.EditValue)), "Vendedores")
            gluevVendedores.Columns.Clear()
            glueVendedores.Properties.DataSource = ds.Tables(0)
            glueVendedores.Properties.ValueMember = "IdVendedor"
            glueVendedores.Properties.DisplayMember = "Nombre Completo"
            gluevVendedores.OptionsView.ColumnAutoWidth = False
            gluevVendedores.BestFitColumns()
            glueVendedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "CargarClientessinAsignar"
    Private Sub CargarClientes()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            If glueVendedores.EditValue Is Nothing Then
                MsgBox("Debe seleccionar un Id de Vendedor origen para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If glueVendedores.EditValue = -1 Then
                    MsgBox("Debe seleccionar un Id de Vendedor origen para poder continuar", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If

            objnFG.ConsultaEspecial(dsm, String.Format("
                                                SELECT  Q1.IdCliente,
                                                        Q1.[RUC-Cedula],
                                                        Q1.[Razon Social],
                                                        Q1.Contacto,
                                                        Q1.Correo,
                                                        Q1.Direccion,
                                                        Q1.Telefono,
                                                        Q1.Celular,
                                                        Q1.IdLimiteCredito,
                                                        Q1.IdZonaGeografica,
                                                        Q2.ZonaGeografica,
                                                        Q1.IdVendedor,
                                                        Q1.Activo, 
                                                        0 AS [Id Vendedor Asignado]
                                                FROM faClientes As Q1
                                                INNER JOIN faZonaGeografica As Q2 ON
                                                    Q2.id_empresa = Q1.id_empresa AND
                                                    Q2.IdZonaGeografica = Q1.IdZonaGeografica
                                                WHERE Q1.Activo = 1 And Q1.IdVendedor = {1}
                                                AND Q1.Activo = 1;",
                                                IdEmpresa, glueVendedores.EditValue), "Clientes")
            If dsm.Tables("Clientes").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Clientes")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("Id Vendedor Asignado").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCliente").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("RUC-Cedula").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Contacto").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Correo").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Direccion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Telefono").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Celular").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdLimiteCredito").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdZonaGeografica").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("ZonaGeografica").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdVendedor").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Activo").OptionsColumn.AllowEdit = False
                gvRegistros.GroupSummary.Add()

                gvRegistros.Columns.Item("IdCliente").Summary.Add(Data.SummaryItemType.Count, "IdCliente", "{0:n2}")
            Else
                MsgBox("No hay registros de Clientes sin asignar", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "MarcarTodo"
    Private Sub sbMarcarTodo_Click(sender As Object, e As EventArgs) Handles sbMarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Id Vendedor Asignado") = 0 Then
                    gvRegistros.SetRowCellValue(i, "Id Vendedor Asignado", tIdVendedor.EditValue)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "DesmarcarTodo"
    Private Sub sbDesmarcarTodo_Click(sender As Object, e As EventArgs) Handles sbDesmarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Id Vendedor Asignado") > 0 Then
                    gvRegistros.SetRowCellValue(i, "Id Vendedor Asignado", 0)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbListarClientes_Click(sender As Object, e As EventArgs) Handles sbListarClientes.Click
        CargarClientes()
    End Sub

    Private Sub tIdVendedor_EditValueChanged(sender As Object, e As EventArgs) Handles tIdVendedor.EditValueChanged
        CargarAuxiliares()
    End Sub
#End Region
End Class