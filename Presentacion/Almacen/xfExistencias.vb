Imports System.IO
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfExistencias
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub CargarParametros()
        Dim ds As New DataSet

        Try
            'Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            'Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))


            'Cargar Linea de Productos
            ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,Descripcion,Nivel From ciCatalogoEP Where id_empresa = {0} And Activa = 1 And Nivel = 1", IdEmpresa), "Linea")
            gluevLinea.Columns.Clear()
            glueLineas.Properties.DataSource = ds.Tables(0)
            glueLineas.Properties.ValueMember = "IdEquipoProducto"
            glueLineas.Properties.DisplayMember = "Descripcion"
            gluevLinea.BestFitColumns()
            glueLineas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,Descripcion,Nivel From ciCatalogoEP Where id_empresa = {0} And Activa = 1 And Nivel = 2", IdEmpresa), "Clasificacion")
            gluevClasificacion.Columns.Clear()
            glueClasificacion.Properties.DataSource = ds.Tables(0)
            glueClasificacion.Properties.ValueMember = "IdEquipoProducto"
            glueClasificacion.Properties.DisplayMember = "Descripcion"
            gluevClasificacion.BestFitColumns()
            glueClasificacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdEquipoProducto,[Codigo Alterno],Descripcion,[Unidad Medida],Nivel,[Codigo SAC],Minimo,Maximo " &
                                                "From ciCatalogoEP Where id_empresa = {0} And Activa = 1 And Nivel = 3", IdEmpresa), "Productos")
            gluevProductos.Columns.Clear()
            glueProductos.Properties.DataSource = ds.Tables(0)
            glueProductos.Properties.ValueMember = "IdEquipoProducto"
            glueProductos.Properties.DisplayMember = "Descripcion"
            gluevProductos.BestFitColumns()
            glueProductos.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdBodega,Descripcion,Activa,[Bodega Principal],[Bodega Regalias],Ubicacion,Responsable from ciBodegas where id_empresa = {0}", IdEmpresa), "Bodegas")
            gluevBodegas.Columns.Clear()
            glueBodegas.Properties.DataSource = ds.Tables(0)
            glueBodegas.Properties.ValueMember = "IdBodega"
            glueBodegas.Properties.DisplayMember = "Descripcion"
            gluevBodegas.BestFitColumns()
            glueBodegas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueLineas_Click(sender As Object, e As EventArgs) Handles glueLineas.Click
        gluevLinea.BestFitColumns()
        glueLineas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfExistencias_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        CargarParametros()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim FF As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Visualizar Datos"
                    Dim IdB As Integer = IIf(glueBodegas.EditValue = Nothing, 0, glueBodegas.EditValue)
                    'CargarAP()
                    ModuloAccesado = 7
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                    ds = objnFG.Consultas(String.Format("SELECT * FROM dbo.fExistenciaInventarioxRangoFecha({0},'{1}','{2}',{3},'{4}','{5}','{6}');", IdEmpresa, Fi,
                                                        FF, IdB,
                                                        IIf(glueProductos.EditValue = "-1", "", glueProductos.EditValue),
                                                        IIf(glueLineas.EditValue = "-1", "", glueLineas.EditValue),
                                                        IIf(glueClasificacion.EditValue = "-1", "", glueClasificacion.EditValue)), "Existencias")
                    If ds.Tables(0).Rows.Count > 0 Then
                        gvRegistros.Columns.Clear()
                        gcRegistros.DataSource = ds.Tables(0)
                        gvRegistros.OptionsView.ColumnAutoWidth = False
                        gvRegistros.BestFitColumns()
                    Else
                        MsgBox("No hay datos para Consultar", vbOKOnly, "Advertencia")
                    End If
                Case "Imprimir Existencias"
                    Exit Sub
                Case "Imprimir Saldo Valores"
                    Exit Sub
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBodegas_Popup(sender As Object, e As EventArgs) Handles glueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueClasificacion_Popup(sender As Object, e As EventArgs) Handles glueClasificacion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueLineas_Popup(sender As Object, e As EventArgs) Handles glueLineas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
