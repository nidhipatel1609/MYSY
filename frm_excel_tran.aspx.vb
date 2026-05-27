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
Imports System.Net.NetworkInformation

Public Class frm_excel_tran
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, ds2, ds As DataSet
    Dim officeid, flag As Integer
    Dim strid, col1, col2, col3, col4, col0 As String
    ' Dim dt As DataTable
    Dim dt, dt_ren As New System.Data.DataTable()
    Dim msg As String
    Dim flagc As Integer = 0, flagy As Integer = 0, flagd As Integer = 0
    Dim flagc_ren As Integer = 0, flagy_ren As Integer = 0, flagd_ren As Integer = 0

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


    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Ashish"
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            '  path = path.Replace("", "")
            Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
            If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            Else
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ViewState("UserID") = Session("UserID")


        End If

        If ViewState("UserID").ToString <> Session("UserID").ToString Then
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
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
        Try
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



    Protected Sub PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
        Try
            Dim FolderPath As String = ConfigurationManager.AppSettings("FolderPath")
            Dim FileName As String = GridView1.Caption
            Dim Extension As String = Path.GetExtension(FileName)
            Dim FilePath As String = Server.MapPath(FolderPath + FileName)

            Import_To_Grid(FilePath, Extension, "Yes")
            GridView1.PageIndex = e.NewPageIndex
            GridView1.DataBind()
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



    Private Sub Import_To_Grid(ByVal FilePath As String, ByVal Extension As String, ByVal isHDR As String)
        Try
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

            If Not (col0 = "StudentId" And col1 = "bank_tr_no" And col2 = "tran_status" And col3 = "tran_fail_res") Then
                objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
                Exit Sub



            End If
            If dt.Columns.Count > 4 Then
                objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
                Exit Sub

            End If

            'Bind Data to GridView 

            GridView1.Caption = Path.GetFileName(FilePath)
            ds = objdl.get_excel_tran_data(dt)

            GridView1.DataSource = ds
            GridView1.DataBind()
            color_grid(GridView1)
            If GridView1.Rows.Count < 1 Then
                objdl.VBShowMess("Excel sheet is not having any data")
            End If

            Session("myTable") = dt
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



    Private Sub Import_To_Grid_ren(ByVal FilePath As String, ByVal Extension As String, ByVal isHDR As String)
        Try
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
            col4 = dt.Columns(4).ColumnName.ToString
            If Not (col0 = "StudentId" And col1 = "renewal_id" And col2 = "bank_tr_no" And col3 = "tran_status" And col4 = "tran_fail_res") Then
                objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
                Exit Sub



            End If
            If dt.Columns.Count > 5 Then
                objdl.VBShowMess("Excel sheet is not in proper format please rename and reorder your excel sheet or try formated excel sheet given in the link")
                Exit Sub

            End If

            'Bind Data to GridView 

            GridView1_ren.Caption = Path.GetFileName(FilePath)
            ds = objdl.get_excel_tran_data_ren(dt)

            GridView1_ren.DataSource = ds
            GridView1_ren.DataBind()
            color_grid_ren(GridView1_ren)
            If GridView1_ren.Rows.Count < 1 Then
                objdl.VBShowMess("Excel sheet is not having any data")
            End If

            Session("myTable_ren") = dt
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



    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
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
            objdl.update_excel_tran_detail(dt)
            objdl.VBShowMess("Excel sheet data saved.")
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
        Try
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

                        If str <> "&nbsp;" Then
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

                    ElseIf j = 2 Then
                        str = gv.Rows(i).Cells(j).Text

                        If Not (str = "S" Or str = "F") Then

                            gv.Rows(i).Cells(j).BackColor = Color.Yellow
                            flagc = flagc + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                    ElseIf j = 3 Then
                        str = gv.Rows(i).Cells(j).Text

                        If Integer.TryParse(str, tempInt) Then
                        Else
                            gv.Rows(i).Cells(j).BackColor = Color.Yellow
                            flagc = flagc + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                        'ElseIf j = 5 Then
                        '    str = gv.Rows(i).Cells(j).Text

                        '    If Integer.TryParse(str, tempInt) Then
                        '    Else
                        '        gv.Rows(i).Cells(j).BackColor = Color.Green
                        '        flagc = flagc + 1
                        '        ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        '    End If
                        '    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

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

    Protected Sub color_grid_ren(gv As GridView)
        Try
            Dim rowc, colc As Integer
            Dim str As String
            rowc = gv.Rows.Count
            Dim tempInt As Integer

            For i As Integer = 0 To rowc - 1
                For j As Integer = 0 To 6
                    If j = 0 Then
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

                    ElseIf j = 5 Then
                        str = gv.Rows(i).Cells(j).Text

                        If str <> "&nbsp;" Then
                            gv.Rows(i).ForeColor = Color.Red
                            ' gv.Rows(i).BackColor = Color.Black
                            flagy_ren = flagy_ren + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                    ElseIf j = 6 Then
                        str = gv.Rows(i).Cells(j).Text

                        If str <> "Y" Then
                            gv.Rows(i).ForeColor = Color.Green
                            ' gv.Rows(i).BackColor = Color.Black
                            flagd_ren = flagd_ren + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

                    ElseIf j = 3 Then
                        str = gv.Rows(i).Cells(j).Text

                        If Not (str = "S" Or str = "F") Then

                            gv.Rows(i).Cells(j).BackColor = Color.Yellow
                            flagc_ren = flagc_ren + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                    ElseIf j = 4 Then
                        str = gv.Rows(i).Cells(j).Text

                        If Integer.TryParse(str, tempInt) Then
                        Else
                            gv.Rows(i).Cells(j).BackColor = Color.Yellow
                            flagc_ren = flagc_ren + 1
                            ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        End If
                        gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd
                        'ElseIf j = 5 Then
                        '    str = gv.Rows(i).Cells(j).Text

                        '    If Integer.TryParse(str, tempInt) Then
                        '    Else
                        '        gv.Rows(i).Cells(j).BackColor = Color.Green
                        '        flagc = flagc + 1
                        '        ' gv.Rows(i).Cells(j).ForeColor = Color.Yellow
                        '    End If
                        '    gv.Rows(i).Cells(j).Text = gv.Rows(i).Cells(j).Text.TrimStart.TrimEnd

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


    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        If rbl_app.SelectedValue = 0 Then
            tbl_fresh.Visible = True
            tbl_renewal.Visible = False

        Else
            tbl_fresh.Visible = False
            tbl_renewal.Visible = True


        End If
    End Sub

    Protected Sub btnUpload_ren_Click(sender As Object, e As EventArgs) Handles btnUpload_ren.Click
        Try
            flagc_ren = 0
            flagy_ren = 0
            flagd_ren = 0
            lbl_green_ren.Visible = False
            lbl_red_ren.Visible = False
            lbl_yel_ren.Visible = False



            If FileUpload1_ren.HasFile Then
                Dim FileName As String = Path.GetFileName(FileUpload1_ren.PostedFile.FileName)
                Dim Extension As String = Path.GetExtension(FileUpload1_ren.PostedFile.FileName)
                'Dim FolderPath As String = ConfigurationManager.AppSettings("FolderPath")

                Dim FolderPath As String = "\Excel\"
                Dim FilePath As String = Server.MapPath(FolderPath + FileName)

                Dim dirPath As String = Server.MapPath(FolderPath)

                DeleteFilesFromFolder(dirPath)

                FileUpload1_ren.SaveAs(FilePath)
                Import_To_Grid_ren(FilePath, Extension, "Yes")
                btn_save_ren.Visible = True
                GridView1_ren.Visible = True
            Else
                GridView1_ren.Visible = False

                btn_save_ren.Visible = False

                objdl.VBShowMess("Please select excel sheet to upload")
            End If
            If flagy_ren > 0 Then
                objdl.VBShowMess("Please remove colored rows from excel.")
                lbl_red_ren.Visible = True


            End If
            If flagc_ren > 0 Then
                objdl.VBShowMess("Please remove colored rows from excel.")
                lbl_yel_ren.Visible = True


            End If
            If flagd_ren > 0 Then
                objdl.VBShowMess("Please remove colored rows from excel.")
                lbl_green_ren.Visible = True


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

    Protected Sub btn_save_ren_Click(sender As Object, e As EventArgs) Handles btn_save_ren.Click
        Try
            lbl_red_ren.Visible = False
            lbl_yel_ren.Visible = False
            lbl_green_ren.Visible = False
            dt_ren = Session("myTable_ren")

            Dim cc, cr As Int32
            If dt_ren.Rows.Count < 1 Then
                objdl.VBShowMess("Excel sheet is not having any data")
                Exit Sub
            End If

            Trim_DataTable(dt_ren)
            color_grid_ren(GridView1_ren)

            If Not (flagc_ren = 0 And flagy_ren = 0 And flagd_ren = 0) Then
                If flagy_ren > 0 Then
                    lbl_red_ren.Visible = True
                End If
                If flagc_ren > 0 Then
                    lbl_yel_ren.Visible = True
                End If

                If flagd_ren > 0 Then
                    lbl_green_ren.Visible = True
                End If


                objdl.VBShowMess("Please remove colored rows from excel.")
                Exit Sub
            End If







            GridView1_ren.Visible = False
            btn_save_ren.Visible = False
            objdl.update_excel_tran_detail_ren(dt_ren)
            objdl.VBShowMess("Excel sheet data saved.")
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
End Class