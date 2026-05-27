Imports System.Data.SqlClient
Imports System.Data
Imports System.Globalization
Imports System.Net
Imports System.Configuration
Imports System.IO

Imports System.Xml
Imports System.Security.Cryptography.X509Certificates
Imports System.Net.Security
Imports System.Collections

Public Class Frm_aad_ver
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, Aadharno, strResult As String
    Dim da As New SqlDataAdapter
    'Dim irtn As Integer
    Dim irtn As Long
    Dim ds As DataSet
    Private verify As AadharVerifySJED

    Private Sub Frm_aad_ver(sender As Object, e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())

            divDocVerification.Visible = True
            divStudentDetails.Visible = False
            div_btn.Visible = False
            pnl_barcode.Visible = True

            Dim objAdminService As New mysystat
            ds = objAdminService.Getstat("01/03/2017")
            '**************************************code for disavle menu**********************************
            'Session("UserName") = "Aashish"
            'Session("UserID") = 20
            'Session("Designation") = "Senior Technical Director"
            'If Session("Designation") = "Senior Technical Director" Then
            '    ' Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
            '    '    mnu.Items(2).ChildItems(0).Enabled = False
            '    '**************or ***************

            '    ' TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(2)
            '    For Each item__1 As MenuItem In TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items
            '        If item__1.Text.Contains("Action") Then
            '            Dim str As String = item__1.ChildItems(1).Text
            '            item__1.ChildItems.RemoveAt(1)

            '        End If
            '    Next
            'End If
        End If
    End Sub
    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================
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
            ViewState("strid") = strid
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
                bind()
            End If



        End If



    End Sub
    Public Sub bind()
        Dim ds As New DataSet
        Dim ds3 As New DataSet
        Dim mstr As String

        Dim [get] As New DataTable()
        Dim totalvalid As Integer = 0
        Dim totalinvalid As Integer = 0
        Dim dt As New DataTable()
        Dim dtinvalid As New DataTable()






        dt.Columns.AddRange(New DataColumn(6) {New DataColumn("Aadhar_No", GetType(String)), New DataColumn("Name", GetType(String)), New DataColumn("Gender", GetType(String)), New DataColumn("DOB", GetType(String)), New DataColumn("Address", GetType(String)), New DataColumn("MobileNo", GetType(String)), _
         New DataColumn("AadharImage", GetType(Byte()))})


        dtinvalid.Columns.AddRange(New DataColumn(0) {New DataColumn("Aadhar_No", GetType(String))})



        '-------To check Whether StudentID exists in Student Registeration Table or Not----'
        ds3 = objdl.Check_StuID(strid)
        'If ds3.Tables(0).Rows(0)("StudentId") > 0 Then

        '=================================================================================10feb2016

        If ds3.Tables(2).Rows.Count > 0 Then
            mstr = "This student is blocked due to this reason: " + ds3.Tables(2).Rows(0)("Block_reason").ToString

            objdl.VBShowMess(mstr)
            Exit Sub


        End If
        '===================================================================================10feb2016
        'Aadharno = ds3.Tables(0).Rows(0)("aadhar_no").ToString
        Aadharno = "793161305783"
        Dim objResponse As WebResponse = Nothing
        Dim url As String = Nothing

        url = "https://gogaua.gujarat.gov.in/GetAadhaarData/getAadhaarData/FCSAUA0001/PublicFCS/" + Aadharno
        'url = "https://gogaua.gujarat.gov.in/GetAadhaarData/getAadhaarData/EDUAUA0001/PublicEDU/" + Aadharno;




        Dim objRequest As WebRequest = HttpWebRequest.Create(url)
        objResponse = objRequest.GetResponse()
        '843828317277
        Using sr As New StreamReader(objResponse.GetResponseStream())
            strResult = sr.ReadToEnd()
            sr.Close()
        End Using

        Dim STR As String() = Nothing

        If Not String.IsNullOrEmpty(strResult) Then
            STR = strResult.Split("|"c)

            If STR(0).ToString().Trim() = "Y" Then

                Dim inputString As String = STR(25)
                Dim bytes As [Byte]() = Nothing
                If inputString.Trim().ToLower() <> "null" AndAlso inputString.Trim().ToLower() <> "" Then
                    inputString = inputString.Replace("\r\n", String.Empty)
                    inputString = inputString.Replace(" ", String.Empty)
                    inputString = inputString.Replace("-", "+")
                    inputString = inputString.Replace("_", "/")
                    inputString = inputString.Replace("\/", "/")
                    inputString = inputString.Substring(1, inputString.Length - 2)


                    bytes = Convert.FromBase64String(inputString)
                End If
                Dim Addresstmp As String() = (STR(11).ToString().Trim() + "," + STR(13).ToString().Trim() + "," + STR(17).ToString().Trim() + "," + STR(19).ToString().Trim() + "," + STR(21).ToString().Trim() + "," + STR(23).ToString().Trim() + "," + STR(24).ToString().Trim()).Split(","c)
                Dim aadrfinal As String = String.Empty
                'List<string> tempListaddr = new List<string>();
                Dim tempListaddr As New StringBuilder()
                For Each addr As String In Addresstmp
                    If (Not String.IsNullOrEmpty(addr.Trim())) AndAlso addr.Trim().ToLower() <> "null" Then
                        tempListaddr.Append(addr & Convert.ToString(","))
                        ' tempListaddr.Add(addr + ",");
                    End If
                Next
                aadrfinal = tempListaddr.ToString().TrimEnd(","c)

                dt.Rows.Add(STR(1).ToString().Trim(), STR(3).ToString().Trim(), STR(6).ToString().Trim(), STR(5).ToString().Trim(), aadrfinal.Trim(), STR(7).ToString().Trim(), _
                 bytes)

                'totalvalid += 1
         
                'lbl_uname.Text = STR(3).ToString().Trim()
                'lbl_umob.Text = STR(7).ToString().Trim()
                'lbl_uadd.Text = aadrfinal.Trim()
                'lbl_ugen.Text = STR(6).ToString().Trim()
                'lbl_uaadh.Text = STR(1).ToString().Trim()
                'lbl_udob.Text = STR(5).ToString().Trim()

                Image1.ImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String(bytes)




            Else
                'dtinvalid.Rows.Add(Aadharno)
                'totalinvalid += 1
                ''return; // added by abhi
                'Console.WriteLine("InValidAadhar: {0}", Aadharno)

            End If
        Else
            dtinvalid.Rows.Add(Aadharno)
            totalinvalid += 1
            'return; added by ramakant
            Console.WriteLine("InValidAadhar: {0}", Aadharno)


        End If





        If ds3.Tables(0).Rows.Count > 0 Then
            Pnl_login.Visible = False
            ViewState("strid") = strid
            ds = objdl.Doc_Verification(strid)
            'GVDocument.DataSource = ds
            'GVDocument.DataBind()


            divDocVerification.Visible = True
            lbl_print.Text = ds3.Tables(0).Rows(0)("print_id").ToString
            lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
            lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
            lbl_add.Text = ds3.Tables(0).Rows(0)("CAdd1").ToString
            lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
            lbl_aadhar.Text = ds3.Tables(0).Rows(0)("aadhar_no").ToString
            lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

            lbl_mobile.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString




            'txtStuID.Enabled = False
            'txtStunm.Enabled = False
            'txtStuDOB.Enabled = False
            'txtGender.Enabled = False
            'txtCategory.Enabled = False
            'txtStuCCity.Enabled = False
            'txtHSCPassYr.Enabled = False

            divStudentDetails.Visible = True
            divStudentDetails.Disabled = True
            div_btn.Visible = True

            'lblSaveMsg.Visible = False
            'btnSaveStatus.Visible = True

         
            '-----------Added 12 -Jun-2014  - by Abhishek---------------------------'
            If ds3.Tables(0).Rows(0)("DocVerfyLocked").Equals("Y") Then
                objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                divDocVerification.Disabled = True
                divStudentDetails.Disabled = True
                btnLock.Enabled = False
                btnSaveStatus.Enabled = True
                btn_cancel.Enabled = True
            Else
                ' objdl.VBShowMess("Physical Document Verification is pending for this StudentID.")
                'divDocVerification.Disabled = False
                'btnLock.Enabled = True
                'btnSaveStatus.Enabled = True

                '--- Added - 15/JAN/2015------'



                'objdl.VBShowMess("Last Date for Online Verification is Over.....")
                'divDocVerification.Disabled = False
                'btnLock.Enabled = False
                'btnSaveStatus.Enabled = False




                'btnLock.ForeColor = Drawing.Color.Red
                'btnSaveStatus.ForeColor = Drawing.Color.Red

                '--- Added - 15/JAN/2015------'



            End If
            '-----------Added 12 -Jun-2014 by Abhishek---------------------------'

        Else
            objdl.VBShowMess("Enter Correct Details or Student has not Locked Application.")
            divDocVerification.Visible = True
            div_btn.Visible = False
            txt_seatno.Focus()
            txt_seatno.Text = ""


            Exit Sub

        End If


        '------------------------------------------------------------------------------------------------'
        ViewState("seatno") = txt_seatno.Text
    End Sub



    'Public Sub getAadharDetails()
    '    Console.WriteLine(Environment.NewLine)


    '    Dim [get] As New DataTable()
    '    Dim totalvalid As Integer = 0
    '    Dim totalinvalid As Integer = 0
    '    Dim dt As New DataTable()
    '    Dim dtinvalid As New DataTable()
    '    pr = 0


    '    dt.Columns.AddRange(New DataColumn(6) {New DataColumn("Aadhar_No", GetType(String)), New DataColumn("Name", GetType(String)), New DataColumn("Gender", GetType(String)), New DataColumn("DOB", GetType(String)), New DataColumn("Address", GetType(String)), New DataColumn("MobileNo", GetType(String)), _
    '     New DataColumn("AadharImage", GetType(Byte()))})


    '    dtinvalid.Columns.AddRange(New DataColumn(0) {New DataColumn("Aadhar_No", GetType(String))})
    '    Try


    '        '[get] = BL.GetAadhar()


    '        If [get].Rows.Count > 0 Then
    '            pr += 1
    '            For i As Integer = 0 To [get].Rows.Count - 1
    '                Try
    '                    Dim j As Integer = 0
    '                    Dim dsepic1 As New DataSet()
    '                    Dim Aadharno As String = [get].Rows(i)("AadharNo").ToString()
    '                    Dim strResult As String = Nothing
    '                    Dim objResponse As WebResponse = Nothing
    '                    Dim url As String = Nothing

    '                    url = Convert.ToString("https://gogaua.gujarat.gov.in/GetAadhaarData/getAadhaarData/FCSAUA0001/PublicFCS/") & Aadharno
    '                    'url = "https://gogaua.gujarat.gov.in/GetAadhaarData/getAadhaarData/EDUAUA0001/PublicEDU/" + Aadharno;
    '                    Dim objRequest As WebRequest = HttpWebRequest.Create(url)
    '                    objResponse = objRequest.GetResponse()
    '                    '843828317277

    '                    Using sr As New StreamReader(objResponse.GetResponseStream())
    '                        strResult = sr.ReadToEnd()
    '                        sr.Close()
    '                    End Using

    '                    Dim STR As String() = Nothing

    '                    If Not String.IsNullOrEmpty(strResult) Then
    '                        STR = strResult.Split("|"c)

    '                        If STR(0).ToString().Trim() = "Y" Then

    '                            Dim inputString As String = STR(25)
    '                            Dim bytes As [Byte]() = Nothing
    '                            If inputString.Trim().ToLower() <> "null" AndAlso inputString.Trim().ToLower() <> "" Then
    '                                inputString = inputString.Replace("\r\n", String.Empty)
    '                                inputString = inputString.Replace(" ", String.Empty)
    '                                inputString = inputString.Replace("-", "+")
    '                                inputString = inputString.Replace("_", "/")
    '                                inputString = inputString.Replace("\/", "/")
    '                                inputString = inputString.Substring(1, inputString.Length - 2)


    '                                bytes = Convert.FromBase64String(inputString)
    '                            End If
    '                            Dim Addresstmp As String() = (STR(11).ToString().Trim() + "," + STR(13).ToString().Trim() + "," + STR(17).ToString().Trim() + "," + STR(19).ToString().Trim() + "," + STR(21).ToString().Trim() + "," + STR(23).ToString().Trim() + "," + STR(24).ToString().Trim()).Split(","c)
    '                            Dim aadrfinal As String = String.Empty
    '                            'List<string> tempListaddr = new List<string>();
    '                            Dim tempListaddr As New StringBuilder()
    '                            For Each addr As String In Addresstmp
    '                                If (Not String.IsNullOrEmpty(addr.Trim())) AndAlso addr.Trim().ToLower() <> "null" Then
    '                                    tempListaddr.Append(addr & Convert.ToString(","))
    '                                    ' tempListaddr.Add(addr + ",");
    '                                End If
    '                            Next
    '                            aadrfinal = tempListaddr.ToString().TrimEnd(","c)

    '                            dt.Rows.Add(STR(1).ToString().Trim(), STR(3).ToString().Trim(), STR(6).ToString().Trim(), STR(5).ToString().Trim(), aadrfinal.Trim(), STR(7).ToString().Trim(), _
    '                             bytes)

    '                            'int aadhar = STR[1].ToString().Trim().Length;
    '                            'int Name = STR[3].ToString().Trim().Length;
    '                            'int gen = STR[6].ToString().Trim().Length;
    '                            'int DOB = STR[5].ToString().Trim().Length;
    '                            'int Address = aadrfinal.Trim().Length;
    '                            'int MobileNo1 = STR[7].ToString().Trim().Length;
    '                            totalvalid += 1
    '                            j += 1

    '                            Console.WriteLine("ValidAadhar: {0}", Aadharno)
    '                        Else
    '                            dtinvalid.Rows.Add(Aadharno)
    '                            totalinvalid += 1
    '                            'return; // added by abhi
    '                            Console.WriteLine("InValidAadhar: {0}", Aadharno)

    '                        End If
    '                    Else
    '                        dtinvalid.Rows.Add(Aadharno)
    '                        totalinvalid += 1
    '                        'return; added by ramakant
    '                        Console.WriteLine("InValidAadhar: {0}", Aadharno)


    '                    End If
    '                Catch ex As Exception
    '                    Console.WriteLine("ErrorgetAadhar_Message:{0}", ex.Message)
    '	Continue Try
    '                End Try

    '            Next
    '        End If





    '        Dim result As Integer = 0
    '        Dim inresult As Integer = 0

    '        If dt.Rows.Count > 0 Then
    '            Try
    '                obj.Aadhaar_insert = dt
    '                result = BL.INSERT_Aadhar_Details(obj)
    '            Catch ex As Exception

    '                Console.WriteLine("Errorvalid_Message:{0}", ex.Message)
    '            End Try
    '        End If


    '        If dtinvalid.Rows.Count > 0 Then
    '            Try
    '                obj.InvalidAadhaar_insert = dtinvalid
    '                inresult = BL.INSERT_InvalidAadhar_Details(obj)
    '            Catch ex As Exception

    '                Console.WriteLine("ErrorInvalid_Message:{0}", ex.Message)
    '            End Try
    '        End If

    '        If result > 0 Then
    '            Console.WriteLine(Environment.NewLine)
    '            Console.WriteLine("Total ValidAadhar:{0} Total InValidAadhar:{1}", totalvalid, totalinvalid)


    '            Console.WriteLine("AadharProcess Completed.")

    '            Return
    '        End If


    '        If pr = 0 Then
    '            Console.WriteLine("All Process already completed.")
    '            Return
    '        Else
    '            getAadharDetails()
    '        End If
    '        Console.ReadLine()
    '    Catch ex As Exception
    '        Throw ex
    '    Finally
    '        BL = Nothing
    '        [get].Dispose()
    '        dt.Dispose()
    '        dtinvalid.Dispose()
    '    End Try

    'End Sub



    'Protected Sub OnRowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDocument.RowDataBound
    '    If (e.Row.RowType = DataControlRowType.DataRow) Then

    '        'Find the DropDownList in the Row
    '        Dim ddlStatus As DropDownList = CType(e.Row.FindControl("ddlStatus"), DropDownList)

    '        ddlStatus.Items.Clear()

    '        ' ddlStatus.Items.Insert(0, New ListItem("---Select---", "S"))
    '        ddlStatus.Items.Insert(0, New ListItem("Verification Success", "V"))
    '        ddlStatus.Items.Insert(1, New ListItem("Verification Failed", "F"))
    '        ddlStatus.Items.Insert(2, New ListItem("Verification Pending", "P"))

    '        Dim status As String = CType(e.Row.FindControl("lblstatus"), Label).Text

    '        ddlStatus.SelectedValue = status

    '        '-------Added 13/Jun/2014 ---------'


    '        ' Dim ddl As DropDownList = DirectCast(sender, DropDownList)


    '        If ddlStatus.SelectedValue = "F" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Red
    '        End If
    '        If ddlStatus.SelectedValue = "P" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Blue
    '        End If
    '        If ddlStatus.SelectedValue = "V" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Green
    '        End If
    '    End If
    'End Sub

    Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click

        ' If cGlobal.IsValidValue(enmCheck.CCharName, Me, txtSurname, "Last Name(Surname) is not proper") = False Then Exit Sub
        'If cGlobal.IsValidValue(enmCheck.CCharName, Me, txtFirstName, "First Name is not Proper") = False Then Exit Sub

        'If cGlobal.IsValidValue(enmCheck.CCharName, Me, txtLastName, "Middle Name is not Proper") = False Then Exit Sub

        'If cGlobal.IsValidValue(enmCheck.CDOB, Me, txtDOB, "DOB is not Valid") = False Then Exit Sub
        ' If (txtFirstName.Text.Trim.Length > 0 And txtSurname.Text.Trim.Length > 0 And txtDOB.Text.Trim.Length > 9 And txtUID.Text.Trim.Length = 12) Then

        'Dim dt As DateTime
        'dt = txt_dob.Text



        verify = New AadharVerifySJED
        lblAadharVerify.Text = verify.verifyAadhar(txt_Aaadh.Text.Trim, txt_fullname.Text, ddlGender.SelectedItem.ToString.Substring(0, 1).ToUpper)
        If lblAadharVerify.Text = "y" Then
            lblAadharVerify.Text = lblAadharVerify.Text + "(" + Today.Date.ToString + ")"
        ElseIf lblAadharVerify.Text = "100" Then
            lblAadharVerify.Text = "n" + "(" + DateTime.Now.ToString + ")"
        ElseIf lblAadharVerify.Text = "998" Then
            lblAadharVerify.Text = "Invalid Aadhaar Number"
        Else
            ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available Due TO Code:" + lblAadharVerify.Text + " Please Contact to Administrator Departmennt.')</script>")
        End If

        ' Else
        'ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Student Name,Gender,Date of Birth and UID No are Required for Aadhaar Verification..')</script>")




        'End If


        'save()

        'message = "Physical Verification Details for this seatno. has been saved"
        'sb.Append("<script type = 'text/javascript'>")
        ''sb.Append("window.onload=function(){")
        'sb.Append("alert('")
        'sb.Append(message)
        'sb.Append("')")
        'sb.Append("</script>")
        'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())


        'objdl.VBShowMess("Datail Saved.")
        'txt_seatno.Focus()
    End Sub
    'Public Sub save()

    '    Dim NoOfRows As Integer = GVDocument.Rows.Count
    '    For i = 0 To NoOfRows - 1
    '        'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
    '        Dim Did As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
    '        'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
    '        Dim ddl As DropDownList = CType(GVDocument.Rows(i).FindControl("ddlStatus"), DropDownList)
    '        Dim txt_rem As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)
    '        Dim status As String = ddl.SelectedValue
    '        'objdl.Update_DocStatus(strid, Did, status)
    '        objdl.Update_DocStatus(ViewState("strid"), Did, status, Session("UserName"), txt_rem.Text)
    '    Next

    '    txt_seatno.Focus()
    'End Sub
    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        'Dim str As String = "Installation_Note"
        download(id)
    End Sub
    Public Sub download(id1 As String)
        Dim id As String = id1
        Dim stid As String
        Dim f_name As String
        Dim contentType As String
        stid = ViewState("strid")
        Dim file As DataTable = objdl.Download_Doc(stid, id)

        If (file.Rows.Count > 0) Then

            Dim row As DataRow = file.Rows(0)


            'If (id = "PP" Or id = "SS") Then
            '    f_name = "File_" + id + ".jpeg"
            '    contentType = ".jpeg"
            'Else

            '    f_name = "File_" + id + ".pdf"
            '    contentType = ".pdf"
            'End If
            f_name = "File_" + id + file.Rows(0)("doc_ext").ToString()
            contentType = "." + file.Rows(0)("doc_ext").ToString()
            If IsDBNull(row("Document_data")) Then
                objdl.VBShowMess("File is not Uploaded Correctly")
                Exit Sub
            End If
            Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())

            ' Send the file to the browser

            Response.AddHeader("Content-type", contentType)
            Response.AddHeader("Content-Disposition", "attachment;filename=" & f_name)
            Response.BinaryWrite(data)
            Response.Flush()
            Response.[End]()
        Else
            objdl.VBShowMess("Student has not Uploaded this Document")

        End If


    End Sub

    'Protected Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnLock.Click

    '    For Each row As GridViewRow In GVDocument.Rows
    '        Dim ddl As DropDownList = TryCast(row.Cells(2).Controls(0).FindControl("ddlStatus"), DropDownList)
    '        Dim value As String = ddl.SelectedItem.Text
    '        If value = "Verification Pending" Then
    '            objdl.VBShowMess("Verifcation is still pending, Record is NOT locked")
    '            Exit Sub
    '        Else
    '            save()

    '        End If
    '    Next

    '    irtn = objdl.Lock_Application(ViewState("strid"), (Session("UserID")))
    '    If irtn > 0 Then
    '        'message = "Physical Verification Details has been locked..."
    '        'sb.Append("<script type = 'text/javascript'>")

    '        'sb.Append("alert('")
    '        'sb.Append(message)
    '        'sb.Append("')")
    '        'sb.Append("</script>")
    '        'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
    '        '----------------------------------------------------------------------------
    '        'divDocVerification.Visible = False
    '        'divStudentDetails.Visible = False
    '        'div_btn.Visible = False
    '        objdl.VBShowMess("Physical Verification Details has been locked...")
    '        btnSaveStatus.Enabled = False
    '        btnLock.Enabled = False
    '        txt_seatno.Focus()
    '    Else
    '        objdl.VBShowMess("Error is occuring so not locked!!")
    '    End If

    'End Sub
    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs)


        Dim ddl As DropDownList = DirectCast(sender, DropDownList)


        If ddl.SelectedValue = "F" Then

            ddl.ForeColor = System.Drawing.Color.Red
        End If
        If ddl.SelectedValue = "P" Then

            ddl.ForeColor = System.Drawing.Color.Blue
        End If
        If ddl.SelectedValue = "V" Then

            ddl.ForeColor = System.Drawing.Color.Green
        End If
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
        Pnl_login.Visible = True
        txt_seatno.Text = ""
        txt_stid.Text = ""
        txt_stid.Focus()
        divStudentDetails.Visible = False
        divDocVerification.Visible = False
        div_btn.Visible = False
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
End Class