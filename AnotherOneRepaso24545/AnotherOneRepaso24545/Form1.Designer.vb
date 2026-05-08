<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TetoFwiends = New System.Windows.Forms.Label()
        Me.FenomenoUma = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Add2buh = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(36, 50)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(152, 39)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Value ❓"
        '
        'TetoFwiends
        '
        Me.TetoFwiends.AutoSize = True
        Me.TetoFwiends.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TetoFwiends.Location = New System.Drawing.Point(238, 50)
        Me.TetoFwiends.Name = "TetoFwiends"
        Me.TetoFwiends.Size = New System.Drawing.Size(36, 39)
        Me.TetoFwiends.TabIndex = 1
        Me.TetoFwiends.Text = "0"
        '
        'FenomenoUma
        '
        Me.FenomenoUma.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FenomenoUma.Location = New System.Drawing.Point(28, 193)
        Me.FenomenoUma.Name = "FenomenoUma"
        Me.FenomenoUma.Size = New System.Drawing.Size(177, 100)
        Me.FenomenoUma.TabIndex = 2
        Me.FenomenoUma.Text = "Adding (+1)"
        Me.FenomenoUma.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(506, 50)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(252, 100)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "ELIMINATION"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Add2buh
        '
        Me.Add2buh.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Add2buh.Location = New System.Drawing.Point(274, 193)
        Me.Add2buh.Name = "Add2buh"
        Me.Add2buh.Size = New System.Drawing.Size(177, 100)
        Me.Add2buh.TabIndex = 4
        Me.Add2buh.Text = "Adding (+2)"
        Me.Add2buh.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Add2buh)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.FenomenoUma)
        Me.Controls.Add(Me.TetoFwiends)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TetoFwiends As Label
    Friend WithEvents FenomenoUma As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Add2buh As Button
End Class
