Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaMasivaVacaciones
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaFacturas
    Dim objeFacD As New efaFacturasDetalle
    Dim objnFac As New nfaFacturas
    Dim objnAsientos As New nAsientos

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                        Q1.IdEmpleado,
                                                        Q1.[Nombre Completo],
                                                        Q1.[No Cedula],
                                                        Q1.[Dias Vacaciones]
                                                From dhColaborador As Q1 
                                                Where Q1.id_empresa = {0} And Q1.IdEmpleado = 0", IdEmpresa), "Facturas")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ValidarEmpresa() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "id_empresa") <> IdEmpresa Then
                    MsgBox("El Id de la empresa del archivo no corresponde con la Empresa actual, por favor verifique, IdEmpresa Errado: " & gvRegistros.GetRowCellValue(i, "IdEmpresa"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEmpresa")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub xfCargaMasivaVacaciones_Load(sender As Object, e As EventArgs) Handles Me.Load
        wuiBotones.Buttons(0).Properties.Enabled = True
        wuiBotones.Buttons(1).Properties.Enabled = True
        wuiBotones.Buttons(2).Properties.Enabled = True
        wuiBotones.Buttons(3).Properties.Enabled = True
        wuiBotones.Buttons(4).Properties.Enabled = False
        wuiBotones.Buttons(5).Properties.Enabled = True
        ActualizarAP()
    End Sub

    Private Sub ValidarIdEmpleado()
        Dim ds As New DataSet
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select IdEmpleado From 
                                                     dhColaborador Where id_empresa = {0} And
                                                     [No Cedula] = '{1}'", IdEmpresa, gvRegistros.GetRowCellValue(i, "No Cedula")), "IdEmpleado")
                If ds.Tables(0).Rows.Count > 0 Then
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEmpleado")
                    gvRegistros.SetFocusedRowCellValue("IdEmpleado", ds.Tables(0).Rows(0).Item(0))
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEmpleado")
                    gvRegistros.SetFocusedRowCellValue("IdEmpleado", -1)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim IdAsiento As String = ""

            'objnFG.EjecutarComando(String.Format("Delete From ciValidacionProductosSinExistencia Where id_empresa = {0} And uc = '{1}'", IdEmpresa, Usuario))

            Select Case tag
                Case "Pegar"
                    gvRegistros.PasteFromClipboard()
                    gvRegistros.BestFitColumns()
                Case "Limpiar"
                    If MsgBox("¿Esta Seguro que desea Limpiar los Datos reflejados", vbYesNo, "Por favor elija su opción") Then
                        gvRegistros.Columns.Clear()
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                Case "Validar"
                    ValidarIdEmpleado()

                    If ValidarEmpleados() = -1 Then
                        MsgBox("Se produjo un error al validar los Colaboradores, por favor verifique todas las celdas que tengan valor -1 en la columna: IdEmpleado", vbOKOnly, "Advertencia")
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf ValidarEmpleados() > 0 Then
                        MsgBox("Hay cédula(s) que no corresponden a ningún Colaborador, por favor verifique todas las celdas que tengan valor -1 en la columna: IdEmpleado", vbOKOnly, "Advertencia")
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        Dim Fecha As Date
                        Dim dd As New DataSet

                        dd = objnFG.Consultas(String.Format("
                                SELECT COALESCE(MAX(dcdv.IdPlanilla),0) - 1
                                FROM dhColaboradorDetalleVacaciones AS dcdv
                                WHERE dcdv.id_empresa = {0} AND dcdv.IdPlanilla < 0
                        ", IdEmpresa), "Val")

                        If deFIC.EditValue = vbNullString Then
                            MsgBox("Debe seleccionar una fecha válida para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Fecha = Format(deFIC.EditValue, "yyyy/MM/dd")

                        For i = 0 To gvRegistros.DataRowCount - 1
                            objnFG.EjecutarComando(String.Format("
                                Declare @Error NVARCHAR(4000)

                                BEGIN TRAN
                                BEGIN TRY
                                    DECLARE @SaldoAnterior		NUMERIC(18,4),
		                                    @IdNomina			INT,
		                                    @IdEmpresa			INT	= {0},
		                                    @Fecha				DATE = '{1}',
		                                    @IdEmpleado			INT = {2},
		                                    @uc					VARCHAR(50),
		                                    @NuevoSaldo			NUMERIC(18,4) = {3},
                                            @IdPlanilla         INT = {5},
                                            @i                  INT = {4};
                                    
                                    SELECT @IdNomina = dc.IdNomina
                                    FROM dhColaborador AS dc
                                    WHERE dc.id_empresa = @IdEmpresa AND dc.IdEmpleado = @IdEmpleado

                                    DELETE FROM dhColaboradorDetalleVacacionesHistorico WHERE id_empresa = @IdEmpresa AND IdEmpleado = @IdEmpleado AND Fecha <= @Fecha
                                    
                                    INSERT INTO [dbo].[dhColaboradorDetalleVacacionesHistorico]
                                        ([id_empresa]
                                        ,[IdEmpleado]
                                        ,[IdNomina]
                                        ,[IdPlanilla]
                                        ,[Fecha Carga]
                                        ,[Fecha]
                                        ,[Movimiento]
                                        ,[Acumular]
                                        ,[Disminuir]
                                        ,[Referencia]
                                        ,[Comentarios]
                                        ,[uc]
                                        ,[um]
                                        ,[fc]
                                        ,[fm])
                                    SELECT
                                        id_empresa
                                        ,{2}
                                        ,@IdNomina
                                        ,IdPlanilla
                                        ,'{1}'
                                        ,[Fecha]
                                        ,[Movimiento]
                                        ,[Acumular]
                                        ,[Disminuir]
                                        ,[Referencia]
                                        ,[Comentarios]
                                        ,[uc]
                                        ,[um]
                                        ,[fc]
                                        ,[fm]
                                    FROM [dbo].[dhColaboradorDetalleVacaciones]
                                    WHERE id_empresa = {0} And
                                    IdEmpleado = {2} And Fecha <= '{1}';

                                    SELECT @SaldoAnterior  = COALESCE(SUM(dcdv.Acumular - Disminuir),0)
                                    FROM dhColaboradorDetalleVacaciones AS dcdv 
                                    WHERE dcdv.id_empresa = @IdEmpresa AND dcdv.IdEmpleado = @IdEmpleado
                                    AND dcdv.Fecha <= @Fecha

                                    --SELECT @SaldoAnterior
                                    SET @SaldoAnterior = 0;

                                    IF NOT EXISTS	(
					                                    SELECT	dcdv.IdPlanilla
					                                    FROM dhColaboradorDetalleVacaciones AS dcdv
					                                    WHERE dcdv.id_empresa = @IdEmpresa AND dcdv.IdEmpleado = @IdEmpleado
					                                    AND dcdv.Fecha = @Fecha AND dcdv.IdPlanilla = @IdPlanilla
                                    )
                                    BEGIN
	                                    INSERT INTO dhColaboradorDetalleVacaciones
	                                    (
		                                    id_empresa,
		                                    IdEmpleado,
		                                    IdNomina,
		                                    IdPlanilla,
		                                    Fecha,
		                                    Movimiento,
		                                    Acumular,
		                                    Disminuir,
		                                    Referencia,
		                                    Comentarios,
		                                    uc,
		                                    um,
		                                    fc, 
		                                    fm
	                                    )
	                                    VALUES
	                                    (
		                                    @IdEmpresa,
		                                    @IdEmpleado,
		                                    @IdNomina,
		                                    @IdPlanilla,
		                                    @Fecha,
		                                    'I',
		                                    (IIF(@SaldoAnterior > 0,0,@SaldoAnterior) + @NuevoSaldo),
		                                    IIF(@SaldoAnterior < 0,0,@SaldoAnterior),
		                                    'CARGA DE SALDO INICIAL',
		                                    'CARGA DE SALDO INICIAL',
		                                    @uc,
		                                    NULL,
		                                    GETDATE(),
		                                    NULL
	                                    )
                                    END
                                    ELSE
                                    BEGIN
	                                    UPDATE dhColaboradorDetalleVacaciones
	                                    SET
	                                        Acumular = IIF(@SaldoAnterior > 0,0,@SaldoAnterior) + @NuevoSaldo,
	                                        Disminuir = IIF(@SaldoAnterior < 0,0,@SaldoAnterior),
	                                        um = @uc,
	                                        fm = GETDATE()
	                                    WHERE id_empresa = @IdEmpresa AND IdNomina = @IdNomina
	                                    AND IdPlanilla = @IdPlanilla AND IdEmpleado = @IdEmpleado AND 
	                                    Fecha = @Fecha
                                    END


                                    UPDATE dhColaborador
                                    SET
                                        [Dias Vacaciones] = {3}
                                    WHERE id_empresa = {0} And IdEmpleado = {2};
                                                                    
                                    DELETE FROM [dbo].[dhColaboradorDetalleVacaciones]
                                    WHERE id_empresa = {0} And IdEmpleado = {2}
                                    AND Fecha <= '{1}' And Movimiento <> 'I';

                                    COMMIT TRAN
                                END TRY
                                BEGIN CATCH
                                    SET @Error = Error_Message()
                                    RAISERROR(@Error,16,1)
                                    ROLLBACK TRAN
                                END CATCH
                            ", IdEmpresa,
                            Fecha,
                            gvRegistros.GetRowCellValue(i, "IdEmpleado"),
                            gvRegistros.GetRowCellValue(i, "Dias Vacaciones"),
                            i,
                            dd.Tables(0).Rows(0).Item(0)))
                        Next i

                        MsgBox("Aplicación masiva de vacaciones realizada satisfactoriamente", vbOKOnly, "Felicidades")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                    'Try
                    '    Dim Fecha As Date

                    '    If deFIC.EditValue = vbNullString Then
                    '        MsgBox("Debe seleccionar una fecha válida para poder continuar", vbOKOnly, "Advertencia")
                    '        Exit Sub
                    '    End If

                    '    Fecha = Format(deFIC.EditValue, "yyyy/MM/dd")

                    '    For i = 0 To gvRegistros.DataRowCount - 1
                    '        objnFG.EjecutarComando(String.Format("
                    '            Declare @Error NVARCHAR(4000)

                    '            BEGIN TRAN
                    '            BEGIN TRY
                    '                INSERT INTO [dbo].[dhColaboradorDetalleVacacionesHistorico]
                    '                    ([id_empresa]
                    '                    ,[IdEmpleado]
                    '                    ,[IdNomina]
                    '                    ,[IdPlanilla]
                    '                    ,[Fecha Carga]
                    '                    ,[Fecha]
                    '                    ,[Movimiento]
                    '                    ,[Acumular]
                    '                    ,[Disminuir]
                    '                    ,[Referencia]
                    '                    ,[Comentarios]
                    '                    ,[uc]
                    '                    ,[um]
                    '                    ,[fc]
                    '                    ,[fm])
                    '                SELECT
                    '                    id_empresa
                    '                    ,[IdEmpleado]
                    '                    ,[IdNomina]
                    '                    ,[IdPlanilla]
                    '                    ,'{1}'
                    '                    ,[Fecha]
                    '                    ,[Movimiento]
                    '                    ,[Acumular]
                    '                    ,[Disminuir]
                    '                    ,[Referencia]
                    '                    ,[Comentarios]
                    '                    ,[uc]
                    '                    ,[um]
                    '                    ,[fc]
                    '                    ,[fm]
                    '                FROM [dbo].[dhColaboradorDetalleVacaciones]
                    '                WHERE id_empresa = {0} And
                    '                IdEmpleado = {2} And Fecha <= '{1}';

                    '                DECLARE @SaldoAnterior		NUMERIC(18,4),
                          '                  @IdNomina			INT,
                          '                  @IdEmpresa			INT	= {0},
                          '                  @Fecha				DATE = '{1}',
                          '                  @IdEmpleado			INT = {2},
                          '                  @uc					VARCHAR(50),
                          '                  @NuevoSaldo			NUMERIC(18,4) = {3},
                    '                        @IdPlanilla         INT;

                    '                SELECT @IdPlanilla = COALESCE(MAX(dcdv.IdPlanilla),0) - 1
                    '                FROM dhColaboradorDetalleVacaciones AS dcdv
                    '                WHERE dcdv.id_empresa = @IdEmpresa AND dcdv.IdPlanilla < 0

                    '                SELECT @SaldoAnterior  = COALESCE(SUM(dcdv.Acumular - Disminuir),0)
                    '                FROM dhColaboradorDetalleVacaciones AS dcdv 
                    '                WHERE dcdv.id_empresa = @IdEmpresa AND dcdv.IdEmpleado = @IdEmpleado
                    '                AND dcdv.Fecha <= @Fecha

                    '                SELECT @IdNomina = dc.IdNomina
                    '                FROM dhColaborador AS dc
                    '                WHERE dc.id_empresa = @IdEmpresa AND dc.IdEmpleado = @IdEmpleado

                    '                --SELECT @SaldoAnterior
                    '                SET @SaldoAnterior = 0;

                    '                IF NOT EXISTS	(
                                   '                     SELECT	dcdv.IdPlanilla
                                   '                     FROM dhColaboradorDetalleVacaciones AS dcdv
                                   '                     WHERE dcdv.id_empresa = @IdEmpresa AND dcdv.IdEmpleado = @IdEmpleado
                                   '                     AND dcdv.Fecha = @Fecha AND dcdv.IdPlanilla = @IdPlanilla
                    '                )
                    '                BEGIN
                       '                 INSERT INTO dhColaboradorDetalleVacaciones
                       '                 (
                          '                  id_empresa,
                          '                  IdEmpleado,
                          '                  IdNomina,
                          '                  IdPlanilla,
                          '                  Fecha,
                          '                  Movimiento,
                          '                  Acumular,
                          '                  Disminuir,
                          '                  Referencia,
                          '                  Comentarios,
                          '                  uc,
                          '                  um,
                          '                  fc, 
                          '                  fm
                       '                 )
                       '                 VALUES
                       '                 (
                          '                  @IdEmpresa,
                          '                  @IdEmpleado,
                          '                  @IdNomina,
                          '                  @IdPlanilla,
                          '                  @Fecha,
                          '                  'I',
                          '                  (IIF(@SaldoAnterior > 0,0,@SaldoAnterior) + @NuevoSaldo),
                          '                  IIF(@SaldoAnterior < 0,0,@SaldoAnterior),
                          '                  'CARGA DE SALDO INICIAL',
                          '                  'CARGA DE SALDO INICIAL',
                          '                  @uc,
                          '                  NULL,
                          '                  GETDATE(),
                          '                  NULL
                       '                 )
                    '                END
                    '                ELSE
                    '                BEGIN
                       '                 UPDATE dhColaboradorDetalleVacaciones
                       '                 SET
                       '                     Acumular = IIF(@SaldoAnterior > 0,0,@SaldoAnterior) + @NuevoSaldo,
                       '                     Disminuir = IIF(@SaldoAnterior < 0,0,@SaldoAnterior),
                       '                     um = @uc,
                       '                     fm = GETDATE()
                       '                 WHERE id_empresa = @IdEmpresa AND IdNomina = @IdNomina
                       '                 AND IdPlanilla = @IdPlanilla AND IdEmpleado = @IdEmpleado AND 
                       '                 Fecha = @Fecha
                    '                END


                    '                UPDATE dhColaborador
                    '                SET
                    '                    [Dias Vacaciones] = {3}
                    '                WHERE id_empresa = {0} And IdEmpleado = {2};

                    '                DELETE FROM [dbo].[dhColaboradorDetalleVacaciones]
                    '                WHERE id_empresa = {0} And IdEmpleado = {2}
                    '                AND Fecha <= '{1}' And Movimiento <> 'I';

                    '                COMMIT TRAN
                    '            END TRY
                    '            BEGIN CATCH
                    '                SET @Error = Error_Message()
                    '                RAISERROR(@Error,16,1)
                    '                ROLLBACK TRAN
                    '            END CATCH
                    '        ", IdEmpresa,
                    '            Fecha,
                    '            gvRegistros.GetRowCellValue(i, "IdEmpleado"),
                    '            gvRegistros.GetRowCellValue(i, "Dias Vacaciones")))
                    '    Next i

                    '    MsgBox("Aplicación masiva de vacaciones realizada satisfactoriamente", vbOKOnly, "Felicidades")
                    'Catch ex As Exception
                    '    MsgBox(ex.Message)
                    'End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ValidarEmpleados() As Integer
        Dim Contador As Integer = 0
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdEmpleado") = -1 Then
                    Contador = Contador + 1
                End If
            Next i
            Return Contador
        Catch ex As Exception
            MsgBox(ex.Message)
            Return -1
        End Try
    End Function
End Class
