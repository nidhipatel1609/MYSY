Imports System.Net.NetworkInformation
Imports System.IO
Public Class Update_bank_detail
    Inherits System.Web.UI.Page

    Dim scan_mark As Byte()
    Dim flag As Int16 = 1
    Dim retval As Integer
    Dim extensionsave As String = ""
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim ds, ds3 As New DataSet
    Dim objupdl As New UploadDocument
    Dim commandtext As String
    Dim v As String
    Dim Msg As String
    Dim lock As String

    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim IPAddress As String
    'Dim irtn As Integer
    Dim irtn As Long
    Dim objent As New Registration
    Private verify As AadharVerifySJED
    Dim ds1, dss, ds2 As New DataSet
    Dim strupr As Integer
    Dim retdiff, coun, apptype As Integer
    Dim cms_sec As New CMS_Security

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then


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

            'Session("StudentId") = "10D31414ELR0026"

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
            'Session("retdiff") = 0

            Bind_BankAC()
            biddoc_ddl()
            bankolddata()
        End If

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

    Public Sub bankolddata()
        ds = objdl.check_stu_stat(Session("StudentId"), Session("retdiff"), Session("retdiff"))


        TextBox1.Text = ds.Tables(0).Rows(0)("Bank_name").ToString
        'bind_yr(ddl_ren_yr, Session("StudentId"))

        TextBox2.Text = ds.Tables(0).Rows(0)("Branch_name").ToString
        TextBox3.Text = ds.Tables(0).Rows(0)("Bank_ifsc_code").ToString
        TextBox5.Text = ds.Tables(0).Rows(0)("Bank_AC").ToString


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

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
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

            IPAddress = Request.UserHostAddress.ToString()
            irtn = objdl.Update_Modify_bank_data(Session("StudentId"), Session("retdiff"), TxtBankAC.Text, Txt_bank.Text, txt_branch.Text, txt_ifsc.Text, DDLDistrict.SelectedItem.Text, DDLState.SelectedValue, IPAddress, Session("StudentId"), 0, 0, 0)
            If irtn <> 0 Then

                objdl.Update_bankpending_flag(Session("StudentId"), Session("retdiff"), Session("retdiff"))

                Response.Write("<script>alert('Data Successfully Updated.'); window.location = 'Frm_open_stat.aspx';</script>")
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

    Public Sub biddoc_ddl()
        Try
            Dim commandtext As String = "Y_select_Req_Doc"
            ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                commandtext = "Y_Bind_Req_Doc"
                Dim ds_doc As New DataSet
                ds_doc = objupds.Bind_ddldoc_lock("PB", commandtext, Session("StudentId"))
                ddl_Doc0.DataSource = ds_doc.Tables(0)
                ddl_Doc0.DataTextField = "Doc_Name"
                ddl_Doc0.DataValueField = "Doc_Id"
                ddl_Doc0.DataBind()
                ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
            Else
                Msg = "First Fill The Application Form Before Uploading Document"
                objdl.VBShowMess(Msg)
                Session("Msg") = Msg
                Response.Redirect("Frm_home.aspx")

                'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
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
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Public Function READ_File(ByVal control As FileUpload) As Byte()

        Try
            If control.HasFile Then
                Dim FILE_EXT As String
                Dim pathstring As String = control.FileName
                'Dim extension As String = "PDF,JPEG,JPG,JPE,BMP"
                Dim extension As String = "JPEG,JPG,PDF"
                Dim MimeType As String = control.PostedFile.ContentType.ToLower()
                FILE_EXT = System.IO.Path.GetExtension(control.FileName)
                FILE_EXT = FILE_EXT.ToLower
                Session("FILE_EXT") = FILE_EXT
                extensionsave = System.IO.Path.GetExtension(control.FileName)

                If pathstring.Length > 0 Then
                    ' Dim DocSize As Integer = 1 '1024 KB'1048576(1024*1024)
                    'If ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS" Then
                    '    If (control.PostedFile.ContentLength) > (1024 * 15) Then

                    '        Dim Msg As String = "You Document size should not exceed more than 15kB, Please try with resized document."
                    '        objdl.VBShowMess(Msg)
                    '        flag = 0
                    '        Return Nothing
                    '    End If
                    'End If




                    'If Not (MimeType = "image/jpeg" Or MimeType = "image/jpg" Or MimeType = "application/pdf") Then

                    If Not (MimeType = "image/jpg" Or MimeType = "image/jpeg" Or MimeType = "application/pdf") Then
                        Msg = "Only jpg/jpeg/pdf Files can be Uploaded for this document."
                        objdl.VBShowMess(Msg)
                        flag = 0
                        Return Nothing
                    End If
                    If (MimeType = "image/jpg" Or MimeType = "image/jpeg") Then
                        If ((control.PostedFile.ContentLength) / 1024) > 512 Then  ' 1048576
                            Msg = "Your JPEG/JPG Document size should not exceed more than 500KB, Please try with resized document."
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                            flag = 0
                            Return Nothing

                        End If
                    End If
                    If (MimeType = "application/pdf") Then
                        If ((control.PostedFile.ContentLength) / 1024) > 3000 Then  ' 1048576
                            Msg = "Your PDF Document size should not exceed more than 1MB, Please try with resized document."
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                            flag = 0
                            Return Nothing
                        End If
                    End If



                    '--------------------------------------------------------------mimetype checking ------------------------------------------
                    'Dim imageBytes(control.PostedFile.InputStream.Length) As Byte
                    'control.PostedFile.InputStream.Read(imageBytes, 0, imageBytes.Length)

                    'Dim obj As New MimeTypeCheckClass
                    'Dim MIMEType_Actual As String
                    'MIMEType_Actual = obj.GetMimeType(imageBytes).Split("/")(1).ToLower()
                    'Select Case MIMEType_Actual
                    '    Case "jpg", "jpeg", "jpe"
                    '    Case Else
                    '        ' Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('InValid File.')</script>")
                    '        Msg = "Only jpg/jpeg Files can be Uploaded."
                    '        objdl.VBShowMess(Msg)
                    '        flag = 0
                    '        Return Nothing
                    '        Exit Function
                    'End Select
                    '--------------------------------------------------------------mimetype checking ------------------------------------------


                    Dim index As Integer = pathstring.LastIndexOf(".")
                    Dim length As Integer = pathstring.Length - index - 1
                    Dim fileformat As String = pathstring.Substring(index + 1, length)
                    If Not extension.Contains(fileformat.ToUpper) Then
                        Msg = "Only jpg can be Uploaded."
                        objdl.VBShowMess(Msg)
                        'ClientScript.RegisterStartupScript(Me.GetType(), "FormatMsg", "<script>alert('Only pdf,jpeg,jpg Files can be Uploaded.');</script>")
                        flag = 0
                        Return Nothing
                    End If
                    If (FILE_EXT = ".jpeg" Or FILE_EXT = ".jpg") Then
                        Try
                            If Not control.PostedFile Is Nothing Then
                                If (control.PostedFile.ContentLength > 0) Then
                                    Dim objHttpPostedFile As HttpPostedFile = control.PostedFile
                                    Dim intcontentlength As Integer = objHttpPostedFile.ContentLength
                                    Dim bytImage(intcontentlength) As Byte
                                    objHttpPostedFile.InputStream.Read(bytImage, 0, intcontentlength)

                                    Return bytImage

                                Else
                                    flag = 0
                                    Return Nothing


                                End If
                            Else
                                flag = 0
                                Return Nothing

                            End If
                        Catch ex As Exception
                            Msg = ex.Message.ToString()
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
                            flag = 0
                            Return Nothing

                        End Try
                    ElseIf (FILE_EXT = ".pdf") Then
                        Try
                            If Not control.PostedFile Is Nothing Then
                                If (control.PostedFile.ContentLength > 0) Then
                                    Dim objHttpPostedFile As HttpPostedFile = control.PostedFile
                                    Dim intcontentlength As Integer = objHttpPostedFile.ContentLength
                                    Dim bytImage(intcontentlength) As Byte
                                    objHttpPostedFile.InputStream.Read(bytImage, 0, intcontentlength)

                                    Return bytImage

                                Else
                                    flag = 0
                                    Return Nothing


                                End If
                            Else
                                flag = 0
                                Return Nothing

                            End If
                        Catch ex As Exception
                            Msg = ex.Message.ToString()
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
                            flag = 0
                            Return Nothing

                        End Try

                    Else

                        Msg = "Only pdf or jpg/jpeg files allowed!."
                        objdl.VBShowMess(Msg)
                        flag = 0
                        Return Nothing

                    End If
                Else
                    flag = 0
                    Return Nothing

                End If
            Else
                Msg = "you have not specified a file."
                objdl.VBShowMess(Msg)
                ClientScript.RegisterStartupScript(Me.GetType(), "Message", "<script>alert('you have not specified a file.')</script>")
                flag = 0
                Return Nothing

            End If

        Catch ex As Exception
            Msg = "Cannot read from file."
            objdl.VBShowMess(Msg)
            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", "<script>alert('Cannot read from file.')</script>")
            flag = 0
            Return Nothing

        End Try

    End Function

    Protected Sub btn_updl_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_updl_2.Click
        'Dim isPageRefresh As Boolean = False
        'If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
        '    isPageRefresh = True
        'ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
        '    isPageRefresh = True
        'End If
        'If isPageRefresh = False Then
        Dim iRetVal As Long
        Dim remaindoc As String = ""

        commandtext = "V_Select_Scan_Document"
        ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
        'If ds.Tables(0).Rows.Count > 0 Then


        'Else
        '    'objupdl.studentid = Session("StudentId")
        '    'retval = objupds.Insert_Document(objupdl)

        'End If
        'If (ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS") Then
        '    scan_mark = Nothing
        '    scan_mark = READ_File(FileUpload1)
        'Else
        scan_mark = Nothing
        scan_mark = READ_File(FileUpload2)
        'End If

        If flag = 0 Then
            '  objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
            Exit Sub
        Else


        End If

        objupdl.studentid = Session("StudentId")

        If ddl_Doc0.SelectedValue <> "0" Then
            objupdl.Doc_id = ddl_Doc0.SelectedValue
        Else
            objdl.VBShowMess("Please select Document from list")
        End If



        objupdl.Documentdata = scan_mark
        objupdl.studentid = Session("StudentId")
        objupdl.Doc_id = "PB"
        objupdl.renewalid = Session("retdiff")
        objupdl.doc_ext = Session("FILE_EXT")

        If flag = 0 Then
            objdl.VBShowMess("Only pdf Files can be Uploaded.")
        Else
            iRetVal = objupds.V_update_bankdoc(objupdl)
            If iRetVal = 1 Then
                ddl_Doc0.Items.RemoveAt(ddl_Doc0.SelectedIndex)
                ddl_Doc0.ClearSelection()
                ddl_Doc0.SelectedValue = 0

            End If
        End If


        For i As Integer = 1 To ddl_Doc0.Items.Count - 1

            If remaindoc = "" Then
                remaindoc = ddl_Doc0.Items(i).Value
            Else
                remaindoc += "," + ddl_Doc0.Items(i).Value
            End If
        Next

        iRetVal = objupds.update_remaindoc(Session("StudentId"), remaindoc)
        bindgrid()
        GrdUpdl.DataSource = ds.Tables(0)
        GrdUpdl.DataBind()
        objdl.VBShowMess("Updated Sucessfully")
      
        'ddl_Doc.SelectedValue = 0

        'This is not page refresh
        'isPageRefresh = True
        'End If



    End Sub
    Public Function bindgrid()
        Try
            commandtext = "A_Bind_BAnkDoc_Select"
            ds = objupds.A_Bind_BAnkDoc_Select(commandtext, Session("StudentId"), Session("retdiff"), Session("retdiff"))
            Return ds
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
    End Function



    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument



        download(id)
    End Sub
    Public Shadows Function GetAFile_Dnld_stock(stid As String, Doc_Id As String) As DataTable

        Dim file As New DataTable()
        file = objupds.Download_Doc(stid, Doc_Id, "fresh")
        Return file

    End Function

    Public Sub download(id1 As String)
        Dim id As String = id1
        Dim f_name As String
        Dim contentType As String
        Dim stid As String
        stid = Session("StudentId")
        Dim file As DataTable = GetAFile_Dnld_stock(stid, id)
        Dim row As DataRow = file.Rows(0)
        If (file.Rows(0)("doc_ext").ToString().ToLower = ".pdf") Then
            contentType = "application/pdf"
        Else
            contentType = ".jpg"
        End If
        f_name = Session("StudentId") + "_" + id + file.Rows(0)("doc_ext").ToString()
        Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())
        Session("Doc_Ext") = file.Rows(0)("doc_ext").ToString()
        Session("Doc") = data
        Session("img_enc") = data
        Dim queryString As String = "ViewDocument.aspx"
        Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

        Dim bol As Boolean

        Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)
        'Response.AddHeader("Content-type", contentType)
        ''to download file
        'Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
        ''to download file
        '' Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)

        'Response.BinaryWrite(data)
        'Response.Flush()
        'Response.[End]()

    End Sub
End Class