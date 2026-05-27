Imports System.Data.SqlClient
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports System.IO

Public Class sqltocouchphysicalfile
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Public Sub Directtransfer()


        'Try
        ' Get connection string from configuration
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString

        ' Connect to SQL Server
        Using conn As New SqlConnection(constr)
            conn.Open()

            ' Query to fetch data from ScanDoc table
            Dim yearParam As Integer = ddl_year.SelectedValue
            Dim query As String = "SELECT sd.StudentId, sd.Doc_id, sd.Certi_No, sd.doc_ext, sd.row_num, sd.Document_data,sd.sch_year " & _
                                  "FROM ScanDoc sd " & _
                                  "WHERE sd.sch_year = @Year and  row_num BETWEEN @FromRow AND @ToRow"
            Dim documentsToProcess As New List(Of Tuple(Of String, Integer, String, String, String, Byte(), Integer))
            Using command As New SqlCommand(query, conn)
                command.Parameters.AddWithValue("@Year", yearParam)
                command.Parameters.AddWithValue("@FromRow", txt_from.Text)
                command.Parameters.AddWithValue("@ToRow", txt_to.Text)
                Using reader As SqlDataReader = command.ExecuteReader()
                    ' Process each row

                    While reader.Read()
                        ' Extract data from SQL Server row
                        Dim studentId As String = reader("StudentId").ToString()
                        Dim rownum As Integer = reader("row_num").ToString()
                        Dim docId As String = reader("Doc_id").ToString()
                        Dim certiNo As String = reader("Certi_No").ToString()
                        Dim docExt As String = reader("doc_ext").ToString()
                        Dim documentData As Byte() = CType(reader("Document_data"), Byte())
                        Dim schyear As Integer = reader("sch_year").ToString()

                        ' Add extracted data to a list for processing later
                        documentsToProcess.Add(Tuple.Create(studentId, rownum, docId, certiNo, docExt, documentData, schyear))
                    End While
                End Using
                ' Process each document after exiting reader loop
                For Each docData In documentsToProcess
                    Dim studentId As String = docData.Item1
                    Dim rownum As Integer = docData.Item2
                    Dim docId As String = docData.Item3
                    Dim certiNo As String = docData.Item4
                    Dim docExt As String = docData.Item5
                    Dim documentData As Byte() = docData.Item6
                    Dim schyear As Integer = docData.Item7

                    'Try
                    ' Save PDF as temporary file


                    'Dim projectDirectory As String = Server.MapPath("~") ' Gets the root directory of the project
                    'Dim tempFolderPath As String = Path.Combine(projectDirectory, yearParam.ToString())

                    'If Not Directory.Exists(tempFolderPath) Then
                    '    Directory.CreateDirectory(tempFolderPath)
                    'End If



                    'Dim ftpServer As String = "ftp://10.154.32.4"
                    'Dim ftpFolderPath As String = "/your/ftp/folder/" & yearParam.ToString() ' Directory on the FTP server
                    'Dim ftpUsername As String = "your-ftp-username"
                    'Dim ftpPassword As String = "your-ftp-password"
                    Dim tempFolderPath As String
                    If (txt_foldername.Text = "") Then
                        tempFolderPath = Path.Combine("E:\NetDocsFTP", yearParam.ToString())
                        If Not Directory.Exists(tempFolderPath) Then
                            Directory.CreateDirectory(tempFolderPath)
                        End If
                    Else
                        tempFolderPath = Path.Combine("E:\NetDocsFTP", txt_foldername.Text)
                        If Not Directory.Exists(tempFolderPath) Then
                            Directory.CreateDirectory(tempFolderPath)
                        End If
                    End If



                  
                    Dim filename As String = studentId & "_" & docId & "_" & schyear & "_" & "0" & "_" & rownum & docExt
                    Dim tempFilePath As String = Path.Combine(tempFolderPath, studentId & "_" & docId & "_" & schyear & "_" & "0" & "_" & rownum & docExt)
                    File.WriteAllBytes(tempFilePath, documentData)



                    Dim updateQuery As String = "UPDATE ScanDoc SET File_name = @FilePath , Filecreated_time=GETDATE()   WHERE StudentId = @StudentId AND Doc_id = @DocId"
                    Using updateCommand As New SqlCommand(updateQuery, conn)
                        updateCommand.Parameters.AddWithValue("@FilePath", filename)
                        updateCommand.Parameters.AddWithValue("@StudentId", studentId)
                        updateCommand.Parameters.AddWithValue("@DocId", docId)

                        ' Execute the update command to save the file path in the database
                        updateCommand.ExecuteNonQuery()
                    End Using

                    'Catch ex As Exception
                    '    Console.WriteLine("Error processing document: " & ex.Message)
                    'End Try
                Next

            End Using
            objdl.VBShowMess("Successfully created")
        End Using
        'Catch ex As Exception
        '    Console.WriteLine("Error: " & ex.Message)
        'End Try
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Directtransfer()
    End Sub
End Class