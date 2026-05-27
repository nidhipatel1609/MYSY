Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient

Public Class Rpt_Dynamic_report
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim rval, SqlStr As String
    Dim retval As Integer
    Dim ds As DataSet
    '  Dim row_index As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            bind_ddl()
            Tabs.ActiveTabIndex = 0
            'retval = objdl.Check_Selection_Field(DDL_List.SelectedValue)
            'bind_ddl()

            Session("Designation") = "Help Desk Controller"
            Session("DesignationID") = 2061
            Session("Designation") = "Help Desk Controller"
            Session("userid") = "229"
        End If



    End Sub
    Public Sub bind_ddl()
        DDL_List.DataSource = objdl.get_ReportName()
        DDL_List.DataTextField = "Report_desc"
        DDL_List.DataValueField = "Report_id"
        DDL_List.DataBind()
        DDL_List.Items.Insert(0, "---Select Report---")

        If DDL_List.Items.Count > 1 Then
            DDL_List.Items.Insert(DDL_List.Items.Count, New ListItem("New Report", "-1"))
        Else
            DDL_List.Items.Insert(1, New ListItem("New Report", "-1"))
        End If
    End Sub

    Public Sub bind()

        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record, ds_detail, ds_hdr As DataSet
        Dim sqlparam(0) As SqlParameter


        sqlparam(0) = New SqlParameter("@Report_id", DDL_List.SelectedValue)
        ds_record = objdl.Bind_rpt_Dynamic_report(DDL_List.SelectedValue)

        '  ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_dynamic_report")
        ds_detail = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_General_report", sqlparam)
        If ds_record.Tables(0).Rows.Count > 0 Then
            ds_hdr = objdl.Get_report_header(DDL_List.SelectedValue)
            Dim p As ReportParameter() = New ReportParameter(53) {}
            'Dim rp As New ReportParameter("p1", "1")
            'Dim group_para As New ReportParameter("sum", "1")
            'Dim detail_para As New ReportParameter("dtl", "1")

            fldset.visible = True
            Pnl_data.Visible = True

            p(0) = New ReportParameter("Studentid", ds_record.Tables(0).Rows(0)("StudentID").ToString)
            p(1) = New ReportParameter("BoardName", ds_record.Tables(0).Rows(0)("BoardName").ToString)
            p(2) = New ReportParameter("HSCBoardid", ds_record.Tables(0).Rows(0)("HSCBoardId").ToString)
            p(3) = New ReportParameter("HScStreamid", ds_record.Tables(0).Rows(0)("HSCStreamId").ToString)

            p(4) = New ReportParameter("HSCYear", ds_record.Tables(0).Rows(0)("HSCYear").ToString)
            p(5) = New ReportParameter("HSCSeatNo", ds_record.Tables(0).Rows(0)("HSCSeatNo").ToString)
            p(6) = New ReportParameter("HSCMonth", ds_record.Tables(0).Rows(0)("HSCMonth").ToString)
            p(7) = New ReportParameter("Student", ds_record.Tables(0).Rows(0)("Student").ToString)


            p(8) = New ReportParameter("DOB", ds_record.Tables(0).Rows(0)("DOB").ToString)
            p(9) = New ReportParameter("Gender", ds_record.Tables(0).Rows(0)("Gender").ToString)
            p(10) = New ReportParameter("Category", ds_record.Tables(0).Rows(0)("Category").ToString)
            p(11) = New ReportParameter("MobileNo", ds_record.Tables(0).Rows(0)("MobileNo").ToString)
            p(12) = New ReportParameter("EmailID", ds_record.Tables(0).Rows(0)("EmailID").ToString)

            p(13) = New ReportParameter("CAdd1", ds_record.Tables(0).Rows(0)("CAdd1").ToString)
            p(14) = New ReportParameter("CCity", ds_record.Tables(0).Rows(0)("CCity").ToString)
            p(15) = New ReportParameter("District_name", ds_record.Tables(0).Rows(0)("District").ToString)
            p(16) = New ReportParameter("Taluka", ds_record.Tables(0).Rows(0)("Taluka").ToString)

            p(17) = New ReportParameter("CPinCode", ds_record.Tables(0).Rows(0)("CPinCode").ToString)
            p(18) = New ReportParameter("LossAs", ds_record.Tables(0).Rows(0)("LossAs").ToString)
            p(19) = New ReportParameter("Martyr_PH", ds_record.Tables(0).Rows(0)("Martyr_PH").ToString)
            p(20) = New ReportParameter("Total_Income", ds_record.Tables(0).Rows(0)("Total_Income").ToString)

            p(21) = New ReportParameter("School_Name", ds_record.Tables(0).Rows(0)("School_Name").ToString)
            p(22) = New ReportParameter("School_Address", ds_record.Tables(0).Rows(0)("School_Address").ToString)
            p(23) = New ReportParameter("SVIllage", ds_record.Tables(0).Rows(0)("SVIllage").ToString)
            p(24) = New ReportParameter("Percentage", ds_record.Tables(0).Rows(0)("Percentage").ToString)
            p(25) = New ReportParameter("Percentile", ds_record.Tables(0).Rows(0)("Percentile").ToString)

            p(26) = New ReportParameter("Stream", ds_record.Tables(0).Rows(0)("Stream").ToString)
            p(27) = New ReportParameter("Yr_Tut_Fees", ds_record.Tables(0).Rows(0)("Yr_Tut_Fees").ToString)
            p(28) = New ReportParameter("Yr_Oth_Fees", ds_record.Tables(0).Rows(0)("Yr_Oth_Fees").ToString)
            p(29) = New ReportParameter("Yr_Tot_Fees", ds_record.Tables(0).Rows(0)("Yr_Tot_Fees").ToString)
            p(30) = New ReportParameter("Instute_Name", ds_record.Tables(0).Rows(0)("Instute_Name").ToString)

            p(31) = New ReportParameter("Programe_Name", ds_record.Tables(0).Rows(0)("Programe_Name").ToString)
            p(32) = New ReportParameter("Course_Name", ds_record.Tables(0).Rows(0)("Course_Name").ToString)
            p(33) = New ReportParameter("Duration_Course", ds_record.Tables(0).Rows(0)("Duration_Course").ToString)
            p(34) = New ReportParameter("Print_ID", ds_record.Tables(0).Rows(0)("Print_ID").ToString)
            p(35) = New ReportParameter("Type_Instute", ds_record.Tables(0).Rows(0)("Type_Instute").ToString)

            p(36) = New ReportParameter("Instute_Add", ds_record.Tables(0).Rows(0)("Instute_Add").ToString)
            p(37) = New ReportParameter("University_Name", ds_record.Tables(0).Rows(0)("University_Name").ToString)
            p(38) = New ReportParameter("School_taluka", ds_record.Tables(0).Rows(0)("School_taluka").ToString)
            p(39) = New ReportParameter("School_District", ds_record.Tables(0).Rows(0)("School_District").ToString)
            p(40) = New ReportParameter("PH", ds_record.Tables(0).Rows(0)("PH").ToString)

            p(41) = New ReportParameter("Bank_AC", ds_record.Tables(0).Rows(0)("Bank_AC").ToString)
            p(42) = New ReportParameter("MICR_CD", ds_record.Tables(0).Rows(0)("MICR_CD").ToString)
            p(43) = New ReportParameter("Branch_Name", ds_record.Tables(0).Rows(0)("Branch_Name").ToString)
            p(44) = New ReportParameter("BANK_IFSC_CD", ds_record.Tables(0).Rows(0)("BANK_IFSC_CD").ToString)
            p(45) = New ReportParameter("Bank_Name", ds_record.Tables(0).Rows(0)("Bank_Name").ToString)

            p(46) = New ReportParameter("Tribal_area", ds_record.Tables(0).Rows(0)("Tribal_area").ToString)
            p(47) = New ReportParameter("VerifiedBy", ds_record.Tables(0).Rows(0)("VerifiedBy").ToString)
            p(48) = New ReportParameter("Martyr_tag", ds_record.Tables(0).Rows(0)("Martyr_tag").ToString)
            p(49) = New ReportParameter("PH_login", ds_record.Tables(0).Rows(0)("PH_login").ToString)
            p(50) = New ReportParameter("Eligible_amt_scholarship", ds_record.Tables(0).Rows(0)("Eligible_amt_scholarship").ToString)

            p(51) = New ReportParameter("Final_tuition_fee", ds_record.Tables(0).Rows(0)("Final_tuition_fee").ToString)
            p(52) = New ReportParameter("Enroll_no", ds_record.Tables(0).Rows(0)("Enroll_no").ToString)
            p(53) = New ReportParameter("Oth_Schp", ds_record.Tables(0).Rows(0)("Oth_Schp").ToString)

            ReportViewer1.LocalReport.ReportPath = "RPT_Dynamic.rdlc"

            Dim reportDSDetail, reportdetails, rpt_hdr As ReportDataSource
            reportDSDetail = New ReportDataSource("DataSet1", ds_record.Tables(0))
            reportdetails = New ReportDataSource("DataSet2", ds_detail.Tables(0))
            rpt_hdr = New ReportDataSource("DS_header", ds_hdr.Tables(0))
            ReportViewer1.LocalReport.SetParameters(p)

            'Dim hdr As ReportParameter() = New ReportParameter(0) {}
            'hdr(0) = New ReportParameter("header", "General Report")
            'ReportViewer1.LocalReport.SetParameters(hdr)
            'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {rp})
            'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {group_para})
            'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {detail_para})
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            ReportViewer1.LocalReport.DataSources.Add(reportdetails)
            ReportViewer1.LocalReport.DataSources.Add(rpt_hdr)








            'Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
            'Dim streamids As String() = Nothing
            'Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
            'Dim format As String = "PDF"

            'deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
            'Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
            'Response.Clear()

            'If format = "PDF" Then
            '    Response.ContentType = "application/pdf"
            '    Response.AddHeader("Content-disposition", "filename=Report1.pdf")

            'End If

            'Response.OutputStream.Write(bytes, 0, bytes.Length)
            'Response.OutputStream.Flush()
            'Response.OutputStream.Close()
            'Response.Flush()
            'Response.Close()

            ReportViewer1.LocalReport.Refresh()
        Else
            Pnl_data.Visible = False
            fldset.Visible = False
            objdl.VBShowMess("No Record founds for this Report.")
        End If

    End Sub





    'Public Sub Run()
    '    Dim dataSetForMainTable = CreateDataSet()
    '    Dim mainTable__1 = MainTable.Create(dataSetForMainTable.Name)

    '    Dim body = New Body()
    '    body.AddReportItem(mainTable__1)

    '    ReportViewer1.AddReportSection(New ReportSection(body))

    '    Me.Report.AddDataSet(dataSetForMainTable)

    '    Me.DataSources.Add(New ReportDataSource(dataSetForMainTable.Name, MainTableDataSource.Create()))
    '    Me.DataSources.Add(New ReportDataSource(dataSetForSubTable.Name, SubTableDataSource.Create()))
    '    Me.CreateEmbeddedImages()

    'End Sub
    'Private Shared Function CreateDataSet() As DataSet
    '    Dim dataSet = New DataSet()
    '    dataSet.AddField(ElementProperty.Group)
    '    dataSet.AddField(ElementProperty.Period)
    '    dataSet.AddField(ElementProperty.Name)
    '    dataSet.AddField(ElementProperty.AtomicNumber)
    '    dataSet.AddField(ElementProperty.ChemicalSymbol)
    '    dataSet.AddField(ElementProperty.RelativeAtomicMass)
    '    dataSet.AddField(ElementProperty.MassUncertainty)
    '    dataSet.AddField(ElementProperty.ChemicalProperty)
    '    dataSet.AddField(ElementProperty.NaturalOccurrence)
    '    dataSet.AddField(ElementProperty.CountryOfDiscovery)
    '    dataSet.AddField(ElementProperty.State)
    '    dataSet.AddField(ElementProperty.Url)
    '    Return dataSet
    'End Function

    Protected Sub btn_show_Click(sender As Object, e As EventArgs) Handles btn_show.Click
        If DDL_List.SelectedIndex > 0 Then
            bind()
        Else
            objdl.VBShowMess("First Select Report List")
        End If

    End Sub

    Protected Sub btn_configure_Click(sender As Object, e As EventArgs) Handles btn_configure.Click
        Pnl_data.Visible = False
        fldset.Visible = False
        If DDL_List.SelectedIndex > 0 Then
            grv_data.DataSource = objdl.get_FieldName(DDL_List.SelectedValue)
            grv_data.DataBind()
            If grv_data.Rows.Count > 0 Then
                ' Pnl_configr.Visible = True
                Pnl_tab.Visible = True
                ' btn_field.Visible = True
            Else
                ' Pnl_configr.Visible = False
                Pnl_tab.Visible = False
                ' btn_field.Visible = False
            End If
        Else
            objdl.VBShowMess("First Select Report List")
        End If


        Tabs.ActiveTabIndex = 0
    End Sub
    Protected Sub grv_data_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles grv_data.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim status As String = CType(e.Row.FindControl("lblstatus"), Label).Text
            If status = "Y" Then
                DirectCast(e.Row.FindControl("chk_visible"), CheckBox).Checked = True
            End If

        End If

    End Sub

    'Protected Sub grv_data_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles grv_data.PageIndexChanging
    '    update_data()
    '    SaveCheckedValues()
    '    grv_data.PageIndex = e.NewPageIndex
    '    grv_data.DataSource = objdl.get_FieldName(DDL_List.SelectedValue)
    '    grv_data.DataBind()
    '    PopulateCheckedValues()
    'End Sub
    Public Sub update_data()
        Dim Visible As String = ""
        Dim NoOfRows As Integer = grv_data.Rows.Count
        For i = 0 To NoOfRows - 1

            Dim id As String = grv_data.DataKeys(grv_data.Rows(i).RowIndex).Value.ToString

            Dim chk As CheckBox = DirectCast(grv_data.Rows(i).FindControl("chk_visible"), CheckBox)
            If chk.Checked = True Then
                Visible = "Y"
                objdl.Field_visible_status(id, Visible, DDL_List.SelectedValue)
            Else
                Visible = "N"
                objdl.Field_visible_status(id, Visible, DDL_List.SelectedValue)
            End If


        Next
    End Sub

    Protected Sub btn_field_Click(sender As Object, e As EventArgs) Handles btn_field.Click
        update_data()
        objdl.VBShowMess("Field saved..")
        'bind()
        'retval = objdl.Check_Selection_Field(DDL_List.SelectedValue)
        'bind_ddl()
        'Pnl_tab.Visible = False
    End Sub
    'Private Sub PopulateCheckedValues()
    '    Dim userdetails As ArrayList = DirectCast(Session("CHECKED_ITEMS"), ArrayList)
    '    If userdetails IsNot Nothing AndAlso userdetails.Count > 0 Then
    '        For Each gvrow As GridViewRow In grv_data.Rows
    '            Dim index As Integer = CInt(grv_data.DataKeys(gvrow.RowIndex).Value)
    '            If userdetails.Contains(index) Then
    '                Dim myCheckBox As CheckBox = DirectCast(gvrow.FindControl("chk_visible"), CheckBox)
    '                myCheckBox.Checked = True
    '            End If
    '        Next
    '    End If
    'End Sub
    ''This method is used to save the checkedstate of values
    'Private Sub SaveCheckedValues()
    '    Dim userdetails As New ArrayList()
    '    Dim index As Integer = -1
    '    For Each gvrow As GridViewRow In grv_data.Rows
    '        index = CInt(grv_data.DataKeys(gvrow.RowIndex).Value)
    '        Dim result As Boolean = DirectCast(gvrow.FindControl("chk_visible"), CheckBox).Checked

    '        ' Check in the Session
    '        If Session("CHECKED_ITEMS") IsNot Nothing Then
    '            userdetails = DirectCast(Session("CHECKED_ITEMS"), ArrayList)
    '        End If
    '        If result Then
    '            If Not userdetails.Contains(index) Then
    '                userdetails.Add(index)
    '            End If
    '        Else
    '            userdetails.Remove(index)
    '        End If
    '    Next
    '    If userdetails IsNot Nothing AndAlso userdetails.Count > 0 Then
    '        Session("CHECKED_ITEMS") = userdetails
    '    End If
    'End Sub


    Protected Sub DDL_List_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDL_List.SelectedIndexChanged
        'Pnl_configr.Visible = False
        Pnl_tab.Visible = False
        Pnl_data.Visible = False
        fldset.Visible = False
        If DDL_List.SelectedValue = "-1" Then
            txt_rpt_name.Visible = True
            btn_new.Visible = True
            'btn_field.Visible = False
            btn_show.Visible = False
            btn_configure.Visible = False


        Else
            btn_new.Visible = False
            btn_show.Visible = True
            'btn_field.Visible = True
            txt_rpt_name.Visible = False
            btn_configure.Visible = True
        End If
    End Sub

    Protected Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
        If txt_rpt_name.Text = "" Then
            objdl.VBShowMess("Plz Enter New Report Name.")
            txt_rpt_name.Focus()
        Else
            rval = objdl.NewReport_configure(txt_rpt_name.Text)
            'Pnl_configr.Visible = False
            bind_ddl()
            DDL_List.SelectedValue = rval
            DDL_List.SelectedItem.Text = txt_rpt_name.Text
            ' btn_show.Visible = True
            'btn_configure.Visible = True
            ' btn_field.Visible = True
            grv_data.DataSource = objdl.get_FieldName(DDL_List.SelectedValue)
            grv_data.DataBind()
            btn_new.Visible = False
            txt_rpt_name.Visible = False
            Pnl_tab.Visible = True
            btn_show.Visible = True
            btn_configure.Visible = True

           
        End If
    End Sub
    'Public Sub update_data_new(ByVal id As String)
    '    Dim Visible As String = ""
    '    Dim NoOfRows As Integer = grv_data.Rows.Count
    '    For i = 0 To NoOfRows - 1

    '        '   Dim id As String = grv_data.DataKeys(grv_data.Rows(i).RowIndex).Value.ToString

    '        Dim chk As CheckBox = DirectCast(grv_data.Rows(i).FindControl("chk_visible"), CheckBox)
    '        If chk.Checked = True Then
    '            Visible = "Y"
    '            objdl.Field_visible_status(id, Visible, DDL_List.SelectedValue)
    '        Else
    '            Visible = "N"
    '            objdl.Field_visible_status(id, Visible, DDL_List.SelectedValue)
    '        End If


    '    Next
    'End Sub

    Protected Sub btn_hdr_Click(sender As Object, e As EventArgs) Handles btn_hdr.Click
        retval = objdl.NewReport_Header(DDL_List.SelectedValue, txt_hdr.Text)
    End Sub

    Protected Sub Tabs_ActiveTabChanged(sender As Object, e As EventArgs) Handles Tabs.ActiveTabChanged
        If Tabs.ActiveTabIndex = 4 Then 'back button 
            Pnl_tab.Visible = False
            btn_show.Visible = True
            retval = objdl.Check_Selection_Field(DDL_List.SelectedValue)
            bind_ddl()
        End If
        If Tabs.ActiveTabIndex = 1 Then
            'bind_board(ddl_board)
            
            condition()
        End If
        If Tabs.ActiveTabIndex = 3 Then
            'bind_board(ddl_board)

            Order_condition()
        End If
    End Sub
    Public Sub condition()
        Dim ds As DataSet
        ds = objdl.fetch_logical_condi(DDL_List.SelectedValue)

        If ds.Tables(0).Rows.Count > 0 Then

            ConditionRow(ds.Tables(0).Rows.Count)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(1).FindControl("ddl_field"), DropDownList)
                Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(2).FindControl("ddl_operator"), DropDownList)
                ddl1.SelectedValue = ds.Tables(0).Rows(i)("id").ToString()
                ddl2.SelectedItem.Text = ds.Tables(0).Rows(i)("Logical_op").ToString()
                bind_grd_oprion(ddl1)
                Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(3).FindControl("ddl_value"), DropDownList)
                ddl3.SelectedValue = ds.Tables(0).Rows(i)("Cond_Value").ToString()
                ' AddNewRowToGrid()

            Next

        Else
            SetInitialRow()
        End If

    End Sub
    Public Sub Order_condition()
        Dim ds As DataSet
        ds = objdl.fetch_Order_BY(DDL_List.SelectedValue)

        If ds.Tables(0).Rows.Count > 0 Then

            OrderBYRow(ds.Tables(0).Rows.Count)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(1).FindControl("ddl_ord_field"), DropDownList)
                Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(2).FindControl("ddl_orderby"), DropDownList)
                ddl1.SelectedValue = ds.Tables(0).Rows(i)("id").ToString()
                ddl2.SelectedValue = ds.Tables(0).Rows(i)("Order_by").ToString()



                ' AddNewRowToGrid()

            Next

        Else
            SetInitialRow_Grid()
        End If

    End Sub

    'Public Sub bind_board(ByVal ddl As DropDownList)
    '    SqlStr = "Y_Bind_Board_sp"
    '    objdl.DDLFill(SqlStr, "Name", "id", ddl)

    'End Sub

    Protected Sub txt_add_Click(sender As Object, e As EventArgs) Handles txt_add.Click

        AddNewRowToGrid()
        'ddl_field.DataSource = objdl.Field_Criteria(DDL_List.SelectedValue)
        'ddl_field.DataValueField = "id"
        'ddl_field.DataTextField = "Field_name"
        'ddl_field.DataBind()
        'ddl_field.Items.Insert(0, "---Select Field---")
    End Sub

    'Protected Sub ddl_field_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_field.SelectedIndexChanged

    '    ds = objdl.Field_Option(DDL_List.SelectedValue, ddl_field.SelectedValue)
    '    ddl_value.DataSource = ds.Tables(1)
    '    ddl_value.DataValueField = "id"
    '    ddl_value.DataTextField = "name"
    '    ddl_value.DataBind()
    'End Sub

    
    Public Sub fill_Field(ByVal ddl As DropDownList)
        'Dim rowIndex As Integer = 0
        'Dim box1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_field"), DropDownList)
        ddl.DataSource = objdl.Field_Criteria() '(DDL_List.SelectedValue)
        ddl.DataValueField = "id"
        ddl.DataTextField = "Field_name"
        ddl.DataBind()
        ddl.Items.Insert(0, "---Select Field---")

    End Sub
    'Private Sub SetInitialRow()
    '    Dim dt As New DataTable()
    '    Dim dr As DataRow = Nothing
    '    dt.Columns.Add(New DataColumn("RowNumber", GetType(String)))
    '    dt.Columns.Add(New DataColumn("Column1", GetType(String)))
    '    dt.Columns.Add(New DataColumn("Column2", GetType(String)))
    '    dt.Columns.Add(New DataColumn("Column3", GetType(String)))
    '    dr = dt.NewRow()
    '    dr("RowNumber") = 1
    '    dr("Column1") = String.Empty
    '    dr("Column2") = String.Empty
    '    dr("Column3") = String.Empty
    '    dt.Rows.Add(dr)
    '    'dr = dt.NewRow();

    '    'Store the DataTable in ViewState
    '    ViewState("CurrentTable") = dt

    '    Gridview1.DataSource = dt
    '    Gridview1.DataBind()
    'End Sub
    'Private Sub AddNewRowToGrid()
    '    Dim rowIndex As Integer = 0

    '    If ViewState("CurrentTable") IsNot Nothing Then
    '        Dim dtCurrentTable As DataTable = DirectCast(ViewState("CurrentTable"), DataTable)
    '        Dim drCurrentRow As DataRow = Nothing
    '        If dtCurrentTable.Rows.Count > 0 Then
    '            For i As Integer = 1 To dtCurrentTable.Rows.Count
    '                'extract the TextBox values
    '                Dim box1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_field"), DropDownList)
    '                Dim box2 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(2).FindControl("ddl_operator"), DropDownList)
    '                Dim box3 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(3).FindControl("ddl_value"), DropDownList)

    '                drCurrentRow = dtCurrentTable.NewRow()
    '                drCurrentRow("RowNumber") = i + 1

    '                dtCurrentTable.Rows(i - 1)("Column1") = box1.Text
    '                dtCurrentTable.Rows(i - 1)("Column2") = box2.Text
    '                dtCurrentTable.Rows(i - 1)("Column3") = box3.Text

    '                rowIndex += 1
    '            Next
    '            dtCurrentTable.Rows.Add(drCurrentRow)
    '            ViewState("CurrentTable") = dtCurrentTable

    '            Gridview1.DataSource = dtCurrentTable
    '            Gridview1.DataBind()
    '        End If
    '    Else
    '        Response.Write("ViewState is null")
    '    End If

    '    'Set Previous Data on Postbacks
    '    SetPreviousData()
    'End Sub
    ''Private Sub SetPreviousData()
    ''    Dim rowIndex As Integer = 0
    ''    If ViewState("CurrentTable") IsNot Nothing Then
    ''        Dim dt As DataTable = DirectCast(ViewState("CurrentTable"), DataTable)
    ''        If dt.Rows.Count > 0 Then
    ''            For i As Integer = 0 To dt.Rows.Count - 1
    ''                Dim box1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_field"), DropDownList)
    ''                Dim box2 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(2).FindControl("ddl_operator"), DropDownList)
    ''                Dim box3 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(3).FindControl("ddl_value"), DropDownList)

    ''                box1.SelectedValue = dt.Rows(i)("Column1").ToString()
    ''                box2.SelectedValue = dt.Rows(i)("Column2").ToString()
    ''                box3.SelectedValue = dt.Rows(i)("Column3").ToString()

    ''                rowIndex += 1
    ''            Next
    ''        End If
    ''    End If
    ''End Sub
    'Private Sub SetPreviousData()
    '    Dim rowIndex As Integer = 0
    '    If ViewState("CurrentTable") IsNot Nothing Then
    '        Dim dt As DataTable = DirectCast(ViewState("CurrentTable"), DataTable)
    '        If dt.Rows.Count > 0 Then
    '            For i As Integer = 0 To dt.Rows.Count - 1
    '                'Set the Previous Selected Items on Each DropDownList on Postbacks
    '                Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("DropDownList1"), DropDownList)
    '                Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(2).FindControl("DropDownList2"), DropDownList)
    '                Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(3).FindControl("DropDownList3"), DropDownList)

    '                'Fill the DropDownList with Data
    '                fill_Field(ddl1)
    '                ' FillDropDownList(ddl2)
    '                fill_option(ddl3)

    '                If i < dt.Rows.Count - 1 Then
    '                    ddl1.ClearSelection()
    '                    ddl1.Items.FindByText(dt.Rows(i)("Column1").ToString()).Selected = True

    '                    ddl2.ClearSelection()
    '                    ddl2.Items.FindByText(dt.Rows(i)("Column2").ToString()).Selected = True

    '                    ddl3.ClearSelection()
    '                    ddl3.Items.FindByText(dt.Rows(i)("Column3").ToString()).Selected = True
    '                End If

    '                rowIndex += 1
    '            Next
    '        End If
    '    End If
    'End Sub

   
    Protected Sub ddl_field_SelectedIndexChanged(sender As Object, e As EventArgs)
        'Dim row As String
        bind_grd_oprion(sender)
    End Sub
    Sub bind_grd_oprion(ByVal sender As Object)
        Dim ddl As DropDownList = DirectCast(sender, DropDownList)
        Dim row As GridViewRow = DirectCast(ddl.Parent.Parent, GridViewRow)
        Dim idx As Integer = row.RowIndex
        'row = ViewState("row_index")

        Dim box As DropDownList = DirectCast(Gridview1.Rows(idx).Cells(1).FindControl("ddl_field"), DropDownList)
        Dim box1 As DropDownList = DirectCast(Gridview1.Rows(idx).Cells(3).FindControl("ddl_value"), DropDownList)


        fill_option(box1, box.SelectedValue)
    End Sub
    Public Sub fill_option(ByVal ddl As DropDownList, ByVal value As String)
        'Dim rowIndex As Integer = 0
        ' Dim box As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_field"), DropDownList)
        ' Dim box1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_value"), DropDownList)
        ds = objdl.Field_Option(value) 'DDL_List.SelectedValue, value)
        ddl.DataSource = ds.Tables(0)
        ds.Tables(1).Rows(0)("Txt_value").ToString()
        ds.Tables(1).Rows(0)("txt_Disc").ToString()
        ddl.DataValueField = ds.Tables(1).Rows(0)("Txt_value").ToString()
        ddl.DataTextField = ds.Tables(1).Rows(0)("txt_Disc").ToString()
        ddl.DataBind()
    End Sub
    Private Sub SetInitialRow()
        Dim dt As New DataTable()
        Dim dr As DataRow = Nothing

        'Define the Columns
        dt.Columns.Add(New DataColumn("RowNumber", GetType(String)))
        dt.Columns.Add(New DataColumn("Column1", GetType(String)))
        dt.Columns.Add(New DataColumn("Column2", GetType(String)))
        dt.Columns.Add(New DataColumn("Column3", GetType(String)))

        'Add a Dummy Data on Initial Load
        dr = dt.NewRow()
        dr("RowNumber") = 1
        dt.Rows.Add(dr)

        'Store the DataTable in ViewState
        ViewState("CurrentTable") = dt
        'Bind the DataTable to the Grid
        Gridview1.DataSource = dt
        Gridview1.DataBind()

        'Extract and Fill the DropDownList with Data
        Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(0).Cells(1).FindControl("ddl_field"), DropDownList)
        Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(0).Cells(2).FindControl("ddl_operator"), DropDownList)
        Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(0).Cells(3).FindControl("ddl_value"), DropDownList)
        fill_Field(ddl1)
        Logical_operator(ddl2)


    End Sub
    Private Sub SetInitialRow_Grid()
        Dim dt As New DataTable()
        Dim dr As DataRow = Nothing

        'Define the Columns
        dt.Columns.Add(New DataColumn("RowNumber", GetType(String)))
        dt.Columns.Add(New DataColumn("Column1", GetType(String)))
        dt.Columns.Add(New DataColumn("Column2", GetType(String)))


        'Add a Dummy Data on Initial Load
        dr = dt.NewRow()
        dr("RowNumber") = 1
        dt.Rows.Add(dr)

        'Store the DataTable in ViewState
        ViewState("OrderByTable") = dt
        'Bind the DataTable to the Grid
        Grv_order.DataSource = dt
        Grv_order.DataBind()

        'Extract and Fill the DropDownList with Data
        Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(0).Cells(1).FindControl("ddl_ord_field"), DropDownList)
        Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(0).Cells(2).FindControl("ddl_orderby"), DropDownList)

        fill_Field(ddl1)
        Orderby(ddl2)


    End Sub
    Private Sub ConditionRow(ByVal row As Int16)
        Dim dt As New DataTable()
        Dim dr As DataRow = Nothing

        'Define the Columns
        dt.Columns.Add(New DataColumn("RowNumber", GetType(String)))
        dt.Columns.Add(New DataColumn("Column1", GetType(String)))
        dt.Columns.Add(New DataColumn("Column2", GetType(String)))
        dt.Columns.Add(New DataColumn("Column3", GetType(String)))
        For i As Integer = 0 To row - 1


            'Add a Dummy Data on Initial Load
            dr = dt.NewRow()
            dr("RowNumber") = i + 1
            dt.Rows.Add(dr)
        Next


        'Store the DataTable in ViewState
        ViewState("CurrentTable") = dt
        'Bind the DataTable to the Grid
        Gridview1.DataSource = dt
        Gridview1.DataBind()

        'Extract and Fill the DropDownList with Data
        For i As Integer = 0 To row - 1
            Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(1).FindControl("ddl_field"), DropDownList)
            Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(2).FindControl("ddl_operator"), DropDownList)
            Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(3).FindControl("ddl_value"), DropDownList)
            fill_Field(ddl1)
            Logical_operator(ddl2)
        Next


    End Sub
    Private Sub OrderBYRow(ByVal row As Int16)
        Dim dt As New DataTable()
        Dim dr As DataRow = Nothing

        'Define the Columns
        dt.Columns.Add(New DataColumn("RowNumber", GetType(String)))
        dt.Columns.Add(New DataColumn("Column1", GetType(String)))
        dt.Columns.Add(New DataColumn("Column2", GetType(String)))

        For i As Integer = 0 To row - 1


            'Add a Dummy Data on Initial Load
            dr = dt.NewRow()
            dr("RowNumber") = i + 1
            dt.Rows.Add(dr)
        Next


        'Store the DataTable in ViewState
        ViewState("OrderByTable") = dt
        'Bind the DataTable to the Grid
        Grv_order.DataSource = dt
        Grv_order.DataBind()

        'Extract and Fill the DropDownList with Data
        For i As Integer = 0 To row - 1
            Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(1).FindControl("ddl_ord_field"), DropDownList)
            Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(2).FindControl("ddl_orderby"), DropDownList)

            fill_Field(ddl1)
            Orderby(ddl2)
        Next


    End Sub
    Private Sub Logical_operator(ByVal ddl As DropDownList)
        ' Dim ddl As DropDownList = DirectCast(Gridview1.Rows(0).Cells(2).FindControl("ddl_operator"), DropDownList)
        'ddl.Items.Insert(0, ">")
        'ddl.Items.Insert(1, "<")
        'ddl.Items.Insert(2, ">=")
        'ddl.Items.Insert(3, "<=")
        'ddl.Items.Insert(4, "=")

        ddl.DataSource = objdl.Field_operator() '(DDL_List.SelectedValue)
        ddl.DataValueField = "id"
        ddl.DataTextField = "Operator"
        ddl.DataBind()
        '  ddl.Items.Insert(0, "---Select Operator---")

    End Sub
    Private Sub Orderby(ByVal ddl As DropDownList)


        ddl.DataSource = objdl.Field_OrderBY() '(DDL_List.SelectedValue)
        ddl.DataValueField = "id"
        ddl.DataTextField = "Order_by"
        ddl.DataBind()
        '  ddl.Items.Insert(0, "---Select Operator---")

    End Sub
    Private Sub AddNewRowToGrid()
       
        If ViewState("CurrentTable") IsNot Nothing Then
            Dim dtCurrentTable As DataTable = DirectCast(ViewState("CurrentTable"), DataTable)
            Dim drCurrentRow As DataRow = Nothing

            If dtCurrentTable.Rows.Count > 0 Then
                drCurrentRow = dtCurrentTable.NewRow()
                drCurrentRow("RowNumber") = dtCurrentTable.Rows.Count + 1
                'add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow)
                'Store the current data to ViewState
                ViewState("CurrentTable") = dtCurrentTable

                For i As Integer = 0 To dtCurrentTable.Rows.Count - 2
                    'extract the DropDownList Selected Items
                    Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(1).FindControl("ddl_field"), DropDownList)
                    Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(2).FindControl("ddl_operator"), DropDownList)
                    Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(3).FindControl("ddl_value"), DropDownList)

                    ' Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows(i)("Column1") = ddl1.SelectedItem.Text
                    ' ddl1.SelectedValue = ddl1.SelectedItem.Text
                    dtCurrentTable.Rows(i)("Column2") = ddl2.SelectedItem.Text
                    If ddl1.SelectedItem.Text <> "---Select Field---" Then
                        dtCurrentTable.Rows(i)("Column3") = ddl3.SelectedItem.Text
                    Else
                        objdl.VBShowMess("First apply Condition then add new Record.")
                        dtCurrentTable.Rows.RemoveAt(dtCurrentTable.Rows.Count - 1)
                        ViewState("CurrentTable") = dtCurrentTable
                        Exit Sub
                        'dtCurrentTable.Rows(i)("Column3") = ""
                    End If
                   

                Next

                'Rebind the Grid with the current data
                Gridview1.DataSource = dtCurrentTable
                Gridview1.DataBind()
                'fill_Field()
                'Logical_operator()
            End If
        Else
            Response.Write("ViewState is null")
        End If

        'Set Previous Data on Postbacks
        SetPreviousData()
    End Sub
    Private Sub AddNewRowToGrid_orderby()

        If ViewState("OrderByTable") IsNot Nothing Then
            Dim dtCurrentTable As DataTable = DirectCast(ViewState("OrderByTable"), DataTable)
            Dim drCurrentRow As DataRow = Nothing

            If dtCurrentTable.Rows.Count > 0 Then
                drCurrentRow = dtCurrentTable.NewRow()
                drCurrentRow("RowNumber") = dtCurrentTable.Rows.Count + 1
                'add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow)
                'Store the current data to ViewState
                ViewState("OrderByTable") = dtCurrentTable

                For i As Integer = 0 To dtCurrentTable.Rows.Count - 2
                    'extract the DropDownList Selected Items
                    Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(1).FindControl("ddl_ord_field"), DropDownList)
                    Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(2).FindControl("ddl_orderby"), DropDownList)

                    ' Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows(i)("Column1") = ddl1.SelectedItem.Text
                    ' ddl1.SelectedValue = ddl1.SelectedItem.Text
                    dtCurrentTable.Rows(i)("Column2") = ddl2.SelectedItem.Text
                    If ddl1.SelectedItem.Text = "---Select Field---" Then
                        objdl.VBShowMess("First Select Field then add new Record.")
                        dtCurrentTable.Rows.RemoveAt(dtCurrentTable.Rows.Count - 1)
                        ViewState("OrderByTable") = dtCurrentTable
                        Exit Sub
                        'dtCurrentTable.Rows(i)("Column3") = ""
                    End If
                    If ddl2.SelectedItem.Text.Trim() = "Select Order" Then
                        objdl.VBShowMess("First apply Order By then add new Record.")
                        dtCurrentTable.Rows.RemoveAt(dtCurrentTable.Rows.Count - 1)
                        ViewState("OrderByTable") = dtCurrentTable
                        Exit Sub
                        'dtCurrentTable.Rows(i)("Column3") = ""
                    End If

                Next

                'Rebind the Grid with the current data
                Grv_order.DataSource = dtCurrentTable
                Grv_order.DataBind()
                'fill_Field()
                'Logical_operator()
            End If
        Else
            Response.Write("ViewState is null")
        End If

        'Set Previous Data on Postbacks
        SetPreviousData_orderBy()
    End Sub
    Private Sub SetPreviousData()
        Dim rowIndex As Integer = 0
        If ViewState("CurrentTable") IsNot Nothing Then
            Dim dt As DataTable = DirectCast(ViewState("CurrentTable"), DataTable)
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    'Set the Previous Selected Items on Each DropDownList on Postbacks
                    Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(1).FindControl("ddl_field"), DropDownList)
                    Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(2).FindControl("ddl_operator"), DropDownList)
                    Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(rowIndex).Cells(3).FindControl("ddl_value"), DropDownList)

                    'Fill the DropDownList with Data
                    fill_Field(ddl1)
                    Logical_operator(ddl2)

                    If i < dt.Rows.Count - 1 Then
                        ddl1.ClearSelection()
                        ddl1.Items.FindByText(dt.Rows(i)("Column1").ToString()).Selected = True
                        ddl1.SelectedItem.Text = dt.Rows(i)("Column1").ToString()
                        ddl1.SelectedValue = ddl1.SelectedItem.Text
                        fill_option(ddl3, ddl1.SelectedValue)
                        ddl2.ClearSelection()
                        ddl2.Items.FindByText(dt.Rows(i)("Column2").ToString()).Selected = True
                        ddl3.ClearSelection()
                        ddl3.Items.FindByText(dt.Rows(i)("Column3").ToString()).Selected = True
                    End If

                    rowIndex += 1
                Next
            End If
        End If
    End Sub
    Private Sub SetPreviousData_orderBy()
        Dim rowIndex As Integer = 0
        If ViewState("OrderByTable") IsNot Nothing Then
            Dim dt As DataTable = DirectCast(ViewState("OrderByTable"), DataTable)
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    'Set the Previous Selected Items on Each DropDownList on Postbacks
                      Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(1).FindControl("ddl_ord_field"), DropDownList)
                    Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(2).FindControl("ddl_orderby"), DropDownList)

                    'Fill the DropDownList with Data
                    fill_Field(ddl1)
                    Orderby(ddl2)

                    If i < dt.Rows.Count - 1 Then
                        ddl1.ClearSelection()
                        ddl1.Items.FindByText(dt.Rows(i)("Column1").ToString()).Selected = True
                        ddl1.SelectedItem.Text = dt.Rows(i)("Column1").ToString()
                        ddl1.SelectedValue = ddl1.SelectedItem.Text

                        ddl2.ClearSelection()
                        ddl2.Items.FindByText(dt.Rows(i)("Column2").ToString()).Selected = True

                        
                    End If

                    rowIndex += 1
                Next
            End If
        End If
    End Sub

    Protected Sub btn_save_cond_Click(sender As Object, e As EventArgs) Handles btn_save_cond.Click
        Dim logi, cond As String
        Dim id As Int16
        logi = ""
        cond = ""
        For i As Integer = 0 To Gridview1.Rows.Count - 1
            Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(1).FindControl("ddl_field"), DropDownList)
            Dim ddl2 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(2).FindControl("ddl_operator"), DropDownList)
            Dim ddl3 As DropDownList = DirectCast(Gridview1.Rows(i).Cells(3).FindControl("ddl_value"), DropDownList)
            If ddl1.SelectedValue <> "---Select Field---" Then
                id = ddl1.SelectedValue
                logi = ddl2.SelectedValue
                cond = ddl3.SelectedValue
                rval = objdl.insert_logi_condi_value(DDL_List.SelectedValue, id, logi, cond)

            Else
                objdl.VBShowMess("Plz select Condition")
            End If
        Next
        objdl.VBShowMess("Condition Apply to your Report")
    End Sub
    Protected Sub chkboxSelectAll_CheckedChanged(sender As Object, e As EventArgs)
        Dim ChkBoxHeader As CheckBox = DirectCast(grv_data.HeaderRow.FindControl("chkboxSelectAll"), CheckBox)
        For Each row As GridViewRow In grv_data.Rows
            Dim ChkBoxRows As CheckBox = DirectCast(row.FindControl("chk_visible"), CheckBox)
            If ChkBoxHeader.Checked = True Then
                ChkBoxRows.Checked = True
            Else
                ChkBoxRows.Checked = False
            End If
        Next
    End Sub

    'Private Sub Gridview1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Gridview1.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow AndAlso e.Row.RowIndex <> Gridview1.EditIndex Then
    '        TryCast(e.Row.Cells(4).Controls(4), LinkButton).Attributes("onclick") = "return confirm('Do you want to delete this row?');"
    '    End If
    'End Sub

    Protected Sub Gridview1_RowDeleting(sender As Object, e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles Gridview1.RowDeleting
        ' Dim rowid As Integer = Convert.ToInt32(Gridview1.DataKeys(e.RowIndex).Values(0))
        'Dim dt As New DataTable
        'dt = ViewState("CurrentTable")
        Dim idx As Integer = e.RowIndex
        'dt.Rows.RemoveAt(idx)
        'ViewState("CurrentTable") = dt
        'Gridview1.DataSource = dt
        'Gridview1.DataBind()
        Dim ddl1 As DropDownList = DirectCast(Gridview1.Rows(idx).Cells(1).FindControl("ddl_field"), DropDownList)
        rval = objdl.Delete_logi_condi_value(DDL_List.SelectedValue, ddl1.SelectedValue)
        condition()
    End Sub

    Protected Sub txt_add_order_Click(sender As Object, e As EventArgs) Handles txt_add_order.Click
        AddNewRowToGrid_orderby()
    End Sub

    Protected Sub btn_save_order_Click(sender As Object, e As EventArgs) Handles btn_save_order.Click
        Dim order As String
        Dim id As Int16
        order = ""

        For i As Integer = 0 To Grv_order.Rows.Count - 1
            Dim ddl1 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(1).FindControl("ddl_ord_field"), DropDownList)
            Dim ddl2 As DropDownList = DirectCast(Grv_order.Rows(i).Cells(2).FindControl("ddl_orderby"), DropDownList)

            If ddl1.SelectedValue <> "---Select Field---" And ddl2.SelectedValue <> "1" Then
                id = ddl1.SelectedValue
                order = ddl2.SelectedValue

                rval = objdl.insert_Order_condi_value(DDL_List.SelectedValue, id, order)

            Else
                objdl.VBShowMess("Plz select Condition")
            End If
        Next
        objdl.VBShowMess("Condition Apply to your Report")
    End Sub
End Class