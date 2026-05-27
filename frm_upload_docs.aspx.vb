Imports System.Data.SqlClient
Imports System.EventArgs
Imports System.Web.Security.FormsAuthentication

Public Class frm_upload_docs
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3 As New DataSet
    Dim dsCheck As New DataSet
    Dim ds_edit As New DataSet
    Dim irtn As Long
    Dim code As Int16
    Dim field_val As String
    Dim iriRetVal As New Integer
    Dim objent As New Registration
    Dim Percentile As Decimal
    Dim percentage As Decimal
    Dim gender As String
    Dim marty As String
    Dim sc_st As String
    Dim ph As String
    Dim tribal, SqlStr As String
    Dim stream, satd As String
    Dim reneli As DataSet
    Dim IPAddress As String
    ' Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2 As Integer
    Dim retdiff As Integer = 0
    ' Dim strid, message, SqlStr As String
    Dim ds As New DataSet

    '  Dim objent As New Registration
    Dim coun As Integer
    Dim msg As String


    Private Sub Frm_Modify_Record_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017






        'If Session("Designation") = Nothing Or Session("Designation") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        '    ElseIf Session("Designation").ToString.ToUpper <> "HELP DESK CONTROLLER" And Session("Designation").ToString.ToUpper <> "DIRECTOR" And Session("Designation").ToString.ToUpper <> "OFFICE SUPERINTENDENT" Then 'ElseIf Session("Designation").ToString.ToUpper <> "HELP DESK CONTROLLER" And Session("Designation").ToString.ToUpper <> "OPERATOR" And Session("Designation").ToString.ToUpper <> "OSD" And Session("Designation").ToString.ToUpper <> "OFFICE SUPERINTENDENT" And Session("Designation").ToString.ToUpper <> "DIRECTOR" Then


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
            '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If


    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            pnl_barcode.Visible = True



            officeid = Convert.ToInt64(Session("OfficeID"))
        End If
        IPAddress = Request.UserHostAddress.ToString()
    End Sub
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub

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
        If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
                Exit Sub
            End If
            strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Session("strid") = strid
            Session("stu") = strid
            Session("StudentId") = strid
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
                Session("stu") = strid
                Session("StudentId") = strid
                getstudata(strid)
                ' bind2()


            End If



        End If
    End Sub

    Public Sub getstudata(ByVal stid As String)
        Dim ds As DataSet
        ds = objdl.get_cancel_list(stid, Convert.ToInt32(ddl_ren.SelectedValue))
        If ds.Tables(0).Rows(0)("flag").ToString > 0 Then
        Else
            objdl.VBShowMess("Please select student from canceled student list")
            Exit Sub

        End If



        Dim retdiff As Integer = 0
        Session("StudentId") = stid
        '  retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

        If rbl_app.SelectedValue = "1" Then

            If ddl_ren.SelectedValue <> "0" Then
                retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
            Else
                objdl.VBShowMess("Please select student Renewal Number")
                ddl_ren.Focus()
                Exit Sub
            End If
        Else

            retdiff = 0
        End If

        Session("ren_id_retdiff") = retdiff


        If rbl_app.SelectedValue = "1" Then

            Response.Redirect("frm_scan_renewal.aspx")
        Else

            Response.Redirect("frm_scan_fresh.aspx")


        End If



    End Sub




    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged

        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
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

            '===================04 oct 2015===================

            bind_board(ddl_board)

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

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False

            txt_seatno.Text = ""
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True

            txt_stid.Text = ""
            txt_stid.Focus()
        End If
    End Sub


End Class