Module ConsoleEdit

    'Usage:
    '    Dim name As String = "Alan"
    '    name = EditField("Enter your name:", name)
    '    Console.WriteLine("Final value: " & name)
    Public Function EditField(prompt As String, initial As String) As String
        Console.Write(prompt & " ")

        Dim buffer As New List(Of Char)(initial.ToCharArray())
        Dim cursor As Integer = buffer.Count

        ' Write initial text
        Console.Write(initial)

        While True
            Dim key = Console.ReadKey(intercept:=True)

            Select Case key.Key
                Case ConsoleKey.Enter
                    Console.WriteLine()
                    Return New String(buffer.ToArray())

                Case ConsoleKey.LeftArrow
                    If cursor > 0 Then
                        cursor -= 1
                        Console.CursorLeft -= 1
                    End If

                Case ConsoleKey.RightArrow
                    If cursor < buffer.Count Then
                        cursor += 1
                        Console.CursorLeft += 1
                    End If

                Case ConsoleKey.Backspace
                    If cursor > 0 Then
                        cursor -= 1
                        buffer.RemoveAt(cursor)
                        Redraw(buffer, cursor)
                    End If

                Case ConsoleKey.Delete
                    If cursor < buffer.Count Then
                        buffer.RemoveAt(cursor)
                        Redraw(buffer, cursor)
                    End If

                Case Else
                    If key.KeyChar >= " "c Then
                        buffer.Insert(cursor, key.KeyChar)
                        cursor += 1
                        Redraw(buffer, cursor)
                    End If
            End Select
        End While
        Return New String(buffer.ToArray())
    End Function

    Private Sub Redraw(buffer As List(Of Char), cursor As Integer)
        Dim left = Console.CursorLeft
        Dim top = Console.CursorTop

        Console.CursorLeft = 0
        Console.Write(New String(buffer.ToArray()) & " ")
        Console.CursorLeft = cursor
    End Sub

End Module
