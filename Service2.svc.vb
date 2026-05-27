Imports System.Web.Script.Serialization


' NOTE: You can use the "Rename" command on the context menu to change the class name "Service2" in code, svc and config file together.
Public Class Service2
    Implements IService2
    Public Function GetData(name As String, age As Integer) As String Implements IService2.GetData
        Dim data As Object = New With { _
                         .Name = name, _
                         .Age = age, _
                         .TimeStamp = DateTime.Now.ToString() _
        }

        Return (New JavaScriptSerializer().Serialize(data))
    End Function
End Class
