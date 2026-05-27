Imports System.Data.SqlClient
Imports System.EventArgs

Public Class frm_Modify_Data1
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3 As New DataSet
    Dim dsCheck As New DataSet
    Dim irtn As Long
    Dim code As Int16
    Dim field_val As String
    Dim iriRetVal As New Integer

    Private Sub frm_Modify_Data_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'ElseIf Session("Designation") <> "Help Desk Controller" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If
    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            pnl_barcode.Visible = True
            Pnl_data.Visible = False
            divDataModified.Visible = False
            divSelectData.Visible = False
            CalendarExtender2.Enabled = False
            TextBoxWatermarkExtender1.Enabled = False


        End If
    End Sub
    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_N_CalculateYear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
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
        If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
                Exit Sub
            End If
            strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            ViewState("strid") = strid


        Else

            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                strid = txt_stid.Text
                ViewState("strid") = strid
                'pnl_modify_data.Visible = True
                'pnl_grid.Visible = True
                'bind()

            End If



        End If
        bind()
    End Sub
    Public Sub bind()

        ds3 = objdl.Find_update_date(ViewState("strid"))
        dsCheck = objdl.Find_StudentLogin_data(ViewState("strid"))

        If dsCheck.Tables(0).Rows.Count = 0 Then
            lnk_CancelReg.Enabled = False
            lnl_mob.Enabled = False
            lnk_Caste.Enabled = False
            lnk_martyr.Enabled = False
            lnk_PH.Enabled = False
            lnk_Tribal.Enabled = False
        End If

        If ds3.Tables(0).Rows.Count > 0 Then
            divSelectData.Visible = True
            divDataModified.Visible = True
            pnl_grid.Visible = True
            grv_data.DataSource = ds3.Tables(0)
            grv_data.DataBind()

            '--- Check NULL Value for rows in Dataset
            If (ds3.Tables(0).Rows(0).IsNull("DateOfBirth")) Then
                lnl_dob.Enabled = False
            End If
            If (ds3.Tables(0).Rows(0).IsNull("Gender")) Then
                lnk_Gndr.Enabled = False
            End If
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
            '--- Check NULL Value for rows in Dataset
        Else
            objdl.VBShowMess("No Such Record Found... Please Check Student Details")
            txt_stid.Text = ""
            txt_stid.Focus()
            pnl_grid.Visible = False
            divDataModified.Visible = False
            divSelectData.Visible = False



        End If
    End Sub

    Protected Sub lnl_dob_Click(sender As Object, e As EventArgs) Handles lnl_dob.Click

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
        ViewState("field_val") = "DateOfBirth"
        ViewState("code") = 1



        ' End If
    End Sub


    Protected Sub btn_Modify_Click(sender As Object, e As EventArgs) Handles btn_Modify.Click
        '---10/OCT/2014
        txt_data.Text = UCase(txt_data.Text)



        If ViewState("code") = 1 Then
            CalendarExtender2.Enabled = True
            TextBoxWatermarkExtender1.Enabled = True

            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Date Of Birth")
                txt_data.Focus()
                Exit Sub

            End If
        ElseIf ViewState("code") = 2 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Change Gender")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "MALE" Or txt_data.Text = "FEMALE" Then
                    objdl.VBShowMess("Gender Entered Correctly")
                Else
                    objdl.VBShowMess("Only MALE/FEMALE is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        ElseIf ViewState("code") = 3 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Martyr Tag - Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If CChar(txt_data.Text) = "Y" Or CChar(txt_data.Text) = "N" Then
                    objdl.VBShowMess("Martyr Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If
        ElseIf ViewState("code") = 4 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Mobile No.")
                txt_data.Focus()
                Exit Sub
            Else

                If Len(txt_data.Text) < 10 Then
                    objdl.VBShowMess("Enter 10 Digit Mobile Number")
                End If
                If Not Val.IsValidValue(7, txt_data.Text, "Enter Numeric Value Only", 0, 10, Me) Then
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf ViewState("code") = 5 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else

                If CChar(txt_data.Text) = "Y" Or CChar(txt_data.Text) = "N" Then
                    objdl.VBShowMess("Caste Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf ViewState("code") = 6 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else

                If txt_data.Text = "Y" Or txt_data.Text = "N" Then
                    objdl.VBShowMess("PH Tag Updated..")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        ElseIf ViewState("code") = 7 Then
            If txt_data.Text = "" Then
                objdl.VBShowMess("Enter Y/N")
                txt_data.Focus()
                Exit Sub
            Else
                If txt_data.Text = "Y" Then
                    objdl.VBShowMess("You are from Tribal Taluka")
                ElseIf txt_data.Text = "N" Then
                    objdl.VBShowMess("You are not from Tribal Taluka")
                Else
                    objdl.VBShowMess("Only Y/N is allowed")
                    txt_data.Text = ""
                    txt_data.Focus()
                    Exit Sub
                End If

            End If

        End If


        Dim old_val As String = lbl_data.Text.ToString()
        Dim new_val As String = txt_data.Text.ToString()
        code = ViewState("code")
        field_val = ViewState("field_val")

        irtn = objdl.Update_Modify_data(ViewState("strid"), field_val, old_val, new_val, Session("UserID"), Session("FullName"), code)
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
    End Sub

    Protected Sub lnk_Gndr_Click(sender As Object, e As EventArgs) Handles lnk_Gndr.Click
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
        ViewState("field_val") = "Gender"
        ViewState("code") = 2
    End Sub

    Protected Sub lnk_martyr_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_martyr.Click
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
        ViewState("field_val") = "Martyr_Tag"
        ViewState("code") = 3
    End Sub

    Protected Sub lnk_CancelReg_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_CancelReg.Click

        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        If hdn_txt.Value = "Yes" Then

            ViewState("field_val") = "Cancel"
            ViewState("code") = 8
            code = ViewState("code")
            field_val = ViewState("field_val")

            irtn = objdl.Cancel_Registration(ViewState("strid"), field_val, "", "", Session("UserID"), Session("FullName"), code)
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
        ViewState("field_val") = "MobNo"
        ViewState("code") = 4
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
        ViewState("field_val") = "cast_Sc_St"
        ViewState("code") = 5
    End Sub

    Protected Sub lnk_PH_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_PH.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(7).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "Old PH:"
        lbl_New_Field.Text = "New PH?:"
        ViewState("field_val") = "PH"
        ViewState("code") = 6
    End Sub

    Protected Sub lnk_Tribal_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lnk_Tribal.Click
        CalendarExtender2.Enabled = False
        TextBoxWatermarkExtender1.Enabled = False

        lbl_Field.Visible = True
        lbl_New_Field.Visible = True
        btn_Modify.Visible = True
        txt_data.Visible = True

        lbl_data.Text = grv_data.Rows(0).Cells(5).Text
        Pnl_data.Visible = True
        lbl_Field.Text = "From Tribal Taluka?:"
        lbl_New_Field.Text = "Change- From Tribal Taluka?:"
        ViewState("field_val") = "Tribal_area"
        ViewState("code") = 7



    End Sub
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Protected Sub lnk_BnkDetails_Click(sender As Object, e As EventArgs) Handles lnk_BnkDetails.Click
        ' Pnl_BankAC.Visible = True
        Pnl_data.Visible = False
    End Sub
End Class