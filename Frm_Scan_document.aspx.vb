Imports System.IO
Imports Newtonsoft.Json
Imports System.Net.Http
Imports System.Data.SqlClient

Imports System.Net.Http.Headers

Public Class Frm_Scan_document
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
    Dim Process As Int16 = 0
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init



        'If Session("name") = Nothing Or Session("name") = "" Then
        '    Response.Redirect("frm_stu_notice.aspx")
        'End If

        'If TryCast(Me.Master, Site_new).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='frm_stu_notice.aspx';", True)

        'End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack = False Then

            Dim dsdocstoretype As DataSet
            dsdocstoretype = objdl.select_Mastercontrol_tbl()
            If dsdocstoretype.Tables(0).Rows.Count > 0 Then
                Session("storetype") = dsdocstoretype.Tables(0).Rows(0)("Doc_store_type").ToString()
            End If

            
            ViewState("checkstu") = Session("StudentId")
            check_process()
            If Process = 1 Then
                Exit Sub
            End If
            'Added 03/MARCH/2015 and Make Enabled=TRUE on 22/JUL/2015'
            'Modified On 03/AUG/2015
            btn_updl.Enabled = True
            btn_updl_2.Enabled = True
            ' btn_updl.Enabled = True

            'Added 03/MARCH/2015 and Make Enabled=TRUE on 22/JUL/2015'


            Session("CheckRefresh") = Server.UrlDecode(System.DateTime.Now.ToString())
            biddoc_ddl()
            biddoc_ddl_oth()
            ds = bindgrid()
            If ds.Tables(0).Rows.Count > 0 Then
                GrdUpdl.DataSource = ds.Tables(0)
                GrdUpdl.DataBind()
            End If
            ds = objdl.Verify_password(Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
                If lock = "Y" Then
                    GrdUpdl.Enabled = False
                    ddl_Doc0.Enabled = False
                    FileUpload2.Enabled = False
                    btn_updl_2.Enabled = False
                Else
                    GrdUpdl.Enabled = True

                    ddl_Doc0.Enabled = True
                    FileUpload2.Enabled = True
                    btn_updl_2.Enabled = True
                End If
            End If
        End If

        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
        End If


    End Sub


    Public Sub check_process()
        Dim ds1 As DataSet
        ds1 = objdl.student_progress(Session("StudentId"))
        If ds1.Tables(0).Rows.Count > 0 Then

            If ds1.Tables(0).Rows(0)("cand").ToString() = "Y" Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Candidate information first.');window.location='frm_stu_Reg.aspx';", True)
                Process = 1
            End If
            If ds1.Tables(0).Rows(0)("adm").ToString() = "Y" Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Admission information first.');window.location='Frm_Adm.aspx';", True)
                Process = 1
            End If

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill group information first.');window.location='frm_stu_Reg.aspx';", True)
            Process = 1
        End If

    End Sub
    Public Sub biddoc_ddl()



        Dim commandtext As String = "Y_select_Req_Doc"
        ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
        If ds.Tables(0).Rows.Count > 0 Then
            commandtext = "Y_Bind_Req_Doc"
            Dim ds_doc As New DataSet
            ds_doc = objupds.Bind_ddldoc_lock(ds.Tables(0).Rows(0)("Remain_Document").ToString, commandtext, Session("StudentId"))
            ddl_Doc.DataSource = ds_doc.Tables(1)
            ddl_Doc.DataTextField = "Doc_Name"
            ddl_Doc.DataValueField = "Doc_Id"
            ddl_Doc.DataBind()
            ddl_Doc.Items.Insert(0, New ListItem("--Select--", "0"))
        Else
            Msg = "First Fill The Application Form Before Uploading Document"
            objdl.VBShowMess(Msg)
            Session("Msg") = Msg
            Response.Redirect("Frm_home.aspx")

            'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
        End If


    End Sub

    Public Sub biddoc_ddl_oth()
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
        Else
            Msg = "First Fill The Application Form Before Uploading Document"
            objdl.VBShowMess(Msg)
            Session("Msg") = Msg
            Response.Redirect("Frm_home.aspx")

            'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
        End If


    End Sub


    Private Sub ShowMessage(message As String)
        objdl.VBShowMess(message)
        flag = 0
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


    Protected Sub btn_updl_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_updl.Click
        'Dim isPageRefresh As Boolean = False
        'ClientScript.RegisterStartupScript(Me.GetType(), "alert1", "alert('Step 1: Button Clicked');", True)

        '' Page refresh check
        'If Session("CheckRefresh") Is Nothing Or ViewState("CheckRefresh") Is Nothing Then
        '    isPageRefresh = True
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert2", "alert('Step 2: Session or ViewState null');", True)
        'ElseIf Session("CheckRefresh").ToString() <> ViewState("CheckRefresh").ToString() Then
        '    isPageRefresh = True
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert3", "alert('Step 3: Refresh check failed');", True)
        'End If

        'If isPageRefresh = False Then
        '    ClientScript.RegisterStartupScript(Me.GetType(), "alert4", "alert('Step 4: Page is not refresh');", True)

        ' Document validation
        If FileUpload1.FileName.Split("."c).Length - 1 > 1 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert5", "alert('Step 5: Invalid file format');", True)
                objdl.VBShowMess("Please select a file with a proper format.")
                Exit Sub
            End If

            scan_mark = READ_File(FileUpload1, ddl_Doc.SelectedValue)
            ClientScript.RegisterStartupScript(Me.GetType(), "alert6", "alert('Step 6: File read complete');", True)
            If flag = 0 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert7", "alert('Step 7: File read failed');", True)
                Exit Sub
            End If

            If ddl_Doc.SelectedValue = "0" Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert8", "alert('Step 8: No document selected');", True)
                objdl.VBShowMess("Please select a document from the list.")
                Exit Sub
            End If

            Dim fileName As String = FileUpload1.FileName
            Dim extensionsave As String = System.IO.Path.GetExtension(fileName).ToLower()
            Dim docExt As String = extensionsave
            Dim iRetVal As Long = 0
            ClientScript.RegisterStartupScript(Me.GetType(), "alert9", "alert('Step 9: File info ready');", True)

            If Session("storetype") = "sql" Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert10", "alert('Step 10: SQL Upload');", True)

                objupdl.studentid = Session("StudentId")
                objupdl.Doc_id = ddl_Doc.SelectedValue
                objupdl.Documentdata = scan_mark
                objupdl.Certi_No = txt_certiNo.Text
                objupdl.doc_ext = extensionsave
                objupdl.storetype = Session("storetype")
                objupdl.schyear = Session("checkschyear")
                objupdl.filename = fileName

                iRetVal = objupds.update_DOcument(objupdl)
                ClientScript.RegisterStartupScript(Me.GetType(), "alert11", "alert('Step 11: SQL Save Done');", True)

                ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
                ddl_Doc.ClearSelection()
                ddl_Doc.SelectedValue = 0
                lbl_no.Visible = False
                txt_certiNo.Visible = False

                Dim remaindoc As String = String.Join(",", ddl_Doc.Items.Cast(Of ListItem).Skip(1).Select(Function(i) i.Value))
                objupds.update_remaindoc(Session("StudentId"), remaindoc)
                bindgrid()
                GrdUpdl.DataSource = ds.Tables(0)
                GrdUpdl.DataBind()
                ClientScript.RegisterStartupScript(Me.GetType(), "alert12", "alert('Step 12: SQL Upload Complete');", True)

            ElseIf Session("storetype") = "couch" Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert13", "alert('Step 13: CouchDB Upload');", True)

                Dim handler As New HttpClientHandler()

                Using httpClient As New HttpClient(handler) With {.Timeout = TimeSpan.FromMinutes(5)}
                httpClient.DefaultRequestHeaders.ExpectContinue = False



                'Dim couchDbUrl As String = "http://localhost:5984/scandoc"
                'Dim username As String = "Admin"
                'Dim password As String = "Admin"


                Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
                Dim username As String = "admin"
                Dim password As String = "Couch@KCG675423"

                'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
                'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
                'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")

                Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                    httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)

                    Dim testConnectionResponse = httpClient.GetAsync(couchDbUrl).Result
                    Dim testConnectionBody = testConnectionResponse.Content.ReadAsStringAsync().Result

                    If testConnectionResponse.IsSuccessStatusCode Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "couch_success", $"alert('CouchDB Connection Successful.\nStatus: {testConnectionResponse.StatusCode}\nResponse: {testConnectionBody}');", True)
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "couch_fail", $"alert('CouchDB Connection Failed.\nStatus: {testConnectionResponse.StatusCode}\nResponse: {testConnectionBody}');", True)
                        Exit Sub
                    End If


                    Dim studentId As String = Session("StudentId").ToString()
                    Dim docId As String = ddl_Doc.SelectedValue
                    Dim certiNo As String = txt_certiNo.Text
                    Dim documentData As Byte() = scan_mark
                    Dim timestamp As String = DateTime.Now.ToString("yyyyMMddHHmmss")
                    Dim docIdInCouchDB As String = studentId & "_" & docId & "_0_" & timestamp
                    Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/" & docIdInCouchDB
                    Dim physicalFileName As String = studentId & "_" & docId & "_" & Session("checkschyear") & "_0" & docExt

                    Dim rev As String = Nothing
                    Dim getResponse = httpClient.GetAsync(couchDbUrl & "/" & docIdInCouchDB).Result
                    If getResponse.IsSuccessStatusCode Then
                        Dim responseBody = getResponse.Content.ReadAsStringAsync().Result
                        Dim existingDoc = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)
                        rev = existingDoc("_rev").ToString()
                    ElseIf getResponse.StatusCode = Net.HttpStatusCode.NotFound Then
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
                            ClientScript.RegisterStartupScript(Me.GetType(), "alerterr1", "alert('Step X: Failed to create document in CouchDB');", True)
                            Throw New Exception("Failed to create document in CouchDB.")
                        End If
                    End If

                    Dim content As New ByteArrayContent(documentData)
                    Dim contentType As String = If(docExt = ".pdf", "application/pdf", "image/jpeg")
                    content.Headers.ContentType = New MediaTypeHeaderValue(contentType)

                    If Not String.IsNullOrEmpty(rev) Then
                        attachmentUrl &= "?rev=" & rev
                    End If

                    Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result
                    Dim attachBody = attachResponse.Content.ReadAsStringAsync().Result

                    If attachResponse.IsSuccessStatusCode Then
                        Dim attachJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(attachBody)
                        Dim couchDbId As String = attachJson("id").ToString()
                        Dim revId As String = attachJson("rev").ToString()

                        objupdl.Documentdata = scan_mark
                        objupdl.Doc_id = ddl_Doc.SelectedValue
                        objupdl.studentid = studentId
                        objupdl.Certi_No = certiNo
                        objupdl.doc_ext = extensionsave
                        objupdl.CouchDB_Id = couchDbId
                        objupdl.rev_id = revId
                        objupdl.storetype = Session("storetype")
                        objupdl.schyear = Session("checkschyear")
                        objupdl.filename = physicalFileName

                        iRetVal = objupds.update_DOcument(objupdl)

                        If iRetVal = 1 Then
                            ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
                            ddl_Doc.ClearSelection()
                            ddl_Doc.SelectedValue = 0
                            lbl_no.Visible = False
                            txt_certiNo.Visible = False

                            Dim remaindoc As String = String.Join(",", ddl_Doc.Items.Cast(Of ListItem).Skip(1).Select(Function(i) i.Value))
                            objupds.update_remaindoc(Session("StudentId"), remaindoc)
                            bindgrid()
                            GrdUpdl.DataSource = ds.Tables(0)
                            GrdUpdl.DataBind()
                            ClientScript.RegisterStartupScript(Me.GetType(), "alert14", "alert('Step 14: Couch Upload Complete');", True)
                        End If
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alerterr2", "alert('Step X: Upload to CouchDB failed');", True)
                        Throw New Exception("Failed to upload to CouchDB: " & attachBody)
                    End If
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert15", "alert('Step 15: Invalid store type');", True)
                objdl.VBShowMess("Invalid storage type.")
                Exit Sub
            End If
        'End If
    End Sub






    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)

        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("StudentId")
        Session("downloadfrom") = "fresh"
        Dim downloader As New ViewScanDocumnet()
        downloader.DownloadDocument(HttpContext.Current, stid, id, "0")



        'Dim id As String = CType(sender, LinkButton).CommandArgument



        'download(id)
    End Sub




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
    ''Public Shadows Function GetAFile_Dnld_stock(stid As String, Doc_Id As String) As DataTable

    ''    Dim file As New DataTable()
    ''    file = objupds.Download_Doc(stid, Doc_Id)
    ''    Return file

    ''End Function

    Public Function bindgrid()
        commandtext = "V_Bind_Doc_Grid"
        ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
        Return ds
    End Function

    Protected Sub GrdUpdl_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GrdUpdl.RowDeleting

        Dim row As GridViewRow = DirectCast(GrdUpdl.Rows(e.RowIndex), GridViewRow)
        Dim docid1 As Label = DirectCast(row.FindControl("lbldocid"), Label)
        Dim docid As String = docid1.Text
        Dim stdid As String = GrdUpdl.DataKeys(GrdUpdl.Rows(e.RowIndex).RowIndex).Value.ToString
        objupds.deletedoc(stdid, docid, 0, "", 0, 0)
        GrdUpdl.DataSource = bindgrid()
        GrdUpdl.DataBind()
        biddoc_ddl()

    End Sub

    Protected Sub ddl_Doc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Doc.SelectedIndexChanged
        v = ddl_Doc.SelectedValue
        If ddl_Doc.SelectedValue = "CC" Or ddl_Doc.SelectedValue = "IC" Then
            lbl_no.Visible = True
            txt_certiNo.Visible = True
        Else
            lbl_no.Visible = False
            txt_certiNo.Visible = False
        End If
    End Sub

    Protected Sub btn_updl_PreRender(sender As Object, e As EventArgs) Handles btn_updl.PreRender
        Session("CheckRefresh") = Session("CheckRefresh")
    End Sub
    Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click
        'Dim isPageRefresh As Boolean = False

        ' Page refresh check


        'If isPageRefresh = False Then
        ' Validate other document selection
        If ddl_Doc0.SelectedValue = "0" Then
                objdl.VBShowMess("Please select a document from the list.")
                ddl_Doc0.Focus()
                Exit Sub
            End If

            ' Validate uploaded file format
            If FileUpload2.FileName.Split("."c).Length - 1 > 1 Then
                objdl.VBShowMess("Please select a file with a proper format.")
                Exit Sub
            End If

            ' Read and validate file
            scan_mark = READ_File(FileUpload2, ddl_Doc0.SelectedValue)
            If flag = 0 Then Exit Sub

            Dim fileName As String = FileUpload2.FileName
            Dim extensionsave As String = System.IO.Path.GetExtension(fileName).ToLower()
            Dim docExt As String = extensionsave
            Dim iRetVal As Long = 0

            ' Check if max other documents already uploaded
            Dim ds2 As DataSet = objdl.getothdocs(Session("StudentId"), ddl_Doc0.SelectedItem.ToString)
            If ds2.Tables(1).Rows(0)("co").ToString = "3" Then
                objdl.VBShowMess("You can only upload 3 other documents.")
                Exit Sub
            End If

            ' Check if mandatory docs are uploaded before others
            If ddl_Doc.Items.Count > 1 Then
                objdl.VBShowMess("Please upload all mandatory documents before uploading other documents.")
                ddl_Doc.Focus()
                Exit Sub
            End If

            ' Set document metadata
            objupdl.studentid = Session("StudentId")
            objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString()
            objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString + " Other " + ddl_Doc0.SelectedItem.ToString()
            objupdl.doc_ext = extensionsave
            objupdl.Documentdata = scan_mark
            objupdl.filename = fileName
            objupdl.schyear = Session("checkschyear")

        If Session("storetype") = "sql" Then
            objupdl.storetype = "sql"
            iRetVal = objupds.update_DOcument(objupdl)

        ElseIf Session("storetype") = "couch" Then


            Dim couchDbUrl As String = "http://172.17.28.112:5984/mysy"
            Dim username As String = "admin"
            Dim password As String = "Couch@KCG675423"

            'Dim couchDbUrl As String = ConfigurationManager.AppSettings("CouchDbUrl")
            'Dim username As String = ConfigurationManager.AppSettings("CouchDbUsername")
            'Dim password As String = ConfigurationManager.AppSettings("CouchDbPassword")


            Dim studentId As String = Session("StudentId").ToString()
                Dim docId As String = objupdl.Doc_id
                Dim certiNo As String = objupdl.Certi_No

                Dim timestamp As String = DateTime.Now.ToString("yyyyMMddHHmmss")
                Dim docIdInCouchDB As String = studentId & "_" & docId & "_O_" & timestamp
                Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/" & docIdInCouchDB
                Dim physicalFileName As String = studentId & "_" & docId & "_" & Session("checkschyear") & "_O" & docExt

                Using httpClient As New HttpClient()
                    httpClient.Timeout = TimeSpan.FromMinutes(5)
                Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)

                    Dim rev As String = Nothing
                    Dim getResponse = httpClient.GetAsync(couchDbUrl & "/" & docIdInCouchDB).Result
                    If getResponse.IsSuccessStatusCode Then
                        Dim responseBody = getResponse.Content.ReadAsStringAsync().Result
                        Dim existingDoc = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)
                        rev = existingDoc("_rev").ToString()
                    ElseIf getResponse.StatusCode = Net.HttpStatusCode.NotFound Then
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
                            Throw New Exception("Failed to create CouchDB document.")
                        End If
                    End If

                    Dim content As New ByteArrayContent(scan_mark)
                    content.Headers.ContentType = New MediaTypeHeaderValue(If(docExt = ".pdf", "application/pdf", "image/jpeg"))

                    If Not String.IsNullOrEmpty(rev) Then
                        attachmentUrl &= "?rev=" & rev
                    End If

                    Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result
                    Dim attachBody = attachResponse.Content.ReadAsStringAsync().Result

                    If attachResponse.IsSuccessStatusCode Then
                        Dim attachJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(attachBody)
                        objupdl.CouchDB_Id = attachJson("id").ToString()
                        objupdl.rev_id = attachJson("rev").ToString()
                        objupdl.storetype = "couch"
                        objupdl.filename = physicalFileName
                        iRetVal = objupds.update_DOcument(objupdl)
                    Else
                        Throw New Exception("Failed to upload file to CouchDB: " & attachBody)
                    End If
                End Using
            Else
                objdl.VBShowMess("Invalid storage type.")
                Exit Sub
            End If

            ' On success
            If iRetVal = 1 Then
                bindgrid()
                GrdUpdl.DataSource = ds.Tables(0)
                GrdUpdl.DataBind()
            End If
        'End If
    End Sub

    'Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click

    '    If ddl_Doc0.SelectedValue = "0" Then
    '        objdl.VBShowMess("Please select other Document")
    '        ddl_Doc0.Focus()
    '        Exit Sub
    '    End If



    '    commandtext = "V_Select_Scan_Document"
    '    ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))





    '    Dim iRetVal As Long
    '    Dim ds2 As DataSet
    '    scan_mark = Nothing
    '    scan_mark = READ_File(FileUpload2, ddl_Doc0.SelectedValue)
    '    'End If

    '    objupdl.studentid = Session("StudentId")
    '    ds2 = objdl.getothdocs(Session("StudentId"), ddl_Doc0.SelectedItem.ToString)

    '    If ddl_Doc.Items.Count > 1 Then
    '        objdl.VBShowMess("You can only upload other documents only after uploading all mendetory documents(above)")
    '        ddl_Doc.Focus()
    '        Exit Sub
    '    End If


    '    If ds2.Tables(1).Rows(0)("co").ToString = 3 Then
    '        objdl.VBShowMess("You can only upload 3 other documents")
    '        Exit Sub
    '    End If


    '    objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString

    '    objupdl.Documentdata = scan_mark
    '    objupdl.studentid = Session("StudentId")
    '    objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString + " Other " + ddl_Doc0.SelectedItem.ToString

    '    objupdl.doc_ext = extensionsave




    '    If Session("storetype") = "couch" Then
    '        Dim couchDbUrl As String = "http://10.10.2.238:5984/scandoc"

    '        Dim studentId As String = Session("StudentId")
    '        Dim docId As String = ddl_Doc.SelectedValue
    '        Dim certiNo As String = txt_certiNo.Text
    '        Dim docExt As String = extensionsave
    '        Dim documentData As Byte() = scan_mark


    '        ' Save PDF as temporary file
    '        Dim tempFolderPath As String = Path.Combine("E:\TempPDFs", Session("StudentId").ToString())
    '        If Not Directory.Exists(tempFolderPath) Then
    '            Directory.CreateDirectory(tempFolderPath)
    '        End If
    '        Dim tempFilePath As String = Path.Combine(tempFolderPath, studentId & "_" & docId & "." & docExt)
    '        File.WriteAllBytes(tempFilePath, documentData)

    '        ' Create JSON payload for CouchDB
    '        Dim documentJson As String = JsonConvert.SerializeObject(New With {
    '            .StudentId = studentId,
    '            .DocId = docId,
    '            .CertiNo = certiNo,
    '            .DocExt = docExt,
    '            .UploadDate = DateTime.UtcNow.ToString("o")
    '        })

    '        ' CouchDB interaction
    '        Using httpClient As New HttpClient()
    '            Dim username As String = "admin"
    '            Dim password As String = "nic123"
    '            Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
    '            httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)
    '            Dim timestamp As String = DateTime.Now.ToString("yyyyMMddHHmmss")
    '            Dim docIdInCouchDB As String = studentId & "_" & docId & "_" & timestamp
    '            Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"

    '            ' Check if document exists
    '            Dim getResponse = httpClient.GetAsync(couchDbUrl & "/" & docIdInCouchDB).Result
    '            Dim rev As String = String.Empty

    '            If getResponse.IsSuccessStatusCode Then
    '                Dim getResponseBody = getResponse.Content.ReadAsStringAsync().Result
    '                Dim existingDoc = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(getResponseBody)
    '                rev = existingDoc("_rev").ToString()
    '                Console.WriteLine("Document already exists with revision ID: " & rev)
    '            ElseIf getResponse.StatusCode = System.Net.HttpStatusCode.NotFound Then
    '                Console.WriteLine("Document does not exist, creating new document.")
    '            Else
    '                Console.WriteLine("Unexpected response when checking document existence: " & getResponse.StatusCode)
    '            End If

    '            Using fileStream As New FileStream(tempFilePath, FileMode.Open, FileAccess.Read)
    '                Dim content = New StreamContent(fileStream)
    '                Select Case Path.GetExtension(tempFilePath).ToLower()
    '                    Case ".pdf"
    '                        content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf")
    '                    Case ".jpg", ".jpeg"
    '                        content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg")
    '                    Case Else
    '                        Throw New Exception("Unsupported file type: " & docExt)
    '                End Select

    '                'Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"
    '                If Not String.IsNullOrEmpty(rev) Then
    '                    attachmentUrl &= "?_rev=" & rev
    '                End If

    '                Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result

    '                Dim responseBody = attachResponse.Content.ReadAsStringAsync().Result
    '                Dim responseJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)
    '                Dim couchDbId As String = responseJson("id").ToString()
    '                Dim revId As String = responseJson("rev").ToString()
    '                'Dim attachResponse = httpClient.PutAsync(attachmentUrl & "?rev=" & rev, content).Result

    '                If attachResponse.IsSuccessStatusCode Then





    '                    objupdl.Documentdata = scan_mark
    '                    objupdl.studentid = Session("StudentId")
    '                    objupdl.Certi_No = txt_certiNo.Text
    '                    objupdl.doc_ext = extensionsave
    '                    objupdl.CouchDB_Id = couchDbId
    '                    objupdl.rev_id = revId
    '                    objupdl.storetype = Session("storetype")
    '                    iRetVal = objupds.update_DOcument(objupdl)


    '                    ' Update SQL Server with CouchDB document ID
    '                    'Dim updateQuery As String = "UPDATE ScanDoc SET CouchDB_Id = @CouchDBId, rev_id=@rev_id WHERE StudentId = @StudentId AND Doc_id = @DocId"
    '                    'Using updateCommand As New SqlCommand(updateQuery, conn)
    '                    '    updateCommand.Parameters.AddWithValue("@CouchDBId", couchDbId)
    '                    '    updateCommand.Parameters.AddWithValue("@StudentId", studentId)
    '                    '    updateCommand.Parameters.AddWithValue("@DocId", docId)
    '                    '    updateCommand.Parameters.AddWithValue("@rev_id", revId)
    '                    '    updateCommand.ExecuteNonQuery()
    '                    'End Using
    '                    'Console.WriteLine("Document successfully attached to CouchDB with ID: " & docIdInCouchDB)
    '                Else
    '                    Dim errorContent = attachResponse.Content.ReadAsStringAsync().Result
    '                    Console.WriteLine("Failed to attach to CouchDB: " & errorContent)
    '                End If
    '            End Using

    '        End Using



    '    End If

    '    If Session("storetype") = "SQL" Then

    '        objupdl.Documentdata = scan_mark
    '        objupdl.studentid = Session("StudentId")
    '        objupdl.Certi_No = txt_certiNo.Text
    '        objupdl.doc_ext = extensionsave

    '        objupdl.storetype = Session("storetype")
    '        iRetVal = objupds.update_DOcument(objupdl)


    '    End If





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

    Protected Sub GrdUpdl_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class