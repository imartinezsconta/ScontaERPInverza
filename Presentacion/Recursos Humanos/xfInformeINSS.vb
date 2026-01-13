Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Public Class xfInformeINSS
    Dim objnFG As New nFuncionesGenerales
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarNominas()
        Dim ds As New DataSet

        glueCC.Properties.DataSource = Nothing
        ds = objnFG.Consultas(String.Format("Select IdNomina,Activa,Descripcion,[Tipo Nomina],[No Patronal],Dias,Elabora,Revisa,Autoriza," &
                                            "Banco,[Cuenta Banco],[Contacto Banco] From dhNominas Where id_empresa = {0}", IdEmpresa), "Nominas")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "IdNomina"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay Nóminas para este Informe", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub xfInformeINSS_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            ModuloAccesado = 2
            CargarNominas()
            CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
            tIdEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCargar.Click
        Dim ds As New DataSet

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

        Try
            If glueCC.EditValue Is Nothing Then
                MsgBox("Por favor seleccione el Id de Nómina para continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If glueCC.EditValue < 0 Then
                    MsgBox("Por favor seleccione el Id de Nómina para continuar", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirReporteINSS({0},{1},'{2}','{3}') Order By [p-apellido]",
                                                IdEmpresa, glueCC.EditValue, Fi, Ff), "InformeINSS")
            If ds.Tables(0).Rows.Count > 0 Then
                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.Columns.Item("sal-devengado").ColumnEdit = ritSaldoInicial
                gvRegistros.Columns.Item("sal-mensual").ColumnEdit = ritDebe
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("sal-devengado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "sal-devengado", "{0:n2}")
                gvRegistros.Columns.Item("sal-mensual").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "sal-mensual", "{0:n2}")
                CargarNominas()
                'glueCC.EditValue = -1
            Else
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    'Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
    '    gvRegistros.ShowRibbonPrintPreview()
    'End Sub

    Private Sub sbInforme_Click(sender As Object, e As EventArgs) Handles sbInforme.Click
        Dim ds As New DataSet
        'Dim dl As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrInformeINSS

        'dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

        Try
            If glueCC.EditValue Is Nothing Then
                MsgBox("Por favor seleccione el Id de Nómina para continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If glueCC.EditValue < 0 Then
                    MsgBox("Por favor seleccione el Id de Nómina para continuar", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirReporteINSS({0},{1},'{2}','{3}')",
            IdEmpresa, glueCC.EditValue, Fi, Ff), "InformeINSS")

            If ds.Tables(0).Rows.Count > 0 Then
                Dim Reporte As New xfReportes
                Informe.DataSource = ds.Tables(0)
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                DialogodeEspera.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    Private Sub sbComprobar_Click(sender As Object, e As EventArgs) Handles sbComprobar.Click
        Dim ds As New DataSet

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            ds = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirReporteINSS-Comprobacion]({0},{1},'{2}','{3}')",
                                                IdEmpresa, glueCC.EditValue, Fi, Ff), "InformeINSS")
            If ds.Tables(0).Rows.Count > 0 Then
                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns.Item("Total Devengado").Width = 100
                gvRegistros.Columns.Item("Total Devengado").ColumnEdit = ritSaldoInicial
                gvRegistros.Columns.Item("Salario Mensual").Width = 100
                gvRegistros.Columns.Item("Salario Mensual").ColumnEdit = ritDebe
                gvRegistros.Columns.Item("INSS").Width = 100
                gvRegistros.Columns.Item("INSS").ColumnEdit = ritINSS
                gvRegistros.Columns.Item("INSS Calculado").Width = 100
                gvRegistros.Columns.Item("INSS Calculado").ColumnEdit = ritCINSS
                gvRegistros.Columns.Item("Origen INSS").Width = 100

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Total Devengado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Devengado", "{0:n2}")
                gvRegistros.Columns.Item("Salario Mensual").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Salario Mensual", "{0:n2}")
                gvRegistros.Columns.Item("INSS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "INSS", "{0:n2}")
                gvRegistros.Columns.Item("INSS Calculado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "INSS Calculado", "{0:n2}")
                gvRegistros.Columns.Item("Origen INSS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Origen INSS", "{0:n2}")
                CargarNominas()
            Else
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    '    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
    '        Dim appPath As String
    '        Dim rs As New ADODB.Recordset
    '        Dim cnn As New ADODB.Connection
    '        Dim cString
    '        Dim fld As ADODB.field
    '        Dim xml As MSXML2.DOMDocument
    '        Dim record As MSXML2.IXMLDOMElement
    '        Dim field As MSXML2.IXMLDOMElement
    '        Dim cDataSecion As MSXML2.IXMLDOMCDATASection
    'Set cnn = New ADODB.Connection
    'appPath = App.Path
    '        If Right(appPath, 1) <> "" Then appPath = appPath & ""
    '        cString = "Provider=MSDASQL;Driver={Microsoft Text Driver (*.txt; *.csv)};DBQ=" & appPath
    '        cnn.ConnectionString = cString
    '        cnn.Open
    '        rs.Open "datos.txt", cnn
    'If Dir(appPath & "datos1.xml") <> "" Then
    '            Kill appPath & "datos1.xml"
    'End If
    '        rs.Save appPath & "datos1.xml", adPersistXML
    'Set xml = New MSXML2.DOMDocument
    'xml.loadXML "<records/>"
    'Do While Not rs.EOF
    'Set record = xml.createElement("record")
    'For Each fld In rs.Fields
    '                fldName = fld.Name
    '                fldValue = fld.Value & ""
    'Set field = xml.createElement(fldName)
    'Set cDataSection = xml.createCDATASection(fldValue)
    'field.appendChild cDataSection
    'record.appendChild field
    'Next
    '            xml.documentElement.appendChild record
    'rs.MoveNext
    '        Loop
    '        xml.Save appPath & "datos2.xml"
    'rs.Close
    'Set rs = Nothing
    'cnn.Close
    'Set cnn = Nothing
    '    End Sub
End Class