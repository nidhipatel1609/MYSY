
Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO

Imports System.Data.OleDb
Public Class Upload_Data_Excel
    Inherits System.Web.UI.Page
    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 2058
        ' Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        Session("Schyr") = 2017
        Session("UserID") = 2058
        Session("OfficeID") = 2058

        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")



        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 236S
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 236
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 236
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "236,231"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2019

        'If Session("Rolestr") = Nothing Then
        '    Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
        '    Response.End()

        'End If
        'Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        'Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        'Dim host As String = HttpContext.Current.Request.Url.Host
        ''  path = path.Replace("", "")
        'Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
        'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        'Else
        '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
        '    Response.End()

        'End If
        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
        '    Response.End()

        'End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

           



        End If
    End Sub

    Protected Sub btn_upload_Click(sender As Object, e As EventArgs) Handles btn_upload.Click
        If FileUpload1.HasFile Then
            Try
                ' Save the uploaded file to server
                Dim fileName As String = Path.GetFileName(FileUpload1.FileName)
                Dim filePath As String = Server.MapPath("~/Uploads/") & fileName


                'Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                'Dim fileName As String = Path.GetFileName(FileUpload1.FileName)
                'Dim filePath As String = Path.Combine(desktopPath, fileName)
                'If Not Path.IsPathRooted(filePath) Then
                '    ' If filePath is not rooted, make it rooted by combining it with the desktop path
                '    filePath = Path.Combine(desktopPath, filePath)
                'End If
                FileUpload1.SaveAs(filePath)

                ' Insert data from Excel into SQL Server
                Dim connectionString As String = "Data Source=DESKTOP-Q2PMI3P;Initial Catalog=Yuva;User ID=sa2;Password=sa123"
                Dim excelConnectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};Extended Properties='Excel 12.0 Xml;HDR=YES;'"
                Dim insertCommandText As String = "INSERT INTO StudentData (StudentId, seatNo, NameOfCandidate,Gender,DateOfBirth,MobileNo) VALUES (@Value1, @Value2, @Value3)" ' Update with your table structure

                Using excelConnection As New OleDbConnection(excelConnectionString), _
                      sqlConnection As New SqlConnection(connectionString)
                    excelConnection.Open()
                    sqlConnection.Open()

                    ' Read data from Excel and insert into SQL Server
                    Dim commandText As String = "SELECT * FROM [New Microsoft Excel Worksheet (6)]" ' Update with your sheet name
                    Using excelCommand As New OleDbCommand(commandText, excelConnection)
                        Using excelReader As OleDbDataReader = excelCommand.ExecuteReader()
                            Using sqlCommand As New SqlCommand(insertCommandText, sqlConnection)
                                While excelReader.Read()
                                    sqlCommand.Parameters.AddWithValue("@Value1", excelReader.GetValue(0)) ' Assuming Column1 is in the first position
                                    sqlCommand.Parameters.AddWithValue("@Value2", excelReader.GetValue(1)) ' Assuming Column2 is in the second position
                                    sqlCommand.Parameters.AddWithValue("@Value3", excelReader.GetValue(2))
                                    sqlCommand.Parameters.AddWithValue("@Value3", excelReader.GetValue(3))
                                    sqlCommand.Parameters.AddWithValue("@Value3", excelReader.GetValue(4))
                                    sqlCommand.Parameters.AddWithValue("@Value3", excelReader.GetValue(5)) ' Assuming Column3 is in the third position
                                    sqlCommand.ExecuteNonQuery()
                                    sqlCommand.Parameters.Clear()
                                End While
                            End Using
                        End Using
                    End Using
                End Using


            Catch ex As Exception

            End Try
        Else

        End If
    End Sub
End Class