Imports DevExpress
Imports Negocio

Public Class xffaAsignaClientesaVendedor
    Dim objnFG As New nFuncionesGenerales

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub

#Region "LOAD"
    Private Sub xffaAsignaClientesaVendedor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet

    '    Try
    '        ds = objnFG.Consultas(String.Format("SELECT     Q1.IdBanco,
    '                                                        Q1.IdCuenta,
    '                                                        Q2.[Nombre Banco],
    '                                                        Q1.[Nombre de Cuenta],
    '                                                        Q1.NoCuenta,
    '                                                        Q1.CuentaContable,
    '                                                        Q3.Descripcion As NombreCuenta,
    '                                                        Q1.ME as MonedaExtranjera,
    '                                                        Q1.SaldoInicial,
    '                                                        Q1.NoCheque 
    '                                            FROM           bcBancosDetalles AS Q1 
    '                                            INNER JOIN  bcBancos AS Q2 
    '                                                ON Q1.IdBanco = Q2.IdBanco 
    '                                                AND Q2.id_empresa = {0} 
    '                                            INNER JOIN  cCatalogoContable AS Q3 
    '                                                ON Q1.CuentaContable = Q3.Cuenta 
    '                                                AND Q3.id_empresa = {0}
    '                                            WHERE  Q1.id_empresa = {0}", IdEmpresa), "Bancos")
    '        gluevBanco.Columns.Clear()
    '        glueBanco.Properties.DataSource = ds.Tables(0)
    '        glueBanco.Properties.ValueMember = "CuentaContable"
    '        glueBanco.Properties.DisplayMember = "Nombre Banco"
    '        gluevBanco.OptionsView.ColumnAutoWidth = False
    '        gluevBanco.BestFitColumns()
    '        glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    '        ds = objnFG.Consultas(String.Format("SELECT     Q1.IdRetencion,
    '                                                        Q1.CodigoDGI,
    '                                                        Q1.Descripcion,
    '                                                        Q1.Porcentaje,
    '                                                        Q1.[Monto Minimo],
    '                                                        Q1.[Cuenta Contable], 
    '                                                        Q2.Descripcion
    '                                            FROM faRetenciones AS Q1 
    '                                            INNER JOIN cCatalogoContable AS Q2 
    '                                                ON Q1.id_empresa = Q2.id_empresa 
    '                                                AND Q1.[Cuenta Contable] = Q2.Cuenta
    '                                            WHERE Q1.id_empresa = {0} 
    '                                            AND Q1.Efectuadas = 0", IdEmpresa), "Ret")
    '        gluevRetencion.Columns.Clear()
    '        gluevRetencion.OptionsView.ColumnAutoWidth = False
    '        glueRetencion.Properties.DataSource = ds.Tables(0)
    '        glueRetencion.Properties.ValueMember = "IdRetencion"
    '        glueRetencion.Properties.DisplayMember = "Descripcion"
    '        gluevRetencion.OptionsView.ColumnAutoWidth = False
    '        gluevRetencion.BestFitColumns()
    '        glueRetencion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    '        ds = objnFG.Consultas(String.Format("SELECT * 
    '                                                                FROM cCentrosCostos 
    '                                                                WHERE id_empresa = {0}", IdEmpresa), "CatalogoCC")
    '        riglueCentroCosto.View.Columns.Clear()
    '        riglueCentroCosto.DataSource = ds.Tables(0)
    '        riglueCentroCosto.ValueMember = "IdCentroCosto"
    '        riglueCentroCosto.DisplayMember = "Descripcion"
    '        riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
    '        rigluevCentroCosto.BestFitColumns()
    '        riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup

    '        ds = objnFG.Consultas(String.Format("SELECT     fe.IdEncargado,
    '                                                        fe.Encargado,
    '                                                        fe.Fecha_Inicio,
    '                                                        fe.FondoAsignado,
    '                                                        fe.CtaContableActivo,
    '                                                        cc.Descripcion AS  [Nombre Cuenta Activo],
    '                                                        fe.CtaContablePasivo,
    '                                                        cc2.Descripcion AS  [Nombre Cuenta Pasivo],
    '                                                        fe.CtaContableCxC,
    '                                                        cc2.Descripcion As  [Nombre Cuenta x Cobrar]
    '                                            FROM faEncargado AS fe
    '                                            INNER JOIN cCatalogoContable AS cc 
    '                                                ON   fe.id_empresa = cc.id_empresa 
    '                                                AND fe.CtaContableActivo = cc.Cuenta
    '                                            INNER JOIN cCatalogoContable AS cc2 
    '                                                ON   fe.id_empresa = cc2.id_empresa 
    '                                                AND fe.CtaContablePasivo = cc2.Cuenta
    '                                            INNER JOIN cCatalogoContable AS cc3 
    '                                                ON   fe.id_empresa = cc3.id_empresa 
    '                                                AND fe.CtaContableCxC = cc3.Cuenta
    '                                            WHERE fe.id_empresa = {0}", IdEmpresa), "Encargado")
    '        gluevCatEncargado.Columns.Clear()
    '        glueVendedores.Properties.DataSource = ds.Tables(0)
    '        glueVendedores.Properties.ValueMember = "IdEncargado"
    '        glueVendedores.Properties.DisplayMember = "Encargado"
    '        gluevCatEncargado.OptionsView.ColumnAutoWidth = False
    '        gluevCatEncargado.BestFitColumns()
    '        glueVendedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

#End Region

#Region "CargarClientessinAsignar"
    Private Sub CargarClientes()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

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
                                                WHERE Q1.Activo = 1 And (Q1.IdVendedor = 0 OR Q1.IdVendedor IS NULL)
                                                AND Q1.Activo = 1;",
                                                IdEmpresa), "Clientes")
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
#End Region
End Class