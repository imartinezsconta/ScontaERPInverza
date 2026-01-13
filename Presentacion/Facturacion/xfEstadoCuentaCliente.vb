Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfEstadoCuentaCliente
    Dim objnFG As New nFuncionesGenerales
#Region "Metodos"
    Private Sub CargarComboClientes()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Coalesce(CONVERT(INT,Q1.IdCliente),0) As IdCliente, 
                                                    Q1.IdClienteOrigen,
                                                    Q1.[RUC-Cedula], 
                                                    Q1.[Razon Social], 
                                                    Q1.IdDescuento, 
                                                    Q1.Celular, 
                                                    Q1.[Cuenta Contable] As [Cuenta x Cobrar], 
                                                    Q2.Descripcion,
                                                    Q1.Direccion,
                                                    Q1.Correo
                                            From faClientes As Q1 
                                            Inner Join cCatalogoContable As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.[Cuenta Contable] = Q2.Cuenta 
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
        gluevCliente.Columns.Clear()
        glueCliente.Properties.DataSource = ds.Tables(0)
        glueCliente.Properties.ValueMember = "IdCliente"
        glueCliente.Properties.DisplayMember = "Razon Social"
        gluevCliente.OptionsView.ColumnAutoWidth = False
        gluevCliente.BestFitColumns()
        glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub
#End Region

    Private Sub xfEstadoCuentaCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarComboClientes()
        glueCliente.EditValue = -1

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub WuiBotones_Click(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Imprimir") Then
            Try
                Dim ds As New DataSet
                Dim dt As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")

                Dim Informe As New xrEstadoCuentaCliente

                If Val(glueCliente.EditValue) > 0 Then
                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblCliente.Text = String.Concat(glueCliente.GetSelectedDataRow("RUC-Cedula").ToString(), " - ", glueCliente.GetSelectedDataRow("Razon Social").ToString())
                    Informe.lblDireccion.Text = glueCliente.GetSelectedDataRow("Direccion").ToString()
                    Informe.lblTelefono.Text = glueCliente.GetSelectedDataRow("Celular").ToString()
                    Informe.lblCorreo.Text = glueCliente.GetSelectedDataRow("Correo").ToString()
                End If

                ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                Informe.DataSource = Nothing

                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                Dim FF As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                If rgOpcion.SelectedIndex = 0 Then
                    If Val(glueCliente.EditValue) <= 0 Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT  
                                                                        	    id_empresa,
                                                                                IdCliente,
                                                                                [Razon Social],
                                                                                Direccion,
                                                                                Celular,
                                                                                Correo,
                                                                                NoDocumento,
	                                                                            Fecha,
	                                                                            TipoOperacion,
	                                                                            NoFactura,
	                                                                            Moneda,
	                                                                            CargoCordobas Debe,
	                                                                            AbonoCordobas Haber,
	                                                                            Orden
                                                                            FROM fEstadoCuentaCliente ({0},'{1}','{2}') 
                                                                            ORDER BY IdCliente,Fecha, Orden ASC;", IdEmpresa, Fi, FF), "EstadoCuenta")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT  
                                                                        	    id_empresa,
                                                                                IdCliente,
                                                                                [Razon Social],
                                                                                Direccion,
                                                                                Celular,
                                                                                Correo,
                                                                                NoDocumento,
	                                                                            Fecha,
	                                                                            TipoOperacion,
	                                                                            NoFactura,
	                                                                            Moneda,
	                                                                            CargoCordobas Debe,
	                                                                            AbonoCordobas Haber,
	                                                                            Orden
                                                                            FROM fEstadoCuentaCliente ({0},'{1}','{2}') 
                                                                            WHERE IdCliente = {3} 
                                                                            ORDER BY IdCliente,Fecha, Orden ASC;", IdEmpresa, Fi, FF, glueCliente.EditValue), "EstadoCuenta")
                    End If
                Else
                    If Val(glueCliente.EditValue) <= 0 Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                        	    id_empresa,
                                                                                IdCliente,
                                                                                [Razon Social],
                                                                                Direccion,
                                                                                Celular,
                                                                                Correo,
                                                                                NoDocumento,
	                                                                            Fecha,
	                                                                            TipoOperacion,
	                                                                            NoFactura,
	                                                                            Moneda,
	                                                                            CargoDolares Debe,
	                                                                            AbonoDolares Haber,
	                                                                            Orden
                                                                            FROM fEstadoCuentaClienteDolares ({0},'{1}','{2}') 
                                                                            ORDER BY IdCliente,Fecha, Orden ASC", IdEmpresa, Fi, FF), "EstadoCuenta")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                        	    id_empresa,
                                                                                IdCliente,
                                                                                [Razon Social],
                                                                                Direccion,
                                                                                Celular,
                                                                                Correo,
                                                                                NoDocumento,
	                                                                            Fecha,
	                                                                            TipoOperacion,
	                                                                            NoFactura,
	                                                                            Moneda,
	                                                                            CargoDolares Debe,
	                                                                            AbonoDolares Haber,
	                                                                            Orden
                                                                            FROM fEstadoCuentaClienteDolares ({0},'{1}','{2}') 
                                                                            WHERE IdCliente = {3} 
                                                                            ORDER BY IdCliente,Fecha, Orden ASC", IdEmpresa, Fi, FF, glueCliente.EditValue), "EstadoCuenta")
                    End If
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

                'If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                'Informe.Margins = Margenes
                Informe.xrTitulo.Text = String.Format("Período del: {0} al {1}",
                                                      Format(deFI.EditValue, "dd/MM/yyyy"),
                                                      Format(deFF.EditValue, "dd/MM/yyyy"))
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                If Val(glueCliente.EditValue) > 0 Then
                    Informe.ReportFooter.Visible = False
                Else
                    Informe.ReportFooter.Visible = True
                End If
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
                'Else
                '    DialogodeEspera.Close()
                '    MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'End If

            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        Else
            Close()
        End If
    End Sub
End Class