Imports System.Data.SqlClient
Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.IO


Public Class frm_change_year
   Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet

    Dim cms_sec As New CMS_Security
    Dim officeid, comm, comm2 As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String
    Dim ds As New DataSet

    Dim objent As New Registration
    Dim coun, attempt As Integer

    Dim msg As String
    'Dim DDL_sch As Object


    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Private Sub Rpt_stu_status(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017
        'Session("OfficeID") = 20445
        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 231
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2018

        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            '  path = path.Replace("", "")
            Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
            If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            Else
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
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
        Try
            If IsPostBack = False Then
                'bind()
                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())
                pnl_barcode.Visible = True


                Session("attempt") = 0
                officeid = Convert.ToInt64(Session("OfficeID"))
                ' officeid = 69560


                'ds2 = objdl.Get_commCode_by_SSOId(officeid)
                'Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


            End If
            ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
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

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try
            Dim SqlStr As String
            SqlStr = "A_Bind_diploma_Board_sp"
            objdl.DDLFill(SqlStr, "Name", "id", ddl)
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
    '=================== diploma  15-3-2016 ===========================




    Public Sub bind_board(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Bind_Board_sp"
            objdl.DDLFill(sqlstr, "Name", "id", ddl)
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
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Get_N_Controlyear"
            objdl.GetYear(sqlstr, "year1", "id", ddl)
            ddl.SelectedValue = Year(Now())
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

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try
            If rbl_hrd.SelectedValue = 1 Then

                If txt_seatno.Text = "" Then
                    message = "Enter the SeatNo First"
                    objdl.VBShowMess(message)
                    txt_seatno.Focus()
                    Exit Sub
                End If

                Dim dsstuid As DataSet
                dsstuid = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

                If dsstuid.Tables(0).Rows.Count <> 0 Then
                    strid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
                Else
                    objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                    Exit Sub
                End If

                'strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
                Session("strid") = strid
                Session("stu") = strid
                getstudata(strid)
                'bind2()

            Else
                '---Added 18/Jun/2014  - Standard added---'

                '---Added 18/Jun/2014  - Standard added---'



                If txt_stid.Text = "" Then
                    message = "Kindly use the barcode reader device to get Student details"
                    objdl.VBShowMess(message)
                    Exit Sub
                Else
                    strid = txt_stid.Text
                    Session("stu") = strid
                    getstudata(strid)
                    ' bind2()


                End If



            End If

            ' ddl_res.Items.Clear()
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




    Protected Sub EditCustomer(ByVal sender As Object, ByVal e As GridViewEditEventArgs)

    End Sub
    Protected Sub UpdateCustomer(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

    End Sub
    Protected Sub CancelEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)

    End Sub



    Public Sub getstudata(ByVal stid As String)
        Try
            Dim retdiff As Integer = 0
            Session("StudentId") = stid
            '  retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

            If rbl_app.SelectedValue = "1" Then

                If ddl_ren.SelectedValue <> "0" Then
                    retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
                Else
                    objdl.VBShowMess("Please select student Renewal Number")
                    ddl_ren.Focus()
                    Exit Sub
                End If
            Else

                retdiff = 0
            End If




            ds = objdl.check_stu_stat(Session("StudentId"), retdiff, rbl_app.SelectedValue)

            If ds.Tables(0).Rows.Count = 0 Then
                objdl.VBShowMess("You have not registered. Please do the registration")
                dv_studata.Visible = False
                Exit Sub
                'Response.Redirect("Frm_home.aspx")

            End If

            If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
                objdl.VBShowMess("You have not registered. Please do the registration")
                ' Response.Redirect("Frm_home.aspx")
                dv_studata.Visible = False
                Exit Sub
                'objdl.VBShowMess("You have not registered. Please do the registration")
                'Response.Redirect("Frm_home_renew.aspx")

            End If
            dv_studata.Visible = True

            ds = objdl.get_all_data(Session("StudentId"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            lbl_su.Text = (ds.Tables(0).Rows(0)("StudentId").ToString())
            lbl_stu_name.Text = (ds.Tables(0).Rows(0)("student").ToString())
            lbl_pas_yr.Text = (ds.Tables(0).Rows(0)("passing_year").ToString())
            lbl_adm.Text = (ds.Tables(0).Rows(0)("sch_year").ToString())

            tbl_info.Visible = True
            GVFresh.DataSource = ds.Tables(0)
            GVFresh.DataBind()


            For i = 0 To GVFresh.Rows.Count - 1
                If i = 0 Then

                    GVFresh.Rows(i).Cells(7).RowSpan = GVFresh.Rows.Count
                Else

                    GVFresh.Rows(i).Cells(7).Visible = False
                End If

            Next

            Pnl_login.Enabled = False
            'divStudentDetails.Visible = False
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


    'Private Sub GVFresh_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
    '    If e.Row.RowType = DataControlRowType.DataRow Then

    '        If e.Row.RowIndex Mod 4 = 0 Then
    '            e.Row.Cells(0).Attributes.Add("rowspan", "4")
    '        Else
    '            e.Row.Cells(0).Visible = False
    '        End If
    '    End If
    'End Sub



    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False
            bind_board(ddl_board)
            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================
        ElseIf rbl_std.SelectedValue = "H" Then
            td_s1.Visible = True
            td_s2.Visible = True
            rbl_stream.SelectedValue = 1

            '===================04 oct 2015===================

            bind_board(ddl_board)

            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================

        ElseIf rbl_std.SelectedValue = "D" Then

            td_s1.Visible = False
            td_s2.Visible = False

            ' rbl_stream.SelectedValue = 1
            Dim item As New ListItem("(DtoD)", 3)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 3
            '===================04 oct 2015===================

            bind_dboard(ddl_board)

            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            '=================== diploma  15-3-2016 ===========================
        End If
    End Sub

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False

            txt_seatno.Text = ""
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True

            txt_stid.Text = ""
            txt_stid.Focus()
        End If
    End Sub



    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        dv_studata.Visible = False
        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
    End Sub




    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("ren_year_id") = ddl_ren.SelectedValue
    End Sub



    Public Sub select_student(ByVal sender As Object, ByVal e As EventArgs)

        Try

            Dim rowSelect As GridViewRow = CType(((CType(sender, LinkButton)).NamingContainer), GridViewRow)

            Dim rowindex As Integer = rowSelect.RowIndex

            Dim renid, passid, schid As Integer

            Dim stuid, stu As String

            Dim arg As String()
            ReDim arg(0)


            'For i As Integer = 0 To 3
            '    If arg(i) = "" Then
            '        arg(i) = "-1"
            '    End If
            'Next

            'renid = Convert.ToInt32(arg(0))
            'stuid = (arg(0).ToString)
            'stu = (arg(1).ToString)
            schid = Convert.ToInt32(arg(0))
            'passid = Convert.ToInt32(arg(3))

            stable.Visible = True
            'lbl_stuid.Text = stuid
            'lbl_stuidn.Text = stuid
            'lbl_stunm.Text = stu
            'lbl_stunmn.Text = stu
            'lbl_ren.Text = renid
            lbl_passyr.Text = lbl_adm.Text
            'lbl_schyr.Text = schid
            'DDL_schyea.Text = schid

            ds = objdl.get_adm_year(Convert.ToInt32(lbl_pas_yr.Text))
            DDL_sch.DataSource = ds.Tables(0)
            DDL_sch.DataTextField = "year1"
            DDL_sch.DataValueField = "id"
            DDL_sch.DataBind()
            DDL_sch.Items.Insert(0, New ListItem("--Select--", 0))
            DDL_sch.SelectedValue = passid
            'Unidetails.Visible = False
            'divStudentDetails.Visible = True
            'divinsert.Visible = False

            'dss = objdl.selectstudent(comid, uid, pid, iid, cid, Convert.ToInt32(Session("Schyr")))
            'lbl_uni.Text = dss.Tables(0).Rows(0)("University_Name").ToString()
            'lbl_pro.Text = dss.Tables(0).Rows(0)("Programe_Name").ToString()
            'lbl_ins.Text = dss.Tables(0).Rows(0)("Instute_Name").ToString()
            'lbl_cou.Text = dss.Tables(0).Rows(0)("Course_Name").ToString()
            'GVstu.DataSource = dss
            'GVstu.DataBind()
            'If Session("roin2") Is Nothing Then
            'Else
            '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
            '    'Session("e") = "1"
            '    ' GVstu.Rows(Convert.ToInt32(Session("roin2"))).BackColor = Color.Yellow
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

    Protected Sub upload2_Click(sender As Object, e As EventArgs) Handles upload2.Click
        Try
            Dim retVal As DataSet
            Dim ll As Label
            Dim IPAddress, flag As String
            flag = "N"
            For i = 0 To GVFresh.Rows.Count - 1
                ll = (GVFresh.Rows(i).FindControl("lblsch_year"))
                If DDL_sch.SelectedValue = ll.Text Then
                    flag = "Y"
                End If
            Next
            If flag = "Y" Then
                msg = "New scholarship Year value should not match any renewal value "
                objdl.VBShowMess(msg)

                Exit Sub
            End If
            If TXT_otp.Text = Session("TestOTP").ToString Then
            Else
                msg = "Your OTP for attempt:" + Session("attempt").ToString() + " does not match. Please check the sms for correct OTP."
                objdl.VBShowMess(msg)

                Exit Sub
            End If

            IPAddress = Request.UserHostAddress.ToString()
            retVal = objdl.update_change_year(Session("StudentId"), lbl_passyr.Text, DDL_sch.SelectedValue, Session("UserID"), IPAddress, "update", Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

            msg = retVal.Tables(0).Rows(0)("stat").ToString() '+ retVal.Tables(0).Rows(0)("err").ToString()
            objdl.VBShowMess(msg)
            stable.Visible = False
            getstudata(Session("StudentId"))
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

    'Protected Sub DDL_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDL_schyear.SelectedIndexChanged
    '    ds = objdl.get_adm_year(DDL_schyear.Text)
    '    DDL_sch.DataSource = ds.Tables(0)
    '    DDL_sch.DataTextField = "year1"
    '    DDL_sch.DataValueField = "id"
    '    DDL_sch.DataBind()
    '    DDL_sch.Items.Insert(0, New ListItem("--Select--", 0))
    'End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim retVal As DataSet
            Dim ll As Label
            Dim IPAddress, flag As String
            flag = "N"
            For i = 0 To GVFresh.Rows.Count - 1
                ll = (GVFresh.Rows(i).FindControl("lblsch_year"))
                If DDL_sch.SelectedValue = ll.Text Then
                    flag = "Y"
                End If
            Next
            If flag = "Y" Then
                msg = "New scholarship Year value should not match any renewal value "
                objdl.VBShowMess(msg)

                Exit Sub
            End If

            IPAddress = Request.UserHostAddress.ToString()
            retVal = objdl.update_change_year(Session("StudentId"), lbl_passyr.Text, DDL_sch.SelectedValue, Session("UserID"), IPAddress, "show", Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            gdpop.DataSource = retVal.Tables(0)
            gdpop.DataBind()
            pnl_prev.Visible = True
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

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Session("TestOTP") = cms_sec.GenerateOTP()
            attempt = Convert.ToInt32(Session("attempt"))
            attempt = 1 + attempt
            Session("attempt") = attempt
            Label1.Text = "Do you really want to update? please confirm OTP sent on your mobile Number.Attempt=" + Session("attempt").ToString()
            Dim msgString As New StringBuilder
            msgString.Append("Your OTP for updating scholarship year for studentid : " + Session("StudentId").ToString() + " is :" + Session("TestOTP").ToString() + ".Please insert in module.(attempt no:" + Session("attempt").ToString() + ")")
            'important===============================================================================
            Dim IPAddress As String
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            IPAddress = Request.UserHostAddress.ToString()

            cms_sec.sendersms_id(Session("usr_mob_no").ToString, msgString.ToString(), "1407161727699695063", IPAddress, path)

            'important===============================================================================

            'local===================================================================================
            'objdl.VBShowMess(msgString.ToString())
            'local===================================================================================

            mp1.Show()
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

    Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        pnl_prev.Visible = False
    End Sub
End Class