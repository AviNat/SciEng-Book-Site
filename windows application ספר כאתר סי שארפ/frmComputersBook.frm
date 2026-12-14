VERSION 5.00
Begin VB.Form frmCmputersBook 
   Caption         =   "המגמה המדעית טכנולוגית"
   ClientHeight    =   5220
   ClientLeft      =   60
   ClientTop       =   450
   ClientWidth     =   7920
   ForeColor       =   &H00FFFFFF&
   LinkTopic       =   "Form1"
   ScaleHeight     =   5220
   ScaleWidth      =   7920
   StartUpPosition =   3  'Windows Default
   Begin VB.CommandButton cmdStart 
      BackColor       =   &H000080FF&
      Caption         =   "לחומר הלימוד"
      BeginProperty Font 
         Name            =   "David"
         Size            =   12
         Charset         =   177
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   2400
      MaskColor       =   &H00FFFFFF&
      Style           =   1  'Graphical
      TabIndex        =   1
      Top             =   1920
      UseMaskColor    =   -1  'True
      Width           =   2895
   End
   Begin VB.Label Label1 
      Alignment       =   2  'Center
      Caption         =   "ספר לימוד אלקטרוני באלגוריתמיקה"
      BeginProperty Font 
         Name            =   "David"
         Size            =   18
         Charset         =   177
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   855
      Left            =   1800
      TabIndex        =   0
      Top             =   600
      Width           =   4335
   End
End
Attribute VB_Name = "frmCmputersBook"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False

Private Sub cmdStart_Click()
        Shell "C:\Program Files\Internet Explorer\iexplore.exe " & App.Path & "index.htm", vbNormalFocus
End Sub

Private Sub Command1_Click()
    lblPath.Caption = App.Path & "/" & "index.htm"
End Sub
