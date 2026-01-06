Imports System.Drawing.Imaging
Imports DPUruNet
Imports DPUruNet.Constants
Imports System.Runtime.InteropServices

Module FPReaderModule
    Public readercol As ReaderCollection = ReaderCollection.GetReaders
    Public selectedreader As DPUruNet.Reader
    Public currentreader As DPUruNet.Reader

    Public Sub CancelCaptureAndCloseReader(ByVal OnCaptured As DPUruNet.Reader.CaptureCallback)
        If currentreader IsNot Nothing Then
            currentreader.CancelCapture()
            currentreader.Dispose()
            currentreader = Nothing
        End If
    End Sub

    Public Sub GetReaders(cb As ComboBox)
        cb.Items.Clear()
        For Each readers As DPUruNet.Reader In readercol ' Fully qualified to avoid ambiguity
            cb.Items.Add(readers.Description.Name)
        Next
    End Sub

    Public Sub AssignSelectedToCurrentReader()
        If currentreader Is Nothing Then
            currentreader = selectedreader
        End If
    End Sub

    Public Sub SelectReader(cb As ComboBox)
        If selectedreader IsNot Nothing Then
            selectedreader.Dispose()
        End If

        selectedreader = readercol(cb.SelectedIndex)
        currentreader = selectedreader
    End Sub

    Public Function OpenReader() As Boolean
        If currentreader Is Nothing Then
            MessageBox.Show("No reader selected", "Inform", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If

        Dim result As ResultCode = currentreader.Open(CapturePriority.DP_PRIORITY_COOPERATIVE)

        If result = ResultCode.DP_SUCCESS Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function CaptureFingerFP() As Boolean
        ' Check if currentreader and selectedreader are initialized
        If currentreader Is Nothing Then
            MsgBox("No reader selected")
            Return False
        End If

        If selectedreader Is Nothing OrElse selectedreader.Capabilities Is Nothing OrElse selectedreader.Capabilities.Resolutions Is Nothing OrElse selectedreader.Capabilities.Resolutions.Count = 0 Then
            MsgBox("Reader capabilities are not available or resolutions are empty.")
            Return False
        End If

        ' Attempt to capture the fingerprint
        Try
            Dim captureresult = currentreader.CaptureAsync(Formats.Fid.ANSI, CaptureProcessing.DP_IMG_PROC_DEFAULT, selectedreader.Capabilities.Resolutions(0))

            If captureresult = ResultCode.DP_SUCCESS Then
                Return True
            Else
                MsgBox("Fingerprint capture failed.")
                Return False
            End If
        Catch ex As Exception
            MsgBox("Error during capture: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function CheckCaptureResult(ByVal captureResult As CaptureResult) As Boolean
        If captureResult.Data Is Nothing Or captureResult.ResultCode <> Constants.ResultCode.DP_SUCCESS Then
            If captureResult.ResultCode <> Constants.ResultCode.DP_SUCCESS Then
                Throw New Exception("No Reader: " & captureResult.ResultCode.ToString())
            End If

            If captureResult.Quality <> Constants.CaptureQuality.DP_QUALITY_CANCELED Then
                Throw New Exception("Quality - " & captureResult.Quality.ToString())
            End If
            Return False
        End If
        Return True
    End Function

    Public Function StartCaptureAsync(ByVal OnCaptured As DPUruNet.Reader.CaptureCallback) As Boolean
        ' Check if a reader has been selected
        If currentreader Is Nothing Then
            MessageBox.Show("Please select a fingerprint reader.")
            Return False
        End If

        AddHandler currentreader.On_Captured, OnCaptured

        If Not CaptureFingerFP() Then
            Return False
        End If

        Return True
    End Function

    Public Function CreateBitmap(ByVal bytes As Byte(), ByVal width As Integer, ByVal height As Integer) As Bitmap
        ' Validate input parameters
        If bytes Is Nothing OrElse bytes.Length = 0 Then
            Throw New ArgumentException("The byte array is null or empty.")
        End If

        If width <= 0 OrElse height <= 0 Then
            Throw New ArgumentException("Invalid image dimensions.")
        End If

        Dim expectedByteCount As Integer = width * height
        If bytes.Length < expectedByteCount Then
            Throw New ArgumentException("Byte array size does not match the expected size for the given width and height.")
        End If

        ' Expand grayscale to RGB (3 bytes per pixel)
        Dim rgbBytes As Byte() = New Byte(expectedByteCount * 3 - 1) {}
        For i As Integer = 0 To expectedByteCount - 1
            rgbBytes(i * 3) = bytes(i)        ' R
            rgbBytes(i * 3 + 1) = bytes(i)    ' G
            rgbBytes(i * 3 + 2) = bytes(i)    ' B
        Next

        ' Create a new Bitmap
        Dim bmp As New Bitmap(width, height, PixelFormat.Format24bppRgb)
        Dim data As BitmapData = Nothing

        Try
            data = bmp.LockBits(New Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, bmp.PixelFormat)

            For y As Integer = 0 To bmp.Height - 1
                Dim scanLinePtr As IntPtr = data.Scan0 + y * data.Stride
                Dim srcIndex As Integer = y * bmp.Width * 3
                Marshal.Copy(rgbBytes, srcIndex, scanLinePtr, bmp.Width * 3)
            Next
        Catch ex As Exception
            MsgBox("Failed to create fingerprint image: " & ex.Message, MsgBoxStyle.Critical)
            Return Nothing
        Finally
            If data IsNot Nothing Then
                bmp.UnlockBits(data)
            End If
        End Try

        Return bmp
    End Function


End Module
