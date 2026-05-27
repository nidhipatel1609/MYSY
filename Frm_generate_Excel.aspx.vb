Imports System.IO
Imports System.Text.RegularExpressions
Public Class Frm_generate_Excel
    Inherits System.Web.UI.Page
    Dim ds As DataSet
    Dim objdl As New Registration_DB
    Dim rval As Integer
    Private SearchString As String = ""

    Private Sub Frm_generate_Excel_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
            'ElseIf Session("Designation") <> "Help Desk Controller" Then
            '    Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            rval = objdl.Update_SentTOBank_N("A")
            If rval < 0 Then
                objdl.VBShowMess("Error!!")
                Exit Sub
            End If
            BindGridData()
            count()
        End If
    End Sub


    Public Sub count()
        Dim str_count, str_count_uncked As Integer
        str_count = 0
        str_count_uncked = 0
        'For Each gvrow As GridViewRow In gvdetails.Rows
        '    Dim chk As CheckBox = DirectCast(gvrow.FindControl("chkSelect"), CheckBox)
        '    If chk IsNot Nothing And chk.Checked Then

        '        str_count += 1
        '    End If
        'Next
        str_count = gvdetails.Rows.Count()
        lbl_unselect.Text = "Unselected Records: " & GridView1.Rows.Count()
        lblmsg.Text = "Selected Records: " & str_count
        Hdn_grd1.Value = gvdetails.Rows.Count()
        Hdn_grd2.Value = GridView1.Rows.Count()
    End Sub

    Public Sub BindGridData()
        'ds = objdl.Generate_Excel()
        'gvdetails.DataSource = ds
        'gvdetails.DataBind()

        txtSearch.Text = ""
        ds = objdl.Generate_Excel()
        GridView1.DataSource = ds.Tables(1)
        GridView1.DataBind()
        If ds.Tables(1).Rows.Count > 0 Then
            Div_cncl.Visible = True
            
        Else
            ' Div_cncl.Visible = False
        End If
        gvdetails.DataBind()
        If gvdetails.Rows.Count > 0 Then
            btnExcel.Visible = True
            GridviewDiv.Visible = True
        Else
            ' btnExcel.Visible = False
            ' GridviewDiv.Visible = False

        End If

        count()
    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        'Verifies that the control is rendered
    End Sub

    Private Sub ExportFunction(ByVal header As String, ByVal contentType As String)

        If gvdetails.Rows.Count > 0 Then
            ' SaveCheckedValues()
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", header)
            Response.Charset = ""
            Response.ContentType = contentType
            Dim sw As New StringWriter()
            Dim hw As New HtmlTextWriter(sw)
            gvdetails.AllowPaging = False
            BindGridData()
            gvdetails.HeaderRow.Style.Add("background-color", "#FFFFFF")
            gvdetails.HeaderRow.Cells(0).Visible = False
            For i As Integer = 0 To gvdetails.HeaderRow.Cells.Count - 1
                gvdetails.HeaderRow.Cells(i).Style.Add("background-color", "#df5015")
                gvdetails.HeaderRow.Cells(i).Style.Add("color", "#FFFFFF")
            Next
            'If Session("CHECKED_ITEMS") IsNot Nothing Then
            '    Dim CheckBoxArray As ArrayList = DirectCast(Session("CHECKED_ITEMS"), ArrayList)
            '    Dim rowIdx As Integer = 0
            '    For i As Integer = 0 To gvdetails.Rows.Count - 1
            '        Dim row As GridViewRow = gvdetails.Rows(i)
            '        row.Visible = False
            '        Dim index As String = CStr(gvdetails.DataKeys(row.RowIndex).Value)
            '        If CheckBoxArray.Contains(index) Then
            '            row.Visible = True
            '            row.Cells(0).Visible = False
            '            rval = objdl.Update_SentTOBank(index)

            '        End If
            '    Next
            'End If

            For i As Integer = 0 To gvdetails.Rows.Count - 1
                Dim row As GridViewRow = gvdetails.Rows(i)
                Dim index As String = CStr(gvdetails.DataKeys(row.RowIndex).Value)
                row.Cells(0).Visible = False
                rval = objdl.Update_SentTOBank(index)
                If rval < 0 Then
                    objdl.VBShowMess("Error!!")
                    Exit Sub
                End If
            Next
            If GridView1.Rows.Count > 0 Then
                For i As Integer = 0 To GridView1.Rows.Count - 1
                    Dim gvRow As GridViewRow = GridView1.Rows(i)
                    Dim str As String = gvRow.Cells(0).Text
                    rval = objdl.Update_SentTOBank_N(str)
                    If rval < 0 Then
                        objdl.VBShowMess("Error!!")
                        Exit Sub
                    End If
                Next

            End If

            gvdetails.RenderControl(hw)

            Response.Output.Write(sw.ToString())
            'Response.Output.Flush()
            'Response.Output.Close()
            'Response.Flush()
            'Response.Close()
            Response.End()
            'BindGridData()
            'Response.Redirect("Frm_generate_Excel.aspx")
        End If


    End Sub

    'Private Sub SaveCheckedValues()
    '    Dim userdetails As New ArrayList()
    '    Dim index As String
    '    For Each gvrow As GridViewRow In gvdetails.Rows
    '        index = CStr(gvdetails.DataKeys(gvrow.RowIndex).Value)
    '        Dim result As Boolean = DirectCast(gvrow.FindControl("chkSelect"), CheckBox).Checked
    '        ' Check in the Session
    '        If Session("CHECKED_ITEMS") IsNot Nothing Then
    '            userdetails = DirectCast(Session("CHECKED_ITEMS"), ArrayList)
    '        End If
    '        If result Then
    '            If Not userdetails.Contains(index) Then
    '                userdetails.Add(index)
    '            End If
    '        Else
    '            userdetails.Remove(index)
    '        End If
    '    Next
    '    If userdetails IsNot Nothing AndAlso userdetails.Count > 0 Then
    '        Session("CHECKED_ITEMS") = userdetails
    '    End If
    'End Sub


    Protected Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        If hdn_txt.Value = "Generate Excel Sheet" Then
            ExportFunction("attachment;filename=SlotExport.xls", "application/vnd.ms-excel")
        End If

    End Sub


    Public Function HighlightText(ByVal InputTxt As String) As String
        Dim Search_Str As String = txtSearch.Text
        ' Setup the regular expression and add the Or operator.
        Dim RegExp As Regex = New Regex(Search_Str.Replace(" ", "|").Trim, RegexOptions.IgnoreCase)
        ' Highlight keywords by calling the
        'delegate each time a keyword is found.
        Return RegExp.Replace(InputTxt, New MatchEvaluator(AddressOf ReplaceKeyWords))
    End Function
    Public Function ReplaceKeyWords(ByVal m As Match) As String
        Return ("<span class=highlight>" + m.Value + "</span>")
    End Function
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs)
        '  Set the value of the SearchString so it gets
        SearchString = txtSearch.Text
    End Sub

    Protected Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        txtSearch.Text = ""
        BindGridData()
    End Sub

    Protected Sub chkSelect_CheckedChanged(sender As Object, e As EventArgs)

        'Dim dt As New DataTable()

        'dt.Columns.Add("StudentId", GetType(String))
        'dt.Columns.Add("Student", GetType(String))
        'dt.Columns.Add("Bank_AC", GetType(String))


        'For Each gvRow As GridViewRow In gvdetails.Rows
        '    Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chkSelect"), CheckBox)
        '    If checkbox.Checked = False Then
        '        Dim row As DataRow = dt.NewRow()
        '        row("StudentId") = gvRow.Cells(2).Text
        '        row("Student") = gvRow.Cells(3).Text
        '        row("Bank_AC") = gvRow.Cells(4).Text
        '        dt.Rows.Add(row)
        '        rval = objdl.Update_SentTOBank_F(gvRow.Cells(2).Text)
        '        If rval < 0 Then
        '            Exit Sub
        '        End If
        '    End If
        'Next


        For Each gvRow As GridViewRow In gvdetails.Rows
            Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chkSelect"), CheckBox)
            If checkbox.Checked = False Then
                Dim index As String = CStr(gvdetails.DataKeys(gvRow.RowIndex).Value)
                gvRow.Cells(0).Visible = False
                rval = objdl.Update_SentTOBank_F(index)
                If rval < 0 Then
                    Exit Sub
                End If
            End If
        Next
        BindGridData()
        count()
    End Sub

    Protected Sub chk_uncked_CheckedChanged(sender As Object, e As EventArgs)
        For Each gvRow As GridViewRow In GridView1.Rows
            Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chk_uncked"), CheckBox)
            If checkbox.Checked = True Then
                Dim index As String = CStr(GridView1.DataKeys(gvRow.RowIndex).Value)
                gvRow.Cells(0).Visible = False
                rval = objdl.Update_SentTOBank_N(index)
                If rval < 0 Then
                    Exit Sub
                End If
            End If
        Next
        BindGridData()
        count()
    End Sub
End Class

