Imports System.IO

Module GetUniqueSolutionName

	Public Function GetUniqueDirectoryName(basePath As String) As String
		' If the base directory does not exist, use it as-is
		If Not Directory.Exists(basePath) Then
			Return basePath
		End If
		Dim cCopy = "_COPY__"
		basePath = basePath.TrimEnd(Path.DirectorySeparatorChar)

		basePath = basePath.TrimEnd(cCopy)
		Dim newPath As String

		newPath = basePath & cCopy & DateTime.Now.ToString("yyyy-MM-dd__HH-mm")

		Return newPath
	End Function


	Public Function GetUniqueName(filePath As String) As String
		If File.Exists(filePath) Then
			Dim folderPath = Path.GetDirectoryName(filePath)
			Dim fileName = Path.GetFileNameWithoutExtension(filePath)
			Dim extension = Path.GetExtension(filePath)
			Dim fileNumber = 0

			Do
				fileNumber += 1
				filePath = Path.Combine(folderPath,
										String.Format("{0}_({1}){2}",
													  fileName,
													  fileNumber,
													  extension))
			Loop While File.Exists(filePath)

		End If

		Return filePath
	End Function


	Public Function GetUniqueDirectory(filePath As String) As String
		Dim LastFilePath = ""

		If Directory.Exists(filePath) Then
			Dim folderPath = Path.GetDirectoryName(filePath)
			Dim fileName = Path.GetFileNameWithoutExtension(filePath)
			Dim extension = Path.GetExtension(filePath)
			Dim fileNumber = 0


			Do
				LastFilePath = filePath
				fileNumber += 1
				filePath = Path.Combine(folderPath,
										String.Format("{0}_({1}){2}",
													  fileName,
													  fileNumber,
													  extension))
				If Not File.Exists(filePath) Then Return LastFilePath
			Loop While File.Exists(filePath)

		End If

		Return filePath
	End Function
End Module
