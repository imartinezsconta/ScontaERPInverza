Imports DevExpress
Imports DevExpress.Utils
Imports System.IO
Imports Entidades
Imports Negocio
Imports System.Xml
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid

Public Class xfTasaCambio
    Dim objnFG As New nFuncionesGenerales
    Dim objeTC As New e_cTasaCambio
    Dim objnTC As New nTasaCambio
    Dim rteFEcha As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim rteCO As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim rteVC As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim rteVV As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim rteTP As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim Texto As StringReader
    Dim Buscar As New OpenFileDialog

    Private Sub CargarDatos()
        Dim ds As New DataSet
        'ds = objnFG.Consultas(String.Format("Select Fecha,ValorOficial,ValorCompra,ValorVenta,TasaPromedio From cTasaCambio Where Year(Fecha) = {0} And Month(Fecha) Between {1} And {2} Order By Fecha Desc", Year(Now()), Month(Now()), Month(Now()) + 1), "TasaCambio")
        ds = objnFG.Consultas(String.Format("Select Fecha,
                                                    ValorOficial,
                                                    ValorCompra,
                                                    ValorVenta,
                                                    Coalesce(TasaPromedio ,0) As TasaPromedio
                                            From cTasaCambio 
                                            Where Year(Fecha) 
                                            Between {0} And {1} 
                                            Order By Fecha Desc",
                                            Year(deFecha.EditValue) - 1,
                                            Year(deFecha.EditValue) + 1), "TasaCambio")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        rteFEcha.Mask.MaskType = XtraEditors.Mask.MaskType.DateTime
        rteFEcha.Mask.EditMask = "d"
        rteCO.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        rteCO.Mask.EditMask = "n2"
        rteVC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        rteVC.Mask.EditMask = "n2"
        rteVV.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        rteVV.Mask.EditMask = "n2"
        rteTP.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        rteTP.Mask.EditMask = "n2"
        gvRegistros.Columns("Fecha").ColumnEdit = rteFEcha
        gvRegistros.Columns("ValorOficial").ColumnEdit = rteCO
        gvRegistros.Columns("ValorCompra").ColumnEdit = rteVC
        gvRegistros.Columns("ValorVenta").ColumnEdit = rteVV
        gvRegistros.Columns("TasaPromedio").ColumnEdit = rteTP
        gvRegistros.BestFitColumns()
    End Sub

    'Private Sub ProcesarArchivoXLS()
    '    Try
    '        Dim DialogodeEspera As New WaitDialogForm("Procesando datos del archivo", "Por favor, espere ¡¡¡")
    '        Dim i As Integer = 0
    '        Dim j As Integer = 8
    '        Dim Fecha As Date
    '        Dim ValorCompra As Double
    '        Libro = XL.Workbooks.Open(Buscar.FileName)
    '        Hojas = Libro.Worksheets(1)

    '        For i = 1 To 35
    '            If Hojas.Cells(j, 1).Value = Nothing Then
    '                DialogodeEspera.Close()
    '                Exit Sub
    '            Else
    '                Fecha = Hojas.Cells(j, 1).Value.ToString
    '                ValorCompra = Hojas.Cells(j, 2).Value.ToString

    '                objeTC.Fecha = Fecha
    '                objeTC.ValorOficial = ValorCompra
    '                objeTC.ValorCompra = 0
    '                objeTC.ValorVenta = 0
    '                objeTC.TasaPromedio = 0
    '                objeTC.Uc = Usuario
    '                objeTC.Um = Usuario
    '                Try
    '                    objnTC.ac_TasaCambio(objeTC)
    '                Catch ex As Exception
    '                    acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
    '                End Try
    '            End If
    '            j = j + 1
    '        Next

    '    Catch ex As Exception
    '        acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
    '    End Try
    '    Libro.Close()
    'End Sub

    Private Sub xfTasaCambio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim i As Integer = 0
        deFecha.EditValue = Now
        CargarDatos()
    End Sub

    'Private Sub sbImportarDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImportarDatos.Click

    '    Buscar.Multiselect = False
    '    Buscar.Filter = "Archivo de Excel (*.xls)|*.xls|Archivo de Excel (*.xlsx)|*.xlsx"
    '    Buscar.Title = "Seleccionar Archivo"

    '    If Buscar.ShowDialog = Windows.Forms.DialogResult.OK Then
    '        ProcesarArchivoXLS()
    '        objnTC.spTCPromedio(objeTC.Fecha, Usuario)
    '        CargarDatos()
    '    End If
    'End Sub

    'Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
    '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
    '    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
    '    Dim Informe As New xrTasaCambio

    '    Informe.DataSource = Nothing
    '    Informe.DataSource = objnTC.ImprimirTC

    '    If Informe.RowCount > 0 Then
    '        Dim Reporte As New xfReportes
    '        Informe.Margins = Margenes
    '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
    '        Informe.CreateDocument()
    '        Reporte.WindowState = FormWindowState.Maximized
    '        DialogodeEspera.Close()
    '        Reporte.ShowDialog()
    '    Else
    '        DialogodeEspera.Close()
    '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
    '    End If
    'End Sub

    Private Sub sbImp_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrTasaCambio With {
            .DataSource = Nothing
        }
        Informe.DataSource = objnTC.ImprimirTC

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir")
        End If
    End Sub

    Public Sub ObtenerTC_Tabla()
        Dim objServ As New ServicioTC.Tipo_Cambio_BCNSoapClient  'Servicio.Tipo_Cambio_BCNSoapClient
        Dim objElement As XmlElement
        Dim xmlNodLista As XmlNodeList
        Dim Fecha As Date
        Dim Valor As Double
        'Dim dt As New DataTable
        Try

            'CONSUMIMOS EL SERVICIO
            objElement = objServ.RecuperaTC_Mes(Year(deFecha.EditValue), Month(deFecha.EditValue))
            xmlNodLista = objElement.GetElementsByTagName("Tc")

            For IntVal As Integer = 0 To xmlNodLista.Count - 1
                Fecha = Convert.ToDateTime(xmlNodLista.Item(IntVal).ChildNodes(0).InnerText)
                Valor = Val(xmlNodLista.Item(IntVal).ChildNodes(1).InnerText)

                objeTC.Fecha = Fecha
                objeTC.ValorOficial = Valor
                objeTC.ValorCompra = 0
                objeTC.ValorVenta = 0
                objeTC.TasaPromedio = 0
                objeTC.Uc = Usuario
                objeTC.Um = Usuario
                objnTC.ac_TasaCambio(objeTC)
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function CargarManual() As Integer
        Try
            Dim j As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "TasaPromedio") = 0 Then
                    objeTC.Fecha = gvRegistros.GetRowCellValue(i, "Fecha")
                    objeTC.ValorOficial = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "ValorOficial")), 0, gvRegistros.GetRowCellValue(i, "ValorOficial"))
                    objeTC.ValorCompra = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "ValorCompra")), 0, gvRegistros.GetRowCellValue(i, "ValorCompra"))
                    objeTC.ValorVenta = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "ValorVenta")), 0, gvRegistros.GetRowCellValue(i, "ValorVenta"))
                    objeTC.TasaPromedio = 0
                    objeTC.Uc = Usuario
                    objeTC.Um = Usuario
                    objnTC.ac_TasaCambio(objeTC)
                    j = j + 1
                End If
            Next i
            CargarManual = j
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarManual = 0
        End Try
    End Function

    Private Sub sbCTC_Click(sender As Object, e As EventArgs) Handles sbCTC.Click
        Dim j As Integer = 0
        'ObtenerTC_Tabla()
        'objnTC.spTCPromedio(objeTC.Fecha, Usuario)
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "TasaPromedio") = 0 Then
                    j = j + 1
                End If
            Next i

            If j = 0 Then
                ObtenerTC_Tabla()
                objnTC.spTCPromedio(objeTC.Fecha, Usuario)
                CargarDatos()
                MsgBox("Operación Realizada con Exito", MsgBoxStyle.OkOnly)
            Else
                If CargarManual() > 0 Then
                    objnTC.spTCPromedio(objeTC.Fecha, Usuario)
                    CargarDatos()
                    MsgBox("Operación Realizada con Exito, la carga se realizó de forma manual", MsgBoxStyle.OkOnly)
                Else
                    MsgBox("No se pudo cargar la Tasa de Cambio, por favor verifique")
                End If
            End If

            'objnTC.spTCPromedio(objeTC.Fecha, Usuario)
            ''objnFG.EjecutarComando(String.Format("Execute spDescargarTC {0},{1},'{2}'", Year(deFecha.EditValue), Month(deFecha.EditValue), Usuario))
            ''objnTC.spTCPromedio(deFecha.EditValue.ToString, Usuario)
            'CargarDatos()
            'MsgBox("Operación Realizada con Exito", MsgBoxStyle.OkOnly)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvRegistros.RowUpdated
        Try
            objeTC.Fecha = gvRegistros.GetFocusedRowCellValue("Fecha")
            objeTC.ValorOficial = gvRegistros.GetFocusedRowCellValue("ValorOficial")
            objeTC.ValorCompra = gvRegistros.GetFocusedRowCellValue("ValorCompra")
            objeTC.ValorVenta = gvRegistros.GetFocusedRowCellValue("ValorVenta")
            objeTC.TasaPromedio = gvRegistros.GetFocusedRowCellValue("TasaPromedio")
            'objeTC.TasaPromedio = 0
            objeTC.Uc = Usuario
            objeTC.Um = Usuario

            objnTC.ac_TasaCambio(objeTC)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbImp_Click_1(sender As Object, e As EventArgs) Handles sbImp.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrTasaCambio With {
            .DataSource = Nothing
        }
        Informe.DataSource = objnTC.ImprimirTC

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Informe.xrRazonSocial.Text = RazonSocial
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir")
        End If
    End Sub

    Private Sub gvRegistros_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvRegistros.InitNewRow
        Try
            Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("ValorOficial"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("ValorCompra"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("ValorVenta"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TasaPromedio"), 0)
            deFecha.Enabled = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class