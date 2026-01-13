Imports DevExpress.Data
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfAnularROCxFecha
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objnAC As New nAsientos

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            deFA.EditValue = deFF.EditValue
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("
                Set DateFormat DMY;
                Select  Q1.IdROC,
                        Q1.ROC,
                        Q1.IdCliente,
                        Q1.[Cliente Contado],
                        Q1.Fecha,
                        Q1.IdTipoPago,
                        Q1.Concepto,
                        Q1.Moneda,
                        Case When Q1.Moneda = 'C$'
                            Then Q1.[Monto C$]
                            Else 0
                        End As [Monto C$],
                        Case When Q1.Moneda = 'C$'
                            Then Q1.[Retenciones C$]
                            Else 0
                        End As [Retenciones C$],
                        Case When Q1.Moneda = 'C$'
                            Then Q1.[Pagos Adicionales C$]
                            Else 0
                        End As [Pagos Adicionales C$],
                        Case When Q1.Moneda = 'C$'
                            Then Q1.[ROC C$]
                            Else 0
                        End As [ROC C$],
                        Case When Q1.Moneda = 'C$'
                            Then 0
                            Else Q1.[Monto USD$]
                        End As [Monto USD$],
                        Case When Q1.Moneda = 'C$'
                            Then 0
                            Else Q1.[Retenciones USD$]
                        End As [Retenciones USD$],
                        Case When Q1.Moneda = 'C$'
                            Then 0
                            Else Q1.[Pagos Adicionales USD$]
                        End As [Pagos Adicionales USD$],
                        Case When Q1.Moneda = 'C$'
                            Then 0
                            Else Q1.[ROC USD$]
                        End As [ROC USD$],
                        Q1.Contabilizado,
                        Q1.[Asiento Contable],
                        Q1.Anulado,
                        Q1.[Fecha Anulacion],
                        Q1.[Tasa Cambio],
                        Q1.[Tasa Cambio Paralelo],
                        Q1.uc,
                        Q1.um,
                        Q1.fc,
                        Q1.fm
                From caROC As Q1 
                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And Q1.Anulado = 0
                Order By Q1.Fecha", Fi, Ff, IdEmpresa), "ROC")
            If dsm.Tables("ROC").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ROC")
                gvRegistros.Columns("ROC C$").ColumnEdit = ritteMontoC
                gvRegistros.Columns("ROC USD$").ColumnEdit = ritteMontoD

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("ROC C$").Summary.Add(SummaryItemType.Sum, "ROC C$", "{0:n2}")
                gvRegistros.Columns.Item("ROC USD$").Summary.Add(SummaryItemType.Sum, "ROC USD$", "{0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfAnularROCxFecha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ActualizarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(IdSalidaCaja),0) 
                                                 From caROCPagos Where id_empresa = {0} And IdROC = {1} And
                                                 ROC = '{2}';", IdEmpresa,
                                                                gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                                gvRegistros.GetFocusedRowCellValue("ROC")), "SalidaCaja")

            If ds.Tables(0).Rows.Count <> 0 Then
                If ds.Tables(0).Rows(0).Item(0) > 0 Then
                    MsgBox("El ROC que quiere Anular ya tiene un depósito a Bancos, por lo que no se podría Anular", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If

            If MesCerrado(Year(deFA.EditValue), Month(deFA.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If deFA.EditValue < gvRegistros.GetFocusedRowCellValue("Fecha") Then
                    MsgBox("La Fecha del Documento es mayor que la Fecha de Anulación y eso no es posible, por favor cambie la fecha", vbOKOnly, "Advertencia")
                    deFA.Focus()
                    Exit Sub
                ElseIf Val(tTC.EditValue) <= 0 Then
                    MsgBox("El Tipo de Cambio no puede ser menor o igual a cero, por favor indique una Fecha en la que pueda registrarse para continuar", vbOKOnly, "Advertencia")
                    deFA.Focus()
                    Exit Sub
                End If
                If MsgBox("¿Esta seguro que desea Anular el ROC con esta Fecha: " & deFA.EditValue.ToString, vbYesNo, "Por favor elija su Respuesta") = vbYes Then
                    Dim dsA As New DataSet
                    Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFA.EditValue), "0000"),
                                                         Format(Month(deFA.EditValue), "00"),
                                                         Format(Microsoft.VisualBasic.Day(deFA.EditValue), "00"))
                    Dim sDescripcion As String = String.Format("Reversión Automática por Anulación del Asiento No. {0} y del ROC No. {1} ",
                                                        gvRegistros.GetFocusedRowCellValue("Asiento Contable"), gvRegistros.GetFocusedRowCellValue("ROC"))

                    objnFG.ConsultaEspecial(dsA, String.Format("Select id_empresa,IdAsiento,Fecha,Descripcion,TipoAsiento,TipoDocumento,TasaCambio,Revertido,AsientoReversion " &
                                                               "From cAsientoMaestro where IdAsiento ='{0}' And id_empresa = {1}",
                                                               gvRegistros.GetFocusedRowCellValue("Asiento Contable"), IdEmpresa), "Asiento")
                    If tRazonAnulacion.Text = String.Empty Or tRazonAnulacion.Text = vbNullString Then
                        MsgBox("Debe redactar el porque se está anulando este ROC para continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                        objnFG.EjecutarComando(String.Format("  Declare @IdAsiento Varchar(50)
                                                            Execute spAnularROC 
                                                                {0},
                                                                {1},
                                                                '{2}',
                                                                {3},
                                                                @IdAsiento OUTPUT,
                                                                '{4}',
                                                                '{5}',
                                                                {6},
                                                                {7},
                                                                1,
                                                                '{8}',
                                                                '{9}',
                                                                '{9}',
                                                                '{10}';", IdEmpresa,
                                                                         gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                                         gvRegistros.GetFocusedRowCellValue("ROC"),
                                                                         gvRegistros.GetFocusedRowCellValue("Tasa Cambio"),
                                                                         sFecha,
                                                                         sDescripcion,
                                                                         dsA.Tables(0).Rows(0).Item("TipoAsiento"),
                                                                         dsA.Tables(0).Rows(0).Item("TipoDocumento"),
                                                                         gvRegistros.GetFocusedRowCellValue("Asiento Contable"),
                                                                         Usuario,
                                                                         tRazonAnulacion.Text))
                    Else
                        objnFG.EjecutarComando(String.Format("UPDATE caROC
		                                                        SET
		                                                            Anulado = 1,
		                                                            [Fecha Anulacion] = GETDATE(),
                                                                    [Razon Anulacion] = '{3}'
		                                                        WHERE id_empresa = {0} AND IdROC = {1} AND ROC = '{2}';",
                                                             IdEmpresa,
                                                             gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                             gvRegistros.GetFocusedRowCellValue("ROC"),
                                                             tRazonAnulacion.Text))

                    End If

                    MsgBox("Operación Realizada con Exito, El Asiento de Reversión es: " & objeACM.IdAsiento, vbOKOnly, "Felicidades")
                    CargarAP()
                    ActualizarAP()
                    tRazonAnulacion.Text = String.Empty
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFA_EditValueChanged(sender As Object, e As EventArgs) Handles deFA.EditValueChanged
        tTC.EditValue = BuscarTC()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFA.EditValue = IIf(deFA.EditValue = Nothing, Now, deFA.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFA.EditValue), "0000"), Format(Month(deFA.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFA.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
End Class