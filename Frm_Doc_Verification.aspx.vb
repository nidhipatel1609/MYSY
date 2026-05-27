Imports System.Data.SqlClient
Imports System.Data

Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports System.Net.NetworkInformation
Public Class Frm_Doc_Verification
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim da As New SqlDataAdapter
    'Dim irtn As Integer
    Dim irtn As Long
    Dim objent As New Registration
    Private verify As AadharVerifySJED
    Dim ds, ds1, dss As New DataSet
    Dim strupr As Integer
    Dim lock As String
    Dim cms_sec As New CMS_Security
    Dim IPAddress, filename As String
    Dim viewer As New Microsoft.Reporting.WebForms.ReportViewer()
    Private Sub Frm_Doc_Verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017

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
        'Session("Schyr") = 2023
        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host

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
            IPAddress = Request.UserHostAddress.ToString()
            If Not IsPostBack Then
                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())

                divDocVerification.Visible = False
                divAadhdata.Visible = False
                divStudentDetails.Visible = False
                div_btn.Visible = False
                pnl_barcode.Visible = True

                strupr = Convert.ToInt32(Session("DesignationID"))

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
        'Try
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

                Dim ds As DataSet




                bind()
            Else
                '---Added 18/Jun/2014  - Standard added---'

                '---Added 18/Jun/2014  - Standard added---'



                If txt_stid.Text = "" Then
                    message = "Kindly use the barcode reader device to get Student details"
                    objdl.VBShowMess(message)
                    Exit Sub
                Else
                    strid = txt_stid.Text
                    Session("strid") = strid

                    Dim ds As DataSet
                    strupr = Convert.ToInt32(Session("DesignationID"))




                    bind()
                End If



            End If



        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try




    End Sub
    Public Sub bind()
        'Try
        Dim ds As New DataSet
            Dim ds3 As New DataSet
            Dim mstr As String

            stu_hdn.Value = Session("strid")



            strupr = Convert.ToInt32(Session("DesignationID"))

            ds = objdl.Check_schyear(Session("strid"), "F", 0)



            If ds.Tables(0).Rows(0)("valid").ToString = "E" Then
                objdl.VBShowMess("You are not eligible.")
                Exit Sub
            End If

            If ds.Tables(0).Rows(0)("applockstat").ToString.ToUpper <> "Y" Then
                objdl.VBShowMess("Student has not locked the application.Please lock the application")
                Exit Sub
            End If


            If ds.Tables(0).Rows(0)("valid").ToString = "N" Then
                objdl.VBShowMess("Last date of submission of document for year " + ds.Tables(0).Rows(0)("syear").ToString + " is over.")
                Exit Sub
            End If

            ds = objdl.checkschlogin(Session("strid"), "fresh")
            'If ds.Tables(0).Rows(0)("stat") = "N" Then


            '    If ds.Tables(0).Rows(0)("eliyear").ToString = "" Then

            '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('This student is not allowed to login for this year scholarship..');window.location='Frm_Doc_Verification.aspx';", True)
            '        Exit Sub
            '    Else

            '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('This student is not allowed to login for this year scholarship..');window.location='Frm_Doc_Verification.aspx';", True)
            '        Exit Sub


            '    End If





            'End If




            ds3 = objdl.Check_StuID(strid)




            If ds3.Tables(2).Rows.Count > 0 Then
                mstr = "This student is blocked due to this reason: " + ds3.Tables(2).Rows(0)("Block_reason").ToString

                objdl.VBShowMess(mstr)
                Exit Sub


            End If

            If ds3.Tables(0).Rows.Count > 0 Then

                If ds3.Tables(0).Rows(0)("cactive").Equals("Y") Then

                    If ds3.Tables(0).Rows(0)("print_id").ToString Then
                        Pnl_login.Visible = False
                        Session("strid") = strid
                        ds = objdl.Doc_Verification(strid)
                        GVDocument.DataSource = ds
                        GVDocument.DataBind()


                        divDocVerification.Visible = True
                        lbl_print.Text = ds3.Tables(0).Rows(0)("print_id").ToString
                        lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
                        txt_aadhname.Text = ds3.Tables(0).Rows(0)("Student").ToString
                        lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
                        lbl_add.Text = ds3.Tables(0).Rows(0)("CAdd1").ToString
                        lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                        lbl_gender.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                        lbl_yfi.Text = ds3.Tables(0).Rows(0)("Total_Income").ToString
                        lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

                        lbl_sch_loc.Text = ds3.Tables(0).Rows(0)("school_taluka").ToString
                        lbl_per.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
                        lbl_pertile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString

                        lbl_inst.Text = ds3.Tables(0).Rows(0)("Institute").ToString
                        lbl_course.Text = ds3.Tables(0).Rows(0)("Course").ToString
                        lbl_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
                        Session("MobileNo") = ds3.Tables(0).Rows(0)("MobileNo").ToString
                        lbl_bank.Text = ds3.Tables(0).Rows(0)("BANK_NM").ToString
                        lbl_acno.Text = ds3.Tables(0).Rows(0)("Bank_AC").ToString

                        lbl_rationno.Text = ds3.Tables(0).Rows(0)("ration_card_no").ToString
                        lbl_rationmemberid.Text = ds3.Tables(0).Rows(0)("ration_memberID").ToString
                        lbl_yrly_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                        If ds3.Tables(0).Rows(0)("AadhVerfyLock").ToString.ToUpper = "Y" Then



                            txt_aadhname.Text = ds3.Tables(0).Rows(0)("AadhVerfyName").ToString
                            lbl_status.Text = "Yes, Aadhaar Data is correct"
                            lbl_status.ForeColor = Drawing.Color.Green
                            Session("AadhVerfyLock") = "Y"
                            lbn_Aadhar.Visible = False
                        Else

                            txt_aadhname.Text = ""
                            lbl_status.Text = "Pending"
                            lbl_status.ForeColor = Drawing.Color.Red
                            Session("AadhVerfyLock") = "N"
                            lbn_Aadhar.Visible = True


                        End If

                        lbl_Aadhnum.Text = ds3.Tables(0).Rows(0)("aadhar_no").ToString
                        ' txt_brth.Text = ds3.Tables(0).Rows(0)("DOB").ToString
                        'txtStuID.Enabled = False
                        'txtStunm.Enabled = False
                        'txtStuDOB.Enabled = False
                        'txtGender.Enabled = False
                        'txtCategory.Enabled = False
                        'txtStuCCity.Enabled = False
                        'txtHSCPassYr.Enabled = False
                        divAadhdata.Visible = True
                        divStudentDetails.Visible = True
                        divStudentDetails.Disabled = True
                        div_btn.Visible = True

                        'lblSaveMsg.Visible = False
                        'btnSaveStatus.Visible = True

                        'If ds3.Tables(1).Rows(0)("Tribal_area").ToString = "Y" Then
                        '    lbl_tribal.Visible = True
                        'Else
                        '    lbl_tribal.Visible = False

                        'End If
                        '-----------Added 12 -Jun-2014  - by Abhishek---------------------------'
                        If ds3.Tables(0).Rows(0)("DocVerfyLocked").Equals("Y") Then
                            objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                            divDocVerification.Disabled = True
                            divAadhdata.Disabled = True
                            divStudentDetails.Disabled = True
                            btnLock.Enabled = False
                            btnSaveStatus.Enabled = False
                            btn_cancel.Enabled = True
                            btn_prnt.Enabled = True
                            lbl_status.Text = "Completed"
                            lbn_Aadhar.Enabled = True

                        Else
                            objdl.VBShowMess("Physical Document Verification is pending for this StudentID.")
                            divDocVerification.Disabled = False
                            divAadhdata.Disabled = True

                            '--1may2017---
                            'btnLock.Enabled = True
                            'btnSaveStatus.Enabled = True
                            '--1may2017--
                            If ds3.Tables(0).Rows(0)("AadhVerfyLock").Equals("Y") Then
                                lbl_status.Text = "Completed"
                                lbn_Aadhar.Enabled = False
                                Session("AadhVerfyLock") = "Y"
                            Else
                                lbl_status.Text = "Pending"
                                lbn_Aadhar.Enabled = True
                                Session("AadhVerfyLock") = "N"
                            End If

                            btnSaveStatus.Enabled = True

                            btnLock.Enabled = True

                            'objdl.VBShowMess("Last Date for Online Verification is Over.....")
                            'divDocVerification.Disabled = False
                            'btnLock.Enabled = False
                            'btnSaveStatus.Enabled = False




                            'btnLock.ForeColor = Drawing.Color.Red
                            'btnSaveStatus.ForeColor = Drawing.Color.Red





                        End If


                    Else
                        objdl.VBShowMess("Enter Correct Details or Student has not Locked Application.")
                        divDocVerification.Visible = False
                        divAadhdata.Visible = False
                        div_btn.Visible = False
                        txt_seatno.Focus()
                        txt_seatno.Text = ""


                        Exit Sub

                    End If

                Else
                    objdl.VBShowMess("Enter Correct Details or Student has not Locked Application.")
                    divDocVerification.Visible = False
                    divAadhdata.Visible = False
                    div_btn.Visible = False
                    txt_seatno.Focus()
                    txt_seatno.Text = ""


                    Exit Sub

                End If
                    Else

                        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('This commissionarate verification is not active right now. Please contact department.');window.location='frm_stu_notice.aspx';", True)
                    End If

        '------------------------------------------------------------------------------------------------'
        'Session("seatno") = txt_seatno.Text
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub

    Protected Sub OnRowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDocument.RowDataBound
        'Try
        If (e.Row.RowType = DataControlRowType.DataRow) Then

            'Find the DropDownList in the Row
            Dim ddlStatus As DropDownList = CType(e.Row.FindControl("ddlStatus"), DropDownList)

            ddlStatus.Items.Clear()

            ' ddlStatus.Items.Insert(0, New ListItem("---Select---", "S"))
            ddlStatus.Items.Insert(0, New ListItem("Verification Success", "V"))
            ddlStatus.Items.Insert(1, New ListItem("Verification Failed", "F"))
            ddlStatus.Items.Insert(2, New ListItem("Verification Pending", "P"))

            Dim status As String = CType(e.Row.FindControl("lblstatus"), Label).Text

            ddlStatus.SelectedValue = status

            '-------Added 13/Jun/2014 ---------'


            ' Dim ddl As DropDownList = DirectCast(sender, DropDownList)


            If ddlStatus.SelectedValue = "F" Then

                ddlStatus.ForeColor = System.Drawing.Color.Red
            End If
            If ddlStatus.SelectedValue = "P" Then

                ddlStatus.ForeColor = System.Drawing.Color.Blue
            End If
            If ddlStatus.SelectedValue = "V" Then

                ddlStatus.ForeColor = System.Drawing.Color.Green
            End If
        End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub

    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click



        If Session("AadhVerfyLock") <> "Y" Then

            objdl.VBShowMess("Please verify Aadhaar Status.You cannot lock application with Pending/Failed Aadhaar verification.")
            lbn_Aadhar.Focus()
            Exit Sub

        End If

        If lbl_Aadhnum.Text.Length < 12 Then

            objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
            lbl_Aadhnum.Focus()

            Exit Sub
        End If
        If lbl_Aadhnum.Text.StartsWith("0") Or lbl_Aadhnum.Text.StartsWith("1") Then

            objdl.VBShowMess("Please enter valid Aadhaar Number.")
            lbl_Aadhnum.Focus()

            Exit Sub
        End If



        save()

        'message = "Physical Verification Details for this seatno. has been saved"
        'sb.Append("<script type = 'text/javascript'>")
        ''sb.Append("window.onload=function(){")
        'sb.Append("alert('")
        'sb.Append(message)
        'sb.Append("')")
        'sb.Append("</script>")
        'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())


        objdl.VBShowMess("Datail Saved.")
        txt_seatno.Focus()
    End Sub
    Public Sub save()


        'Try






        Dim NoOfRows As Integer = GVDocument.Rows.Count
            For i = 0 To NoOfRows - 1
                'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
                Dim Did As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
                Dim ddl As DropDownList = CType(GVDocument.Rows(i).FindControl("ddlStatus"), DropDownList)
                Dim txt_rem As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)
                Dim status As String = ddl.SelectedValue
                'objdl.Update_DocStatus(strid, Did, status)
                objdl.Update_DocStatus(Session("strid"), Did, status, Session("UserName"), txt_rem.Text)
            Next


            txt_seatno.Focus()
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try

    End Sub
    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("strid")
        Session("downloadfrom") = "fresh"
        Dim downloader As New ViewScanDocumnet()
        downloader.DownloadDocument(HttpContext.Current, stid, id, "0")
    End Sub


    Protected Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnLock.Click

        'Try
        If Session("AadhVerfyLock") <> "Y" Then

                objdl.VBShowMess("Please verify Aadhaar Status.You cannot lock application with Pending/Failed Aadhaar verification.")
                lbn_Aadhar.Focus()
                Exit Sub

            End If


            If lbl_Aadhnum.Text.Length < 12 Then

                objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
                lbl_Aadhnum.Focus()

                Exit Sub
            End If
            If lbl_Aadhnum.Text.StartsWith("0") Or lbl_Aadhnum.Text.StartsWith("1") Then

                objdl.VBShowMess("Please enter valid Aadhaar Number.")
                lbl_Aadhnum.Focus()

                Exit Sub
            End If

            For Each row As GridViewRow In GVDocument.Rows
                Dim ddl As DropDownList = TryCast(row.Cells(2).Controls(0).FindControl("ddlStatus"), DropDownList)
                Dim value As String = ddl.SelectedItem.Text
                If value = "Verification Pending" Then
                    objdl.VBShowMess("Verification is still pending, You cannot lock application with Pending document.")
                    Exit Sub
                ElseIf value = "Verification Failed" Then
                    objdl.VBShowMess("Verification is still pending, You cannot lock application with failed document.")
                    Exit Sub
                Else


                End If
            Next
            save()
            irtn = objdl.Lock_Application(Session("strid"), (Session("UserID")), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn > 0 Then
                'message = "Physical Verification Details has been locked..."
                'sb.Append("<script type = 'text/javascript'>")

                'sb.Append("alert('")
                'sb.Append(message)
                'sb.Append("')")
                'sb.Append("</script>")
                'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                '----------------------------------------------------------------------------
                'divDocVerification.Visible = False
                'divStudentDetails.Visible = False
                'div_btn.Visible = False
                objdl.VBShowMess("Physical Verification Details has been locked...")
                btnSaveStatus.Enabled = False
                btnLock.Enabled = False

                Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                Dim msgString As New StringBuilder
                msgString.Append("Your MYSY Application is submitted successfully. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
                cms_sec.sendersms_id(Session("MobileNo"), msgString.ToString(), "1407160767070233465", IPAddress, path)



                txt_seatno.Focus()
            Else
                objdl.VBShowMess("Error is occuring so not locked!!")
            End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub


    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            txt_stid.Focus()
        End If
    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        'Pnl_login.Visible = True
        'txt_seatno.Text = ""
        'txt_stid.Text = ""
        'txt_stid.Focus()
        'divStudentDetails.Visible = False
        'divDocVerification.Visible = False
        'divAadhdata.Visible = False
        'div_btn.Visible = False
        'lbl_status.Text = "Pending"
        'lbl_status.ForeColor = Drawing.Color.Black

        Response.Redirect("Frm_Doc_Verification.aspx")

    End Sub



    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False

            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            bind_board(ddl_board)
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
            '=================== diploma  15-3-2016 ===========================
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



    Dim ret_string As String
    Protected Sub lbn_Aadhar_Click(sender As Object, e As EventArgs) Handles lbn_Aadhar.Click
        Dim aadhvery As String
        Try
            If txt_aadhname.Text = "" Then
                objdl.VBShowMess("Please enter Name as Aadhaar.")
                txt_aadhname.Focus()
                Exit Sub
            End If

            Dim ret_string As String
            verify = New AadharVerifySJED
            ret_string = verify.verifyAadhar(lbl_Aadhnum.Text.Trim, txt_aadhname.Text, lbl_gender.Text.ToString.Substring(0, 1).ToUpper)
            Dim myDelims As String() = New String() {"~!~"}
            Dim parts As String() = ret_string.Split(myDelims, StringSplitOptions.None)
            If parts(1).ToString.ToUpper = "Y" Then
                lbl_status.Text = "Yes, Aadhaar Data is correct"
                lbl_status.ForeColor = Drawing.Color.Green
                aadhvery = "Y"
                Session("AadhVerfyLock") = "Y"
            Else
                If parts(2).ToString = "100" Then
                    lbl_status.Text = "No, Aadhaar Data is incorrect"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                ElseIf parts(2).ToString = "998" Then
                    lbl_status.Text = "Invalid Aadhaar Number"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                Else
                    lbl_status.Text = "Please try again Aadhar error code:" + parts(2).ToString
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                End If
            End If
            Session("Part") = parts(2)
            tcase = (StrConv(txt_aadhname.Text, VbStrConv.ProperCase))


            Dim aadh As String = Convert.ToString(lbl_Aadhnum.Text)

            Dim conf As DataSet
            conf = objdl.insert_Aadh_name(Session("strid"), tcase, aadh, parts, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))



            If conf.Tables(0).Rows(0)("confirm").ToString = "Y" Then

            Else
                lbl_status.Text = "Aadhaar number already exists for this year."
                lbl_status.ForeColor = Drawing.Color.Red
                Session("AadhVerfyLock") = "N"
                Exit Sub

            End If




        Catch ex As Exception
            ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available Due TO Code:" + Session("Part").ToString + " Please Contact to Administrator Department.')</script>")
            Exit Sub

        End Try

        'verify = New AadharVerifySJED
        'Dim reqstring As String
        'reqstring = (lbl_Aadhnum.Text.Trim + txt_aadhname.Text + lbl_gender.Text.ToString.Substring(0, 1).ToUpper)
        'Console.Write(lbl_Aadhnum.Text.Trim)


        'ret_string = verify.verifyAadhar(lbl_Aadhnum.Text.Trim, txt_aadhname.Text, lbl_gender.Text.ToString.Substring(0, 1).ToUpper)


        'Dim myDelims As String() = New String() {"~!~"}
        'Dim parts As String() = ret_string.Split(myDelims, StringSplitOptions.None)
        'If parts(1).ToString.ToUpper = "Y" Then
        '    lbl_status.Text = "Yes, Aadhaar Data is correct"
        '    lbl_status.ForeColor = Drawing.Color.Green
        '    aadhvery = "Y"
        '    Session("AadhVerfyLock") = "Y"
        'Else
        '    If parts(2).ToString = "100" Then
        '        lbl_status.Text = "No, Aadhaar Data is incorrect"
        '        lbl_status.ForeColor = Drawing.Color.Red
        '        Session("AadhVerfyLock") = "N"

        '    ElseIf parts(2).ToString = "998" Then
        '        lbl_status.Text = "Invalid Aadhaar Number"
        '        lbl_status.ForeColor = Drawing.Color.Red
        '        Session("AadhVerfyLock") = "N"

        '    ElseIf parts(2).ToString = "994" Then
        '        lbl_status.Text = "Aadhaar deactivated due to deceased status"
        '        lbl_status.ForeColor = Drawing.Color.Red
        '        Session("AadhVerfyLock") = "N"
        '    ElseIf parts(2).ToString = "997" Then
        '        lbl_status.Text = "Aadhaar suspended (Aadhaar is not in authenticatable status)."
        '        lbl_status.ForeColor = Drawing.Color.Red
        '        Session("AadhVerfyLock") = "N"

        '    Else
        '        lbl_status.Text = "Please try again Aadhar error code:" + parts(2).ToString
        '        lbl_status.ForeColor = Drawing.Color.Red
        '        Session("AadhVerfyLock") = "N"
        '    End If
        'End If
        'Session("Part") = parts(2)

        'tcase = (StrConv(txt_aadhname.Text, VbStrConv.ProperCase))


        'Dim aadh As String = Convert.ToString(lbl_Aadhnum.Text)

        'Dim conf As DataSet
        'conf = objdl.insert_Aadh_name(Session("strid"), tcase, aadh, parts, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))



        'If conf.Tables(0).Rows(0)("confirm").ToString = "Y" Then

        'Else

        '    Session("AadhVerfyLock") = "N"
        '    Exit Sub

        'End If




    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        'Session("strid") = Session("strid")
        'Session("appln") = "Fresh"
        'Response.Redirect("~/frm_stu_docs.aspx")

        Session("apptype") = "fresh"
        Dim studentId As String = Session("strid")




        Dim js As String = "window.open('OpenDoc.aspx?stu=" & studentId & "', '_blank');"
        ClientScript.RegisterStartupScript(Me.GetType(), "openDocs", js, True)
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_prnt.Click
        'Dim StudentId As String
        'Try
        ' Alert 1: Method start
        'ClientScript.RegisterStartupScript(Me.GetType(), "alert_start", "alert('1. Method started');", True)

        Dim obj As New DBmanager
            Dim sqlparam As New SqlParameter("@StudentId", Session("strid"))

            Dim ds As DataSet = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)

            ' Alert 2: Dataset loaded
            'ClientScript.RegisterStartupScript(Me.GetType(), "alert_ds_loaded", $"alert('2. Dataset loaded. Tables: {ds.Tables.Count}');", True)

            If ds.Tables.Count > 1 AndAlso ds.Tables(1).Rows.Count > 0 Then


                'Dim alertText As New System.Text.StringBuilder()
                'alertText.Append("DataSet Values:\n")

                '' Limit to 3 rows to avoid long alerts
                'For i As Integer = 0 To Math.Min(2, ds.Tables(0).Rows.Count - 1)
                '    alertText.Append("Row " & (i + 1).ToString() & ": ")

                '    For Each col As DataColumn In ds.Tables(0).Columns
                '        alertText.Append(col.ColumnName & "=" & ds.Tables(0).Rows(i)(col).ToString() & ", ")
                '    Next

                '    alertText.Append("\n")
                'Next


                Dim lock As String = ds.Tables(1).Rows(0)("DocVerfyLocked").ToString()

                '' Alert 3: Lock status
                'ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock", $"alert('3. Lock status: {lock}');", True)

                If lock = "Y" Then
                    ' Alert 4: Proceed to report
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock_yes", "alert('4. Verification is locked. Proceeding to generate report...');", True)

                    ' Load Main Report
                    Dim _Massembly As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly()
                    Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt.rdlc"))
                    ReportViewer1.LocalReport.LoadReportDefinition(mainReport)

                    ' Alert 5: Main report loaded
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_report_loaded", "alert('5. Main RDLC report loaded');", True)

                    ' Load data for report
                    Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))

                    ' Load SSO Data
                    Dim dss As DataSet = objdl.get_ssodata_for_print(Session("strid"))
                    Dim sso_uname As String = dss.Tables(0).Rows(0)("Full_name").ToString()
                    Dim sso_oname As String = dss.Tables(0).Rows(0)("Office_Name").ToString()

                    Dim objuserinfo As New ReportDataSource("DataSet1", dss.Tables(0))

                    '' Alert 6: Parameter values one-by-one
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param1", $"alert('6. Parameter 1 (Full Name): {sso_uname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param2", $"alert('7. Parameter 2 (Office Name): {sso_oname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param3", $"alert('8. Parameter 3 (Full Name): {sso_uname}');", True)
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_param4", $"alert('9. Parameter 4 (Office Name): {sso_oname}');", True)

                    '' Set Report Parameters
                    'Dim ReportParameter1 As New ReportParameter("ReportParameter1", sso_uname)
                    'Dim ReportParameter2 As New ReportParameter("ReportParameter2", sso_oname)
                    'Dim ReportParameter3 As New ReportParameter("ReportParameter3", sso_uname)
                    'Dim ReportParameter4 As New ReportParameter("ReportParameter4", sso_oname)

                    'ReportViewer1.LocalReport.SetParameters(New ReportParameter() {
                    '    ReportParameter1, ReportParameter2, ReportParameter3, ReportParameter4
                    '})

                    '' Alert 10: Parameters set
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_params_set", "alert('10. Report parameters have been set');", True)

                    ' Add Data Source

                    ReportViewer1.LocalReport.DataSources.Add(objreportdata)
                    ReportViewer1.LocalReport.DataSources.Add(objuserinfo)

                    ' Load Subreport
                    Dim subReport1 As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
                    ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)

                    AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
                    Session("AttachmentDS") = "SP_Barcode"

                    ' Alert 11: Before rendering PDF
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_render_start", "alert('11. Rendering PDF report...');", True)

                    ' Render PDF
                    Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
                    Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
                    Dim streamids As String() = Nothing
                    Dim format As String = "PDF"

                    deviceInfo = "<DeviceInfo><SimplePageHeaders>True</SimplePageHeaders></DeviceInfo>"

                    Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)

                    ' Alert 12: PDF rendered
                    'ClientScript.RegisterStartupScript(Me.GetType(), "alert_pdf_done", $"alert('12. PDF generated. Size: {bytes.Length} bytes');", True)

                    ' Send PDF to browser
                    Response.Clear()
                    Response.ContentType = "application/pdf"
                    Response.AddHeader("Content-disposition", "filename=Report1.pdf")
                    Response.BinaryWrite(bytes)
                    Response.Flush()
                    Response.End()
                Else
                    ' Alert: Lock not enabled
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert_lock_no", "alert('Verification is not locked!');", True)
                End If
            Else
                ' Alert: Dataset not valid
                ClientScript.RegisterStartupScript(Me.GetType(), "alert_nodata", "alert('No data found or missing verification status');", True)
            End If

        'Catch ex As Exception
        '    ' Error alert
        '    Dim errMsg As String = ex.Message.Replace("'", "").Replace(vbCrLf, " ")
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert_error", $"alert('Error: {errMsg}');", True)
        'End Try

    End Sub

    Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
        'Try
        Dim dsBarcode = New DataSet
            dsBarcode.Tables.Add("Barcode")
            dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
            dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
            Dim drEntryPage As DataRow
            drEntryPage = dsBarcode.Tables("Barcode").NewRow()
            Dim temp As String

            temp = Barcode

            Dim sImage As System.Drawing.Image

            sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
            Dim ms = New System.IO.MemoryStream()
            sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
            drEntryPage("Barcode") = ms.ToArray()
            drEntryPage("ApplicationNo") = "Student ID : " & temp
            dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
            Return dsBarcode
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Function

    Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(strid).Tables("Barcode")))
    End Sub

  
   
End Class