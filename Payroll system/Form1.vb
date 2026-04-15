

Public Class form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        Dim phone As String
        Dim employeeid As String
        Dim fullname As String
        phone = TextBox3.Text
        fullname = TextBox6.Text
        employeeid = TextBox1.Text

        If fullname = "" Or employeeid = "" Or phone = "" Then
            MsgBox("please fill in your credentials")
        Else
            MsgBox(" employee  " & fullname & " has been saved ", MessageBoxButtons.OK)

        End If
        If TabControl1.SelectedIndex < TabControl1.TabCount - 1 Then
            TabControl1.SelectedIndex += 1
        End If

    End Sub


    Private Sub ClearEmployeeFields()


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim selectedgrade As String = ComboBox2.Text
        If selectedgrade = "Low_level" Then
            lblbs.Text = "GHS 5000"
        ElseIf selectedgrade = "Entry-level" Then
            lblbs.Text = "GHS 4000"
        ElseIf selectedgrade = "Intermidiate" Then
            lblbs.Text = "GHS 6000"
        ElseIf selectedgrade = "Manager" Then
            lblbs.Text = "GHS 13000"
        ElseIf selectedgrade = "Senior Staff" Then
            lblbs.Text = "GHS 10000"
        ElseIf selectedgrade = "Executive" Then
            lblbs.Text = "GHS9000"
        ElseIf selectedgrade = "chair person" Then
            lblbs.Text = "GHS 7000"
        ElseIf selectedgrade = "supervisor" Then
            lblbs.Text = "GHS 5600"

        Else
            MsgBox("please select a valid pay grade")
            Exit Sub
        End If
        MessageBox.Show("you loaded your grade")
        If TabControl1.SelectedIndex < TabControl1.TabCount - 1 Then
            TabControl1.SelectedIndex += 1
        End If
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim housing, transport, bonus As Double
        Dim tax, ssnit, loan As Double

        If Not Double.TryParse(txthouse.Text, housing) Or
         Not Double.TryParse(Txttransport.Text, transport) Or
          Not Double.TryParse(txtbonus.Text, bonus) Or
           Not Double.TryParse(txttax.Text, tax) Or
            Not Double.TryParse(txtssnit.Text, ssnit) Or
             Not Double.TryParse(txtloan.Text, loan) Then
            MessageBox.Show("Please enter a valid numbers in all money fields!")
            Return
        End If

        Dim totalallowances As Double = housing + transport + bonus
        Dim totalDeduction As Double = tax + ssnit + loan
        lblresult.Text =
        totalallowances.ToString("N2")
        lbldedresult.Text =
        totalDeduction.ToString("N2")



        MessageBox.Show("totals updated successfully!")
        If TabControl1.SelectedIndex < TabControl1.TabCount - 1 Then
            TabControl1.SelectedIndex += 1
        End If

    End Sub




    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim basicsalary As Double
        Dim allowances As Double
        Dim deduction As Double
        Dim netsalary As Double

        Double.TryParse(lblnet.Text, basicsalary)
        Double.TryParse(Txtta.Text, allowances)
        Double.TryParse(Txttd.Text, deduction)

        netsalary = (basicsalary + allowances) - deduction

        Txtta.Text = allowances.ToString("N2")
        Txttd.Text = deduction.ToString("N2")
        lblnet.Text = netsalary.ToString("N2")
        MessageBox.Show("calculation complete!")
        If TabControl1.SelectedIndex < TabControl1.TabCount - 1 Then
            TabControl1.SelectedIndex += 1
        End If


    End Sub

    Private Sub TabPage4_Click(sender As Object, e As EventArgs) Handles TabPage4.Click

    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedIndex = 3 Then
            Txtta.Text = lblresult.Text
            Txttd.Text = lbldedresult.Text
        End If


    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim myitems As New ListViewItem(TextBox1.Text)
        myitems.SubItems.Add(TextBox6.Text)
        myitems.SubItems.Add(ComboBox1.Text)
        myitems.SubItems.Add(ComboBox3.Text)
        myitems.SubItems.Add(lblbs.Text)
        myitems.SubItems.Add(lblresult.Text)
        myitems.SubItems.Add(lbldedresult.Text)
        myitems.SubItems.Add(lblnet.Text)
        ListView1.Items.Add(myitems)
        MessageBox.Show("payroll record saved successfully")




    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim result As DialogResult
        MessageBox.Show("welcome to PayZone   - Your PayRoll Solution", "Do You Want To Continue ?", MessageBoxButtons.OKCancel)
    End Sub

    Private Sub ExitToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem1.Click
        Me.Close()
    End Sub

    Private Sub HelpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem.Click
        Dim guid As String = "How to use the payroll system:" & vbCrLf & "Enter Employee ID and Name" & vbCrLf & "select the grde and click load salary to see basic salary." & vbCrLf &
          "Enter you details in allowances and save changes " & vbCrLf & "calculate the net salary" & vbCrLf & "generate preview"
        MessageBox.Show(guid, "user guide", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
    End Sub

    Private Sub SaveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click

        MessageBox.Show("your data has been saved successfully!", "Save", MessageBoxButtons.OK)
    End Sub
    Private Sub EmployeeDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmployeeDetailsToolStripMenuItem.Click
        TabControl1.SelectedTab = TabPage1

    End Sub

    Private Sub SalarySetupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalarySetupToolStripMenuItem.Click
        TabControl1.SelectedTab = TabPage2

    End Sub

    Private Sub AllDedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AllDedToolStripMenuItem.Click
        TabControl1.SelectedTab = TabPage3

    End Sub

    Private Sub PaycalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PaycalToolStripMenuItem.Click
        TabControl1.SelectedTab = TabPage4

    End Sub

    Private Sub PayPreviewToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PayPreviewToolStripMenuItem.Click
        TabControl1.SelectedTab = TabPage5

    End Sub

    Private Sub PreviousPageToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PreviousPageToolStripMenuItem.Click
        If TabControl1.SelectedIndex > 0 Then
            TabControl1.SelectedIndex -= 1
        End If
    End Sub

    Private Sub NextPageToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NextPageToolStripMenuItem.Click
        If TabControl1.SelectedIndex < TabControl1.TabCount - 1 Then
            TabControl1.SelectedIndex += 1
        End If
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        MessageBox.Show("Payroll Management System" & vbCrLf & "Version 1.0" & vbCrLf & "Developed by: Agnes Kennedy", "About", MessageBoxButtons.OK,
        MessageBoxIcon.Asterisk)
    End Sub





    Private Sub DeleteAllItemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteAllItemToolStripMenuItem.Click
        For Each item As ListViewItem In ListView1.SelectedItems
            item.Remove()
        Next
    End Sub

    Private Sub DeleteARowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteARowToolStripMenuItem.Click
        If ListView1.SelectedItems.Count > 0 Then
            ListView1.SelectedItems(0).Remove()
        Else
            MessageBox.Show("please select an item to delete")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs)



    End Sub

    Private Sub ResetToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ResetToolStripMenuItem.Click
        TextBox1.Clear()
        TextBox6.Clear()
        TextBox3.Clear()
        txthouse.Clear()
        lblbs.Text = ""
        lblresult.Text = ""
        lbldedresult.Text = ""
        Txttransport.Clear()
        lblnet.Text = ""
        txtbonus.Clear()
        txttax.Clear()
        Txtta.Clear()
        Txttd.Clear()
        txtssnit.Clear()
        ComboBox3.Text = ""
        ComboBox1.Text = ""
        ComboBox4.Text = ""
        ComboBox2.Text = ""
        txtloan.Clear()
        TextBox1.Focus()
    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub
End Class