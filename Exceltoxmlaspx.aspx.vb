Imports System.Data.OleDb
Imports System.Xml
Imports System.Data.SqlClient

Public Class Exceltoxmlaspx
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Public Sub uploadfile()
        ' Path to your Excel file
        Dim excelPath As String = "E:\path\Sheet1.xlsx"
        Dim sheetName As String = "Sheet1$" ' Adjust this if the sheet name is different

        ' 1. Read Data from Excel
        Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & excelPath & ";Extended Properties='Excel 12.0 Xml;HDR=YES;'"
        Dim dataTable As New DataTable()

        Using conn As New OleDbConnection(connStr)
            Try
                conn.Open()
                Dim cmd As New OleDbCommand("SELECT * FROM [" & sheetName & "]", conn)
                Dim adapter As New OleDbDataAdapter(cmd)
                adapter.Fill(dataTable)
            Catch ex As Exception
                Console.WriteLine("Error reading Excel: " & ex.Message)
                Return
            End Try
        End Using

        ' 2. Create XML Document
        Dim xmlDoc As New XmlDocument()
        Dim root As XmlElement = xmlDoc.CreateElement("Students")
        xmlDoc.AppendChild(root)

        For Each row As DataRow In dataTable.Rows
            Dim studentElement As XmlElement = xmlDoc.CreateElement("Student")

            ' Add StudentID
            Dim studentIdElement As XmlElement = xmlDoc.CreateElement("StudentID")
            studentIdElement.InnerText = row("Studentid").ToString() ' Replace "Studentid" with the correct column name
            studentElement.AppendChild(studentIdElement)

            ' Add Name
            Dim nameElement As XmlElement = xmlDoc.CreateElement("Name")
            nameElement.InnerText = row("Name of Candidate").ToString() ' Replace with correct column name
            studentElement.AppendChild(nameElement)

            ' Add Gender
            Dim genderElement As XmlElement = xmlDoc.CreateElement("Gender")
            genderElement.InnerText = row("Gender").ToString() ' Replace with correct column name
            studentElement.AppendChild(genderElement)

            ' Add SeatNo
            Dim seatNoElement As XmlElement = xmlDoc.CreateElement("SeatNo")
            seatNoElement.InnerText = row("Seat No").ToString() ' Replace with correct column name
            studentElement.AppendChild(seatNoElement)

            ' Append Student to root
            root.AppendChild(studentElement)
        Next

        ' Save XML to File
        Dim xmlPath As String = "E:\path\output.xml"
        xmlDoc.Save(xmlPath)
        Console.WriteLine("XML File Created: " & xmlPath)

        ' 3. Insert XML into SQL Server
        Dim connectionString As String = "Your SQL Server Connection String"
        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim query As String = "INSERT INTO YourTable (StudentID, Name, Gender, SeatNo) " &
                                  "SELECT " &
                                  "T.c.value('StudentID[1]', 'VARCHAR(50)'), " &
                                  "T.c.value('Name[1]', 'VARCHAR(50)'), " &
                                  "T.c.value('Gender[1]', 'VARCHAR(10)'), " &
                                  "T.c.value('SeatNo[1]', 'VARCHAR(50)') " &
                                  "FROM @xml.nodes('/Students/Student') AS T(c)"

            Dim command As New SqlCommand(query, connection)
            Dim xmlParam As New SqlParameter("@xml", SqlDbType.Xml)
            xmlParam.Value = xmlDoc.OuterXml
            command.Parameters.Add(xmlParam)

            command.ExecuteNonQuery()
            Console.WriteLine("Data inserted into SQL Server.")
        End Using

        Console.WriteLine("Process completed.")
    End Sub

    Protected Sub btn_upload_Click(sender As Object, e As EventArgs) Handles btn_upload.Click
        uploadfile()
    End Sub
End Class