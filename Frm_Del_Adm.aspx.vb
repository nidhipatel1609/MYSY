Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy
Imports System.Net.NetworkInformation
Imports System.IO
Public Class Frm_Del_Adm
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Admission
    Dim retVal, retVal2, retVal3 As Long
    Dim ds, ds2 As New DataSet
    Dim Msg As String
    Dim SqlStr As String
    Dim studentid As String
    Dim flag As Int16 = 0
    Dim instfeeflag, coun As Int16
    Dim loss As String = "N"
    Dim rdr As SqlDataReader
    'Dim ds As New DataSet
    Dim da As New SqlDataAdapter
    '  Dim con As New SqlConnection("Server=10.159.65.21\SQL2009R2;uid=sa;password=sa123;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    'Dim flag As Int16 = 0
    Dim ds1 As New DataSet
    Dim std As Integer
    'Dim cmd1 As New SqlCommand
    'Dim cmd2 As New SqlCommand
    Dim Process As Int16 = 0
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        

        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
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
                ViewState("checkstu") = Session("StudentId")
                check_process()
                If Process = 1 Then
                    Exit Sub
                End If
                Hdistrict()
                ddlCTaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
                ddlVillage.Items.Insert(0, New ListItem("--Select Village--", 0))
                ' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
                'btn_save.Enabled = False
                btn_save.Enabled = True
                ' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
                'TabContainer1.ActiveTabIndex = 0

                ds = objdl.Bind_Stu_register_Data(Session("StudentId"))
                If ds.Tables(0).Rows.Count > 0 Then
                    university()
                    ' ddl_uni.SelectedIndex = 0


                    ' bind_district(ddl_dist)

                    district()
                    ddl_taluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
                    fetch_admissiondata(Session("StudentId"))
                    lbl_name.Text = "Welcome: " + Session("name").ToString()
                    lbl_seatno.Text = "(Seat No.: " + Session("seatNo") + ")"


                    check_Admission_loak(Session("StudentId"))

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



                    'If btn_lock.Enabled = False Then
                    '    btn_ApplPRINT.Enabled = True
                    'Else
                    '    btn_ApplPRINT.Enabled = False
                    'End If

                Else
                    Msg = "First Fill The Application Form"
                    objdl.VBShowMess(Msg)
                    'Session("Msg") = Msg
                    '  Response.Redirect("frm_stu_Registration.aspx")



                    '-----------------------------------------------------------------

                End If


            End If


            If ViewState("checkstu") = Session("StudentId") Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            End If



            'btn_ApplPRINT.Attributes.Add("onclick", "window.open('~/Reports/Frm_PrintForm.aspx?StudentId=' & '1114B703943');")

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
    Public Sub check_process()
        Try
            Dim ds1 As DataSet
            ds1 = objdl.student_progress(Session("StudentId"))
            If ds1.Tables(0).Rows.Count > 0 Then

                If ds1.Tables(0).Rows(0)("cand").ToString() = "Y" Then

                Else
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Candidate information first.');window.location='frm_stu_Reg.aspx';", True)
                    Process = 1
                End If
                'If ds1.Tables(0).Rows(0)("adm").ToString() = "Y" Then

                'Else
                '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Admission information first.');window.location='frm_re_adm.aspx';", True)

                'End If
                'If ds1.Tables(0).Rows(0)("doc").ToString() = "Y" Then

                'Else
                '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please Scan Documents first.');window.location='Frm_Scan_document.aspx';", True)

                'End If
                'If ds1.Tables(0).Rows(0)("app").ToString() = "Y" Then

                'Else
                '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please Submit application first.');window.location='Frm_Lock_application.aspx';", True)

                'End If
            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill group information first.');window.location='Frm_Del_Reg.aspx';", True)
                Process = 1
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

    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try

            SqlStr = "A_Bind_diploma_Board_sp"
            objdl.DDLFill(SqlStr, "Fullname", "id", ddl)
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
    Public Sub bind_Course(ByVal ddl As Int16, ByVal ddlcot As Int16)

        Try
            SqlStr = "Y_Bind_Course_sp"
            objdl.DDLFillCourse(SqlStr, "Course_Name", "CourseID", ddl_course, ddl, ddlcot)

            'ddl_course.Items.Insert(0, New ListItem("Other", "0"))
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
            'ddl.Items.Insert(ddl.Items.Count(), New ListItem("Other", 0))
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
    'Public Sub programe()
    '    SqlStr = "V_bind_programe"
    '    objdl.DDLFill(SqlStr, "Programe_name", "programe_Code", ddl_programe)
    '    ddl_programe.Items.Insert(0, New ListItem("--Select Programe--", "-1"))
    '    ddl_programe.Items.Insert(ddl_programe.Items.Count, New ListItem("Other", "0"))

    'End Sub
    Public Sub institute()
        Try
            SqlStr = "V_bind_instute"
            objdl.DDLFill(SqlStr, "Instute_Name", "Institute_Code", ddl_institute)
            ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
            'ddl_institute.Items.Insert(ddl_institute.Items.Count, New ListItem("Other", "0"))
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
            'ddl_uni.Items.Insert(ddl_uni.Items.Count, New ListItem("Other", "0"))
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
            bind_Course(ddl_programe.SelectedValue, Session("ddldept").ToString())

            If ddl_programe.SelectedValue = 201 Or ddl_programe.SelectedValue = 301 Or ddl_programe.SelectedValue = 202 Then
                r_tfw.Visible = True
            Else
                r_tfw.Visible = False

            End If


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

            ds = objdl.get_book_sahay(ddl_uni.SelectedValue, ddl_programe.SelectedValue)

            lbl_bookgrant.Text = ds.Tables(0).Rows(0)("booksahay")

            If ddl_programe.SelectedValue <> "-1" Then
                pnl_bk_g.Visible = True
            Else
                pnl_bk_g.Visible = False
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


            If Session("Std") = "H" Then
                Programe(ddl_uni.SelectedValue, 12)
                '=================== diploma  15-3-2016 ===========================
            ElseIf Session("Std") = "D" Then
                Programe(ddl_uni.SelectedValue, 12)
                '=================== diploma  15-3-2016 ===========================
            Else
                Programe(ddl_uni.SelectedValue, 10)

            End If




            Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
            bind_Course(ddl_programe.SelectedValue, Session("ddldept").ToString())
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
            validation2()
            If flag = 1 Then
                Exit Sub
            Else

                Dim Rec_doc As String
                Rec_doc = ""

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

                objadd.District = ddl_dist.SelectedValue

                objadd.Taluka = ddl_taluka.SelectedValue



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
                objadd.oth_district = ""
                objadd.oth_taluka = ""

                objadd.NRI = rbl_NRI.SelectedValue
                '  If ddl_programe.SelectedValue = 201 Or ddl_programe.SelectedValue = 301 Or ddl_programe.SelectedValue = 202 Then

                objadd.TFW = rbl_TFW.SelectedValue
                '    Else
                '    objadd.TFW = "N"
                'End If

                objadd.Other_Scholarship = rbl_othSch.SelectedValue

                objadd.Details_remarks = txt_othSch.Text



                objadd.hostel_status = rbl_hostel.SelectedValue



                If rbl_hostel.SelectedValue = "Y" Then
                    objadd.hostel_type = rbl_hostel_type.SelectedValue
                    If rbl_hostel_type.SelectedValue = "P" Then

                        Rec_doc = Rec_doc + ",HF"


                        objadd.hostel_room_no = txt_room.Text
                        objadd.hostel_block_no = txt_block.Text
                        objadd.hostel_add = txt_add_hostel.Text
                        objadd.hdistrict = ddlCDistrict.SelectedValue
                        objadd.htaluka = ddlCTaluka.SelectedValue
                        objadd.hvillage = ddlVillage.SelectedValue

                    Else

                        Rec_doc = Rec_doc.Replace(",HF", "")
                        objadd.hostel_room_no = ""
                        objadd.hostel_block_no = ""
                        objadd.hostel_add = ""
                        objadd.hdistrict = 0
                        objadd.htaluka = 0
                        objadd.hvillage = 0

                    End If



                Else

                    objadd.hostel_type = ""
                    objadd.hostel_room_no = ""
                    objadd.hostel_block_no = ""
                    objadd.hostel_add = ""
                    objadd.hdistrict = 0
                    objadd.htaluka = 0
                    objadd.hvillage = 0

                End If

                'shifting
                objadd.HSCYear = lbl_pyear.Text
                objadd.HSCMonth = ddlPMonth.SelectedValue
                objadd.SDistID = ddl_Schdis.SelectedValue
                objadd.STalukaID = ddl_Schtaluka.SelectedValue
                objadd.SVIllage = ddl_Svillage.SelectedValue 'txt_Schvillage.Text
                objadd.School_Name = txt_Schname.Text
                objadd.school_address = txt_Sadd.Text

                objadd.School_LL_PhoneNo = 0 'txt_SchPhno.Text

                objadd.Percentage = txt_perc.Text
                '=================== diploma  15-3-2016 ===========================
                If txt_perctile.Text = "" Then

                    objadd.Percentile = 0.0
                Else

                    objadd.Percentile = txt_perctile.Text

                End If
                '=================== diploma  15-3-2016 ===========================


                objadd.Diploma_type = txt_depdet.Text
                'shifting


                If rd_resultmarksheet.SelectedValue = "Y" Then
                    objadd.resultmarksheet = rd_resultmarksheet.SelectedValue
                    Rec_doc = Rec_doc + ",RM"
                    Rec_doc = Rec_doc.Replace(",AN9", "")
                Else
                    objadd.resultmarksheet = rd_resultmarksheet.SelectedValue
                    Rec_doc = Rec_doc + ",AN9"
                    Rec_doc = Rec_doc.Replace(",RM", "")

                End If

                objadd.Admission_managmentquota = rd_admissionmanagement.SelectedValue




                objadd.Req_Document = ""
                objadd.Remain_Document = ""
                objadd.adm_req = Rec_doc

                'objadd.total_amount = rbl_amount.SelectedValue
                'objadd.Name_Guarantor = txt_Guarantor.Text
                'objadd.Address = txt_address.Text
                'objadd.state_name = txt_state.Text
                'objadd.city = txt_city.Text
                'objadd.pincode_name = txt_pincde.Text
                'objadd.Nature_Security = txt_security.Text
                'objadd.Location = txt_location.Text
                'objadd.Present_value = txt_presentvlue.Text
                'objadd.original_value = txt_originalvlue.Text







                retVal = objdl.Update_Admission(objadd)









                If btn_save.Text = "Save" Then

                    If retVal <> 0 Then
                        'Msg = "Your Admission application has  been successfully registered."
                        'objdl.VBShowMess(Msg)
                        'fetch_admissiondata(Session("StudentId"))
                        'btn_save.Text = "Update"
                        ' Response.Redirect("Frm_Del_Home.aspx")
                        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has  been successfully registered.');window.location='Frm_Del_Home.aspx';", True)
                    Else
                        Msg = "Your application has not been registered.Please try again.."
                        objdl.VBShowMess(Msg)
                    End If

                Else
                    If retVal <> 0 Then
                        'Msg = "Your Admission application has been successfully Updated.."
                        'objdl.VBShowMess(Msg)
                        'fetch_admissiondata(Session("StudentId"))
                        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully Updated..');window.location='Frm_Del_Home.aspx';", True)
                    Else
                        Msg = "Your application has not been Updated.Please try again.."
                        objdl.VBShowMess(Msg)
                    End If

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
    Public Sub validation()
        Try
            If rbl_state.SelectedValue = "" Then
                objdl.VBShowMess("Select State ..")
                flag = 1
                Exit Sub
            End If
            If ddl_uni.SelectedValue = -1 Then
                objdl.VBShowMess("Select University ..")
                flag = 1
                Exit Sub
            ElseIf ddl_uni.SelectedValue = 0 Then
                If txt_othuni.Text = "" Then
                    objdl.VBShowMess("please enter University name..")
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
            If ddl_dist.SelectedValue = "--Select District--" Or ddl_dist.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select Institute District ..")
                flag = 1
                Exit Sub
            End If
            If ddl_taluka.SelectedValue = "--Select Taluka--" Or ddl_taluka.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select Institute Taluka ..")
                flag = 1
                Exit Sub
            End If



            If rbl_state.SelectedValue = 1 Then


            Else

            End If
            If rbl_state.SelectedValue = 1 Then

            Else
                'If txt_oth_tal.Text = "" Then
                '    objdl.VBShowMess("Please Enter Taluka..")
                '    flag = 1
                '    Exit Sub
                'End If
            End If
            If txt_pincode.Text = "" Then
                objdl.VBShowMess("Please Enter pincode ..")
                flag = 1
                Exit Sub

            End If

            If txt_pincode.Text.Length < 6 Then
                objdl.VBShowMess("Please Enter proper pincode ..")
                flag = 1
                Exit Sub

            End If
            If ddl_duration.SelectedValue = 0 Then
                objdl.VBShowMess("Please select Duration of Programme ..")
                flag = 1
                Exit Sub
            End If
            If txt_tut_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Tution fee ..")
                txt_tut_fees.Focus()
                flag = 1
                Exit Sub
            End If
            If txt_oth_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Other fee ..")
                txt_oth_fees.Focus()
                flag = 1
                Exit Sub
            End If

            If rbl_NRI.SelectedValue = "" Then
                objdl.VBShowMess("Select NRI Seat Information ..")
                rbl_NRI.Focus()
                flag = 1
                Exit Sub
            End If


            If rbl_TFW.SelectedValue = "" And r_tfw.Visible = True Then
                objdl.VBShowMess("Select Tution Fee Waiver(TFW) Information ..")
                rbl_TFW.Focus()
                flag = 1
                Exit Sub
            End If


            If rbl_othSch.SelectedValue = "" Then
                objdl.VBShowMess("Select Other Scholarship Information ..")
                rbl_othSch.Focus()
                flag = 1
                Exit Sub
            End If

            If rbl_othSch.SelectedValue = "Y" Then
                If txt_othSch.Text = "" Then
                    objdl.VBShowMess("Select Other Scholarship remark Information ..")
                    txt_othSch.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If

            If (txt_Schname.Text = "") Then
                objdl.VBShowMess("Please enter your institute name..")
                txt_Schname.Focus()
                flag = 1
                Exit Sub
            End If
            'And (Txt_MIncome.Text = "0" Or Txt_MIncome.Text = "") And (Txt_OIncome.Text = "0" Or Txt_OIncome.Text = "")
            If (txt_Sadd.Text = "") Then
                objdl.VBShowMess("Please enter your institute address..")
                txt_Sadd.Focus()
                flag = 1
                Exit Sub
            End If
            If Session("std").ToString() = "D" Then
                If (txt_depdet.Text = "") Then
                    objdl.VBShowMess("Please enter your diploma detail")
                    txt_depdet.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If




            If ddl_Schdis.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select  District..")
                ddl_Schdis.Focus()
                flag = 1
                Exit Sub
            End If
            If ddl_Schtaluka.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select Taluka..")
                ddl_Schtaluka.Focus()
                flag = 1
                Exit Sub
            End If
            If ddl_Svillage.SelectedValue = 0 Then
                objdl.VBShowMess("Please Select Village..")
                ddl_Svillage.Focus()
                flag = 1
                Exit Sub
            End If
            If ddlPMonth.SelectedItem.Text = "--Select Month--" Then
                objdl.VBShowMess("Please Select month of Infomration tab..")
                ddlPMonth.Focus()
                flag = 1
                Exit Sub
            End If

            'If ddlPYear.SelectedValue = "" Then
            '    objdl.VBShowMess("Please select year of tab..")
            '    ddlPYear.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            If ddlPMonth.SelectedValue = "" Then
                objdl.VBShowMess("Please select month of Infomration tab...")
                ddlPMonth.Focus()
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
    Protected Sub ddl_Schdis_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Schdis.SelectedIndexChanged
        Try
            Dim ds As New DataSet
            Dim dis As String
            If ddl_Schdis.SelectedValue <> 0 Then
                ds = objdl.New_district(ddl_Schdis.SelectedValue)
                If ds.Tables(0).Rows(0)("New_district").ToString = "" Then

                Else
                    dis = ds.Tables(0).Rows(0)("New_district").ToString
                    objdl.VBShowMess("if your taluka is not found then select " + dis + " District")
                End If
                STaluka(ddl_Schdis.SelectedValue)
                ddl_Schtaluka.Focus()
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

    Protected Sub ddl_Schtaluka_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Schtaluka.SelectedIndexChanged
        Try
            Dim ds As New DataSet
            Dim tal As String
            If ddl_Schtaluka.SelectedValue <> 0 Then

                ds = objdl.New_Taluka(ddl_Schtaluka.SelectedValue)
                If ds.Tables(0).Rows(0)("New_taluka").ToString = "" Then

                Else
                    tal = ds.Tables(0).Rows(0)("New_taluka").ToString
                    objdl.VBShowMess("if your village is not found then select " + tal + " Taluka")
                End If
                school_Village(ddl_Schtaluka.SelectedValue)
                ddl_Svillage.Focus()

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
    Public Sub validation2()
        Try
            validation()

            If rbl_hostel.SelectedValue = "" Then
                objdl.VBShowMess("Select Hostel Information ..")
                rbl_hostel.Focus()
                flag = 1
                Exit Sub

            End If

            If rbl_hostel.SelectedValue = "Y" Then
                If rbl_hostel_type.SelectedValue = "" Then
                    objdl.VBShowMess("Select Hostel Type Information ..")
                    rbl_hostel_type.Focus()
                    flag = 1
                    Exit Sub
                End If

            End If


            If rd_admissionmanagement.SelectedValue = "" Or rd_admissionmanagement.SelectedValue = "0" Then
                objdl.VBShowMess("Select Admission managment quota ..")
                rd_admissionmanagement.Focus()
                flag = 1
                Exit Sub

            End If


            If rd_resultmarksheet.SelectedValue = "" Or rd_resultmarksheet.SelectedValue = "0" Then
                objdl.VBShowMess("Select Do you have marksheet or not ..")
                rd_resultmarksheet.Focus()
                flag = 1
                Exit Sub

            End If


            If rbl_hostel.SelectedValue = "Y" Then
                If rbl_hostel_type.SelectedValue = "P" Then


                    If txt_room.Text = "" Then
                        objdl.VBShowMess("Please Enter Hostel room no ..")
                        txt_room.Focus()
                        flag = 1
                        Exit Sub
                    End If

                    If txt_block.Text = "" Then
                        objdl.VBShowMess("Please Enter Hostel block no ..")
                        txt_block.Focus()
                        flag = 1
                        Exit Sub
                    End If


                    If txt_add_hostel.Text = "" Then
                        objdl.VBShowMess("Please Enter Hostel address ..")
                        txt_add_hostel.Focus()
                        flag = 1
                        Exit Sub
                    End If

                    If ddlCDistrict.SelectedValue = 0 Then
                        objdl.VBShowMess("Please Select Hostel district.")
                        ddlCDistrict.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If ddlCTaluka.SelectedValue = 0 Then
                        objdl.VBShowMess("Please Select Hostel taluka.")
                        ddlCTaluka.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If ddlVillage.SelectedValue = 0 Then
                        objdl.VBShowMess("Please Select Hostel city/village..")
                        ddlVillage.Focus()
                        flag = 1
                        Exit Sub
                    End If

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

    Private Sub ClearInputs(ByVal ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Text = String.Empty
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).ClearSelection()

            ElseIf TypeOf ctrl Is CheckBoxList Then


                For Each li As ListItem In DirectCast(ctrl, CheckBoxList).Items

                    li.Selected = False

                Next

            End If

            ClearInputs(ctrl.Controls)
        Next
    End Sub
    Protected Sub ddl_institute_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddl_institute.SelectedIndexChanged
        Try
            If ddl_institute.SelectedValue = 0 Then
                txt_oth_inst.Visible = True
            Else
                txt_oth_inst.Visible = False
                txt_oth_inst.Text = ""
            End If

            If ddl_institute.Items.Count <> 0 Then

                If ddl_institute.SelectedValue <> 0 Then
                    ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)
                    If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() = Nothing Then
                        instfeeflag = 0
                        txt_tut_fees.Enabled = True
                        txt_tut_fees.Text = ""
                    Else
                        instfeeflag = 1
                        txt_tut_fees.Enabled = False
                        txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()
                    End If

                End If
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

            fetch_studata(Session("StudentId"))
            ds = objdl.admission_data(stid)








            If ds.Tables(0).Rows.Count > 0 And ds.Tables(0).Rows(0)("University_Code").ToString() <> "" Then


                Session("reqdoc") = ds.Tables(0).Rows(0)("Req_Document").ToString()

                If ds.Tables(0).Rows(0)("University_Code").ToString() <> "" Then
                    ddl_uni.SelectedValue = ds.Tables(0).Rows(0)("University_Code").ToString()
                End If



                If ds.Tables(0).Rows(0)("University_Code") = 0 Then
                    txt_othuni.Visible = True
                    txt_othuni.Text = ds.Tables(0).Rows(0)("Oth_University").ToString
                End If


                If Session("Std") = "H" Then
                    Programe(ddl_uni.SelectedValue, 12)
                    '=================== diploma  15-3-2016 ===========================
                ElseIf Session("Std") = "D" Then
                    Programe(ddl_uni.SelectedValue, 12)
                Else
                    '=================== diploma  15-3-2016 ===========================

                    Programe(ddl_uni.SelectedValue, 10)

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


                lbl_bookgrant.Text = ds.Tables(1).Rows(0)("booksahay").ToString()

                If ds.Tables(0).Rows(0)("Programe_Code") = 0 Then
                    txt_othprograme.Visible = True
                    txt_othprograme.Text = ds.Tables(0).Rows(0)("Oth_Programe").ToString
                End If

                bind_Course(ddl_programe.SelectedValue, Session("ddldept").ToString())
                Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
                ddl_institute.SelectedValue = ds.Tables(0).Rows(0)("Institute_Code").ToString()

                ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)
                If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() = Nothing Then
                    instfeeflag = 0
                    txt_tut_fees.Enabled = True
                    txt_tut_fees.Text = ""
                Else
                    instfeeflag = 1
                    txt_tut_fees.Enabled = False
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
                    'pnl_oth_dis_tal.Visible = True
                    txt_oth_state.Visible = True
                    pnl_dis_tal.Visible = False
                    txt_oth_state.Text = ds.Tables(0).Rows(0)("oth_state").ToString()
                    'txt_oth_dis.Text = ds.Tables(0).Rows(0)("oth_district").ToString()
                    'txt_oth_tal.Text = ds.Tables(0).Rows(0)("oth_taluka").ToString()
                Else
                    ' pnl_oth_dis_tal.Visible = False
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
                rbl_TFW.SelectedValue = ds.Tables(0).Rows(0)("TFW").ToString()

                ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)

                If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() <> Nothing Then
                    instfeeflag = 1
                    If rbl_TFW.SelectedValue = "Y" Then
                        txt_tut_fees.Enabled = False
                        txt_tut_fees.Text = 0
                    Else

                        txt_tut_fees.Enabled = False
                        txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()

                    End If




                Else
                    instfeeflag = 0
                    If rbl_TFW.SelectedValue = "Y" Then
                        txt_tut_fees.Enabled = False
                        txt_tut_fees.Text = 0
                    Else

                        txt_tut_fees.Enabled = True
                        txt_tut_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString()

                    End If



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

                'shifting=====================
                ddl_Schdis.SelectedValue = ds.Tables(0).Rows(0)("SDistID").ToString()
                STaluka(ddl_Schdis.SelectedValue)
                ddl_Schtaluka.SelectedValue = ds.Tables(0).Rows(0)("STalukaID").ToString()
                school_Village(ddl_Schtaluka.SelectedValue)
                ddl_Svillage.SelectedValue = ds.Tables(0).Rows(0)("SVIllage").ToString()

                txt_Schname.Text = ds.Tables(0).Rows(0)("School_Name").ToString()
                txt_Sadd.Text = ds.Tables(0).Rows(0)("School_Address").ToString()
                ddl_Schdis.SelectedValue = ds.Tables(0).Rows(0)("SDistID").ToString()
                STaluka(ddl_Schdis.SelectedValue)
                ddl_Schtaluka.SelectedValue = ds.Tables(0).Rows(0)("STalukaID").ToString()
                school_Village(ddl_Schtaluka.SelectedValue)
                ddl_Svillage.SelectedValue = ds.Tables(0).Rows(0)("SVIllage").ToString()
                'ddlPYear.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCYear").ToString()
                ' lbl_pyear.Text = ds.Tables(0).Rows(0)("HSCYear").ToString()

                Month()
                ddlPMonth.SelectedValue = ds.Tables(0).Rows(0)("HSCMonth").ToString()

                txt_perc.Text = ds.Tables(0).Rows(0)("Percentage").ToString()
                txt_perctile.Text = ds.Tables(0).Rows(0)("Percentile").ToString()
                txt_depdet.Text = ds.Tables(0).Rows(0)("diploma_type").ToString()
                'shifting=====================




                rbl_NRI.SelectedValue = ds.Tables(0).Rows(0)("NRI").ToString()

                '----- Added 06/OCT/2015 -----'
                If rbl_NRI.SelectedValue = "Y" Then
                    objdl.VBShowMess("You have taken an admission on NRI Seat,So You are not eligible to avail benefits of this Scheme")
                    rbl_NRI.Focus()
                End If
                '----- Added 06/OCT/2015 -----'

                rbl_othSch.SelectedValue = ds.Tables(0).Rows(0)("Other_Scholarship").ToString()

                If rbl_othSch.SelectedValue = "Y" Then
                    txt_othSch.Text = ds.Tables(0).Rows(0)("Details_remarks").ToString()
                End If




                rd_resultmarksheet.SelectedValue = ds.Tables(0).Rows(0)("marksheet").ToString()



                rd_admissionmanagement.SelectedValue = ds.Tables(0).Rows(0)("Admission_managmentquota").ToString()



                rbl_hostel.SelectedValue = ds.Tables(0).Rows(0)("hostel_status").ToString()
                If rbl_hostel.SelectedValue = "Y" Then
                    pnl_hostel_data.Visible = True
                    rbl_hostel_type.SelectedValue = ds.Tables(0).Rows(0)("hostel_type").ToString()
                    If rbl_hostel_type.SelectedValue = "P" Then
                        pnl_pri.Visible = True
                        txt_room.Text = ds.Tables(0).Rows(0)("hostel_room_no").ToString()
                        txt_block.Text = ds.Tables(0).Rows(0)("hostel_block_no").ToString()
                        txt_add_hostel.Text = ds.Tables(0).Rows(0)("hostel_add").ToString()
                        ddlCDistrict.ClearSelection()
                        ddlCDistrict.Items.Clear()
                        ddlCTaluka.ClearSelection()
                        ddlCTaluka.Items.Clear()
                        ddlVillage.ClearSelection()
                        ddlVillage.Items.Clear()

                        ddlCDistrict.SelectedValue = Nothing
                        ddlCTaluka.SelectedValue = Nothing
                        ddlVillage.SelectedValue = Nothing
                        Hdistrict()
                        ddlCDistrict.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hdistrict"))
                        HTaluka(ddlCDistrict.SelectedValue)
                        ddlCTaluka.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("htaluka"))
                        HVillage(ddlCTaluka.SelectedValue)
                        ddlVillage.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hvillage"))


                    Else

                        pnl_pri.Visible = False

                    End If

                Else


                    pnl_hostel_data.Visible = False

                End If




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

    Public Sub fetch_studata(ByVal stid As String)
        Try
            Dim ds_edit As New DataSet
            '  ds_edit = objdl.Student_Editdata(stid)
            ds_edit = objdl.student_data(stid)
            If ds_edit.Tables(0).Rows.Count > 0 Then

                'ddl_Schdis.SelectedValue = ds_edit.Tables(0).Rows(0)("SDistID").ToString()
                'STaluka(ddl_Schdis.SelectedValue)
                'ddl_Schtaluka.SelectedValue = ds_edit.Tables(0).Rows(0)("STalukaID").ToString()
                'school_Village(ddl_Schtaluka.SelectedValue)
                'ddl_Svillage.SelectedValue = ds_edit.Tables(0).Rows(0)("SVIllage").ToString()

                'txt_Schname.Text = ds_edit.Tables(0).Rows(0)("School_Name").ToString()
                'txt_Sadd.Text = ds_edit.Tables(0).Rows(0)("School_Address").ToString()

                'ddlPYear.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCYear").ToString()
                lbl_pyear.Text = ds_edit.Tables(0).Rows(0)("passing_year").ToString()

                Month()
                ' ddlPMonth.SelectedValue = ds_edit.Tables(0).Rows(0)("HSCMonth").ToString()

                txt_perc.Text = ds_edit.Tables(0).Rows(0)("Percentage").ToString()
                txt_perctile.Text = ds_edit.Tables(0).Rows(0)("Percentile").ToString()
                'shifting 

                If ds_edit.Tables(0).Rows(0)("Std").ToString() = "12" Then

                    l1.InnerText = "-: Std:12th (HSC) School Information:-"
                    l2.InnerText = "-: Details of Class 12th Examination :-"
                ElseIf ds_edit.Tables(0).Rows(0)("Std").ToString() = "10" Then

                    l1.InnerText = "-: Std:10th (SSC) School Information:-"
                    l2.InnerText = "-: Details of Class 10th Examination :-"
                    '=================== diploma  15-3-2016 ===========================

                ElseIf ds_edit.Tables(0).Rows(0)("Std").ToString() = "13" Then


                    Label17.Text = "ઉમેદવારે ડિપ્લોમા અભ્યાસક્રમ પાસ કર્યાની માહિતી નીચે આપવી."

                    lbl_perc.Text = "Aggregate Percentage"
                    lbl_pertile.Text = "Merit Percentage"

                    Label14.Text = "ઉપર જણાવેલ 'Eligible percentage' ની માહિતી ACPC ધ્વારા પ્રવેશ ના નિયમો મુજબ આપવામા આવેલ છે."


                    l1.InnerText = "-: Diploma Information:-"
                    l2.InnerText = "-: Details of Diploma Examination :-"
                    lbl_schol.Text = "Institute Name"
                    lbl_ScAdd.Text = "Institute Address"
                    rw_Diptype.Visible = True


                End If



                If ds_edit.Tables(0).Rows(0)("Percentage").ToString() <> Nothing Then
                    txt_perc.Text = ds_edit.Tables(0).Rows(0)("Percentage").ToString()
                Else
                    txt_perc.Text = ""
                End If

                txt_perctile.Text = ds_edit.Tables(0).Rows(0)("Percentile").ToString()

                If txt_perc.Text = "" Then
                    txt_perc.Enabled = True
                End If
                If txt_perctile.Text = "" Then
                    txt_perctile.Enabled = True
                    '=================== diploma  15-3-2016 ===========================
                    rw_per.Visible = False
                    '=================== diploma  15-3-2016 ===========================
                End If

                txt_Schname.Text = ds_edit.Tables(0).Rows(0)("School_Name").ToString()
                txt_Sadd.Text = ds_edit.Tables(0).Rows(0)("School_address").ToString()
                lbl_pyear.Text = ds_edit.Tables(0).Rows(0)("passing_year").ToString()

                'shifting 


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

    'shifting=====================



    Public Sub Month()
        Try
            ddlPMonth.Items.Clear()
            ddlPMonth.DataSource = objdl.GetMonth()
            ddlPMonth.DataTextField = "Month_name"
            ddlPMonth.DataValueField = "MId"
            ddlPMonth.DataBind()
            ddlPMonth.Items.Insert(0, New ListItem("--Select Month--", 0))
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

    Public Sub school_Village(ByVal ddlT As Int16)
        Try
            ddl_Svillage.Items.Clear()
            ddl_Svillage.DataSource = objdl.GetVillage(ddlT)
            ddl_Svillage.DataTextField = "Village"
            ddl_Svillage.DataValueField = "Vcode"
            ddl_Svillage.DataBind()
            ddl_Svillage.Items.Insert(0, New ListItem("--Select Village--", 0))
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

    Public Sub STaluka(ByVal ddlD As Int16)
        Try
            SqlStr = "Y_Bind_Taluka_sp"
            objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddl_Schtaluka, ddlD)
            ddl_Schtaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
            ddl_Schtaluka.SelectedValue = 0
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

    'shifting=====================
    Private Sub DisableInputs(ByVal ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Enabled = False
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).Enabled = False

            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = False
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = False
            End If

            DisableInputs(ctrl.Controls)
        Next
    End Sub
    Public Sub check_Admission_loak(ByVal stid As String)
        Try
            Dim lock As String
            Dim ds As New DataSet
            ds = objdl.Check_admission_lock(stid)
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("Admission_lock").ToString()
                If lock = "N" Then
                    lbl_lock_status.Text = "your Application is Edit Mode"
                    'student_editmode(stid)
                    img_unlock.Visible = True
                    ing_lock.Visible = False
                    btn_save.Visible = True


                    btn_save.Text = "Update"
                ElseIf lock = "Y" Then
                    lbl_lock_status.Text = "your Application is Locked"
                    ing_lock.Visible = True
                    img_unlock.Visible = False
                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("your Application is locked so you can not update your data.")
                    btn_cancel.Enabled = True
                End If
            Else
                lbl_lock_status.Text = "your Application is Fresh Mode"
                img_unlock.Visible = True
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





    'Protected Sub ddl_state_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_state.SelectedIndexChanged
    '    If ddl_state.SelectedValue = 0 Then
    '        pnl_oth_dis_tal.Visible = True
    '        txt_oth_state.Visible = True
    '        pnl_dis_tal.Visible = False
    '    Else
    '        pnl_oth_dis_tal.Visible = False
    '        pnl_dis_tal.Visible = True
    '    End If
    'End Sub

    'Protected Sub rbl_amount_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles rbl_amount.SelectedIndexChanged
    '    If rbl_amount.SelectedValue = 1 Then
    '        'pnl_4lac.Visible = True
    '        'pnl_7lac.Visible = False
    '    ElseIf rbl_amount.SelectedValue = 2 Then
    '        'pnl_7lac.Visible = True
    '        'pnl_4lac.Visible = False
    '    Else
    '        'pnl_7lac.Visible = False
    '        'pnl_4lac.Visible = False
    '    End If
    'End Sub

    Protected Sub rbl_state_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles rbl_state.SelectedIndexChanged
        If rbl_state.SelectedValue = 0 Then
            '  pnl_oth_dis_tal.Visible = True
            txt_oth_state.Visible = True
            pnl_dis_tal.Visible = False
            ddl_uni.SelectedValue = 0
            ddl_uni_SelectedIndexChanged(sender, e)
            ddl_programe.SelectedValue = 0
            ddl_institute.SelectedValue = 0
            ddl_course.SelectedValue = 0
            ddl_uni.Visible = False
            ddl_programe.Visible = False
            ddl_institute.Visible = False
            ddl_course.Visible = False
            txt_othuni.Visible = True
            ddl_uni.Enabled = False
            txt_oth_state.Focus()
            txt_othprograme.Visible = True
            txt_oth_inst.Visible = True
            Txt_oth_course.Visible = True

        Else
            ddl_uni.SelectedValue = -1
            ' pnl_oth_dis_tal.Visible = False
            pnl_dis_tal.Visible = True
            txt_oth_state.Visible = False
            txt_othuni.Visible = False
            ddl_uni.Enabled = True
            ddl_uni.Visible = True
            ddl_programe.Visible = True
            ddl_institute.Visible = True
            ddl_course.Visible = True
            txt_othprograme.Visible = False
            txt_oth_inst.Visible = False
            Txt_oth_course.Visible = False
        End If
    End Sub

    'Protected Sub btn_lock_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_lock.Click
    '    Dim confirmValue As String = Request.Form("confirm_value")
    '    If confirmValue = "Yes" Then
    '        objdl.Update_Lock(Session("StudentId"))
    '        DisableInputs(Page.Controls)
    '        lbl_lock_status.Text = "your Application is Locked"
    '        ing_lock.Visible = True
    '        img_unlock.Visible = False
    '        btn_ApplPRINT.Enabled = True
    '        btn_save.Enabled = False


    '        '---------31/May/2014---------------'
    '        con.Open()
    '        Dim cmd As New SqlCommand("select isnull(max(Print_ID),0) +1 as Print_ID from Student_Registration", con)
    '        cmd.CommandType = CommandType.Text
    '        Dim da2 As New SqlDataAdapter(cmd)
    '        da2.Fill(ds1)

    '        'Dim pid As Integer = objdl.SelectPrintID()

    '        Session("id") = ds1.Tables(0).Rows(0)("Print_ID")
    '        If ds1.Tables(0).Rows.Count > 0 Then
    '            cmd1 = New SqlCommand("insert into student_printlog select StudentId,HSCYear,Print_ID from Student_Registration where studentid='" + CStr(Session("StudentId")) + "' and dbo.Student_Registration.Print_ID is not null ", con)
    '            cmd2 = New SqlCommand("update Student_Registration set Print_ID = " + CStr(Session("id")) + "  where StudentId = '" + CStr(Session("StudentId")) + "' ", con)
    '            cmd1.CommandType = CommandType.Text
    '            cmd2.CommandType = CommandType.Text
    '            message = "Your Print-ID is " + CStr(Session("id")) + ". You can Print Your Application"
    '            ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)

    '            '------Message-----'
    '        Else
    '            message = "Record Not Found"
    '            sb.Append("<script type = 'text/javascript'>")
    '            'sb.Append("window.onload=function(){")
    '            sb.Append("alert('")
    '            sb.Append(message)
    '            sb.Append("')")
    '            sb.Append("</script>")
    '            ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
    '        End If

    '        cmd1.ExecuteNonQuery()
    '        cmd2.ExecuteNonQuery()

    '        con.Close()

    '    Else
    '        'ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "alert('You clicked NO!')", True)
    '    End If


    '    con.Close()


    'End Sub



    'Protected Sub btn_ApplPRINT_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_ApplPRINT.Click
    '    Response.Redirect("~/Reports/Frm_PrintForm.aspx?StudentId=" & CStr(Session("StudentId")))
    '    'Dim url1 As String = "~/Reports/Frm_PrintForm.aspx?StudentId=" & CStr(Session("StudentId"))
    '    'Dim s As String = "window.open('" & url1 + "', 'popup_window', 'width=300,height=100,left=100,top=100,resizable=yes');"
    '    'ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

    '    'Dim PAGEURL1 As String = "~/Reports/Frm_PrintForm.aspx?StudentId='1114B7039431' "
    '    'Response.Write("<script> window.open( ‘~/Reports/Frm_PrintForm.aspx’,'_blank' ); </script>")
    '    'Response.End()

    '    'Page.ClientScript.RegisterStartupScript(Me.GetType(), "open", "window.open(~/Reports/Frm_PrintForm.aspx?StudentId=' + '" + CStr(Session("StudentId")) + "',blank", "left=20,top=20,width=1000,height=1140,toolbar=0,resizable=1") ');", True)

    'End Sub

    'Protected Function GetAlertMessage(ByVal errMessage As String) As String
    '    Dim sb As New System.Text.StringBuilder()
    '    sb.Append("popWin=alert('")
    '    sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
    '    sb.Append("');")
    '    Return sb.ToString()
    'End Function


    'Protected Sub btn_lock_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_lock.Click


    '    'Dim confirmValue As String = ""
    '    'confirmValue = Request.Form("confirm_value")

    '    If hdn_txt.Value = "Yes" Then
    '        objdl.Update_Lock(Session("StudentId"))
    '        DisableInputs(Page.Controls)
    '        lbl_lock_status.Text = "your Application is Locked"
    '        ing_lock.Visible = True
    '        img_unlock.Visible = False
    '        btn_ApplPRINT.Enabled = True
    '        btn_save.Enabled = False


    '        '---------31/May/2014---------------'
    '        con.Open()
    '        Dim cmd As New SqlCommand("select isnull(max(Print_ID),0) +1 as Print_ID from Student_Registration", con)
    '        cmd.CommandType = CommandType.Text
    '        Dim da2 As New SqlDataAdapter(cmd)
    '        da2.Fill(ds1)

    '        'Dim pid As Integer = objdl.SelectPrintID()

    '        Session("id") = ds1.Tables(0).Rows(0)("Print_ID")
    '        If ds1.Tables(0).Rows.Count > 0 Then
    '            cmd1 = New SqlCommand("insert into student_printlog select StudentId,HSCYear,Print_ID from Student_Registration where studentid='" + CStr(Session("StudentId")) + "' and dbo.Student_Registration.Print_ID is not null ", con)
    '            cmd2 = New SqlCommand("update Student_Registration set Print_ID = " + CStr(Session("id")) + "  where StudentId = '" + CStr(Session("StudentId")) + "' ", con)
    '            cmd1.CommandType = CommandType.Text
    '            cmd2.CommandType = CommandType.Text
    '            message = "Your Print-ID is " + CStr(Session("id")) + ". You can Print Your Application"
    '            ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)

    '            '------Message-----'
    '        Else
    '            message = "Record Not Found"
    '            sb.Append("<script type = 'text/javascript'>")
    '            'sb.Append("window.onload=function(){")
    '            sb.Append("alert('")
    '            sb.Append(message)
    '            sb.Append("')")
    '            sb.Append("</script>")
    '            ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
    '        End If

    '        cmd1.ExecuteNonQuery()
    '        cmd2.ExecuteNonQuery()

    '        con.Close()

    '    Else
    '        'ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "alert('You clicked NO!')", True)
    '    End If

    '    'Request.Form("confirm_value").IsNullOrEmpty = Nothing
    '    con.Close()


    'End Sub



    'Protected Sub btn_ApplPRINT_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_ApplPRINT.Click
    '    Response.Redirect("~/Reports/Frm_PrintForm.aspx")
    '    'Dim url1 As String = "~/Reports/Frm_PrintForm.aspx?StudentId=" & CStr(Session("StudentId"))
    '    'Dim s As String = "window.open('" & url1 + "', 'popup_window', 'width=300,height=100,left=100,top=100,resizable=yes');"
    '    'ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

    '    'Dim PAGEURL1 As String = "~/Reports/Frm_PrintForm.aspx?StudentId='1114B7039431' "
    '    'Response.Write("<script> window.open( ‘~/Reports/Frm_PrintForm.aspx’,'_blank' ); </script>")
    '    'Response.End()

    '    'Page.ClientScript.RegisterStartupScript(Me.GetType(), "open", "window.open(~/Reports/Frm_PrintForm.aspx?StudentId=' + '" + CStr(Session("StudentId")) + "',blank", "left=20,top=20,width=1000,height=1140,toolbar=0,resizable=1") ');", True)

    'End Sub

    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function


    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_Del_Home.aspx")
    End Sub

    Protected Sub rbl_hostel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hostel.SelectedIndexChanged
        If rbl_hostel.SelectedValue = "Y" Then
            pnl_hostel_data.Visible = True
        Else
            pnl_hostel_data.Visible = False

        End If
    End Sub
    Public Sub district()
        Try
            ddl_dist.Items.Clear()
            SqlStr = "Y_Bind_district_sp"
            objdl.DDLFill(SqlStr, "District_Name", "dcode", ddl_dist)
            ddl_dist.Items.Insert(0, New ListItem("--Select District--", 0))
            coun = ddl_dist.Items.Count
            ddl_dist.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))

            'shifting
            objdl.DDLFill(SqlStr, "District_Name", "dcode", ddl_Schdis)
            ddl_Schdis.Items.Insert(0, New ListItem("--Select District--", 0))
            'shifting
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


    Public Sub Hdistrict()
        Try
            ddlCDistrict.Items.Clear()
            SqlStr = "Y_Bind_district_sp"
            objdl.DDLFill(SqlStr, "District_Name", "dcode", ddlCDistrict)
            ddlCDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
            coun = ddlCDistrict.Items.Count
            ddlCDistrict.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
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
    Public Sub HTaluka(ByVal ddlD As Int16)
        Try
            ddlCTaluka.Items.Clear()
            If ddlD <> 0 And ddlD <> -1 Then
                SqlStr = "Y_Bind_Taluka_sp"
                objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddlCTaluka, ddlD)

            End If


            ddlCTaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
            ddlCTaluka.SelectedValue = 0
            coun = ddlCTaluka.Items.Count
            ddlCTaluka.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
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

    Public Sub HVillage(ByVal ddlT As Int16)
        Try
            ddlVillage.Items.Clear()
            If ddlT <> 0 And ddlT <> -1 Then
                ddlVillage.DataSource = objdl.GetVillage(ddlT)
                ddlVillage.DataTextField = "Village"
                ddlVillage.DataValueField = "Vcode"
                ddlVillage.DataBind()

            End If
            ddlVillage.Items.Insert(0, New ListItem("--Select Village--", 0))
            coun = ddlVillage.Items.Count
            ddlVillage.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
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

    'Public Sub Village(ByVal ddlT As Int16)
    '    Try
    '        ddl_village.Items.Clear()
    '        ddl_village.DataSource = objdl.GetVillage(ddlT)
    '        ddl_village.DataTextField = "Village"
    '        ddl_village.DataValueField = "Vcode"
    '        ddl_village.DataBind()
    '        ddl_village.Items.Insert(0, New ListItem("--Select Village--", 0))
    '        coun = ddl_village.Items.Count
    '        ddl_village.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
    '    Catch ex As Exception
    '        ex.Message.ToString()
    '    End Try
    'End Sub



    Protected Sub ddlCDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCDistrict.SelectedIndexChanged
        HTaluka(ddlCDistrict.SelectedValue)
    End Sub

    Protected Sub ddlCTaluka_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCTaluka.SelectedIndexChanged
        HVillage(ddlCTaluka.SelectedValue)
    End Sub

    Protected Sub rbl_hostel_type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hostel_type.SelectedIndexChanged
        If rbl_hostel.SelectedValue = "Y" Then
            pnl_hostel_data.Visible = True
            If rbl_hostel_type.SelectedValue = "P" Then
                pnl_pri.Visible = True
            Else
                pnl_pri.Visible = False

            End If


        Else
            pnl_hostel_data.Visible = False

        End If
    End Sub

    'Protected Sub btn_next_Click(sender As Object, e As EventArgs) Handles btn_next.Click
    '    validation()

    '    If flag = 1 Then
    '        Exit Sub
    '    Else
    '        TabContainer1.ActiveTab = TabContainer1.Tabs(1)
    '    End If
    'End Sub

    'Protected Sub btn_next_Click(sender As Object, e As EventArgs) Handles btn_next.Click
    '    validation()

    '    If flag = 1 Then
    '        Exit Sub
    '    Else
    '        '  TabContainer1.ActiveTab = TabContainer1.Tabs(1)
    '        'btn_next.Visible = False
    '    End If
    'End Sub

    Protected Sub rbl_NRI_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_NRI.SelectedIndexChanged
        '----- Added 06/OCT/2015 -----'
        If rbl_NRI.SelectedValue = "Y" Then
            objdl.VBShowMess("You have taken an admission on NRI Seat,So You are not eligible to avail benefits of this Scheme")
            rbl_NRI.Focus()
        End If
        '----- Added 06/OCT/2015 -----'
    End Sub

    Protected Sub rbl_othSch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_othSch.SelectedIndexChanged
        If rbl_othSch.SelectedValue = "Y" Then

            r_othsch.Visible = True

        Else
            r_othsch.Visible = False


        End If



    End Sub

    Protected Sub rbl_TFW_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_TFW.SelectedIndexChanged
        '--- Added 06/OCT/2015 --- '

        If rbl_TFW.SelectedValue = "Y" Then
            txt_tut_fees.Enabled = False
            txt_tut_fees.Text = 0




        Else
            If ddl_institute.Items.Count <> 0 Then
                If ddl_institute.SelectedValue <> 0 Then
                    ds2 = objdl.get_institute_fees(ddl_institute.SelectedValue)
                    If ds2.Tables(0).Rows(0)("Annual_Fees").ToString() = Nothing Then
                        instfeeflag = 0
                        txt_tut_fees.Enabled = True
                        txt_tut_fees.Text = ""
                    Else
                        instfeeflag = 1
                        txt_tut_fees.Enabled = False
                        txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Annual_Fees").ToString()
                    End If

                End If

            End If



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


        txt_oth_fees.Text = ""
        txt_oth_fees.Focus()


        '--- Added 06/OCT/2015 --- '
    End Sub

    Protected Sub txt_tut_fees_TextChanged(sender As Object, e As EventArgs) Handles txt_tut_fees.TextChanged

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
    End Sub

    Protected Sub txt_oth_fees_TextChanged(sender As Object, e As EventArgs) Handles txt_oth_fees.TextChanged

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
    End Sub

    'Protected Sub TabContainer1_ActiveTabChanged(sender As Object, e As EventArgs) Handles TabContainer1.ActiveTabChanged
    '    If ddl_programe.SelectedValue = Nothing Then
    '        objdl.VBShowMess("Please fill the first part")
    '        TabContainer1.ActiveTabIndex = 0

    '    End If


    '    'If Session("Std") = "H" Then
    '    '    If Session("pro") = "M" Then
    '    '        lbl_bookgrant.Text = "10000/-"
    '    '    ElseIf Session("pro") = "E" Then
    '    '        lbl_bookgrant.Text = "5000/-"


    '    '    Else
    '    '        lbl_bookgrant.Text = "--"
    '    '    End If
    '    'ElseIf Session("Std") = "S" Then
    '    '    If Session("pro") = "D" Then
    '    '        lbl_bookgrant.Text = "3000/-"
    '    '    Else
    '    '        lbl_bookgrant.Text = "--"
    '    '    End If


    '    'End If

    'End Sub




End Class