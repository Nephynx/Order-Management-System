<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cbBeverage = New System.Windows.Forms.ComboBox()
        Me.nudQuantity = New System.Windows.Forms.NumericUpDown()
        Me.cbDiscount = New System.Windows.Forms.CheckBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblBeverage = New System.Windows.Forms.Label()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.btnOrder = New System.Windows.Forms.Button()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.lblFinalTotal = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCName = New System.Windows.Forms.Label()
        Me.lblEspresso = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblOrdered = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(15, 25)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(100, 20)
        Me.txtName.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'cbBeverage
        '
        Me.cbBeverage.FormattingEnabled = True
        Me.cbBeverage.Location = New System.Drawing.Point(15, 84)
        Me.cbBeverage.Name = "cbBeverage"
        Me.cbBeverage.Size = New System.Drawing.Size(121, 21)
        Me.cbBeverage.TabIndex = 2
        '
        'nudQuantity
        '
        Me.nudQuantity.Location = New System.Drawing.Point(240, 84)
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(120, 20)
        Me.nudQuantity.TabIndex = 3
        '
        'cbDiscount
        '
        Me.cbDiscount.AutoSize = True
        Me.cbDiscount.Location = New System.Drawing.Point(238, 120)
        Me.cbDiscount.Name = "cbDiscount"
        Me.cbDiscount.Size = New System.Drawing.Size(119, 17)
        Me.cbDiscount.TabIndex = 4
        Me.cbDiscount.Text = "10% Loyal Discount"
        Me.cbDiscount.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(12, 9)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(89, 13)
        Me.lblName.TabIndex = 6
        Me.lblName.Text = "Customer's Name"
        '
        'lblBeverage
        '
        Me.lblBeverage.AutoSize = True
        Me.lblBeverage.Location = New System.Drawing.Point(12, 68)
        Me.lblBeverage.Name = "lblBeverage"
        Me.lblBeverage.Size = New System.Drawing.Size(95, 13)
        Me.lblBeverage.TabIndex = 6
        Me.lblBeverage.Text = "Select a Beverage"
        '
        'lblQuantity
        '
        Me.lblQuantity.AutoSize = True
        Me.lblQuantity.Location = New System.Drawing.Point(237, 68)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New System.Drawing.Size(46, 13)
        Me.lblQuantity.TabIndex = 6
        Me.lblQuantity.Text = "Quantity"
        '
        'btnOrder
        '
        Me.btnOrder.Location = New System.Drawing.Point(261, 143)
        Me.btnOrder.Name = "btnOrder"
        Me.btnOrder.Size = New System.Drawing.Size(75, 23)
        Me.btnOrder.TabIndex = 7
        Me.btnOrder.Text = "Place Order"
        Me.btnOrder.UseVisualStyleBackColor = True
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Location = New System.Drawing.Point(12, 494)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(55, 13)
        Me.lblDiscount.TabIndex = 6
        Me.lblDiscount.Text = "Discount: "
        '
        'lblFinalTotal
        '
        Me.lblFinalTotal.AutoSize = True
        Me.lblFinalTotal.Location = New System.Drawing.Point(12, 512)
        Me.lblFinalTotal.Name = "lblFinalTotal"
        Me.lblFinalTotal.Size = New System.Drawing.Size(62, 13)
        Me.lblFinalTotal.TabIndex = 6
        Me.lblFinalTotal.Text = "Final Total: "
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Location = New System.Drawing.Point(12, 476)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(59, 13)
        Me.lblSubTotal.TabIndex = 5
        Me.lblSubTotal.Text = "Sub Total: "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 304)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Result: "
        '
        'lblCName
        '
        Me.lblCName.AutoSize = True
        Me.lblCName.Location = New System.Drawing.Point(3, 322)
        Me.lblCName.Name = "lblCName"
        Me.lblCName.Size = New System.Drawing.Size(89, 13)
        Me.lblCName.TabIndex = 5
        Me.lblCName.Text = "Customer's Name"
        '
        'lblEspresso
        '
        Me.lblEspresso.AutoSize = True
        Me.lblEspresso.Location = New System.Drawing.Point(12, 120)
        Me.lblEspresso.Name = "lblEspresso"
        Me.lblEspresso.Size = New System.Drawing.Size(105, 13)
        Me.lblEspresso.TabIndex = 5
        Me.lblEspresso.Text = "Php 120     Espresso"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 133)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Php 150     Latte"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 147)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Php 160     Cappucino"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 161)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(112, 13)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Php 130     Americano"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 175)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(95, 13)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Php 170     Mocha"
        '
        'lblOrdered
        '
        Me.lblOrdered.AutoSize = True
        Me.lblOrdered.Location = New System.Drawing.Point(3, 348)
        Me.lblOrdered.Name = "lblOrdered"
        Me.lblOrdered.Size = New System.Drawing.Size(0, 13)
        Me.lblOrdered.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(3, 335)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Orders"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(397, 534)
        Me.Controls.Add(Me.btnOrder)
        Me.Controls.Add(Me.lblQuantity)
        Me.Controls.Add(Me.lblBeverage)
        Me.Controls.Add(Me.lblFinalTotal)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblOrdered)
        Me.Controls.Add(Me.lblCName)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblEspresso)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cbDiscount)
        Me.Controls.Add(Me.nudQuantity)
        Me.Controls.Add(Me.cbBeverage)
        Me.Controls.Add(Me.txtName)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtName As TextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents cbBeverage As ComboBox
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents cbDiscount As CheckBox
    Friend WithEvents lblName As Label
    Friend WithEvents lblBeverage As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents btnOrder As Button
    Friend WithEvents lblDiscount As Label
    Friend WithEvents lblFinalTotal As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCName As Label
    Friend WithEvents lblEspresso As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblOrdered As Label
    Friend WithEvents Label4 As Label
End Class
