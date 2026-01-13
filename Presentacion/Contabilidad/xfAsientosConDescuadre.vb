Imports DevExpress.XtraBars.Docking2010
Imports Negocio

Partial Public Class xfAsientosConDescuadre
    Dim objnFG As New nFuncionesGenerales

    Private Sub Actualizar()
        Dim ds As New DataSet
        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            ds = objnFG.Consultas(String.Format("Select * From dbo.fAsientosDescuadrados({0})", IdEmpresa), "Asientos")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsView.ColumnAutoWidth = False
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAsientosConDescuadre_Load(sender As Object, e As EventArgs) Handles Me.Load
        Actualizar()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    Actualizar()
                Case "Cuadrar"
                    If Math.Abs(gvRegistros.GetFocusedRowCellValue("Debe") - gvRegistros.GetFocusedRowCellValue("Haber")) = 0.01 Then
                        objnFG.EjecutarComando(String.Format("
                            Declare  @IdEmpresa          INT = {0},
                                     @IdAsiento          VARCHAR(50) = '{1}',
                                     @Cuenta             VARCHAR(50),
                                     @Error              NVARCHAR(4000),
                                     @Debe               BIT = {2};

                            BEGIN TRAN
                            BEGIN TRY
                                IF @Debe = 0
                                BEGIN
                                    SELECT TOP (1) @Cuenta = Cuenta
                                    FROM cAsientoDetalle
                                    WHERE id_empresa = @IdEmpresa AND
                                    IdAsiento = @IdAsiento AND
                                    DebeCOR > 0 AND
                                    HaberCOR = 0

                                    UPDATE cAsientoDetalle
                                    SET
                                        DebeCOR = DebeCOR + 0.01
                                    WHERE id_empresa = @IdEmpresa AND
                                    IdAsiento = @IdAsiento AND
                                    Cuenta = @Cuenta
                                END
                                ELSE
                                BEGIN
                                    SELECT TOP (1) @Cuenta = Cuenta
                                    FROM cAsientoDetalle
                                    WHERE id_empresa = @IdEmpresa AND
                                    IdAsiento = @IdAsiento AND
                                    DebeCOR = 0 AND
                                    HaberCOR > 0

                                    UPDATE cAsientoDetalle
                                    SET
                                        HaberCOR = HaberCOR + 0.01
                                    WHERE id_empresa = @IdEmpresa AND
                                    IdAsiento = @IdAsiento AND
                                    Cuenta = @Cuenta
                                END
                                COMMIT TRAN
                            END TRY
                            BEGIN CATCH
                                SET @Error = ERROR_MESSAGE()
                                RAISERROR(@Error,16,1)
                                ROLLBACK TRAN
                            END CATCH
                                    
                        ", IdEmpresa,
                           gvRegistros.GetFocusedRowCellValue("IdAsiento"),
                           IIf(gvRegistros.GetFocusedRowCellValue("Debe") > gvRegistros.GetFocusedRowCellValue("Haber"), 1, 0)))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        Actualizar()
                    Else
                        MsgBox("No se puede aplicar este proceso a un Asiento con una diferencia absoluta mayor a 0.01")
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
