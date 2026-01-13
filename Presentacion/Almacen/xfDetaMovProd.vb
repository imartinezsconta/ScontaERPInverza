Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Public Class xfDetaMovProd
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdBodega,Descripcion,Responsable 
                                             From ciBodegas Where Activa = 1 and id_empresa = {0}", IdEmpresa), "Bodegas")
        LuevBodegas.Columns.Clear()
        LueBodegas.Properties.DataSource = ds.Tables(0)
        LueBodegas.Properties.ValueMember = "IdBodega"
        LueBodegas.Properties.DisplayMember = "Descripcion"
        LuevBodegas.OptionsView.ColumnAutoWidth = False
        LuevBodegas.BestFitColumns()
        LueBodegas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto As Id,[Codigo Anterior],Descripcion,[Unidad Medida] 
                               From ciCatalogoEP Where Activa = 1 And Transaccional = 1 and id_empresa = {0}", IdEmpresa), "Productos")
        gluevProductos.Columns.Clear()
        glueProductos.Properties.DataSource = ds.Tables(0)
        glueProductos.Properties.ValueMember = "Id"
        glueProductos.Properties.DisplayMember = "Descripcion"
        gluevProductos.OptionsView.ColumnAutoWidth = False
        gluevProductos.BestFitColumns()
        glueProductos.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.EjecutarComando(String.Format("Execute spConsultarDetaMov {4},'{0}','{1}',{2},'{3}'", Fi, Ff, LueBodegas.EditValue, glueProductos.EditValue, IdEmpresa))
            objnFG.ConsultaEspecial(dsm, String.Format("SELECT  Fecha, Documento, Referencia, Id, [Unidad Medida], [Saldo Inicial], [Costo Saldo Inicial], " &
                                                                "[Total Saldo Inicial], Entrada, [Costo Entrada], [Total Entrada], [Traslado +], " &
                                                                "[Costo Traslado +], [Total Traslado +], Salida, [Costo Salida], [Total Salida], [Traslado -], " &
                                                                "[Costo Traslado -], [Total Traslado -], Saldo, [Total Saldo], [Costo Promedio] " &
                                                       "FROM ciCorreccionCPEyExistenciaxFecha where id_empresa = {1} " &
                                                       "ORDER BY IdBodega, Fecha, [Tipo Movimiento], Documento, Linea, Id", glueProductos.EditValue, IdEmpresa), "Movimientos")
            If dsm.Tables("Movimientos").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Movimientos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfEntradas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me.glueProductos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.LueBodegas.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        CargarAP()
        CargarAuxiliares()

        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        If Rol = "Jefe de Almacenes y Seguridad" Or Usuario = "imartinez" Or Usuario = "mbarboza" Then
            sbVerificarCP.Enabled = True
        Else
            sbVerificarCP.Enabled = False
        End If
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        If IsNothing(glueProductos.EditValue) Then
            'glueProductos.EditValue.ToString = "-1"
            MsgBox("Debe elegir el Artículo que quiere consultar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueProductos.Focus()
        ElseIf IsNothing(LueBodegas.EditValue) Then
            'LueBodegas.EditValue = -1
            MsgBox("Debe elegir la bodega donde se quiere consultar el Artículo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            LueBodegas.Focus()
        Else
            ActualizarAP()
        End If
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        'Dim Informe As New xrDetaMovProd

        'Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        'Informe.xlEmpresa.Text = RazonSocial
        'Informe.xlTitulo.Text = "Consulta e Impresión de Movimientos por Bodega y Artículo"
        'Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        'Informe.xlBodega.Text = String.Format("Bodega: {0} -- {1} -- {2}", LueBodegas.EditValue, LuevBodegas.GetFocusedRowCellValue("Descripcion"), LuevBodegas.GetFocusedRowCellValue("Responsable"))
        'Informe.xlProducto.Text = String.Format("Artículo: {0} -- {1} -- ({2})", glueProductos.EditValue, gluevProductos.GetFocusedRowCellValue("Descripcion"), gluevProductos.GetFocusedRowCellValue("Unidad Medida"))
        'Dim ReportingTool As New ReportPrintTool(Informe)
        'ReportingTool.ShowPreviewDialog()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbVerificarCP_Click(sender As Object, e As EventArgs) Handles sbVerificarCP.Click
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            objnFG.EjecutarComando(String.Format("Execute spCorreccionCPyExistenciaxFechaxBodega {4},'{0}','{1}',{2},'{3}'", Fi, Ff, LueBodegas.EditValue, glueProductos.EditValue, IdEmpresa))
            ActualizarAP()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub LueBodegas_Popup(sender As Object, e As EventArgs) Handles LueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class