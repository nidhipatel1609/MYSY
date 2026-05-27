Imports System.Data.SqlClient
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports System.IO

Public Class SqltoCouchdbdoctransfer
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then

            'Directtransfer()
        End If
    End Sub
  





   

  
   


    Public Sub Directtransfer()
        Dim couchDbUrl As String = "http://localhost:5984/scandoc"

        Try
            ' Get connection string from configuration
            Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString

            ' Connect to SQL Server
            Using conn As New SqlConnection(constr)
                conn.Open()

                ' Query to fetch data from ScanDoc table
                Dim yearParam As Integer = ddl_year.SelectedValue
                Dim query As String = "SELECT sd.StudentId, sd.Doc_id, sd.Certi_No, sd.doc_ext, sd.Document_data " & _
                                      "FROM ScanDoc sd " & _
                                      "INNER JOIN Student_Registration sr ON sd.StudentId = sr.StudentId " & _
                                      "WHERE CouchDB_Id IS NULL AND sr.sch_year = @Year"
                Dim documentsToProcess As New List(Of Tuple(Of String, String, String, String, Byte()))
                Using command As New SqlCommand(query, conn)
                    command.Parameters.AddWithValue("@Year", yearParam)
                    Using reader As SqlDataReader = command.ExecuteReader()
                        ' Process each row

                        While reader.Read()
                            ' Extract data from SQL Server row
                            Dim studentId As String = reader("StudentId").ToString()
                            Dim docId As String = reader("Doc_id").ToString()
                            Dim certiNo As String = reader("Certi_No").ToString()
                            Dim docExt As String = reader("doc_ext").ToString()
                            Dim documentData As Byte() = CType(reader("Document_data"), Byte())

                            ' Add extracted data to a list for processing later
                            documentsToProcess.Add(Tuple.Create(studentId, docId, certiNo, docExt, documentData))
                        End While
                    End Using
                    ' Process each document after exiting reader loop
                    For Each docData In documentsToProcess
                        Dim studentId As String = docData.Item1
                        Dim docId As String = docData.Item2
                        Dim certiNo As String = docData.Item3
                        Dim docExt As String = docData.Item4
                        Dim documentData As Byte() = docData.Item5

                        Try
                            ' Save PDF as temporary file
                            Dim tempFolderPath As String = Path.Combine("E:\TempPDFs", yearParam.ToString())
                            If Not Directory.Exists(tempFolderPath) Then
                                Directory.CreateDirectory(tempFolderPath)
                            End If
                            Dim tempFilePath As String = Path.Combine(tempFolderPath, studentId & "_" & docId & "." & docExt)
                            File.WriteAllBytes(tempFilePath, documentData)

                            ' Create JSON payload for CouchDB
                            Dim documentJson As String = JsonConvert.SerializeObject(New With {
                                .StudentId = studentId,
                                .DocId = docId,
                                .CertiNo = certiNo,
                                .DocExt = docExt,
                                .UploadDate = DateTime.UtcNow.ToString("o")
                            })

                            ' CouchDB interaction
                            Using httpClient As New HttpClient()
                                Dim username As String = "Admin"
                                Dim password As String = "Admin"
                                Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                                httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)

                                Dim docIdInCouchDB As String = studentId & "_" & docId
                                Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"

                                ' Check if document exists
                                Dim getResponse = httpClient.GetAsync(couchDbUrl & "/" & docIdInCouchDB).Result
                                Dim rev As String = String.Empty

                                If getResponse.IsSuccessStatusCode Then
                                    Dim getResponseBody = getResponse.Content.ReadAsStringAsync().Result
                                    Dim existingDoc = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(getResponseBody)
                                    rev = existingDoc("rev").ToString()
                                    Console.WriteLine("Document already exists with revision ID: " & rev)
                                ElseIf getResponse.StatusCode = System.Net.HttpStatusCode.NotFound Then
                                    Console.WriteLine("Document does not exist, creating new document.")
                                Else
                                    Console.WriteLine("Unexpected response when checking document existence: " & getResponse.StatusCode)
                                End If

                                Using fileStream As New FileStream(tempFilePath, FileMode.Open, FileAccess.Read)
                                    Dim content = New StreamContent(fileStream)
                                    Select Case Path.GetExtension(tempFilePath).ToLower()
                                        Case ".pdf"
                                            content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf")
                                        Case ".jpg", ".jpeg"
                                            content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg")
                                        Case Else
                                            Throw New Exception("Unsupported file type: " & docExt)
                                    End Select

                                    'Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"
                                    If Not String.IsNullOrEmpty(rev) Then
                                        attachmentUrl &= "?rev=" & rev
                                    End If

                                    Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result

                                    Dim responseBody = attachResponse.Content.ReadAsStringAsync().Result
                                    Dim responseJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)
                                    Dim couchDbId As String = responseJson("id").ToString()
                                    Dim revId As String = responseJson("rev").ToString()
                                    'Dim attachResponse = httpClient.PutAsync(attachmentUrl & "?rev=" & rev, content).Result

                                    If attachResponse.IsSuccessStatusCode Then

                                       
                                        ' Update SQL Server with CouchDB document ID
                                        Dim updateQuery As String = "UPDATE ScanDoc SET CouchDB_Id = @CouchDBId, rev_id=@rev_id WHERE StudentId = @StudentId AND Doc_id = @DocId"
                                        Using updateCommand As New SqlCommand(updateQuery, conn)
                                            updateCommand.Parameters.AddWithValue("@CouchDBId", couchDbId)
                                            updateCommand.Parameters.AddWithValue("@StudentId", studentId)
                                            updateCommand.Parameters.AddWithValue("@DocId", docId)
                                            updateCommand.Parameters.AddWithValue("@rev_id", revId)
                                            updateCommand.ExecuteNonQuery()
                                        End Using
                                        Console.WriteLine("Document successfully attached to CouchDB with ID: " & docIdInCouchDB)
                                    Else
                                        Dim errorContent = attachResponse.Content.ReadAsStringAsync().Result
                                        Console.WriteLine("Failed to attach to CouchDB: " & errorContent)
                                    End If
                                End Using
                            End Using
                        Catch ex As Exception
                            Console.WriteLine("Error processing document: " & ex.Message)
                        End Try
                    Next

                End Using
            End Using
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub






    Public Sub ProcessDocumentsAndUploadToCouchDB()
        Dim couchDbUrl As String = "http://localhost:5984/scandoc"
        Dim tempFolderPath As String
        Dim yearParam As Integer = ddl_year.SelectedValue

        ' Set the folder path based on user input
        

        ' Ensure the folder exists
      

        Try
            ' Get connection string from configuration
            Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString

            ' Connect to SQL Server
            Using conn As New SqlConnection(constr)
                conn.Open()

                ' Query to fetch data from ScanDoc table
                Dim query As String = "SELECT sd.StudentId, sd.Doc_id, sd.Certi_No, sd.doc_ext, sd.row_num, sd.File_name, sd.Folder_name " & _
                                      "FROM ScanDoc sd " & _
                                      "WHERE sd.sch_year = @Year AND sd.row_num BETWEEN @FromRow AND @ToRow"
                Dim documentsToProcess As New List(Of Tuple(Of String, Integer, String, String, String, String, String))
                Using command As New SqlCommand(query, conn)
                    command.Parameters.AddWithValue("@Year", yearParam)
                    command.Parameters.AddWithValue("@FromRow", txt_from.Text)
                    command.Parameters.AddWithValue("@ToRow", txt_to.Text)
                    Using reader As SqlDataReader = command.ExecuteReader()
                        ' Process each row
                        While reader.Read()
                            ' Extract data from SQL Server row
                            Dim studentId As String = reader("StudentId").ToString()
                            Dim rownum As Integer = reader("row_num")
                            Dim docId As String = reader("Doc_id").ToString()
                            Dim certiNo As String = reader("Certi_No").ToString()
                            Dim docExt As String = reader("doc_ext").ToString()
                            Dim fileName As String = reader("File_name").ToString()
                            Dim folderName As String = reader("Folder_name").ToString()

                            ' Add extracted data to a list for processing later
                            documentsToProcess.Add(Tuple.Create(studentId, rownum, docId, certiNo, docExt, fileName, folderName))
                        End While
                    End Using
                End Using

                ' Process each document after exiting reader loop
                For Each docData In documentsToProcess
                    Dim studentId As String = docData.Item1
                    Dim rownum As Integer = docData.Item2
                    Dim docId As String = docData.Item3
                    Dim certiNo As String = docData.Item4
                    Dim docExt As String = docData.Item5
                    Dim fileName As String = docData.Item6
                    Dim folderName As String = docData.Item7

                    Try


                        
                        tempFolderPath = Path.Combine("E:\NetDocsFTP", yearParam.ToString(), folderName)

                        'Dim parts As String() = fileName.Split("."c)
                        'Dim fileNameWithoutExtension As String = parts(0)

                        ' Construct the full file path using the file name from the database
                        Dim tempFilePath As String = Path.Combine(tempFolderPath, fileName)

                        ' Ensure the file exists in the folder
                        If Not File.Exists(tempFilePath) Then
                            Console.WriteLine("File not found: " & tempFilePath)
                            Continue For ' Skip this document if the file is not found
                        End If

                        ' Prepare the file for uploading to CouchDB
                        Using httpClient As New HttpClient()
                            ' Set up CouchDB authentication
                            Dim username As String = "Admin"
                            Dim password As String = "Admin"
                            Dim credentials As String = Convert.ToBase64String(Encoding.ASCII.GetBytes(username & ":" & password))
                            httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials)

                            ' Upload the document to CouchDB
                            Dim docIdInCouchDB As String = studentId & "_" & docId
                            Dim attachmentUrl As String = couchDbUrl & "/" & docIdInCouchDB & "/file"

                            ' Open the file and create a file stream to upload
                            Using fileStream As New FileStream(tempFilePath, FileMode.Open, FileAccess.Read)
                                Dim content = New StreamContent(fileStream)

                                ' Set content type based on file extension
                                Select Case Path.GetExtension(tempFilePath).ToLower()
                                    Case ".pdf"
                                        content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf")
                                    Case ".jpg", ".jpeg"
                                        content.Headers.ContentType = New System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg")
                                    Case Else
                                        Throw New Exception("Unsupported file type: " & docExt)
                                End Select

                                ' Send the PUT request to upload the file
                                Dim attachResponse = httpClient.PutAsync(attachmentUrl, content).Result

                                If attachResponse.IsSuccessStatusCode Then
                                    ' Parse the CouchDB response
                                    Dim responseBody = attachResponse.Content.ReadAsStringAsync().Result
                                    Dim responseJson = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseBody)

                                    ' Get the document ID and revision ID from CouchDB response
                                    Dim couchDbId As String = responseJson("id").ToString()
                                    Dim revId As String = responseJson("rev").ToString()

                                    ' Update SQL Server with CouchDB document ID and revision ID
                                    Dim updateQuery As String = "UPDATE ScanDoc SET CouchDB_Id = @CouchDBId, rev_id = @RevId WHERE StudentId = @StudentId AND Doc_id = @DocId"
                                    Using updateCommand As New SqlCommand(updateQuery, conn)
                                        updateCommand.Parameters.AddWithValue("@CouchDBId", couchDbId)
                                        updateCommand.Parameters.AddWithValue("@RevId", revId)
                                        updateCommand.Parameters.AddWithValue("@StudentId", studentId)
                                        updateCommand.Parameters.AddWithValue("@DocId", docId)
                                        ' Execute the update command to save the CouchDB IDs in the database
                                        updateCommand.ExecuteNonQuery()
                                    End Using

                                    Console.WriteLine("Document successfully uploaded to CouchDB with ID: " & couchDbId & ", Rev: " & revId)
                                Else
                                    ' Log failure to attach the document
                                    Dim errorContent = attachResponse.Content.ReadAsStringAsync().Result
                                    Console.WriteLine("Failed to upload to CouchDB: " & errorContent)
                                End If
                            End Using
                        End Using

                    Catch ex As Exception
                        Console.WriteLine("Error processing document: " & ex.Message)
                    End Try
                Next

                objdl.VBShowMess("Successfully processed documents and updated database.")
            End Using
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'ViewDocument()
        DownloadDocuments(TextBox1.Text)
        ProcessDocumentsAndUploadToCouchDB()

    End Sub
    Public Sub DownloadDocuments(studentId As String)
        ' Connection string for SQL Server
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim couchDbUrl As String = "http://localhost:5984/scandoc" ' CouchDB URL

        Try
            ' Create SQL connection to fetch the CouchDB_Id for the given StudentId
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Query to fetch CouchDB_Id for the specific StudentId
                Dim query As String = "SELECT sd.CouchDB_Id, sd.rev_id, sd.doc_ext " & _
                                      "FROM ScanDoc sd " & _
                                      "INNER JOIN Student_Registration sr ON sd.StudentId = sr.StudentId " & _
                                      "WHERE sd.StudentId = @StudentId"

                Using command As New SqlCommand(query, conn)
                    command.Parameters.AddWithValue("@StudentId", TextBox1.Text)

                    ' Execute the query and fetch the CouchDB_Id(s)
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.HasRows Then


                            Dim studentFolderPath As String = Path.Combine("E:\Documents\", studentId)
                            If Not Directory.Exists(studentFolderPath) Then
                                Directory.CreateDirectory(studentFolderPath)
                            End If




                            ' Iterate over each row
                            While reader.Read()
                                Dim couchDbId As String = reader("CouchDB_Id").ToString()
                                Dim revId As String = reader("rev_id").ToString()
                                Dim docExt As String = reader("doc_ext").ToString()

                                ' Construct the attachment URL for CouchDB
                                Dim attachmentUrl As String = couchDbUrl & "/" & couchDbId & "/file?rev=" & revId
                                ' Retrieve the document from CouchDB using the CouchDB_Id
                                Dim fileBytes As Byte() = DownloadFileFromCouchDB(attachmentUrl)

                                If fileBytes IsNot Nothing Then
                                    ' --------For Bulk
                                    ' SaveDocumentLocally(fileBytes, studentFolderPath, couchDbId, revId, docExt)
                                    '--------For bulk
                                    ' ------For Single Doc----
                                    Response.Clear()
                                    Response.ContentType = GetContentType(docExt)
                                    Response.AddHeader("Content-Disposition", "inline; filename=" & couchDbId & "." & docExt)
                                    Response.BinaryWrite(fileBytes)
                                    Response.End()
                                    ' ------For Single Doc----
                                Else

                                    Console.WriteLine("Error: File for document " & couchDbId & " could not be retrieved.")
                                End If
                            End While
                        Else
                            Console.WriteLine("Error: No documents found for StudentId " & studentId)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception

            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub
    Private Function DownloadFileFromCouchDB(url As String) As Byte()
        Try
            Dim username As String = "Admin"
            Dim password As String = "Admin"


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
        Catch ex As Exception

            Console.WriteLine("Error downloading file: " & ex.Message)
            Return Nothing
        End Try
    End Function
    Private Sub SaveDocumentLocally(fileBytes As Byte(), studentFolderPath As String, couchDbId As String, revId As String, docExt As String)
        Try




            Dim savePath As String = Path.Combine(studentFolderPath, couchDbId & "." & docExt)


            File.WriteAllBytes(savePath, fileBytes)
            Console.WriteLine("Document saved: " & savePath)




           
        Catch ex As Exception
            Console.WriteLine("Error saving document: " & ex.Message)
        End Try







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

    Protected Sub Transfer_Click(sender As Object, e As EventArgs) Handles Transfer.Click

    End Sub
End Class