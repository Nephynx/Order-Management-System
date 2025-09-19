Public Class Form1
    'General
    'Text Box = txtName
    'Combo Box = cbBeverage
    'NumericalUpDown = numQuantity

    'Discounts
    'Check Box = cbDiscount         
    'label = lblDiscount            'Discount 10%

    'Pricing
    'label = lblSubTotal            'SubTotal w/o discount
    'label = lblFinalTotal          'Total with Discount
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbBeverage.Items.Add("Espresso")
        cbBeverage.Items.Add("Latte")
        cbBeverage.Items.Add("Cappucino")
        cbBeverage.Items.Add("Americano")
        cbBeverage.Items.Add("Mocha")
        cbBeverage.SelectedIndex = 0
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Try
            Select Case cbBeverage.SelectedItem.ToString()
                Case "Espresso"
                    Dim Espresso As Integer = 120 * nudQuantity.Value
                    lblSubTotal.Text = "Sub Total: " & Espresso
                    'Discount Check Value
                    If cbDiscount.Checked Then
                        Dim discount As Double = Espresso * 0.1
                        lblDiscount.Text = "Discount: " & discount
                        Dim fTotal As Double = Espresso - discount
                        lblFinalTotal.Text = "Total:" & fTotal
                    Else
                        Dim discount As Integer = 0%
                        lblDiscount.Text = "No Discount Applied" & discount
                        Dim fTotal As Integer = Espresso
                        lblFinalTotal.Text = "Total: " & fTotal
                    End If

                Case "Latte"
                    Dim Latte As Integer = 150 * nudQuantity.Value
                    lblSubTotal.Text = "Sub Total: " & Latte
                    If cbDiscount.Checked Then
                        Dim discount As Double = Latte * 0.1
                        lblDiscount.Text = discount
                        Dim fTotal As Double = Latte - discount
                        lblFinalTotal.Text = "Total:" & fTotal
                    Else
                        Dim discount As Integer = 0%
                        lblDiscount.Text = "No Discount Applied" & discount
                        Dim fTotal As Integer = Latte
                        lblFinalTotal.Text = "Total: " & fTotal
                    End If
                Case "Cappucino"
                    Dim Cappucino As Integer = 160 * nudQuantity.Value
                    lblSubTotal.Text = "Sub Total: " & Cappucino
                    If cbDiscount.Checked Then
                        Dim discount As Double = Cappucino * 0.1
                        lblDiscount.Text = discount
                        Dim fTotal As Double = Cappucino - discount
                        lblFinalTotal.Text = "Total:" & fTotal
                    Else
                        Dim discount As Integer = 0%
                        lblDiscount.Text = "No Discount Applied" & discount
                        Dim fTotal As Integer = Cappucino
                        lblFinalTotal.Text = "Total: " & fTotal
                    End If
                Case "Americano"
                    Dim Americano As Integer = 130 * nudQuantity.Value
                    lblSubTotal.Text = "Sub Total: " & Americano
                    If cbDiscount.Checked Then
                        Dim discount As Double = Americano * 0.1
                        lblDiscount.Text = discount
                        Dim fTotal As Double = Americano - discount
                        lblFinalTotal.Text = "Total:" & fTotal
                    Else
                        Dim discount As Integer = 0%
                        lblDiscount.Text = "No Discount Applied" & discount
                        Dim fTotal As Integer = Americano
                        lblFinalTotal.Text = "Total: " & fTotal
                    End If
                Case "Mocha"
                    Dim Mocha As Integer = 170 * nudQuantity.Value
                    lblSubTotal.Text = "Sub Total: " & Mocha
                    If cbDiscount.Checked Then
                        Dim discount As Double = Mocha * 0.1
                        lblDiscount.Text = discount
                        Dim fTotal As Double = Mocha - discount
                        lblFinalTotal.Text = "Total:" & fTotal
                    Else
                        Dim discount As Integer = 0%
                        lblDiscount.Text = "No Discount Applied" & discount
                        Dim fTotal As Integer = Mocha
                        lblFinalTotal.Text = "Total: " & fTotal
                    End If
            End Select

            'Hides Customers Name When Ordered
            If txtName.Text <> "" Then
                txtName.Clear()
            End If

        Catch ex As Exception


        End Try
    End Sub


End Class