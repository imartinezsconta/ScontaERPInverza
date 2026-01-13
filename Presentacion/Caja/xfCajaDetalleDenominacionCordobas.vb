Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfCajaDetalleDenominacionCordobas
    Dim objnFG As New nFuncionesGenerales
    Public IdCaja As Integer
    Public Moneda As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfCajaDetalleDenominacionCordobas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lcTitulo.Text = "Agregar Denominación en moneda de la Caja: (" & IdCaja & ")"
        cargarDetalleDenominacion()

        With Me.glueCC
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub cargarDetalleDenominacion()
        Try
            Dim ds As New DataSet

            If Moneda = "USD$" Then
                ds = objnFG.Consultas(String.Format("
                    Select  IdCaja,
                            Denominacion,
                            Cantidad,
                            Valor
                    From caCajasDetalleAperturaDolares Where  
                    id_empresa = {0} And IdCaja = {1}", IdEmpresa, IdCaja), "Denominacion")
            Else
                ds = objnFG.Consultas(String.Format("
                    Select  IdCaja,
                            Denominacion,
                            Cantidad,
                            Valor
                    From caCajasDetalleAperturaCordobas Where
                    id_empresa = {0} And IdCaja = {1}", IdEmpresa, IdCaja), "Denominacion")
            End If

            gcvIngresoPorDepartamento.Columns.Clear()
            gcIngresoPorDepartamento.DataSource = ds.Tables(0)
            gcvIngresoPorDepartamento.BestFitColumns()
            gcvIngresoPorDepartamento.Columns("IdCaja").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Cantidad").OptionsColumn.AllowEdit = True
            gcvIngresoPorDepartamento.Columns("Valor").OptionsColumn.AllowEdit = False

            gcvIngresoPorDepartamento.GroupSummary.Add()
            gcvIngresoPorDepartamento.Columns.Item("Valor").Summary.Add(Data.SummaryItemType.Sum, "Valor", "{0:n2}")

            gcvIngresoPorDepartamento.OptionsView.ColumnAutoWidth = False
            gcvIngresoPorDepartamento.BestFitColumns()
            gcvIngresoPorDepartamento.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub gcvIngresoPorDepartamento_RowUpdated(sender As Object, e As XtraGrid.Views.Base.RowObjectEventArgs) Handles gcvIngresoPorDepartamento.RowUpdated
        Try
            If Moneda = "USD$" Then
                objnFG.EjecutarComando(String.Format("Update caCajasDetalleAperturaDolares
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3};

                                                      Update caCajas
                                                      Set
                                                         [SI Dolares] = (
                                                                            Select Coalesce(Sum(Valor),0)
                                                                            From caCajasDetalleAperturaDolares
                                                                            Where id_empresa = {1} And
                                                                            IdCaja = {2}
                                                                        ),
                                                         [SI Cordobas] = 0
                                                      Where id_empresa = {1} And [Id Caja] = {2};",
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cantidad"),
                                                     IdEmpresa,
                                                     IdCaja,
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Denominacion")))
            Else
                objnFG.EjecutarComando(String.Format("Update caCajasDetalleAperturaCordobas
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3};

                                                      Update caCajas
                                                      Set
                                                         [SI Cordobas] = (
                                                                            Select Coalesce(Sum(Valor),0)
                                                                            From caCajasDetalleAperturaCordobas
                                                                            Where id_empresa = {1} And
                                                                            IdCaja = {2}
                                                                        ),
                                                         [SI Dolares] = 0
                                                      Where id_empresa = {1} And [Id Caja] = {2};",
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cantidad"),
                                                     IdEmpresa,
                                                     IdCaja,
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Denominacion")))
            End If
            cargarDetalleDenominacion()
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As EventArgs) Handles WindowsUIButtonPanel1.Click
        gcvIngresoPorDepartamento.PostEditor() 'save the cell value to a data source
        gcvIngresoPorDepartamento.UpdateCurrentRow() 'update the row and raise the RowUpdated event
        Dispose()
    End Sub
End Class
