Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfReporteAsignaciones
    Dim objnFG As New nFuncionesGenerales

#Region "Metodos"
    Private Sub CargarLista()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select
                                                        Q1.IdEmpleado,
                                                        Q1.Apellidos,
                                                        Q1.Nombres,
                                                        Q4.Nombre As [Departamento],
                                                        Q1.IdNomina AS [Id Nomina],
                                                        dn.Descripcion AS [Nombre Nomina],
                                                        Q1.[Nombre Completo],
                                                        Q1.[No Cedula],
                                                        Q1.[No INSS],
                                                        Q2.Descripcion As [Estado del Colaborador],
                                                        Q3.Descripcion As Puesto,
                                                        Q1.[Fecha Ingreso],
                                                        Q1.[Salario Mensual],
                                                        Q1.[Bonificacion C$],
                                                        Q1.[Salario Mensual US],
                                                        Q1.[Bonificacion US],
                                                        Q1.[Forma Pago],
                                                        Q1.Banco,
                                                        Q1.[No Cuenta],
                                                        Q1.Administracion As [Salario Variable],
                                                        Q1.[Telefono Celular],
                                                        Q1.[Salario USD$],
                                                        Q1.Vacaciones,
                                                        Q1.uc,
                                                        Q1.um,
                                                        Q1.fc,
                                                        Q1.fm
                                                From dhColaborador As Q1
                                                Inner Join dhEstadoColaborador As Q2 On Q1.[Estado Empleado] = Q2.[IdEstadoEmpleado] And Q2.id_empresa = {0}
                                                Inner Join dhPuestos As Q3 On Q1.IdPuesto = Q3.IdPuesto And Q3.id_empresa = {0}
                                                Inner Join dhDepartamentos As Q4 On Q1.IdDepartamento = Q4.IdDepartamento And Q4.id_empresa = {0}
                                                Inner Join dhNominas AS dn ON Q1.IdNomina = dn.IdNomina And dn.id_empresa = Q1.id_empresa
                                                Where Q1.id_empresa = {0} Order By Q1.IdEmpleado", IdEmpresa), "Colaboradores")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.RowHeight = 50
        gvDatos.Columns("Salario Mensual").ColumnEdit = riSalario
        gvDatos.BestFitColumns()

    End Sub

#End Region

    Private Sub xfReporteAsignaciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarLista()
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            Try
                Dim ds As New DataSet
                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                Dim Informe As New xrTarjetaResponsabilidad

                Informe.xrRazonSocial.Text = RazonSocial
                Informe.lblFecha.Text = String.Concat("AL ", Format(DateTime.Now, "dd/MM/yyyy"))
                ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                Informe.DataSource = Nothing

                Informe.DataSource = objnFG.Consultas((String.Format("Select
                                                                            AF.id_empresa, 
                                                                            'Asignación' [Tipo],
                                                                            A.IdAsignacion,
                                                                            AF.CDescripcion,    
                                                                            AF.[Nombre Activo], 
                                                                            AF.Etiqueta, 
                                                                            D.Nombre Ubicacion, 
                                                                            CONCAT(C.IdEmpleado, ' ', C.[Nombre Completo]) Colaborador
                                                                    FROM dbo.fActivosFijos({0}) AF 
                                                                    INNER JOIN dbo.afAsignacionDetalle AD ON 
                                                                        AF.Etiqueta = AD.Etiqueta AND 
                                                                        AF.id_empresa = AD.id_empresa 
                                                                    INNER JOIN dbo.afAsignacion A ON 
                                                                        A.IdAsignacion = AD.IdAsignacion AND 
                                                                        A.id_empresa = AD.id_empresa
                                                                    INNER JOIN dbo.dhColaborador C ON 
                                                                        A.IdEmpleado = C.IdEmpleado AND 
                                                                        A.id_empresa = C.id_empresa 
                                                                    INNER JOIN dbo.dhDepartamentos D ON 
                                                                        C.IdDepartamento = D.IdDepartamento AND 
                                                                        C.id_empresa = D.id_empresa
                                                                    Where C.IdEmpleado = {1} AND AD.Estado <> 'REASIGNADO'
                                                                    UNION ALL
                                                                    Select
                                                                            T.id_empresa,
                                                                            'Traslado' [Tipo],
                                                                            T.IdTraslado,
                                                                            (
                                                                                SELECT  C.Descripcion
                                                                                FROM afActivosFijosDetalle AFD
                                                                                INNER JOIN dbo.afClasificacion C ON 
	                                                                                AFD.Clasificacion = C.Clasificacion AND 
	                                                                                AFD.id_empresa = C.id_empresa
                                                                                WHERE AFD.id_empresa = TD.id_empresa AND
                                                                                AFD.Etiqueta = TD.Etiqueta
                                                                            ) CDescripcion,
                                                                            (
                                                                                SELECT  AFD.Descripcion
                                                                                FROM afActivosFijosDetalle AFD
                                                                                WHERE AFD.id_empresa = TD.id_empresa AND
                                                                                AFD.Etiqueta = TD.Etiqueta
                                                                            ) [Nombre Activo],
                                                                            TD.Etiqueta,
                                                                            D.Nombre Ubicacion, 
                                                                            CONCAT(C.IdEmpleado, ' ', C.[Nombre Completo]) Colaborador
                                                                    FROM afTraslado T
                                                                    INNER JOIN afTrasladoDetalle TD ON
                                                                        T.id_empresa = TD.id_empresa AND
                                                                        T.IdTraslado = TD.IdTraslado
                                                                    INNER JOIN dbo.dhColaborador C ON 
                                                                        T.IdEmpleado = C.IdEmpleado AND 
                                                                        T.id_empresa = C.id_empresa 
                                                                    INNER JOIN dbo.dhDepartamentos D ON 
                                                                        C.IdDepartamento = D.IdDepartamento AND 
                                                                        C.id_empresa = D.id_empresa
                                                                    WHERE T.id_empresa = {0} AND
                                                                    T.IdEmpleado = {1}
                                                                                                ", IdEmpresa,
                                                                                               gvDatos.GetFocusedRowCellValue("IdEmpleado"))),
                                                      "fAsignacionActivosFijos")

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

End Class