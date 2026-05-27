Imports System.Web.UI.WebControls
Public Class Frm_Del_notice
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        objdl.VBShowMess("આ લિંક માત્ર વર્ષ ૨૦૨૧, ૨૦૨૨, ૨૦૨૩ અને ૨૦૨૪માં પ્રવેશ મેળવેલ વિદ્યાર્થીઓ માટે માત્ર વર્ષ ૨૦૨૫-૨૬ની રીન્યુઅલ અરજી કરવા માટે છે. વિદ્યાર્થીઓને અગાઉના વર્ષની સહાય મળવાપાત્ર રહેશે નહી.")


        Session.RemoveAll()
        Session.Clear()
        Session.Abandon()





    End Sub




End Class