Imports Microsoft.Reporting.WebForms



Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy

Public Class uni_lock
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Registration
    Dim retVal As Long
    Dim retdiff As Integer
    Dim ds As New DataSet
    Dim ds2 As New DataSet
    Dim ds3 As New DataSet
    Dim Msg As String
    Dim remdoc, reyrno As String
    Dim SqlStr As String
    Dim studentid As String
    Dim flag As Int16 = 0
    Dim flag2 As Int16

    Dim loss As String = "N"
    Shared incy As Integer
    Shared inc1 As Integer
    Shared inc2 As Integer
    'Dim unicode As Integer
    Dim officeid As Integer

    Dim rdr As SqlDataReader
    'Dim ds As New DataSet
    Dim da As New SqlDataAdapter
    '  Dim con As New SqlConnection("Server=10.159.65.21\SQL2009R2;uid=sa;password=sa123;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    'Dim flag As Int16 = 0
    Dim ds1 As New DataSet



    'Dim objdl As New Registration_DB
    Dim strid As String
    'Dim message As String
    Dim objent As New Registration

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'If Session("OfficeID") = Nothing Or Session("OfficeID") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If
        'Session("DesignationID") = 1873
        'Session("Designation") = "OSD"
        'Session("OfficeID") = 69560
        'If Session("DesignationID") <> 1873 Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If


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





            stu_bind()
 

        End If

    End Sub





    Public Sub stu_bind()
        officeid = Convert.ToInt64(Session("OfficeID"))


        ds2 = objdl.Get_UniCode_by_SSOId(officeid)
        If ds2.Tables(0).Rows.Count > 0 Then

            officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("University_Code"))
            Dim dss As DataSet

            dss = objdl.Bind_GVstu_institute_course_fresh(officeid)
            GVDocument.DataSource = dss.Tables(0)
            GVDocument.DataBind()
            If GVDocument.Rows.Count > 0 Then
                tr_bnt.Visible = True
                tr_lbl.Visible = False


            Else
                tr_bnt.Visible = False
                tr_lbl.Visible = True

            End If
        Else

            Msg = "Please contact MYSY Cordinator to map your university"
            objdl.VBShowMess(Msg)


        End If





     


    End Sub
    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim NoOfRows As Integer = GVDocument.Rows.Count
        Dim chk_rec As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chk_rec.Checked = True Then


            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = True
            
            Next
        Else
            For i = 0 To NoOfRows - 1
                Dim chk_rec2 As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)
                chk_rec2.Checked = False
           

            Next

        End If



    End Sub







    Protected Sub CheckBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim checkbox As CheckBox = sender
        Dim row As GridViewRow = checkbox.NamingContainer
        Dim index As Integer = row.RowIndex
        Dim chk_tran As CheckBox = CType(GVDocument.Rows(index).FindControl("CheckBox1"), CheckBox)

        If chk_tran.Checked = True Then

          
        Else
          
            Dim sel_all As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)
            sel_all.Checked = False


        End If

    End Sub
   


    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        officeid = Convert.ToInt64(Session("OfficeID"))
        ds2 = objdl.Get_UniCode_by_SSOId(officeid)

        Dim flag As Int32 = 0
     

        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})


        Dim NoOfRows As Integer = GVDocument.Rows.Count
        For i = 0 To NoOfRows - 1
            Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

            If chk_rec.Checked = True Then
                flag = flag + 1
                Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                dt.Rows.Add(studentid)
            End If

        Next
      




        If ds2.Tables(0).Rows.Count > 0 Then
            If flag = 0 Then
                Msg = "Please select any student."
                objdl.VBShowMess(Msg)
                Exit Sub
            End If
            officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("University_Code"))
            retVal = objdl.update_fresh_uni_lock(officeid, dt)
            If retVal <> 0 Then
                Msg = "Your Admission application has  been successfully Locked."
                objdl.VBShowMess(Msg)
                ' Response.Redirect("Frm_home_renew.aspx")
                'fetch_admissiondata(Session("StudentId"))



            Else
                Msg = "Your Admission application is not Saved please try again."
                objdl.VBShowMess(Msg)
            End If
            Response.Redirect("uni_lock.aspx")
        Else

            Msg = "Please contact MYSY Cordinator to map your university"
            objdl.VBShowMess(Msg)


        End If





    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_Admin.aspx")
    End Sub

    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub







    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_save.Click

    End Sub



   



   




End Class