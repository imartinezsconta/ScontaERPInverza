Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfcaROCVerRetencionesAplicadas
    Dim objnFG As New nFuncionesGenerales
    Public IdROC As Integer
    Public ROC As String
    Public Moneda As String


    Public Sub CargarDatos()
        Dim ds As New DataSet

        'If Moneda = "C$" Then
        ds = objnFG.Consultas(String.Format("Select Q1.IdRetencion,
                                                        Q1.IdFactura,
                                                        Q1.Referencia,
                                                        Q2.Descripcion,
                                                        Q1.Moneda,
                                                        Q1.[Monto C$],
                                                        Q1.[Monto USD$]
                                                 From caROCRetenciones As Q1 
                                                 Inner Join faRetenciones As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And
                                                    Q1.IdRetencion = Q2.IdRetencion 
                                                 Where Q1.id_empresa = {0} And 
                                                 Q1.IdROC = {1} And Q1.ROC = '{2}' ",
                                            IdEmpresa, IdROC, ROC), "ROCRetenciones")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Monto C$").Summary.Add(Data.SummaryItemType.Sum, "Monto C$")
        gvDatos.Columns.Item("Monto USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto USD$")
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfcaROCVerRetencionesAplicadas_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        'CargarAuxiliares()
        Habilitar(True)

        With Me.glueSeccion.Properties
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

    Private Sub glueSeccion_Popup(sender As Object, e As EventArgs) Handles glueSeccion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
