Public Class a_do_not_copy_on_server
    Inherits System.Web.UI.Page
    Private verify As AadharVerifySJEDTEST
    Dim objdl As New Registration_DB
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Session("Rolestr") = "230,231,234,235,236,237,238"
        'Session("UserID") = 654
        'Session("OfficeID") = 21441
        'Session("DesignationID") = 654
        'Session("UserName") = "test"
        'Session("Office_Guj") = "test"
        'Session("Office_Eng") = "test"
        'Session("Designation") = "test"
        'Session("OfficeDefinitionID") = "test"
        'Session("OfficeDefinition") = "test"
        'Session("DeptID") = "test"
        'Session("Schyr") = 2017

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 230
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 231
        'Dim dr2 As DataRow = myTable.NewRow()
        'dr2("RoleID") = 234
        'Dim dr3 As DataRow = myTable.NewRow()
        'dr3("RoleID") = 235
        'Dim dr4 As DataRow = myTable.NewRow()
        'dr4("RoleID") = 236
        'Dim dr5 As DataRow = myTable.NewRow()
        'dr5("RoleID") = 237
        'Dim dr6 As DataRow = myTable.NewRow()
        'dr6("RoleID") = 238
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows.Add(dr2)
        'myTable.Rows.Add(dr3)
        'myTable.Rows.Add(dr4)
        'myTable.Rows.Add(dr5)
        'myTable.Rows.Add(dr6)

        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds


    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        ' Response.Redirect("frm_bank_list.aspx")

        Dim aadhvalue As String

        verify = New AadharVerifySJEDTEST
        aadhvalue = verify.verifyAadhar("666512545729", "JOSHI KASHYAP DILIP", "M")

        objdl.VBShowMess(aadhvalue)

    End Sub
End Class