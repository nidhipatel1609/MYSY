

Public Class Bulk_pending

    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds8 As DataSet
    Dim officeid, rval As Integer
    Dim strid, SqlStr, tcase As String
    Dim IPAddress As String
    Dim msg, message As String
    Dim cms_sec As New CMS_Security
    Dim objupds As New UploadDocumentDB
    Dim objupdl As New UploadDocument
    Private verify As AadharVerifySJED
    Dim flag As Int16 = 1
    Dim extensionsave As String = ""
    Dim ctdt As Integer
    Dim retval As New Integer
    Dim schyr As Integer


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then


           
            getct_dt()
            bind_year(ddl_schyear)
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)

            bind()
        End If
    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)

        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        'SqlStr = "Y_Get_N_Controlyear"

        SqlStr = "Y_Get_Controlyear"
        ' -- Added - 05/AUG/2015 - Year Fetched from Control_Para Table---'
        objdl.GetYear(SqlStr, "year1", "id", ddl)
        'ddl.SelectedValue = Year(Now()) - 1

        '-- Added 21/JUL/2015
        '  ddl_yr.SelectedValue = Year(Now()) - 1
        '-- Added 21/JUL/2015
    End Sub
    Protected Sub btn_pending_Click(sender As Object, e As EventArgs) Handles btn_pending.Click
        Dim NoOfRows1 As Integer = GVDocument.Rows.Count

        Dim stucount As Integer = 0
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(0) {New DataColumn("StudentId", GetType(String))})


        Dim flag As Integer = 0
        Dim NoOfRows As Integer = GVDocument.Rows.Count
        For i = 0 To NoOfRows - 1
            Dim chk_rec As CheckBox = CType(GVDocument.Rows(i).FindControl("CheckBox1"), CheckBox)

            If chk_rec.Checked = True Then
                stucount += 1
                flag = flag + 1

                Dim studentid As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                Dim remarks As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)


                Dim chkHeader As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)
                If (chkHeader.Checked = True) Then

                    retval = objdl.Bulk_pending(studentid, txt_remarksforall.Text, ddl_schyear.SelectedValue, rbl_app.SelectedValue, ddl_ren.SelectedValue, Session("OfficeID"), Session("DesignationID"), Session("UserID"))
                    retval = 0


                    dt.Rows.Add(studentid)

                Else
                    retval = objdl.Bulk_pending(studentid, remarks.Text, ddl_schyear.SelectedValue, rbl_app.SelectedValue, ddl_ren.SelectedValue, Session("OfficeID"), Session("DesignationID"), Session("UserID"))
                    retval = 0
                    dt.Rows.Add(studentid)
                End If
            End If
            'If stucount >= 5 Then
            '    Exit For
            'End If
        Next

        'Dim totalcount As Integer = stucount
        'If flag = 0 Then

        '    objdl.VBShowMess("Please select student to send for Batch Creation.")
        'ElseIf stucount > 50 Then
        '    ' Display a message if more than 5 students are selected
        '    objdl.VBShowMess("You can only select up to 50 students.")
        'Else





        'retval = objdl.Bulk_pending(dt, "test", ddl_schyear.SelectedValue)

        If retval = -1 Then
            objdl.VBShowMess("Not updated")
            Exit Sub
        Else
            objdl.VBShowMess("Pending Sucessfully")
        End If

        ' bindsso()

        'bindgrd2()
        'bindbatchhistory()

    End Sub
    Public Sub getct_dt()



        officeid = Convert.ToInt64(Session("OfficeID"))




        ds2 = objdl.Get_commCode_by_SSOId(officeid)

        If ds2.Tables(0).Rows.Count > 0 Then

            ctdt = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            If (ctdt = 2 Or ctdt = 6) Then

                ' bind()
            Else
                msg = "This Module is not enable for your commitionarte."
                objdl.VBShowMess(msg)
            End If






        Else

            msg = "Please contact MYSY Cordinator to map your university"
            objdl.VBShowMess(msg)


        End If



    End Sub


    Public Sub bind()

        GVDocument.DataSource = Nothing
        GVDocument.DataBind()

        ds2 = objdl.Select_bulk_pending(ctdt, Session("retdiff"), ddl_schyear.SelectedValue, rbl_app.SelectedValue)

        If ds2.Tables(0).Rows.Count > 0 Then



            'officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'dss = objdl.get_unidata(officeid, -1, -1, -1, -1, Convert.ToInt32(Session("Schyr")))
            'If dss.Tables(0).Rows.Count > 0 Then


            GVDocument.DataSource = ds2.Tables(0)
            GVDocument.DataBind()
        End If


    End Sub

    Protected Sub GVDocument_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocument.SelectedIndexChanged

    End Sub
    Protected Sub chkHeader_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim chkHeader As CheckBox = CType(GVDocument.HeaderRow.FindControl("chkHeader"), CheckBox)

        If chkHeader.Checked Then
            ' If the header checkbox is checked, select all checkboxes in the GridView
            For Each row As GridViewRow In GVDocument.Rows
                Dim chkItem As CheckBox = CType(row.FindControl("CheckBox1"), CheckBox)
                If chkItem IsNot Nothing Then
                    chkItem.Checked = True
                End If
            Next
        Else
            ' If the header checkbox is unchecked, deselect all checkboxes in the GridView
            For Each row As GridViewRow In GVDocument.Rows
                Dim chkItem As CheckBox = CType(row.FindControl("CheckBox1"), CheckBox)
                If chkItem IsNot Nothing Then
                    chkItem.Checked = False
                End If
            Next
        End If

    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged


        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
        getct_dt()
        bind()
    End Sub

    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("retdiff") = ddl_ren.SelectedValue
        getct_dt()
        bind()
    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged
        getct_dt()
        bind()
    End Sub

End Class