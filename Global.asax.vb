
Imports System.Web.SessionState
Imports System.IO
Imports System.Net
Public Class Global_asax
    Inherits System.Web.HttpApplication

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application is started
        '  Application("logsitecounte") = 0


    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session is started
        'Dim tr As TextReader = New StreamReader(System.Configuration.ConfigurationManager.AppSettings.Get("CMScholarships_Doc").ToString())
        'Dim s As String = tr.ReadLine()
        'tr.Close()
        'Application("logsitecounte") = (Long.Parse(s) + 1)
        'Dim tw As TextWriter = New StreamWriter(System.Configuration.ConfigurationManager.AppSettings.Get("CMScholarships_Doc").ToString())
        'tw.WriteLine(Application("logsitecounte"))
        'tw.Close()



    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires at the beginning of each request
    End Sub

    Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires upon attempting to authenticate the use
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when an error occurs
        'Dim ex As Exception = Server.GetLastError()
        'If ex IsNot Nothing Then
        '    ' Log exception details to an internal log (do NOT write it to the Response)
        '    ' Example: write to Event Log, file, DB, or use a logging framework (Serilog, NLog)
        '    Try
        '        ' Replace with your logging facility
        '        System.Diagnostics.EventLog.WriteEntry("MyApp", ex.ToString(), System.Diagnostics.EventLogEntryType.Error)
        '    Catch
        '        ' swallow logging failures (or handle them separately)
        '    End Try

        '    ' Clear the error so customErrors / httpErrors take effect
        '    Server.ClearError()

        '    ' Redirect or execute friendly error page (do not append query strings with sensitive info)
        '    Response.Redirect("~/GenericErrorsPage.aspx", False)
        'End If
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session ends
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application ends
    End Sub


End Class