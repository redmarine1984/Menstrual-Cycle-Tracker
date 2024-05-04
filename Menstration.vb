Imports System.Data.SqlClient
Imports System.Data
Imports System.Globalization
Imports System.Runtime.Remoting.Channels
Imports Microsoft.SqlServer
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.SplashScreen
Imports System.Runtime.Remoting.Messaging

Public Class Menstration
    Private countdown As Integer
    Private timer As Timer
    Private currentProgress As Integer = 0
    Public BloodLogo = My.Resources.blood
    Private dtDates As DataTable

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
            Me.currentProgress = Math.Min(100, Me.currentProgress + 1)
            RadSplashScreenManager.SetProgress(currentProgress)
            RadSplashScreenManager.SetContent(String.Format("Loading... {0}%", Me.currentProgress))

            If Me.currentProgress = 100 Then
                RadSplashScreenManager.SetContent("Complete")
                System.Threading.Thread.Sleep(2000)
            End If
        Else
            Me.currentProgress = 0
            Me.timer.[Stop]()
            RadSplashScreenManager.Close()
            Me.Enabled = True
        End If
    End Sub

    Private Sub Menstration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowSplash()
        rdateDatePicker.Text = Now
        getDateGrid()
        rgvDates.Refresh()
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

    Private Sub getDateGrid()
        Try
            If rgvDates.Columns.Count > 0 Then rgvDates.Columns.Clear()
            Dim dt As New DataTable
            dtDates = FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl ORDER BY DateStarted DESC")
            If Not IsNothing(dtDates) AndAlso dtDates.Rows.Count > 0 Then
                dtDates.Columns.Add("id", GetType(Integer))
                dtDates.Columns("DateStarted").ColumnName = "Date Started"
                dtDates.Columns("EstimateNextStartDate").ColumnName = "Estimated Next Start Date"
                dtDates.Columns("Early").ColumnName = "Early Start"
                dtDates.Columns("Late").ColumnName = "Late Start"

                For x = 0 To dtDates.Rows.Count - 1
                    dtDates.Rows(x).Item("id") = x
                Next

                rgvDates.DataSource = dtDates
                rgvDates.Columns("id").IsVisible = False
                rgvDates.Columns("Date Started").ReadOnly = True
                rgvDates.Columns("Estimated Next Start Date").ReadOnly = True
                rgvDates.Columns("Early Start").ReadOnly = True
                rgvDates.Columns("Late Start").ReadOnly = True

                For Each col In rgvDates.Columns
                    col.TextAlignment = ContentAlignment.MiddleCenter
                Next

                'rgvDates.Columns("Date Started").Width = 20
                'rgvDates.Columns("Estimated Next Start Date").Width = 35
                'rgvDates.Columns("Early Start").Width = 15
                'rgvDates.Columns("Late Start").Width = 15

            Else Exit Sub
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString)
        End Try
    End Sub

    Private Sub rdateDatePicker_Closed(sender As Object, args As RadPopupClosedEventArgs) Handles rdateDatePicker.Closed
        Dim nextStart As Date
        nextStart = DateAdd("D", 27, sender.text)
        rtxtNextStart.Text = nextStart.ToString("D")

    End Sub

    Private Function getData()
        Dim dt As DataTable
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
            FillDataTableFromSQL("INSERT INTO [Menstration_DateTracker].[dbo].[Menstration_Tracker_Main_tbl] VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + nextDay + "',)")
            FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl ORDER BY DateStarted DESC")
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
            FillDataTableFromSQL("INSERT INTO Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + late + "')")
            dt = FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl ORDER BY DateStarted DESC")
        End If
        rgvDates.DataSource = dt
        rgvDates.Refresh()
        Return dt
    End Function

    Private Sub rbtnSave_Click(sender As Object, e As EventArgs) Handles rbtnSave.Click
        getData()
    End Sub
End Class
