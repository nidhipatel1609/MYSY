Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Public Class PFMS_Generate_bill
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c, retval As New Integer
    Dim SqlStr As String
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017
        'Session("UserID") = 2058
        'Session("OfficeID") = 2058

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")



        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 236S
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 236
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2019
        Try
            'If Session("Rolestr") = Nothing Then
            '    Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            '    Response.End()

            'End If
            'Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            'Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            'Dim host As String = HttpContext.Current.Request.Url.Host
            ''  path = path.Replace("", "")
            'Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
            'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            'Else
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
            'If Session("Designation") = Nothing Or Session("Designation") = "" Then
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If
    End Sub

    Public Sub bind_reportyear(ByVal ddl As DropDownList)

        Try

            SqlStr = "A_Get_Schyr_report"

            objdl.GetYear(SqlStr, "year1", "id", ddl)

        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub bind_commi(ByVal ddl As DropDownList)
        Try

            Dim sqlstr As String
            sqlstr = "A_get_comm_data"
            objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560


            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

            ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'ddl.Enabled = False


            cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


            'ds1 = objdl.get_phase_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))





            'ddl_phase.DataSource = ds1.Tables(0)

            'ddl_phase.DataTextField = "phase_name"
            'ddl_phase.DataValueField = "phase_id"
            'ddl_phase.DataBind()
            divDocVerification.Visible = False
            div_btn.Visible = False
            Panel_keybord.Visible = True
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim maxSelectedCheckboxes As Integer = 5
        Dim NoOfRows As Integer = GVDocument.Rows.Count
        Dim chk_rec As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chk_rec.Checked = True Then


            Dim selectedCount As Integer = 0
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                If chk_rec2.Checked Then
                    selectedCount += 1
                End If

                ' If the maximum limit is reached, uncheck any additional checkboxes
                If selectedCount >= maxSelectedCheckboxes Then
                    Exit For
                End If
            Next


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = True

                ' Break the loop if the maximum limit is reached
                If i >= maxSelectedCheckboxes - 1 Then
                    Exit For
                End If
            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = False

            Next

        End If



    End Sub


    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click
        bindbatchhistory()
        bindgrd2()

    End Sub
    Protected Sub bindgrd2()

        'If ddl_phase.Items.Count > 0 Then
        '    le.InnerText = ddl_phase.SelectedItem.Text
        'Else
        '    le.InnerText = "--Phase not selected--"

        'End If


        Dim selectedValue As String = ddl_phase.SelectedValue
        Dim parts As String() = selectedValue.Split(" - ")
        Dim phaseId As String
        Dim renwid As Integer
        ' Check if parts contain at least one element and compare with a target phase_id
        If parts.Length > 0 Then


            phaseId = parts(0)
            renwid = parts(2)
        End If


        cid = ddl_commi.SelectedValue

        ds1 = objdl.PFMS_select_data_for_Bill_creation(cid, phaseId)
        GVDocument.DataSource = ds1.Tables(0)
        GVDocument.DataBind()
        divDocVerification.Visible = True
        div_btn.Visible = True
        'If GVDocument.Rows.Count < 1 Then
        '    objdl.VBShowMess("All student applications marked as phase..")
        '    divDocVerification.Visible = False
        '    div_btn.Visible = False
        'Else
        '    divDocVerification.Visible = True
        '    div_btn.Visible = True
        'End If
     
    End Sub

    Public Sub Totalbeni(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("billid") = Convert.ToInt32(arg(0))
        Session("phaseidbill") = Convert.ToInt32(arg(1))
        Session("Status") = "ALL"
        Response.Redirect("~/PFMS_Total_benificary_bill_generated_Detail.aspx")
       
    End Sub

    Protected Sub bindbatchhistory()

        Dim selectedValue As String = ddl_phase.SelectedValue
        Dim parts As String() = selectedValue.Split(" - ")
        Dim phaseId As String
        Dim renwid As Integer
        ' Check if parts contain at least one element and compare with a target phase_id
        If parts.Length > 0 Then


            phaseId = parts(0)
            renwid = parts(2)
        End If

        Panel2.Visible = True
        div_batchhistory.Visible = True
        GridView1.Visible = True

        ds1 = objdl.PFMS_Bill_histrory(ddl_commi.SelectedValue, phaseId)
        GridView1.DataSource = ds1.Tables(0)
        GridView1.DataBind()



    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click



        Dim selectedValue As String = ddl_phase.SelectedValue
        Dim parts As String() = selectedValue.Split(" - ")
        Dim phaseId As String
        Dim renwid As Integer
        ' Check if parts contain at least one element and compare with a target phase_id
        If parts.Length > 0 Then


            phaseId = parts(0)
            renwid = parts(2)
        End If


        Dim NoOfRows1 As Integer = GVDocument.Rows.Count

        Dim stucount As Integer = 0
        Dim totalamount As Integer = 0
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

        Dim flag As Integer = 0
        Dim NoOfRows As Integer = GVDocument.Rows.Count
        For i = 0 To NoOfRows - 1
            Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

            If chk_rec.Checked = True Then
                stucount += 1
                flag = flag + 1


                'Dim stuamount As String = GVDocument.Rows(i).Cells(GVDocument.Columns("total_amount").RowIndex).Text


                ''stuamount += totalAmountLabel.Text

                Dim stuamount As Label = TryCast(GVDocument.Rows(i).FindControl("lbltotal_amount"), Label)

                If stuamount IsNot Nothing Then
                    totalamount += stuamount.Text
                End If



                Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                dt.Rows.Add(studentid)
            End If

        Next
        Dim totalcount As Integer = stucount
        Dim totalcountedamount As Integer = totalamount
        If flag = 0 Then

            objdl.VBShowMess("Please select student to send for Batch Creation.")

        ElseIf stucount > 5 Then
            ' Display a message if more than 5 students are selected
            objdl.VBShowMess("You can only select up to 5 students.")

        Else
            retval = objdl.PFMS_Create_Bill(dt, phaseId, totalcount, Session("DesignationID"), Session("OfficeID"), Session("UserID"), ddl_commi.SelectedValue, totalamount, renwid, rbl_paymentmode.selectedValue)

            'If retval <> -1 Then
            '    objdl.VBShowMess("Some student has aadhaar verification still remaining.Please complete and then add them to phase")
            '    Exit Sub
            'Else
            objdl.VBShowMess("Batch successfully Created for Selected Students.")
        End If

        ' bindsso()

        bindgrd2()
        bindbatchhistory()

        'End If
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        ds1 = objdl.select_phaseby_ctdt(ddl_commi.SelectedValue)

        ds1.Tables(0).Columns.Add("CombinedFieldValue", GetType(String), "phase_id + ' - ' + renid")





        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "CombinedFieldValue"
        ddl_phase.DataBind()
    End Sub

End Class