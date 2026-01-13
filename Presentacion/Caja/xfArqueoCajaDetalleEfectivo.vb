Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfArqueoCajaDetalleEfectivo
    Dim objnFG As New nFuncionesGenerales
    Public IdArqueo As Integer
    Public IdCaja As Integer
    Public Moneda As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfCajaDetalleDenominacionCordobas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lcTitulo.Text = String.Format("Agregar Denominación en moneda del Arqueo: {0}, a la Caja: {1}", IdArqueo, IdCaja)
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
                    Select  IdArqueo,
                            IdCaja,
                            Denominacion,
                            Cantidad,
                            Valor
                    From caArqueoCajaEfectivoDolares Where  
                    id_empresa = {0} And IdArqueo = {1} And IdCaja = {2}", IdEmpresa, IdArqueo, IdCaja), "Denominacion")
            Else
                ds = objnFG.Consultas(String.Format("
                    Select  IdArqueo,
                            IdCaja,
                            Denominacion,
                            Cantidad,
                            Valor
                    From caArqueoCajaEfectivoCordobas Where
                    id_empresa = {0} And IdArqueo = {1} And IdCaja = {2}", IdEmpresa, IdArqueo, IdCaja), "Denominacion")
            End If

            gcvIngresoPorDepartamento.Columns.Clear()
            gcIngresoPorDepartamento.DataSource = ds.Tables(0)
            gcvIngresoPorDepartamento.BestFitColumns()
            gcvIngresoPorDepartamento.Columns("IdArqueo").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("IdCaja").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gcvIngresoPorDepartamento.Columns("Cantidad").OptionsColumn.AllowEdit = True
            gcvIngresoPorDepartamento.Columns("Valor").OptionsColumn.AllowEdit = False

            gcvIngresoPorDepartamento.GroupSummary.Add()
            gcvIngresoPorDepartamento.Columns.Item("Valor").Summary.Add(Data.SummaryItemType.Sum, "Valor", "{0:n2}")
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub gcvIngresoPorDepartamento_RowUpdated(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles gcvIngresoPorDepartamento.RowUpdated
        Try
            If Moneda = "USD$" Then
                objnFG.EjecutarComando(String.Format("Update caArqueoCajaEfectivoDolares
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3} And IdArqueo = {4};

                                                      /*Update caCajas
                                                      Set
                                                         [SI Dolares] = (
                                                                            Select Coalesce(Sum(Valor),0)
                                                                            From caCajasDetalleAperturaDolares
                                                                            Where id_empresa = {1} And
                                                                            IdCaja = {2}
                                                                        ),
                                                         [SI Cordobas] = 0
                                                      Where id_empresa = {1} And [Id Caja] = {2};*/",
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cantidad"),
                                                     IdEmpresa,
                                                     IdCaja,
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Denominacion"),
                                                     IdArqueo))
            Else
                objnFG.EjecutarComando(String.Format("Update caArqueoCajaEfectivoCordobas
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3} And IdArqueo = {4};

                                                      /*Update caCajas
                                                      Set
                                                         [SI Cordobas] = (
                                                                            Select Coalesce(Sum(Valor),0)
                                                                            From caCajasDetalleAperturaCordobas
                                                                            Where id_empresa = {1} And
                                                                            IdCaja = {2}
                                                                        ),
                                                         [SI Dolares] = 0
                                                      Where id_empresa = {1} And [Id Caja] = {2};*/",
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cantidad"),
                                                     IdEmpresa,
                                                     IdCaja,
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Denominacion"),
                                                     IdArqueo))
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
