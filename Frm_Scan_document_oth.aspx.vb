Imports System.Net.NetworkInformation

Imports System.IO
Imports Newtonsoft.Json
Imports System.Net.Http
Imports System.Data.SqlClient

Imports System.Net.Http.Headers

Public Class Frm_Scan_document_oth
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

    'Dim irtn As Integer
    Dim irtn As Long
    Dim objent As New Registration
    Private verify As AadharVerifySJED
    Dim ds1, dss, ds2 As New DataSet
    Dim strupr As Integer
    Dim retdiff, coun, apptype As Integer
    Dim cms_sec As New CMS_Security

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        ' Session("StudentId") = "1H117B400860"
        'Session("UserName") = "Aashish"
        'Session("UserID") = 120842
        'Session("Designation") = "Senior Technical Director"
        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1532

        If Session("strid") = Nothing Or Session("strid") = "" Then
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
                Session("strid") = Session("StudentId")
                Dim dsdocstoretype As DataSet
                dsdocstoretype = objdl.select_Mastercontrol_tbl()
                If dsdocstoretype.Tables(0).Rows.Count > 0 Then
                    Session("storetype") = dsdocstoretype.Tables(0).Rows(0)("Doc_store_type").ToString()
                End If
                'bind_board(ddl_board)
                'bind_year(ddl_yr)
                'rbl_stream.SelectedValue = 1
                'rbl_std.SelectedValue = "H"
                'ddl_yr.SelectedValue = Year(Now())
                biddoc_ddl_oth()
                Session("bypass_status") = "N"
                ds3 = objdl.Check_StuID(Session("StudentId"))
                If ds3.Tables(4).Rows(0)("bypass_status").Equals("Y") Then
                    tr.Visible = True
                    Session("bypass_status") = "Y"
                End If
                If ds3.Tables(0).Rows(0)("PendocVerfyLocked").Equals("Y") Then
                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                End If

                pnl_oth.Visible = True
                ds = bindgrid()
                If ds.Tables(0).Rows.Count > 0 Then
                    GrdUpdl.DataSource = ds.Tables(0)
                    GrdUpdl.DataBind()
                End If

                'pnl_barcode.Visible = True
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
            ElseIf TypeOf ctrl Is LinkButton Then
                DirectCast(ctrl, LinkButton).Enabled = False

            ElseIf TypeOf ctrl Is Panel Then
                DirectCast(ctrl, Panel).Enabled = False

            ElseIf TypeOf ctrl Is FileUpload Then
                DirectCast(ctrl, FileUpload).Enabled = False
            ElseIf TypeOf ctrl Is GridView Then

                DirectCast(ctrl, GridView).Enabled = False
            End If


            DisableInputs(ctrl.Controls)
            'btn_next.Enabled = True
            'btn_back.Enabled = True
        Next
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
    Public Sub biddoc_ddl()
        Try
            Dim commandtext As String = "Y_select_Req_Doc"
            ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                commandtext = "Y_Bind_Req_Doc"
                Dim ds_doc As New DataSet
                ds_doc = objupds.Bind_ddldoc_lock(ds.Tables(0).Rows(0)("Remain_Document").ToString, commandtext, Session("StudentId"))
                '  ddl_Doc.DataSource = ds_doc.Tables(1)
                '  ddl_Doc.DataTextField = "Doc_Name"
                ' ddl_Doc.DataValueField = "Doc_Id"
                '  ddl_Doc.DataBind()
                ' ddl_Doc.Items.Insert(0, New ListItem("--Select--", "0"))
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

    Public Sub biddoc_ddl_oth()
        Try
            Dim commandtext As String = "Y_select_Req_Doc"
            ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                commandtext = "Y_Bind_Req_Doc"
                Dim ds_doc As New DataSet
                ds_doc = objupds.Bind_ddldoc_lock(ds.Tables(1).Rows(0)("Req_Document").ToString, commandtext, Session("StudentId"))
                ddl_Doc0.DataSource = ds_doc.Tables(0)
                ddl_Doc0.DataTextField = "Doc_Name"
                ddl_Doc0.DataValueField = "Doc_Id"
                ddl_Doc0.DataBind()
                ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
                ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Other", "OT"))

                ' --========================================
                'ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
                'ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Other", "OT"))
                'ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Income Tax Return Acknowledgement of F.Y. respective to scholarship year", "IA"))
            Else
                'Msg = "First Fill The Application Form Before Uploading Document"
                'objdl.VBShowMess(Msg)
                'Session("Msg") = Msg
                'Response.Redirect("Frm_home.aspx")
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application is not verified.');window.location='Frm_Scan_document_oth.aspx';", True)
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





    Private Sub ShowMessage(message As String)
        objdl.VBShowMess(message)
        flag = 0
    End Sub


    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)

        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("StudentId")
        Session("downloadfrom") = "fresh"
        Dim downloader As New ViewScanDocumnet()
        downloader.DownloadDocument(HttpContext.Current, stid, id, "0")

    End Sub

    Public Function READ_File(ByVal control As FileUpload, ByVal docType As String) As Byte()
        Try
            If Not control.HasFile Then
                ShowMessage("You have not specified a file.")
                Return Nothing
            End If

            Dim fileExt As String = Path.GetExtension(control.FileName).ToLower()
            Dim allowedExts As String() = {".pdf", ".jpg", ".jpeg"}
            Dim contentType As String = control.PostedFile.ContentType.ToLower()
            Dim fileSizeKB As Integer = control.PostedFile.ContentLength \ 1024

            ' Validate extension
            If Not allowedExts.Contains(fileExt) Then
                ShowMessage("Only PDF, JPG, or JPEG files can be uploaded.")
                Return Nothing
            End If

            ' Validate content type
            If Not (contentType = "application/pdf" Or contentType.StartsWith("image/jpeg")) Then
                ShowMessage("Only PDF or JPG/JPEG files can be uploaded.")
                Return Nothing
            End If

            ' Validate file size based on document type
            Select Case docType
                Case "PP"
                    If fileSizeKB > 100 Then
                        ShowMessage("Passport file must be less than 100KB.")
                        Return Nothing
                    End If
                Case "SS"
                    If fileSizeKB > 50 Then
                        ShowMessage("SS file must be less than 50KB.")
                        Return Nothing
                    End If
                Case Else
                    If fileSizeKB > 1000 Then
                        ShowMessage("Document must be less than 1MB.")
                        Return Nothing
                    End If
            End Select

            ' Read and return file bytes
            Dim inputFile As HttpPostedFile = control.PostedFile
            Dim fileBytes(inputFile.ContentLength - 1) As Byte
            inputFile.InputStream.Read(fileBytes, 0, inputFile.ContentLength)

            Return fileBytes

        Catch ex As Exception
            ShowMessage("Error reading file: " & ex.Message)
            Return Nothing
        End Try
    End Function

    Public Function bindgrid()
        Try
            commandtext = "A_Bind_Doc_Grid_pen"
            ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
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

    Protected Sub GrdUpdl_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GrdUpdl.RowDeleting
        Try
            Dim row As GridViewRow = DirectCast(GrdUpdl.Rows(e.RowIndex), GridViewRow)
            Dim docid1 As Label = DirectCast(row.FindControl("lbldocid"), Label)
            Dim docid As String = docid1.Text
            Dim stdid As String = GrdUpdl.DataKeys(GrdUpdl.Rows(e.RowIndex).RowIndex).Value.ToString
            objupds.deletedoc(stdid, docid, 0, "", 0, 0)
            GrdUpdl.DataSource = bindgrid()
            GrdUpdl.DataBind()
            biddoc_ddl()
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

    Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click
        Try
            ' Validate dropdown selection
            If ddl_Doc0.SelectedValue = "0" Then
                objdl.VBShowMess("Please select an Other Document.")
                ddl_Doc0.Focus()
                Exit Sub
            End If

            ' Validate file format
            If FileUpload2.FileName.Split("."c).Length - 1 > 1 Then
                objdl.VBShowMess("Please select a file with a proper format.")
                Exit Sub
            End If

            scan_mark = READ_File(FileUpload2, ddl_Doc0.SelectedValue)
            If flag = 0 Then
                objdl.VBShowMess("Only JPG/JPEG files can be uploaded.")
                Exit Sub
            End If

            Dim studentId As String = Session("StudentId").ToString()
            Dim fileName As String = FileUpload2.FileName
            Dim extensionsave As String = Path.GetExtension(fileName).ToLower()
            Dim docExt As String = extensionsave
            Dim iRetVal As Long = 0

            objupdl.studentid = studentId

            ' Fetch document info
            Dim ds2 As DataSet = objdl.getothpendocspen(studentId, ddl_Doc0.SelectedItem.ToString)
            If ds2.Tables(1).Rows(0)("co").ToString = "8" Then
                objdl.VBShowMess("You can only upload up to 8 Other Documents.")
                Exit Sub
            End If

            objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString()
            objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString & " Pending " & ddl_Doc0.SelectedItem.ToString()
            objupdl.doc_ext = extensionsave
            objupdl.filename = fileName
            objupdl.schyear = Session("checkschyear")

            If Session("storetype").ToString().ToLower() = "sql" Then
                objupdl.Documentdata = scan_mark
                objupdl.storetype = "sql"
                iRetVal = objupds.update_DOcument_ver(objupdl, "N/A")

            ElseIf Session("storetype").ToString().ToLower() = "couch" Then
                'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
                'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
                'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")

                Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
                Dim username As String = "admin"
                Dim password As String = "Couch@KCG675423"




                Dim docId As String = objupdl.Doc_id
                Dim certiNo As String = objupdl.Certi_No
                Dim timestamp As String = DateTime.Now.ToString("yyyyMMddHHmmss")
                Dim docIdInCouchDB As String = studentId & "_" & docId & "_O_" & timestamp
                Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/" & docIdInCouchDB
                Dim physicalFileName As String = studentId & "_" & docId & "_" & Session("checkschyear") & "_O" & docExt

                Using httpClient As New HttpClient()
                    Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                    httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)
                    httpClient.Timeout = TimeSpan.FromMinutes(5)

                    Dim rev As String = Nothing

                    ' Check if document exists
                    Dim getResponse = httpClient.GetAsync(couchDbUrl & "/" & docIdInCouchDB).Result
                    If getResponse.IsSuccessStatusCode Then
                        Dim responseBody = getResponse.Content.ReadAsStringAsync().Result
                        Dim existingDoc = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)
                        rev = existingDoc("_rev").ToString()
                    ElseIf getResponse.StatusCode = Net.HttpStatusCode.NotFound Then
                        ' Create new document
                        Dim newDoc = New With {
                            ._id = docIdInCouchDB,
                            .StudentId = studentId,
                            .DocId = docId,
                            .CertiNo = certiNo,
                            .DocExt = docExt,
                            .UploadDate = DateTime.UtcNow.ToString("o")
                        }
                        Dim jsonPayload As String = JsonConvert.SerializeObject(newDoc)
                        Dim createResponse = httpClient.PutAsync(couchDbUrl & "/" & docIdInCouchDB, New StringContent(jsonPayload, Encoding.UTF8, "application/json")).Result
                        If createResponse.IsSuccessStatusCode Then
                            Dim created = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(createResponse.Content.ReadAsStringAsync().Result)
                            rev = created("rev").ToString()
                        Else
                            Throw New Exception("Failed to create document in CouchDB.")
                        End If
                    End If

                    ' Upload attachment
                    Dim content As New ByteArrayContent(scan_mark)
                    content.Headers.ContentType = New MediaTypeHeaderValue(If(docExt = ".pdf", "application/pdf", "image/jpeg"))

                    If Not String.IsNullOrEmpty(rev) Then
                        attachmentUrl &= "?rev=" & rev
                    End If

                    Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result
                    Dim attachBody = attachResponse.Content.ReadAsStringAsync().Result

                    If attachResponse.IsSuccessStatusCode Then
                        Dim attachJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(attachBody)
                        objupdl.studentid = studentId

                        objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString()
                        objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString & " Pending " & ddl_Doc0.SelectedItem.ToString()
                        objupdl.doc_ext = extensionsave
                        objupdl.filename = fileName
                        objupdl.schyear = Session("checkschyear")
                        objupdl.CouchDB_Id = attachJson("id").ToString()
                        objupdl.rev_id = attachJson("rev").ToString()
                        objupdl.storetype = "couch"
                        objupdl.filename = physicalFileName
                        iRetVal = objupds.update_DOcument_ver(objupdl, "N/A")
                    Else
                        Throw New Exception("Failed to upload file to CouchDB: " & attachBody)
                    End If
                End Using

            Else
                objdl.VBShowMess("Invalid storage type.")
                Exit Sub
            End If

            If iRetVal = 1 Then
                objdl.VBShowMess("Document uploaded successfully.")
            Else
                objdl.VBShowMess("Failed to upload document.")
            End If

            ' Refresh grid
            bindgrid()
            GrdUpdl.DataSource = ds.Tables(0)
            GrdUpdl.DataBind()

        Catch ext As System.Threading.ThreadAbortException
            ' Skip: caused by Redirect
        Catch ex As Exception
            Dim _errMsg As String = ex.Message.Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errStack As String = ex.StackTrace.Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try again: " & _errMsg & "');</script>")

            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()

            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, _errMsg, EntryByIP_Address, EntryByMAC_Address, _errStack)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")
        End Try
    End Sub



    'Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click
    '    Try
    '        'Dim isPageRefresh As Boolean = False
    '        'If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
    '        '    isPageRefresh = True
    '        'ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
    '        '    isPageRefresh = True
    '        'End If
    '        'If isPageRefresh = False Then

    '        '    Dim remaindoc As String = ""

    '        If ddl_Doc0.SelectedValue = "0" Then
    '            objdl.VBShowMess("Please select other Document")
    '            ddl_Doc0.Focus()
    '            Exit Sub
    '        End If









    '        Dim iRetVal As Long
    '        Dim ds2 As DataSet
    '        scan_mark = Nothing
    '        scan_mark = READ_File(FileUpload2)
    '        'End If

    '        If flag = 0 Then
    '            '  objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
    '            Exit Sub
    '        Else


    '        End If
    '        objupdl.studentid = Session("StudentId")
    '        ds2 = objdl.getothpendocspen(Session("StudentId"), ddl_Doc0.SelectedItem.ToString)

    '        'If ddl_Doc.Items.Count > 1 Then
    '        '    objdl.VBShowMess("You can only upload other documents only after uploading all mendetory documents(above)")
    '        '    ddl_Doc.Focus()
    '        '    Exit Sub
    '        'End If


    '        If ds2.Tables(1).Rows(0)("co").ToString = 8 Then
    '            objdl.VBShowMess("You can only upload 8 other documents")
    '            Exit Sub
    '        End If


    '        objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString

    '        objupdl.Documentdata = scan_mark
    '        objupdl.studentid = Session("StudentId")
    '        objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString + " Pending " + ddl_Doc0.SelectedItem.ToString + " "

    '        objupdl.doc_ext = extensionsave

    '        If flag = 0 Then
    '            objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
    '        Else
    '            iRetVal = objupds.update_DOcument_ver(objupdl, "N/A")
    '            If iRetVal = 1 Then
    '                'ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
    '                'ddl_Doc.ClearSelection()
    '                'ddl_Doc.SelectedValue = 0
    '                'lbl_no.Visible = False
    '                'txt_certiNo.Visible = False


    '            End If
    '        End If

    '        'For i As Integer = 1 To ddl_Doc.Items.Count - 1

    '        '    If remaindoc = "" Then
    '        '        remaindoc = ddl_Doc.Items(i).Value
    '        '    Else
    '        '        remaindoc += "," + ddl_Doc.Items(i).Value
    '        '    End If
    '        'Next

    '        'iRetVal = objupds.update_remaindoc(Session("StudentId"), remaindoc)

    '        bindgrid()
    '        GrdUpdl.DataSource = ds.Tables(0)
    '        GrdUpdl.DataBind()


    '        'This is not page refresh
    '        'isPageRefresh = True
    '        'End If

    '    Catch ext As System.Threading.ThreadAbortException
    '    Catch ex As Exception
    '        Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
    '        Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
    '        ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
    '        Dim UserID = Session("strid")
    '        Dim PageName = Path.GetFileName(Request.Path)
    '        Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
    '        Dim Msg1 = _errMsg
    '        Dim EntryByIP_Address = Request.UserHostAddress
    '        Dim EntryByMAC_Address = getMacAddress()
    '        objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
    '        Session("Generr") = _errMsg
    '        Response.Redirect("./GenericErrorsPage.aspx")

    '    Finally
    '        'Dim conn As New SqlConnection
    '        'If Content.State = ConnectionState.Open Then
    '        '    conn.Close()
    '        'End If
    '        'GC.Collect()
    '    End Try
    'End Sub






End Class