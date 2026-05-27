Public Class Frm_Recansile_tag
    Inherits System.Web.UI.Page
    Dim ds As DataSet
    Dim objdl As New Registration_DB
    Dim rval As Integer
    Private SearchString As String = ""
    Dim dtLeft, dtRight As New DataTable

    Private Sub Frm_Recansile_tag_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        ElseIf Session("Designation") <> "Help Desk Controller" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ds = objdl.Bind_Recansile_date()
            ddl_date.DataSource = ds.Tables(0)
            ddl_date.DataTextField = "Send_to_Bank"
            ddl_date.DataValueField = "Send_to_Bank"
            ddl_date.DataBind()
            ddl_date.Items.Insert(0, "Select Date")

        End If
    End Sub

    Protected Sub ddl_date_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_date.SelectedIndexChanged
        bind()
    End Sub
    Public Sub bind()
        If ddl_date.SelectedValue = "Select Date" Then
            objdl.VBShowMess("Select date..")
            Exit Sub
        End If
        ds = objdl.Bind_Recansile_data(ddl_date.SelectedValue)
        'dtLeft = ds.Tables(0)
        'dtRight = dtLeft.Clone()
        'ViewState.Add("dtLeft", dtLeft)
        'ViewState.Add("dtRight", dtRight)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
        GridView_cncl.DataSource = ds.Tables(1)
        GridView_cncl.DataBind()
        If GridView1.Rows.Count < 0 Then
            GridviewDiv.Visible = False
        End If
        If GridView_cncl.Rows.Count < 0 Then
            Div_cncl.Visible = False
        End If
        lblmsg.Text = "Selected Records: " & GridView1.Rows.Count()

    End Sub

    Protected Sub btn_show_Click(sender As Object, e As EventArgs) Handles btn_show.Click
        bind()
    End Sub

   
    'Public Function HighlightText(ByVal InputTxt As String) As String
    '    Dim Search_Str As String = txtSearch.Text
    '    ' Setup the regular expression and add the Or operator.
    '    Dim RegExp As Regex = New Regex(Search_Str.Replace(" ", "|").Trim, RegexOptions.IgnoreCase)
    '    ' Highlight keywords by calling the
    '    'delegate each time a keyword is found.
    '    Return RegExp.Replace(InputTxt, New MatchEvaluator(AddressOf ReplaceKeyWords))
    'End Function
    'Public Function ReplaceKeyWords(ByVal m As Match) As String
    '    Return ("<span class=highlight>" + m.Value + "</span>")
    'End Function
    'Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs)
    '    '  Set the value of the SearchString so it gets
    '    SearchString = txtSearch.Text
    'End Sub

    'Protected Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
    '    txtSearch.Text = ""
    '    bind()
    'End Sub

    Protected Sub chkSelect_CheckedChanged(sender As Object, e As EventArgs)
        For Each gvRow As GridViewRow In GridView1.Rows
            Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chkSelect"), CheckBox)
            If checkbox.Checked = False Then
                Dim index As String = CStr(GridView1.DataKeys(gvRow.RowIndex).Value)
                rval = objdl.Update_Fail_Recansile_tag(index, ddl_date.SelectedValue)
                If rval < 0 Then
                    Exit Sub
                End If
            End If
        Next
        bind()
       

        'Dim dtLeft = CType(ViewState("dtLeft"), DataTable)
        'Dim dtRight = CType(ViewState("dtRight"), DataTable)
        'Dim tmp = 0
        '***********************************


        'For Each oItemLeft As GridViewRow In GridView1.Rows
        '    If CType(oItemLeft.FindControl("chkSelect"), CheckBox).Checked = False Then
        '        dtRight.Rows.Add(GridView1.DataKeys(oItemLeft.DataItemIndex).Value, , oItemLeft.Cells(3).Text)
        '        dtLeft.Rows.RemoveAt(oItemLeft.DataItemIndex - tmp)
        '        tmp = tmp + 1
        '    End If
        'Next

        'GridView_cncl.DataSource = dtRight
        'GridView_cncl.DataBind()
        'GridView1.DataSource = dtLeft
        'GridView1.DataBind()
        'Dim dt As New DataTable()

        'dt.Columns.Add("ProductID", GetType(String))
        'dt.Columns.Add("ProductName", GetType(String))
        'dt.Columns.Add("CategoryID", GetType(String))
        ''dt.Columns.Add("UnitPrice", GetType(Decimal))

        'For Each gvRow As GridViewRow In GridView1.Rows
        '    Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chkSelect"), CheckBox)
        '    If checkbox.Checked = False Then
        '        Dim row As DataRow = dt.NewRow()
        '        row("ProductID") = gvRow.Cells(1).Text
        '        row("ProductName") = gvRow.Cells(2).Text
        '        row("CategoryID") = gvRow.Cells(3).Text
        '        'row("UnitPrice") = gvRow.Cells(4).Text
        '        dt.Rows.Add(row)
        '    End If
        'Next

        'GridView_cncl.DataSource = dt
        'GridView_cncl.DataBind()

        ' GetData()
        ' SetData()
        ' BindSecondaryGrid()
    End Sub
    Private Sub GetData()
        Dim dt As DataTable
        If ViewState("SelectedRecords") IsNot Nothing Then
            dt = DirectCast(ViewState("SelectedRecords"), DataTable)
        Else
            dt = CreateDataTable()
        End If
        'Dim chkAll As CheckBox = DirectCast(gvAll.HeaderRow _
        '                         .Cells(0).FindControl("chkAll"), CheckBox)
        For i As Integer = 0 To GridView1.Rows.Count - 1
            'If chkAll.Checked Then
            '    dt = AddRow(gvAll.Rows(i), dt)
            'Else
            Dim chk As CheckBox = DirectCast(GridView1.Rows(i) _
                                 .Cells(0).FindControl("chkSelect"), CheckBox)
            If chk.Checked = False Then
                dt = AddRow(GridView1.Rows(i), dt)
            Else
                dt = RemoveRow(GridView1.Rows(i), dt)
            End If
            'End If
        Next
        ViewState("SelectedRecords") = dt
    End Sub
    Private Function CreateDataTable() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("studentid")
        dt.Columns.Add("bankname")
        dt.Columns.Add("accno")
        dt.AcceptChanges()
        Return dt
    End Function
    Private Function AddRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("StudentId = '" _
                                        & gvRow.Cells(2).Text & "'")
        If dr.Length <= 0 Then
            dt.Rows.Add()
            dt.Rows(dt.Rows.Count - 1)("studentid") = gvRow.Cells(2).Text
            dt.Rows(dt.Rows.Count - 1)("bankname") = gvRow.Cells(3).Text
            dt.Rows(dt.Rows.Count - 1)("accno") = gvRow.Cells(5).Text
            dt.AcceptChanges()
        End If
        Return dt
    End Function
    Private Function RemoveRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("StudentId = '" _
                                        & gvRow.Cells(2).Text & "'")
        If dr.Length > 0 Then
            dt.Rows.Remove(dr(0))
            dt.AcceptChanges()
        End If
        Return dt
    End Function
    Private Sub BindSecondaryGrid()
        Dim dt As DataTable = DirectCast(ViewState("SelectedRecords"), DataTable)
        GridView_cncl.DataSource = dt
        GridView_cncl.DataBind()
    End Sub

    'Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

    'End Sub


    Protected Sub OnDataBound(sender As Object, e As EventArgs)
        If GridView1.Rows.Count > 0 Then
            Dim row As New GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal)
            For i As Integer = 0 To GridView1.Columns.Count - 1
                Dim cell As New TableHeaderCell()
                Dim txtSearch As New TextBox()
                txtSearch.Attributes("placeholder") = GridView1.Columns(i).HeaderText
                txtSearch.CssClass = "search_textbox"
                cell.Controls.Add(txtSearch)
                row.Controls.Add(cell)
            Next
            GridView1.HeaderRow.Parent.Controls.AddAt(1, row)
        End If
    End Sub

    Protected Sub chk_uncked_CheckedChanged(sender As Object, e As EventArgs)
        For Each gvRow As GridViewRow In GridView_cncl.Rows
            Dim checkbox As CheckBox = DirectCast(gvRow.Cells(0).FindControl("chk_uncked"), CheckBox)
            If checkbox.Checked = True Then
                Dim index As String = CStr(GridView_cncl.DataKeys(gvRow.RowIndex).Value)
                gvRow.Cells(0).Visible = False
                rval = objdl.Update_Fail_Recansile_tag_Yes(index, ddl_date.SelectedValue)
                If rval < 0 Then
                    Exit Sub
                End If
            End If
        Next
        bind()
    End Sub

    Protected Sub btn_final_Click(sender As Object, e As EventArgs) Handles btn_final.Click
        For i As Integer = 0 To GridView1.Rows.Count - 1
            Dim row As GridViewRow = GridView1.Rows(i)
            Dim index As String = CStr(GridView1.DataKeys(row.RowIndex).Value)
            row.Cells(0).Visible = False
            rval = objdl.Update_Scholarship_Recansile_tag_Pass(index, ddl_date.SelectedValue)
            If rval < 0 Then
                objdl.VBShowMess("Error!!")
                Exit Sub
            End If
        Next
        bind()
        objdl.VBShowMess("Scholarship Approval!!")
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

    End Sub
End Class