Public Class Form1

    ' Constants for fixed-price options
    Const decREG As Decimal = 15D       ' Regular hookah
    Const decFruit As Decimal = 20D     ' Fruit hookah

    ' Discount multipliers
    Const decStudent As Decimal = 0.9D  ' 10% student discount
    Const decSenior As Decimal = 0.8D   ' 20% senior discount

    ' Beverage prices
    Const decWhite As Decimal = 6.5D
    Const decMargarita As Decimal = 6D
    Const decSeltzer As Decimal = 5D
    Const decEspresso As Decimal = 4D


    Private Sub btnCalculate_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCalculate.Click

        ' Calculate the subtotal of the order.
        Dim decSubtotal As Decimal
        Dim decTotal As Decimal

        ' Default multiplier means no discount.
        Dim decDiscount As Decimal = 1D

        decSubtotal = CalcHookahCost() + CalcBeverageCost()

        ' Determine the selected discount.
        If radStudent.Checked Then
            decDiscount = decStudent

        ElseIf RadSenior.Checked Then
            decDiscount = decSenior
        End If

        decTotal = decSubtotal * decDiscount

        lblSubtotal.Text = decSubtotal.ToString("C")
        lblTotal.Text = decTotal.ToString("C")
    End Sub


    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        ' Reset the controls to their default values.
        ResetBeverage()
        ResetFlavors()
        ResetHookah()
        ResetDiscount()
        ResetPrice()
    End Sub


    Private Sub btnExit_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnExit.Click

        ' Close the form.
        Me.Close()
    End Sub


    Function CalcBeverageCost() As Decimal

        Dim decBeverage As Decimal = 0D

        If radMargarita.Checked Then
            decBeverage = decMargarita

        ElseIf radWhite.Checked Then
            decBeverage = decWhite

        ElseIf radSeltzer.Checked Then
            decBeverage = decSeltzer

        ElseIf radEspresso.Checked Then
            decBeverage = decEspresso
        End If

        Return decBeverage
    End Function


    Function CalcHookahCost() As Decimal

        ' Return the cost of the selected hookah option.
        Dim decHookah As Decimal = 0D

        If radReg.Checked Then
            decHookah = decREG

        ElseIf radFruit.Checked Then
            decHookah = decFruit
        End If

        Return decHookah
    End Function


    Sub ResetBeverage()

        ' Reset the beverage selection.
        radWhite.Checked = False
        radMargarita.Checked = False
        radSeltzer.Checked = False
        radEspresso.Checked = False
    End Sub


    Sub ResetFlavors()

        ' Reset the flavor selections.
        chkMango.Checked = False
        chkKiwi.Checked = False
        chkMint.Checked = False
        chkSweetMelon.Checked = False
        chkCardamom.Checked = False
    End Sub


    Sub ResetHookah()

        ' Reset the hookah selection.
        radReg.Checked = False
        radFruit.Checked = False
    End Sub


    Sub ResetDiscount()

        ' Reset the discount selection.
        radStudent.Checked = False
        RadSenior.Checked = False
    End Sub


    Sub ResetPrice()

        ' Clear the displayed prices.
        lblSubtotal.Text = String.Empty
        lblTotal.Text = String.Empty
    End Sub

End Class
