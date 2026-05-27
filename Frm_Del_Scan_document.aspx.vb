Imports System.Net.NetworkInformation
Imports System.IO
Imports Newtonsoft.Json
Imports System.Net.Http

Imports System.Net.Http.Headers

Public Class Frm_Del_Scan_document
    Inherits System.Web.UI.Page
    Dim scan_mark As Byte()
    Dim flag As Int16 = 1
    Dim retval As Integer
    Dim extensionsave As String = ""
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim ds As New DataSet
    Dim objupdl As New UploadDocument
    Dim commandtext As String
    Dim v As String
    Dim Msg As String
    Dim lock As String
    Dim retdiff As Integer


    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("name") = Nothing Or Session("name") = "" Then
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
        'Try

        Dim dsdocstoretype As DataSet
        dsdocstoretype = objdl.select_Mastercontrol_tbl()
        If dsdocstoretype.Tables(0).Rows.Count > 0 Then
            Session("storetype") = dsdocstoretype.Tables(0).Rows(0)("Doc_store_type").ToString()
        End If

        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        If IsPostBack = False Then
            ViewState("checkstu") = Session("StudentId")
            Session("strid") = Session("StudentId")
            ' retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            'Added 03/MARCH/2015 and Make Enabled=TRUE on 22/JUL/2015'
            'Modified On 03/AUG/2015
            'btn_updl.Enabled = False
            ' btn_updl.Enabled = True
            'Added 03/MARCH/2015 and Make Enabled=TRUE on 22/JUL/2015'

            Check_renew_lock(Session("StudentId"), retdiff)
            Session("CheckRefresh") = Server.UrlDecode(System.DateTime.Now.ToString())
            biddoc_ddl()
            biddoc_ddl_oth()
            ds = bindgrid()

            If ds.Tables(0).Rows.Count > 0 Then
                GrdUpdl.DataSource = ds.Tables(0)
                GrdUpdl.DataBind()
            End If
            ds = objdl.Verify_password_ren(Session("StudentId"), retdiff)
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
                If lock = "Y" Then
                    GrdUpdl.Enabled = False
                    '  ddl_Doc0.Enabled = False
                    '  FileUpload2.Enabled = False
                    ' btn_updl_2.Enabled = False
                Else
                    GrdUpdl.Enabled = True
                    ' ddl_Doc0.Enabled = True
                    ' FileUpload2.Enabled = True
                    'btn_updl_2.Enabled = True
                End If
            End If
        End If
        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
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

    Public Sub biddoc_ddl()
        'Try
        Dim commandtext As String = "A_select_Req_Doc_Ren"
        ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
        If ds.Tables(0).Rows.Count > 0 Then
            commandtext = "A_Bind_Req_Doc_Ren"
            Dim ds_doc As New DataSet
            ds_doc = objupds.Bind_ddldoc_lock_Ren(ds.Tables(0).Rows(0)("Remain_Document").ToString, commandtext, Session("StudentId"), retdiff)
            ddl_Doc.DataSource = ds_doc.Tables(1)
            ddl_Doc.DataTextField = "Doc_Name"
            ddl_Doc.DataValueField = "Doc_Id"
            ddl_Doc.DataBind()
            ddl_Doc.Items.Insert(0, New ListItem("--Select--", "0"))
        Else
            Msg = "First Fill The Renewal Form Before Uploading Document"
            objdl.VBShowMess(Msg)
            Session("Msg") = Msg
            Response.Redirect("frm_stu_ren.aspx")

            'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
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

    Public Sub biddoc_ddl_oth()
        'Try
        Dim commandtext As String = "A_select_Req_Doc_Ren"
        ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
        If ds.Tables(0).Rows.Count > 0 Then
            commandtext = "A_Bind_Req_Doc_Ren"
            Dim ds_doc As New DataSet
            ds_doc = objupds.Bind_ddldoc_lock_Ren(ds.Tables(1).Rows(0)("Req_Document").ToString, commandtext, Session("StudentId"), retdiff)
            'ddl_Doc0.DataSource = ds_doc.Tables(0)
            'ddl_Doc0.DataTextField = "Doc_Name"
            'ddl_Doc0.DataValueField = "Doc_Id"
            'ddl_Doc0.DataBind()
            'ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
        Else
            Msg = "First Fill The Renewal Form Before Uploading Document"
            objdl.VBShowMess(Msg)
            Session("Msg") = Msg
            Response.Redirect("frm_stu_ren.aspx")

            'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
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

    Private Sub ShowMessage(message As String)
        objdl.VBShowMess(message)
        flag = 0
    End Sub
    Protected Sub btn_updl_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_updl.Click
        'Dim isPageRefresh As Boolean = False
        'If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
        '    isPageRefresh = True
        'ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
        '    isPageRefresh = True
        'End If
        'If isPageRefresh = False Then
        Dim iRetVal As Long
            Dim remaindoc As String = ""

            commandtext = "A_Select_Scan_Document_Ren"
        ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
        If ds.Tables(0).Rows.Count > 0 Then


            Else

            End If

            scan_mark = Nothing
            scan_mark = READ_File(FileUpload1, ddl_Doc.SelectedValue)
        'End If
        objupdl.renewalid = retdiff
        objupdl.studentid = Session("StudentId")

            If ddl_Doc.SelectedValue <> "0" Then
                objupdl.Doc_id = ddl_Doc.SelectedValue
            Else
                objdl.VBShowMess("Please select Document from list")

            End If

            Dim fileName As String = FileUpload1.FileName
            Dim extensionsave As String = System.IO.Path.GetExtension(fileName).ToLower()
            Dim docExt As String = extensionsave
            iRetVal = 0




            If Session("storetype") = "sql" Then
                ' Upload to SQL


                objupdl.studentid = Session("StudentId")
                objupdl.Doc_id = ddl_Doc.SelectedValue
                objupdl.Documentdata = scan_mark
                objupdl.Certi_No = txt_certiNo.Text
                objupdl.doc_ext = extensionsave
                objupdl.storetype = Session("storetype")
                objupdl.renewalid = retdiff
                objupdl.renewalyearno = Session("checkschyear")
                objupdl.filename = fileName

                iRetVal = objupds.update_DOcument_Ren(objupdl)


                ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
                ddl_Doc.ClearSelection()
                ddl_Doc.SelectedValue = 0

                lbl_no.Visible = False
                txt_certiNo.Visible = False

                ' Rebuild remaining doc list
                remaindoc = String.Join(",", ddl_Doc.Items.Cast(Of ListItem).Skip(1).Select(Function(i) i.Value))
                objupds.update_remaindoc_ren(Session("StudentId"), remaindoc, retdiff)

                bindgrid()
                GrdUpdl.DataSource = ds.Tables(0)
                GrdUpdl.DataBind()
            ElseIf Session("storetype") = "couch" Then
                ' Upload to CouchDB

                Dim handler As New HttpClientHandler()


                Using httpClient As New HttpClient(handler) With {.Timeout = TimeSpan.FromMinutes(5)}
                    httpClient.DefaultRequestHeaders.ExpectContinue = False
                'Dim couchDbUrl As String = "http://localhost:5984/scandoc"
                'Dim username As String = "Admin"
                'Dim password As String = "Admin"

                'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
                'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
                'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")
                Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
                Dim username As String = "admin"
                Dim password As String = "Couch@KCG675423"

                Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                    httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)





                    Dim studentId As String = Session("StudentId").ToString()
                    Dim docId As String = ddl_Doc.SelectedValue
                    Dim certiNo As String = txt_certiNo.Text

                    Dim documentData As Byte() = scan_mark

                    Dim timestamp As String = DateTime.Now.ToString("yyyyMMddHHmmss")
                    'Dim docIdInCouchDB As String = studentId & "_" & docId
                    Dim docIdInCouchDB As String = studentId & "_" & docId & "_" & retdiff & "_" & timestamp
                    'Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"
                    Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/" & docIdInCouchDB
                    Dim physicalFileName As String = studentId & "_" & docId & "_" & Session("checkschyear") & "_" & retdiff & docExt



                    ' Check if document already exists
                    Dim rev As String = Nothing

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
                        Dim jsonContent As New StringContent(jsonPayload, Encoding.UTF8, "application/json")
                        Dim createResponse = httpClient.PutAsync(couchDbUrl & "/" & docIdInCouchDB, jsonContent).Result

                        If createResponse.IsSuccessStatusCode Then
                            Dim created = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(createResponse.Content.ReadAsStringAsync().Result)
                            rev = created("rev").ToString()
                        Else
                            Throw New Exception("Failed to create document in CouchDB.")
                        End If
                    End If

                    ' Prepare attachment from memory (no file saved)
                    Dim content As New ByteArrayContent(documentData)
                    Dim contentType As String = If(docExt = ".pdf", "application/pdf", "image/jpeg")
                    content.Headers.ContentType = New MediaTypeHeaderValue(contentType)

                    ' Append revision if required
                    If Not String.IsNullOrEmpty(rev) Then
                        attachmentUrl &= "?rev=" & rev
                    End If

                    ' Upload the attachment
                    Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result
                    Dim attachBody = attachResponse.Content.ReadAsStringAsync().Result

                    If attachResponse.IsSuccessStatusCode Then
                        Dim attachJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(attachBody)
                        Dim couchDbId As String = attachJson("id").ToString()
                        Dim revId As String = attachJson("rev").ToString()

                        ' Save metadata to SQL
                        objupdl.Documentdata = scan_mark
                        objupdl.Doc_id = ddl_Doc.SelectedValue
                        objupdl.studentid = Session("StudentId")
                        objupdl.Certi_No = txt_certiNo.Text
                        objupdl.doc_ext = extensionsave
                        objupdl.CouchDB_Id = couchDbId
                        objupdl.rev_id = revId
                        objupdl.storetype = Session("storetype")

                        objupdl.filename = physicalFileName
                        objupdl.renewalid = retdiff
                        objupdl.renewalyearno = Session("checkschyear")
                        iRetVal = objupds.update_DOcument_Ren(objupdl)
                        If iRetVal = 1 Then


                            ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
                            ddl_Doc.ClearSelection()
                            ddl_Doc.SelectedValue = 0
                            lbl_no.Visible = False
                            txt_certiNo.Visible = False

                            ' Rebuild remaining doc list
                            remaindoc = String.Join(",", ddl_Doc.Items.Cast(Of ListItem).Skip(1).Select(Function(i) i.Value))

                            objupds.update_remaindoc_ren(Session("StudentId"), remaindoc, retdiff)
                            bindgrid()
                            GrdUpdl.DataSource = ds.Tables(0)
                            GrdUpdl.DataBind()


                        End If

                    Else
                        Throw New Exception("Failed to upload to CouchDB: " & attachBody)
                    End If

                End Using


            Else
                objdl.VBShowMess("Invalid storage type.")
                Exit Sub
            End If


        'End If





    End Sub



    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("StudentId")
        Session("downloadfrom") = "Renewal"
        Dim downloader As New ViewScanDocumnet()
        downloader.DownloadDocument(HttpContext.Current, stid, id, retdiff)
    End Sub

    Private Function DownloadFileFromCouchDB(url As String) As Byte()
        'Try
        Dim username As String = "admin"
        Dim password As String = "nic123"


        Using client As New HttpClient()

            Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
            client.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)


            Dim response As HttpResponseMessage = client.GetAsync(url).Result

            If response.IsSuccessStatusCode Then

                Return response.Content.ReadAsByteArrayAsync().Result
            Else

                Console.WriteLine("Failed to retrieve file. Status code: " & response.StatusCode)
                Return Nothing
            End If
        End Using
        'Catch ex As Exception

        '    Console.WriteLine("Error downloading file: " & ex.Message)
        '    Return Nothing
        'End Try
    End Function
    Private Function GetContentType(fileExtension As String) As String
        Select Case fileExtension.ToLower()
            Case "pdf"
                Return "application/pdf"
            Case "jpg", "jpeg"
                Return "image/jpeg"
            Case "png"
                Return "image/png"
            Case "gif"
                Return "image/gif"
            Case Else
                Return "application/octet-stream" ' Default binary stream type
        End Select
    End Function
    Public Shadows Function GetAFile_Dnld_stock(stid As String, Doc_Id As String) As DataTable
        'Try
        Dim file As New DataTable()
        file = objupds.Download_Doc_ren(stid, Doc_Id, retdiff)
        Return file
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

    Public Function bindgrid()
        'Try
        commandtext = "A_Bind_Doc_Grid_Ren"
        ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
        Return ds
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

    Protected Sub GrdUpdl_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GrdUpdl.RowDeleting
        'Try
        Dim row As GridViewRow = DirectCast(GrdUpdl.Rows(e.RowIndex), GridViewRow)
        Dim docid1 As Label = DirectCast(row.FindControl("lbldocid"), Label)
        Dim docid As String = docid1.Text
        Dim stdid As String = GrdUpdl.DataKeys(GrdUpdl.Rows(e.RowIndex).RowIndex).Value.ToString
        objupds.deletedocren(stdid, docid, retdiff, 0, "", 0, 0)
        GrdUpdl.DataSource = bindgrid()
        GrdUpdl.DataBind()
        biddoc_ddl()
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

    Protected Sub ddl_Doc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Doc.SelectedIndexChanged
        'Try
        v = ddl_Doc.SelectedValue
        If ddl_Doc.SelectedValue = "CC" Or ddl_Doc.SelectedValue = "IC" Then
            lbl_no.Visible = True
            txt_certiNo.Visible = True
        Else
            lbl_no.Visible = False
            txt_certiNo.Visible = False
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

    Protected Sub btn_updl_PreRender(sender As Object, e As EventArgs) Handles btn_updl.PreRender
        Session("CheckRefresh") = Session("CheckRefresh")
    End Sub

    Public Sub Check_renew_lock(ByVal stid As String, ByVal renid As Integer)
        'Try
        Dim lock As String
        Dim ds As New DataSet
        ds = objdl.Check_renew_lock(stid, renid)
        lock = ""
        If ds.Tables(0).Rows.Count > 0 Then
            lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
            If lock = "N" Then
                lbl_lock_status.Text = "Your Application is in Edit Mode"
                ' fetch_renewdata(stid)
                img_unlock.Visible = True
                ing_lock.Visible = False
                ' btn_save.Visible = True
                ' btn_save.Text = "Update"

            ElseIf lock = "Y" Then
                lbl_lock_status.Text = "Your Application is Locked"
                ' fetch_renewdata(stid)
                ing_lock.Visible = True
                img_unlock.Visible = False
                '  btn_save.Visible = True
                '   btn_save.Text = "Update"
                DisableInputs(Page.Controls)
                objdl.VBShowMess("Your Application is locked so you can not update your data.")
                'btn_cancel.Enabled = True

            End If
        Else
            lbl_lock_status.Text = "Your Application is in Fresh Mode"
            img_unlock.Visible = True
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
            End If


            DisableInputs(ctrl.Controls)
            'btn_next.Enabled = True
            'btn_back.Enabled = True
        Next
    End Sub





    'Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
    '    Response.Redirect("frm_stu_ren.aspx")
    'End Sub

    'Protected Sub btn_next_Click(sender As Object, e As EventArgs) Handles btn_next.Click
    '    Response.Redirect("Frm_Lock_application_ren.aspx")
    'End Sub

    'Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click
    '    'Dim isPageRefresh As Boolean = False
    '    'If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
    '    '    isPageRefresh = True
    '    'ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
    '    '    isPageRefresh = True
    '    'End If
    '    'If isPageRefresh = False Then

    '    '    Dim remaindoc As String = ""

    '    If ddl_Doc0.SelectedValue = "0" Then
    '        objdl.VBShowMess("Please select other Document")
    '        ddl_Doc0.Focus()
    '        Exit Sub
    '    End If



    '    commandtext = "A_Select_Scan_Document_Ren"
    '    ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
    '    '    If ds.Tables(0).Rows.Count > 0 Then


    '    '    Else
    '    '        objupdl.studentid = Session("StudentId")
    '    '        retval = objupds.Insert_Document(objupdl)

    '    'End If
    '    'If (ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS") Then
    '    '    scan_mark = Nothing
    '    '    scan_mark = READ_File(FileUpload1)
    '    'Else





    '    Dim iRetVal As Long
    '    Dim ds2 As DataSet
    '    scan_mark = Nothing
    '    scan_mark = READ_File(FileUpload2)
    '    'End If

    '    objupdl.studentid = Session("StudentId")
    '    objupdl.renewalid = retdiff

    '    If ddl_Doc.Items.Count > 1 Then
    '        objdl.VBShowMess("You can only upload other documents only after uploading all mendetory documents(above)")
    '        ddl_Doc.Focus()
    '        Exit Sub
    '    End If



    '    ds2 = objdl.getothdocsren(Session("StudentId"), retdiff, ddl_Doc0.SelectedItem.ToString)
    '    If ds2.Tables(1).Rows(0)("co").ToString < 3 Then
    '    Else
    '        objdl.VBShowMess("You can only upload 3 other documents")
    '        Exit Sub
    '    End If


    '    objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString

    '    objupdl.Documentdata = scan_mark
    '    objupdl.studentid = Session("StudentId")
    '    objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString + " Other " + ddl_Doc0.SelectedItem.ToString
    '    objupdl.doc_ext = extensionsave
    '    iRetVal = objupds.update_DOcument_Ren(objupdl)
    '    If iRetVal = 1 Then
    '        'ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
    '        'ddl_Doc.ClearSelection()
    '        'ddl_Doc.SelectedValue = 0
    '        'lbl_no.Visible = False
    '        'txt_certiNo.Visible = False


    '    End If

    '    'For i As Integer = 1 To ddl_Doc.Items.Count - 1

    '    '    If remaindoc = "" Then
    '    '        remaindoc = ddl_Doc.Items(i).Value
    '    '    Else
    '    '        remaindoc += "," + ddl_Doc.Items(i).Value
    '    '    End If
    '    'Next

    '    'iRetVal = objupds.update_remaindoc(Session("StudentId"), remaindoc)

    '    bindgrid()
    '    GrdUpdl.DataSource = ds.Tables(0)
    '    GrdUpdl.DataBind()


    '    'This is not page refresh
    '    'isPageRefresh = True
    '    'End If


    'End Sub
End Class