Public Class Form1

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

        Dim grades As List(Of Integer) = New List(Of Integer) From {90, 85, 90, 70, 95, 85, 80, 100, 100, 75}

        Dim topGrades = grades.Distinct().OrderByDescending(Function(g) g).Take(3)

        Dim result As String = "Default Grades:" & vbCrLf
        result &= String.Join(", ", grades) & vbCrLf & vbCrLf

        result &= "Updated Grades (Duplicates Removed):" & vbCrLf
        result &= String.Join(", ", grades.Distinct()) & vbCrLf & vbCrLf

        result &= "Top 3 Unique Grades:" & vbCrLf
        For Each grade In topGrades
            result &= grade.ToString() & vbCrLf
        Next

        MessageBox.Show(result)
    End Sub


End Class
