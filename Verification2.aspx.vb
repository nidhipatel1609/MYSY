Imports System.Net.NetworkInformation
Imports System.IOCourse_Name
Imports System.IO

Public Class Verification2
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds8 As DataSet
    Dim officeid, rval As Integer
    Dim strid, SqlStr, tcase As String
    Dim IPAddress As String
    Dim msg, message As String
    Dim cms_sec As New CMS_Security
    Dim objupds As New UploadDocumentDB
    Dim objupdl As New UploadDocument
    Private verify As AadharVerifySJED
    Dim flag As Int16 = 1
    Dim extensionsave As String = ""
    Dim ctdt As Integer
    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 21448
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2018
        'Session("OfficeID") = 21448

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
            If Session("UserID") = Nothing Then
                Response.Write("<script>alert('Session timeout'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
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
        If IsPostBack = False Then
            getct_dt()
            getdata()
            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            IPAddress = Request.UserHostAddress.ToString()
        End If

        IPAddress = Request.UserHostAddress.ToString()
    End Sub

    Public Sub getct_dt()
        Try


            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560



            ds2 = objdl.Get_commCode_by_SSOId(officeid)

            If ds2.Tables(0).Rows.Count > 0 Then

                ctdt = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
                dss = objdl.A_get_course_bycommi(ctdt)

                Dim dss2 As DataSet

                dss2 = objdl.A_get_commi(ctdt)




                If dss2.Tables(0).Rows.Count > 0 Then
                    ddl_ctdt.DataSource = dss2.Tables(0)
                    ddl_ctdt.DataTextField = "CT_Name"
                    ddl_ctdt.DataValueField = "CT_DT"

                    ddl_ctdt.DataBind()


                End If


                If dss.Tables(0).Rows.Count > 0 Then

                    ddl_course.DataSource = dss.Tables(0)
                    ddl_course.DataTextField = "Instute_Name"
                    ddl_course.DataValueField = "Institute_Code"

                    ddl_course.DataBind()
                    ddl_course.Items.Insert(0, New ListItem("--Select All---", 0))
                    bindgrid()
                End If


            Else

                msg = "Please contact MYSY Cordinator to map your university"
                objdl.VBShowMess(msg)


            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("OfficeID")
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



    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Public Sub getdata()
        'Try
        Dim DsUser, DsUser2, DsUser3 As New DataSet
        Dim dtuser As New DataTable
        Dim DRow As DataRow = dtuser.NewRow()


        Dim objAdminService As New SSO_WebService.SSOService
        Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
        Dim rolid As String

        If (ddl_ctdt.SelectedValue = 1) Then
            Session("rolidvalue") = 359

        End If
        If (ddl_ctdt.SelectedValue = 2) Then
            Session("rolidvalue") = 361
        End If
        If (ddl_ctdt.SelectedValue = 7) Then
            Session("rolidvalue") = 360
        End If
        DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("A.UserID,B.OfficeID,A.User_Name,B.DesiID,concat(A.UserID ,',',B.OfficeID ,',', B.DesiID) as ssoids," & _
            "concat(A.First_Name ,' ', A.Middle_Name ,' ', A.Last_name ,'','  (',E.name_e,') ' ,'','  (',F.name_e,') ') as uname"), encrDecrpOBJ.Encrypt("User_Master A inner join User_Map B on A.UserID=B.UserID and B.Status=1 " & _
            "inner join User_AppRole C on A.UserID=C.UserID inner join App_Roles D on C.RoleID=D.RID inner join office E on B.OfficeID= E.OfficeID inner join designation F on B.DesiID=F.DesiID"), encrDecrpOBJ.Encrypt("D.APPID=127 and C.RoleID=" & Session("rolidvalue")), Session("LiveTokan").ToString())
        'DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name,DesiID,concat(UserID ,',',OfficeID ,',', DesiID) as ssoids,concat(First_Name ,' ', Middle_Name ,' ', Last_name) as uname"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("UserID=" + Session("UserID").ToString() + "And APPID=127 and Status=1"), Session("LiveTokan").ToString())
        'DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name,DesiID,concat(UserID ,',',OfficeID ,',', DesiID) as ssoids,concat(First_Name ,' ', Middle_Name ,' ', Last_name) as uname"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("OfficeID=" + Session("OfficeID").ToString() + "And APPID=127 and Status=1"), Session("LiveTokan").ToString())


        encrDecrpOBJ = Nothing



        If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then

        Else


            'For i As Integer = 0 To DsUser.Tables(0).Rows.Count - 1
            '    Label7.Text = DsUser.Tables(0).Rows.Count

            '    Dim uid As String
            '    uid = DsUser.Tables(0).Rows(i)("UserID").ToString()

            '    DsUser3 = objAdminService.getUserAppRole(uid, 127, Session("LiveTokan").ToString())

            '    If DsUser3.Tables(0).Rows.Count > 1 Then
            '        Label8.Text = DsUser3.Tables(0).Rows.Count()


            '        For i1 As Integer = 0 To DsUser3.Tables(0).Rows.Count - 1
            '            Dim role As String
            '            role = DsUser3.Tables(0).Rows(i1)("roleid").ToString()

            '            ddl_role.DataBind()

            '            ddl_role.Items.Insert(0, New ListItem(role, role))


            '            If (role = Session("rolidvalue")) Then



            '                Dim useractive As String
            '                Dim usersso As String
            '                useractive = DsUser.Tables(0).Rows(i)("uname").ToString()
            '                usersso = DsUser.Tables(0).Rows(i)("ssoids").ToString()
            '                ddl_activeuser.DataBind()

            '                ddl_activeuser.Items.Insert(0, New ListItem(useractive, usersso))
            '            End If
            '        Next



            '    End If

            'Next


            If DsUser.Tables(0).Rows.Count > 1 Then

                ddl_activeuser.DataSource = DsUser.Tables(0)
                'ddl_activeuser.DataTextField = "UserID"
                'ddl_activeuser.DataValueField = "UserID"
                'ddl_activeuser.DataValueField = "ssoids"
                ddl_activeuser.DataTextField = "uname"
                ddl_activeuser.DataValueField = "ssoids"

                ddl_activeuser.DataBind()
                ddl_activeuser.Items.Insert(0, New ListItem("--Select--", 0))
            Else
                'setsession(0)
            End If

        End If
        'End If
        'Catch ex As Exception
        '    Throw ex
        'End Try
    End Sub
    Public Sub bindgrid()
        Try
            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560



            ds2 = objdl.A_studata_for_verification_distribution(ddl_course.SelectedValue, Convert.ToInt32(Session("Schyr")), ddl_apptype.SelectedValue, txt_search.Text, ddl_ctdt.SelectedValue)

            If ds2.Tables(0).Rows.Count > 0 Then



                GVstu.DataSource = ds2.Tables(0)
                GVstu.DataBind()

                'If Session("roinr") Is Nothing Then
                'Else
                '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
                '    'Session("e") = "1"
                '    GVuni.Rows(Convert.ToInt32(Session("roinr"))).BackColor = Color.Yellow
                '    Session("roin2r") = Nothing
                'End If

                divStudentDetails.Visible = True
            Else
                Dim dt As New DataTable
                GVstu.DataSource = dt
                GVstu.DataBind()

            End If



        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("OfficeID")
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

    Protected Sub ddl_course_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_course.SelectedIndexChanged

        ddl_apptype.SelectedValue = "All"
        ddl_activeuser.SelectedValue = "0"
        DropDownList1.SelectedValue = "select"

        bindgrid()
        divStudentDetails.Visible = True
        div_allassigned.Visible = False
        div_assignpending.Visible = False
        div_actiontaken.Visible = False

        'If (DropDownList1.SelectedValue = "select") Then
        '    divStudentDetails.Visible = True
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = False
        '    bindgrid()
        'End If

        'If (DropDownList1.SelectedValue = "all") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = True
        '    div_assignpending.Visible = False
        '    bindallassigned()
        'End If
        'If (DropDownList1.SelectedValue = "P") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = True
        '    bindassign_pending()
        'End If



    End Sub

    Protected Sub btn_assign_Click(sender As Object, e As EventArgs) Handles btn_assign.Click

        'Try







        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception


        '    'ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Coagent service is offline');</script>")

        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")


        '    Dim UserID = Session("DesignationID")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()


        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")
        'Finally

        '    If conn.State = ConnectionState.Open Then
        '        conn.Close()
        '    End If
        '    'GC.Collect()

        'End Try



    End Sub

    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
        'Try

        Dim NoOfRows As Integer = GVstu.Rows.Count
        Dim chk_rec As CheckBox = CType(GVstu.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chk_rec.Checked = True Then


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVstu.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = True

            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVstu.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = False

            Next

        End If

        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception


        '    'ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Coagent service is offline');</script>")

        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")


        '    Dim UserID = Session("DesignationID")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()


        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")
        'Finally

        '    If conn.State = ConnectionState.Open Then
        '        conn.Close()
        '    End If
        'GC.Collect()

        'End Try

    End Sub


    Protected Sub chkHeader1_SelectedIndexChanged(sender As Object, e As EventArgs)
        'Try

        Dim NoOfRows As Integer = gv_assignpending.Rows.Count
        Dim chk_rec As CheckBox = CType(gv_assignpending.HeaderRow.FindControl("chkHeader1"), CheckBox)

        If chk_rec.Checked = True Then


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(gv_assignpending.Rows(i).FindControl("CheckBox2"), CheckBox)
                chk_rec2.Checked = True

            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(gv_assignpending.Rows(i).FindControl("CheckBox2"), CheckBox)
                chk_rec2.Checked = False

            Next

        End If

        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception


        '    'ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Coagent service is offline');</script>")

        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")


        '    Dim UserID = Session("DesignationID")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()


        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")
        'Finally

        '    If conn.State = ConnectionState.Open Then
        '        conn.Close()
        '    End If
        'GC.Collect()

        'End Try

    End Sub

    Protected Sub GVstu_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GVstu.PageIndexChanging
        GVstu.PageIndex = e.NewPageIndex
        Me.bindgrid()
    End Sub
    Protected Sub gv_assignpending_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gv_assignpending.PageIndexChanging
        gv_assignpending.PageIndex = e.NewPageIndex
        Me.bindassign_pending()
    End Sub
    Protected Sub GridView1_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        Me.bindassign_Actiontaken()
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged

        If (ddl_activeuser.SelectedValue = 0) Then

            bindgrid()
            divStudentDetails.Visible = True

            div_allassigned.Visible = False
            div_assignpending.Visible = False
            div_actiontaken.Visible = False
        End If



        If (DropDownList1.SelectedValue = "select") Then
            ddl_activeuser.SelectedValue = 0
            bindgrid()
            divStudentDetails.Visible = True

            div_allassigned.Visible = False
            div_assignpending.Visible = False
            div_actiontaken.Visible = False
        End If




        If (DropDownList1.SelectedValue = "all") Then
            bindallassigned()

            div_allassigned.Visible = True
            gv_allassigned.Visible = True

            divStudentDetails.Visible = False
            div_assignpending.Visible = False
            div_actiontaken.Visible = False


        End If
        If (DropDownList1.SelectedValue = "P") Then

            bindassign_pending()

            div_assignpending.Visible = True
            gv_assignpending.Visible = True

            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            div_actiontaken.Visible = False

        End If


        If (DropDownList1.SelectedValue = "Ac") Then

            bindassign_Actiontaken()

            div_assignpending.Visible = False
            gv_assignpending.Visible = False

            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            div_actiontaken.Visible = True

        End If


        'If (DropDownList1.SelectedValue = "Ac") Then

        '    bindgrid()
        '    div_assignpending.Visible = False
        '    gv_assignpending.Visible = False
        '    bindgrid()
        '    divStudentDetails.Visible = True
        '    div_allassigned.Visible = False
        'End If


    End Sub
    Public Sub bindallassigned()
        Try
            div_allassigned.Visible = True
            gv_allassigned.Visible = True
            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560
            Dim strArr() As String


            strArr = ddl_activeuser.SelectedValue.Split(",")



            ds2 = objdl.A_studata_for_verification_distribution_assignall(ddl_course.SelectedValue, Convert.ToInt32(Session("Schyr")), strArr(0), ddl_apptype.SelectedValue, txt_search.Text, ddl_ctdt.SelectedValue)

            If ds2.Tables(0).Rows.Count > 0 Then



                gv_allassigned.DataSource = ds2.Tables(0)
                gv_allassigned.DataBind()

                'If Session("roinr") Is Nothing Then
                'Else
                '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
                '    'Session("e") = "1"
                '    GVuni.Rows(Convert.ToInt32(Session("roinr"))).BackColor = Color.Yellow
                '    Session("roin2r") = Nothing
                'End If

                div_allassigned.Visible = True
            Else
                Dim dt As New DataTable
                gv_allassigned.DataSource = dt
                gv_allassigned.DataBind()

            End If



        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("OfficeID")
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




    Public Sub bindassign_pending()

        Try
            div_assignpending.Visible = True
            gv_assignpending.Visible = True
            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560

            Dim strArr() As String


            strArr = ddl_activeuser.SelectedValue.Split(",")

            ds2 = objdl.A_studata_for_verification_distribution_assignpending(ddl_course.SelectedValue, Convert.ToInt32(Session("Schyr")), strArr(0), ddl_apptype.SelectedValue, txt_search.Text, ddl_ctdt.SelectedValue)

            If ds2.Tables(0).Rows.Count > 0 Then



                gv_assignpending.DataSource = ds2.Tables(0)
                gv_assignpending.DataBind()

                'If Session("roinr") Is Nothing Then
                'Else
                '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
                '    'Session("e") = "1"
                '    GVuni.Rows(Convert.ToInt32(Session("roinr"))).BackColor = Color.Yellow
                '    Session("roin2r") = Nothing
                'End If

                div_assignpending.Visible = True
            Else
                Dim dt As New DataTable
                gv_assignpending.DataSource = dt
                gv_assignpending.DataBind()

            End If



        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("OfficeID")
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


    Public Sub bindassign_Actiontaken()

        Try
            div_assignpending.Visible = True
            gv_assignpending.Visible = True
            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560

            Dim strArr() As String


            strArr = ddl_activeuser.SelectedValue.Split(",")

            ds2 = objdl.A_studata_for_verification_distribution_actiontaken(ddl_course.SelectedValue, Convert.ToInt32(Session("Schyr")), strArr(0), ddl_apptype.SelectedValue, txt_search.Text, ddl_ctdt.SelectedValue)

            If ds2.Tables(0).Rows.Count > 0 Then



                GridView1.DataSource = ds2.Tables(0)
                GridView1.DataBind()

                'If Session("roinr") Is Nothing Then
                'Else
                '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
                '    'Session("e") = "1"
                '    GVuni.Rows(Convert.ToInt32(Session("roinr"))).BackColor = Color.Yellow
                '    Session("roin2r") = Nothing
                'End If

                div_actiontaken.Visible = True
            Else
                Dim dt As New DataTable
                GridView1.DataSource = dt
                GridView1.DataBind()

            End If



        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("OfficeID")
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








    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Protected Sub ddl_ctdt_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ctdt.SelectedIndexChanged


        dss = objdl.A_get_course_bycommi(ctdt)

        If dss.Tables(0).Rows.Count > 0 Then

            ddl_course.DataSource = dss.Tables(0)
            ddl_course.DataTextField = "Instute_Name"
            ddl_course.DataValueField = "Institute_Code"
            ddl_course.DataBind()
            bindgrid()

            'If Session("roinr") Is Nothing Then
            'Else
            '    'GVuni.Rows(Session("e")).BackColor = Color.Yellow
            '    'Session("e") = "1"
            '    GVuni.Rows(Convert.ToInt32(Session("roinr"))).BackColor = Color.Yellow
            '    Session("roin2r") = Nothing
            'End If



        End If
    End Sub

    Protected Sub OnConfirm(sender As Object, e As EventArgs) Handles btn_assign.Click, btn_assign.Click
        Dim type As String
        If (ddl_activeuser.SelectedValue = 0) Then

            objdl.VBShowMess("Please Select Assign to value")

        Else

            'If (ddl_apptype.SelectedValue = "0") Then
            '    objdl.VBShowMess("Please Select Application Type")
            'Else


            Dim confirmValue As String = Request.Form("confirm_value")
            If confirmValue = "Yes" Then


                Dim NoOfRows1 As Integer = GVstu.Rows.Count


                Dim dt As New DataTable()
                dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

                Dim flag As Integer = 0
                Dim NoOfRows As Integer = GVstu.Rows.Count
                For i = 0 To NoOfRows - 1
                    Dim chk_rec As CheckBox = CType(GVstu.Rows(i).FindControl("CheckBox1"), CheckBox)
                    'Dim amountpay = GVstu.Rows(i).Cells(7).Text()

                    Dim attempmo = GVstu.Rows(i).Cells(1).Text()
                    If (attempmo = "0") Then
                        type = "F"

                    Else
                        type = "R"
                    End If
                    If chk_rec.Checked = True Then
                        flag = flag + 1
                        Dim studentid As String = GVstu.DataKeys(GVstu.Rows(i).RowIndex).Value.ToString

                        Dim strArr() As String
                        Dim count As Integer

                        strArr = ddl_activeuser.SelectedValue.Split(",")


                        ' Dim values() As String
                        'values() = ddl_activeuser.SelectedValue.Split('|');
                        'ds2 = objdl.Update_stu_Contiphase_detail(studentid, TextBox3.Text, ddl_uni_approvedmonth.SelectedValue, ddl_stubillyear.SelectedValue, ddl_regyear.SelectedValue, amountpay, ddl_uni_approveyear.SelectedValue, ddl_phasemonth.SelectedValue, ddl_phaseyear.SelectedValue)
                        ds2 = objdl.A_Update_studata_distribution(Convert.ToInt32(Session("Schyr")), studentid, strArr(1), strArr(2), strArr(0), Session("OfficeID"), Session("DesignationID"), Session("UserID"), type)

                    End If

                Next

                If flag = 0 Then

                    objdl.VBShowMess("Please select student to distribute")

                Else

                    objdl.VBShowMess("Selected student details has been Distributed Sucessfully.")
                    ' bindsso()
                    bindgrid()


                End If
            End If
            'End If
        End If
    End Sub

    Protected Sub OnConfirm1(sender As Object, e As EventArgs) Handles Button1.Click







        Dim confirmValue As String = Request.Form("confirm_value")
        If confirmValue = "Yes" Then





            Dim NoOfRows1 As Integer = gv_assignpending.Rows.Count

            Dim type As String
            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})

            Dim flag As Integer = 0
            Dim NoOfRows As Integer = gv_assignpending.Rows.Count
            For i = 0 To NoOfRows - 1
                Dim chk_rec As CheckBox = CType(gv_assignpending.Rows(i).FindControl("CheckBox2"), CheckBox)
                'Dim amountpay = gv_assignpending.Rows(i).Cells(7).Text()
                Dim attempmo = gv_assignpending.Rows(i).Cells(1).Text()
                If (attempmo = "0") Then
                    type = "F"

                Else
                    type = "R"
                End If
                If chk_rec.Checked = True Then
                    flag = flag + 1
                    Dim studentid As String = gv_assignpending.DataKeys(gv_assignpending.Rows(i).RowIndex).Value.ToString

                    Dim strArr() As String
                    Dim count As Integer

                    strArr = ddl_activeuser.SelectedValue.Split(",")


                    ' Dim values() As String
                    'values() = ddl_activeuser.SelectedValue.Split('|');
                    'ds2 = objdl.Update_stu_Contiphase_detail(studentid, TextBox3.Text, ddl_uni_approvedmonth.SelectedValue, ddl_stubillyear.SelectedValue, ddl_regyear.SelectedValue, amountpay, ddl_uni_approveyear.SelectedValue, ddl_phasemonth.SelectedValue, ddl_phaseyear.SelectedValue)
                    ds2 = objdl.A_Update_studata_deallocation(Convert.ToInt32(Session("Schyr")), studentid, Session("OfficeID"), Session("DesignationID"), Session("UserID"), type)

                End If

            Next

            If flag = 0 Then

                objdl.VBShowMess("Please select student to Deallocate")

            Else

                objdl.VBShowMess("Selected student details has been Deallocated Sucessfully.")
                ' bindsso()
                bindassign_pending()


            End If
        End If


    End Sub




    Protected Sub GVstu_DataBound(sender As Object, e As EventArgs) Handles GVstu.DataBound
        lbl_totalstu.Text = "Total Students: " & CType(GVstu.DataSource, DataTable).Rows.Count
    End Sub


    Protected Sub gv_allassigned_DataBound(sender As Object, e As EventArgs) Handles gv_allassigned.DataBound
        lbl_allassigned.Text = "Total All assigend: " & CType(gv_allassigned.DataSource, DataTable).Rows.Count
    End Sub

    Protected Sub gv_assignpending_DataBound(sender As Object, e As EventArgs) Handles gv_assignpending.DataBound
        lbl_assignpending.Text = "Total Assigned pending: " & CType(gv_assignpending.DataSource, DataTable).Rows.Count
    End Sub

    Protected Sub GridView1_DataBound(sender As Object, e As EventArgs) Handles GridView1.DataBound
        Label4.Text = "Total Action Taken: " & CType(GridView1.DataSource, DataTable).Rows.Count
    End Sub

    Protected Sub ddl_activeuser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_activeuser.SelectedIndexChanged



        If (ddl_activeuser.SelectedValue <> "0") Then



        End If


        'If (DropDownList1.SelectedValue = "select") Then
        '    divStudentDetails.Visible = True
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = False

        '    bindgrid()
        'End If

        If (DropDownList1.SelectedValue = "all") Then
            divStudentDetails.Visible = False
            div_allassigned.Visible = True
            div_assignpending.Visible = False
            bindallassigned()

        End If
        If (DropDownList1.SelectedValue = "P") Then
            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            div_assignpending.Visible = True
            bindassign_pending()

        End If

        'If (DropDownList1.SelectedValue = "all") Then
        '    bindallassigned()
        'End If
        'If (DropDownList1.SelectedValue = "P") Then
        '    bindassign_pending()

        'End If
    End Sub

    Protected Sub ddl_apptype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_apptype.SelectedIndexChanged

        'bindgrid()



        If (ddl_activeuser.SelectedValue = 0) Then

            bindgrid()
            divStudentDetails.Visible = True

            div_allassigned.Visible = False
            div_assignpending.Visible = False
            div_actiontaken.Visible = False
        End If





        If (DropDownList1.SelectedValue = "all") Then

            bindallassigned()

            div_allassigned.Visible = True
            gv_allassigned.Visible = True

            divStudentDetails.Visible = False
            div_assignpending.Visible = False
            div_actiontaken.Visible = False


        End If


        If (DropDownList1.SelectedValue = "P") Then

            bindassign_pending()

            div_assignpending.Visible = True
            gv_assignpending.Visible = True

            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            div_actiontaken.Visible = False

        End If


        If (DropDownList1.SelectedValue = "Ac") Then

            bindassign_Actiontaken()

            div_assignpending.Visible = False
            gv_assignpending.Visible = False

            divStudentDetails.Visible = False
            div_allassigned.Visible = False
            div_actiontaken.Visible = True

        End If


        'If (DropDownList1.SelectedValue = "select") Then
        '    divStudentDetails.Visible = True
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = False

        '    bindgrid()
        'End If

        'If (DropDownList1.SelectedValue = "all") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = True
        '    div_assignpending.Visible = False
        '    bindallassigned()

        'End If
        'If (DropDownList1.SelectedValue = "P") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = True
        '    bindassign_pending()

        'End If
    End Sub

    Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click


        bindgrid()

        'If (DropDownList1.SelectedValue = "select") Then
        '    divStudentDetails.Visible = True
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = False

        '    bindgrid()
        'End If

        'If (DropDownList1.SelectedValue = "all") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = True
        '    div_assignpending.Visible = False
        '    bindallassigned()

        'End If
        'If (DropDownList1.SelectedValue = "P") Then
        '    divStudentDetails.Visible = False
        '    div_allassigned.Visible = False
        '    div_assignpending.Visible = True
        '    bindassign_pending()

        'End If
    End Sub

    'Protected Sub btn_allocate_Click(sender As Object, e As EventArgs) Handles btn_allocate.Click
    '    tr_activeuser.Visible = True
    '    tr_view.Visible = False
    '    ddl_activeuser.Visible = True
    '    divStudentDetails.Visible = True
    '    Label3.Text = "Assign To:"
    '    Label3.Visible = True
    '    Label4.Text = "Assign To:"
    '    ' DropDownList1.SelectedValue = "select"



    'End Sub

    'Protected Sub btn_Viewstatus_Click(sender As Object, e As EventArgs) Handles btn_Viewstatus.Click
    '    tr_activeuser.Visible = True
    '    tr_view.Visible = True
    '    divStudentDetails.Visible = False
    '    ddl_activeuser.Visible = True
    '    Label3.Text = "allocate  To User:"
    '    Label3.Visible = True
    '    Label4.Text = "allocate  To User:"
    'End Sub

    Protected Sub GVstu_SelectedIndexChanged()

    End Sub

    Protected Sub GVstu_SelectedIndexChanged1()

    End Sub
End Class