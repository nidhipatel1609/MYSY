
Public Class UpdateMaster

    Inherits System.Web.UI.Page
    Dim DB As New DBmanager
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'MasterDataSet = DB.ExecuteDataSet(CommandType.Text, "SELECT * FROM MDISTRICT")


    End Sub

 

    'Private MasterDS As DataSet



    'Public Property MasterDataSet() As DataSet
    '    Get
    '        Return MasterDS
    '    End Get
    '    Set(ByVal value As DataSet)
    '        MasterDS = value
    '        GridView1.DataSource = MasterDS
    '        GridView1.DataBind()


    '    End Set
    'End Property


End Class