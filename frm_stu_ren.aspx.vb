Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy
Imports System.Net.NetworkInformation
Imports System.IO

Public Class frm_stu_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Renewal
    Dim retVal As Long
    Dim retdiff, coun As Integer
    Dim ds, ds0, ifscdta As New DataSet
    Dim ds2 As New DataSet
    Dim ds3 As New DataSet
    Dim Msg As String
    Dim remdoc As String
    Dim SqlStr As String
    Dim studentid As String
    Dim flag As Int16 = 0
    Dim flag2 As Int16

    Dim loss As String = "N"
    Shared incy As Integer
    Shared inc1 As Integer
    Shared inc2 As Integer

    Dim rdr As SqlDataReader
    'Dim ds As New DataSet
    Dim da As New SqlDataAdapter
    '  Dim con As New SqlConnection("Server=10.159.65.21\SQL2009R2;uid=sa;password=sa123;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    'Dim flag As Int16 = 0
    Dim ds1 As New DataSet

    Private Property txt_aadhar As Object

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("name") = "Aashish"
        'Session("std") = "H"
        'Session("Martyr") = "N"
        'Session("ph") = "N"
        'Session("Cast") = "N"
        'Session("StudentId") = "1H222G217870"
        'Session("MobNo") = "N"
        'Session("Pr_Sci") = "N"
        'Session("HF") = "N"
        'Session("std") = "H"
        'Session("adm_year") = 2017
        'Session("special_rem") = ""
        If (Session("name") = Nothing Or Session("name") = "") And Session("applicationtype") = "Special" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If

    
  

    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
 

        Try
            If Not IsPostBack Then
                'HiddenField1.Value = Session("StudentId")
                txt_ifsc.Attributes.Add("onmousedown", "return noCopyMouse(event);")
                txt_ifsc.Attributes.Add("onkeydown", "return noCopyKey(event);")

                txt_ifsc_conf.Attributes.Add("onmousedown", "return noCopyMouse(event);")
                txt_ifsc_conf.Attributes.Add("onkeydown", "return noCopyKey(event);")

                TxtBankAC.Attributes.Add("onmousedown", "return noCopyMouse(event);")
                TxtBankAC.Attributes.Add("onkeydown", "return noCopyKey(event);")

                TxtBankAC_conf.Attributes.Add("onmousedown", "return noCopyMouse(event);")
                TxtBankAC_conf.Attributes.Add("onkeydown", "return noCopyKey(event);")



                Lbl_spec_remarks.Text = (Session("special_rem").ToString).ToString

                ViewState("checkstu") = Session("StudentId")
                Hdistrict()
                ddlCTaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
                ddlVillage.Items.Insert(0, New ListItem("--Select Village--", 0))

                Session("flag") = 0
                ' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
                'btn_save.Enabled = False
                'btn_save.Enabled = True
                '' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
                'If ds.Tables.Count > 0 Then
                retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
                Bind_BankAC()
                'bind_yr(ddl_ren_yr, Session("StudentId"))
                fetch_renewdata(Session("StudentId"))
                Check_renew_lock(Session("StudentId"), retdiff)

                ' setnodata(Page.Controls)
                'ds = objdl.Bind_Stu_register_Data(Session("StudentId"))
                'If ds.Tables(0).Rows.Count > 0 Then
                '    university()
                '    bind_district(ddl_dist)
                '    fetch_admissiondata(Session("StudentId"))
                '    check_Admission_loak(Session("StudentId"))
                'If btn_lock.Enabled = False Then
                '    btn_ApplPRINT.Enabled = True
                'Else
                '    btn_ApplPRINT.Enabled = False
                'End If

            Else
                'Msg = "First Fill The Application Form"
                'objdl.VBShowMess(Msg)
                ''Session("Msg") = Msg
                'Response.Redirect("frm_stu_Registration.aspx")



                '-----------------------------------------------------------------

            End If
            'End If

            'btn_ApplPRINT.Attributes.Add("onclick", "window.open('~/Reports/Frm_PrintForm.aspx?StudentId=' & '1114B703943');")

            'If HiddenField1.Value = Session("StudentId") Then

            'Else



            'End If
            If ViewState("checkstu") = Session("StudentId") Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            End If
            If Me.txt_ifsc.Text.Trim().Length > 0 Then
                Me.txt_ifsc.Attributes.Add("value", Me.txt_ifsc.Text)
            End If

            If Me.TxtBankAC.Text.Trim().Length > 0 Then
                Me.TxtBankAC.Attributes.Add("value", Me.TxtBankAC.Text)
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
    'Public Sub Hdistrict()
    '    ddlCDistrict.Items.Clear()
    '    SqlStr = "Y_Bind_district_sp"
    '    objdl.DDLFill(SqlStr, "District_Name", "dcode", ddlCDistrict)
    '    ddlCDistrict.Items.Insert(0, New ListItem("--Select District--", 0))

    'End Sub
    'Public Sub HTaluka(ByVal ddlD As Int16)
    '    ddlCTaluka.Items.Clear()
    '    SqlStr = "Y_Bind_Taluka_sp"
    '    objdl.DDLFillT(SqlStr, "Taluka", "Tcode", ddlCTaluka, ddlD)
    '    ddlCTaluka.Items.Insert(0, New ListItem("--Select Taluka--", 0))
    '    ddlCTaluka.SelectedValue = 0
    'End Sub

    'Public Sub HVillage(ByVal ddlT As Int16)
    '    Try
    '        ddlVillage.Items.Clear()
    '        ddlVillage.DataSource = objdl.GetVillage(ddlT)
    '        ddlVillage.DataTextField = "Village"
    '        ddlVillage.DataValueField = "Vcode"
    '        ddlVillage.DataBind()
    '        ddlVillage.Items.Insert(0, New ListItem("--Select Village--", 0))
    '    Catch ex As Exception
    '        ex.Message.ToString()
    '    End Try
    'End Sub
    Public Sub Hdistrict()
        Try
            ddlCDistrict.Items.Clear()
            SqlStr = "Y_Bind_district_sp"
            objdl.DDLFill(SqlStr, "District_Name", "dcode", ddlCDistrict)
            ddlCDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
            coun = ddlCDistrict.Items.Count
            ddlCDistrict.Items.Insert(coun, New ListItem("--Out of Gujarat--", -1))
            ddlCTaluka.Items.Clear()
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
            ddlVillage.Items.Clear()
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


    Protected Sub ddlCDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCDistrict.SelectedIndexChanged
        HTaluka(ddlCDistrict.SelectedValue)
    End Sub

    Protected Sub ddlCTaluka_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCTaluka.SelectedIndexChanged
        HVillage(ddlCTaluka.SelectedValue)
    End Sub


    Public Sub fetch_renewdata(ByVal stid As String)
        Try

            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

            'retdiff = Convert.ToInt32(ds.Tables(0).Rows(0).Item(0).ToString())
            'retdiff = Convert.ToInt32(retdiff)
            If retdiff <> 0 Then
                ds = objdl.Bind_Stu_renew_info_ren(Session("StudentId"))
                ds2 = objdl.Bind_Stu_renew_data(stid, retdiff)
                'bind_yr(ddl_ren_yr, Session("StudentId"))
                ds3 = objdl.Loadyr(stid, "A_Get_Rmain_Yr")

                If ds.Tables(0).Rows.Count > 0 Then
                    lbl_name.Text = ds.Tables(0).Rows(0)("Student").ToString()
                    lbl_hscyr.Text = ds.Tables(0).Rows(0)("HSCYear").ToString()

                    If ds.Tables(0).Rows(0)("University_Code") <> 0 Then
                        lbl_uni.Text = ds.Tables(0).Rows(0)("University_Name")
                    Else
                        lbl_uni.Text = ds.Tables(0).Rows(0)("Oth_University")

                    End If

                    If ds.Tables(0).Rows(0)("Programe_Code") <> 0 Then
                        lbl_programe.Text = ds.Tables(0).Rows(0)("Programe_Name")
                    Else
                        lbl_programe.Text = ds.Tables(0).Rows(0)("Oth_Programe")

                    End If

                    If ds.Tables(0).Rows(0)("Institute_Code") <> 0 Then
                        lbl_inst.Text = ds.Tables(0).Rows(0)("Instute_Name")
                    Else
                        lbl_inst.Text = ds.Tables(0).Rows(0)("Oth_Institute")

                    End If

                    If ds.Tables(0).Rows(0)("Course_Code") <> 0 Then
                        lbl_course.Text = ds.Tables(0).Rows(0)("Course_Name")
                    Else
                        lbl_course.Text = ds.Tables(0).Rows(0)("Oth_Course")

                    End If

                    If ds.Tables(0).Rows(0)("Type_Instute").ToString() = "G" Then
                        lbl_Type_inst.Text = "Government"
                    ElseIf ds.Tables(0).Rows(0)("Type_Instute").ToString() = "A" Then
                        lbl_Type_inst.Text = "Grant-in-Aid"
                    Else
                        lbl_Type_inst.Text = "Self Financed"
                    End If

                    Dim amount As String
                    amount = ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString()
                    lbl_pre_fees.Text = amount



                    Dim tutsahay As String
                    tutsahay = ds.Tables(0).Rows(0)("tution_fee_sahay").ToString()


                    Dim hossah As String
                    hossah = ds.Tables(0).Rows(0)("hostel_sahay").ToString()


                    Dim booksah As String
                    booksah = ds.Tables(0).Rows(0)("book_sahay").ToString()


                    ' Session("corona_eli") = ds.Tables(2).Rows(0)("corona_eli").ToString()


                    If tutsahay = "" Then
                        tutsahay = "0"
                    End If
                    If hossah = "" Then
                        hossah = "0"
                    End If
                    If booksah = "" Then
                        booksah = "0"
                    End If
                    lbl_tut_fee_sahay.Text = tutsahay
                    lbl_hostel_sahay.Text = hossah
                    lbl_book_equip_sahay.Text = booksah

                    Dim schoamo As String
                    schoamo = Convert.ToInt32(tutsahay) + Convert.ToInt32(hossah) + Convert.ToInt32(booksah)
                    lbl_pre_eli_amt.Text = schoamo




                    'If ds.Tables(0).Rows(0)("hostel_status").ToString() Is Nothing Then

                    'Else
                    '    ' If ds2.Tables(0).Rows(0)("hostel_type").ToString() = "P" Then

                    '    'Else

                    '    rbl_hostel.SelectedValue = ds.Tables(0).Rows(0)("hostel_status").ToString()
                    '    If rbl_hostel.SelectedValue = "Y" Then


                    '        'tr_sh.Visible = True
                    '        ' pnl_hostel_data.Enabled = False



                    '        pnl_hostel_data.Visible = True
                    '        rbl_hostel_type.SelectedValue = ds.Tables(0).Rows(0)("hostel_type").ToString()
                    '        If rbl_hostel_type.SelectedValue = "P" Then
                    '            pnl_pri.Visible = True
                    '            txt_room.Text = ds.Tables(0).Rows(0)("hostel_room_no").ToString()
                    '            txt_block.Text = ds.Tables(0).Rows(0)("hostel_block_no").ToString()
                    '            txt_add_hostel.Text = ds.Tables(0).Rows(0)("hostel_add").ToString()
                    '            Hdistrict()
                    '            ddlCDistrict.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hdistrict"))
                    '            HTaluka(ddlCDistrict.SelectedValue)
                    '            ddlCTaluka.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("htaluka"))
                    '            HVillage(ddlCTaluka.SelectedValue)
                    '            ddlVillage.SelectedValue = Convert.ToInt32(ds.Tables(0).Rows(0)("hvillage"))


                    '        Else

                    '            pnl_pri.Visible = False

                    '        End If

                    '    Else
                    '        pnl_hostel_data.Visible = False

                    '    End If
                    '    ' End If
                    'End If






                    '  Dim bankinfo As String
                    '  bankinfo = ds.Tables(0).Rows(0)("BANK_NM").ToString() + " " + ds.Tables(0).Rows(0)("ADDRESS").ToString() + " " + ds.Tables(0).Rows(0)("DISTRICT_NM").ToString() + " " + ds.Tables(0).Rows(0)("CITY_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString()
                    ' lbl_bank_info.Text = bankinfo

                    '   Dim bankifsc As String
                    '  bankifsc = ds.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
                    'lbl_bnk_ifsc.Text = bankifsc

                    '  Dim bankac As String
                    'bankac = ds.Tables(0).Rows(0)("Bank_AC").ToString()
                    ' lbl_bnk_act.Text = bankac


                    ' DDLState.SelectedValue = ds.Tables(0).Rows(0)("STATE_CD").ToString()

                    'DDLDistrict.Items.Clear()
                    ' DDLDistrict.Items.RemoveAt(0)
                    'BindDistrict(DDLState.SelectedValue)


                    'DDLDistrict.SelectedValue = ds.Tables(0).Rows(0)("DISTRICT_CD").ToString()
                    'BindBank()
                    'DDLBank.SelectedValue = ds.Tables(0).Rows(0)("BANK_CD").ToString()
                    'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
                    'DDLBranch.SelectedValue = ds.Tables(0).Rows(0)("Bank_ID").ToString()
                    'TxtBankAC.Text = ds.Tables(0).Rows(0)("Bank_AC").ToString()

                    'ifsc.Visible = True
                    'Dim ifscdta As DataSet
                    'ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
                    'lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()







                    Dim aadh As String
                    aadh = ds.Tables(0).Rows(0)("aadhar_no").ToString()
                    ' r_aad.Visible = True
                    'txt_aadhar.Text = aadh

                    Dim PAN_Mother As String
                    PAN_Mother = ds.Tables(0).Rows(0)("PAN_Mother").ToString()
                    ' r_aad.Visible = True
                    txt_PANM.Text = PAN_Mother


                    Dim aadh_mother As String
                    aadh_mother = ds.Tables(0).Rows(0)("aadh_mother").ToString()
                    ' r_aad.Visible = True
                    ' txt_maadh.Text = aadh_mother

                    Dim aadh_father As String
                    aadh_father = ds.Tables(0).Rows(0)("aadh_father").ToString()
                    ' r_aad.Visible = True
                    ' txt_faadh.Text = aadh_father


                    Dim PAN_Father As String
                    PAN_Father = ds.Tables(0).Rows(0)("PAN_Father").ToString()
                    ' r_aad.Visible = True
                    txt_PANF.Text = PAN_Father
                    'If aadh.ToString.Length = 12 Then
                    '    rbl_aadhar.SelectedValue = "1"

                    'Else
                    '    r_aad.Visible = False

                    '    rbl_aadhar.SelectedValue = "0"
                    'End If
                    occ_f.Text = ds.Tables(0).Rows(0)("Father_proffession_othr").ToString()
                    occ_m.Text = ds.Tables(0).Rows(0)("Mother_proffession_othr").ToString()

                    Dim rati As String
                    rati = ds.Tables(0).Rows(0)("ration_card_no").ToString()

                    If Not IsDBNull(ds.Tables(0).Rows(0)("ration_card_no")) Then
                        txtRation.Text = ds.Tables(0).Rows(0)("ration_card_no").ToString()
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("ration_memberID")) Then
                        txt_rationmember.Text = ds.Tables(0).Rows(0)("ration_memberID").ToString()
                    End If


                    'If rati.ToString.Length > 0 Then
                    '    rbl_ration.SelectedValue = "1"
                    '    txt_ration.Text = rati
                    '    r_rat.Visible = True
                    'Else
                    '    rbl_ration.SelectedValue = "0"
                    '    r_rat.Visible = False
                    'End If


                    'txt_ration.Text = rati

                    Dim enrnum As String
                    enrnum = ds.Tables(0).Rows(0)("Enroll_no").ToString()
                    Txt_en_no.Text = ds.Tables(0).Rows(0)("Enroll_no").ToString()
                    If ds.Tables(0).Rows(0)("uni_lock").ToString() = "Y" Then
                        Txt_en_no.Enabled = False
                    Else
                        Txt_en_no.Enabled = True
                    End If




                    txt_tut_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees")
                    txt_oth_fees.Text = ds.Tables(0).Rows(0)("Yr_Oth_Fees")
                    txt_Tot_fees.Text = ds.Tables(0).Rows(0)("Yr_Tot_Fees")




                    'lbl_talukaa.Text = ds.Tables(0).Rows(0)("Taluka").ToString()
                    'lbl_dist.Text = ds.Tables(0).Rows(0)("District_name").ToString()



                    'lbl_pincode.Text = ds.Tables(0).Rows(0)("Inst_Pincode").ToString()


                    '=======================if any last renew data inserted=================


                    lbl_ren_yr.Text = ds3.Tables(0).Rows(0)("ID").ToString() + " (" + ds3.Tables(0).Rows(0)("byear").ToString() + ")"

                    incy = Convert.ToInt32(ds3.Tables(0).Rows(0)("yno"))
                    incy = incy
                    If incy = 1 Then
                        inc1 = 1
                        inc2 = 2

                    ElseIf incy = 2 Then
                        inc1 = 3
                        inc2 = 4
                    ElseIf incy = 3 Then
                        inc1 = 5
                        inc2 = 6
                    ElseIf incy = 4 Then
                        inc1 = 7
                        inc2 = 8
                    ElseIf incy = 5 Then
                        inc1 = 9
                        inc2 = 10

                    End If



                    If ds2.Tables(0).Rows.Count > 0 Then


                        'ddl_ren_yr.SelectedValue = ds2.Tables(0).Rows(0)("renewal_yr_no")
                        'txt_stu_last_marks.Text = ds2.Tables(0).Rows(0)("percentage")
                        Dim examsys As String
                        Dim ressys As String
                        Dim pers As Integer
                        Dim pers1 As Integer
                        Dim pers2 As Integer
                        Dim grdout As String


                        Session("remdoc") = ds2.Tables(0).Rows(0)("Remain_Document")
                        examsys = ds2.Tables(0).Rows(0)("Exam_system")
                        ressys = ds2.Tables(0).Rows(0)("Result_system")
                        pers = ds2.Tables(0).Rows(0)("percentage")
                        grdout = ds2.Tables(0).Rows(0)("Spi_from")


                        'DDLState.SelectedValue = ds2.Tables(0).Rows(0)("STATE_CD").ToString()
                        'BindDistrict(DDLState.SelectedValue)


                        'DDLDistrict.SelectedValue = ds2.Tables(0).Rows(0)("DISTRICT_CD").ToString()
                        'BindBank()
                        'DDLBank.SelectedValue = ds2.Tables(0).Rows(0)("BANK_CD").ToString()
                        'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
                        'DDLBranch.SelectedValue = ds2.Tables(0).Rows(0)("Bank_ID").ToString()
                        'TxtBankAC.Text = ds2.Tables(0).Rows(0)("Bank_AC").ToString()

                        'ifsc.Visible = True

                        'ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
                        'lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()


                        DDLState.SelectedValue = ds2.Tables(0).Rows(0)("STATE_CD").ToString()

                        'DDLDistrict.Items.Clear()
                        'DDLDistrict.Items.RemoveAt(0)
                        BindDistrict(DDLState.SelectedValue)


                        DDLDistrict.SelectedValue = ds2.Tables(0).Rows(0)("Bank_district").ToString()
                        'BindBank()
                        'DDLBank.SelectedValue = ds2.Tables(0).Rows(0)("BANK_CD").ToString()
                        'bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
                        'DDLBranch.SelectedValue = ds2.Tables(0).Rows(0)("Bank_ID").ToString()


                        TxtBankAC.Text = ds2.Tables(0).Rows(0)("Bank_AC").ToString()
                        Txt_bank.Text = ds2.Tables(0).Rows(0)("Bank_name").ToString()
                        txt_branch.Text = ds2.Tables(0).Rows(0)("Branch_name").ToString()
                        txt_ifsc.Text = ds2.Tables(0).Rows(0)("Bank_ifsc_code").ToString()



                        TxtBankAC_conf.Text = ds2.Tables(0).Rows(0)("Bank_AC").ToString()

                        txt_ifsc_conf.Text = ds2.Tables(0).Rows(0)("Bank_ifsc_code").ToString()



                        txt_tut_fees.Text = ds2.Tables(0).Rows(0)("Yr_Tut_Fees")
                        txt_oth_fees.Text = ds2.Tables(0).Rows(0)("Yr_Oth_Fees")
                        txt_Tot_fees.Text = ds2.Tables(0).Rows(0)("Yr_Tot_Fees")

                        If ressys = "Y" Then
                            rbl_sys.SelectedValue = "1"


                            If examsys = "M" Then
                                rbl_result.SelectedValue = "1"
                                'rbl_result.Enabled = False
                                ma_row.Visible = True
                                m1.Visible = True
                                m_1_1.Text = ds2.Tables(0).Rows(0)("sem1_obtain")
                                m_1_2.Text = ds2.Tables(0).Rows(0)("sem1_tot")
                                m_1_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("sem1_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("sem1_tot")))
                                ' sem1.Text = "Year " + incy.ToString()
                                sem1.Text = "last year"
                                'm3.Visible = True
                                'm_3_1.Text = pers
                                'sem3.Text = "Average Marks"


                            Else

                                rbl_result.SelectedValue = "0"
                                'rbl_result.Enabled = False
                                gr_row.Visible = True
                                gr1.Visible = True
                                g_1.Text = ds2.Tables(0).Rows(0)("sem1_grd")
                                g_1_1.Text = ds2.Tables(0).Rows(0)("sem1_eq")
                                ddl_g_1.SelectedValue = ds2.Tables(0).Rows(0)("Spi_from")
                                ' sem1.Text = "Year " + incy.ToString()
                                sp1.Text = "last year"
                                'gr3.Visible = True
                                'g_3.Text = pers
                                'ddl_g_3.Text = Convert.ToInt32(grdout)
                                'sp3.Text = "Average SPI"
                            End If


                        Else
                            rbl_sys.SelectedValue = "0"

                            If examsys = "M" Then
                                rbl_result.SelectedValue = "1"
                                'rbl_result.Enabled = False
                                ma_row.Visible = True
                                m1.Visible = True
                                m_1_1.Text = ds2.Tables(0).Rows(0)("sem1_obtain")
                                m_1_2.Text = ds2.Tables(0).Rows(0)("sem1_tot")
                                m_1_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("sem1_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("sem1_tot")))
                                m2.Visible = True
                                m_2_1.Text = ds2.Tables(0).Rows(0)("sem2_obtain")
                                m_2_2.Text = ds2.Tables(0).Rows(0)("sem2_tot")
                                m_2_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("sem2_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("sem2_tot")))
                                'm3.Visible = True
                                'm_3_1.Text = pers
                                'sem3.Text = "Average Marks"
                                'sem1.Text = "Semester " + inc1.ToString()
                                'sem2.Text = "Semester " + inc2.ToString()
                                sem1.Text = "last odd semester"
                                sem2.Text = "last even semester"
                            Else
                                rbl_result.SelectedValue = "0"
                                'rbl_result.Enabled = False
                                gr_row.Visible = True
                                gr1.Visible = True
                                g_1.Text = ds2.Tables(0).Rows(0)("sem1_grd")
                                g_1_1.Text = ds2.Tables(0).Rows(0)("sem1_eq")
                                ddl_g_1.Text = ds2.Tables(0).Rows(0)("Spi_from")
                                gr2.Visible = True
                                g_2.Text = ds2.Tables(0).Rows(0)("sem2_grd")
                                g_2_1.Text = ds2.Tables(0).Rows(0)("sem2_eq")
                                ddl_g_2.Text = ds2.Tables(0).Rows(0)("Spi_from")
                                'gr3.Visible = True
                                'g_3.Text = pers
                                'ddl_g_3.Text = Convert.ToInt32(grdout)
                                'sp3.Text = "Average SPI"
                                'sem1.Text = "Semester " + inc1.ToString()
                                'sem2.Text = "Semester " + inc2.ToString()

                                sp1.Text = "last odd semester"
                                sp2.Text = "last even semester"
                            End If



                        End If

                        rd_resultmarksheet.SelectedValue = ds2.Tables(0).Rows(0)("marksheet").ToString()

                        'txt_PANM.Text = ds2.Tables(0).Rows(0)("PAN_Mother").ToString()
                        'txt_PANF.Text = ds2.Tables(0).Rows(0)("PAN_Father").ToString()

                        Txt_FIncome.Text = ds2.Tables(0).Rows(0)("Father_Income").ToString()
                        Txt_MIncome.Text = ds2.Tables(0).Rows(0)("Mother_Income").ToString()
                        Txt_OIncome.Text = ds2.Tables(0).Rows(0)("Other_Income").ToString()
                        txt_income.Text = ds2.Tables(0).Rows(0)("Total_Income").ToString()

                        If (Convert.ToInt32(txt_income.Text) > 250000) Or (Convert.ToInt32(txt_income.Text) = 250000) Then
                            rw_it.Visible = False
                        Else
                            rw_it.Visible = True
                        End If
                        rdl_attendance.SelectedValue = ds2.Tables(0).Rows(0)("Atten_above75")
                        rdl_discipline.SelectedValue = ds2.Tables(0).Rows(0)("Desp_action")

                        If rdl_discipline.SelectedValue = "Y" Then

                            dis1.Visible = True
                            txt_desp_det.Text = ds2.Tables(0).Rows(0)("desp_detail")

                        Else

                            dis1.Visible = False

                        End If
                        rbl_itr.SelectedValue = "N"
                        'If (ds2.Tables(0).Rows(0)("itr_flag").ToString() = "Y") Then
                        '    rbl_itr.SelectedValue = "Y"
                        'Else
                        '    rbl_itr.SelectedValue = "N"

                        'End If

                        If ds2.Tables(0).Rows(0)("hostel_status").ToString() Is Nothing Then

                        Else

                            rbl_hostel.SelectedValue = ds2.Tables(0).Rows(0)("hostel_status").ToString()
                            If rbl_hostel.SelectedValue = "Y" Then
                                pnl_hostel_data.Visible = True


                                '' tr_sh.Visible = False
                                pnl_hostel_data.Enabled = True


                                rbl_hostel_type.SelectedValue = ds2.Tables(0).Rows(0)("hostel_type").ToString()
                                If rbl_hostel_type.SelectedValue = "P" Then
                                    pnl_pri.Visible = True
                                    txt_room.Text = ds2.Tables(0).Rows(0)("hostel_room_no").ToString()
                                    txt_block.Text = ds2.Tables(0).Rows(0)("hostel_block_no").ToString()
                                    txt_add_hostel.Text = ds2.Tables(0).Rows(0)("hostel_add").ToString()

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
                                    ddlCDistrict.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("hdistrict"))

                                    HTaluka(ddlCDistrict.SelectedValue)
                                    ddlCTaluka.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("htaluka"))
                                    HVillage(ddlCTaluka.SelectedValue)
                                    ddlVillage.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("hvillage"))


                                Else

                                    pnl_pri.Visible = False

                                End If

                            Else
                                pnl_hostel_data.Visible = False

                            End If

                        End If






                        btn_save.Text = "Update"
                        flag = 1
                    Else
                        btn_save.Text = "Save"
                        flag = 0


                    End If

                End If
                studetal.Visible = True
                ' tbl_host.Visible = True
            Else



                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not eligible for Renewal!!');window.location='Frm_home_renew.aspx';", True)

                studetal.Visible = False
                '    tbl_host.Visible = False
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



    Public Function persentage(ByVal mar1 As Integer, ByVal mar2 As Integer) As Integer
        Dim pers As Integer

        pers = (mar1 / mar2) * 100
        Return pers

    End Function
    Public Function average(ByVal mar1 As Integer, ByVal mar2 As Integer) As Integer
        Dim pers As Integer

        pers = (mar1 + mar2) / 2
        Return pers

    End Function







    Public Sub bind_yr(ByVal ddl As DropDownList, ByVal stu As String)
        Try
            SqlStr = "A_Get_Rmain_Yr"
            objdl.DDLFillyr(SqlStr, "byear", "ID", ddl, stu)
            'ddl.Items.Insert(0, New ListItem("--Select Year--", 0))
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
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).Enabled = False

            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = False
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = False
            End If

            DisableInputs(ctrl.Controls)
            btn_cancel.Enabled = True

        Next
    End Sub
    'Private Sub setnodata(ByVal ctrls As ControlCollection)
    '    For Each ctrl As Control In ctrls
    '        If TypeOf ctrl Is Label Then
    '            If DirectCast(ctrl, TextBox).Text = "" Then
    '                DirectCast(ctrl, TextBox).Text = "--No Data--"
    '            End If

    '        End If

    '        setnodata(ctrl.Controls)
    '    Next
    'End Sub


    Public Sub subvalidation()

        Try


            If rbl_sys.SelectedValue = "1" Then

                If rbl_result.SelectedValue = "1" Then
                    If m_1_1.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained marks.")
                        m_1_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If m_1_2.Text = "" Then
                        objdl.VBShowMess("Please Enter total marks.")
                        m_1_2.Focus()
                        flag = 1
                        Exit Sub
                    End If
                Else

                    If g_1.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained grades.")
                        g_1.Focus()
                        flag = 1
                        Exit Sub
                    End If

                    If g_1_1.Text = "" Then
                        objdl.VBShowMess("Please Enter Equivalent percentage.")
                        g_1_1.Focus()
                        flag = 1
                        Exit Sub
                    End If


                End If

            Else

                If rbl_result.SelectedValue = "1" Then

                    If m_1_1.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained marks.")
                        m_1_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If m_1_2.Text = "" Then
                        objdl.VBShowMess("Please Enter total marks.")
                        m_1_2.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If m_2_1.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained marks.")
                        m_2_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If m_2_2.Text = "" Then
                        objdl.VBShowMess("Please Enter total marks.")
                        m_2_2.Focus()
                        flag = 1
                        Exit Sub
                    End If





                Else

                    If g_1.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained grades.")
                        g_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If g_2.Text = "" Then
                        objdl.VBShowMess("Please Enter obtained grades.")
                        g_2.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If g_1_1.Text = "" Then
                        objdl.VBShowMess("Please Enter Equivalent percentage.")
                        g_1_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If Convert.ToDecimal(g_1_1.Text) >= 100 Then
                        objdl.VBShowMess("Please enter proper Equivalent percentage.")
                        g_1_1.Focus()
                        flag = 1
                        Exit Sub
                    End If

                    If g_2_1.Text = "" Then
                        objdl.VBShowMess("Please Enter Equivalent percentage.")
                        g_2_1.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If Convert.ToDecimal(g_2_1.Text) >= 100 Then
                        objdl.VBShowMess("Please enter proper Equivalent percentage.")
                        g_2_1.Focus()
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

    Public Sub validation()
        Try
            If Session("flag") <> 0 Then
                subvalidation()
            End If


            If (Txt_FIncome.Text = "") Then
                objdl.VBShowMess("Please Enter income of Father..")
                Txt_FIncome.Focus()
                flag = 1
                Exit Sub
            End If
            If occ_m.Text = "" Then

                objdl.VBShowMess("Please enter occupation of Mother")
                occ_m.Focus()
                flag = 1
                Exit Sub
            End If

            If occ_f.Text = "" Then

                objdl.VBShowMess("Please enter occupation of Father")
                occ_f.Focus()
                flag = 1
                Exit Sub
            End If

            'And (Txt_MIncome.Text = "0" Or Txt_MIncome.Text = "") And (Txt_OIncome.Text = "0" Or Txt_OIncome.Text = "")
            If (Txt_MIncome.Text = "") Then
                objdl.VBShowMess("Please Enter income of Mother..")
                Txt_MIncome.Focus()
                flag = 1
                Exit Sub
            End If


            If (Txt_OIncome.Text = "") Then
                objdl.VBShowMess("Please Enter Other income..")
                Txt_OIncome.Focus()
                flag = 1
                Exit Sub
            End If

            If Session("corona_eli") <> Nothing Then
                If Session("corona_eli") = "Y" Then
                Else
                    If (Convert.ToInt32(txt_income.Text) > 600000) Then
                        objdl.VBShowMess("You are not eligible for MYSY as your family total amount income is more than Rs 6 Lakhs.")
                        txt_income.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
            End If

            If Txt_en_no.Text.Length = 0 Then
                objdl.VBShowMess("Please enter proper enrollment Number.")
                Txt_en_no.Focus()
                flag = 1
                Exit Sub
            End If

            If DDLState.SelectedItem.Text = "--Select--" Then
                objdl.VBShowMess("Please Select Bank State..")
                DDLState.Focus()
                flag = 1
                Exit Sub
            End If

            If DDLDistrict.SelectedItem.Text = "--Select District--" Then
                objdl.VBShowMess("Please Select Bank District..")
                DDLDistrict.Focus()
                flag = 1
                Exit Sub
            End If




            If Txt_bank.Text = "" Then

                objdl.VBShowMess("Please enter bank name")
                Txt_bank.Focus()
                flag = 1
                Exit Sub
            End If


            If txt_branch.Text = "" Then

                objdl.VBShowMess("Please enter branch name")
                txt_branch.Focus()
                flag = 1
                Exit Sub
            End If



            If txt_ifsc.Text = "" Then

                objdl.VBShowMess("Please enter bank IFS code")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If

            Dim ifsc As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[A-Za-z]{4}0[A-Z0-9a-z]{6}$")
            Dim match3 As Match = ifsc.Match(txt_ifsc.Text)

            If match3.Success Then

            Else
                objdl.VBShowMess("Please enter proper 11 digit Bank IFS code")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If

            If TxtBankAC.Text = "" Then
                objdl.VBShowMess("Please enter savings bank acount details")
                TxtBankAC.Focus()
                flag = 1
                Exit Sub
            End If


            If txt_ifsc.Text.Trim <> txt_ifsc_conf.Text.Trim Then
                objdl.VBShowMess("Entered IFS code does not match with confirmed IFS code.")
                txt_ifsc.Focus()
                flag = 1
                Exit Sub
            End If

            If TxtBankAC.Text.Trim <> TxtBankAC_conf.Text.Trim Then
                objdl.VBShowMess("Entered Bank account no does not match with confirmed Bank account no.")
                TxtBankAC.Focus()
                flag = 1
                Exit Sub
            End If


            If txtRation.Text = "" Then
                objdl.VBShowMess("Please enter  Ration Card Number")
                txtRation.Focus()
                flag = 1
                Exit Sub
            End If

            If txt_rationmember.Text = "" Then
                objdl.VBShowMess("Please enter  Ration MemberID Number")
                txt_rationmember.Focus()
                flag = 1
                Exit Sub
            End If



            'End If
            If txtRation.Text <> "" Then
                If txtRation.Text.Length <> 15 Then

                    objdl.VBShowMess("Please enter correct 15 digit Ration Card Number")
                    txtRation.Focus()
                    flag = 1
                    Exit Sub
                End If
                If IsNumeric(txtRation.Text) <> True Then

                    objdl.VBShowMess("Please enter numeric Ration Card Number")
                    txtRation.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If


            If txt_rationmember.Text <> "" Then
                If txt_rationmember.Text.Length <> 18 Then

                    objdl.VBShowMess("Please enter correct 18 digit Ration MemberID Number")
                    txt_rationmember.Focus()
                    flag = 1
                    Exit Sub
                End If
                If IsNumeric(txt_rationmember.Text) <> True Then

                    objdl.VBShowMess("Please enter numeric RationMemberID Number")
                    txt_rationmember.Focus()
                    flag = 1
                    Exit Sub
                End If
            End If


            'If txt_aadhar.Text.Length <> 12 Then
            '    objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number.")
            '    txt_aadhar.Focus()
            '    flag = 1
            '    Exit Sub
            'End If

            'If txt_aadhar.Text.StartsWith("0") Or txt_aadhar.Text.StartsWith("1") Then

            '    objdl.VBShowMess("Please enter valid Aadhaar Number.")
            '    txt_aadhar.Focus()
            '    flag = 1
            '    Exit Sub
            'End If

            Dim regex As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex("^[a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1}$")
            Dim match2 As Match = regex.Match(txt_PANM.Text)

            If Convert.ToInt32(Txt_MIncome.Text) > 250000 Or Convert.ToInt32(Txt_MIncome.Text) = 250000 Then
                span_m.Visible = True
                'If txt_PANM.Text.Trim.Length > 0 Then
                If txt_PANM.Enabled <> False Then
                    If match2.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Mother Pan Card Number")
                        txt_PANM.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
                'End If
            Else
                span_m.Visible = False
            End If

            If txt_PANM.Text.Trim.Length > 0 Then
                If txt_PANM.Enabled <> False Then
                    If match2.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Mother Pan Card Number")
                        txt_PANM.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If
            End If



            Dim match As Match = regex.Match(txt_PANF.Text)

            If Convert.ToInt32(Txt_FIncome.Text) > 250000 Or Convert.ToInt32(Txt_FIncome.Text) = 250000 Then
                span_f.Visible = True
                'If txt_PANF.Text.Trim.Length > 0 Then

                If txt_PANF.Enabled <> False Then
                    If match.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Father Pan Card Number")
                        txt_PANF.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If

                'End If
            Else
                span_f.Visible = False


            End If
            If txt_PANF.Text.Trim.Length > 0 Then

                If txt_PANF.Enabled <> False Then
                    If match.Success Then

                    Else
                        objdl.VBShowMess("Please enter proper 10 digit Father Pan Card Number")
                        txt_PANF.Focus()
                        flag = 1
                        Exit Sub
                    End If
                End If

            End If


            'If rbl_aadhar.SelectedValue <> "1" And rbl_aadhar.SelectedValue <> "0" Then
            '    objdl.VBShowMess("Please select Aadhar card detail.")
            '    rbl_aadhar.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            'If rbl_ration.SelectedValue <> "1" And rbl_ration.SelectedValue <> "0" Then
            '    objdl.VBShowMess("Please select Ration card detail.")
            '    rbl_ration.Focus()
            '    flag = 1
            '    Exit Sub
            'End If

            If rbl_itr.SelectedValue <> "Y" And rbl_itr.SelectedValue <> "N" Then
                objdl.VBShowMess("Please select ITR option.")
                rbl_itr.Focus()
                flag = 1
                Exit Sub
            End If

            'If rbl_aadhar.SelectedValue = "1" Then



            'End If

            'If rbl_ration.SelectedValue = "1" Then
            '    If txt_ration.Text.Length = 0 Then
            '        objdl.VBShowMess("Please enter proper Ration Card Number.")
            '        txt_ration.Focus()
            '        flag = 1
            '        Exit Sub
            '    End If
            'End If

















            'If txt_ration.Text.Length <> 15 Then

            '    objdl.VBShowMess("Please enter correct 15 digit Ration Card Number.")
            '    txt_ration.Focus()
            '    flag = 1
            '    Exit Sub
            'End If


            'If DDLBank.SelectedItem.Text = "--Select Bank--" Then
            '    objdl.VBShowMess("Please Select Bank..")
            '    DDLBank.Focus()
            '    flag = 1
            '    Exit Sub
            'End If
            'If DDLBranch.SelectedItem.Text = "--Select Branch--" Then
            '    objdl.VBShowMess("Please Select Bank Branch..")
            '    DDLBranch.Focus()
            '    flag = 1
            '    Exit Sub
            'End If















            If rbl_sys.SelectedValue <> "1" And rbl_sys.SelectedValue <> "0" Then

                objdl.VBShowMess("Please select exam system type.")
                flag = 1
                Exit Sub
            End If

            If rbl_result.SelectedValue <> "1" And rbl_result.SelectedValue <> "0" Then

                objdl.VBShowMess("Please select result system type.")
                flag = 1
                Exit Sub
            End If



            If rdl_attendance.SelectedValue <> "Y" And rdl_attendance.SelectedValue <> "N" Then

                objdl.VBShowMess("Please answer attendance inquiry.")
                flag = 1
                Exit Sub
            End If

            If rdl_discipline.SelectedValue <> "Y" And rdl_discipline.SelectedValue <> "N" Then

                objdl.VBShowMess("Please answer Disciplinary action inquiry.")
                flag = 1
                Exit Sub
            End If

            If rdl_discipline.SelectedValue = "Y" Then

                If txt_desp_det.Text = "" Then
                    objdl.VBShowMess("Please enter Disciplinary action details")
                    txt_desp_det.Focus()
                    flag = 1
                    Exit Sub
                End If

            End If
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
                        objdl.VBShowMess("Please Select district.")
                        ddlCDistrict.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If ddlCTaluka.SelectedValue = 0 Then
                        objdl.VBShowMess("Please Select taluka.")
                        ddlCTaluka.Focus()
                        flag = 1
                        Exit Sub
                    End If
                    If ddlVillage.SelectedValue = 0 Then
                        objdl.VBShowMess("Please Select city/village..")
                        ddlVillage.Focus()
                        flag = 1
                        Exit Sub
                    End If

                End If
            End If


            If txt_tut_fees.Text = "" Then
                objdl.VBShowMess("Please enter tution fees.")
                txt_tut_fees.Focus()
                flag = 1
                Exit Sub
            End If


            If txt_oth_fees.Text = "" Then
                objdl.VBShowMess("Please enter other fees.")
                txt_oth_fees.Focus()
                flag = 1
                Exit Sub
            End If


            If txt_Tot_fees.Text = "" Then
                objdl.VBShowMess("Please enter fees data.")
                txt_Tot_fees.Focus()
                flag = 1
                Exit Sub
            End If

            If rd_resultmarksheet.SelectedValue = "" Or rd_resultmarksheet.SelectedValue = "0" Then
                objdl.VBShowMess("Select Do you have marksheet or not ..")
                rd_resultmarksheet.Focus()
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





    Public Sub Check_renew_lock(ByVal stid As String, ByVal renid As Integer)
        Try
            Dim lock As String
            Dim ds As New DataSet
            ds = objdl.Check_renew_lock(stid, renid)
            lock = ""
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
                If lock = "N" Then
                    lbl_lock_status.Text = "Your Application is in Edit Mode"
                    'fetch_renewdata(stid)
                    img_unlock.Visible = True
                    ing_lock.Visible = False
                    btn_save.Visible = True
                    btn_save.Text = "Update"

                ElseIf lock = "Y" Then
                    lbl_lock_status.Text = "Your Application is Locked"
                    ' fetch_renewdata(stid)
                    ing_lock.Visible = True
                    img_unlock.Visible = False
                    btn_save.Visible = True
                    btn_save.Text = "Update"
                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("Your Application is locked so you can not update your data.")
                    'btn_cancel.Enabled = True

                End If
            Else
                lbl_lock_status.Text = "Your Application is in Fresh Mode"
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




    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            Dim Rec_doc As String = "FE,RE,SC,IC,AD,LF"

            validation()
            If flag = 1 Then
                Exit Sub
            End If
            ds3 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            objadd.renewal_id = retdiff
            objadd.StudentId = Session("StudentId")
            objadd.renewal_yr_no = ds3.Tables(0).Rows(0)("ID")
            objadd.Bank_name = Txt_bank.Text
            objadd.Branch_name = txt_branch.Text
            objadd.Bank_ifsc_code = txt_ifsc_conf.Text
            objadd.Bank_district = DDLDistrict.SelectedItem.Text
            objadd.Bank_AC = TxtBankAC_conf.Text

            objadd.Bank_state = DDLState.SelectedValue
            objadd.STATE_CD = DDLState.SelectedValue
            'objadd.percentage = txt_stu_last_marks.Text
            objadd.Yr_Tut_Fees = txt_tut_fees.Text
            objadd.Enroll_no = Txt_en_no.Text

            objadd.PAN_Mother = txt_PANM.Text

            objadd.Father_Income = IIf(IsDBNull(Txt_FIncome.Text) Or Txt_FIncome.Text = "", 0, Txt_FIncome.Text)
            objadd.Mother_Income = IIf(IsDBNull(Txt_MIncome.Text) Or Txt_MIncome.Text = "", 0, Txt_MIncome.Text)
            objadd.Other_Income = IIf(IsDBNull(Txt_OIncome.Text) Or Txt_OIncome.Text = "", 0, Txt_OIncome.Text)
            objadd.Father_proffession_othr = occ_f.Text
            objadd.Mother_proffession_othr = occ_m.Text
            objadd.Total_Income = Val(objadd.Father_Income) + Val(objadd.Mother_Income) + Val(objadd.Other_Income)
            objadd.ration_card_no = txtRation.Text
            objadd.ration_memberid = txt_rationmember.Text

            If Not (txt_oth_fees.Text = "") Then
                objadd.Yr_Oth_Fees = txt_oth_fees.Text
            Else
                objadd.Yr_Oth_Fees = 0
            End If



            objadd.Yr_Tot_Fees = txt_Tot_fees.Text

            Dim mp1 As Single = 0
            Dim mp2 As Single = 0
            Dim mp3 As Single = 0


            Dim k As Integer = Nothing


            If txt_PANF.Text.Trim <> "" Then
                objadd.PAN_Father = txt_PANF.Text
                Rec_doc = Rec_doc + ",PF"
            Else
                objadd.PAN_Father = ""
                Rec_doc = Rec_doc.Replace(",PF", "")
            End If

            If txt_PANM.Text.Trim <> "" Then
                objadd.PAN_Mother = txt_PANM.Text
                Rec_doc = Rec_doc + ",PM"
            Else
                objadd.PAN_Mother = ""
                Rec_doc = Rec_doc.Replace(",PM", "")
            End If


            'If txt_ration.Text.Count > 1 Then
            '    ' If Not (txt_ration.Text = "" And txt_ration.Text = "0") Then
            '    objadd.ration_card_no = txt_ration.Text
            '    Rec_doc = Rec_doc + ",RC"
            'Else
            '    objadd.ration_card_no = ""
            '    Rec_doc = Rec_doc.Replace(",RC", "")
            'End If







            If rbl_sys.SelectedValue = "1" Then

                objadd.Result_system = "Y"
                Rec_doc = Rec_doc + ",LM"
                Rec_doc = Rec_doc.Replace(",EM,OM", "")
                If rbl_result.SelectedValue = "1" Then


                    objadd.sem1_obtain = Convert.ToSingle(m_1_1.Text)
                    objadd.sem1_total = Convert.ToSingle(m_1_2.Text)
                    objadd.sem1_eq = Convert.ToSingle(m_1_3.Text)
                    objadd.percentage = Convert.ToSingle(m_1_3.Text)
                    mp3 = Convert.ToSingle(m_1_3.Text)
                    objadd.Exam_system = "M"



                Else
                    objadd.sem1_gr = Convert.ToSingle(g_1.Text)
                    objadd.sem1_eq = Convert.ToSingle(g_1_1.Text)
                    objadd.percentage = Convert.ToSingle(g_1_1.Text)
                    mp3 = Convert.ToSingle(g_1_1.Text)
                    objadd.Exam_system = "G"
                    objadd.Spi_from = Convert.ToInt32(ddl_g_1.SelectedValue)

                End If



            Else

                objadd.Result_system = "S"
                Rec_doc = Rec_doc + ",EM,OM"
                Rec_doc = Rec_doc.Replace(",LM", "")
                If rbl_result.SelectedValue = "1" Then

                    mp1 = Convert.ToSingle(m_1_3.Text)
                    mp2 = Convert.ToSingle(m_2_3.Text)

                    objadd.sem1_obtain = Convert.ToSingle(m_1_1.Text)
                    objadd.sem1_total = Convert.ToSingle(m_1_2.Text)
                    objadd.sem2_obtain = Convert.ToSingle(m_2_1.Text)
                    objadd.sem2_total = Convert.ToSingle(m_2_2.Text)
                    objadd.sem1_eq = mp1
                    objadd.sem2_eq = mp2

                    mp3 = (mp1 + mp2) / 2
                    objadd.percentage = mp3
                    objadd.Exam_system = "M"


                Else
                    mp1 = Convert.ToSingle(g_1_1.Text)
                    mp2 = Convert.ToSingle(g_2_1.Text)

                    objadd.sem1_gr = Convert.ToSingle(g_1.Text)
                    objadd.sem2_gr = Convert.ToSingle(g_2.Text)
                    objadd.sem1_eq = Convert.ToSingle(g_1_1.Text)
                    objadd.sem2_eq = Convert.ToSingle(g_2_1.Text)

                    mp3 = (mp1 + mp2) / 2
                    objadd.percentage = mp3
                    objadd.Exam_system = "G"
                    objadd.Spi_from = Convert.ToInt32(ddl_g_1.SelectedValue)

                End If


            End If

            If mp3 < 50 Then
                objdl.VBShowMess("You are not eligible (Equivalent percentage)")
                Exit Sub
            End If
            objadd.Atten_above75 = rdl_attendance.SelectedValue
            objadd.Desp_action = rdl_discipline.SelectedValue

            If rdl_discipline.SelectedValue = "Y" Then

                objadd.desciplne_detail = txt_desp_det.Text


            Else
                objadd.desciplne_detail = ""


            End If


            objadd.hostel_status = rbl_hostel.SelectedValue

            Rec_doc = Rec_doc.Replace(",HF", "")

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

            'If (Convert.ToInt32(txt_income.Text) > 250000) Or (Convert.ToInt32(txt_income.Text) = 250000) Then
            '    Rec_doc = Rec_doc + ",IA"
            '    Rec_doc = Rec_doc + ",IT"
            '    objadd.itr_flag = "N"

            'Else
            '    Rec_doc = Rec_doc.Replace(",IA", "")
            '    Rec_doc = Rec_doc.Replace(",IT", "")
            '    If rbl_itr.SelectedValue = "Y" Then
            '        Rec_doc = Rec_doc + ",IA"
            '        Rec_doc = Rec_doc + ",IT"
            '        objadd.itr_flag = "Y"
            '    Else
            '        objadd.itr_flag = "N"
            '        Rec_doc = Rec_doc + ",IT"
            '    End If


            'End If



            If rd_resultmarksheet.SelectedValue = "Y" Then
                objadd.resultmarksheet = rd_resultmarksheet.SelectedValue
                Rec_doc = Rec_doc + ",RM"
                Rec_doc = Rec_doc.Replace(",AN9", "")
            Else
                objadd.resultmarksheet = rd_resultmarksheet.SelectedValue
                Rec_doc = Rec_doc + ",AN9"
                Rec_doc = Rec_doc.Replace(",RM", "")

            End If

            'If Session("remdoc") = Nothing Then
            objadd.Req_Document = Rec_doc
            objadd.Remain_Document = Rec_doc
            'Else
            'objadd.Req_Document = Session("remdoc")
            'objadd.Remain_Document = Session("remdoc")
            'End If






            ' objadd.aadhar_no = txt_aadhar.Text
            'objadd.ration_card_no = txt_ration.Text
            'objadd.Aadhaar_Mother = txt_maadh.Text
            'objadd.Aadhaar_Father = txt_faadh.Text






            If btn_save.Text = "Save" Then
                retVal = objdl.insert_renew_new(objadd, "I")
                If retVal <> 0 Then
                    'Msg = "Your Admission application has  been successfully registered."
                    'objdl.VBShowMess(Msg)
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully registered.');window.location='Frm_home_renew.aspx';", True)
                    'Response.Redirect("Frm_home_renew.aspx")
                    'fetch_admissiondata(Session("StudentId"))
                    btn_save.Text = "Update"
                    'Response.Redirect("Frm_home.aspx")

                Else
                    Msg = "Your Admission application is not registered please try again."
                    objdl.VBShowMess(Msg)
                End If

            Else
                retVal = objdl.insert_renew_new(objadd, "U")

                If retVal <> 0 Then
                    'Msg = "Your Admission application has been successfully Updated.."
                    'objdl.VBShowMess(Msg)
                    'Response.Redirect("Frm_home_renew.aspx")
                    'fetch_admissiondata(Session("StudentId"))
                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application has been successfully Updated.');window.location='Frm_home_renew.aspx';", True)
                Else
                    Msg = "Your Admission application is not registered please try again."
                    objdl.VBShowMess(Msg)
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

    Protected Sub rbl_result_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_result.SelectedIndexChanged

        Try
            'm3.Visible = False
            'gr3.Visible = False
            If rbl_sys.SelectedValue = "1" Or rbl_sys.SelectedValue = "0" Then
                Session("flag") = 1
            End If

            If rbl_sys.SelectedValue = "1" Or rbl_sys.SelectedValue = "0" Then


                If rbl_result.SelectedValue = "1" Then
                    ma_row.Visible = True
                    gr_row.Visible = False

                    If rbl_sys.SelectedValue = "1" Then
                        m1.Visible = True
                        m2.Visible = False
                        ' sem1.Text = "Year " + incy.ToString()
                        sem1.Text = "last year"
                        m_1_1.Text = ""
                        m_1_2.Text = ""
                        m_1_3.Text = ""


                    Else
                        m1.Visible = True
                        m2.Visible = True
                        m_1_1.Text = ""
                        m_1_2.Text = ""
                        m_1_3.Text = ""
                        m_2_1.Text = ""
                        m_2_2.Text = ""
                        m_2_3.Text = ""
                        'sem1.Text = "Semester " + inc1.ToString()
                        'sem2.Text = "Semester " + inc2.ToString()
                        sem1.Text = "last odd semester"
                        sem2.Text = "last even semester"
                    End If

                Else
                    ma_row.Visible = False
                    gr_row.Visible = True


                    If rbl_sys.SelectedValue = "1" Then
                        gr1.Visible = True
                        gr2.Visible = False
                        'sp1.Text = "Year " + incy.ToString()
                        sp1.Text = "last year"
                        g_1.Text = ""
                        ddl_g_1.SelectedValue = "5"
                        g_1_1.Text = ""


                    Else
                        gr1.Visible = True
                        gr2.Visible = True
                        'sp1.Text = "Semester " + inc1.ToString()
                        'sp2.Text = "Semester " + inc2.ToString()
                        sp1.Text = "last odd semester"
                        sp2.Text = "last even semester"
                        g_1.Text = ""
                        ddl_g_1.SelectedValue = "5"
                        g_2.Text = ""
                        ddl_g_2.SelectedValue = "5"
                        g_1_1.Text = ""
                        g_2_1.Text = ""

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

    Protected Sub rbl_sys_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_sys.SelectedIndexChanged

        Try
            If rbl_result.SelectedValue = "1" Or rbl_result.SelectedValue = "0" Then
                Session("flag") = 1
            End If



            If rbl_result.SelectedValue = "1" Or rbl_result.SelectedValue = "0" Then



                If rbl_sys.SelectedValue = "1" Then
                    If rbl_result.SelectedValue = "1" Then
                        ma_row.Visible = True
                        gr_row.Visible = False
                        m1.Visible = True
                        m2.Visible = False
                        ' m3.Visible = True
                        ' sem1.Text = "Year " + incy.ToString()
                        sem1.Text = "last year"
                        m_1_1.Text = ""
                        m_1_2.Text = ""
                        m_1_3.Text = ""

                    Else
                        ma_row.Visible = False
                        gr_row.Visible = True
                        gr1.Visible = True
                        gr2.Visible = False
                        ' gr3.Visible = True
                        g_1.Text = ""
                        g_1_1.Text = ""
                        ddl_g_1.SelectedValue = "5"

                        ' sp1.Text = "Year " + incy.ToString()
                        sp1.Text = "last year"
                    End If

                Else
                    If rbl_result.SelectedValue = "1" Then
                        ma_row.Visible = True
                        gr_row.Visible = False
                        m1.Visible = True
                        m2.Visible = True
                        ' m3.Visible = True
                        m_1_1.Text = ""
                        m_1_2.Text = ""
                        m_1_3.Text = ""
                        m_2_1.Text = ""
                        m_2_2.Text = ""
                        m_2_3.Text = ""

                        'sem1.Text = "Semester " + inc1.ToString()
                        'sem2.Text = "Semester " + inc2.ToString()
                        sem1.Text = "last odd semester"
                        sem2.Text = "last even semester"
                    Else
                        ma_row.Visible = False
                        gr_row.Visible = True
                        gr1.Visible = True
                        gr2.Visible = True
                        ' gr3.Visible = True
                        g_1.Text = ""
                        ddl_g_1.SelectedValue = "5"
                        g_2.Text = ""
                        ddl_g_2.SelectedValue = "5"
                        g_1_1.Text = ""
                        g_2_1.Text = ""

                        'sp1.Text = "Semester " + inc1.ToString()
                        'sp2.Text = "Semester " + inc2.ToString()
                        sp1.Text = "last odd semester"
                        sp2.Text = "last even semester"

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



    Protected Sub m_1_2_TextChanged(sender As Object, e As EventArgs) Handles m_1_2.TextChanged, m_2_2.TextChanged
        Try
            Dim m11 As Integer
            Dim m12 As Integer
            Dim m13 As Single

            If m_1_1.Text <> "" Then
                m11 = Convert.ToInt32(m_1_1.Text)
            Else
                m11 = 0
            End If
            If m_1_2.Text <> "" Then
                m12 = Convert.ToInt32(m_1_2.Text)
            Else
                m12 = 0
            End If


            If m12 <> 0 And m11 <= m12 Then

                m13 = (m11 / m12) * 100
                m_1_3.Text = m13.ToString()

                If rbl_sys.SelectedValue = "1" Then
                    'm_3_1.Text = m13.ToString()
                    'sem3.Text = "Average marks"

                End If


            Else
                m_1_3.Text = ""
                Msg = "Total Marks can’t be less than obtained Marks"
                objdl.VBShowMess(Msg)
                m_1_2.Text = ""
                m_1_2.Focus()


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

    Protected Sub m_1_1_TextChanged(sender As Object, e As EventArgs) Handles m_1_1.TextChanged
        Try
            Dim m11 As Integer
            Dim m12 As Integer
            Dim m13 As Single

            If m_1_1.Text <> "" Then
                m11 = Convert.ToInt32(m_1_1.Text)
            Else
                m11 = 0
            End If
            If m_1_2.Text <> "" Then
                m12 = Convert.ToInt32(m_1_2.Text)
            Else
                m12 = 0
            End If

            If m_1_2.Text <> "" Then


                If m12 <> 0 And m11 <= m12 Then

                    m13 = (m11 / m12) * 100
                    m_1_3.Text = m13.ToString()

                Else

                    m_1_3.Text = ""

                    Msg = "Total Marks can’t be less than obtained Marks"
                    objdl.VBShowMess(Msg)
                End If

            End If
            'm_1_2.Focus()
            SetFocus(m_1_2)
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

    Protected Sub m_2_1_TextChanged(sender As Object, e As EventArgs) Handles m_2_1.TextChanged
        Try
            Dim m21 As Integer
            Dim m22 As Integer
            Dim m23 As Single

            If m_2_1.Text <> "" Then
                m21 = Convert.ToInt32(m_2_1.Text)
            Else
                m21 = 0
            End If
            If m_2_2.Text <> "" Then
                m22 = Convert.ToInt32(m_2_2.Text)
            Else
                m22 = 0
            End If

            If m_2_2.Text <> "" Then


                If m22 <> 0 And m21 <= m22 Then

                    m23 = (m21 / m22) * 100
                    m_2_3.Text = m23.ToString()

                Else
                    m_2_3.Text = ""
                    Msg = "Total Marks can’t be less than obtained Marks"
                    objdl.VBShowMess(Msg)
                End If
            End If
            m_2_2.Focus()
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

    Protected Sub m_2_2_TextChanged(sender As Object, e As EventArgs) Handles m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged, m_2_2.TextChanged
        Try
            Dim m21 As Integer
            Dim m22 As Integer
            Dim m23 As Single
            Dim m13 As Single
            Dim tot As Single

            If m_2_1.Text <> "" Then
                m21 = Convert.ToInt32(m_2_1.Text)
            Else
                m21 = 0
            End If
            If m_2_2.Text <> "" Then
                m22 = Convert.ToInt32(m_2_2.Text)
            Else
                m22 = 0
            End If


            If m22 <> 0 And m21 <= m22 Then

                m23 = (m21 / m22) * 100
                m_2_3.Text = m23.ToString()


                If m_1_3.Text <> "" Then
                    m13 = m_1_3.Text
                    tot = (m23 + m13) / 2
                    'm_3_1.Text = tot
                    'sem3.Text = "Average marks"


                End If



            Else
                m_2_3.Text = ""
                Msg = "Total Marks can’t be less than obtained Marks"
                objdl.VBShowMess(Msg)
                m_2_2.Text = ""
                m_2_2.Focus()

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
















    Protected Sub ddl_g_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_g_1.SelectedIndexChanged
        If rbl_sys.SelectedValue = "0" Then
            If ddl_g_1.SelectedValue = 5 Then
                ddl_g_2.SelectedValue = 5


            Else
                ddl_g_2.SelectedValue = 10


            End If

        End If


    End Sub

    Protected Sub ddl_g_2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_g_2.SelectedIndexChanged

        If rbl_sys.SelectedValue = "0" Then
            If ddl_g_2.SelectedValue = 5 Then
                ddl_g_1.SelectedValue = 5


            Else
                ddl_g_1.SelectedValue = 10


            End If
        End If




    End Sub

    Protected Sub rdl_discipline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdl_discipline.SelectedIndexChanged
        If rdl_discipline.SelectedValue = "Y" Then
            dis1.Visible = True
            txt_desp_det.Text = ""
        Else
            dis1.Visible = False





        End If



    End Sub

    Protected Sub rdl_attendance_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub g_1_TextChanged(sender As Object, e As EventArgs) Handles g_1.TextChanged

        Dim txtnum As Single = g_1.Text
        Dim ddlnum As Single = ddl_g_1.SelectedValue
        If ddlnum < txtnum Then
            Msg = "Obtained grades cannot be higher than total grades"
            objdl.VBShowMess(Msg)
            g_1.Text = ""
            g_1.Focus()
        End If




    End Sub

    Protected Sub g_2_TextChanged(sender As Object, e As EventArgs) Handles g_2.TextChanged

        Dim txtnum As Single = g_2.Text
        Dim ddlnum As Single = ddl_g_2.SelectedValue
        If ddlnum < txtnum Then
            Msg = "Obtained grades cannot be higher than total grades"
            objdl.VBShowMess(Msg)
            g_2.Text = ""
            g_2.Focus()
        End If


    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_home_renew.aspx")
    End Sub
    Private Sub Bind_BankAC()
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
    End Sub
    Private Sub BindState()
        DDLState.Items.Clear()
        DDLState.DataSource = objdl.GET_State()
        DDLState.DataTextField = "State"
        DDLState.DataValueField = "Code"
        DDLState.DataBind()

        DDLState.SelectedValue = 24
    End Sub
    Private Sub BindDistrict(ByVal StateId As Int16)

        DDLDistrict.Items.Clear()
        DDLDistrict.DataSource = objdl.get_District(StateId)
        DDLDistrict.DataTextField = "DIST_NM"
        DDLDistrict.DataValueField = "DIST_NM"

        DDLDistrict.DataBind()

        '================================= Aashish 03/09/2014============================================================

        'DDLDistrict.Items.Insert(0, New ListItem("--Select--", 0))
        'DDLDistrict.SelectedValue = 0



        '================================= Aashish 03/09/2014============================================================


    End Sub

    'Private Sub BindBank()


    '    DDLBank.Items.Clear()
    '    DDLBank.DataSource = objdl.get_Bank()
    '    DDLBank.DataTextField = "Bank_NM"
    '    DDLBank.DataValueField = "Bank_CD"
    '    DDLBank.DataBind()
    '    '================================= Aashish 03/09/2014============================================================

    '    'DDLBank.Items.Insert(0, New ListItem("--Select--", 0))
    '    'DDLBank.SelectedValue = 0

    '    '================================= Aashish 03/09/2014============================================================




    'End Sub
    'Private Sub bindbranch(ByVal Dist As Int16, ByVal Bank As String)


    '    DDLBranch.Items.Clear()
    '    Dim dsbr As DataSet = objdl.Get_Branch(Dist, Bank)


    '    DDLBranch.DataSource = dsbr
    '    DDLBranch.DataTextField = "Bank_NM"
    '    DDLBranch.DataValueField = "ID"
    '    DDLBranch.DataBind()
    '    Dim branch As String
    '    For i As Integer = 0 To dsbr.Tables(0).Rows.Count - 1
    '        branch = dsbr.Tables(0).Rows(i)("Bank_NM").ToString()

    '        If branch = "" Then
    '            Exit For
    '        End If

    '    Next

    '    If branch = "" Then
    '        objdl.VBShowMess("Branch of selected bank is not available in this district.")
    '        'ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Branch of selected bank is not available in selected district.')</script>")
    '        'btnSave.Enabled = False
    '    End If
    '    '================================= Aashish 03/09/2014============================================================

    '    'DDLBranch.Items.Insert(0, New ListItem("--Select--", 0))
    '    'DDLBranch.SelectedValue = 0

    '    '================================= Aashish 03/09/2014============================================================





    'End Sub





    Protected Sub DDLState_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLState.SelectedIndexChanged

        'commented for testing porpose for testing and change in requirement
        '  bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
        '================================= Aashish 03/09/2014============================================================
        DDLDistrict.Items.Clear()
        BindDistrict(DDLState.SelectedValue)
        DDLDistrict.Items.Insert(0, New ListItem("--Select District--", 0))
        DDLDistrict.SelectedValue = 0

        'DDLBank.Items.Clear()
        'DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
        'DDLBank.SelectedValue = 0

        'DDLBranch.Items.Clear()
        'DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
        'DDLBranch.SelectedValue = 0

        'If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
        'Else
        '    ifsc.Visible = False
        'End If
        '================================= Aashish 03/09/2014============================================================

    End Sub

    Protected Sub DDLDistrict_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLDistrict.SelectedIndexChanged
        'commented for testing porpose for testing and change in requirement
        ' bindbranch(DDLDistrict.SelectedValue, DDLBank.SelectedValue)
        '================================= Aashish 03/09/2014============================================================
        'DDLBank.Items.Clear()
        'BindBank()


        'DDLBank.Items.Insert(0, New ListItem("--Select Bank--", 0))
        'DDLBank.SelectedValue = 0

        'DDLBranch.Items.Clear()
        'DDLBranch.Items.Insert(0, New ListItem("--Select Branch--", 0))
        'DDLBranch.SelectedValue = 0

        'If (DDLBank.SelectedItem.Text <> "--Select Bank--" And DDLDistrict.SelectedItem.Text <> "--Select District--" And DDLBranch.SelectedItem.Text <> "--Select Branch--") Then
        'Else
        '    ifsc.Visible = False
        'End If


        '================================= Aashish 03/09/2014============================================================
    End Sub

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
    'End Sub


    'Protected Sub DDLBranch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBranch.SelectedIndexChanged
    '    If (DDLBank.SelectedItem.Text <> "--Select--" And DDLDistrict.SelectedItem.Text <> "--Select--" And DDLBranch.SelectedItem.Text <> "--Select--") Then
    '        ifsc.Visible = True
    '        Dim ifscdta As DataSet
    '        ifscdta = objdl.get_Bank_ifsc(DDLDistrict.SelectedValue, DDLBank.SelectedValue, DDLBranch.SelectedValue)
    '        lbl_ifsc.Text = ifscdta.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
    '    Else
    '        ifsc.Visible = False

    '    End If

    'End Sub

    'Protected Sub rbl_aadhar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_aadhar.SelectedIndexChanged
    '    If rbl_aadhar.SelectedValue = 1 Then
    '        r_aad.Visible = True

    '    Else
    '        r_aad.Visible = False

    '    End If
    'End Sub

    'Protected Sub rbl_ration_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_ration.SelectedIndexChanged
    '    If rbl_ration.SelectedValue = 1 Then
    '        r_rat.Visible = True

    '    Else
    '        r_rat.Visible = False

    '    End If
    'End Sub

    Protected Sub rbl_hostel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hostel.SelectedIndexChanged
        If rbl_hostel.SelectedValue = "Y" Then
            pnl_hostel_data.Visible = True
        Else
            pnl_hostel_data.Visible = False

        End If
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

    'Protected Sub rbl_sh_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_sh.SelectedIndexChanged
    '    If rbl_sh.SelectedValue = "Y" Then

    '        pnl_hostel_data.Enabled = False
    '    Else
    '        pnl_hostel_data.Enabled = True

    '    End If


    'End Sub


End Class