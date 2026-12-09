Imports System.Windows.Forms

Module Program

    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Using login As New FrmLogin()
            If login.ShowDialog() <> DialogResult.OK Then Return
        End Using

        Application.Run(New FrmDashboard())
    End Sub

End Module
