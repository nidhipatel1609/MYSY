Public Class Frm_Scholarship_Approval
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim message As String
    Dim objent As New Registration
    Dim retVal As Long
    Dim Msg As String
    Dim flag As Int16 = 0

    Private Sub Frm_Scholarship_Approval_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2061
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = "101"
        'Session("FullName") = "aaa"



        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
            'ElseIf Session("Designation") <> "Help Desk Controller" Then
            '    Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            pnl_barcode.Visible = True


           
        End If
    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================

    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_N_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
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
            Session("strid") = strid


        Else

            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                strid = txt_stid.Text
                Session("strid") = strid


            End If



        End If
        bind()
    End Sub
    Public Sub bind()
        Dim ds As New DataSet
        ds = objdl.Fetch_data(strid)
        If ds.Tables(1).Rows.Count > 0 Then
            If ds.Tables(1).Rows(0)("DocVerfyLocked").ToString = "Y" Then


                If ds.Tables(0).Rows.Count > 0 Then
                    divStudentDetails.Visible = True
                    div1.Visible = True
                    lbl_name.Text = ds.Tables(0).Rows(0)("Student").ToString
                    lbl_cat.Text = ds.Tables(0).Rows(0)("cast_Sc_St").ToString
                    lbl_maryr.Text = ds.Tables(0).Rows(0)("Martyr_tag").ToString
                    lbl_gen.Text = ds.Tables(0).Rows(0)("Gender").ToString

                    lbl_ph.Text = ds.Tables(0).Rows(0)("PH").ToString
                    lbl_lr_tal.Text = ds.Tables(0).Rows(0)("Tribal_area").ToString
                    lbl_col_dis.Text = ds.Tables(0).Rows(0)("District_name").ToString
                    lbl_col_tal.Text = ds.Tables(0).Rows(0)("Taluka_name").ToString

                    lbl_col_name.Text = ds.Tables(0).Rows(0)("Institute_name").ToString
                    lbl_col_type.Text = ds.Tables(0).Rows(0)("Type_of_Institute").ToString
                    lbl_Annual_Incm.Text = ds.Tables(0).Rows(0)("Total_Income").ToString
                    lbl_tution_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                    lbl_Scholarship_apply.Text = ds.Tables(0).Rows(0)("Oth_Schp").ToString
                    txt_enrol_No.Text = ds.Tables(0).Rows(0)("Enroll_no").ToString
                    txt_eli_amt.Text = ds.Tables(0).Rows(0)("Eligible_amt_scholarship").ToString
                    txt_fin_fee.Text = ds.Tables(0).Rows(0)("Final_tuition_fee").ToString

                    If ds.Tables(0).Rows(0)("Tuition_fee_wiever").ToString <> "" Then
                        rbl_tut_wier.SelectedValue = ds.Tables(0).Rows(0)("Tuition_fee_wiever").ToString
                    End If
                    If ds.Tables(0).Rows(0)("Other_Scholarship").ToString <> "" Then
                        rbl_scho.SelectedValue = ds.Tables(0).Rows(0)("Other_Scholarship").ToString
                    End If

                    If rbl_scho.SelectedValue = "Y" Then
                        lbl_remark.Visible = True
                        txt_remark.Visible = True
                        txt_remark.Text = ds.Tables(0).Rows(0)("Details_remarks").ToString
                    Else
                        lbl_remark.Visible = False
                        txt_remark.Visible = False
                        txt_remark.Text = ""
                    End If
                Else
                    objdl.VBShowMess("No Record Found")
                    txt_seatno.Text = ""
                    txt_stid.Text = ""
                    divStudentDetails.Visible = False
                    div1.Visible = False
                    Exit Sub
                End If
            Else
                objdl.VBShowMess("Document is not Verified!!")
                txt_seatno.Text = ""
                txt_stid.Text = ""
                divStudentDetails.Visible = False
                div1.Visible = False
                Exit Sub
            End If
        Else
            objdl.VBShowMess("No Record Found")
            txt_seatno.Text = ""
            txt_stid.Text = ""
            divStudentDetails.Visible = False
            div1.Visible = False
            Exit Sub
        End If
    End Sub

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        divStudentDetails.Visible = False
        div1.Visible = False
        txt_seatno.Text = ""
        txt_stid.Text = ""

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

    Protected Sub rbl_scho_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_scho.SelectedIndexChanged
        If rbl_scho.SelectedValue = "N" Then
            lbl_remark.Visible = False
            txt_remark.Visible = False
            txt_remark.Text = ""
        Else
            lbl_remark.Visible = True
            txt_remark.Visible = True

        End If

    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click

        validation()
        If flag = 1 Then
            Exit Sub
        End If
        'If txt_fin_fee.Text < txt_eli_amt.Text Then
        '    Msg = "Your Eligible Amount is Greter than Final Tuition fees."
        '    objdl.VBShowMess(Msg)
        '    txt_eli_amt.Text = ""
        '    Exit Sub
        'End If
        objent.StudentId = Session("strid")
        objent.Enroll_no = txt_enrol_No.Text
        objent.Tuition_fee_wiever = rbl_tut_wier.SelectedValue
        objent.Final_tuition_fee = txt_fin_fee.Text
        objent.Eligible_amt_scholarship = txt_eli_amt.Text
        objent.Other_Scholarship = rbl_scho.SelectedValue
        objent.Details_remarks = txt_remark.Text
        retVal = objdl.Update_Scholarship_Approval(objent, Session("UserID"), Session("FullName"))
        If retVal > 0 Then
            Msg = "Your application has been successfully Updated."
            objdl.VBShowMess(Msg)
            div1.Visible = False
            divStudentDetails.Visible = False
            txt_seatno.Text = ""
            txt_stid.Text = ""

        Else

            objdl.VBShowMess("Your application has not been Updated!!.")

        End If
    End Sub
    Public Sub validation()
        If txt_enrol_No.Text = "" Then
            objdl.VBShowMess("Please Enter Enrollment no.")
            txt_enrol_No.Focus()
            flag = 1
            Exit Sub
        End If
        If txt_fin_fee.Text = "" Then
            objdl.VBShowMess("Please Enter Final Tuition Fee.")
            txt_fin_fee.Focus()
            flag = 1
            Exit Sub
        End If
        If txt_eli_amt.Text = "" Then
            objdl.VBShowMess("Please Enter Eligible Scholarship Amount.")
            txt_eli_amt.Focus()
            flag = 1
            Exit Sub
        End If
        If rbl_scho.SelectedValue = "Y" Then
            If txt_remark.Text = "" Then
                objdl.VBShowMess("Please Enter Detail of Scholarship.")
                txt_remark.Focus()
                flag = 1
                Exit Sub
            End If
        End If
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

  
End Class