Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfParametroEstadoCuenta
    Dim objnFG As New nFuncionesGenerales
    Dim _Reporte As String = "Nacional"

#Region "Metodos"
    Private Sub CargarComboBoxes()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT
	                                            PC.TipoProveedor,
	                                            P.RUC,
	                                            P.[Razon Social],
	                                            P.[Gran Contribuyente],
	                                            P.[Pago Retenciones],
	                                            P.[CC Credito],
                                                P.Direccion,
												P.Telefono,
												P.Correo
                                            FROM dbo.ciProveedoresClasificacion PC INNER JOIN dbo.ciProveedores P
                                            ON PC.IdProveedor=P.IdProveedor AND PC.id_empresa=P.id_empresa
                                            WHERE PC.[id_empresa] = {0} Order By P.[Razon Social]", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "TipoProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub
#End Region
    Private Sub xfParametroEstadoCuenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarComboBoxes()
        glueProveedor.EditValue = String.Empty

        With Me.glueProveedor.Properties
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

                Dim Informe As New xrEstadoCuentaProveedor

                Informe.xrRazonSocial.Text = RazonSocial
                Informe.lblProveedor.Text = String.Concat(glueProveedor.GetSelectedDataRow("RUC").ToString(), " - ", glueProveedor.GetSelectedDataRow("Razon Social").ToString())
                Informe.lblDireccion.Text = glueProveedor.GetSelectedDataRow("Direccion").ToString()
                Informe.lblTelefono.Text = glueProveedor.GetSelectedDataRow("Telefono").ToString()
                Informe.lblCorreo.Text = glueProveedor.GetSelectedDataRow("Correo").ToString()
                ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFechaInicial.EditValue, "dd/MM/yyyy"), Format(deFechaFinal.EditValue, "dd/MM/yyyy"))
                Informe.DataSource = Nothing

                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))
                Dim FF As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                If (_Reporte = "Nacional") Then
                    Informe.DataSource = objnFG.Consultas(String.Format("Select * from fEstadoCuentaProveedorMN ({0},{1},'{2}','{3}')", glueProveedor.EditValue, IdEmpresa, Fi, FF), "EstadoCuenta")
                Else
                    Informe.DataSource = objnFG.Consultas(String.Format("Select * from fEstadoCuentaProveedor ({0},{1},'{2}','{3}')", glueProveedor.EditValue, IdEmpresa, Fi, FF), "EstadoCuenta")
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