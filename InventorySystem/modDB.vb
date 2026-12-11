Imports System.Configuration

Module modDB
    Public ReadOnly Property ConnStr As String
        Get
            Return ConfigurationManager.ConnectionStrings("InventoryDB").ConnectionString
        End Get
    End Property
End Module
