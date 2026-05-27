Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO

Public Class PFMS_Studentwise_data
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
        Session("DesignationID") = 2058
        ' Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        Session("Schyr") = 2017
        Session("UserID") = 2058
        Session("OfficeID") = 2058

        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")



        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 236S
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 236
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 236
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "236,231"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2019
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

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click

        bindgrd2()

    End Sub

    Protected Sub bindgrd2()

        Dim selectedValue As String = ddl_phase.SelectedValue
        Dim parts As String() = selectedValue.Split(" - ")
        Dim phaseId As String
        ' Check if parts contain at least one element and compare with a target phase_id
        If parts.Length > 0 Then


            phaseId = parts(0)
        End If


        cid = ddl_commi.SelectedValue

        ds1 = objdl.PFMS_Phasewise_Allstudents(cid, phaseId, txt_Search.Text)
        GVDocument.DataSource = ds1.Tables(0)
        GVDocument.DataBind()
        divDocVerification.Visible = True



    End Sub

    Public Sub Totalbeni(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("studentidpfms") = (arg(0))
        Session("pfmsphaseid") = Convert.ToInt32(arg(1))
        Session("pfmsrenid") = Convert.ToInt32(arg(1))

        bindbatchhistory()
        bindbillhistory()
        'Session("status") = "ALL"

        'Session("pagename") = "generate_batch"

        ' Response.Redirect("~/PFMS_Total_benificary_batch_generated_Detail.aspx")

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
        ds1.Clear()
        ds1 = objdl.PFMS_STudentwise_batchdata(Session("studentidpfms"))
        GridView1.DataSource = ds1.Tables(0)
        GridView1.DataBind()



    End Sub



    Protected Sub bindbillhistory()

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
        divbillhistory.Visible = True
        GridView2.Visible = True
        ds1.Clear()
        ds1 = objdl.PFMS_STudentwise_Billdata(Session("studentidpfms"))
        GridView2.DataSource = ds1.Tables(0)
        GridView2.DataBind()



    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        ds1 = objdl.select_phaseby_ctdt(ddl_commi.SelectedValue)


        ds1.Tables(0).Columns.Add("CombinedFieldValue", GetType(String), "phase_id + ' - ' + renid")


        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "CombinedFieldValue"
        ddl_phase.DataBind()
    End Sub

    Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        bindgrd2()
        div_batchhistory.Visible = False
        divbillhistory.Visible = False
    End Sub

    Protected Sub GVDocument_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GVDocument.RowDataBound
        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Dim benistatus As BoundField = CType(e.Row.FindControl("lbl_generatexmldate"), BoundField)
        '    Dim buttongen As Button = CType(e.Row.FindControl("btn_geneatexml"), Button)
        '    Dim uploadxmldt As Label = CType(e.Row.FindControl("lbl_uploadxmldate"), Label)
        '    Dim uploadbutton As Button = CType(e.Row.FindControl("btn_uploadxml"), Button)
        '    Dim downloadxmldt As Label = CType(e.Row.FindControl("lbl_downloaddatedate"), Label)
        '    Dim downloadbutton As Button = CType(e.Row.FindControl("btn_Downloadxml"), Button)
        '    Dim FileUpload1 As FileUpload = CType(e.Row.FindControl("FileUpload1"), FileUpload)
        'End If


        If e.Row.RowType = DataControlRowType.DataRow Then
            ' Access the data for the current row
            Dim rowView As DataRowView = DirectCast(e.Row.DataItem, DataRowView)

            ' Access the values for the BoundFields
            Dim studentName As String = rowView("Student").ToString()
            Dim phaseId As String = rowView("Phase_id").ToString()
            Dim renewalId As String = rowView("renewal_id").ToString()
            Dim renewalType As String = rowView("renewal_type").ToString()
            Dim message As String = rowView("Message").ToString()
            Dim paymentMessage As String = rowView("paymnetmessage").ToString()

            ' Customize the display or perform any other logic based on the values
            ' For example, you can modify the display text in a BoundField
            'e.Row.Cells(2).Text = "Custom Text: " & studentName

            If (message = "Rejected") Then
                e.Row.Cells(7).Text = "-"
            End If

            If (message = "Pending- Batch not Created") Then
                e.Row.Cells(7).Text = "-"
            End If

            ' You can also access other controls in the row if needed
            ' For example, if there's a Label control in the row:
            ' Dim lblStudent As Label = DirectCast(e.Row.FindControl("LabelStudent"), Label)
            ' lblStudent.Text = "Custom Text: " & studentName
        End If

    End Sub
End Class