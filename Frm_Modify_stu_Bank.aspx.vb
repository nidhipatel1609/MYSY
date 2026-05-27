Imports System.Data.SqlClient
Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.IO

Public Class Frm_Modify_stu_Bank
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3 As New DataSet
    Dim dsCheck As New DataSet
    Dim ds_edit As New DataSet
    Dim irtn As Long
    Dim code As Int16
    Dim field_val As String
    Dim iriRetVal As New Integer
    Dim objent As New Registration
    Dim Percentile As Decimal
    Dim percentage As Decimal
    Dim gender As String
    Dim marty As String
    Dim sc_st As String
    Dim ph As String
    Dim tribal, SqlStr As String
    Dim stream, satd As String
    Dim reneli As DataSet
    Dim IPAddress As String
    ' Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2 As Integer
    Dim retdiff As Integer = 0
    ' Dim strid, message, SqlStr As String
    Dim ds As New DataSet

    '  Dim objent As New Registration
    Dim coun As Integer
    Dim msg As String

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
    Private Sub Frm_Modify_Record_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017


        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"
        '' Session("Rolestr") = "236"
        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582
        'Session("UserName") = "Aashish"
        'Session("UserID") = 120842
        'Session("Designation") = "Senior Technical Director"
        'Session("Designation") = "Help desk"
        'Session("Schyr") = 2016
        'Session("RoleID") = 1079






        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        '    ElseIf Session("Designation").ToString.ToUpper <> "HELP DESK CONTROLLER" And Session("Designation").ToString.ToUpper <> "DIRECTOR" And Session("Designation").ToString.ToUpper <> "OFFICE SUPERINTENDENT" Then 'ElseIf Session("Designation").ToString.ToUpper <> "HELP DESK CONTROLLER" And Session("Designation").ToString.ToUpper <> "OPERATOR" And Session("Designation").ToString.ToUpper <> "OSD" And Session("Designation").ToString.ToUpper <> "OFFICE SUPERINTENDENT" And Session("Designation").ToString.ToUpper <> "DIRECTOR" Then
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
                '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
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
                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())
                pnl_barcode.Visible = True
                Bind_BankAC()


                officeid = Convert.ToInt64(Session("OfficeID"))
            End If
            IPAddress = Request.UserHostAddress.ToString()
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




            ds = objdl.check_stu_status_for_bank(Session("StudentId"), retdiff, rbl_app.SelectedValue)

            If ds.Tables(0).Rows.Count > 0 Then
                If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                    dv_studata.Visible = True
                    DDLState.SelectedValue = ds.Tables(0).Rows(0)("STATE_CD")
                    DDLDistrict.SelectedValue = ds.Tables(0).Rows(0)("Bank_district").ToString()
                    Txt_bank.Text = ds.Tables(0).Rows(0)("Bank_name").ToString()
                    txt_branch.Text = ds.Tables(0).Rows(0)("Branch_name").ToString()
                    txt_ifsc.Text = ds.Tables(0).Rows(0)("Bank_ifsc_code").ToString()
                    TxtBankAC.Text = ds.Tables(0).Rows(0)("Bank_AC").ToString()
                    txt_tut_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString()
                    txt_oth_fees.Text = ds.Tables(0).Rows(0)("Yr_Oth_Fees").ToString()
                    txt_Tot_fees.Text = ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString()

                Else
                    objdl.VBShowMess("Verification is pending. Please do the verification.")
                    dv_studata.Visible = False
                    Exit Sub

                End If
            Else
                objdl.VBShowMess("Please check the studentdata.")
                dv_studata.Visible = False
                Exit Sub
            End If

            '  Pnl_login.Enabled = False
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

                ' strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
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
    Private Sub BindState()
        Try
            DDLState.Items.Clear()
            DDLState.DataSource = objdl.GET_State()
            DDLState.DataTextField = "State"
            DDLState.DataValueField = "Code"
            DDLState.DataBind()

            DDLState.SelectedValue = 24
            DDLState.Enabled = False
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
    Private Sub Bind_BankAC()
        Try
            BindState()
            BindDistrict(DDLState.SelectedValue)
            DDLDistrict.Items.Insert(0, New ListItem("--Select District--", 0))


            'DDLBank.Items.Clear()
            'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBank.SelectedValue = 0

            'DDLBranch.Items.Clear()
            'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBranch.SelectedValue = 0
            '================================= Aashish 03/09/2014============================================================

            'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBank.SelectedValue = 0

            'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLBranch.SelectedValue = 0
            '================================= Aashish 03/09/2014============================================================


            'BindDistrict(DDLState.SelectedValue)
            'BindBank()
            'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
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
    Private Sub BindDistrict(ByVal StateId As Int16)
        Try
            DDLDistrict.Items.Clear()
            DDLDistrict.DataSource = objdl.get_District(StateId)
            DDLDistrict.DataTextField = "DIST_NM"
            DDLDistrict.DataValueField = "DIST_NM"

            DDLDistrict.DataBind()

            '================================= Aashish 03/09/2014============================================================

            'DDLDistrict.Items.Insert(0, New ListItem("--Select--", 0))
            'DDLDistrict.SelectedValue = 0



            '================================= Aashish 03/09/2014============================================================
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
    Protected Sub btn_bank_modify_Click(sender As Object, e As EventArgs) Handles btn_bank_modify.Click
        Try
            If DDLState.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Bank State..")
                DDLState.Focus()

                Exit Sub
            End If

            If DDLDistrict.SelectedItem.Text = "--Select District--" Then
                objdl.VBShowMess("Please Select Bank District..")
                DDLDistrict.Focus()

                Exit Sub
            End If

            If Txt_bank.Text = "" Then

                objdl.VBShowMess("Please enter bank name")
                Txt_bank.Focus()

                Exit Sub
            End If

            If txt_branch.Text = "" Then

                objdl.VBShowMess("Please enter branch name")
                txt_branch.Focus()

                Exit Sub
            End If


            If txt_ifsc.Text = "" Then

                objdl.VBShowMess("Please enter bank IFS code")
                txt_ifsc.Focus()

                Exit Sub
            End If

            '=============================================================== Aashish 09/04/2015=================
            If DDLState.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Bank State..")
                DDLState.Focus()

                Exit Sub
            End If
            If DDLDistrict.SelectedItem.Text = "--Select District--" Then
                objdl.VBShowMess("Please Select Bank District..")
                DDLDistrict.Focus()

                Exit Sub
            End If

            If Txt_bank.Text = "" Then

                objdl.VBShowMess("Please enter bank name")
                Txt_bank.Focus()

                Exit Sub
            End If

            If txt_branch.Text = "" Then

                objdl.VBShowMess("Please enter branch name")
                txt_branch.Focus()

                Exit Sub
            End If

            Dim ifsc As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[A-Za-z]{4}0[A-Z0-9a-z]{6}$")
            Dim match3 As Match = ifsc.Match(txt_ifsc.Text)

            If match3.Success Then

            Else
                objdl.VBShowMess("Please enter proper 11 digit Bank IFS code")
                txt_ifsc.Focus()

                Exit Sub
            End If


            If txt_ifsc.Text = "" Then

                objdl.VBShowMess("Please enter bank IFS code")
                txt_ifsc.Focus()

                Exit Sub
            End If
            If Len(Trim(TxtBankAC.Text)) < 4 Then
                objdl.VBShowMess("Please Enter Proper Bank Account Number ")
                TxtBankAC.Focus()


                Exit Sub
            End If


            irtn = objdl.Update_Modify_bank_data(Session("StudentId"), ddl_ren.SelectedValue, TxtBankAC.Text, Txt_bank.Text, txt_branch.Text, txt_ifsc.Text, DDLDistrict.SelectedItem.Text, DDLState.SelectedValue, IPAddress, Session("FullName"), Session("UserID"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn <> 0 Then
                objdl.VBShowMess("Data Successfully Updated.")
                Pnl_BankAC.Visible = False
                'student_editmode(Session("strid"))
            Else
                objdl.VBShowMess("Data is not updated  !!!")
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

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        Try
            dv_studata.Visible = False
            If rbl_app.SelectedValue = 0 Then
                rw_ren.Visible = False
            Else
                rw_ren.Visible = True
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

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        Try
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

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        Try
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

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If txt_tut_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Tution fee ..")

                Exit Sub
            End If
            If txt_oth_fees.Text = "" Then
                objdl.VBShowMess("Please Enter Other fee ..")

                Exit Sub
            End If
            irtn = objdl.Update_Modify_fee_data(Session("StudentId"), ddl_ren.SelectedValue, txt_tut_fees.Text, txt_oth_fees.Text, txt_Tot_fees.Text, IPAddress, Session("FullName"), Session("UserID"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn <> 0 Then
                objdl.VBShowMess("Data Successfully Updated.")
                Pnl_BankAC.Visible = False
                'student_editmode(Session("strid"))
            Else
                objdl.VBShowMess("Data is not updated  !!!")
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

 

End Class