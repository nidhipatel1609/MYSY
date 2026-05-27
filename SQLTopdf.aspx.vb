Imports System.Data.SqlClient
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports System.IO
Public Class SQLTopdf
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then

        End If
    End Sub

    Protected Sub btn_generate_Click(sender As Object, e As EventArgs) Handles btn_generate.Click


        Try
            Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
            Dim conn As New SqlConnection(constr)
            conn.Open()
            ' Connect to SQL Server
            'Using connection As New SqlConnection(connectionString)
            '    connection.Open()

            ' Query to fetch data from ScanDoc table

            Dim yearParam As Integer = ddl_year.SelectedValue


           
            Dim query As String = "SELECT sd.StudentId, sd.Document_data, sd.Doc_id, sd.Certi_No, sd.doc_ext " & _
                        "FROM ScanDoc sd " & _
                        "INNER JOIN Student_Registration sr ON sd.StudentId = sr.StudentId " & _
                        "WHERE sr.sch_year = @Year"
            Using command As New SqlCommand(query, conn)
                command.Parameters.AddWithValue("@Year", yearParam)
                Using reader As SqlDataReader = command.ExecuteReader()
                    ' Loop through the SQL rows
                    While reader.Read()
                        ' Map SQL data to variables
                        Dim studentId As String = reader("StudentId").ToString()
                        Dim documentData As Byte() = CType(reader("Document_data"), Byte())
                        Dim docId As String = reader("Doc_id").ToString()
                        Dim certiNo As String = reader("Certi_No").ToString()
                        Dim docExt As String = reader("doc_ext").ToString()




                        Dim directoryPathbefore As String = Path.Combine("E:\", String.Format("document{0}", yearParam))

                        'Dim directoryPathbefore As String = Path.Combine("E:\", "document2015before")
                        If Not Directory.Exists(directoryPathbefore) Then
                            Directory.CreateDirectory(directoryPathbefore)
                        End If

                        ' Save the document as a physical file
                        Dim filePathbefore As String = Path.Combine(directoryPathbefore, String.Format("{0}_{1}.{2}", studentId, docId, docExt))
                        File.WriteAllBytes(filePathbefore, documentData)

                        Console.WriteLine(String.Format("Document for StudentId {0} saved to physical folder at {1}.", studentId, filePathbefore))



                    End While
                End Using

            End Using

            'End Using
        Catch ex As Exception
            Console.WriteLine(String.Format("Error: {0}", ex.Message))
        End Try

    End Sub
End Class