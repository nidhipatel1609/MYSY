Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Imports System.IO
Imports System.Drawing

Public Class frm_stu_det
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1 As New DataSet
    Dim userid, cid, retdiff As New Integer
    Dim dss, ds2, ds4 As DataSet
    Dim officeid As Integer
    Dim strid, message As String
    Dim ds3 As DataTable


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        ' Session("DesignationID") = 2058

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
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            '  divinsert.Visible = False
            txt_stid.Text = ""
            txt_stid.Focus()
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())



        End If

    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================

    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_N_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Session("retdiff") = 0
        If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
                Exit Sub
            End If

            Dim dsstuid As DataSet
            dsstuid = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

            If dsstuid.Tables(0).Rows.Count <> 0 Then
                strid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
            Else
                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                Exit Sub
            End If

            ' strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Session("strid") = strid
            Session("stu") = strid
            getstudata(strid)
            'bind2()

        Else
            '---Added 18/Jun/2014  - Standard added---'

            '---Added 18/Jun/2014  - Standard added---'



            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                strid = txt_stid.Text
                Session("strid") = strid
                Session("stu") = strid
                getstudata(strid)
                ' bind2()


            End If



        End If






    End Sub

    Public Sub getstudata(ByVal strid As String)


        'stid = CType(sender, LinkButton).CommandArgument.ToString()
        'Unidetails.Visible = False
        'divStudentDetails.Visible = True
        'divinsert.Visible = True
        'If ddl_aap.SelectedValue = 1 Then
        '    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
        '    Session("retdiff") = retdiff
        'End If

        dss = objdl.Student_studentdata(strid)
        If dss.Tables(0).Rows.Count > 0 Then

            ds3 = dss.Tables(0)
            ds3 = Converts(ds3)

            GVDocument.DataSource = ds3
            GVDocument.DataBind()
            GVDocument.HeaderRow.Visible = False

            '=========================================================================================================

            'For Each row As GridViewRow In GVDocument.Rows
            '    row.Cells(0).CssClass = "header"
            'Next

            '=========================================================================================================



            divDocVerification.Visible = True
            div_btn.Visible = True
            'If GVDocument.Rows(0).Cells(13).Text = "Y" Then
            '    GVDocument.Rows(0).ForeColor = System.Drawing.Color.Red
            'End If


        Else

            objdl.VBShowMess("No student found.")
            divDocVerification.Visible = False
            div_btn.Visible = False

        End If

        'divStudentDetails.Visible = False

    End Sub


    Protected Function Converts(ByVal ds As DataTable) As DataTable
        Dim dt As DataTable = ds
        'Dim dt As DataTable = DirectCast(Session("dt"), DataTable)
        'If TryCast(sender, Button).CommandArgument = "1" Then
        'btnConvert1.Visible = False
        'btnConvert2.Visible = True
        Dim dt2 As New DataTable()
        For i As Integer = 0 To dt.Rows.Count
            dt2.Columns.Add()

        Next
        For i As Integer = 0 To dt.Columns.Count - 1
            dt2.Rows.Add()
            dt2.Rows(i)(0) = dt.Columns(i).ColumnName
        Next
        For i As Integer = 0 To dt.Columns.Count - 1
            For j As Integer = 0 To dt.Rows.Count - 1
                dt2.Rows(i)(j + 1) = dt.Rows(j)(i)
            Next
        Next
        Return dt2
        'BindGrid(dt2, True)
        'Else
        ''btnConvert1.Visible = True
        ''btnConvert2.Visible = False
        ''BindGrid(dt, False)
        'End If
    End Function









    Protected Sub bindgrd()
        ' cid = ddl_commi.SelectedValue
        userid = Convert.ToInt32(Session("userid").ToString)
        ds1 = objdl.get_student_by_ssouser(userid, cid, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
        GVDocument.DataSource = ds1.Tables(0)
        GVDocument.DataBind()



        If GVDocument.Rows.Count < 1 Then
            objdl.VBShowMess("All student applications are reconciled regarding this user.")
            divDocVerification.Visible = False
            div_btn.Visible = False
        Else
            divDocVerification.Visible = True
            div_btn.Visible = True
        End If
    End Sub

    'Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click

    '    objdl.change_rec_status(Session("stu"), ddl_aap.SelectedValue, Convert.ToInt32(Session("retdiff")))


    '    'bindsso()
    '    getstudata(Session("stu"))
    '    objdl.VBShowMess("Selected student related reconcile status successfully changed.")
    'End Sub




    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("frm_stu_det.aspx")
    End Sub








    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            '  divinsert.Visible = False
            txt_seatno.Text = ""
            txt_seatno.Focus()
            divDocVerification.Visible = False
            div_btn.Visible = False
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            '  divinsert.Visible = False
            txt_stid.Text = ""
            txt_stid.Focus()
            divDocVerification.Visible = False
            div_btn.Visible = False

        End If
    End Sub

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False
            bind_board(ddl_board)
            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================
        ElseIf rbl_std.SelectedValue = "H" Then
            td_s1.Visible = True
            td_s2.Visible = True
            rbl_stream.SelectedValue = 1
            bind_board(ddl_board)
            '===================04 oct 2015===================



            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
            rbl_stream.Items.Remove(item_to_remove2)
            '===================04 oct 2015===================

        ElseIf rbl_std.SelectedValue = "D" Then

            td_s1.Visible = False
            td_s2.Visible = False

            ' rbl_stream.SelectedValue = 1
            Dim item As New ListItem("(DtoD)", 3)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 3
            '===================04 oct 2015===================

            bind_dboard(ddl_board)

            Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
            rbl_stream.Items.Remove(item_to_remove)
            '=================== diploma  15-3-2016 ===========================
        End If
    End Sub


End Class