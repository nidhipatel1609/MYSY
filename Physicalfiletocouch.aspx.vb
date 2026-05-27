Imports System.Net.Http
Imports System.IO
Imports Newtonsoft.Json
Imports System.Threading.Tasks
Imports org.w3c.dom
Imports.Threading.Tasks

Public Class Physicalfiletocouch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    ' Function to upload a file to CouchDB and return the rev ID
    Public Async Function UploadFileToCouchDBAndUpdateSQL(ByVal filePath As String, ByVal fileName As String) As Task
        Try
            ' Read the file data (binary format)
            Dim fileData As Byte() = File.ReadAllBytes(filePath)

            ' Upload the file to CouchDB and get the rev ID
            Dim revId As String = Await UploadToCouchDB(fileName, fileData)

            ' Update SQL database with the file path and rev ID
            UpdateSQLDatabase(fileName, revId)

        Console.WriteLine($"Successfully uploaded {fileName} to CouchDB and updated SQL.")
        Catch ex As Exception
        Console.WriteLine($"Error processing {fileName}: {ex.Message}")
        End Try
    End Function

    ' Function to upload the file to CouchDB and get the rev ID
    Public Async Function UploadToCouchDB(ByVal fileName As String, ByVal fileData As Byte()) As Task(Of String)
        Dim client As New HttpClient()

        ' Define the CouchDB URL and database
        Dim couchDBUrl As String = "http://localhost:5984/your_database"

        ' Encode the file data as Base64
        Dim base64FileData As String = Convert.ToBase64String(fileData)

        ' Define the document to upload (you can add other fields if needed)
    Dim document As New With {
        Key ._id = fileName,           ' Use file name as ID or generate a unique ID
        Key.file_data = base64FileData ' File data in Base64 format
    }

        ' Serialize the document to JSON
        Dim jsonData As String = JsonConvert.SerializeObject(Document)

        ' Prepare the HTTP request to upload the document
        Dim content As New StringContent(jsonData, System.Text.Encoding.UTF8, "application/json")
        Dim response As HttpResponseMessage = Await client.PostAsync(couchDBUrl, content)

        ' Check if the upload was successful
        If response.IsSuccessStatusCode Then
            ' Get the response body and extract the rev ID
            Dim responseBody As String = Await response.Content.ReadAsStringAsync()
            Dim revId As String = GetRevId(responseBody)
            Return revId
        Else
            Throw New Exception("Error uploading to CouchDB: " & response.StatusCode.ToString())
        End If
    End Function

    ' Function to parse the rev ID from the CouchDB response
    Private Function GetRevId(ByVal responseBody As String) As String
        Dim jsonResponse As JObject = JObject.Parse(responseBody)
        Return jsonResponse("rev").ToString()
    End Function

    ' Function to process all files in the folder
    Public Async Sub ProcessFilesInDirectory(ByVal directoryPath As String)
        Try
            ' Get all files in the directory
            Dim files As String() = Directory.GetFiles(directoryPath)

            ' Process each file
            For Each filePath As String In files
                ' Get the file name (without the directory path)
                Dim fileName As String = Path.GetFileName(filePath)

                ' Upload the file and update SQL
                Await UploadFileToCouchDBAndUpdateSQL(filePath, fileName)
            Next

            Console.WriteLine("All files have been processed.")
        Catch ex As Exception
        Console.WriteLine($"Error processing files: {ex.Message}")
        End Try
    End Sub

End Class