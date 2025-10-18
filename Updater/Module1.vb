Imports System.Net
Imports System.IO
Imports System.Diagnostics

Module Module1
    Sub Main(args As String())

        If args.Length = 0 Then
            Console.WriteLine("Usage: updater.exe -NamaProgram.exe")
            Return
        End If

        Dim targetExe As String = args(0).Replace("-", "").Trim()
        Dim appName As String = Path.GetFileNameWithoutExtension(targetExe)

        Dim ftpServer As String = "ftp://192.168.190.100/prog/"
        Dim ftpUser As String = "simulasi"
        Dim ftpPass As String = "simulasi"

        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        Dim localExe As String = Path.Combine(baseDir, targetExe)
        Dim localPdb As String = Path.Combine(baseDir, appName & ".pdb")
        Dim zipFileName As String = appName & ".zip"
        Dim tempZip As String = Path.Combine(baseDir, "temp_" & zipFileName)
        Dim ftpZipUrl As String = ftpServer & zipFileName
        Dim unzipExe As String = Path.Combine(baseDir, "unzip.exe")

        Try
            Console.WriteLine("=== UPDATER ===")
            Console.WriteLine("Target aplikasi : " & targetExe)
            Console.WriteLine("Sumber update   : " & ftpZipUrl)

            ' 1. Tutup proses target jika sedang berjalan
            For Each p As Process In Process.GetProcessesByName(appName)
                Console.WriteLine("Menutup proses: " & p.ProcessName)
                p.Kill()
                p.WaitForExit()
            Next

            ' 2. Download ZIP terbaru dari FTP
            Console.WriteLine("Mengunduh file ZIP...")
            Using client As New WebClient()
                client.Credentials = New NetworkCredential(ftpUser, ftpPass)
                client.DownloadFile(ftpZipUrl, tempZip)
            End Using
            Console.WriteLine("Download selesai: " & tempZip)

            ' 3. Hapus file lama
            If File.Exists(localExe) Then
                File.Delete(localExe)
                Console.WriteLine("Hapus: " & localExe)
            End If
            If File.Exists(localPdb) Then
                File.Delete(localPdb)
                Console.WriteLine("Hapus: " & localPdb)
            End If

            ' 4. Ekstrak ZIP pakai unzip.exe
            If File.Exists(unzipExe) Then
                Console.WriteLine("Mengekstrak file ZIP dengan unzip.exe...")
                Dim psi As New ProcessStartInfo()
                psi.FileName = unzipExe
                Dim extractDir As String = baseDir.Replace("\", "/").TrimEnd("/"c)
                psi.Arguments = $"-o ""{tempZip.Replace("\", "/")}"" -d ""{extractDir}"""
                psi.UseShellExecute = False
                psi.RedirectStandardOutput = True
                psi.RedirectStandardError = True
                psi.CreateNoWindow = True

                Dim proc As Process = Process.Start(psi)
                Dim output As String = proc.StandardOutput.ReadToEnd()
                Dim err As String = proc.StandardError.ReadToEnd()
                proc.WaitForExit()

                If Not String.IsNullOrEmpty(output) Then Console.WriteLine(output)
                If Not String.IsNullOrEmpty(err) Then Console.WriteLine("Error: " & err)
                Console.WriteLine("Ekstraksi selesai.")
            Else
                Console.WriteLine("File unzip.exe tidak ditemukan di folder aplikasi.")
                Return
            End If

            ' 5. Hapus file ZIP sementara
            File.Delete(tempZip)
            Console.WriteLine("Hapus file ZIP sementara.")

            ' 6. Jalankan ulang aplikasi
            Dim exePath As String = Path.Combine(baseDir, targetExe)
            If File.Exists(exePath) Then
                Process.Start(exePath)
                Console.WriteLine("Menjalankan ulang aplikasi: " & targetExe)
            Else
                Console.WriteLine("Peringatan: File target tidak ditemukan setelah ekstraksi.")
            End If

        Catch ex As Exception
            Console.WriteLine("Terjadi error: " & ex.Message)
        End Try

        Console.WriteLine("Selesai.")
        Threading.Thread.Sleep(2000)
    End Sub
End Module
