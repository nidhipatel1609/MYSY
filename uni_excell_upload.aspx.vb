Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Data
Imports System.Data.OleDb

Imports System.Configuration

Imports Microsoft
Imports System.Reflection
Imports System.Diagnostics

Imports Microsoft.Office.Interop.Excel
Imports Excel = Microsoft.Office.Interop.Excel
Imports ClosedXML.Excel


Public Class uni_excell_upload
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, ds2, ds As DataSet
    Dim officeid, flag As Integer
    Dim strid, col1, col2, col3, col0 As String
    ' Dim dt As DataTable
    Dim dt As New System.Data.DataTable()
    Dim msg As String
    Dim flagc As Integer = 0, flagy As Integer = 0, flagd As Integer = 0
    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Ashish"
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
            'ElseIf Session("Designation") <> "Help Desk Controller" Then
            '    Response.Redirect("Frm_Admin.aspx")
        End If
       

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then


        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
    End Sub


    Sub DeleteFilesFromFolder(Folder As String)
        If Directory.Exists(Folder) Then
            For Each _file As String In Directory.GetFiles(Folder)
                File.Delete(_file)
            Next
            For Each _folder As String In Directory.GetDirectories(Folder)

                DeleteFilesFromFolder(_folder)
            Next

        End If

    End Sub



    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        flagc = 0
        flagy = 0
        flagd = 0
        lbl_green.Visible = False
        lbl_red.Visible = False
        lbl_yel.Visible = False



        If FileUpload1.HasFile Then
            Dim FileName As String = Path.GetFileName(FileUpload1.PostedFile.FileName)
            Dim Extension As String = Path.GetExtension(FileUpload1.PostedFile.FileName)
            'Dim FolderPath As String = ConfigurationManager.AppSettings("FolderPath")

            Dim FolderPath As String = "\Excel\"
            Dim FilePath As String = Server.MapPath(FolderPath + FileName)

            Dim dirPath As String = Server.MapPath(FolderPath)

            DeleteFilesFromFolder(dirPath)

            FileUpload1.SaveAs(FilePath)
            Import_To_Grid(FilePath, Extension, "Yes")
            btn_save.Visible = True
            GridView1.Visible = True
        Else
            GridView1.Visible = False

            btn_save.Visible = False

            objdl.VBShowMess("Please select excel sheet to upload")
        End If
        If flagy > 0 Then
            objdl.VBShowMess("Please remove colored rows from excel.")
            lbl_red.Visible = True


        End If
        If flagc > 0 Then
            objdl.VBShowMess("Please remove colored rows from excel.")
            lbl_yel.Visible = True


        End If
        If flagd > 0 Then
            objdl.VBShowMess("Please remove colored rows from excel.")
            lbl_green.Visible = True


        End If
    End Sub



    Protected Sub PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
     
        Dim FolderPath As String = ConfigurationManager.AppSettings("FolderPath")
        Dim FileName As String = GridView1.Caption
        Dim Extension As String = Path.GetExtension(FileName)
        Dim FilePath As String = Server.MapPath(FolderPath + FileName)

        Import_To_Grid(FilePath, Extension, "Yes")
        GridView1.PageIndex = e.NewPageIndex
        GridView1.DataBind()
    End Sub



    Private Sub Import_To_Grid(ByVal FilePath As String, ByVal Extension As String, ByVal isHDR As String)
        Dim conStr As String = ""

        Select Case Extension
            Case ".xls"
                'Excel 97-03 
                conStr = ConfigurationManager.ConnectionStrings("Excel03ConString").ConnectionString
                Exit Select
            Case ".xlsx"
                'Excel 07 
                conStr = ConfigurationManager.ConnectionStrings("Excel07ConString").ConnectionString
                Exit Select
        End Select
        conStr = String.Format(conStr, FilePath, isHDR)

        Dim connExcel As New System.Data.OleDb.OleDbConnection(conStr)
        Dim cmdExcel As New OleDbCommand()
        Dim oda As New OleDbDataAdapter()


        cmdExcel.Connection = connExcel

        'Get the name of First Sheet 
        connExcel.Open()
        Dim dtExcelSchema As System.Data.DataTable
        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
        Dim SheetName As String = dtExcelSchema.Rows(0)("TABLE_NAME").ToString()
        connExcel.Close()

        'Read Data from First Sheet 
        connExcel.Open()
        cmdExcel.CommandText = "SELECT * From [" & SheetName & "]"
        oda.SelectCommand = cmdExcel
        oda.Fill(dt)
        connExcel.Close()

        'check proper name 
        col0 = dt.Columns(0).ColumnName.ToString
        col1 = dt.Columns(1).ColumnName.ToString
        col2 = dt.Columns(2).ColumnName.ToString
        col3 = dt.Columns(3).ColumnName.ToString

        If Not (col0 = "StudentId" And col1 = "tution_fee_sahay" And col2 = "hostel_sahay" And col3 = "book_sahay") Then
            objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
            Exit Sub



        End If
        If dt.Columns.Count > 4 Then
            objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
            Exit Sub

        End If

        'Bind Data to GridView 

        GridView1.Caption = Path.GetFileName(FilePath)
        ds = objdl.get_excel_data(dt)

        GridView1.DataSource = ds
        GridView1.DataBind()
        color_grid(GridView1)
        If GridView1.Rows.Count < 1 Then
            objdl.VBShowMess("Excel sheet is not having any data")
        End If

        Session("myTable") = dt

    End Sub


    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        lbl_red.Visible = False
        lbl_yel.Visible = False
        lbl_green.Visible = False
        dt = Session("myTable")
        Dim cc, cr As Int32
        If dt.Rows.Count < 1 Then
            objdl.VBShowMess("Excel sheet is not having any data")
            Exit Sub
        End If

        Trim_DataTable(dt)
        color_grid(GridView1)

        If Not (flagc = 0 And flagy = 0 And flagd = 0) Then
            If flagy > 0 Then
                lbl_red.Visible = True
            End If
            If flagc > 0 Then
                lbl_yel.Visible = True
            End If

            If flagd > 0 Then
                lbl_green.Visible = True
            End If


            objdl.VBShowMess("Please remove colored rows from excel.")
            Exit Sub
        End If




      
   

        GridView1.Visible = False
        btn_save.Visible = False
        objdl.update_excel_detail(dt)
        objdl.VBShowMess("Excel sheet data saved.")

    End Sub


    Protected Sub Trim_DataTable(dt As DataTable)
        For Each Row As DataRow In dt.Rows
            For Each Col As DataColumn In dt.Columns

                If Col.DataType = System.Type.GetType("System.String") Then
                    If IsDBNull(Row.Item(Col.ColumnName)) Then
                        Row.Item(Col.ColumnName) = ""
                    Else
                        Row.Item(Col.ColumnName) = Row.Item(Col.ColumnName).trim
                    End If
                End If
            Next
        Next
    End Sub

    Protected Sub color_grid(gv As GridView)
        Dim rowc, colc As Integer
        Dim str As String
        rowc = gv.Rows.Count
        Dim tempInt As Integer

        For i As Integer = 0 To rowc - 1
            For j As Integer = 0 To 5
                If j = 0 Then
                    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

                ElseIf j = 4 Then
                    str = gv.Rows(i).Cells(j).Text

                    If str = "Y" Then
                        gv.Rows(i).ForeColor = Color.Red
                        ' gv.Rows(i).BackColor = Color.Black
                        flagy = flagy + 1
                        ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                    End If
                    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                ElseIf j = 5 Then
                    str = gv.Rows(i).Cells(j).Text

                    If str <> "Y" Then
                        gv.Rows(i).ForeColor = Color.Green
                        ' gv.Rows(i).BackColor = Color.Black
                        flagd = flagd + 1
                        ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                    End If
                    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

                Else
                    str = gv.Rows(i).Cells(j).Text

                    If Integer.TryParse(str, tempInt) Then
                    Else
                        gv.Rows(i).Cells(j).BackColor = Color.Yellow
                        flagc = flagc + 1
                        ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                    End If
                    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd


                End If
            Next
        Next

        'If flag > 0 Then
        '    objdl.VBShowMess("You are having some values(red) not appropriate according to database.these highlighted values will replace null value in database.")

        'End If

        'If flagy > 0 Then
        '    objdl.VBShowMess("Selected (grey) student are already locked please remove them from excel sheet")
        '    Exit Sub
        'End If


    End Sub




End Class