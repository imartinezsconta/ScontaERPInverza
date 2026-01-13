Imports System.IO
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils
Imports Entidades
Imports Negocio
Imports System.ComponentModel
Imports DevExpress.XtraEditors

Partial Public Class xfdhColaborador
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegCol As New N_Colaborador
    Dim objEntCol As New E_Colaborador
    Dim tc As Double = 0

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select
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
                                                        Q1.IdNominaINSS,
                                                        Q1.[Tipo Empleo],
                                                        Q1.IdDepartamentoGeografico,
                                                        Coalesce((
                                                            Select md.Descripcion
                                                            From mseDepartamento As md
                                                            Where md.IdDepartamento = Q1.IdDepartamentoGeografico
                                                        ),'') As [Departamento Geografico],
                                                        Q1.idmunicipio,
                                                        (
                                                            Select  mm.Descripcion
                                                            From mseMunicipio As mm
                                                            Where mm.IdDepartamento = Q1.IdDepartamentoGeografico And 
                                                            IdMunicipio = Q1.idmunicipio
                                                        ) As Municipio,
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
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select   IdEstadoEmpleado,
                                                            Descripcion,
                                                            Activo,
                                                            Pago 
                                                   From dhEstadoColaborador 
                                                   Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Estado Colaborador")
            gluevEstadoEmpleado.Columns.Clear()
            glueEstadoEmpleado.Properties.DataSource = ds.Tables(0)
            glueEstadoEmpleado.Properties.ValueMember = "IdEstadoEmpleado"
            glueEstadoEmpleado.Properties.DisplayMember = "Descripcion"
            gluevEstadoEmpleado.OptionsView.ColumnAutoWidth = False
            gluevEstadoEmpleado.BestFitColumns()
            glueEstadoEmpleado.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select   IdNomina,
                                                            Activa,
                                                            Descripcion,
                                                            [Tipo Nomina],
                                                            [Planillas Generadas],
                                                            [Estado Nomina] 
                                                  From dhNominas 
                                                  Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Nomina")
            gluevNomina.Columns.Clear()
            glueNomina.Properties.DataSource = ds.Tables(0)
            glueNomina.Properties.ValueMember = "IdNomina"
            glueNomina.Properties.DisplayMember = "Descripcion"
            gluevNomina.OptionsView.ColumnAutoWidth = False
            gluevNomina.BestFitColumns()
            glueNomina.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select   IdDepartamento,
                                                            Nombre,
                                                            Responsable,
                                                            Activo 
                                                   From dhDepartamentos 
                                                   Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Departamento")
            gluevUbicacion.Columns.Clear()
            glueUbicacion.Properties.DataSource = ds.Tables(0)
            glueUbicacion.Properties.ValueMember = "IdDepartamento"
            glueUbicacion.Properties.DisplayMember = "Nombre"
            gluevUbicacion.OptionsView.ColumnAutoWidth = False
            gluevUbicacion.BestFitColumns()
            glueUbicacion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select IdPuesto,
                                                          Descripcion,
                                                          [Jefe Inmediato],
                                                          [Salario Actual] 
                                                   From dhPuestos 
                                                   Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Puesto")
            gluevPuesto.Columns.Clear()
            gluePuesto.Properties.DataSource = ds.Tables(0)
            gluePuesto.Properties.ValueMember = "IdPuesto"
            gluePuesto.Properties.DisplayMember = "Descripcion"
            gluevPuesto.OptionsView.ColumnAutoWidth = False
            gluevPuesto.BestFitColumns()
            gluePuesto.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select   IdNA,
                                                        Descripcion 
                                               From dhNivelAcademico 
                                               Where id_empresa = {0}", IdEmpresa), "Nivel Academico")
            gluevNA.Columns.Clear()
            glueNA.Properties.DataSource = ds.Tables(0)
            glueNA.Properties.ValueMember = "IdNA"
            glueNA.Properties.DisplayMember = "Descripcion"
            gluevNA.OptionsView.ColumnAutoWidth = False
            gluevNA.BestFitColumns()
            glueNA.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("select idDepartamento,   
                                                      descripcion 
                                                from [mseDepartamento]
                                                where coalesce(Activo, 1) = 1
                                                and id_empresa = {0}
                                                order by descripcion asc", 0), "Departamento")
            gluevDepartamento.Columns.Clear()
            glueDepartameno.Properties.DataSource = ds.Tables(0)
            glueDepartameno.Properties.ValueMember = "idDepartamento"
            glueDepartameno.Properties.DisplayMember = "descripcion"
            gluevDepartamento.OptionsView.ColumnAutoWidth = False
            gluevDepartamento.BestFitColumns()
            glueDepartameno.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select   Cuenta,
                                                        [Cuenta Formal],
                                                        Nivel,
                                                        Descripcion,
                                                        Naturaleza,
                                                        Transaccional 
                                               From cCatalogoContable 
                                               Where id_empresa = {0}", IdEmpresa), "CC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select IdDeduccion,
                                                      Descripcion,
                                                      Proporcion,
                                                      [Valor Base],
                                                      [Antes INSS] 
                                               From dhDeducciones 
                                               Where id_empresa = {0}", IdEmpresa), "Deducciones")
            gluevEA.Columns.Clear()
            glueEA.Properties.DataSource = ds.Tables(0)
            glueEA.Properties.ValueMember = "IdDeduccion"
            glueEA.Properties.DisplayMember = "Descripcion"
            gluevEA.OptionsView.ColumnAutoWidth = False
            gluevEA.BestFitColumns()
            glueEA.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            gluevEJ.Columns.Clear()
            glueEJ.Properties.DataSource = ds.Tables(0)
            glueEJ.Properties.ValueMember = "IdDeduccion"
            glueEJ.Properties.DisplayMember = "Descripcion"
            gluevEJ.OptionsView.ColumnAutoWidth = False
            gluevEJ.BestFitColumns()
            glueEJ.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format("Select   IdNominaINSS,
                                                            Activa,
                                                            Descripcion
                                                  From dhNominasINSS 
                                                  Where Activa = 1 And id_empresa = {0}", IdEmpresa), "NominaINSS")
            gluevNominaINSS.Columns.Clear()
            glueNominaINSS.Properties.DataSource = ds.Tables(0)
            glueNominaINSS.Properties.ValueMember = "IdNominaINSS"
            glueNominaINSS.Properties.DisplayMember = "Descripcion"
            gluevNominaINSS.OptionsView.ColumnAutoWidth = False
            gluevNominaINSS.BestFitColumns()
            glueNominaINSS.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcGenerales.Enabled = Not Opc
        gcEmpresa.Enabled = Not Opc
        gcComplemento.Enabled = Not Opc

        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Not Opc
        wuiBotones.Buttons(4).Properties.Enabled = Not Opc
        wuiBotones.Buttons(5).Properties.Enabled = Not Opc
        wuiBotones.Buttons(6).Properties.Enabled = Not Opc
        wuiBotones.Buttons(7).Properties.Enabled = Opc

        'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
        If PermisoAdministrador = False Then
            wuiBotones.Buttons(5).Properties.Enabled = False
            teSalarioMensual.Enabled = True
        Else
            wuiBotones.Buttons(5).Properties.Enabled = Not Opc
            teSalarioMensual.Enabled = False
        End If
    End Sub

    Private Sub Limpiar()
        Try
            teIdEmp.Text = "0"
            teVacaciones.Text = "0"
            teCedula.Text = String.Empty
            teINSS.Text = String.Empty
            teLicencia.Text = String.Empty
            teNombres.Text = String.Empty
            teApellidos.Text = String.Empty
            teNacionalidad.Checked = False
            deFechaNac.EditValue = Now
            cbeSexo.EditValue = ""
            cbeEC.EditValue = ""
            teBanco.Text = String.Empty
            teTelCel.Text = String.Empty
            glueNA.EditValue = -1
            medireccion.Text = String.Empty

            glueEstadoEmpleado.EditValue = -1
            deFI.EditValue = Now
            glueUbicacion.EditValue = -1
            gluePuesto.EditValue = -1
            glueDepartameno.EditValue = -1
            glueMunicipio.EditValue = -1

            teNoCuenta.Text = String.Empty
            teSalarioMensual.Text = "0.00"
            teSMD.Text = "0.00"
            teBonificacionC.Text = "0.00"
            teBonificacionD.Text = "0.00"
            ceAntiguedad.Checked = False
            ceHE.Checked = False
            ceSalarioVariable.Checked = False

            glueNomina.EditValue = -1
            peFoto.Image = Nothing
            ceComision.Checked = False
            teNoCuenta.Text = String.Empty
            teSMD.EditValue = "0.00"
            teBonificacionD.EditValue = "0.00"
            teBonificacionC.EditValue = "0.00"
            teSalarioMensual.EditValue = "0.00"
            tePorcentajeEA.EditValue = "0.00"
            tePorcentajeEJ.EditValue = "0.00"
            glueEA.EditValue = -1
            glueEJ.EditValue = -1
            glueCC.EditValue = "-1"
            glueNominaINSS.EditValue = -1
            cbeTipoEmpleo.Text = String.Empty
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ControlesaObjeto()
        Try
            objEntCol.IdEmpresa = IdEmpresa
            objEntCol.NoCedula = teCedula.Text
            objEntCol.NoINSS = teINSS.Text
            objEntCol.IdNomina = glueNomina.EditValue
            objEntCol.NoPasaporte = ""
            objEntCol.NoLicenciaConducir = teLicencia.Text
            objEntCol.Nombres = teNombres.Text
            objEntCol.Apellidos = teApellidos.Text
            objEntCol.Nacionalidad = IIf(teNacionalidad.Checked = True, "Nicaraguense", "Extranjero")
            objEntCol.LugarNacimiento = ""
            objEntCol.FechaNacimiento = deFechaNac.EditValue
            objEntCol.Sexo = cbeSexo.EditValue
            objEntCol.EstadoCivil = cbeEC.EditValue
            objEntCol.TelefonoDomicilio = ""
            objEntCol.TelefonoCelular = teTelCel.Text
            objEntCol.IdNA = IIf(IsDBNull(glueNA.EditValue), 0, glueNA.EditValue)
            objEntCol.Direccion = medireccion.Text

            objEntCol.IdEmpleado = IIf(teIdEmp.Text = vbNullString, "0", teIdEmp.Text)
            objEntCol.EstadoEmpleado = glueEstadoEmpleado.EditValue
            objEntCol.TipoEmpleado = 0
            objEntCol.FechaIngreso = deFI.EditValue
            objEntCol.IdDepartamento = glueUbicacion.EditValue
            objEntCol.IdPuesto = gluePuesto.EditValue
            objEntCol.IdDepartamentoGeografico = glueDepartameno.EditValue
            objEntCol.IdMunicipio = glueMunicipio.EditValue
            objEntCol.Banco = teBanco.Text
            objEntCol.NoCuenta = teNoCuenta.Text
            objEntCol.SalarioMensual = IIf(teSalarioMensual.Text = vbNullString, 0, Val(teSalarioMensual.Text))
            objEntCol.SalarioMensualD = IIf(ceComision.Checked, Val(teSMD.EditValue), 0)
            objEntCol.Indemnizacion = ceAntiguedad.Checked
            objEntCol.HorasExtras = ceHE.Checked
            objEntCol.TelefonoOficina = ""
            objEntCol.Comentarios = ""
            If glueCC.EditValue Is Nothing Then
                objEntCol.CCPrestamos = ""
            Else
                If glueCC.EditValue = "-1" Then
                    objEntCol.CCPrestamos = ""
                Else
                    objEntCol.CCPrestamos = glueCC.EditValue
                End If
            End If

            objEntCol.TipoSangre = ""

            If cbeFormaPago.Text = "Efectivo" Then
                objEntCol.FormaPago = "E"
            ElseIf cbeFormaPago.Text = "Tarjeta" Then
                objEntCol.FormaPago = "T"
            Else
                objEntCol.FormaPago = "C"
            End If

            objEntCol.Estatura = ""
            objEntCol.ColorPiel = ""
            objEntCol.ColorOjos = ""
            objEntCol.ColorPelo = ""
            objEntCol.CorreoElectronico = ""
            objEntCol.DiasVacaciones = 0
            objEntCol.DiasAguinaldo = 0
            objEntCol.SaldoIndemnizacion = 0
            objEntCol.SaldoAguinaldo = 0

            objEntCol.Alergias = ""
            objEntCol.Padecimientos = ""

            Dim Data() As Byte
            If Not peFoto.Image Is Nothing Then
                Dim ms As New MemoryStream
                peFoto.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                Data = ms.ToArray
            Else
                Data = Nothing
            End If
            objEntCol.Foto = IIf(Data Is Nothing, Nothing, Data)
            objEntCol.Comision = False 'ceComision.Checked
            objEntCol.Administracion = ceSalarioVariable.Checked
            objEntCol.Uc = Usuario
            objEntCol.Um = Usuario
            objEntCol.SalarioDolares = ceComision.Checked
            objEntCol.Vacaciones = 0 'Val(teVacaciones.EditValue)
            objEntCol.BonificacionC = Val(teBonificacionC.EditValue)
            objEntCol.BonificacionD = Val(teBonificacionD.EditValue)
            objEntCol.NoCuenta = teNoCuenta.Text
            'objEntCol.CCPrestamos = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
            objEntCol.IdEA = IIf(glueEA.EditValue = -1, 0, glueEA.EditValue)
            objEntCol.PorcentajeEA = Val(tePorcentajeEA.EditValue)
            objEntCol.IdEJ = IIf(glueEJ.EditValue = -1, 0, glueEA.EditValue)
            objEntCol.PorcentajeEJ = Val(tePorcentajeEJ.EditValue)
            objEntCol.IdNominaINSS = glueNominaINSS.EditValue
            objEntCol.TipoEmpleo = Microsoft.VisualBasic.Left(cbeTipoEmpleo.Text, 1)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format(" Select COALESCE(COUNT([No INSS]),0) From dhColaborador Where id_empresa = {0}
                                                And [No INSS] = '{1}';", IdEmpresa, teINSS.EditValue), "VINSS")

        Validar = True
        If teNombres.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Nombres no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombres.Select()
        ElseIf teApellidos.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Apellidos no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teApellidos.Select()
        ElseIf ds.Tables(0).Rows(0).Item(0) > 0 And teIdEmp.EditValue = 0 Then
            Validar = False
            MessageBox.Show("El Número de Seguro Social (INSS) ya existe, por favor verifique", "Dato repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            teINSS.Select()
        ElseIf medireccion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Dirección debe ser especificado", MsgBoxStyle.OkOnly + MsgBoxStyle.Critical, "Advertencia")
            medireccion.Select()
        ElseIf glueNomina.EditValue = -1 Then
            MsgBox("Debe seleccionar la planilla de pago a la que pertenecerá el colaborador", MsgBoxStyle.OkOnly + MsgBoxStyle.Critical, "Advertencia")
            Validar = False
            glueNomina.Select()
        ElseIf glueUbicacion.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Departamento del Colaborador", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueUbicacion.Select()
        ElseIf gluePuesto.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Cargo del Colaborador", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            gluePuesto.Select()
        ElseIf teSalarioMensual.Text = vbNullString Or Val(teSalarioMensual.Text) <= 0 Then
            Validar = False
            MsgBox("Por favor seleccione el cargo correctamente para que se actualice el salario del colaborador", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            gluePuesto.Select()
        ElseIf cbeTipoEmpleo.EditValue = String.Empty Or cbeTipoEmpleo.EditValue = "" Then
            Validar = False
            MsgBox("Debe seleccionar un Tipo de Empleo para poder continuar", vbOKOnly, "Advertencia")
            cbeTipoEmpleo.Select()
        End If
    End Function

    Private Sub CargarAuxiliaresxOpcion(Opc As Integer)
        Dim ds1 As New DataSet
        Dim ds3 As New DataSet
        Dim ds4 As New DataSet
        Dim ds6 As New DataSet

        Try
            Select Case Opc
                Case 1
                    ds1 = objNegFG.Consultas(String.Format("Select IdEstadoEmpleado,Descripcion,Activo,Pago From dhEstadoColaborador Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Estado Colaborador")
                    gluevEstadoEmpleado.Columns.Clear()
                    glueEstadoEmpleado.Properties.DataSource = ds1.Tables(0)
                    glueEstadoEmpleado.Properties.ValueMember = "IdEstadoEmpleado"
                    glueEstadoEmpleado.Properties.DisplayMember = "Descripcion"
                    glueEstadoEmpleado.Properties.PopupFormSize = New Size(500, 200)
                Case 2
                    ds3 = objNegFG.Consultas(String.Format("Select IdDepartamento,Nombre,Responsable,Activo From dhDepartamentos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Departamento")
                    gluevUbicacion.Columns.Clear()
                    glueUbicacion.Properties.DataSource = ds3.Tables(0)
                    glueUbicacion.Properties.ValueMember = "IdDepartamento"
                    glueUbicacion.Properties.DisplayMember = "Nombre"
                    glueUbicacion.Properties.PopupFormSize = New Size(500, 200)
                Case 3
                    ds4 = objNegFG.Consultas(String.Format("Select IdPuesto,Descripcion,[Jefe Inmediato],[Salario Actual] From dhPuestos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Puesto")
                    gluevPuesto.Columns.Clear()
                    gluePuesto.Properties.DataSource = ds4.Tables(0)
                    gluePuesto.Properties.ValueMember = "IdPuesto"
                    gluePuesto.Properties.DisplayMember = "Descripcion"
                    gluevPuesto.OptionsView.ColumnAutoWidth = False
                    gluevPuesto.BestFitColumns()
                    gluePuesto.Properties.PopupFormSize = New Size(400, 200)
                Case 4
                    ds6 = objNegFG.Consultas(String.Format("Select IdNA,Descripcion From dhNivelAcademico Where id_empresa = {0}", IdEmpresa), "Nivel Academico")
                    gluevNA.Columns.Clear()
                    glueNA.Properties.DataSource = ds6.Tables(0)
                    glueNA.Properties.ValueMember = "IdNA"
                    glueNA.Properties.DisplayMember = "Descripcion"
                    glueNA.Properties.PopupFormSize = New Size(300, 200)
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                    CargarAuxiliaresxOpcion(1)
                    CargarAuxiliaresxOpcion(2)
                    CargarAuxiliaresxOpcion(3)
                    CargarAuxiliaresxOpcion(4)
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    teCedula.Focus()
                    'ceFormaP.Checked = ceFormaP.Enabled = False
                    ceHE.Checked = False
                    ceHE.Enabled = True
                    ceAntiguedad.Checked = False
                    ceAntiguedad.Enabled = True
                    teNoCuenta.Enabled = False
                    gluePuesto.EditValue = -1
                    glueEstadoEmpleado.EditValue = 1
                    glueNomina.EditValue = -1
                    teBonificacionC.EditValue = "0.00"
                    teBonificacionD.EditValue = "0.00"
                    xtcPaginas.SelectedTabPageIndex = 1
                Case "Guardar"
                    Try
                        If Validar() Then
                            ControlesaObjeto()
                            objNegCol.abColaborador(objEntCol)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            xtcPaginas.SelectedTabPageIndex = 0
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Remover"
                    If teIdEmp.Text <> vbNullString Then
                        Try
                            Dim ds As New DataSet

                            ds = objNegFG.Consultas(String.Format(" If Not Exists(  Select IdEmpleado 
                                                                                    From dhPlanillasxColaborador 
                                                                                    Where IdEmpleado = {0} AND 
                                                                                    id_empresa = {1})
	                                                                Begin
                                                                        Select 0
                                                                    End
                                                                    Else
                                                                    Begin
                                                                        Select 1
                                                                    End", Val(teIdEmp.EditValue), IdEmpresa), "VC")

                            If ds.Tables(0).Rows(0).Item(0) = 0 Then
                                objNegFG.EjecutarComando(String.Format("Execute spBorrarColaborador {0}, {1}", IdEmpresa, Val(teIdEmp.EditValue)))
                                MsgBox("Operación Realizada con Exito, el Colaborador ha sido Eliminado")
                            Else
                                MsgBox("No se puede Eliminar el Colaborador porque esta asociado a Planillas de Pago, por favor verifique", vbOKOnly, "Advertencia")
                            End If

                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)

                            xtcPaginas.SelectedTabPageIndex = 0
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    xtcPaginas.SelectedTabPageIndex = 0
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrExpediente() With {.DataSource = Nothing}
                    Informe.xrRazonSocial.Text = RazonSocial
                    If teIdEmp.Text = String.Empty Then
                        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vExpedienteColaborador Where id_empresa = {0}", IdEmpresa), "vColaboradores")
                    Else
                        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vExpedienteColaborador Where id_empresa = {0} " &
                                             " And IdEmpleado = {1}", IdEmpresa, Val(teIdEmp.EditValue)), "vColaboradores1")
                    End If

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
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Soportes"
                    Dim xfCS As New xfColaboradorSoportes

                    If teIdEmp.Text <> vbNullString Or Val(teIdEmp.EditValue) > 0 Then
                        xfCS.tIdAsiento.Text = Val(teIdEmp.EditValue)
                        xfCS.tEmpresa.Text = IdEmpresa
                        xfCS.teRazonSocial.Text = RazonSocial
                        xfCS.tIdSoporte.Text = ""
                        xfCS.ShowDialog()
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfdhColaborador_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarAuxiliares()
            CargarDatos()
            Habilitar(True)

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueDepartameno.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEA.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEJ.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEstadoEmpleado.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueMunicipio.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueNA.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueNomina.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.gluePuesto.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peFoto.Image = Nothing
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            Dim ds As New DataSet

            ds = objNegFG.Consultas(String.Format("Select   [IdEmpleado],
                                                            [Apellidos],
                                                            [Nombres],
                                                            [Nombre Completo],
                                                            [IdDepartamento],
                                                            [Estado Empleado],
                                                            [Tipo Empleado],
                                                            [IdNomina],
                                                            [IdPuesto],
                                                            [Fecha Ingreso],
                                                            [Fecha Salida],
                                                            [Indemnizacion],
                                                            [Salario Mensual],
                                                            [Salario Mensual US],
                                                            [Forma Pago],
                                                            [No Cuenta],
                                                            [No Cedula],
                                                            [No INSS],
                                                            [Estado Civil],
                                                            [Fecha Nacimiento],
                                                            [Lugar Nacimiento],
                                                            [Nacionalidad],
                                                            [Sexo],
                                                            [Direccion],
                                                            [Telefono Domicilio],
                                                            [Telefono Celular],
                                                            [Telefono Oficina],
                                                            [IdNA],
                                                            [Comentarios],
                                                            [Fotografia],
                                                            [Dias Vacaciones],
                                                            [Valor Vacaciones],
                                                            [Dias Aguinaldo],
                                                            [Saldo Aguinaldo],
                                                            [Saldo Indemnizacion],
                                                            [Tipo Sangre],
                                                            [Estatura],
                                                            [Color Piel],
                                                            [Color Ojos],
                                                            [Color Pelo],
                                                            [Correo Electronico],
                                                            [No Pasaporte],
                                                            [No Licencia Conducir],
                                                            [Horas Extras],
                                                            [Alergias],
                                                            [Padecimientos],
                                                            [IdContrato],
                                                            [Comision],
                                                            [Salario USD$],
                                                            [Administracion],
                                                            [Vacaciones],
                                                            [Bonificacion C$],
                                                            [Bonificacion US],
                                                            [idDepartamentoGeografico],
                                                            [idMunicipio],
                                                            [Cuenta Contable Prestamos],
                                                            [IdEmbargoAlimenticio],
                                                            [Porcentaje Embargo Alimenticio],
                                                            [IdEmbargoJudicial],
                                                            [Porcentaje Embargo Judicial],
                                                            [uc],
                                                            [um],
                                                            [fc],
                                                            [fm],
                                                            Banco,
                                                            IdNominaINSS,
                                                            [Tipo Empleo]
                                                From dhColaborador 
                                                Where id_empresa = {0}", IdEmpresa), "Consulta")
            If ds.Tables(0).Rows.Count = 0 Then
                MsgBox("No hay Datos registrados", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Else
                ds = objNegFG.Consultas(String.Format("Select * From dhColaborador Where IdEmpleado = {0} And id_empresa = {1}", gvDatos.GetFocusedRowCellValue("IdEmpleado"), IdEmpresa), "Colaboradores")

                teIdEmp.Text = gvDatos.GetFocusedRowCellValue("IdEmpleado")
                teApellidos.Text = ds.Tables(0).Rows(0).Item("Apellidos")
                teNombres.Text = ds.Tables(0).Rows(0).Item("Nombres")
                glueUbicacion.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("IdDepartamento")), -1, ds.Tables(0).Rows(0).Item("IdDepartamento"))

                glueEstadoEmpleado.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Estado Empleado")), -1, ds.Tables(0).Rows(0).Item("Estado Empleado"))
                glueNomina.EditValue = ds.Tables(0).Rows(0).Item("IdNomina")
                gluePuesto.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("IdPuesto")), -1, ds.Tables(0).Rows(0).Item("IdPuesto"))
                glueDepartameno.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("idDepartamentoGeografico")), -1, ds.Tables(0).Rows(0).Item("idDepartamentoGeografico"))
                glueMunicipio.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("idMunicipio")), -1, ds.Tables(0).Rows(0).Item("idMunicipio"))
                deFI.EditValue = ds.Tables(0).Rows(0).Item("Fecha Ingreso")
                ceAntiguedad.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Indemnizacion")), False, ds.Tables(0).Rows(0).Item("Indemnizacion"))
                teSalarioMensual.EditValue = ds.Tables(0).Rows(0).Item("Salario Mensual")
                teSMD.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Salario Mensual US")), 0, ds.Tables(0).Rows(0).Item("Salario Mensual US"))

                If ds.Tables(0).Rows(0).Item("Forma Pago") = "E" Then
                    cbeFormaPago.SelectedItem = "Efectivo"
                ElseIf ds.Tables(0).Rows(0).Item("Forma Pago") = "T" Then
                    cbeFormaPago.SelectedItem = "Tarjeta"
                Else
                    cbeFormaPago.SelectedItem = "Cheque"
                End If
                teBanco.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Banco")), "", ds.Tables(0).Rows(0).Item("Banco"))
                teNoCuenta.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("No Cuenta")), "", ds.Tables(0).Rows(0).Item("No Cuenta"))
                teCedula.EditValue = ds.Tables(0).Rows(0).Item("No Cedula")
                teINSS.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("No INSS")), "", ds.Tables(0).Rows(0).Item("No INSS"))
                cbeEC.EditValue = ds.Tables(0).Rows(0).Item("Estado Civil")
                deFechaNac.EditValue = ds.Tables(0).Rows(0).Item("Fecha Nacimiento")
                teNacionalidad.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Nacionalidad")), "", IIf(ds.Tables(0).Rows(0).Item("Nacionalidad") = "Nicaraguense", True, False))
                cbeSexo.EditValue = ds.Tables(0).Rows(0).Item("Sexo")
                medireccion.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Direccion")), "", ds.Tables(0).Rows(0).Item("Direccion"))
                teTelCel.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Telefono Celular")), "", ds.Tables(0).Rows(0).Item("Telefono Celular"))
                glueNA.EditValue = ds.Tables(0).Rows(0).Item("IdNA")

                If IsDBNull(ds.Tables(0).Rows(0).Item("Fotografia")) Then
                    peFoto.Image = Nothing
                Else
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(0).Item("Fotografia"), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)
                        peFoto.Properties.SizeMode = PictureSizeMode.Stretch
                        peFoto.Image = Image.FromStream(ms)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                End If

                teLicencia.EditValue = ds.Tables(0).Rows(0).Item("No Licencia Conducir")
                ceHE.Checked = ds.Tables(0).Rows(0).Item("Horas Extras")
                ceComision.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Salario USD$")), False, ds.Tables(0).Rows(0).Item("Salario USD$"))
                ceSalarioVariable.Checked = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Administracion")), False, ds.Tables(0).Rows(0).Item("Administracion"))
                teVacaciones.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Dias Vacaciones")), 0, ds.Tables(0).Rows(0).Item("Dias Vacaciones"))
                teBonificacionC.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Bonificacion C$")), 0, ds.Tables(0).Rows(0).Item("Bonificacion C$"))
                teBonificacionD.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Bonificacion US")), 0, ds.Tables(0).Rows(0).Item("Bonificacion US"))
                glueEA.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("IdEmbargoAlimenticio")), -1, ds.Tables(0).Rows(0).Item("IdEmbargoAlimenticio"))
                glueEJ.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("IdEmbargoJudicial")), -1, ds.Tables(0).Rows(0).Item("IdEmbargoJudicial"))
                tePorcentajeEA.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Porcentaje Embargo Alimenticio")), 0.00, ds.Tables(0).Rows(0).Item("Porcentaje Embargo Alimenticio"))
                tePorcentajeEJ.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Porcentaje Embargo Judicial")), 0.00, ds.Tables(0).Rows(0).Item("Porcentaje Embargo Judicial"))
                glueCC.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Cuenta Contable Prestamos")), "-1", ds.Tables(0).Rows(0).Item("Cuenta Contable Prestamos"))
                glueNominaINSS.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("IdNominaINSS")), -1, ds.Tables(0).Rows(0).Item("IdNominaINSS"))
                cbeTipoEmpleo.EditValue = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("Tipo Empleo")), String.Empty, ds.Tables(0).Rows(0).Item("Tipo Empleo"))
                teApellidos.Focus()
                xtcPaginas.SelectedTabPageIndex = 1
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gluePuesto_EditValueChanged(sender As Object, e As EventArgs) Handles gluePuesto.EditValueChanged
        If gluePuesto.EditValue Is Nothing Then
            Exit Sub
        ElseIf gluePuesto.EditValue = -1 Then
            Exit Sub
        End If
        teSalarioMensual.EditValue = gluePuesto.GetSelectedDataRow("Salario Actual")
        If Rol = "Administrador" Then
            teSalarioMensual.Enabled = True
        Else
            teSalarioMensual.Enabled = False
        End If
    End Sub

    Private Sub teCedula_EditValueChanged(sender As Object, e As EventArgs) Handles teCedula.EditValueChanged
        Try
            Dim Cadena As String = Mid(teCedula.EditValue, 5, 6)
            Dim F As String = ""
            If Cadena <> vbNullString And Len(Cadena) = 6 Then
                F = String.Format("{0}/{1}/{2}", Microsoft.VisualBasic.Left(Cadena, 2), Mid(Cadena, 3, 2), Microsoft.VisualBasic.Right(Cadena, 2))
                deFechaNac.EditValue = Convert.ToDateTime(F)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gluePuesto_MouseClick(sender As Object, e As MouseEventArgs) Handles gluePuesto.MouseClick
        If gluePuesto.EditValue Is Nothing Then
            teSalarioMensual.Enabled = False
            Exit Sub
        ElseIf gluePuesto.EditValue = -1 Then
            Exit Sub
        End If
        teSalarioMensual.EditValue = gluePuesto.GetSelectedDataRow("Salario Actual") 'gluevPuesto.GetFocusedRowCellValue("Salario Actual")
        If Rol = "Administrador" Then
            teSalarioMensual.Enabled = True
        Else
            teSalarioMensual.Enabled = False
        End If
    End Sub

    Private Sub teCedula_Validating(sender As Object, e As CancelEventArgs) Handles teCedula.Validating
        Dim ds As New DataSet
        Dim dt As New DataSet
        Dim sCed As String = Replace(teCedula.EditValue, "-", "", 1)

        ds = objNegFG.Consultas(String.Format(" Select   Case When Count([No Cedula]) Is Null 
                                                            Then 0 
                                                            Else Count([No Cedula]) 
                                                        End 
                                                From dhColaborador 
                                                Where [No Cedula] = '{0}' And 
                                                id_empresa = {1}", teCedula.EditValue, IdEmpresa), "Colaborador")
        If ds.Tables(0).Rows(0).Item(0) > 0 Then
            MsgBox("El Colaborador que intenta ingresar ya existe, si quiere cambiar la información hagalo desde la pestaña de consultas por medio de un doble clic", vbOKOnly, "Advertencia")
            e.Cancel = True
            Limpiar()
            Habilitar(True)
        Else
            dt = objNegFG.Consultas(String.Format(" SELECT	(mpe.pnom + ' ' + mpe.snom),
		                                                    (mpe.papell + ' ' + mpe.sapell)
                                                    FROM SCONTAPE.dbo.msePadronElectoral AS mpe
                                                    WHERE mpe.ci = '{0}';", sCed), "VC")

            If dt.Tables(0).Rows.Count > 0 Then
                teNombres.EditValue = dt.Tables(0).Rows(0).Item(0)
                teApellidos.EditValue = dt.Tables(0).Rows(0).Item(1)
            Else
                teNombres.EditValue = String.Empty
                teApellidos.EditValue = String.Empty
            End If
        End If
    End Sub

    Private Sub ceComision_CheckedChanged(sender As Object, e As EventArgs) Handles ceComision.CheckedChanged
        Try
            Dim ds As New DataSet
            ds = objNegFG.Consultas("Select ValorOficial From cTasaCambio Where Fecha = EOMONTH(GETDATE())", "TC")
            tc = ds.Tables(0).Rows(0).Item(0)
            If ceComision.Checked = True Then
                teSalarioMensual.ReadOnly = True
                teSMD.ReadOnly = False
                teSMD.Enabled = True
                teSalarioMensual.EditValue = Math.Round((Val(teSMD.EditValue) * ds.Tables(0).Rows(0).Item(0)), 2)
                teBonificacionC.EditValue = Math.Round((Val(teBonificacionD.EditValue) * ds.Tables(0).Rows(0).Item(0)), 2)
                teBonificacionD.Enabled = True
                teBonificacionC.Enabled = False
            Else
                teSMD.ReadOnly = True
                teSMD.Enabled = False
                teSalarioMensual.Enabled = False
                teBonificacionD.Enabled = False
                teBonificacionC.Enabled = True
                teBonificacionD.EditValue = "0.00"
                teSMD.EditValue = "0.00"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbeFormaPago_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbeFormaPago.SelectedIndexChanged
        Try
            If cbeFormaPago.Text = "Tarjeta" Then
                teNoCuenta.Enabled = True
                ceHE.Enabled = True
            Else
                teNoCuenta.Enabled = False
                teNoCuenta.Text = vbNullString
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teBonificacionD_EditValueChanged(sender As Object, e As EventArgs) Handles teBonificacionD.EditValueChanged
        Try
            Dim ds As New DataSet
            ds = objNegFG.Consultas("Select ValorOficial From cTasaCambio Where Fecha = EOMONTH(GETDATE())", "TC")
            If ceComision.Checked Then
                teBonificacionC.Enabled = False
                teBonificacionC.EditValue = Math.Round((Val(teBonificacionD.EditValue) * ds.Tables(0).Rows(0).Item(0)), 2)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueDepartameno_EditValueChanged(sender As Object, e As EventArgs) Handles glueDepartameno.EditValueChanged
        Try
            Dim ds As New DataSet
            Dim value = glueDepartameno.EditValue
            If value > 0 Then
                ds = objNegFG.Consultas(String.Format("
                    Select idMunicipio As Municipio, Descripcion
                    From dbo.mseMunicipio
                    Where idDepartamento = {0}
                    And id_empresa = {1}
                    Order by Descripcion ASC", glueDepartameno.EditValue, 0), "Municipio")
                gluevMunicipio.Columns.Clear()
                glueMunicipio.Properties.DataSource = ds.Tables(0)
                glueMunicipio.Properties.ValueMember = "Municipio"
                glueMunicipio.Properties.DisplayMember = "Descripcion"
                gluevMunicipio.OptionsView.ColumnAutoWidth = False
                gluevMunicipio.BestFitColumns()
                glueMunicipio.Properties.BestFitMode = BestFitMode.BestFitResizePopup
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teSMD_EditValueChanged(sender As Object, e As EventArgs) Handles teSMD.EditValueChanged
        Try
            Dim ds As New DataSet
            ds = objNegFG.Consultas("Select ValorOficial From cTasaCambio Where Fecha = EOMONTH(GETDATE())", "TC")
            tc = ds.Tables(0).Rows(0).Item(0)
            If ceComision.Checked Then
                teSalarioMensual.EditValue = Math.Round((Val(teSMD.EditValue) * ds.Tables(0).Rows(0).Item(0)), 2)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDepartameno_Popup(sender As Object, e As EventArgs) Handles glueDepartameno.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEA_Popup(sender As Object, e As EventArgs) Handles glueEA.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEJ_Popup(sender As Object, e As EventArgs) Handles glueEJ.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEstadoEmpleado_Popup(sender As Object, e As EventArgs) Handles glueEstadoEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueMunicipio_Popup(sender As Object, e As EventArgs) Handles glueMunicipio.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueNA_Popup(sender As Object, e As EventArgs) Handles glueNA.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueNomina_Popup(sender As Object, e As EventArgs) Handles glueNomina.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gluePuesto_Popup(sender As Object, e As EventArgs) Handles gluePuesto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueUbicacion_Popup(sender As Object, e As EventArgs) Handles glueUbicacion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
