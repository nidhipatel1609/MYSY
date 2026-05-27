Imports System.Data.SqlClient
Imports System.EventArgs
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Net.NetworkInformation
Imports System.IO


Public Class Frm_Studata_insert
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
    Dim dat As String

    Dim irtn As Long
    Dim code, retVal, flag As Int16
    Dim field_val, Msg As String
    Dim iriRetVal As New Integer
    Dim objent As New Registration
    Dim o As New studata
    Dim Percentile, dec As Decimal
    Dim percentage As Decimal
    Dim gender, category As String
    Dim marty As String
    Dim sc_st As String
    Dim ph As String
    Dim tribal As String
    Dim stream As String
    Dim mob As Long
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
    Private Sub Frm_studata_insert(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"
        'Session("Schyr") = 2017
        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582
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

    'Protected Sub ValidateDate(sender As Object, e As ServerValidateEventArgs)
    '    If Regex.IsMatch(txt_DateOfBirth.Text, "(((0|1)[1-9]|2[0-9]|3[0-1])\/(0[1-9]|1[1-2])\/((19|20)\d\d))$") Then
    '        Dim dt As DateTime
    '        e.IsValid = DateTime.TryParseExact(e.Value, "dd/MM/yyyy", New CultureInfo("en-GB"), DateTimeStyles.None, dt)
    '        If e.IsValid Then
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Valid Date.');", True)
    '        End If
    '    Else
    '        e.IsValid = False
    '    End If
    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                bind_board(ddl_board)
                bind_year(ddl_yr)
                bind_year(ddl_Ryr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                '  ddl_yr.SelectedValue = Year(Now())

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

    Public Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try
            'If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatNo2.Focus()
                Exit Sub
            End If
            strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Session("strid") = strid
            bind()
            'Else
            ''---Added 18/Jun/2014  - Standard added---'

            ''---Added 18/Jun/2014  - Standard added---'



            'If txt_stid.Text = "" Then
            '    message = "Kindly use the barcode reader device to get Student details"
            '    objdl.VBShowMess(message)
            '    Exit Sub
            'Else
            '    strid = txt_stid.Text
            '    Session("strid") = strid
            '    bind()
            'End If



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




    Public Sub bind()
        Try
            divstuinsert.Visible = True
            Panel_keybord.Enabled = False
            pnl_barcode.Enabled = False
            pnl_1.Enabled = False
            Button1.Enabled = False
            Button1.ForeColor = Drawing.Color.Gray
            btn_ok.Enabled = False
            btn_ok.ForeColor = Drawing.Color.Gray
            'Panel_keybord.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
            'pnl_barcode.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
            'pnl_1.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
            'Button1.Enabled = True



            Dim ds As New DataSet
            Dim ds3 As New DataSet


            ds3 = objdl.Check_student_data(strid)


            If ds3.Tables(0).Rows.Count > 0 Then
                'Pnl_login.Visible = False
                'Session("strid") = strid
                txt_seatNo2.Text = ds3.Tables(0).Rows(0)("seatNo").ToString
                txt_NameOfCandidate.Text = ds3.Tables(0).Rows(0)("NameOfCandidate").ToString
                gender = ds3.Tables(0).Rows(0)("Gender").ToString
                gender = gender.ToUpper.Trim
                If gender = "MALE" Then
                    ddl_gender.SelectedValue = "Male"
                ElseIf gender = "FEMALE" Then
                    ddl_gender.SelectedValue = "Female"

                End If

                txt_DateOfBirth.Text = ds3.Tables(0).Rows(0)("DateOfBirth").ToString
                txt_MobileNo.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString
                txt_EmailID.Text = ds3.Tables(0).Rows(0)("EmailID").ToString
                category = ds3.Tables(0).Rows(0)("Category").ToString
                category = category.ToUpper.Trim
                If category = "GENERAL" Then
                    ddl_cat.SelectedValue = "General"
                ElseIf category = "SC" Then
                    ddl_cat.SelectedValue = "SC"
                ElseIf category = "SEBC" Then
                    ddl_cat.SelectedValue = "SEBC"
                ElseIf category = "ST" Then
                    ddl_cat.SelectedValue = "ST"

                End If

                txt_CAdd1.Text = ds3.Tables(0).Rows(0)("CAdd1").ToString
                txt_Percentage.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
                txt_Percentile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString
                'txt_Tot_Marks.Text = ds3.Tables(0).Rows(0)("Tot_Marks").ToString
                'txt_Obtain_Marks.Text = ds3.Tables(0).Rows(0)("Obtain_Marks").ToString
                'txt_SDistID.Text = ds3.Tables(0).Rows(0)("SDistID").ToString
                'txt_STalukaID.Text = ds3.Tables(0).Rows(0)("STalukaID").ToString
                'txt_School_Name.Text = ds3.Tables(0).Rows(0)("School_Name").ToString
                'txt_School_address.Text = ds3.Tables(0).Rows(0)("School_address").ToString
                txt_Stream.Text = ds3.Tables(0).Rows(0)("Stream").ToString
                txt_passing_year.Text = ds3.Tables(0).Rows(0)("passing_year").ToString
                txt_Board.Text = ds3.Tables(0).Rows(0)("Board").ToString
                txt_Eligible.Text = ds3.Tables(0).Rows(0)("Eligible").ToString

                txt_Std.Text = ds3.Tables(0).Rows(0)("Std").ToString
                'txt_School_Dist.Text = ds3.Tables(0).Rows(0)("School_Dist").ToString
                'txt_School_Taluka.Text = ds3.Tables(0).Rows(0)("School_Taluka").ToString
                'txt_SDistIDO.Text = ds3.Tables(0).Rows(0)("SDistIDO").ToString
                'txt_STalukaIDO.Text = ds3.Tables(0).Rows(0)("STalukaIDO").ToString
                'txt_Pr_Sci.Text = ds3.Tables(0).Rows(0)("Pr_Sci").ToString

                ' btn_insert.Text = "Update"

                objdl.VBShowMess("Student already have data row in studentdata")
                btn_insert.Enabled = False
                DisableInputs(Page.Controls)
                btn_reset.Enabled = True

            Else

                'Panel_keybord.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
                'pnl_barcode.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
                'pnl_1.BackColor = Drawing.Color.FromArgb(25, Drawing.Color.LightGray)
                'Button1.Enabled = True



                txt_seatNo2.Text = txt_seatno.Text
                txt_Board.Text = ddl_board.SelectedValue
                txt_passing_year.Text = ddl_yr.SelectedItem.Text
                txt_Stream.Text = rbl_stream.SelectedValue
                txt_Eligible.Text = "Y"
                If rbl_std.SelectedValue = "H" Then
                    txt_Std.Text = "12"
                ElseIf rbl_std.SelectedValue = "S" Then
                    txt_Std.Text = "10"
                ElseIf rbl_std.SelectedValue = "D" Then
                    txt_Std.Text = "13"

                End If





                btn_insert.Enabled = True

                'ClearInputs(Page.Controls)
                btn_insert.Text = "Insert"
                ' objdl.VBShowMess("this seat")

                CalendarExtender1.SelectedDate = Convert.ToDateTime("01/01/1997")


                Exit Sub

            End If


            '------------------------------------------------------------------------------------------------'
            Session("seatno") = txt_seatNo2.Text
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


    Private Sub DisableInputs(ByVal ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Enabled = False
                DirectCast(ctrl, TextBox).Font.Bold = True
                DirectCast(ctrl, TextBox).ForeColor = Drawing.Color.Red


            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).Enabled = False
                DirectCast(ctrl, DropDownList).ForeColor = Drawing.Color.Red
            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = False
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = False
                DirectCast(ctrl, Button).ForeColor = Drawing.Color.Gray
            End If

            DisableInputs(ctrl.Controls)
        Next
        'Button1.ForeColor = Drawing.Color.White
        'Button1.Enabled = True
        btn_reset.ForeColor = Drawing.Color.White
        btn_reset.Enabled = True
    End Sub

    Private Sub ClearInputs(ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Text = String.Empty
                DirectCast(ctrl, TextBox).Enabled = True


            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).ClearSelection()
                DirectCast(ctrl, DropDownList).Enabled = True

            ElseIf TypeOf ctrl Is CheckBoxList Then


                For Each li As ListItem In DirectCast(ctrl, CheckBoxList).Items

                    li.Selected = False

                Next
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = True
            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = True


            End If

            ClearInputs(ctrl.Controls)
        Next
    End Sub

    Protected Sub validation()
        If (txt_seatNo2.Text = "") Then
            objdl.VBShowMess("Please enter Seat No..")
            txt_seatNo2.Focus()
            flag = 1
            Exit Sub
        End If

        If (txt_NameOfCandidate.Text = "") Then
            objdl.VBShowMess("Please enter Name Of candidate..")
            txt_NameOfCandidate.Focus()
            flag = 1
            Exit Sub
        End If

        'If (txt_Gender.Text = "") Then
        '    objdl.VBShowMess("Please enter Gender")
        '    txt_Gender.Focus()
        '    flag = 1
        '    Exit Sub
        'End If
        'If txt_Gender.Text.ToUpper() <> "MALE" And txt_Gender.Text.ToUpper() <> "FEMALE" Then
        '    objdl.VBShowMess("Please enter one Gender from Male/Female")
        '    txt_Gender.Focus()
        '    flag = 1
        '    Exit Sub
        'End If

        'If DateTime.TryParseExact(txt_DateOfBirth.Text, "dd/MM/yyyy", Nothing, Nothing, dat) = False Then
        '    objdl.VBShowMess("Please enter Date Of Birth in dd/MM/YYYY format..")
        '    txt_DateOfBirth.Focus()
        '    flag = 1
        '    Exit Sub
        'End If

        If (txt_MobileNo.Text.Length = 10) Then
            'objdl.VBShowMess("Please enter mobile number..")
            'txt_MobileNo.Focus()
            'flag = 1
            'Exit Sub
            If Long.TryParse(txt_MobileNo.Text, mob) = False Then
                objdl.VBShowMess("Please enter proper 10 digit mobile number or clear the field..")
                txt_Percentage.Focus()
                flag = 1
                Exit Sub
            End If
        End If


        If (txt_EmailID.Text <> "") Then
            'objdl.VBShowMess("Please enter email address..")
            'txt_EmailID.Focus()
            'flag = 1
            'Exit Sub
            Dim objValidate As New validations
            If Not objValidate.IsValidValue(8, txt_EmailID.Text, "Email ID is invalid. Please insert valid email id or clear the field", 0, 0, Me) Then
                txt_EmailID.Focus()
                flag = 1
                Exit Sub
            End If
        End If



        'If (txt_Category.Text = "") Then
        '    objdl.VBShowMess("Please enter category")
        '    txt_Category.Focus()
        '    flag = 1
        '    Exit Sub
        'End If
        'If txt_Category.Text.ToUpper() <> "GENERAL" And txt_Category.Text.ToUpper() <> "SEBC" And txt_Category.Text.ToUpper() <> "SC" And txt_Category.Text.ToUpper() <> "ST" Then
        '    objdl.VBShowMess("Please enter one category from General/SEBC/SC/ST")
        '    txt_Category.Focus()
        '    flag = 1
        '    Exit Sub
        'End If


        'If txt_CAdd1.Text = "" Then
        '    objdl.VBShowMess("Please enter address..")
        '    txt_CAdd1.Focus()
        '    flag = 1
        '    Exit Sub
        'End If

        If Decimal.TryParse(txt_Percentage.Text, dec) = False Then
            objdl.VBShowMess("Please enter percentage..")
            txt_Percentage.Focus()
            flag = 1
            Exit Sub
        End If

        If Not (0 < dec And dec < 100) Then
            objdl.VBShowMess("Please enter proper percentage..")
            txt_Percentage.Focus()
            flag = 1
            Exit Sub
        End If


        If Decimal.TryParse(txt_Percentile.Text, dec) = False Then
            objdl.VBShowMess("Please enter Percentile..")
            txt_Percentile.Focus()
            flag = 1
            Exit Sub
        End If
        If Not (0 <= dec And dec < 100) Then
            objdl.VBShowMess("Please enter proper percentile..")
            txt_Percentage.Focus()
            flag = 1
            Exit Sub
        End If


        If (txt_Stream.Text = "") Then
            objdl.VBShowMess("Please enter stream..")
            txt_Stream.Focus()
            flag = 1
            Exit Sub
        End If

        If txt_passing_year.Text = "" Then
            objdl.VBShowMess("Please enter passing year..")
            txt_passing_year.Focus()
            flag = 1
            Exit Sub
        End If

        If (txt_Board.Text = "") Then
            objdl.VBShowMess("Please enter board..")
            txt_Board.Focus()
            flag = 1
            Exit Sub
        End If

        If (txt_Eligible.Text = "") Then
            objdl.VBShowMess("Please enter eligible criteria..")
            txt_Eligible.Focus()
            flag = 1
            Exit Sub
        End If

        If Not (txt_Eligible.Text.Length = 1 And (txt_Eligible.Text.StartsWith("Y") = True Or txt_Eligible.Text.StartsWith("N") = True)) Then
            objdl.VBShowMess("Please enter Y/N for eligible criteria..")
            txt_Eligible.Focus()
            flag = 1
            Exit Sub
        End If

        If (txt_Std.Text = "") Then
            objdl.VBShowMess("Please enter std")
            txt_Std.Focus()
            flag = 1
            Exit Sub
        End If


    End Sub



    Protected Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Try
            validation()
            If flag = 1 Then
                Exit Sub
            End If

            o.StudentId = Session("strid")

            'o.seatNo = txt_seatNo2.Text
            'o.NameOfCandidate = txt_NameOfCandidate.Text
            'o.Gender = txt_Gender.Text

            'o.DateOfBirth = txt_DateOfBirth.Text
            'o.MobileNo = txt_MobileNo.Text
            'o.EmailID = txt_EmailID.Text
            'o.Category = txt_Category.Text
            'o.CAdd1 = txt_CAdd1.Text
            'o.Percentage = txt_Percentage.Text
            'o.Percentile = txt_Percentile.Text
            'o.Tot_Marks = txt_Tot_Marks.Text
            'o.Obtain_Marks = txt_Obtain_Marks.Text
            'o.SDistID = txt_SDistID.Text
            'o.STalukaID = txt_STalukaID.Text
            'o.School_Name = txt_School_Name.Text
            'o.School_address = txt_School_address.Text
            'o.Stream = txt_Stream.Text
            'o.passing_year = txt_passing_year.Text
            'o.Board = txt_Board.Text
            'o.Eligible = txt_Eligible.Text
            'o.Std = txt_Std.Text

            If txt_seatNo2.Text = "" Then
                o.seatNo = Nothing
            Else
                o.seatNo = txt_seatNo2.Text
            End If

            If txt_NameOfCandidate.Text = "" Then
                o.NameOfCandidate = Nothing
            Else
                o.NameOfCandidate = txt_NameOfCandidate.Text
            End If

            'If txt_Gender.Text = "" Then
            '    o.Gender = Nothing
            'ElseIf txt_Gender.Text.ToUpper() = "MALE" Then
            '    o.Gender = "Male"
            'ElseIf txt_Gender.Text.ToUpper() = "FEMALE" Then
            '    o.Gender = "Female"
            'End If


            If ddl_gender.Text = "" Then
                o.Gender = Nothing
            ElseIf ddl_gender.Text.ToUpper() = "MALE" Then
                o.Gender = "Male"
            ElseIf ddl_gender.Text.ToUpper() = "FEMALE" Then
                o.Gender = "Female"
            End If


            If txt_DateOfBirth.Text = "" Then
                o.DateOfBirth = Nothing
            Else
                ' DateTime.TryParseExact(txt_DateOfBirth.Text, "dd/MM/yyyy", Nothing, Nothing, dat)

                dat = txt_DateOfBirth.Text
                o.DateOfBirth = dat
            End If



            If txt_MobileNo.Text = "" Then
                o.MobileNo = Nothing
            Else
                o.MobileNo = txt_MobileNo.Text
            End If


            If txt_EmailID.Text = "" Then
                o.EmailID = Nothing
            Else
                o.EmailID = txt_EmailID.Text
            End If



            If ddl_cat.SelectedValue = "--Select--" Then
                o.Category = Nothing
            Else
                o.Category = ddl_cat.SelectedValue
            End If





            If txt_CAdd1.Text = "" Then
                o.CAdd1 = Nothing
            Else
                o.CAdd1 = txt_CAdd1.Text
            End If

            If txt_Percentage.Text = "" Then
                o.Percentage = Nothing
            Else
                o.Percentage = txt_Percentage.Text
            End If

            If txt_Percentile.Text = "" Then
                o.Percentile = Nothing
            Else
                o.Percentile = txt_Percentile.Text
            End If

            'If txt_Tot_Marks.Text = "" Then
            '    o.Tot_Marks = Nothing
            'Else
            '    o.Tot_Marks = txt_Tot_Marks.Text
            'End If

            'If txt_Obtain_Marks.Text = "" Then
            '    o.Obtain_Marks = Nothing
            'Else
            '    o.Obtain_Marks = txt_Obtain_Marks.Text
            'End If

            'If txt_SDistID.Text = "" Then
            '    o.SDistID = Nothing
            'Else
            '    o.SDistID = txt_SDistID.Text
            'End If

            'If txt_STalukaID.Text = "" Then
            '    o.STalukaID = Nothing
            'Else
            '    o.STalukaID = txt_STalukaID.Text
            'End If

            'If txt_School_Name.Text = "" Then
            '    o.School_Name = Nothing
            'Else
            '    o.School_Name = txt_School_Name.Text
            'End If

            'If txt_School_address.Text = "" Then
            '    o.School_address = Nothing
            'Else
            '    o.School_address = txt_School_address.Text
            'End If

            If txt_Stream.Text = "" Then
                o.Stream = Nothing
            Else
                o.Stream = txt_Stream.Text
            End If

            If txt_passing_year.Text = "" Then
                o.passing_year = Nothing
            Else
                o.passing_year = txt_passing_year.Text
            End If

            If txt_Board.Text = "" Then
                o.Board = Nothing
            Else
                o.Board = txt_Board.Text
            End If



            If txt_Eligible.Text = "" Then
                o.Eligible = Nothing
            Else
                o.Eligible = txt_Eligible.Text
            End If




            If txt_Std.Text = "" Then
                o.Std = Nothing
            Else
                o.Std = txt_Std.Text
            End If



            'If txt_School_Dist.Text = "" Then
            '    o.School_Dist = Nothing
            'Else
            '    o.School_Dist = txt_School_Dist.Text
            'End If


            'If txt_School_Taluka.Text = "" Then
            '    o.School_Taluka = Nothing
            'Else

            '    o.School_Taluka = txt_School_Taluka.Text
            'End If


            'o.SDistIDO = txt_SDistIDO.Text
            'o.STalukaIDO = txt_STalukaIDO.Text


            'If txt_STalukaIDO.Text = "" Then
            '    o.STalukaIDO = Nothing
            'Else

            '    o.STalukaIDO = txt_STalukaIDO.Text
            'End If

            'If txt_SDistIDO.Text = "" Then
            '    o.SDistIDO = Nothing
            'Else

            '    o.SDistIDO = txt_SDistIDO.Text
            'End If



            'If txt_Pr_Sci.Text = "" Then
            '    o.Pr_Sci = Nothing
            'Else

            '    o.Pr_Sci = txt_Pr_Sci.Text
            'End If





            If btn_insert.Text = "Insert" Then

                retVal = objdl.insert_studentdata(o, Session("UserID"), ddl_Ryr.SelectedValue)
                If retVal < 0 Then
                    Msg = "Studentdata saved successfully."
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Studentdata saved successfully.');window.location='Frm_Studata_insert.aspx';", True)
                    'objdl.VBShowMessredirect(Msg, "Frm_Studata_insert.aspx")
                    ClearInputs(Page.Controls)

                ElseIf retVal = 2627 Then
                    objdl.VBShowMess("Studentdata is already exist in the table. ")
                Else
                    Msg = "Studentdata is not saved, please try again later."
                    objdl.VBShowMess(Msg)
                End If

                'ElseIf btn_insert.Text = "Update" Then

                '    retVal = objdl.update_studentdata(o)
                '    If retVal < 0 Then
                '        Msg = "Studentdata updated successfully."
                '        objdl.VBShowMess(Msg)
                '        ClearInputs(Page.Controls)

                '    Else
                '        Msg = "Studentdata is not updated."
                '        objdl.VBShowMess(Msg)
                '    End If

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

    'Protected Sub rbl_op_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_op.SelectedIndexChanged
    '    If rbl_op.SelectedValue = "0" Then
    '        divstuinsert.Visible = True
    '        divstusel.Visible = False
    '    ElseIf rbl_op.SelectedValue = "1" Then
    '        divstuinsert.Visible = True
    '        divstusel.Visible = True



    '    End If
    'End Sub

    ''Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
    ''    If rbl_hrd.SelectedValue = 1 Then
    ''        Panel_keybord.Visible = True
    ''        pnl_barcode.Visible = False
    ''        txt_seatNo2.Focus()
    ''    Else
    ''        Panel_keybord.Visible = False
    ''        pnl_barcode.Visible = True
    ''        txt_stid.Focus()
    ''    End If
    ''End Sub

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
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try
            Dim SqlStr = "A_Bind_diploma_Board_sp"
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
    '=================== diploma  15-3-2016 ===========================

    Protected Sub btn_reset_Click(sender As Object, e As EventArgs) Handles btn_reset.Click
        'Me.Frm_studata_insert(Nothing, Nothing)
        ' ClearInputs(Page.Controls)
        Response.Redirect("Frm_Studata_insert.aspx")
        ' divstuinsert.Visible = True
    End Sub



    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Me.Frm_studata_insert(Nothing, Nothing)
        ' ClearInputs(Page.Controls)
        Response.Redirect("Frm_Studata_insert.aspx")
        ' divstuinsert.Visible = True
    End Sub
End Class