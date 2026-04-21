'
Imports System.Data.SqlClient
Imports System.Data
Imports System.Globalization
Imports System.Runtime.Remoting.Channels
Imports Microsoft.SqlServer
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.SplashScreen
Imports System.Runtime.Remoting.Messaging
Imports Microsoft.VisualBasic.ApplicationServices

Public Class Menstration
    Private countdown As Integer
    Private timer As Timer
    Private currentProgress As Integer = 0
    Public BloodLogo = My.Resources.blood
    Private dtDates As DataTable
    Private gblDialogResult As String

    Private Sub ShowSplash()
        Me.Enabled = False
        timer = New Timer()
        timer.Interval = 50
        AddHandler timer.Tick, AddressOf Timer_Tick
        timer.Start()
        Dim splashSize As System.Drawing.Size = New System.Drawing.Size(714, 647)
        Dim location As System.Drawing.Point = New System.Drawing.Point((Me.Width) - splashSize.Width, (Me.Height) - splashSize.Height - 25)
        Dim img As New Bitmap(BloodLogo, Me.Width - 2, Me.Height - 100)
        Dim settings As New RadSplashScreenSettings() With {
            .StartPosition = SplashStartPosition.Manual,
            .Location = Me.PointToScreen(location),
            .Size = splashSize,
            .Image = img,
            .State = SplashScreenProgressIndicatorState.Determinate,
            .Text = "Loading... 0%",
            .FooterText = "Menstration Tracker. All Rights Reserved."
        }
        Telerik.WinControls.UI.RadSplashScreenManager.Show(settings)
    End Sub

    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If Me.currentProgress < 100 Then
            Me.currentProgress = Math.Min(100, Me.currentProgress + 10)
            RadSplashScreenManager.SetProgress(currentProgress)
            RadSplashScreenManager.SetContent(String.Format("Loading... {0}%", Me.currentProgress))

            If Me.currentProgress = 100 Then
                RadSplashScreenManager.SetContent("Complete")
                System.Threading.Thread.Sleep(1000)
            End If
        Else
            Me.currentProgress = 0
            Me.timer.[Stop]()
            RadSplashScreenManager.Close()
            Me.Enabled = True
        End If
    End Sub

    Private Sub Menstration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim dt As New DataTable
        Dim User(7) As String
        Dim i As Integer = 0
        ShowSplash()
        gblDialogResult = InputBox("Enter you Username.", "Login", "Rhonda\Elizabeth\Eva")
        dt = FillDataTableFromSQL("SELECT * FROM [Menstration_users].[dbo].[Menstration_user_tbl]")
        For Each row As DataRow In dt.Rows
            If row.Item("FName") = gblDialogResult Then
                User(i) = row.Item("FName")
            End If
        Next
        If Not IsNothing(User(0)) Then
            rdateDatePicker.Text = Now
            getDateGrid(gblDialogResult)
            rgvDates.Refresh()
        Else
            MessageBox.Show(vbTab + vbTab + "         User Not Found." + vbCrLf + vbTab + vbTab + "           Access Denied." + vbCrLf + "If you would like Access Please contact the System Admin. TIM")
            Me.Close()
        End If

    End Sub

    Public Function FillDataTableFromSQL(ByVal sqlcmd As String) As DataTable
        Dim connection As SqlConnection = New SqlConnection()
        connection.ConnectionString = "Data Source = TIMSNEWPC; Initial Catalog = Menstration_DateTracker; Integrated Security = True"
        connection.Open()
        Dim adapt1 As SqlDataAdapter = New SqlDataAdapter(sqlcmd, connection)
        Dim dt As New DataTable
        adapt1.Fill(dt)
        'rgvDates.DataSource = dt
        Return dt
    End Function

    Public Function getUsers(ByVal storedProc As String, ByVal connString As String)
        Dim dt As New DataTable
        Try
            Dim dadAdapter As SqlDataAdapter
            Dim conDVS As New SqlConnection(connString)

            dadAdapter = New SqlDataAdapter(storedProc, connString)
            dadAdapter.SelectCommand.CommandTimeout = 3600
            dadAdapter.SelectCommand.CommandType = CommandType.StoredProcedure

            dadAdapter.Fill(dt)
            dadAdapter.SelectCommand.Parameters.Clear()

        Catch ex As Exception
            'nothing
        End Try
        Return dt
    End Function

    Private Sub getDateGrid(ByVal User As String)
        If User = "" Then Me.Close()

        Try
            If rgvDates.Columns.Count > 0 Then rgvDates.Columns.Clear()
            Dim dt As New DataTable
            dtDates = FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl Where [User] = '" + User + "' ORDER BY ID DESC")
            If Not IsNothing(dtDates) AndAlso dtDates.Rows.Count > 0 Then
                dtDates.Columns("DateStarted").ColumnName = "Date Started"
                dtDates.Columns("EstimatedNextStartDate").ColumnName = "Estimated Next Start Date"
                dtDates.Columns("Early").ColumnName = "Early Start"
                dtDates.Columns("Late").ColumnName = "Late Start"
                dtDates.Columns("User").ColumnName = "Name"

                rgvDates.DataSource = dtDates
                rgvDates.Columns("id").IsVisible = False
                rgvDates.Columns("Date Started").ReadOnly = True
                rgvDates.Columns("Estimated Next Start Date").ReadOnly = True
                rgvDates.Columns("Early Start").ReadOnly = True
                rgvDates.Columns("Late Start").ReadOnly = True
                rgvDates.Columns("Name").IsVisible = False


                For Each col In rgvDates.Columns
                    col.TextAlignment = ContentAlignment.MiddleCenter
                Next
            Else Exit Sub
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString)
        End Try

        rgvDates.Refresh()
    End Sub

    Private Sub rdateDatePicker_Closed(sender As Object, args As RadPopupClosedEventArgs) Handles rdateDatePicker.Closed
        Dim nextStart As Date
        nextStart = DateAdd("D", 27, sender.text)
        rtxtNextStart.Text = nextStart.ToString("D")
    End Sub

    Private Function getData()
        Dim nextStart As Date
        Dim oneYear As Date
        Dim startDay As Date
        Dim nextDay As String

        nextStart = DateAdd("D", 27, rdateDatePicker.Value)
        oneYear = DateAdd("yyyy", -1, rdateDatePicker.Value)
        startDay = rdateDatePicker.Value.ToShortDateString()
        nextDay = nextStart.ToLongDateString()
        Dim xrow As Integer
        Dim early As String
        Dim late As String
        If rgvDates.Columns.Count = 0 Then
            early = 0
            late = 0
            FillDataTableFromSQL("INSERT INTO [Menstration_DateTracker].[dbo].[Menstration_Tracker_Main_tbl] VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + late + "', '" + gblDialogResult + "')")
            FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl Where [User] = '" + gblDialogResult + "' ORDER BY DateStarted DESC")
        Else
            xrow = rgvDates.CurrentRow.Index
            Dim first As Date = startDay
            Dim second As Date = rgvDates.Rows(xrow).Cells("Estimated Next Start Date").Value
            Dim check As Integer = DateDiff("d", first, second)
            If DateDiff("d", first, second) > 0 Then
                early = DateDiff("d", first, second)
                late = 0
            Else
                late = Math.Abs(DateDiff("d", first, second))
                early = 0
            End If
            FillDataTableFromSQL("INSERT INTO Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + late + "', '" + gblDialogResult + "')")
        End If
        rgvDates.Refresh()
    End Function

    Private Sub rbtnSave_Click(sender As Object, e As EventArgs) Handles rbtnSave.Click
        getData()
        getDateGrid(gblDialogResult)
    End Sub

    Private Sub rbtnLogout_Click(sender As Object, e As EventArgs) Handles rbtnLogout.Click
        Dim dt As New DataTable
        Dim User(7) As String
        Dim i As Integer = 0
        gblDialogResult = InputBox("Enter you Username.", "Login", "Rhonda\Elizabeth\Eva")
        dt = FillDataTableFromSQL("SELECT * FROM [Menstration_users].[dbo].[Menstration_user_tbl]")
        For Each row As DataRow In dt.Rows
            If row.Item("FName") = gblDialogResult Then
                User(i) = row.Item("FName")
            End If
        Next
        If Not IsNothing(User(0)) Then
            rdateDatePicker.Text = Now
            getDateGrid(gblDialogResult)
            rgvDates.Refresh()
        Else
            MessageBox.Show(vbTab + vbTab + "         User Not Found." + vbCrLf + vbTab + vbTab + "           Access Denied." + vbCrLf + "If you would like Access Please contact the System Admin. TIM")
            Me.Close()
        End If
    End Sub
End Class
