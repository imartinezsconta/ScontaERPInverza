Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors
Imports DevExpress

Partial Public Class xfConstanciaCompraCirculacion
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfConstanciaCompraCirculacion_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarPS()
        rgOpciones.SelectedIndex = 0

        With Me.glueEmp.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarPS()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.IdFactura,
                                                    Q1.NoFactura,
                                                    Q1.Descripcion,
                                                    Q1.[Cliente Contado],
				                                    Q3.Marca, 
				                                    Q3.Modelo, 
				                                    Q3.Clase, 
				                                    Q3.Color, 
				                                    Q3.Chasis, 
				                                    Q3.Motor, 
				                                    Q3.VIN, 
				                                    Q3.Cilindros,
				                                    Q3.Cilindraje, 
				                                    Q3.Combustible, 
				                                    Q3.[Numero Asiento], 
				                                    Q3.[Numero Pasajeros],
				                                    Q3.Declaracion, 
				                                    Q3.[Año]
                                            From faFacturas As Q1 
                                            Inner Join faFacturasDetalle As Q2 On
                                                Q2.id_empresa = Q1.id_empresa And
                                                Q2.IdFactura = Q1.IdFactura
                                            Inner Join ciCatalogoEP As Q3 On
                                                Q3.id_empresa = Q2.id_empresa And
                                                Q3.IdEquipoProducto = Q2.IdEquipoProducto
                                            Where Q1.id_empresa = {0} AND Q2.IdEquipoProducto IN 
                                            (
	                                            SELECT cce.IdEquipoProducto
	                                            FROM ciCatalogoEP AS cce
	                                            WHERE cce.id_empresa = {0} AND 
	                                            cce.Marca <> '' AND cce.Marca IS NOT NULL	
                                            )
                                            And Q3.Marca <> '' And Q3.Marca IS NOT NULL;", IdEmpresa), "Cat")
            If ds.Tables(0).Rows.Count > 0 Then
                gluevEmp.Columns.Clear()
                glueEmp.Properties.DataSource = ds.Tables(0)
                glueEmp.Properties.ValueMember = "IdFactura"
                glueEmp.Properties.DisplayMember = "Cliente Contado"
                glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
                gluevEmp.BestFitColumns()
                glueEmp.Properties.BestFitMode = XtraEditors.Controls.BestFitMode.BestFitResizePopup
                glueEmp.Select()
            Else
                MsgBox("No hay facturas registradas para vehículos, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dl As New DataSet
            Dim Texto As String = String.Empty

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(35, 35, 35, 35)

                    Dim Informe = New xrConstanciaCompraCirculacion
                    Dim InformeSol = New xrSolicitudFinesTransito
                    Dim InformeActa = New xrActadeEntrega
                    Dim Reporte As New xfReportes

                    dl = objnFG.Consultas(String.Format("Select Logo,ruc From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirFacturas({0},'{1}');", IdEmpresa, glueEmp.EditValue), "Constancia")

                    If rgOpciones.SelectedIndex = 0 Then
                        Texto = Informe.XrRichText1.Rtf
                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrpbLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xrpbLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        Texto = Replace(Texto, "[AVehiculo]", ds.Tables(0).Rows(0).Item("Año Vehiculo"))
                        Texto = Replace(Texto, "[Razon Social]", ds.Tables(0).Rows(0).Item("Cliente"))
                        Texto = Replace(Texto, "[Marca]", ds.Tables(0).Rows(0).Item("Marca"))
                        Texto = Replace(Texto, "[Modelo]", ds.Tables(0).Rows(0).Item("Modelo"))
                        Texto = Replace(Texto, "[Color]", ds.Tables(0).Rows(0).Item("Color"))
                        Texto = Replace(Texto, "[Tipo]", ds.Tables(0).Rows(0).Item("Tipo Vehiculo"))
                        Texto = Replace(Texto, "[Chasis]", ds.Tables(0).Rows(0).Item("Chasis"))
                        Texto = Replace(Texto, "[Motor]", ds.Tables(0).Rows(0).Item("Motor"))
                        Texto = Replace(Texto, "[VIN]", ds.Tables(0).Rows(0).Item("VIN"))
                        Texto = Replace(Texto, "[Cilindros]", ds.Tables(0).Rows(0).Item("Cilindros"))
                        Texto = Replace(Texto, "[Combustible]", ds.Tables(0).Rows(0).Item("Combustible"))
                        Texto = Replace(Texto, "[Pasajeros]", ds.Tables(0).Rows(0).Item("Numero Pasajeros"))
                        Texto = Replace(Texto, "[Cilindraje]", ds.Tables(0).Rows(0).Item("Cilindraje"))
                        Texto = Replace(Texto, "[Tipo Compra]", ds.Tables(0).Rows(0).Item("Tipo Pago"))
                        Texto = Replace(Texto, "[Dia]", Microsoft.VisualBasic.Day(Now))
                        Texto = Replace(Texto, "[Mes]", MonthName(Microsoft.VisualBasic.Month(Now)))
                        Texto = Replace(Texto, "[Ano]", Microsoft.VisualBasic.Year(Now))
                        Texto = Replace(Texto, "[Declaracion]", ds.Tables(0).Rows(0).Item("Declaracion"))
                        Texto = Replace(Texto, "[NoFactura]", ds.Tables(0).Rows(0).Item("NoFactura"))
                        Texto = Replace(Texto, "[Velocidades]", ds.Tables(0).Rows(0).Item("Velocidades"))

                        Informe.XrRichText1.Rtf = Texto

                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    ElseIf rgOpciones.SelectedIndex = 1 Then
                        Texto = InformeSol.XrRichText1.Rtf
                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            InformeSol.xrpbLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                InformeSol.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                InformeSol.xrpbLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        Texto = Replace(Texto, "[AVehiculo]", ds.Tables(0).Rows(0).Item("Año Vehiculo"))
                        Texto = Replace(Texto, "[Razon Social]", ds.Tables(0).Rows(0).Item("Cliente"))
                        Texto = Replace(Texto, "[Marca]", ds.Tables(0).Rows(0).Item("Marca"))
                        Texto = Replace(Texto, "[Modelo]", ds.Tables(0).Rows(0).Item("Modelo"))
                        Texto = Replace(Texto, "[Color]", ds.Tables(0).Rows(0).Item("Color"))
                        Texto = Replace(Texto, "[Tipo]", ds.Tables(0).Rows(0).Item("Tipo Vehiculo"))
                        Texto = Replace(Texto, "[Chasis]", ds.Tables(0).Rows(0).Item("Chasis"))
                        Texto = Replace(Texto, "[Motor]", ds.Tables(0).Rows(0).Item("Motor"))
                        Texto = Replace(Texto, "[VIN]", ds.Tables(0).Rows(0).Item("VIN"))
                        Texto = Replace(Texto, "[Cilindros]", ds.Tables(0).Rows(0).Item("Cilindros"))
                        Texto = Replace(Texto, "[Combustible]", ds.Tables(0).Rows(0).Item("Combustible"))
                        Texto = Replace(Texto, "[Pasajeros]", ds.Tables(0).Rows(0).Item("Numero Pasajeros"))
                        Texto = Replace(Texto, "[Cilindraje]", ds.Tables(0).Rows(0).Item("Cilindraje"))
                        Texto = Replace(Texto, "[Tipo Compra]", ds.Tables(0).Rows(0).Item("Tipo Pago"))
                        Texto = Replace(Texto, "[Dia]", Microsoft.VisualBasic.Day(Now))
                        Texto = Replace(Texto, "[Mes]", MonthName(Microsoft.VisualBasic.Month(Now)))
                        Texto = Replace(Texto, "[Ano]", Microsoft.VisualBasic.Year(Now))
                        Texto = Replace(Texto, "[Declaracion]", ds.Tables(0).Rows(0).Item("Declaracion"))
                        Texto = Replace(Texto, "[NoFactura]", ds.Tables(0).Rows(0).Item("NoFactura"))
                        Texto = Replace(Texto, "[Velocidades]", ds.Tables(0).Rows(0).Item("Velocidades"))

                        InformeSol.XrRichText1.Rtf = Texto

                        InformeSol.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = InformeSol.PrintingSystem
                        InformeSol.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        Texto = InformeActa.XrRichText1.Rtf
                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            InformeActa.xrpbLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                InformeActa.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                InformeActa.xrpbLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        Texto = Replace(Texto, "[AVehiculo]", ds.Tables(0).Rows(0).Item("Año Vehiculo"))
                        Texto = Replace(Texto, "[Razon Social]", ds.Tables(0).Rows(0).Item("Cliente"))
                        Texto = Replace(Texto, "[Marca]", ds.Tables(0).Rows(0).Item("Marca"))
                        Texto = Replace(Texto, "[Modelo]", ds.Tables(0).Rows(0).Item("Modelo"))
                        Texto = Replace(Texto, "[Color]", ds.Tables(0).Rows(0).Item("Color"))
                        Texto = Replace(Texto, "[Tipo]", ds.Tables(0).Rows(0).Item("Tipo Vehiculo"))
                        Texto = Replace(Texto, "[Chasis]", ds.Tables(0).Rows(0).Item("Chasis"))
                        Texto = Replace(Texto, "[Motor]", ds.Tables(0).Rows(0).Item("Motor"))
                        Texto = Replace(Texto, "[VIN]", ds.Tables(0).Rows(0).Item("VIN"))
                        Texto = Replace(Texto, "[Cilindros]", ds.Tables(0).Rows(0).Item("Cilindros"))
                        Texto = Replace(Texto, "[Combustible]", ds.Tables(0).Rows(0).Item("Combustible"))
                        Texto = Replace(Texto, "[Pasajeros]", ds.Tables(0).Rows(0).Item("Numero Pasajeros"))
                        Texto = Replace(Texto, "[Cilindraje]", ds.Tables(0).Rows(0).Item("Cilindraje"))
                        Texto = Replace(Texto, "[Tipo Compra]", ds.Tables(0).Rows(0).Item("Tipo Pago"))
                        Texto = Replace(Texto, "[Dia]", Microsoft.VisualBasic.Day(Now))
                        Texto = Replace(Texto, "[Mes]", MonthName(Microsoft.VisualBasic.Month(Now)))
                        Texto = Replace(Texto, "[Ano]", Microsoft.VisualBasic.Year(Now))
                        Texto = Replace(Texto, "[Declaracion]", ds.Tables(0).Rows(0).Item("Declaracion"))
                        Texto = Replace(Texto, "[NoFactura]", ds.Tables(0).Rows(0).Item("NoFactura"))
                        Texto = Replace(Texto, "[Velocidades]", ds.Tables(0).Rows(0).Item("Velocidades"))
                        Texto = Replace(Texto, "[Vendedor]", ds.Tables(0).Rows(0).Item("Vendedor"))
                        Texto = Replace(Texto, "[Cedula]", ds.Tables(0).Rows(0).Item("Cedula"))

                        Texto = Replace(Texto, "[Clase]", teClase.EditValue)
                        Texto = Replace(Texto, "[Traccion]", teTraccion.EditValue)
                        Texto = Replace(Texto, "[Encendido]", teEncendido.EditValue)
                        Texto = Replace(Texto, "[Freno Delantero]", teFrenoDelantero.EditValue)
                        Texto = Replace(Texto, "[Freno Trasero]", teFrenoTrasero.EditValue)

                        InformeActa.XrRichText1.Rtf = Texto

                        InformeActa.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = InformeActa.PrintingSystem
                        InformeActa.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueEmp_Popup(sender As Object, e As EventArgs) Handles glueEmp.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub rgOpciones_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpciones.SelectedIndexChanged
        If rgOpciones.SelectedIndex = 0 Or rgOpciones.SelectedIndex = 1 Then
            gcActa.Enabled = False
            teClase.EditValue = String.Empty
            teEncendido.EditValue = String.Empty
            teFrenoDelantero.EditValue = String.Empty
            teFrenoTrasero.EditValue = String.Empty
            teTraccion.EditValue = String.Empty
        Else
            gcActa.Enabled = True
        End If
    End Sub
End Class
