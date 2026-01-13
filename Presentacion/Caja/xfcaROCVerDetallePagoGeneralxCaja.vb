Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfcaROCVerDetallePagoGeneralxCaja
    Dim objnFG As New nFuncionesGenerales
    Public IdROC As Integer
    Public ROC As String
    Public Moneda As String
    Public FechaInicial As Date
    Public FechaFinal As Date

    Public Sub CargarCajas()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja],
                                                        Q1.IdEmpleado,
                                                        Q1.Usuario,
                                                        Q1.[TC Compra],
                                                        Q1.[TC Venta],
                                                        Q1.[Tipo Caja],
                                                        Q1.[Cuenta Contable],
                                                        Q1.Moneda,
                                                        Q2.Naturaleza 
                                                From caCajas As Q1
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q2.Transaccional = 1 And Q1.id_empresa = {0} And /*Q1.Cerrada = 0 And*/ 
                                                Q1.[Id Caja] In (Select Q3.[Id Caja] From caROCDetalleFormaPago As Q3
                                                                 Inner Join caROC As Q4 On 
                                                                    Q3.id_empresa = Q4.id_empresa And 
                                                                    Q3.IdROC = Q4.IdROC And
                                                                    Q3.ROC = Q4.ROC
                                                                 Where Q3.id_empresa = {0}
                                                                 And Q4.Fecha Between '{1}' And '{2}' /*And
                                                                 Q3.Arqueada = 0*/)",
                                            IdEmpresa, Format(FechaInicial, "yyyy/MM/dd"), Format(FechaFinal, "yyyy/MM/dd")), "Caja")
        gluevCaja.Columns.Clear()
        glueCaja.Properties.DataSource = ds.Tables(0)
        glueCaja.Properties.ValueMember = "Id Caja"
        glueCaja.Properties.DisplayMember = "Usuario"
        gluevCaja.OptionsView.ColumnAutoWidth = False
        gluevCaja.BestFitColumns()
        glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Public Sub CargarDatos()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdROC,
                                                    cr.Fecha,
                                                    Q1.ROC,
                                                    Q1.IdCliente,
                                                    Q2.[Razon Social],
                                                    Q1.[Id Caja],
                                                    Q1.IdFormaPago,
                                                    Q1.Descripcion,
                                                    Q1.Moneda,
                                                    Case When Q1.Moneda = 'C$'
                                                        THEN Q1.[Valor Cordobas]
                                                        ELSE 0
                                                    END As [Valor Cordobas],
                                                    Case When Q1.Moneda = 'USD$'
                                                        THEN Q1.[Valor Dolares] 
                                                        ELSE 0
                                                    END As [Valor Dolares],
                                                    Q1.[TCOficial],
                                                    Q1.[TC Venta],
                                                    Q1.[TC Compra],
                                                    Q1.Referencia,
                                                    Q1.Arqueada,
                                                    Q1.IdArqueo
                                            From caROCDetalleFormaPago As Q1 
                                            INNER JOIN caROC AS cr ON 
                                                cr.id_empresa = Q1.id_empresa AND 
                                                cr.IdCliente = Q1.IdCliente AND 
                                                cr.ROC = Q1.ROC
                                            Inner Join faClientes As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.IdCliente = Q2.IdCliente 
                                            Where Q1.id_empresa = {0} And cr.Fecha Between '{1}' And '{2}'
                                            And Q1.[Id Caja] = {3};",
                                    IdEmpresa,
                                    Format(FechaInicial, "yyyy/MM/dd"),
                                    Format(FechaFinal, "yyyy/MM/dd"),
                                    glueCaja.EditValue), "ROCDFPGXC")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas")
        gvDatos.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares")
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        'gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfcaROCVerDetallePagoGeneralxCaja_Load(sender As Object, e As EventArgs) Handles Me.Load
        'CargarDatos()
        Habilitar(True)

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCaja_EditValueChanged(sender As Object, e As EventArgs) Handles glueCaja.EditValueChanged
        If glueCaja.EditValue Is Nothing Then
            Exit Sub
        Else
            If glueCaja.EditValue = -1 Then
                Exit Sub
            Else
                CargarDatos()
            End If
        End If
    End Sub
End Class
