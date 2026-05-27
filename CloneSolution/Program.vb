Imports System.IO
Imports System.Diagnostics
Imports System.Runtime.Serialization

Module Program
    Dim ExcludeDirs As New List(Of String) From {
        ".vs", "bin", "obj", "$", "temp"
    }
    Dim ExcludeExt As New List(Of String) From {
        ".suo"
    }
    Sub Main(args As String())

        Dim sourceFolder As String = "V:\Projects\ConsoleAppClone3"
		Try

#If debug Then
			For Each a In args
                Console.WriteLine($"*** Argument: {a}")
            Next
#End If
			If Not IsDebug() Then
                If args.Length > 0 Then
                    sourceFolder = args(0)
                End If
            End If


            If String.IsNullOrWhiteSpace(sourceFolder) Then
                Console.WriteLine("Enter solution folder:")
                sourceFolder = Console.ReadLine()
            End If

            sourceFolder = sourceFolder.Trim("""")

            If Not Directory.Exists(sourceFolder) Then
                Console.WriteLine("Folder " & sourceFolder & " does not exist.")
                Pause()
                Return
            End If

            ' Find solution file
            Dim slnFiles = Directory.GetFiles(sourceFolder, "*.sln")

            If slnFiles.Length = 0 Then
                Console.WriteLine("No solution file found.")
                Pause()
                Return
            End If

            Dim sourceSln As String = slnFiles(0)

            Dim oldSolutionName As String =
            Path.GetFileNameWithoutExtension(sourceSln)

            '  Console.WriteLine()
            ' Console.WriteLine("Current Solution:" & oldSolutionName)
            'Console.WriteLine()


            Dim TempNew = GetUniqueDirectoryName(sourceFolder)
            'oldSolutionName
            'Dim newSolutionName As String = Console.ReadLine().Trim()
            Dim newSolutionName = EditField("New Folder name: ", TempNew)
            If String.IsNullOrWhiteSpace(newSolutionName) Then
                Console.WriteLine("Found null or white: " & newSolutionName & " Cancelled.")
                Pause()
                Return
            End If

            ' Create destination folder
            Dim parentFolder =
                Directory.GetParent(sourceFolder).FullName

            Dim destinationFolder =
                Path.Combine(parentFolder, newSolutionName)

            If Directory.Exists(destinationFolder) Then
                Console.WriteLine()
                Console.WriteLine("Destination already exists.")
                Pause()
                Return

            End If

            Console.WriteLine()
            Console.WriteLine("Copying solution from " & sourceFolder & " to " & destinationFolder)
            Console.WriteLine()

            '      CopyDirectory(sourceFolder, destinationFolder)
            CopyTreeFiltered(sourceFolder, destinationFolder)


            Console.WriteLine("Clone complete.")
            Console.WriteLine()


            Console.WriteLine()
            Console.WriteLine("Done.")

        Catch ex As Exception

            Console.WriteLine()
            Console.WriteLine("ERROR:")
            Console.WriteLine(ex.Message)
            Pause()
        End Try

        Environment.Exit(0)

    End Sub



    Public Sub CopyTreeFiltered(sourceRoot As String, destRoot As String)
        Debug.Print("Create Directory: " & destRoot)

        Directory.CreateDirectory(destRoot)
        Dim AllFiles = IO.Directory.GetFiles(sourceRoot, "*.*", SearchOption.AllDirectories)
		For Each fn In AllFiles
			Debug.Print(" fn: " & fn)
		Next
		Dim Copied As Integer = 0
        Dim Ignored As Integer = 0


		For Each filePath In IO.Directory.GetFiles(sourceRoot, "*.*", SearchOption.AllDirectories)

			Dim relativePath = Path.GetRelativePath(sourceRoot, filePath)
			Dim dirPart = Path.GetDirectoryName(filePath) 'relativePath)
			Dim ext = Path.GetExtension(filePath).ToLowerInvariant()

			' --- Directory filter ---
			Dim skipDir = ExcludeDirs.Any(Function(d) dirPart.ToLowerInvariant().Contains("\" & d.ToLowerInvariant() & "\"))

			' --- Extension filter ---
			Dim skipExt = ExcludeExt.Contains(ext)

			If skipDir OrElse skipExt Then
				Debug.Print("skipping " & filePath)
				Ignored += 1
                Continue For
            End If

			' Copy allowed file
			Dim NewDestFile = Strings.Replace(filePath, sourceRoot, destRoot)
			Dim destFile = Path.Combine(destRoot, relativePath)
			Debug.Print("Create Directory for: " & NewDestFile)
			'Stop
			Directory.CreateDirectory(Path.GetDirectoryName(NewDestFile))
			Debug.Print("  Copying " & filePath & " to " & NewDestFile)
			Console.WriteLine("  Copying " & filePath & " to " & NewDestFile)
            IO.File.Copy(filePath, NewDestFile, overwrite:=True)
            Copied += 1

        Next
        Console.WriteLine(
            $"Copy complete. {Copied} files copied, {Ignored} ignored, {AllFiles.Length} Total.")
    End Sub

    Private Sub Pause()

        Console.WriteLine()
        Console.WriteLine("Press ENTER to exit.")
        Console.ReadLine()

    End Sub

End Module