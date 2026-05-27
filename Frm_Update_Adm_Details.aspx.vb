Imports System.Net.NetworkInformation
Imports System.IO
Public Class Frm_Update_Adm_Details
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Admission
    Dim retVal As Long
    Dim ds, ds2 As New DataSet
    Dim SqlStr As String
    Dim Msg As String
    Dim flag As Int16 = 0
    Dim insert_flag As Int16 = 0
    Dim instfeeflag As Integer = 0
    Dim coun As Integer
    Dim loss As String = "N"

    Private Sub Frm_Update_Adm_Details_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        
      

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
            'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            'Else
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()


            'End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("Designation")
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                ds = objdl.Bind_Stu_register_Data(Session("StudentId"))
                If ds.Tables(0).Rows.Count > 0 Then
                    bind_commi(DropDownList1)
                    university()
                    bind_district(ddl_dist)
                    fetch_admissiondata(Session("StudentId"))

                Else
                    'Msg = "Student details is not found!!!"
                    'objdl.VBShowMess(Msg)
                    'Response.Redirect("Frm_Modify_Record.aspx")
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('student registration is not completed by student.');window.location='Frm_Modify_Record.aspx';", True)
                End If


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

    Public Sub bind_commi(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_commi_for activescheme_modify_record"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)


        'officeid = 69560



        'ddl.Enabled = False


        'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


    End Sub
    Public Sub bind_Course(ByVal ddl As Int16, ByVal DropDownList1 As Int16)
        Try
            SqlStr = "Y_Bind_Course_sp"
            objdl.DDLFillCourse(SqlStr, "Course_Name", "CourseID", ddl_course, ddl, DropDownList1)

            '   ddl_course.Items.Insert(0, New ListItem("Other", "0"))
            ddl_course.Items.Insert(0, New ListItem("--Select Branch--", -1))
            Txt_oth_course.Visible = False
            Txt_oth_course.Text = ""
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
    Public Sub bind_district(ByVal ddl As DropDownList)
        Try
            SqlStr = "Y_Bind_district_sp"
            objdl.DDLFill(SqlStr, "District_name", "dcode", ddl)
            ddl.Items.Insert(0, New ListItem("--Select District--", 0))
            coun = ddl.Items.Count
            ddl.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
            ddl.SelectedValue = 0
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
    Public Sub institute()
        Try
            SqlStr = "V_bind_instute"
            objdl.DDLFill(SqlStr, "Instute_Name", "Institute_Code", ddl_institute)
            ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
            '   ddl_institute.Items.Insert(ddl_institute.Items.Count, New ListItem("Other", "0"))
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
    Public Sub university()
        Try
            SqlStr = "Y_Bind_university_sp"
            objdl.DDLFill(SqlStr, "University_Name", "University_Code", ddl_uni)
            ddl_uni.Items.Insert(0, New ListItem("--Select University--", "-1"))
            ' ddl_uni.Items.Insert(ddl_uni.Items.Count, New ListItem("Other", "0"))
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

    Public Sub Taluka(ByVal ddlD As Int16)
        Try
            ddl_taluka.Items.Clear()
            If ddlD <> 0 And ddlD <> -1 Then
                SqlStr = "Y_Bind_Taluka_sp"
                objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddl_taluka, ddlD)
            End If
            ddl_taluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
            ddl_taluka.SelectedValue = 0
            coun = ddl_taluka.Items.Count
            ddl_taluka.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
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

    Protected Sub ddl_programe_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_programe.SelectedIndexChanged
        Try
            If ddl_programe.SelectedValue = 0 Then
                txt_othprograme.Visible = True
                Txt_oth_course.Visible = True
                Txt_oth_course.Text = ""
            Else
                txt_othprograme.Visible = False
                txt_othprograme.Text = ""

            End If
            Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
            bind_Course(ddl_programe.SelectedValue, DropDownList1.SelectedValue)

            'If ddl_programe.SelectedValue = 201 Or ddl_programe.SelectedValue = 301 Or ddl_programe.SelectedValue = 202 Then
            '    r_tfw.Visible = True
            'Else
            '    r_tfw.Visible = False

            'End If


            If ddl_programe.SelectedValue = 201 Or ddl_programe.SelectedValue = 423 Or ddl_programe.SelectedValue = 301 Or ddl_programe.SelectedValue = 501 Then
                Session("pro") = "E"

            ElseIf ddl_programe.SelectedValue = 301 Then
                Session("pro") = "F"
            ElseIf ddl_programe.SelectedValue = 202 Then
                Session("pro") = "D"
            ElseIf ddl_programe.SelectedValue = 105 Or ddl_programe.SelectedValue = 103 Then
                Session("pro") = "M"
            Else
                Session("pro") = "O"
            End If

            'If Session("Std") = "H" Then
            '    If Session("pro") = "M" Then
            '        lbl_bookgrant.Text = "10000/-"
            '    ElseIf Session("pro") = "E" Then
            '        lbl_bookgrant.Text = "5000/-"


            '    Else
            '        lbl_bookgrant.Text = "--"
            '    End If
            'ElseIf Session("Std") = "S" Then
            '    If Session("pro") = "D" Then
            '        lbl_bookgrant.Text = "3000/-"
            '    Else
            '        lbl_bookgrant.Text = "--"
            '    End If
            '    '=================== diploma  15-3-2016 ===========================
            'ElseIf Session("Std") = "D" Then
            '    If Session("pro") = "M" Then
            '        lbl_bookgrant.Text = "10000/-"
            '    ElseIf Session("pro") = "E" Then
            '        lbl_bookgrant.Text = "5000/-"


            '    Else
            '        lbl_bookgrant.Text = "--"
            '    End If
            '    '=================== diploma  15-3-2016 ===========================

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

    Protected Sub ddl_uni_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_uni.SelectedIndexChanged
        Try
            If ddl_uni.SelectedValue = 0 Then
                txt_othuni.Visible = True
                txt_othuni.Text = ""
                txt_othprograme.Text = ""
                txt_othprograme.Visible = False
            Else
                txt_othuni.Visible = False
                txt_othuni.Text = ""
                txt_othprograme.Text = ""
                txt_othprograme.Visible = False
                txt_othuni.Text = ""

            End If


            If Session("Std") = "S" Then
                Programe(ddl_uni.SelectedValue, 10)

                '=================== diploma  15-3-2016 ===========================
            ElseIf Session("Std") = "H" Or Session("Std") = "D" Then
                Programe(ddl_uni.SelectedValue, 12)

            End If




            Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
            bind_Course(ddl_programe.SelectedValue, DropDownList1.SelectedValue)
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
    Public Sub Programe(ByVal ddlD As Int16, ByVal sdt As Integer)
        Try
            SqlStr = "Y_Bind_Programe_sp"
            objdl.DDLFillP(SqlStr, "Programe_Name", "Programe_Code", ddl_programe, ddlD, sdt)
            ddl_programe.Items.Insert(0, New ListItem("--Select Programme--", "-1"))
            'ddl_programe.Items.Insert(ddl_programe.Items.Count, New ListItem("Other", "0"))
            ddl_programe.SelectedValue = -1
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
    'Public Sub Programe(ByVal ddlD As Int16)

    '    SqlStr = "Y_Bind_Programe_sp"
    '    objdl.DDLFillP(SqlStr, "Programe_Name", "Programe_Code", ddl_programe, ddlD, 10)
    '    ddl_programe.Items.Insert(0, New ListItem("--Select Programme--", "-1"))
    '    ddl_programe.Items.Insert(ddl_programe.Items.Count, New ListItem("Other", "0"))
    '    ddl_programe.SelectedValue = -1
    'End Sub
    Public Sub Istitute(ByVal ddlD As Int16, ByVal ddlUni As Int16)
        Try
            SqlStr = "Y_Bind_Instiute_sp"
            objdl.DDLFillI(SqlStr, "Instute_Name", "Institute_Code", ddl_institute, ddlD, ddlUni)
            ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
            'If ddl_institute.Items.Count > 1 Then
            '    ddl_institute.Items.Insert(ddl_institute.Items.Count, New ListItem("Other", "0"))
            'Else
            '    ddl_institute.Items.Insert(1, New ListItem("Other", "0"))
            'End If

            ddl_institute.SelectedValue = -1
            txt_oth_inst.Visible = False
            txt_oth_inst.Text = ""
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

    Protected Sub ddl_dist_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_dist.SelectedIndexChanged
        Taluka(ddl_dist.SelectedValue)
    End Sub

    Protected Sub btn_save_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_save.Click
        Try
            validation()
            If flag = 1 Then
                Exit Sub
            Else

                ' insert()
                ' If insert_flag = 1 Then

                objadd.StudentId = Session("StudentId")
                objadd.Oth_university = txt_othuni.Text
                objadd.University_name = ddl_uni.SelectedValue
                objadd.Oth_Programe = txt_othprograme.Text
                objadd.programe_name = ddl_programe.SelectedValue
                objadd.Oth_Institute = txt_oth_inst.Text
                objadd.Institute_Name = ddl_institute.SelectedValue
                objadd.Institute_type = rdl_Type_inst.SelectedValue
                objadd.Instute_Add = txt_inst_add.Text
                objadd.State = rbl_state.SelectedValue
                objadd.District = ddl_dist.Text
                objadd.Taluka = ddl_taluka.Text
                If txt_pincode.Text = "" Then
                    objadd.Pincode = 0
                Else

                    objadd.Pincode = txt_pincode.Text
                End If
                objadd.Pincode = txt_pincode.Text
                objadd.Name_of_course = ddl_course.SelectedValue
                objadd.Duration_Course = ddl_duration.SelectedValue
                objadd.Yr_tut_fees = txt_tut_fees.Text
                objadd.Other_fees = txt_oth_fees.Text
                If hdn_tot.Value = "" Then
                    objadd.Tot_Fees = 0
                Else
                    objadd.Tot_Fees = hdn_tot.Value
                End If

                objadd.Oth_Course = Txt_oth_course.Text
                objadd.oth_state = txt_oth_state.Text
                objadd.oth_district = txt_oth_dis.Text
                objadd.oth_taluka = txt_oth_tal.Text

                Dim IPAddress As String = Request.UserHostAddress
                retVal = objdl.Update_Admission_history(objadd, IPAddress, Session("UserID"), Session("UserName"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

                If retVal > 0 Then
                    Msg = "Your Admission application has been successfully Updated.."
                    objdl.VBShowMess(Msg)
                    fetch_admissiondata(Session("StudentId"))
                Else
                    Msg = "Your Admission application has NOT been successfully Updated.."
                    objdl.VBShowMess(Msg)
                End If
                '    Else
                '    Msg = "You have not Updated any record..."
                '    objdl.VBShowMess(Msg)
                'End If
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
    Public Sub insert()
        Try
            ds = objdl.admission_data(Session("StudentId"))

            If ds.Tables(0).Rows(0)("Oth_university").ToString() <> txt_othuni.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("University_Code").ToString() <> ddl_uni.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Programe_Code").ToString() <> ddl_programe.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Oth_Programe").ToString() <> txt_othprograme.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Institute_Code").ToString() <> ddl_institute.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Oth_Institute").ToString() <> txt_oth_inst.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Type_Instute").ToString() <> rdl_Type_inst.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Instute_Add").ToString() <> txt_inst_add.Text Then
                insert_flag = 1
                Exit Sub
            End If

            If ds.Tables(0).Rows(0)("Inst_State").ToString() <> rbl_state.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Inst_District").ToString() <> ddl_dist.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Inst_Taluka").ToString() <> ddl_taluka.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Inst_Pincode").ToString() <> txt_pincode.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Course_Code").ToString() <> ddl_course.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Oth_Course").ToString() <> Txt_oth_course.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Duration_Course").ToString() <> ddl_duration.SelectedValue Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString() <> txt_tut_fees.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("Yr_Oth_Fees").ToString() <> txt_oth_fees.Text Then
                insert_flag = 1
                Exit Sub
            End If

            If ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString() <> hdn_tot.Value Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("oth_state").ToString() <> txt_oth_state.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("oth_district").ToString() <> txt_oth_dis.Text Then
                insert_flag = 1
                Exit Sub
            End If
            If ds.Tables(0).Rows(0)("oth_taluka").ToString() <> txt_oth_tal.Text Then
                insert_flag = 1
                Exit Sub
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
    Public Sub validation()
        Try
            If rbl_state.SelectedValue = "" Then
                objdl.VBShowMess("Select State ..")
                flag = 1
                Exit Sub
            End If
            If ddl_uni.SelectedValue = -1 Then
                objdl.VBShowMess("Select university and National level institute ..")
                flag = 1
                Exit Sub
            ElseIf ddl_uni.SelectedValue = 0 Then
                If txt_othuni.Text = "" Then
                    objdl.VBShowMess("please enter university name..")
                    flag = 1
                    Exit Sub
                End If

            End If
            If ddl_programe.SelectedValue = -1 Then
                objdl.VBShowMess("Select Programme ..")
                flag = 1
                Exit Sub
            ElseIf ddl_programe.SelectedValue = 0 Then
                If txt_othprograme.Text = "" Then
                    objdl.VBShowMess("please enter Programme name..")
                    flag = 1
                    Exit Sub
                End If

            End If
            If ddl_institute.SelectedValue = -1 Then
                objdl.VBShowMess("Select Institute ..")
                flag = 1
                Exit Sub
            ElseIf ddl_institute.SelectedValue = 0 Then
                If txt_oth_inst.Text = "" Then
                    objdl.VBShowMess("please enter Institute name..")
                    flag = 1
                    Exit Sub
                End If

            End If
            If ddl_course.SelectedValue = "" Or ddl_course.SelectedValue = -1 Then
                objdl.VBShowMess("Select Branch ..")
                flag = 1
                Exit Sub
            ElseIf ddl_course.SelectedValue = 0 Then
                If Txt_oth_course.Text = "" Then
                    objdl.VBShowMess("please enter Branch name..")
                    flag = 1
                    Exit Sub
                End If

            End If
            If rdl_Type_inst.SelectedValue = "" Then
                objdl.VBShowMess("Select Type of Institute ..")
                flag = 1
                Exit Sub
            End If
            If txt_inst_add.Text = "" Then
                objdl.VBShowMess("Please Enter Institute Address ..")
                flag = 1
                Exit Sub
            End If
            If rbl_state.SelectedValue = 1 Then
                If ddl_dist.SelectedValue = "--Select District--" Or ddl_dist.SelectedValue = 0 Then
                    objdl.VBShowMess("Please Select District ..")
                    flag = 1
                    Exit Sub
                End If

            Else
                If txt_oth_dis.Text = "" Then
                    objdl.VBShowMess("Please Enter District..")
                    flag = 1
                    Exit Sub
                End If
            End If
            If rbl_state.SelectedValue = 1 Then
                If ddl_taluka.SelectedValue = "--Select Taluka--" Or ddl_taluka.SelectedValue = 0 Then
                    objdl.VBShowMess("Please Select Taluka ..")
                    flag = 1
                    Exit Sub
                End If

            Else
                If txt_oth_tal.Text = "" Then
                    objdl.VBShowMess("Please Enter Taluka..")
                    flag = 1
                    Exit Sub
                End If
            End If
            If txt_pincode.Text = "" Then
                objdl.VBShowMess("Please Enter pincode ..")
                flag = 1
                Exit Sub
                txt_pincode.Text = 0
            End If
            If ddl_duration.SelectedValue = 0 Then
                objdl.VBShowMess("Please select Duration of Programme ..")
                flag = 1
                Exit Sub
            End If
            If txt_tut_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Tution fee ..")
                flag = 1
                Exit Sub
            End If
            If txt_oth_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Other fee ..")
                flag = 1
                Exit Sub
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

    Protected Sub ddl_institute_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_institute.SelectedIndexChanged
        Try
            If ddl_institute.SelectedValue = 0 Then
                txt_oth_inst.Visible = True
            Else
                txt_oth_inst.Visible = False
                txt_oth_inst.Text = ""
            End If

            If ddl_institute.SelectedValue <> 0 Then
                ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)
                If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() = Nothing Then
                    instfeeflag = 0
                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ""
                Else
                    instfeeflag = 1
                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()
                End If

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


    Protected Sub ddl_course_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_course.SelectedIndexChanged
        If ddl_course.SelectedValue = 0 Then
            Txt_oth_course.Visible = True
        Else
            Txt_oth_course.Visible = False

        End If
    End Sub
    Public Sub fetch_admissiondata(ByVal stid As String)
        Try
            Dim ds As New DataSet
            ds = objdl.admission_data(stid)
            If ds.Tables(0).Rows.Count > 0 Then

                '  Session("reqdoc") = ds.Tables(0).Rows(0)("Req_Document").ToString()
                ddl_uni.SelectedValue = ds.Tables(0).Rows(0)("University_Code").ToString()
                If ds.Tables(0).Rows(0)("University_Code") = 0 Then
                    txt_othuni.Visible = True
                    txt_othuni.Text = ds.Tables(0).Rows(0)("Oth_University").ToString
                End If


                If ds.Tables(0).Rows(0)("std").ToString = "12" Then
                    Programe(ddl_uni.SelectedValue, 12)
                    Session("Std") = "H"
                ElseIf ds.Tables(0).Rows(0)("std").ToString = "13" Then
                    Programe(ddl_uni.SelectedValue, 12)
                    Session("Std") = "D"
                ElseIf ds.Tables(0).Rows(0)("std").ToString = "10" Then


                    '=================== diploma  15-3-2016 ===========================

                    Programe(ddl_uni.SelectedValue, 10)
                    Session("Std") = "S"
                End If

                ddl_programe.SelectedValue = ds.Tables(0).Rows(0)("Programe_Code").ToString()


                If ddl_programe.SelectedValue = 201 Or ddl_programe.SelectedValue = 423 Or ddl_programe.SelectedValue = 301 Or ddl_programe.SelectedValue = 501 Then
                    Session("pro") = "E"

                ElseIf ddl_programe.SelectedValue = 301 Then
                    Session("pro") = "F"
                ElseIf ddl_programe.SelectedValue = 202 Then
                    Session("pro") = "D"
                ElseIf ddl_programe.SelectedValue = 105 Or ddl_programe.SelectedValue = 103 Then
                    Session("pro") = "M"
                Else
                    Session("pro") = "O"
                End If




                If ds.Tables(0).Rows(0)("Programe_Code") = 0 Then
                    txt_othprograme.Visible = True
                    txt_othprograme.Text = ds.Tables(0).Rows(0)("Oth_Programe").ToString
                End If

                bind_Course(ddl_programe.SelectedValue, DropDownList1.SelectedValue)
                Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
                ddl_institute.SelectedValue = ds.Tables(0).Rows(0)("Institute_Code").ToString()

                ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)
                If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() = Nothing Then
                    instfeeflag = 0
                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ""
                Else
                    instfeeflag = 1
                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()
                End If



                If ds.Tables(0).Rows(0)("Institute_Code") = 0 Then
                    txt_oth_inst.Visible = True
                    txt_oth_inst.Text = ds.Tables(0).Rows(0)("Oth_Institute").ToString
                End If



                rdl_Type_inst.SelectedValue = ds.Tables(0).Rows(0)("Type_Instute").ToString
                txt_inst_add.Text = ds.Tables(0).Rows(0)("Instute_Add").ToString()
                rbl_state.SelectedValue = ds.Tables(0).Rows(0)("Inst_State").ToString()
                If rbl_state.SelectedValue = 0 Then
                    pnl_oth_dis_tal.Visible = True
                    txt_oth_state.Visible = True
                    pnl_dis_tal.Visible = False
                    txt_oth_state.Text = ds.Tables(0).Rows(0)("oth_state").ToString()
                    txt_oth_dis.Text = ds.Tables(0).Rows(0)("oth_district").ToString()
                    txt_oth_tal.Text = ds.Tables(0).Rows(0)("oth_taluka").ToString()
                Else
                    pnl_oth_dis_tal.Visible = False
                    'ddl_dist.SelectedValue = ds.Tables(0).Rows(0)("Inst_District").ToString()
                    'Taluka(ddl_dist.SelectedValue)
                    'ddl_taluka.SelectedValue = ds.Tables(0).Rows(0)("Inst_Taluka").ToString()
                End If

                If ds.Tables(0).Rows(0)("Inst_District").ToString() <> Nothing Then
                    ddl_dist.SelectedValue = ds.Tables(0).Rows(0)("Inst_District").ToString()
                    If ddl_dist.SelectedValue = 0 Then
                        ddl_taluka.Items.Clear()
                        'ddl_taluka.Items.Insert(0, New ListItem("Other", 0))
                    Else
                        Taluka(ddl_dist.SelectedValue)
                        If ds.Tables(0).Rows(0)("Inst_Taluka").ToString() <> Nothing Then

                            ddl_taluka.SelectedValue = ds.Tables(0).Rows(0)("Inst_Taluka").ToString()
                        End If

                    End If
                End If





                txt_pincode.Text = ds.Tables(0).Rows(0)("Inst_Pincode").ToString()
                If ds.Tables(0).Rows(0)("Oth_Course") = "" Then
                    ddl_course.SelectedValue = ds.Tables(0).Rows(0)("Course_Code").ToString()
                Else
                    ddl_course.SelectedValue = ds.Tables(0).Rows(0)("Course_Code").ToString()
                    Txt_oth_course.Visible = True
                    Txt_oth_course.Text = ds.Tables(0).Rows(0)("Oth_Course").ToString
                End If
                ' rbGender.SelectedValue = ds.Tables(0).Rows(0)("Gender").ToString()

                ddl_duration.SelectedValue = ds.Tables(0).Rows(0)("Duration_Course").ToString().Trim

                '===============================10/10/2015===========================
                ' rbl_TFW.SelectedValue = ds.Tables(0).Rows(0)("TFW").ToString()

                ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)

                If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() <> Nothing Then
                    instfeeflag = 1
                    'If rbl_TFW.SelectedValue = "Y" Then
                    '    txt_tut_fees.Enabled = False
                    '    txt_tut_fees.Text = 0
                    'Else

                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()

                    'End If




                Else
                    instfeeflag = 0
                    'If rbl_TFW.SelectedValue = "Y" Then
                    '    txt_tut_fees.Enabled = False
                    '    txt_tut_fees.Text = 0
                    'Else

                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString()

                    'End If



                End If




                'Session("yrtutfees") = txt_tut_fees.Text
                '=================================================================================



                txt_oth_fees.Text = ds.Tables(0).Rows(0)("Yr_Oth_Fees").ToString()
                txt_Tot_fees.Text = ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString()
                hdn_tot.Value = ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString()
                If ds.Tables(0).Rows(0)("Inst_State").ToString() = 0 Then
                    ddl_programe.Visible = False
                    ddl_institute.Visible = False
                    ddl_course.Visible = False
                    ddl_uni.Visible = False
                Else

                End If

                Dim m11 As Integer
                Dim m12 As Integer
                Dim m13 As Integer

                If txt_tut_fees.Text <> "" Then
                    m11 = Convert.ToInt32(txt_tut_fees.Text)
                Else
                    m11 = 0
                End If
                If txt_oth_fees.Text <> "" Then
                    m12 = Convert.ToInt32(txt_oth_fees.Text)
                Else
                    m12 = 0
                End If

                m13 = m11 + m12

                txt_Tot_fees.Text = m13
                hdn_tot.Value = m13




                ' rbl_NRI.SelectedValue = ds.Tables(0).Rows(0)("NRI").ToString()

                '----- Added 06/OCT/2015 -----'
                'If rbl_NRI.SelectedValue = "Y" Then
                '    objdl.VBShowMess("You have taken an admission on NRI Seat,So You are not eligible to avail benefits of this Scheme")
                '    rbl_NRI.Focus()
                'End If
                ''----- Added 06/OCT/2015 -----'

                'rbl_othSch.SelectedValue = ds.Tables(0).Rows(0)("Other_Scholarship").ToString()

                'If rbl_othSch.SelectedValue = "Y" Then
                '    txt_othSch.Text = ds.Tables(0).Rows(0)("Details_remarks").ToString()
                'End If




                'rbl_hostel.SelectedValue = ds.Tables(0).Rows(0)("hostel_status").ToString()
                'If rbl_hostel.SelectedValue = "Y" Then
                '    pnl_hostel_data.Visible = True
                '    rbl_hostel_type.SelectedValue = ds.Tables(0).Rows(0)("hostel_type").ToString()
                '    If rbl_hostel_type.SelectedValue = "P" Then
                '        pnl_pri.Visible = True
                '        txt_room.Text = ds.Tables(0).Rows(0)("hostel_room_no").ToString()
                '        txt_block.Text = ds.Tables(0).Rows(0)("hostel_block_no").ToString()
                '        txt_add_hostel.Text = ds.Tables(0).Rows(0)("hostel_add").ToString()
                '        ddlCDistrict.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hdistrict"))
                '        HTaluka(ddlCDistrict.SelectedValue)
                '        ddlCTaluka.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("htaluka"))
                '        HVillage(ddlCTaluka.SelectedValue)
                '        ddlVillage.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hvillage"))


                '    Else

                '        pnl_pri.Visible = False

                '    End If

                'Else
                '    pnl_hostel_data.Visible = False

                'End If




                'rbl_amount.SelectedValue = ds.Tables(0).Rows(0)("total_amount").ToString()
                'If rbl_amount.SelectedValue = 1 Then
                '    Page.ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "GetAlert()();", True)
                '    txt_Guarantor.Text = ds.Tables(0).Rows(0)("Name_Guarantor").ToString()
                '    txt_address.Text = ds.Tables(0).Rows(0)("Address").ToString()
                '    txt_state.Text = ds.Tables(0).Rows(0)("state_name").ToString()
                '    txt_city.Text = ds.Tables(0).Rows(0)("city").ToString()
                '    txt_pincde.Text = ds.Tables(0).Rows(0)("pincode").ToString()

                'ElseIf rbl_amount.SelectedValue = 2 Then
                '    Page.ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "GetAlert()();", True)
                '    txt_security.Text = ds.Tables(0).Rows(0)("Nature_Security").ToString()
                '    txt_location.Text = ds.Tables(0).Rows(0)("Location").ToString()
                '    txt_presentvlue.Text = ds.Tables(0).Rows(0)("Present_value").ToString()
                '    txt_originalvlue.Text = ds.Tables(0).Rows(0)("original_value").ToString()
                'End If
                btn_save.Text = "Update"
                ' btn_lock.Enabled = True
                flag = 1
            Else
                btn_save.Text = "Save"
                ' btn_lock.Enabled = False
                flag = 0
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

    'Protected Sub rbl_state_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles rbl_state.SelectedIndexChanged
    '    If rbl_state.SelectedValue = 0 Then
    '        pnl_oth_dis_tal.Visible = True
    '        txt_oth_state.Visible = True
    '        pnl_dis_tal.Visible = False
    '        ddl_uni.SelectedValue = 0
    '        ddl_uni_SelectedIndexChanged(sender, e)
    '        ddl_programe.SelectedValue = 0
    '        ddl_institute.SelectedValue = 0
    '        ddl_course.SelectedValue = 0
    '        ddl_uni.Visible = False
    '        ddl_programe.Visible = False
    '        ddl_institute.Visible = False
    '        ddl_course.Visible = False
    '        txt_othuni.Visible = True
    '        ddl_uni.Enabled = False
    '        txt_oth_state.Focus()
    '        txt_othprograme.Visible = True
    '        txt_oth_inst.Visible = True
    '        Txt_oth_course.Visible = True

    '    Else
    '        ddl_uni.SelectedValue = -1
    '        pnl_oth_dis_tal.Visible = False
    '        pnl_dis_tal.Visible = True
    '        txt_oth_state.Visible = False
    '        txt_othuni.Visible = False
    '        ddl_uni.Enabled = True
    '        ddl_uni.Visible = True
    '        ddl_programe.Visible = True
    '        ddl_institute.Visible = True
    '        ddl_course.Visible = True
    '        txt_othprograme.Visible = False
    '        txt_oth_inst.Visible = False
    '        Txt_oth_course.Visible = False
    '    End If
    'End Sub
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function


    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_Modify_Record.aspx")
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged

    End Sub

    Protected Sub txt_oth_inst_TextChanged(sender As Object, e As EventArgs) Handles txt_oth_inst.TextChanged

    End Sub
End Class