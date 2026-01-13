Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfArqueoCajaDetalleEfectivoSobrante
    Dim objnFG As New nFuncionesGenerales
    Public IdArqueo As Integer
    Public IdCaja As Integer
    Public Moneda As String
    Public Faltante As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfArqueoCajaDetalleEfectivoSobrante_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lcTitulo.Text = String.Format("Agregar Denominación monetaria por Faltante del Arqueo: {0}, a la Caja: {1} - Faltante: '{2}'", IdArqueo, IdCaja, Faltante)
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
                    From caArqueoCajaEfectivoFaltanteDolares Where  
                    id_empresa = {0} And IdArqueo = {1} And IdCaja = {2}", IdEmpresa, IdArqueo, IdCaja), "Denominacion")
            Else
                ds = objnFG.Consultas(String.Format("
                    Select  IdArqueo,
                            IdCaja,
                            Denominacion,
                            Cantidad,
                            Valor
                    From caArqueoCajaEfectivoFaltanteCordobas Where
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
                objnFG.EjecutarComando(String.Format("Update caArqueoCajaEfectivoFaltanteDolares
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3} And IdArqueo = {4};",
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Cantidad"),
                                                     IdEmpresa,
                                                     IdCaja,
                                                     gcvIngresoPorDepartamento.GetFocusedRowCellValue("Denominacion"),
                                                     IdArqueo))
            Else
                objnFG.EjecutarComando(String.Format("Update caArqueoCajaEfectivoFaltanteCordobas
                                                      Set
                                                         Cantidad = {0}
                                                      Where id_empresa = {1} And IdCaja = {2} And
                                                      Denominacion = {3} And IdArqueo = {4};",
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

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            'Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case e.Button.Properties.Caption
                Case "Cerrar"
                    'gcvIngresoPorDepartamento.PostEditor() 'save the cell value to a data source
                    'gcvIngresoPorDepartamento.UpdateCurrentRow() 'update the row and raise the RowUpdated event
                    Dispose()
                Case "Aplicar Faltante"
                    If MsgBox("¿Esta seguro de Aplicar estos valores?", vbYesNo, "Elija una Opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                            UPDATE cacec
                                                            SET
                                                                cacec.Cantidad = cacec.Cantidad +
				                                                            (
					                                                            SELECT COALESCE(Q1.Cantidad,0)
					                                                            FROM caArqueoCajaEfectivoFaltanteCordobas AS Q1
					                                                            WHERE Q1.id_empresa = cacec.id_empresa AND Q1.IdArqueo = cacec.IdArqueo
					                                                            AND Q1.IdCaja = cacec.IdCaja AND Q1.Denominacion = cacec.Denominacion
				                                                            )
                                                            FROM caArqueoCajaEfectivoCordobas AS cacec
                                                            WHERE cacec.id_empresa = {0} AND cacec.IdArqueo = {1} AND cacec.IdCaja = {2} 

                                                            Update caArqueoCaja 
                                                            Set 
                                                                Aplicado = 0,
                                                                [Faltante Efectivo Cordobas] = 0,
                                                                [Faltante Efectivo Dolares] = 0,
                                                                [Faltante Documentos Cordobas] = 0,
                                                                [Faltante Documentos Dolares] = 0,
                                                                [Sobrante Efectivo Cordobas] = 0,
                                                                [Sobrante Efectivo Dolares] = 0,
                                                                [Sobrante Documentos Cordobas] = 0,
                                                                [Sobrante Documentos Dolares] = 0
                                                            Where id_empresa = {0} And 
                                                            IdCaja = {2} And 
                                                            IdArqueo = {1};

                                                            Execute spcaAplicaArqueoCaja {0},{2},{1},'{3}'", IdEmpresa, IdArqueo, IdCaja, Usuario))
                        gcvIngresoPorDepartamento.PostEditor() 'save the cell value to a data source
                        gcvIngresoPorDepartamento.UpdateCurrentRow() 'update the row and raise the RowUpdated event
                        Dispose()
                    End If
                Case "Desaplicar Faltante"
                    If MsgBox("¿Esta seguro de Desaplicar estos valores?", vbYesNo, "Elija una Opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                            UPDATE cacec
                                                            SET
                                                                cacec.Cantidad = cacec.Cantidad -
				                                                            (
					                                                            SELECT COALESCE(Q1.Cantidad,0)
					                                                            FROM caArqueoCajaEfectivoFaltanteCordobas AS Q1
					                                                            WHERE Q1.id_empresa = cacec.id_empresa AND Q1.IdArqueo = cacec.IdArqueo
					                                                            AND Q1.IdCaja = cacec.IdCaja AND Q1.Denominacion = cacec.Denominacion
				                                                            )
                                                            FROM caArqueoCajaEfectivoCordobas AS cacec
                                                            WHERE cacec.id_empresa = {0} AND cacec.IdArqueo = {1} AND cacec.IdCaja = {2} 

                                                            Update caArqueoCaja 
                                                            Set 
                                                                Aplicado = 0,
                                                                [Faltante Efectivo Cordobas] = 0,
                                                                [Faltante Efectivo Dolares] = 0,
                                                                [Faltante Documentos Cordobas] = 0,
                                                                [Faltante Documentos Dolares] = 0,
                                                                [Sobrante Efectivo Cordobas] = 0,
                                                                [Sobrante Efectivo Dolares] = 0,
                                                                [Sobrante Documentos Cordobas] = 0,
                                                                [Sobrante Documentos Dolares] = 0
                                                            Where id_empresa = {0} And 
                                                            IdCaja = {2} And 
                                                            IdArqueo = {1};

                                                            Execute spcaAplicaArqueoCaja {0},{2},{1},'{3}'", IdEmpresa, IdArqueo, IdCaja, Usuario))
                        gcvIngresoPorDepartamento.PostEditor() 'save the cell value to a data source
                        gcvIngresoPorDepartamento.UpdateCurrentRow() 'update the row and raise the RowUpdated event
                        Dispose()
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
