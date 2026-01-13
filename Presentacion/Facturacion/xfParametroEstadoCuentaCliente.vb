Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfParametroEstadoCuentaCliente
    Dim objnFG As New nFuncionesGenerales
    Dim _Reporte As String = "Nacional"

#Region "Metodos"

    'Private Sub CargarSaldoInicial()
    '    Dim ds As New DataSet
    '    ds = objnFG.Consultas(String.Format("  SELECT  Q1.IdCliente, Q1.Fecha, 
    '                                             CASE WHEN Q1.Moneda = 'Córdoba' THEN   
    '                                                  COALESCE (SUM(Q1.[Total Factura]),0)
    '                                             ELSE
    '                                                  COALESCE (SUM(Q1.[Total Factura USD] * Q1.[Tipo Cambio]),0)	
    '                                    END AS SaldoInicial				
    '                                            FROM  faFacturas AS Q1 
    '                                            WHERE Q1.id_empresa = {0} 
    '                                            GROUP BY Q1.IdCliente,Q1.Fecha,Q1.Moneda,Q1.[Total Factura],Q1.[Total Factura USD],Q1.[Tipo Cambio]", IdEmpresa), "SaldoInicial")
    '    gluevSaldoInicial.Columns.Clear()
    '    glueSaldoInicial.Properties.DataSource = ds.Tables(0)
    '    glueSaldoInicial.Properties.ValueMember = "IdCliente"
    '    glueSaldoInicial.Properties.DisplayMember = "SaldoInicial"
    '    gluevSaldoInicial.OptionsView.ColumnAutoWidth = False
    '    gluevSaldoInicial.BestFitColumns()
    '    glueSaldoInicial.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    Private Sub CargarCliente()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("  SELECT   Q1.IdCliente, 
                                                        Q1.IdClienteOrigen,
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar], 
                                                        Q2.Descripcion,
                                                        Q1.Direccion,
                                                        Q1.telefono
                                                FROM   faClientes AS Q1 
                                                INNER JOIN cCatalogoContable AS Q2 ON 
                                                           Q1.id_empresa        = Q2.id_empresa AND 
                                                           Q1.[Cuenta Contable] = Q2.Cuenta 
                                                WHERE      Q1.id_empresa = {0}", IdEmpresa), "Clientes")
        gluevCliente.Columns.Clear()
        glueCliente.Properties.DataSource = ds.Tables(0)
        glueCliente.Properties.ValueMember = "IdCliente"
        glueCliente.Properties.DisplayMember = "Razon Social"
        gluevCliente.OptionsView.ColumnAutoWidth = False
        gluevCliente.BestFitColumns()
        glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub
#End Region
    Private Sub xfParametroEstadoCuentaCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarCliente()
        glueCliente.EditValue = String.Empty

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then

            Try
                Dim ds As New DataSet
                Dim dt As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")

                Dim Informe As New XrReporteEstadodeCuentaCliente
                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))
                Dim FF As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0}  al:  {1}", Format(deFechaInicial.EditValue, "dd/MM/yyyy"), Format(deFechaFinal.EditValue, "dd/MM/yyyy"))
                Informe.xrangoinicial.Text = String.Format(Format(deFechaInicial.EditValue, "dd/MM/yyyy"))
                Informe.xrRazonSocial.Text = RazonSocial
                'Informe.lblCliente.Text = String.Concat(glueCliente.GetSelectedDataRow("Razon Social").ToString(), " - ", glueCliente.GetSelectedDataRow("Razon Social").ToString())
                Informe.lblCliente.Text = glueCliente.GetSelectedDataRow("Razon Social").ToString()
                Informe.lblRUC.Text = glueCliente.GetSelectedDataRow("RUC-Cedula").ToString()
                Informe.lblDireccion.Text = glueCliente.GetSelectedDataRow("Direccion").ToString()
                Informe.lblTelefono.Text = glueCliente.GetSelectedDataRow("telefono").ToString()
                ds = objnFG.Consultas(String.Format("SELECT Logo FROM mseEmpresas WHERE id_empresa = {0}", IdEmpresa), "Logo")

                Informe.DataSource = Nothing

                If (_Reporte = "Nacional") Then
                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM ReporteEstadoCuentaClienteMN ({0},{1},'{2}','{3}')", glueCliente.EditValue, IdEmpresa, Fi, FF), "EstadoCuentaClienteMN")
                Else
                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM ReporteEstadoCuentaCliente ({0},{1},'{2}','{3}')", glueCliente.EditValue, IdEmpresa, Fi, FF), "EstadoCuentaCliente")
                End If

                If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                    Informe.xrpbLogo.Image = Nothing
                Else
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                End If

                If Informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    'Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                Else
                    DialogodeEspera.Close()
                    MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        Else
            Close()
        End If
    End Sub

    Private Sub RadioGroup1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RadioGroup1.SelectedIndexChanged
        Dim valor As RadioGroup = CType(sender, RadioGroup)
        If (valor.SelectedIndex = 0) Then
            _Reporte = "Nacional"
        Else
            _Reporte = "Original"
        End If
    End Sub
End Class