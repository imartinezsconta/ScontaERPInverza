Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils
Imports System.ComponentModel
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Docking2010
Imports System.IO

Public Class xfAsientosContables
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objeACD As New e_cAsientoDetalle
    Dim objnAC As New nAsientos
    Dim Crear As Boolean = False
    Dim IdRet As Boolean = False

    Dim ritDocumento As New Repository.RepositoryItemTextEdit
    Dim ritDebeC As New Repository.RepositoryItemTextEdit
    Dim ritHaberC As New Repository.RepositoryItemTextEdit
    Dim ritDebeU As New Repository.RepositoryItemTextEdit
    Dim ritHaberU As New Repository.RepositoryItemTextEdit

    Dim Fi As String
    Dim Ff As String

    Dim bER As Boolean

    Dim ColumnaModificad As String = String.Empty

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        gcConsulta.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Fi = Year(My.Settings.FIConta).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FIConta).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FIConta).ToString.PadLeft(2, "0")
        Ff = Year(My.Settings.FFConta).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FFConta).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FFConta).ToString.PadLeft(2, "0")

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.id_empresa,
                                                                Q1.IdAsiento,
                                                                Convert(Bit,
                                                                    Case When (
                                                                                Select Coalesce(Count(*),0) From cAsientoSoportes 
                                                                                Where id_empresa = Q1.id_empresa And
                                                                                IdAsiento = Q1.IdAsiento
                                                                              ) > 0
                                                                        Then 1
                                                                        Else 0
                                                                    End) As [Soportes Adjuntos],
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.TipoAsiento,
                                                                Q2.Descripcion As [Nombre Asiento],
                                                                Q1.TipoDocumento,
                                                                Q3.Descripcion As [Nombre Documento],
                                                                Q1.TasaCambio,
                                                                Q1.Aplicado,
                                                                Q1.Declarado,
                                                                Q1.Revertido,
                                                                Q1.AsientoReversion,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        From cAsientoMaestro As Q1
                                                        Inner Join cTipoAsiento As Q2 On Q1.TipoAsiento = Q2.TipoAsiento And Q2.id_empresa = {2} 
                                                        Inner Join cDocumentos As Q3 On Q1.TipoDocumento = Q3.TipoDocumento And Q3.id_empresa = {2} 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}",
                                                       Fi, Ff, IdEmpresa), "AsientoMaestro")
            If dsm.Tables("AsientoMaestro").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  id_empresa,
                                                                    IdAsiento,
                                                                    Id,
                                                                    Cuenta,
                                                                    Coalesce(IdCentroCosto,0) IdCentroCosto,
                                                                    Documento,
                                                                    RUC,
                                                                    [Razon Social],
                                                                    Factura,
                                                                    [Sub Total Factura],
                                                                    [Fecha Emision],
                                                                    DebeCOR,
                                                                    HaberCOR,
                                                                    DebeUSD,
                                                                    HaberUSD 
                                                            From cAsientoDetalle 
                                                            Where id_empresa = {0}", IdEmpresa), "AsientoDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("AsientoMaestro").Columns("IdAsiento"), dsm.Tables("AsientoDetalle").Columns("IdAsiento"), False)
                gcRegistros.DataSource = dsm.Tables("AsientoMaestro")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAsientosContables_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Limpiar()
            CargarAP()
            ActualizarAP()
            CargarAuxiliares()
            Habilitar(True)
            gcEliminarDAC.Enabled = True
            rgOpcion.SelectedIndex = 0

            With Me.glueDocumento.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTipoAsiento.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCentroCosto
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCuenta
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueRetenciones
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select TipoAsiento,Descripcion,Activo From cTipoAsiento Where Activo = 1 And id_empresa = {0}", IdEmpresa), "TipoAsiento")
        gluevTipoAsiento.Columns.Clear()
        glueTipoAsiento.Properties.DataSource = ds.Tables(0)
        glueTipoAsiento.Properties.ValueMember = "TipoAsiento"
        glueTipoAsiento.Properties.DisplayMember = "Descripcion"
        gluevTipoAsiento.OptionsView.ColumnAutoWidth = False
        gluevTipoAsiento.BestFitColumns()
        glueTipoAsiento.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select id_empresa,TipoDocumento,Descripcion,Activo From cDocumentos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Documentos")
        gluevDocumentos.Columns.Clear()
        glueDocumentos.Properties.DataSource = ds.Tables(0)
        glueDocumentos.Properties.ValueMember = "TipoDocumento"
        glueDocumentos.Properties.DisplayMember = "Descripcion"
        gluevDocumentos.BestFitColumns()
        glueDocumentos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select id_empresa,TipoDocumento,Descripcion,Activo From cDocumentos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Documentos")
        gluevDocumento.Columns.Clear()
        glueDocumento.Properties.DataSource = ds.Tables(0)
        glueDocumento.Properties.ValueMember = "TipoDocumento"
        glueDocumento.Properties.DisplayMember = "Descripcion"
        gluevDocumento.BestFitColumns()
        glueDocumento.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = {0} Order By Cuenta", IdEmpresa), "CatalogoContable")
        riglueCuenta.View.Columns.Clear()
        riglueCuenta.DataSource = ds.Tables(0)
        riglueCuenta.ValueMember = "Cuenta"
        riglueCuenta.DisplayMember = "Descripcion"
        riglueCuenta.View.OptionsView.ColumnAutoWidth = False
        riglueCuenta.View.BestFitColumns()
        riglueCuenta.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * 
                                            From cCentrosCostos 
                                            Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
        riglueCentroCosto.View.Columns.Clear()
        riglueCentroCosto.DataSource = ds.Tables(0)
        riglueCentroCosto.ValueMember = "IdCentroCosto"
        riglueCentroCosto.DisplayMember = "Descripcion"
        riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
        rigluevCentroCosto.BestFitColumns()
        riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From faRetenciones Where id_empresa = {0}", IdEmpresa), "CatalogoRet")
        riglueRetenciones.View.Columns.Clear()
        riglueRetenciones.DataSource = ds.Tables(0)
        riglueRetenciones.ValueMember = "IdRetencion"
        riglueRetenciones.DisplayMember = "Descripcion"
        riglueRetenciones.View.OptionsView.ColumnAutoWidth = False
        rigluevRetenciones.BestFitColumns()
        riglueRetenciones.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tIdAsiento.Text = String.Empty
            tDescripcion.Text = String.Empty
            glueTipoAsiento.EditValue = -1
            glueTipoAsiento.Text = String.Empty
            glueDocumento.EditValue = -1
            glueDocumento.Text = String.Empty
            glueDocumentos.EditValue = -1
            gvDetalleAsiento.Columns.Clear()
            gcDetalleAsiento.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal IdAsiento As String)
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Id,
                                                    Cuenta,
                                                    Cuenta As IdCuenta,
                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                                    Documento,
                                                    RUC,
                                                    [Razon Social],
                                                    Factura,
                                                    [Sub Total Factura],
                                                    [Fecha Emision],
                                                    DebeCOR,
                                                    HaberCOR,
                                                    DebeUSD,
                                                    HaberUSD, 
                                                    COALESCE(IdRetencion,0) As IdRetencion
                                            From cAsientoDetalle 
                                            Where id_empresa = {0} And IdAsiento = '{1}'", IdEmpresa, IdAsiento), "AsientoDetalle")
            gvDetalleAsiento.Columns.Clear()
            gcDetalleAsiento.DataSource = ds.Tables(0)
            gvDetalleAsiento.Columns("Id").Width = 50
            gvDetalleAsiento.Columns("Id").OptionsColumn.AllowEdit = False
            gvDetalleAsiento.Columns("IdCuenta").OptionsColumn.AllowEdit = False
            gvDetalleAsiento.Columns("IdRetencion").Width = 100
            gvDetalleAsiento.Columns("IdRetencion").ColumnEdit = riglueRetenciones

            gvDetalleAsiento.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gvDetalleAsiento.Columns("Cuenta").ColumnEdit = riglueCuenta
            gvDetalleAsiento.Columns("Cuenta").Width = 300
            gvDetalleAsiento.Columns("Documento").Width = 130
            gvDetalleAsiento.Columns("DebeCOR").Width = 100
            gvDetalleAsiento.Columns("HaberCOR").Width = 100
            gvDetalleAsiento.Columns("DebeUSD").Width = 100
            gvDetalleAsiento.Columns("HaberUSD").Width = 100

            riteRUC.Mask.EditMask = Mask.MaskType.RegEx
            riteRUC.Mask.EditMask = "([a-z|A-Z|0-9]){14}"

            gvDetalleAsiento.Columns("RUC").Width = 130
            gvDetalleAsiento.Columns("RUC").ColumnEdit = riteRUC

            ritDebeC.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"
            ritDebeC.Mask.UseMaskAsDisplayFormat = True
            ritHaberC.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritHaberC.Mask.UseMaskAsDisplayFormat = True
            ritDebeU.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"
            ritDebeU.Mask.UseMaskAsDisplayFormat = True
            ritHaberU.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"
            ritHaberU.Mask.UseMaskAsDisplayFormat = True
            gvDetalleAsiento.Columns("Documento").ColumnEdit = ritDocumento
            gvDetalleAsiento.Columns("DebeCOR").ColumnEdit = ritDebeC
            gvDetalleAsiento.Columns("HaberCOR").ColumnEdit = ritHaberC
            gvDetalleAsiento.Columns("DebeUSD").ColumnEdit = ritDebeU
            gvDetalleAsiento.Columns("HaberUSD").ColumnEdit = ritHaberU

            gvDetalleAsiento.GroupSummary.Add()
            gvDetalleAsiento.Columns.Item("DebeCOR").Summary.Add(Data.SummaryItemType.Sum, "DebeCOR", "Total: {0:n2}")
            gvDetalleAsiento.Columns.Item("HaberCOR").Summary.Add(Data.SummaryItemType.Sum, "HaberCOR", "Total: {0:n2}")
            gvDetalleAsiento.Columns.Item("DebeUSD").Summary.Add(Data.SummaryItemType.Sum, "DebeUSD", "Total: {0:n2}")
            gvDetalleAsiento.Columns.Item("HaberUSD").Summary.Add(Data.SummaryItemType.Sum, "HaberUSD", "Total: {0:n2}")

            If tIdAsiento.EditValue <> "Esperando..." Then
                ds = objnFG.Consultas(String.Format("Select Coalesce(SUM(DebeCOR),0),
                                                            Coalesce(SUM(HaberCOR),0),
                                                            Coalesce(SUM(DebeUSD),0),
                                                            Coalesce(SUM(HaberUSD),0)
                                                     From cAsientoDetalle Where id_empresa = {0}
                                                     And IdAsiento = '{1}';", IdEmpresa, IdAsiento), "Diferencias")

                teDifDebe.EditValue = ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1)
                teDifHaber.EditValue = ds.Tables(0).Rows(0).Item(2) - ds.Tables(0).Rows(0).Item(3)
            Else
                teDifDebe.EditValue = 0
                teDifHaber.EditValue = 0
            End If
            gvDetalleAsiento.OptionsView.ColumnAutoWidth = False
            CargarContadordeDetalledeAsiento(IdEmpresa, IdAsiento)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tIdAsiento.Text <> "Esperando..." Then
            ds = objnFG.Consultas(String.Format("Select Case When Sum(DebeCOR) Is Null Then 0 Else Sum(DebeCOR) End, Case When Sum(HaberCOR) Is Null Then 0 Else Sum(HaberCOR) End From cAsientoDetalle Where id_empresa = {0} And IdAsiento = '{1}'", IdEmpresa, tIdAsiento.Text), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Mensaje = String.Format("El comprobante esta cuadrado con un valor en el debe de: {0} y un valor en el haber de: {1}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1))
                Return True
            Else
                Mensaje = String.Format("El comprobante esta descuadrado con un valor en el debe de: {0} y un valor en el haber de: {1}, y una diferencia de: {2}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1), ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1))
                Return False
            End If
        End If
    End Function

    Private Sub gvDetalleAsiento_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleAsiento.CellValueChanged
        Dim ds As New DataSet
        Dim dt As New DataSet

        If e.Column.FieldName.ToString = "Cuenta" Then
            gvDetalleAsiento.SetFocusedRowCellValue("IdCuenta", gvDetalleAsiento.GetFocusedRowCellValue("Cuenta"))
            rigluevCuenta.OptionsView.ColumnAutoWidth = False
            rigluevCuenta.BestFitColumns()
            riglueCuenta.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("   Select Descripcion,ER 
                                                    From cCatalogoContable 
                                                    Where Cuenta = '{0}' And id_empresa = {1}",
                                                gvDetalleAsiento.GetFocusedRowCellValue("Cuenta"),
                                                IdEmpresa), "Consulta")
            bER = ds.Tables(0).Rows(0).Item(1)

            dt = objnFG.Consultas(String.Format("   IF EXISTS(
                                                        Select [Cuenta Contable]
                                                        From faRetenciones
                                                        Where id_empresa = {1} And
                                                        [Cuenta Contable] = '{0}' And
                                                        (Efectuadas = 0 Or Efectuadas IS NULL)
                                                    )
                                                    Begin
                                                        Select 1
                                                    End
                                                    Begin
                                                        Select 0
                                                    End;",
                                                gvDetalleAsiento.GetFocusedRowCellValue("Cuenta"),
                                                IdEmpresa), "Consulta")
            IdRet = dt.Tables(0).Rows(0).Item(0)
        ElseIf e.Column.FieldName.ToString = "DebeCOR" Then
            ColumnaModificad = "DebeCOR"
        ElseIf e.Column.FieldName.ToString = "HaberCOR" Then
            ColumnaModificad = "HaberCOR"
        ElseIf e.Column.FieldName.ToString = "DebeUSD" Then
            ColumnaModificad = "DebeUSD"
        ElseIf e.Column.FieldName.ToString = "HaberUSD" Then
            ColumnaModificad = "HaberUSD"
        Else
            ColumnaModificad = e.Column.FieldName.ToString
        End If
    End Sub

    Private Sub gvDetalleAsiento_InitNewRow(ByVal sender As Object, ByVal e As InitNewRowEventArgs) Handles gvDetalleAsiento.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Id"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeCOR"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberCOR"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeUSD"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberUSD"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total Factura"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFecha.EditValue, "yyyy/MM/dd"))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
        deFecha.Enabled = False
    End Sub

    Private Sub gvDetalleAsiento_InvalidRowException(ByVal sender As Object, ByVal e As InvalidRowExceptionEventArgs) Handles gvDetalleAsiento.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleAsiento_RowUpdated(ByVal sender As Object, ByVal e As RowObjectEventArgs) Handles gvDetalleAsiento.RowUpdated
        Try
            If Validar() Then
                objeACM.IdEmpresa = IdEmpresa
                objeACM.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACM.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeACM.Descripcion = tDescripcion.Text
                objeACM.TipoAsiento = glueTipoAsiento.EditValue
                objeACM.TipoDocumento = glueDocumento.EditValue
                objeACM.TasaCambio = Val(tTC.Text)
                objeACM.Uc = Usuario
                objeACM.Um = Usuario
                objeACD.IdEmpresa = IdEmpresa
                objeACD.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACD.Id = gvDetalleAsiento.GetFocusedRowCellValue("Id")
                objeACD.Cuenta = gvDetalleAsiento.GetFocusedRowCellValue("Cuenta")
                objeACD.IdCentroCosto = gvDetalleAsiento.GetFocusedRowCellValue("IdCentroCosto")

                objeACD.Documento = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("Documento")), "", gvDetalleAsiento.GetFocusedRowCellValue("Documento"))
                objeACD.RUC = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("RUC")), "", gvDetalleAsiento.GetFocusedRowCellValue("RUC"))
                objeACD.RazonSocial = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("Razon Social")), "", gvDetalleAsiento.GetFocusedRowCellValue("Razon Social"))
                objeACD.Factura = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("Factura")), "", gvDetalleAsiento.GetFocusedRowCellValue("Factura"))
                objeACD.SubTotalFactura = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("Sub Total Factura")), 0, gvDetalleAsiento.GetFocusedRowCellValue("Sub Total Factura"))
                objeACD.FechaEmision = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("Fecha Emision")), Format(deFecha.EditValue, "yyyy/MM/dd"), gvDetalleAsiento.GetFocusedRowCellValue("Fecha Emision"))
                objeACD.IdRetencion = IIf(IsDBNull(gvDetalleAsiento.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleAsiento.GetFocusedRowCellValue("IdRetencion"))

                If gvDetalleAsiento.GetFocusedRowCellValue("Id") > 0 Then
                    Select Case ColumnaModificad
                        Case "DebeCOR"
                            objeACD.DebeCOR = gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")
                            objeACD.HaberCOR = 0
                            objeACD.DebeUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")) / Val(tTC.EditValue)
                            objeACD.HaberUSD = 0
                        Case "HaberCOR"
                            objeACD.DebeCOR = 0
                            objeACD.HaberCOR = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR"))
                            objeACD.DebeUSD = 0
                            objeACD.HaberUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR")) / Val(tTC.EditValue)
                        Case "DebeUSD"
                            objeACD.DebeCOR = gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD") * Val(tTC.EditValue)
                            objeACD.HaberCOR = 0
                            objeACD.DebeUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD"))
                            objeACD.HaberUSD = 0
                        Case "HaberUSD"
                            objeACD.DebeCOR = 0
                            objeACD.HaberCOR = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD")) * Val(tTC.EditValue)
                            objeACD.DebeUSD = 0
                            objeACD.HaberUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD"))
                        Case Else
                            objeACD.DebeCOR = Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR"))
                            objeACD.HaberCOR = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR"))
                            objeACD.DebeUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD"))
                            objeACD.HaberUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD"))
                    End Select
                Else
                    If gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR") > 0 And gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD") = 0 Then
                        objeACD.DebeCOR = gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")
                        objeACD.DebeUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")) / Val(tTC.EditValue)
                        objeACD.HaberCOR = 0
                        objeACD.HaberUSD = 0
                    ElseIf gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR") = 0 And gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD") > 0 Then
                        objeACD.DebeCOR = gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD") * Val(tTC.EditValue)
                        objeACD.DebeUSD = gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD")
                        objeACD.HaberCOR = 0
                        objeACD.HaberUSD = 0
                    ElseIf gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR") > 0 And gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD") = 0 Then
                        objeACD.HaberCOR = gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR")
                        objeACD.HaberUSD = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR")) / Val(tTC.EditValue)
                        objeACD.DebeCOR = 0
                        objeACD.DebeUSD = 0
                    ElseIf gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR") = 0 And gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD") > 0 Then
                        objeACD.HaberCOR = Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD")) * Val(tTC.EditValue)
                        objeACD.HaberUSD = gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD")
                        objeACD.DebeCOR = 0
                        objeACD.DebeUSD = 0
                    Else
                        objeACD.DebeCOR = gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")
                        objeACD.HaberCOR = gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR")
                        objeACD.DebeUSD = gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD")
                        objeACD.HaberUSD = gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD")
                    End If
                End If

                objeACD.Uc = Usuario
                objeACD.Um = Usuario
                objnAC.acAsientos(objeACM, objeACD, 1)
                tIdAsiento.Text = objeACM.IdAsiento
                CargarDetalle(IdEmpresa, tIdAsiento.Text)
                CargarContadordeDetalledeAsiento(IdEmpresa, tIdAsiento.Text)
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleAsiento_ValidateRow(ByVal sender As Object, ByVal e As ValidateRowEventArgs) Handles gvDetalleAsiento.ValidateRow
        Dim dt As New DataSet
        Dim ds As New DataSet

        Dim Vista As GridView = CType(sender, GridView)
        Dim cDebeC As GridColumn = Vista.Columns("DebeCOR")
        Dim cHaberC As GridColumn = Vista.Columns("HaberCOR")
        Dim cDebeU As GridColumn = Vista.Columns("DebeUSD")
        Dim cHaberU As GridColumn = Vista.Columns("HaberUSD")
        Dim cCuenta As GridColumn = Vista.Columns("Cuenta")
        Dim cLinea As GridColumn = Vista.Columns("Id")
        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")
        Dim cIdRet As GridColumn = Vista.Columns("IdRetencion")

        Dim vDebeC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeC), Double)
        Dim vHaberC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberC), Double)
        Dim vDebeU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeU), Double)
        Dim vHaberU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberU), Double)
        Dim vLinea As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cLinea), Integer)
        Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
        Dim vIdRet As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdRet), Integer)

        Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.Text))

        ds = objnFG.Consultas(String.Format("   Select Descripcion,ER 
                                                    From cCatalogoContable 
                                                    Where Cuenta = '{0}' And id_empresa = {1}",
                                                gvDetalleAsiento.GetFocusedRowCellValue("Cuenta"),
                                                IdEmpresa), "Consulta")
        bER = ds.Tables(0).Rows(0).Item(1)

        dt = objnFG.Consultas(String.Format("   IF EXISTS(
                                                        Select [Cuenta Contable]
                                                        From faRetenciones
                                                        Where id_empresa = {1} And
                                                        [Cuenta Contable] = '{0}' And
                                                        (Efectuadas = 0 Or Efectuadas IS NULL)
                                                    )
                                                    Begin
                                                        Select 1
                                                    End
                                                    Begin
                                                        Select 0
                                                    End;",
                                                gvDetalleAsiento.GetFocusedRowCellValue("Cuenta"),
                                                IdEmpresa), "Consulta")
        IdRet = dt.Tables(0).Rows(0).Item(0)

        If Tasa = 0 Then
            e.Valid = False
            Exit Sub
        End If

        If Vista.GetRowCellValue(e.RowHandle, cLinea) = 0 Then
            Select Case ColumnaModificad
                Case "DebeCOR"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeUSD"), Math.Round((Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeCOR")) / Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberCOR"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberUSD"), 0)
                Case "HaberCOR"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeCOR"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeUSD"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberUSD"), Math.Round((Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberCOR")) / Val(tTC.EditValue)), 2))
                Case "DebeUSD"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeCOR"), Math.Round((Val(gvDetalleAsiento.GetFocusedRowCellValue("DebeUSD")) * Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberCOR"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberUSD"), 0)
                Case "HaberUSD"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeCOR"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeUSD"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberCOR"), Math.Round((Val(gvDetalleAsiento.GetFocusedRowCellValue("HaberUSD")) * Val(tTC.EditValue)), 2))
            End Select
        End If

        If Val(Vista.GetRowCellValue(e.RowHandle, cDebeC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cDebeU)) = 0 _
            And Val(Vista.GetRowCellValue(e.RowHandle, cHaberC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberU)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cDebeC, "El valor debe de ser mayor que cero en al menos el Debe o el Haber, no puede ser todo en 0")
        ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCuenta)) Then
            e.Valid = False
            Vista.SetColumnError(cCuenta, "Debe seleccionar una cuenta contable transaccional")
        ElseIf EsTransaccional(Vista.GetRowCellValue(e.RowHandle, cCuenta)) = False Then
            e.Valid = False
            Vista.SetColumnError(cCuenta, "La Cuenta contable debe ser Transaccional para poder formar parte de este asiento")
        ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 And bER Then
            e.Valid = False
            Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
        ElseIf IdRet And (vIdRet = 0 Or vIdRet = -1) Then
            e.Valid = False
            Vista.SetColumnError(cIdRet, "La Cuenta Contable utilizada está relacionada con una cuenta de retención, por favor elija el Id de Retención para continuar")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción del Asiento Contable es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueTipoAsiento.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de asiento contable", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueTipoAsiento.Focus()
        ElseIf glueDocumento.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de documento del asiento contable", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueDocumento.Focus()
        ElseIf Val(tTC.Text) = 0 Or tTC.Text = vbNullString Then
            MsgBox("La tasa de cambio para la fecha actual debe ser mayor que cero", vbOKOnly, "Advertencia")
            Validar = False
            Me.tTC.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Revertido") = True Or gvRegistros.GetFocusedRowCellValue("Aplicado") = True Or gvRegistros.GetFocusedRowCellValue("Declarado") = True _
           Or gvRegistros.GetFocusedRowCellValue("TipoDocumento") <> 1 Then
            MsgBox("Este Asiento no puede ser modificado porque puede estar Revertido, Aplicado, Declarado o no es original del módulo", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcAsientos.SelectedTabPageIndex = 1
        deFecha.Focus()
        tEmpresa.Text = gvRegistros.GetFocusedRowCellValue("id_empresa")
        tIdAsiento.Text = gvRegistros.GetFocusedRowCellValue("IdAsiento")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueTipoAsiento.EditValue = Val(gvRegistros.GetFocusedRowCellValue("TipoAsiento"))
        glueDocumento.EditValue = Val(gvRegistros.GetFocusedRowCellValue("TipoDocumento"))
        tTC.Text = Val(gvRegistros.GetFocusedRowCellValue("TasaCambio"))
        deFecha.Enabled = False
        CargarDetalle(IdEmpresa, tIdAsiento.Text)
    End Sub

    Private Sub CargarContadordeDetalledeAsiento(ide As Integer, ida As String)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Max(Id) Is Null Then 0 Else Max(Id) End From cAsientoDetalle Where id_empresa = {0} And IdAsiento = '{1}'", ide, ida), "DAC")
        If ds.Tables(0).Rows.Count = 0 Then
            seCuentaDetalle.Value = 0
            seCuentaDetalle.Properties.MaxValue = 0
        Else
            seCuentaDetalle.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Transaccional From cCatalogoContable Where id_empresa = {0} And Cuenta = '{1}'", IdEmpresa, Cuenta), "CT")
        EsTransaccional = ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub deFecha_Validating(sender As Object, e As CancelEventArgs) Handles deFecha.Validating
        tTC.Text = BuscarTC()
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf Val(tTC.Text) = 0 Or tTC.Text = vbNullString Then
            MsgBox("La tasa de cambio no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar un asiento contable", vbOKOnly, "Advertencia")
            Habilitar(False)
            CargarAP()
            gcDetalle.Enabled = False
        Else
            gcDetalle.Enabled = True
            tDescripcion.Focus()
            gcEliminarDAC.Enabled = True
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueDocumento_Popup(sender As Object, e As EventArgs) Handles glueDocumento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDocumentos_Popup(sender As Object, e As EventArgs) Handles glueDocumentos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTipoAsiento_Popup(sender As Object, e As EventArgs) Handles glueTipoAsiento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit1_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit1.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCuenta_Popup(sender As Object, e As EventArgs) Handles riglueCuenta.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Refrescar"
                    ModuloAccesado = 1
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                    ActualizarAP()
                    CargarAuxiliares()
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcAsientos.SelectedTabPageIndex = 1
                    deFecha.Focus()
                    tEmpresa.Text = IdEmpresa
                    tIdAsiento.Text = "Esperando..."
                    CargarDetalle(IdEmpresa, tIdAsiento.Text)
                    glueDocumento.EditValue = 1
                    glueTipoAsiento.EditValue = 2
                    glueDocumento.Properties.ReadOnly = True
                    glueTipoAsiento.Properties.ReadOnly = True
                    Crear = True
                    tTC.Text = BuscarTC()
                    deFecha.Enabled = True
                    seCuentaDetalle.Value = 0
                Case "Interno"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrAsientos() With {.DataSource = Nothing}

                    Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
                    Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")

                    If rgOpcion.SelectedIndex = 1 Then
                        If glueDocumentos.EditValue = -1 Then
                            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, "", Fi, Ff)
                        Else
                            Informe.DataSource = objnAC.ImprimirAsientosxModulo(IdEmpresa, "", Fi, Ff, glueDocumentos.EditValue)
                        End If
                    ElseIf rgOpcion.SelectedIndex = 0 Then
                        If glueDocumentos.EditValue = -1 Then
                            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff)
                        Else
                            Informe.DataSource = objnAC.ImprimirAsientosxModulo(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff, glueDocumentos.EditValue)
                        End If
                    Else
                        MsgBox("Debe Seleccionar el tipo de Vista para la impresión para continuar", vbOKOnly, "Advertencia")
                        rgOpcion.Focus()
                        DialogodeEspera.Close()
                        Exit Sub
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xrTitulo.Text = "COMPROBANTE DE DIARIO"
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Autorizado"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrAsientosAutorizados() With {.DataSource = Nothing}

                    ds = objnFG.Consultas(String.Format("Select Coalesce([Elaborado Por],''),
                                                                Coalesce([Elaborado Cargo],''),
                                                                Coalesce([Revisado Por],''),
                                                                Coalesce([Revisado Cargo],''),
                                                                Coalesce([Autorizado Por],''),
                                                                Coalesce([Autorizado Cargo],'')
                                                        From mseFirmas
                                                        Where id_empresa = {0} And IdModulo = 1;", IdEmpresa), "Firmas")

                    Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
                    Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")

                    If rgOpcion.SelectedIndex = 1 Then
                        If glueDocumentos.EditValue = -1 Then
                            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, "", Fi, Ff)
                        Else
                            Informe.DataSource = objnAC.ImprimirAsientosxModulo(IdEmpresa, "", Fi, Ff, glueDocumentos.EditValue)
                        End If
                    Else
                        If glueDocumentos.EditValue = -1 Then
                            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff)
                        Else
                            Informe.DataSource = objnAC.ImprimirAsientosxModulo(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff, glueDocumentos.EditValue)
                        End If
                    End If

                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item(0) = String.Empty Then
                            Informe.xrRotEP.Visible = False
                            Informe.xrEP.Visible = False
                            Informe.xrEC.Visible = False
                        Else
                            Informe.xrRotEP.Visible = True
                            Informe.xrEP.Visible = True
                            Informe.xrEP.Text = ds.Tables(0).Rows(0).Item(0)
                            Informe.xrEC.Visible = True
                            Informe.xrEC.Text = ds.Tables(0).Rows(0).Item(1)
                        End If

                        If ds.Tables(0).Rows(0).Item(2) = String.Empty Then
                            Informe.xrRotRP.Visible = False
                            Informe.xrRP.Visible = False
                            Informe.xrRC.Visible = False
                        Else
                            Informe.xrRotRP.Visible = True
                            Informe.xrRP.Visible = True
                            Informe.xrRP.Text = ds.Tables(0).Rows(0).Item(2)
                            Informe.xrRC.Visible = True
                            Informe.xrRC.Text = ds.Tables(0).Rows(0).Item(3)
                        End If

                        If ds.Tables(0).Rows(0).Item(4) = String.Empty Then
                            Informe.xrRotAP.Visible = False
                            Informe.xrAP.Visible = False
                            Informe.xrAC.Visible = False
                        Else
                            Informe.xrRotAP.Visible = True
                            Informe.xrAP.Visible = True
                            Informe.xrAP.Text = ds.Tables(0).Rows(0).Item(4)
                            Informe.xrAC.Visible = True
                            Informe.xrAC.Text = ds.Tables(0).Rows(0).Item(5)
                        End If
                    Else
                        Informe.xrRotEP.Visible = False
                        Informe.xrEP.Visible = False
                        Informe.xrEC.Visible = False

                        Informe.xrRotRP.Visible = False
                        Informe.xrRP.Visible = False
                        Informe.xrRC.Visible = False

                        Informe.xrRotAP.Visible = False
                        Informe.xrAP.Visible = False
                        Informe.xrAC.Visible = False
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.XrLabel2.Text = RazonSocial
                        Informe.xrTitulo.Text = "COMPROBANTE DE DIARIO"
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Soportes"
                    Dim xfAS As New xfAsientoSoportes

                    If gvRegistros.GetFocusedRowCellValue("IdAsiento") <> vbNullString Then
                        xfAS.tIdAsiento.Text = gvRegistros.GetFocusedRowCellValue("IdAsiento")
                        xfAS.tEmpresa.Text = IdEmpresa
                        xfAS.teRazonSocial.Text = RazonSocial
                        xfAS.tIdSoporte.Text = ""
                        xfAS.ShowDialog()
                    End If
                Case "Copiar"
                    Dim fCopiarAsiento As New xfCopiarAsiento
                    If gvRegistros.GetFocusedRowCellValue("IdAsiento") = "" Or gvRegistros.GetFocusedRowCellValue("IdAsiento") = vbNullString Then
                        MsgBox("Debe seleccionar un Asiento Contable para Copiar", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    xfCopiarAsiento.tIdAsiento.Text = gvRegistros.GetFocusedRowCellValue("IdAsiento")
                    xfCopiarAsiento.ShowDialog()
                Case "Borrar"
                    Dim dc As New DataSet

                    If gvRegistros.GetFocusedRowCellValue("Tipo Documento") = 6 Then
                        dc = objnFG.Consultas(String.Format("
                            IF EXISTS(
                                Select IdPago
                                From faFacturasPagos
                                Where id_empresa = {0} And AsientoContable = '{1}'
                            )
                            BEGIN
                                Select 1     
                            END
                            ELSE
                            BEGIN
                                Select 0
                            END
                        ", IdEmpresa,
                           gvRegistros.GetFocusedRowCellValue("IdAsiento")), "ValidaAsiento")

                        If dc.Tables(0).Rows(0).Item(0) = 1 Then
                            MsgBox("No se puede borrar este asiento porque pertenece a una Nota de Crédito, vaya al módulo de Clientes e intente borrarlo a partir de ese punto", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If

                    If gvRegistros.GetFocusedRowCellValue("Tipo Documento") = 7 Then
                        dc = objnFG.Consultas(String.Format("
                            IF EXISTS(
                                Select IdPago
                                From ciEntradas
                                Where id_empresa = {0} And IdAsientoContable = '{1}'
                            )
                            BEGIN
                                Select 1     
                            END
                            ELSE
                            BEGIN
                                Select 0
                            END
                        ", IdEmpresa,
                           gvRegistros.GetFocusedRowCellValue("IdAsiento")), "ValidaAsiento")

                        If dc.Tables(0).Rows(0).Item(0) = 1 Then
                            MsgBox("No se puede borrar este asiento porque pertenece a una entrada generada automáticamente por una Nota de Crédito por devolución de productos, vaya al módulo de Clientes e intente borrarlo a partir de ese punto", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If

                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("TipoAsiento") = 3 And gvRegistros.GetFocusedRowCellValue("TipoDocumento") = 4 Then
                        MsgBox("No se puede Eliminar desde este módulo el Asiento, por favor utilice la opción original para hacerlo", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Aplicado") = False And gvRegistros.GetFocusedRowCellValue("Revertido") = False And gvRegistros.GetFocusedRowCellValue("Declarado") = False Then
                        If gvRegistros.GetFocusedRowCellValue("IdAsiento") <> vbNullString Then
                            Try
                                If MsgBox("¿Esta seguro que desea Eliminar este Asiento?", vbYesNo, "Por favor elija una Opción") = vbYes Then
                                    objnAC.EliminarAsientoContable(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"))
                                    Habilitar(True)
                                    Limpiar()
                                    xtcAsientos.SelectedTabPageIndex = 0
                                    CargarAP()
                                    ActualizarAP()
                                Else
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If
                    Else
                        MsgBox("El Asiento no puede ser eliminado si ha sido Revertido, Aplicado a algún cierre o Declarado, por favor revise", vbOKOnly, "Advertencia")
                    End If
                Case "Cambiar Fecha"
                    Dim xfCFAC As New xfCambiarFechaAsiento

                    xfCFAC.tEmpresa.Text = IdEmpresa
                    xfCFAC.tIdAsiento.Text = gvRegistros.GetFocusedRowCellValue("IdAsiento")
                    xfCFAC.tIdNAsiento.Text = "Esperando..."
                    xfCFAC.deFechaActual.Text = gvRegistros.GetFocusedRowCellValue("Fecha")
                    xfCFAC.deFecha.EditValue = Format(Now, "dd/MM/yyyy")
                    xfCFAC.ShowDialog()
                    Habilitar(True)
                    Limpiar()
                    xtcAsientos.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                Case "Guia"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrGuiaAsientosContables() With {.DataSource = Nothing} 'xrAsientosGuia() With {.DataSource = Nothing}
                    Dim dsm As New DataSet
                    Dim dl As New DataSet

                    dl = objnFG.Consultas(String.Format("SELECT Logo FROM mseEmpresas WHERE id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
                    Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")

                    objnFG.ConsultaEspecial(dsm, String.Format("Select * From dbo.fImprimirResumenxTipoAsientoContable({0},'{1}','{2}',{3})",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        IIf(glueDocumentos.EditValue <= 0, 0, glueDocumentos.EditValue)), "Reporte")

                    Informe.DataSource = dsm.Tables("Reporte")
                    'Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirResumenxTipoAsientoContable({0},'{1}','{2}',{3})",
                    '                                                    IdEmpresa,
                    '                                                    Fi,
                    '                                                    Ff,
                    '                                                    IIf(glueDocumentos.EditValue <= 0, 0, glueDocumentos.EditValue)), "Reporte")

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

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xrlEmpresa.Text = RazonSocial
                        Informe.xrlPeriodo.Text = String.Format("Período del {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAccion_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAccion.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                Case "Catalogo Contable"
                    Dim CC As New xfcCatalogoContable 'xfCatalogoC
                    CC.Show()
                Case "Remover Detalle"
                    If seCuentaDetalle.Value = 0 Then
                        MsgBox("No se puede realizar la operación, porque el control indica que no existe ninguna cuenta de detalle, por favor verifique", vbOKOnly, "Advertencia")
                        tDescripcion.Select()
                    Else
                        Try
                            If MsgBox(String.Format("¿Esta seguro(a) de querer eliminar el detalle del asiento: {0}", seCuentaDetalle.Value), vbYesNo, "Advertencia") = vbYes Then
                                objnAC.EliminarDetalleAsiento(IdEmpresa, tIdAsiento.Text, seCuentaDetalle.Value)
                                CargarDetalle(IdEmpresa, tIdAsiento.Text)
                            End If
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Finalizar"
                    Dim Msj As String = vbNullString
                    If ComprobanteCuadrado(Msj) Then
                        MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
                        Habilitar(True)
                        Limpiar()
                        xtcAsientos.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        Crear = False
                    Else
                        If MsgBox(Msj & ", ¿Desea finalizar el asiento en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                            Habilitar(True)
                            Limpiar()
                            xtcAsientos.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                            Crear = False
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub riglueRetenciones_Popup(sender As Object, e As EventArgs) Handles riglueRetenciones.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class