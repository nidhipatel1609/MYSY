Imports System.Data.SqlClient
Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication
Imports System.Net.NetworkInformation
Imports System.IO


Public Class Frm_Modify_Record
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



    Private Sub Frm_Modify_Record_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017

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
                bind_board(ddl_board)
                bind_year(ddl_yr)
                bind_year(ddl_Ryr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())
                pnl_barcode.Visible = True
                Pnl_data.Visible = False
                'pnl_sahay.Visible = False
                divDataModified.Visible = False
                divSelectData.Visible = False
                CalendarExtender2.Enabled = False
                TextBoxWatermarkExtender1.Enabled = False


                Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
                'lnk_sah.Visible = False
                'lnk_sahay.Visible = False
                lnk_BnkDetails.Visible = False
                ' If strupr <> 2061 And strupr <> 1271 And strupr <> 2060 And strupr <> 2075 And strupr <> 1508 And strupr <> 2329 And strupr <> 2357 And strupr <> 1450 And strupr <> 2058 Then

                'lnk_CancelReg.Visible = False
                'lnl_dob.Visible = False
                'lnk_Gndr.Visible = False
                'lnk_percentage.Visible = False
                'lnk_percentile.Visible = False
                'lnk_pr_sci.Visible = False
                'lnk_eligible.Visible = False
                'lnk_ren_eli.Visible = False

                '  End If

                'If strupr = 2058 Then
                lnk_CancelReg.Visible = True
                lnk_aadhar.Visible = True
                lnk_enroll.Visible = True
                lnk_special_remarks.Visible = True

                ' If strupr = 2058 Then
                lnk_D_eligible.Enabled = True
                'End If


                'ElseIf Session("Designation") <> "Help Desk Controller" Then
                '    Response.Redirect("Frm_Admin.aspx")
            End If

            'If Session("field_val") = "Eligible" Then
            '    tr_eli.Visible = True
            'Else
            '    tr_eli.Visible = False

            'End If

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
                    Session("strid") = strid
                    Session("StudentId") = strid
                    bind()
                Else
                    objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                    strid = ""

                    txt_stid.Text = ""
                    txt_stid.Focus()
                    pnl_grid.Visible = False
                    divDataModified.Visible = False
                    divSelectData.Visible = False
                    Exit Sub
                End If

            Else

                If txt_stid.Text = "" Then
                    message = "Kindly use the barcode reader device to get Student details"
                    objdl.VBShowMess(message)
                    Exit Sub
                Else
                    strid = txt_stid.Text
                    Session("strid") = strid
                    Session("StudentId") = strid
                    bind()
                    'pnl_modify_data.Visible = True
                    'pnl_grid.Visible = True
                    'bind()

                End If



            End If
            'Pnl_BankAC.Visible = False
            'Pnl_data.Visible = False
            'pnl_sahay.Visible = False

            'pnl_grid.Visible = True
            'grv_data.Visible = True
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
            ds3 = objdl.Find_update_date(Session("strid"))
            dsCheck = objdl.Find_StudentLogin_data(Session("strid"))

            If dsCheck.Tables(0).Rows.Count = 0 Then
                'lnk_CancelReg.Enabled = False
                lnl_mob.Enabled = False
                lnk_Caste.Enabled = False
                lnk_martyr.Enabled = False
                lnk_PH.Enabled = False
                lnk_Tribal.Enabled = False
            Else
                'lnk_CancelReg.Enabled = True
                lnl_mob.Enabled = True
                lnk_Caste.Enabled = True
                lnk_martyr.Enabled = True
                lnk_PH.Enabled = True
                lnk_Tribal.Enabled = True
            End If

            If ds3.Tables(0).Rows.Count > 0 Then
                divSelectData.Visible = True
                divDataModified.Visible = True
                pnl_grid.Visible = True




                grv_data.Visible = True
                grv_data.DataSource = ds3.Tables(0)
                grv_data.DataBind()
                grv_data.HeaderRow.Cells(4).Visible = False
                grv_data.Rows(0).Cells(4).Visible = False
                grv_data.HeaderRow.Cells(5).Visible = False
                grv_data.Rows(0).Cells(5).Visible = False
                grv_data.HeaderRow.Cells(6).Visible = False
                grv_data.Rows(0).Cells(6).Visible = False
                grv_data.HeaderRow.Cells(7).Visible = False
                grv_data.Rows(0).Cells(7).Visible = False

                '--- Check NULL Value for rows in Dataset
                'If (ds3.Tables(0).Rows(0).IsNull("DateOfBirth")) Then
                '    lnl_dob.Enabled = False
                'End If
                'If (ds3.Tables(0).Rows(0).IsNull("Gender")) Then
                '    lnk_Gndr.Enabled = False
                'End If
                If (ds3.Tables(0).Rows(0).IsNull("MobNo")) Then
                    lnl_mob.Enabled = False
                End If
                If (ds3.Tables(0).Rows(0).IsNull("Martyr")) Then
                    lnk_martyr.Enabled = False
                End If

                If (ds3.Tables(0).Rows(0).IsNull("cast_Sc_St")) Then
                    lnk_Caste.Enabled = False
                End If

                If (ds3.Tables(0).Rows(0).IsNull("PH")) Then
                    lnk_PH.Enabled = False
                End If

                If (ds3.Tables(0).Rows(0).IsNull("<50 LR")) Then
                    lnk_Tribal.Enabled = False
                End If

                If (ds3.Tables(2).Rows.Count <> 0) Then


                    If (ds3.Tables(2).Rows(0)("phase_id").ToString <> 0) Then


                        lnl_dob.Enabled = True
                        lnk_aadhar.Enabled = True
                        lnk_Gndr.Enabled = True
                        lnk_percentage.Enabled = True
                        lnk_percentile.Enabled = True
                        lnk_pr_sci.Enabled = True
                        lnk_eligible.Enabled = True
                        lnk_D_eligible.Enabled = True
                        Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
                        If strupr = 2058 Then
                            lnk_D_eligible.Enabled = True
                        End If

                        lnk_schyear.Enabled = True
                        lnk_CancelReg.Enabled = True

                        'lnl_dob.Enabled = False
                        'lnk_aadhar.Enabled = False
                        'lnk_Gndr.Enabled = False
                        'lnk_percentage.Enabled = False
                        'lnk_percentile.Enabled = False
                        'lnk_pr_sci.Enabled = False
                        'lnk_eligible.Enabled = False
                        'lnk_D_eligible.Enabled = False

                        'lnk_schyear.Enabled = False
                        'lnk_CancelReg.Enabled = False

                        'message = "Fresh year payment has been done. So you can not access Date of birth/Aadhaar no/Gender/percentage/percentile/Science percentile/Eligible/Delayed eligible/scholarship year/Cancel registration."
                        'objdl.VBShowMess(message)

                    Else

                        lnl_dob.Enabled = True
                        lnk_aadhar.Enabled = True
                        lnk_Gndr.Enabled = True
                        lnk_percentage.Enabled = True
                        lnk_percentile.Enabled = True
                        lnk_pr_sci.Enabled = True
                        lnk_eligible.Enabled = True
                        lnk_D_eligible.Enabled = True
                        Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
                        If strupr = 2058 Then
                            lnk_D_eligible.Enabled = True
                        End If

                        lnk_schyear.Enabled = True
                        lnk_CancelReg.Enabled = True


                    End If
                Else

                    lnl_dob.Enabled = True
                    lnk_aadhar.Enabled = True
                    lnk_Gndr.Enabled = True
                    lnk_percentage.Enabled = True
                    lnk_percentile.Enabled = True
                    lnk_pr_sci.Enabled = True
                    lnk_eligible.Enabled = True
                    lnk_D_eligible.Enabled = True
                    Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
                    If strupr = 2058 Then
                        lnk_D_eligible.Enabled = True
                    End If

                    lnk_schyear.Enabled = True
                    lnk_CancelReg.Enabled = True
                End If

                'txt_tut.Text = ds3.Tables(1).Rows(0)("tut").ToString
                'txt_host.Text = ds3.Tables(1).Rows(0)("hos").ToString
                'txt_book.Text = ds3.Tables(1).Rows(0)("boo").ToString
                '--- Check NULL Value for rows in Dataset
            Else
                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                txt_stid.Text = ""
                txt_stid.Focus()
                pnl_grid.Visible = False
                divDataModified.Visible = False
                divSelectData.Visible = False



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

    Protected Sub lnl_dob_Click(sender As Object, e As EventArgs) Handles lnl_dob.Click
        Try
            CalendarExtender2.Enabled = True
            TextBoxWatermarkExtender1.Enabled = True

            lbl_Field.Visible = True
            lbl_New_Field.Visible = True
            btn_Modify.Visible = True
            txt_data.Visible = True
            txt_data.Focus()

            lbl_data.Text = grv_data.Rows(0).Cells(2).Text
            Pnl_data.Visible = True
            lbl_Field.Text = "Old Date of Birth:"
            lbl_New_Field.Text = "Enter New Date of Birth:"
            Session("field_val") = "DateOfBirth"
            Session("code") = 1

            '  Pnl_BankAC.Visible = False
            pnl_ren.Visible = False
            '  pnl_sahay.Visible = False
            ' End If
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


    Protected Sub btn_Modify_Click(sender As Object, e As EventArgs) Handles btn_Modify.Click
        'Try
        '---10/OCT/2014
        txt_data.Text = UCase(txt_data.Text)



        If Session("code") = 1 Then
            CalendarExtender2.Enabled = True
            TextBoxWatermarkExtender1.Enabled = True

            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Date Of Birth")
                txt_data.Focus()
                Exit Sub

            End If
        ElseIf Session("code") = 2 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Change Gender")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "MALE" Or txt_data.Text = "FEMALE" Then

                Else
                    objdl.VBShowMess("Only MALE/FEMALE is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        ElseIf Session("code") = 3 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Martyr Tag - Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If CChar(txt_data.Text) = "Y" Or CChar(txt_data.Text) = "N" Then
                    'objdl.VBShowMess("Martyr Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        ElseIf Session("code") = 4 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Mobile No.")
                txt_data.Focus()
                Exit Sub
            Else

                If Len(txt_data.Text) < 10 Then
                    objdl.VBShowMess("Enter 10 Digit Mobile Number")
                    Exit Sub
                End If
                If Not Val.IsValidValue(7, txt_data.Text, "Enter Numeric Value Only", 0, 10, Me) Then
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf Session("code") = 19 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter enroll No.")
                txt_data.Focus()
                Exit Sub
            Else

                'If Len(txt_data.Text) < 10 Then
                '    objdl.VBShowMess("Enter 10 Digit Mobile Number")
                '    Exit Sub
                'End If
                'If Not Val.IsValidValue(7, txt_data.Text, "Enter Numeric Value Only", 0, 10, Me) Then
                '    txt_data.Text = ""
                '    txt_data.Focus()
                '    Exit Sub
                'End If

            End If

        ElseIf Session("code") = 5 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else

                If CChar(txt_data.Text) = "Y" Or CChar(txt_data.Text) = "N" Then
                    ' objdl.VBShowMess("Caste Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf Session("code") = 6 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else

                If txt_data.Text = "Y" Or txt_data.Text = "N" Then
                    ' objdl.VBShowMess("PH Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        ElseIf Session("code") = 18 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "Y" Then
                    'objdl.VBShowMess("You are from Tribal Taluka")
                ElseIf txt_data.Text = "N" Then
                    ' objdl.VBShowMess("You are not from Tribal Taluka")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf Session("code") = 7 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "Y" Then
                    'objdl.VBShowMess("You are from Tribal Taluka")
                ElseIf txt_data.Text = "N" Then
                    ' objdl.VBShowMess("You are not from Tribal Taluka")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

            '===================== Aashish 10/12/2015==============================
        ElseIf Session("code") = 10 Then
            If IsNumeric(txt_data.Text) Then
                'objdl.VBShowMess("It is number ")
                Dim words As String() = txt_data.Text.Split(New Char() {"."c})
                If words(0).Length > 2 Then
                    objdl.VBShowMess("Enter proper percentage figure")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub

                End If

            Else

                objdl.VBShowMess("Only Number is allowed")
                txt_data.Text = ""
                txt_data.Focus()
            End If
        ElseIf Session("code") = 11 Then
            If IsNumeric(txt_data.Text) Then
                'objdl.VBShowMess("It is number ")
                Dim words As String() = txt_data.Text.Split(New Char() {"."c})
                If words(0).Length > 2 Then
                    objdl.VBShowMess("Enter proper percentile figure")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub

                End If

            Else

                objdl.VBShowMess("Only Number is allowed")
                txt_data.Text = ""
                txt_data.Focus()
            End If
        ElseIf Session("code") = 13 Then
            If IsNumeric(txt_data.Text) Then
                'objdl.VBShowMess("It is number ")
                Dim words As String() = txt_data.Text.Split(New Char() {"."c})
                If words(0).Length > 2 Then
                    objdl.VBShowMess("Enter proper Science percentile figure")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub

                End If

            Else

                objdl.VBShowMess("Only Number is allowed")
                txt_data.Text = ""
                txt_data.Focus()
            End If

        ElseIf Session("code") = 12 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "Y" Then
                    'objdl.VBShowMess("You are from Tribal Taluka")
                ElseIf txt_data.Text = "N" Then
                    ' objdl.VBShowMess("You are not from Tribal Taluka")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
            'If txt_data.Text = "" Then
            '    objdl.VBShowMess("Enter Y/N")
            '    txt_data.Focus()
            '    Exit Sub
            'Else
            '    If txt_data.Text = "Y" Then
            '        'objdl.VBShowMess("You are from Tribal Taluka")
            '    ElseIf txt_data.Text = "N" Then
            '        ' objdl.VBShowMess("You are not from Tribal Taluka")
            '    Else
            '        objdl.VBShowMess("Only Y/N is allowed")
            '        txt_data.Text = ""
            '        txt_data.Focus()
            '        Exit Sub
            '    End If

            'End If



            '=====================10/12/2015==============================
        ElseIf Session("code") = 17 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Scholarship Year")
                txt_data.Focus()
                Exit Sub
            Else

                If Len(txt_data.Text) <> 4 Then
                    objdl.VBShowMess("Enter 4 digit Year.")
                    Exit Sub
                End If
                If Not Val.IsValidValue(7, txt_data.Text, "Enter Numeric Value Only", 0, 10, Me) Then
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        End If

        Dim old_val As String = lbl_data.Text.ToString()
        Dim new_val As String = txt_data.Text.ToString()
        code = Session("code")
        field_val = Session("field_val")

        If code = 1 Or code = 2 Or code = 4 Then   'birthdate,gende,mobileno changes
            irtn = objdl.Update_Modify_data(Session("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code, IPAddress, ddl_Ryr.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn > 0 Then
                objdl.VBShowMess("Data Successfully Updated.")
                lbl_data.Text = ""
                txt_data.Text = ""
                bind()

                txt_seatno.Focus()
                lbl_Field.Visible = False
                lbl_New_Field.Visible = False
                btn_Modify.Visible = False
                txt_data.Visible = False
            Else
                objdl.VBShowMess("Data is not updated  !!!")
                txt_data.Text = ""
            End If

        ElseIf (code = 12) Then
            irtn = objdl.Update_Modify_data(Session("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code, IPAddress, ddl_Ryr.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            objdl.VBShowMess("Data Successfully Updated.")
            lbl_data.Text = ""
            txt_data.Text = ""
            bind()
            tr_eli.Visible = False
            txt_seatno.Focus()
            lbl_Field.Visible = False
            lbl_New_Field.Visible = False
            btn_Modify.Visible = False
            txt_data.Visible = False
        Else

            Dim ds As New DataSet
            ds = objdl.Find_update_date(Session("strid"))
            'Percentile = If(IsDBNull(Row("Percentile")) OrElse Row("Percentile").ToString() = "", 0D, CDec(Row("Percentile")))
            'percentage = If(IsDBNull(ds.Tables(0).Rows(0)("Percentage")), "", ds.Tables(0).Rows(0)("Percentage").ToString())
            'gender = If(IsDBNull(ds.Tables(0).Rows(0)("gender")), "", ds.Tables(0).Rows(0)("gender").ToString().Trim())
            'marty = If(IsDBNull(ds.Tables(0).Rows(0)("Martyr")), "", ds.Tables(0).Rows(0)("Martyr").ToString())
            'sc_st = If(IsDBNull(ds.Tables(0).Rows(0)("cast_Sc_St")), "", ds.Tables(0).Rows(0)("cast_Sc_St").ToString())
            'ph = If(IsDBNull(ds.Tables(0).Rows(0)("PH")), "", ds.Tables(0).Rows(0)("PH").ToString().Trim())
            'tribal = If(IsDBNull(ds.Tables(0).Rows(0)("<50 LR")), "", ds.Tables(0).Rows(0)("<50 LR").ToString().Trim())
            'stream = If(IsDBNull(ds.Tables(0).Rows(0)("stream")), "", ds.Tables(0).Rows(0)("stream").ToString().Trim())

            Dim row As DataRow = ds.Tables(0).Rows(0)

            'Dim PercentileDec As Decimal = 0D
            Percentile = If(IsDBNull(row("Percentile")) OrElse row("Percentile").ToString() = "", 0D, CDec(row("Percentile")))
            'Percentile = If(IsDBNull(Row("Percentile")), "", Row("Percentile").ToString())
            percentage = If(IsDBNull(Row("Percentage")), "", Row("Percentage").ToString())
            gender = If(IsDBNull(Row("gender")), "", Row("gender").ToString().Trim())
            marty = If(IsDBNull(Row("Martyr")), "", Row("Martyr").ToString())
            sc_st = If(IsDBNull(Row("cast_Sc_St")), "", Row("cast_Sc_St").ToString())
            ph = If(IsDBNull(Row("PH")), "", Row("PH").ToString().Trim())
            tribal = If(IsDBNull(Row("<50 LR")), "", Row("<50 LR").ToString().Trim())
            stream = If(IsDBNull(Row("stream")), "", Row("stream").ToString().Trim())



            irtn = objdl.Update_Modify_data(Session("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code, IPAddress, ddl_Ryr.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn >= 0 Then
                objdl.VBShowMess("Data Successfully Updated.")
                lbl_data.Text = ""
                txt_data.Text = ""
                bind()
                tr_eli.Visible = False
                txt_seatno.Focus()
                lbl_Field.Visible = False
                lbl_New_Field.Visible = False
                btn_Modify.Visible = False
                txt_data.Visible = False
            Else
                objdl.VBShowMess("Data is not updated  !!!")
                txt_data.Text = ""
            End If

            Dim count_tag As Integer = 0
            If ds.Tables(0).Rows(0)("Martyr").ToString = "Y" Then
                count_tag += 1
            End If
            If ds.Tables(0).Rows(0)("<50 LR").ToString = "Y" And ds.Tables(0).Rows(0)("Gender").ToString = "FEMALE" Then
                count_tag += 1
            End If
            If ds.Tables(0).Rows(0)("Cast_SC_ST").ToString = "Y" Then
                count_tag += 1
            End If
            If ds.Tables(0).Rows(0)("PH").ToString = "Y" Then
                count_tag += 1
            End If
            If count_tag > 1 Then
                If ((marty = "Y" And percentage >= 75) Or (tribal = "Y" And LCase(gender) = "female" And percentage >= 75) And code = 7 Or code = 3) Then


                    irtn = objdl.Update_Modify_data(Session("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code, IPAddress, ddl_Ryr.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                    If irtn > 0 Then
                        objdl.VBShowMess("Data Successfully Updated.")
                        lbl_data.Text = ""
                        txt_data.Text = ""
                        bind()

                        txt_seatno.Focus()
                        lbl_Field.Visible = False
                        lbl_New_Field.Visible = False
                        btn_Modify.Visible = False
                        txt_data.Visible = False
                    Else
                        objdl.VBShowMess("Data is not updated  !!!")
                        txt_data.Text = ""
                    End If
                ElseIf ((sc_st = "Y" Or ph = "Y") And (Percentile >= 94 And stream = "General")) Or ((sc_st = "Y" Or ph = "Y") And (Percentile >= 91 And stream = "Science") And code = 6 Or code = 5) Then

                    irtn = objdl.Update_Modify_data(Session("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code, IPAddress, ddl_Ryr.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                    If irtn > 0 Then
                        objdl.VBShowMess("Data Successfully Updated.")
                        lbl_data.Text = ""
                        txt_data.Text = ""
                        bind()

                        txt_seatno.Focus()
                        lbl_Field.Visible = False
                        lbl_New_Field.Visible = False
                        btn_Modify.Visible = False
                        txt_data.Visible = False

                    Else
                        objdl.VBShowMess("Data is not updated  !!!")
                        txt_data.Text = ""
                    End If
                Else
                    objdl.VBShowMess("You can not change this tag...your condition is not full fill CANCEL registration...")
                End If

            Else
                objdl.VBShowMess("You can not change this tag...")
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
        'Dim conn As New SqlConnection
        'If Content.State = ConnectionState.Open Then
        '    conn.Close()
        'End If
        'GC.Collect()
        'End Try
    End Sub

    Protected Sub lnk_Gndr_Click(sender As Object, e As EventArgs) Handles lnk_Gndr.Click
        Try
            'divDataModified.Visible = True
            CalendarExtender2.Enabled = False
            TextBoxWatermarkExtender1.Enabled = False

            lbl_Field.Visible = True
            lbl_New_Field.Visible = True
            btn_Modify.Visible = True
            txt_data.Visible = True

            lbl_data.Text = grv_data.Rows(0).Cells(3).Text
            Pnl_data.Visible = True
            lbl_Field.Text = "Old Gender:"
            lbl_New_Field.Text = "Enter New Gender"
            Session("field_val") = "Gender"
            Session("code") = 2
            '  Pnl_BankAC.Visible = False
            pnl_ren.Visible = False
            '  pnl_sahay.Visible = False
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

    Protected Sub lnk_martyr_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_martyr.Click
        Try
            'divDataModified.Visible = True
            CalendarExtender2.Enabled = False
            TextBoxWatermarkExtender1.Enabled = False

            lbl_Field.Visible = True
            lbl_New_Field.Visible = True
            btn_Modify.Visible = True
            txt_data.Visible = True

            lbl_data.Text = grv_data.Rows(0).Cells(4).Text
            Pnl_data.Visible = True
            lbl_Field.Text = "Old Martyr Tag:"
            lbl_New_Field.Text = "New Martyr Tag"
            Session("field_val") = "Martyr_Tag"
            Session("code") = 3
            '  Pnl_BankAC.Visible = False
            pnl_ren.Visible = False
            ' pnl_sahay.Visible = False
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

    Protected Sub lnk_CancelReg_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_CancelReg.Click
        Try
            CalendarExtender2.Enabled = False
            TextBoxWatermarkExtender1.Enabled = False

            If hdn_txt.Value = "Yes" Then

                Session("field_val") = "Cancel"
                Session("code") = 15
                code = Session("code")
                field_val = Session("field_val")

                irtn = objdl.Cancel_Registration(Session("strid"), field_val, "Registration_canceled", "", Session("UserID"), Session("FullName"), code, IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If irtn > 0 Then
                    message = "Registration is Cancelled"
                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)
                    divDataModified.Visible = False
                    divSelectData.Visible = False
                    grv_data.Visible = False
                    pnl_grid.Visible = False
                    txt_seatno.Text = ""
                    txt_stid.Text = ""
                    txt_seatno.Focus()
                Else
                    message = "There is some problem, So registration is NOT cancelled.."
                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)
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

    Protected Sub lnk_Back_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_Back.Click
        pnl_grid.Visible = False
        divDataModified.Visible = False
        divSelectData.Visible = False
        txt_stid.Text = ""
        txt_stid.Focus()
    End Sub

    Protected Sub lnl_mob_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnl_mob.Click

        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(8).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old Mobile No:"
        lbl_New_Field.Text = "New Mobile No:"
        Session("field_val") = "MobNo"
        Session("code") = 4
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_Caste_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_Caste.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(6).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Caste Sc/ST ?:"
        lbl_New_Field.Text = "New Caste-SC/ST ?:"
        Session("field_val") = "cast_Sc_St"
        Session("code") = 5
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '   pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_PH_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_PH.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(7).Text
        ' Pnl_data.Visible = True
        lbl_Field.Text = "Old PH:"
        lbl_New_Field.Text = "New PH?:"
        Session("field_val") = "PH"
        Session("code") = 6
        ' Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_Tribal_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_Tribal.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(5).Text
        '  Pnl_data.Visible = True
        lbl_Field.Text = "From Tribal Taluka?:"
        lbl_New_Field.Text = "Change- From Tribal Taluka?:"
        Session("field_val") = "Tribal_area"
        Session("code") = 7
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False


    End Sub
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Protected Sub lnk_BnkDetails_Click(sender As Object, e As EventArgs) Handles lnk_BnkDetails.Click
        'Pnl_BankAC.Visible = True
        'Pnl_data.Visible = False
        'pnl_sahay.Visible = False
        'pnl_ren.Visible = False
        'Bind_BankAC()
        'student_editmode(Session("strid"))
    End Sub
    'Private Sub Bind_BankAC()
    '    BindState()
    '    BindDistrict(DDLState.SelectedValue)
    '    'BindBank()
    '    'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    'End Sub
    'Private Sub BindState()
    '    DDLState.DataSource = objdl.GET_State()
    '    DDLState.DataTextField = "State"
    '    DDLState.DataValueField = "Code"
    '    DDLState.DataBind()

    '    DDLState.SelectedValue = 24
    'End Sub
    'Private Sub BindDistrict(ByVal StateId As Int16)
    '    DDLDistrict.DataSource = objdl.get_District(StateId)
    '    DDLDistrict.DataTextField = "Dist_NM"
    '    DDLDistrict.DataValueField = "Dist_CD"
    '    DDLDistrict.DataBind()
    'End Sub

    'Private Sub BindBank()
    '    DDLBank.DataSource = objdl.get_Bank()
    '    DDLBank.DataTextField = "Bank_NM"
    '    DDLBank.DataValueField = "Bank_CD"
    '    DDLBank.DataBind()
    'End Sub
    'Private Sub bindbranch(ByVal Dist As Int16, ByVal Bank As String)
    '    DDLBranch.DataSource = objdl.Get_Branch(Dist, Bank)
    '    DDLBranch.DataTextField = "Bank_NM"
    '    DDLBranch.DataValueField = "ID"
    '    DDLBranch.DataBind()

    'End Sub
    'Public Sub student_editmode(ByVal stid As String)

    '    ds_edit = objdl.Student_Editdata(stid)
    '    If ds_edit.Tables(0).Rows.Count > 0 Then

    '        DDLState.ForeColor = Drawing.Color.Black
    '        DDLDistrict.ForeColor = Drawing.Color.Black
    '        'DDLBank.ForeColor = Drawing.Color.Black
    '        'DDLBranch.ForeColor = Drawing.Color.Black
    '        'lbl_ifsc.ForeColor = Drawing.Color.Black

    '        DDLState.SelectedValue = ds_edit.Tables(0).Rows(0)("STATE_CD").ToString()
    '        BindDistrict(DDLState.SelectedValue)
    '        DDLDistrict.SelectedValue = ds_edit.Tables(0).Rows(0)("DISTRICT_CD").ToString()
    '        DDLState.SelectedValue = ds_edit.Tables(0).Rows(0)("STATE_CD").ToString()
    '        BindDistrict(DDLState.SelectedValue)
    '        DDLDistrict.SelectedValue = ds_edit.Tables(0).Rows(0)("Bank_district").ToString()
    '        TxtBankAC.Text = ds_edit.Tables(0).Rows(0)("Bank_AC").ToString()
    '        Txt_bank.Text = ds_edit.Tables(0).Rows(0)("Bank_name").ToString()
    '        txt_branch.Text = ds_edit.Tables(0).Rows(0)("Branch_name").ToString()
    '        txt_ifsc.Text = ds_edit.Tables(0).Rows(0)("Bank_ifsc_code").ToString()
    '        Session("BankAC") = ds_edit.Tables(0).Rows(0)("Bank_AC").ToString()



    '    End If
    'End Sub






    'Protected Sub DDLState_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLState.SelectedIndexChanged
    '    'BindDistrict(DDLState.SelectedValue)
    '    'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue

    '    DDLDistrict.Items.Clear()
    '    BindDistrict(DDLState.SelectedValue)
    '    DDLDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
    '    DDLDistrict.SelectedValue = 0

    '    'DDLBank.Items.Clear()
    '    'DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
    '    'DDLBank.SelectedValue = 0

    '    'DDLBranch.Items.Clear()
    '    'DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
    '    'DDLBranch.SelectedValue = 0


    '    'If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
    '    'Else
    '    '    ifsc.Visible = False
    '    'End If
    '    '================================= Aashish 03/09/2014============================================================
    '    DDLDistrict.Focus()

    'End Sub

    'Protected Sub DDLDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLDistrict.SelectedIndexChanged
    '    'commented for testing porpose for testing and change in requirement
    '    ' bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    '    '================================= Aashish 03/09/2014============================================================
    '    DDLBank.Items.Clear()
    '    BindBank()


    '    DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
    '    DDLBank.SelectedValue = 0

    '    DDLBranch.Items.Clear()
    '    DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
    '    DDLBranch.SelectedValue = 0

    '    If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
    '    Else
    '        ifsc.Visible = False
    '    End If

    '    DDLBank.Focus()
    '    '================================= Aashish 03/09/2014============================================================
    'End Sub

    'Protected Sub DDLBank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBank.SelectedIndexChanged
    '    'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    '    '================================= Aashish 03/09/2014============================================================
    '    DDLBranch.Items.Clear()
    '    bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)

    '    DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
    '    DDLBranch.SelectedValue = 0
    '    If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
    '    Else
    '        ifsc.Visible = False
    '    End If
    '    '================================= Aashish 03/09/2014============================================================

    '    DDLBranch.Focus()

    'End Sub

    'Protected Sub btn_bank_modify_Click(sender As Object, e As EventArgs) Handles btn_bank_modify.Click
    '    If DDLState.SelectedItem.Text = "--Select--" Then
    '        objdl.VBShowMess("Please Select Bank State..")
    '        DDLState.Focus()

    '        Exit Sub
    '    End If

    '    If DDLDistrict.SelectedItem.Text = "--Select District--" Then
    '        objdl.VBShowMess("Please Select Bank District..")
    '        DDLDistrict.Focus()

    '        Exit Sub
    '    End If

    '    If Txt_bank.Text = "" Then

    '        objdl.VBShowMess("Please enter bank name")
    '        Txt_bank.Focus()

    '        Exit Sub
    '    End If

    '    If txt_branch.Text = "" Then

    '        objdl.VBShowMess("Please enter branch name")
    '        txt_branch.Focus()

    '        Exit Sub
    '    End If


    '    If txt_ifsc.Text = "" Then

    '        objdl.VBShowMess("Please enter bank IFS code")
    '        txt_ifsc.Focus()

    '        Exit Sub
    '    End If

    '    '=============================================================== Aashish 09/04/2015=================
    '    If DDLState.SelectedItem.Text = "--Select--" Then
    '        objdl.VBShowMess("Please Select Bank State..")
    '        DDLState.Focus()

    '        Exit Sub
    '    End If
    '    If DDLDistrict.SelectedItem.Text = "--Select District--" Then
    '        objdl.VBShowMess("Please Select Bank District..")
    '        DDLDistrict.Focus()

    '        Exit Sub
    '    End If

    '    If Txt_bank.Text = "" Then

    '        objdl.VBShowMess("Please enter bank name")
    '        Txt_bank.Focus()

    '        Exit Sub
    '    End If

    '    If txt_branch.Text = "" Then

    '        objdl.VBShowMess("Please enter branch name")
    '        txt_branch.Focus()

    '        Exit Sub
    '    End If

    '    Dim ifsc As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[A-Za-z]{4}0[A-Z0-9a-z]{6}$")
    '    Dim match3 As Match = ifsc.Match(txt_ifsc.Text)

    '    If match3.Success Then

    '    Else
    '        objdl.VBShowMess("Please enter proper 11 digit Bank IFS code")
    '        txt_ifsc.Focus()

    '        Exit Sub
    '    End If


    '    If txt_ifsc.Text = "" Then

    '        objdl.VBShowMess("Please enter bank IFS code")
    '        txt_ifsc.Focus()

    '        Exit Sub
    '    End If
    '    If Len(Trim(TxtBankAC.Text)) < 4 Then
    '        objdl.VBShowMess("Please Enter Proper Bank Account Number ")
    '        TxtBankAC.Focus()


    '        Exit Sub
    '    End If

    '    'objent.Bank_AC = TxtBankAC.Text
    '    'objent.Bank_name = Txt_bank.Text
    '    'objent.Branch_name = txt_branch.Text
    '    'objent.Bank_ifsc_code = txt_ifsc.Text
    '    'objent.Bank_district = DDLDistrict.SelectedItem.Text

    '    'objent.STATE_CD = DDLState.SelectedValue

    '    irtn = objdl.Update_Modify_bank_data(Session("strid"), Session("field_val"), Session("BankAC"), TxtBankAC.Text, Session("UserID"), Session("FullName"), Session("code"), IPAddress, ddl_Ryr.SelectedValue)
    '    If irtn > 0 Then
    '        objdl.VBShowMess("Data Successfully Updated.")
    '        Pnl_BankAC.Visible = False
    '        'student_editmode(Session("strid"))
    '    Else
    '        objdl.VBShowMess("Data is not updated  !!!")
    '    End If


    'End Sub
    'Public Sub modify_acNo()

    '    irtn = objdl.Update_Modify_data(Session("strid"), Session("field_val"), Session("BankAC"), TxtBankAC.Text, Session("UserID"), Session("FullName"), Session("code"), IPAddress, ddl_Ryr.SelectedValue)
    '    If irtn > 0 Then
    '        objdl.VBShowMess("Data Successfully Updated.")
    '        Pnl_BankAC.Visible = False
    '        'student_editmode(Session("strid"))
    '    Else
    '        objdl.VBShowMess("Data is not updated  !!!")
    '    End If
    'End Sub
    'Public Sub modify_branch()

    '    irtn = objdl.Update_Modify_data(Session("strid"), Session("field_val"), Session("branch_id"), DDLBranch.SelectedValue, Session("UserID"), Session("FullName"), Session("code"), IPAddress, ddl_Ryr.SelectedValue)
    '    If irtn > 0 Then
    '        objdl.VBShowMess("Data Successfully Updated.")
    '        Pnl_BankAC.Visible = False
    '        'student_editmode(Session("strid"))
    '    Else
    '        objdl.VBShowMess("Data is not updated  !!!")
    '    End If
    'End Sub

    Protected Sub lnk_admission_Click(sender As Object, e As EventArgs) Handles lnk_admission.Click
        Session("StudentId") = Session("strid")
        Response.Redirect("Frm_Update_Adm_Details.aspx")
    End Sub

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
            bind_board(ddl_board)
            '===================04 oct 2015===================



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

    Protected Sub lnk_persentage_Click(sender As Object, e As EventArgs) Handles lnk_percentage.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(9).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old Percentage:"
        lbl_New_Field.Text = "Enter New Percentage:"
        Session("field_val") = "Percentage"
        Session("code") = 10
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_percentile_Click(sender As Object, e As EventArgs) Handles lnk_percentile.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(10).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old Percentile:"
        lbl_New_Field.Text = "Enter New Percentile:"
        Session("field_val") = "Percentile"
        Session("code") = 11
        '    Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '   pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_eligible_Click(sender As Object, e As EventArgs) Handles lnk_eligible.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(12).Text
        Pnl_data.Visible = True


        lbl_Field.Text = "Old Eligible Status:"
        lbl_New_Field.Text = "Enter New Eligible Status:"


        Session("field_val") = "Eligible"
        Session("code") = 12
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
        tr_eli.Visible = True

    End Sub
    Protected Sub lnk_neet_Click(sender As Object, e As EventArgs) Handles lnk_neet.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True
        ' tr_eli.Visible = False
        lbl_data.Text = grv_data.Rows(0).Cells(23).Text
        Pnl_data.Visible = True


        lbl_Field.Text = "Old NEET Eligible Status:"
        lbl_New_Field.Text = "Enter New NEET Eligible Status:"


        Session("field_val") = "neet_eli"
        Session("code") = 21
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
        'tr_eli.Visible = True
    End Sub


    'Protected Sub DDLBranch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBranch.SelectedIndexChanged
    '    If (DDLBank.SelectedItem.Text <> "--Select--" And DDLDistrict.SelectedItem.Text <> "--Select--" And DDLBranch.SelectedItem.Text <> "--Select--") Then
    '        ifsc.Visible = True
    '        Dim ifscdta As DataSet
    '        ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
    '        lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
    '    Else
    '        ifsc.Visible = False

    '    End If

    '    TxtBankAC.Focus()

    'End Sub

    'Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
    '    Dim ifscdta As DataSet
    '    ifscdta = objdl.get_Bank_by_ifsc(txt_ifs.Text)
    '    If ifscdta.Tables(0).Rows.Count > 0 Then

    '        DDLState.SelectedValue = ifscdta.Tables(0).Rows(0)("STATE_CD").ToString()
    '        DDLState.ForeColor = Drawing.Color.Red
    '        BindDistrict(DDLState.SelectedValue)
    '        DDLDistrict.ForeColor = Drawing.Color.Red
    '        DDLDistrict.SelectedValue = ifscdta.Tables(0).Rows(0)("DISTRICT_CD").ToString()
    '        'BindBank()
    '        'DDLBank.ForeColor = Drawing.Color.Red
    '        'DDLBank.SelectedValue = ifscdta.Tables(0).Rows(0)("BANK_CD").ToString()
    '        'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
    '        'DDLBranch.ForeColor = Drawing.Color.Red
    '        'DDLBranch.SelectedValue = ifscdta.Tables(0).Rows(0)("ID").ToString()
    '        ' Session("branch_id") = DDLBranch.SelectedValue

    '        'lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
    '        'lbl_ifsc.ForeColor = Drawing.Color.Red

    '    Else
    '        SqlStr = "No branch data having IFS Code =" + txt_ifs.Text + " !!!"
    '        objdl.VBShowMess(SqlStr)

    '        student_editmode(Session("strid"))


    '    End If

    'End Sub



    Protected Sub lnk_pr_sci_Click(sender As Object, e As EventArgs) Handles lnk_pr_sci.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(13).Text

        Pnl_data.Visible = True
        lbl_Field.Text = "Old Science Percentile:"
        lbl_New_Field.Text = "Enter New Science Percentile:"
        Session("field_val") = "Pr_Sci"
        Session("code") = 13
        ' Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub


    'Protected Sub lnk_sahay_Click(sender As Object, e As EventArgs) Handles lnk_sahay.Click
    '    CalendarExtender2.Enabled = False
    '    TextBoxWatermarkExtender1.Enabled = False

    '    lbl_Field.Visible = True
    '    lbl_New_Field.Visible = True
    '    btn_Modify.Visible = True
    '    txt_data.Visible = True
    '    txt_data.Text = "N"
    '    lbl_data.Text = grv_data.Rows(0).Cells(14).Text
    '    '   Pnl_data.Visible = True
    '    lbl_Field.Text = "Old Sahay lock status:"
    '    lbl_New_Field.Text = "New sahay lock status:"
    '    Session("field_val") = "HOd_Lock"
    '    Session("code") = 14
    '    '  Pnl_BankAC.Visible = False
    '    pnl_ren.Visible = False
    '    '  pnl_sahay.Visible = False
    'End Sub

    Protected Sub lnk_ren_eli_Click(sender As Object, e As EventArgs) Handles lnk_ren_eli.Click
        Try
            '   Pnl_BankAC.Visible = False
            pnl_ren.Visible = True
            Pnl_data.Visible = False
            ' pnl_sahay.Visible = False
            Dim reneli As DataSet
            reneli = objdl.Student_rendata(Session("strid"))


            If reneli.Tables(0).Rows.Count > 0 Then
                lbl_renewal.Text = reneli.Tables(0).Rows(0)("renewal").ToString


            Else
                SqlStr = "No student found in studentdata !!!"
                objdl.VBShowMess(SqlStr)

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

    Protected Sub btn_decrease_Click(sender As Object, e As EventArgs) Handles btn_decrease.Click

        Try
            irtn = objdl.Update_renewal_eligiblity(Session("strid"), "dec", grv_data.Rows(0).Cells(15).Text, "dec", Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn > 0 Then
                reneli = objdl.Student_rendata(Session("strid"))
                lbl_renewal.Text = reneli.Tables(0).Rows(0)("renewal").ToString
                bind()
                objdl.VBShowMess("Data Successfully Updated.")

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

    Protected Sub btn_increase_Click(sender As Object, e As EventArgs) Handles btn_increase.Click
        Try
            irtn = objdl.Update_renewal_eligiblity(Session("strid"), "inc", grv_data.Rows(0).Cells(15).Text, "inc", Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

            If irtn > 0 Then
                reneli = objdl.Student_rendata(Session("strid"))
                lbl_renewal.Text = reneli.Tables(0).Rows(0)("renewal").ToString
                bind()
                objdl.VBShowMess("Data Successfully Updated.")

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



    'Protected Sub lnk_sah_Click(sender As Object, e As EventArgs) Handles lnk_sah.Click
    '    Pnl_BankAC.Visible = False
    '    pnl_ren.Visible = False
    '    Pnl_data.Visible = False
    '    pnl_sahay.Visible = True
    '    ' Dim reneli As DataSet
    '    '  reneli = objdl.Student_rendata(Session("strid"))



    'End Sub

    'Protected Sub btn_sahay_Click(sender As Object, e As EventArgs) Handles btn_sahay.Click

    '    If txt_tut.Text = "" Then
    '        objdl.VBShowMess("Enter tution sahay")
    '        Exit Sub
    '    End If
    '    If txt_host.Text = "" Then
    '        objdl.VBShowMess("Enter hostel sahay")
    '        Exit Sub
    '    End If
    '    If txt_book.Text = "" Then
    '        objdl.VBShowMess("Enter book sahay")
    '        Exit Sub
    '    End If


    '    irtn = objdl.Update_sahay_data(Session("strid"), txt_tut.Text, txt_host.Text, txt_book.Text, Session("UserID"), Session("FullName"), IPAddress)

    '    If irtn > 0 Then

    '        objdl.VBShowMess("Data Successfully Updated.")

    '    Else
    '        objdl.VBShowMess("Data is not updated  !!!")

    '    End If
    'End Sub

    Protected Sub lnk_aadhar_Click(sender As Object, e As EventArgs) Handles lnk_aadhar.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(16).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old Aadhaar:"
        lbl_New_Field.Text = "Enter New Aadhaar no:"
        Session("field_val") = "aadhar_no"
        Session("code") = 16
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
    End Sub


    Protected Sub lnk_schyear_Click(sender As Object, e As EventArgs) Handles lnk_schyear.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(17).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old Scholarship Year:"
        lbl_New_Field.Text = "New Scholarship Year:"
        Session("field_val") = "adm_year"
        Session("code") = 17
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '   pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_D_eligible_Click(sender As Object, e As EventArgs) Handles lnk_D_eligible.Click
        'divDataModified.Visible = True
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(19).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old delayed eligiblity:"
        lbl_New_Field.Text = "New delayed eligiblity "
        Session("field_val") = "delayed_eli"
        Session("code") = 18
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_enroll_Click(sender As Object, e As EventArgs) Handles lnk_enroll.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(20).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old enroll:"
        lbl_New_Field.Text = "Enter New enroll no:"
        Session("field_val") = "enroll_no"
        Session("code") = 19
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
    End Sub

    Protected Sub lnk_special_remarks_Click(sender As Object, e As EventArgs) Handles lnk_special_remarks.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(20).Text
        Pnl_data.Visible = True
        lbl_Field.Text = ""
        lbl_New_Field.Text = "Special remarks:"
        Session("field_val") = "special_rem"
        Session("code") = 20
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
    End Sub

    Protected Sub lnl_name_Click(sender As Object, e As EventArgs) Handles lnl_name.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True
        ' tr_eli.Visible = False
        lbl_data.Text = grv_data.Rows(0).Cells(1).Text
        Pnl_data.Visible = True


        lbl_Field.Text = "Old Name Eligible:"
        lbl_New_Field.Text = "Enter Name Eligible:"


        Session("field_val") = "NameOfCandidate"
        Session("code") = 24
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
        'tr_eli.Visible = True
    End Sub

    Protected Sub lnk_corona_Click(sender As Object, e As EventArgs) Handles lnk_corona.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True
        ' tr_eli.Visible = False
        lbl_data.Text = grv_data.Rows(0).Cells(24).Text
        Pnl_data.Visible = True


        lbl_Field.Text = "Old Corona Eligible Status:"
        lbl_New_Field.Text = "Enter New Corona Eligible Status:"


        Session("field_val") = "corona_eli"
        Session("code") = 22
        '  Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        '  pnl_sahay.Visible = False
        'tr_eli.Visible = True
    End Sub

    Protected Sub lnl_fathmob_Click(sender As Object, e As EventArgs) Handles lnl_fathmob.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(25).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old parent Mobile No:"
        lbl_New_Field.Text = "New parent Mobile No:"
        Session("field_val") = "mob_Father"
        Session("code") = 23
        '   Pnl_BankAC.Visible = False
        pnl_ren.Visible = False
        ' pnl_sahay.Visible = False
    End Sub

  
End Class