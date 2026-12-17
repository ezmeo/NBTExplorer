' Windows Installer utility to add a transform or nested database as a substorage
' For use with Windows Scripting Host, CScript.exe or WScript.exe
' Copyright (c) Microsoft Corporation. All rights reserved.
' Demonstrates the use of the database _Storages table
'
Option Explicit

Const msiOpenDatabaseModeReadOnly     = 0
Const msiOpenDatabaseModeTransact     = 1
Const msiOpenDatabaseModeCreate       = 3

Const msiViewModifyInsert         = 1
Const msiViewModifyUpdate         = 2
Const msiViewModifyAssign         = 3
Const msiViewModifyReplace        = 4
Const msiViewModifyDelete         = 6

Const ForAppending = 8
Const ForReading = 1
Const ForWriting = 2
Const TristateTrue = -1

' Check arg count, and display help if argument not present or contains ?
Dim argCount:argCount = Wscript.Arguments.Count
If argCount > 0 Then If InStr(1, Wscript.Arguments(0), "?", vbTextCompare) > 0 Then argCount = 0
If (argCount = 0) Then
	Wscript.Echo "Windows Installer database substorage managment utility" &_
		vbNewLine & " 1st argument is the path to MSI database (installer package)" &_
		vbNewLine & " 2nd argument is the path to a transform or database to import" &_
		vbNewLine & " If the 2nd argument is missing, substorages will be listed" &_
		vbNewLine & " 3rd argument is optional, the name used for the substorage" &_
		vbNewLine & " If the 3rd arugment is missing, the file name is used" &_
		vbNewLine & " To remove a substorage, use /D or -D as the 2nd argument" &_
		vbNewLine & " followed by the name of the substorage to remove" &_
		vbNewLine &_
		vbNewLine & "Copyright (C) Microsoft Corporation.  All rights reserved."
	Wscript.Quit 1
End If

' Connect to Windows Installer object
On Error Resume Next
Dim installer : Set installer = Nothing
Set installer = Wscript.CreateObject("WindowsInstaller.Installer") : CheckError

' Evaluate command-line arguments and set open and update modes
Dim databasePath:databasePath = Wscript.Arguments(0)
Dim openMode    : If argCount = 1 Then openMode = msiOpenDatabaseModeReadOnly Else openMode = msiOpenDatabaseModeTransact
Dim updateMode  : If argCount > 1 Then updateMode = msiViewModifyAssign  'Either insert or replace existing row
Dim importPath  : If argCount > 1 Then importPath = Wscript.Arguments(1)
Dim storageName : If argCount > 2 Then storageName = Wscript.Arguments(2)
If storageName = Empty And importPath <> Empty Then storageName = Right(importPath, Len(importPath) - InStrRev(importPath, "\",-1,vbTextCompare))
If UCase(importPath) = "/D" Or UCase(importPath) = "-D" Then updateMode = msiViewModifyDelete : importPath = Empty 'substorage will be deleted if no input data

' Open database and create a view on the _Storages table
Dim sqlQuery : Select Case updateMode
	Case msiOpenDatabaseModeReadOnly: sqlQuery = "SELECT `Name` FROM _Storages"
	Case msiViewModifyAssign:         sqlQuery = "SELECT `Name`,`Data` FROM _Storages"
	Case msiViewModifyDelete:         sqlQuery = "SELECT `Name` FROM _Storages WHERE `Name` = ?"
End Select
Dim database : Set database = installer.OpenDatabase(databasePath, openMode) : CheckError
Dim view     : Set view = database.OpenView(sqlQuery)
Dim record

If openMode = msiOpenDatabaseModeReadOnly Then 'If listing storages, simply fetch all records
	Dim message, name
	view.Execute : CheckError
	Do
		Set record = view.Fetch
		If record Is Nothing Then Exit Do
		name = record.StringData(1)
		If message = Empty Then message = name Else message = message & vbNewLine & name
	Loop
	Wscript.Echo message
Else 'If adding a storage, insert a row, else if removing a storage, delete the row
	Set record = installer.CreateRecord(2)
	record.StringData(1) = storageName
	view.Execute record : CheckError
	If importPath <> Empty Then  'Insert storage - copy data into stream
		record.SetStream 2, importPath : CheckError
	Else  'Delete storage, fetch first to provide better error message if missing
		Set record = view.Fetch
		If record Is Nothing Then Wscript.Echo "Storage not present:", storageName : Wscript.Quit 2
	End If
	view.Modify updateMode, record : CheckError
	database.Commit : CheckError
	Set view = Nothing
	Set database = Nothing
	CheckError
End If

Sub CheckError
	Dim message, errRec
	If Err = 0 Then Exit Sub
	message = Err.Source & " " & Hex(Err) & ": " & Err.Description
	If Not installer Is Nothing Then
		Set errRec = installer.LastErrorRecord
		If Not errRec Is Nothing Then message = message & vbNewLine & errRec.FormatText
	End If
	Wscript.Echo message
	Wscript.Quit 2
End Sub

'' SIG '' Begin signature block
'' SIG '' MIIpwwYJKoZIhvcNAQcCoIIptDCCKbACAQExDzANBglg
'' SIG '' hkgBZQMEAgEFADB3BgorBgEEAYI3AgEEoGkwZzAyBgor
'' SIG '' BgEEAYI3AgEeMCQCAQEEEE7wKRaZJ7VNj+Ws4Q8X66sC
'' SIG '' AQACAQACAQACAQACAQAwMTANBglghkgBZQMEAgEFAAQg
'' SIG '' sTAYbRu9/MmUNmYRZx8kYofzzKM5ELfE6P0ECXnWOFWg
'' SIG '' gg3lMIIGvTCCBKWgAwIBAgITMwAAABxIn4HfobC3dwAA
'' SIG '' AAAAHDANBgkqhkiG9w0BAQwFADCBiDELMAkGA1UEBhMC
'' SIG '' VVMxEzARBgNVBAgTCldhc2hpbmd0b24xEDAOBgNVBAcT
'' SIG '' B1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jvc29mdCBDb3Jw
'' SIG '' b3JhdGlvbjEyMDAGA1UEAxMpTWljcm9zb2Z0IFJvb3Qg
'' SIG '' Q2VydGlmaWNhdGUgQXV0aG9yaXR5IDIwMTAwHhcNMjQw
'' SIG '' ODA4MjEzNjIzWhcNMzUwNjIzMjIwNDAxWjBfMQswCQYD
'' SIG '' VQQGEwJVUzEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBv
'' SIG '' cmF0aW9uMTAwLgYDVQQDEydNaWNyb3NvZnQgV2luZG93
'' SIG '' cyBDb2RlIFNpZ25pbmcgUENBIDIwMjQwggIiMA0GCSqG
'' SIG '' SIb3DQEBAQUAA4ICDwAwggIKAoICAQCafWt9J8F2Ki6u
'' SIG '' 49U0/8wrbe78VPggo/uwZIn0vwdoFyhlOzlfUl0SRj9c
'' SIG '' hbOaeo6bGIuHGMxeegFdABJphI1fME9pbz1OQYTd8Fd9
'' SIG '' B6mDyGBI+T91l39JFw/X741H9RgLVxK4ifMOwCzWlRJv
'' SIG '' UbOHjwNGbGB2gm1OZAVCUA17++oWnznEIHRQgNyN82LX
'' SIG '' 819rzsMfO7gzmgrsijkWYofXN803/kywuUGC8oVTAZw1
'' SIG '' xBwzq72sPdg0siKqXYEVqbn86gxctXoFY5KF2YW/vaWf
'' SIG '' YXlMzV014TqF83sYemMwC+H5QVpvgXNYUMhEnpxLwSc5
'' SIG '' 1ftubt4e+444DFGOOPll0OLvanXQ3v1OUngGikb74m5o
'' SIG '' uM+0EaS72bJWtAj4jlBs9NA6ObH5AtBMJbEs3zN/vAPa
'' SIG '' 7MhVToFg1T87ffDiT9hKGhDqvBhPRgqDdou/+AthQsH3
'' SIG '' 9QUgkyVmTtVnK9jLXiROlMRlfooQPJzedWDyg9nWBqHs
'' SIG '' K170cwv9R6FHkr5WX9Jn/RhxLb75GyVUUaOjwX9Jnebf
'' SIG '' O1W9ZjP3yKdXsqcmsZl5IKXAcLspbDqtpElTiecAT6Gh
'' SIG '' LLCZHjHCpxLrrvvlCnQx5UtA7bGIzdEJzrnL03UrHb4c
'' SIG '' yjkoyRd11aq/X9gveOS10+a8SiB1CBAwXDWFOgSgwx+q
'' SIG '' 36SjjgkopQIDAQABo4IBRjCCAUIwDgYDVR0PAQH/BAQD
'' SIG '' AgGGMBAGCSsGAQQBgjcVAQQDAgEAMB0GA1UdDgQWBBQe
'' SIG '' gt8O14yz1wI0gw7aq61lua+47DAZBgkrBgEEAYI3FAIE
'' SIG '' DB4KAFMAdQBiAEMAQTAPBgNVHRMBAf8EBTADAQH/MB8G
'' SIG '' A1UdIwQYMBaAFNX2VsuP6KJcYmjRPZSQW9fOmhjEMFYG
'' SIG '' A1UdHwRPME0wS6BJoEeGRWh0dHA6Ly9jcmwubWljcm9z
'' SIG '' b2Z0LmNvbS9wa2kvY3JsL3Byb2R1Y3RzL01pY1Jvb0Nl
'' SIG '' ckF1dF8yMDEwLTA2LTIzLmNybDBaBggrBgEFBQcBAQRO
'' SIG '' MEwwSgYIKwYBBQUHMAKGPmh0dHA6Ly93d3cubWljcm9z
'' SIG '' b2Z0LmNvbS9wa2kvY2VydHMvTWljUm9vQ2VyQXV0XzIw
'' SIG '' MTAtMDYtMjMuY3J0MA0GCSqGSIb3DQEBDAUAA4ICAQBD
'' SIG '' X/jfP7vplIw7XPW7aAOdkQXNF1Q0gTEATKsbueoVxwcL
'' SIG '' nLVFrNVwagwzCBQh7vXOmP1BfkzfBCII57owKSmJhz+H
'' SIG '' +BDNwEUppc66ReaMzicdAQORVL9Y5qXX/9mW6qbwsZcb
'' SIG '' /xtUeCo60ppqjx87OooMN2+0U24+wcSEvHziJMGFkIQd
'' SIG '' ny45YPtx0qwxjxSIaSCVlWpjCEe2u9jhqJ43X+Oa7KcK
'' SIG '' iB7sp2VOGr8va7gf0YYW8JvnzG/ATHnCGk5pKIcfxGWe
'' SIG '' RjVnDeqE2FtxtgTNwd2M51pJfbeLIT+tHzLnvtpLHRxl
'' SIG '' khPBFU3UphlHY9I61HOOpRlRSSEhd/zMXMZ5TXj9Socq
'' SIG '' /mc0+BLbPyO5rn6Wi5y2pczEdsyLoRjgFlrMHrG47Rc5
'' SIG '' FVBYA0dklvdNyNFypWzxAOqvHqRxifa6MYfOZ7BCnATV
'' SIG '' MOEnKevCgqkqRQWiosldbJHfpfFOdFjXjzG/Qc89DnwE
'' SIG '' mpfL+bEBvg1tNZDfiPkSlCGzOSOdMCY4h8pkBTQ7G6Gx
'' SIG '' cfSPeZghBD1O31Gd1U/xzlFW5Jl+5bSAv3kALuRjvH7v
'' SIG '' nHhEzMm726MVDOHWDQvj86KFMX5gtA7ikcAdtW1/fmnL
'' SIG '' iAZMSJuBHdztfcNVS6AO1DTlLie8+jUNlv/qu3J3zj5d
'' SIG '' kFS+KpYAm5VE9r5kKZZVdzCCByAwggUIoAMCAQICEzMA
'' SIG '' AAEibAYzo9FStt0AAAAAASIwDQYJKoZIhvcNAQEMBQAw
'' SIG '' XzELMAkGA1UEBhMCVVMxHjAcBgNVBAoTFU1pY3Jvc29m
'' SIG '' dCBDb3Jwb3JhdGlvbjEwMC4GA1UEAxMnTWljcm9zb2Z0
'' SIG '' IFdpbmRvd3MgQ29kZSBTaWduaW5nIFBDQSAyMDI0MB4X
'' SIG '' DTI2MDMwNTE5NTgyNFoXDTI3MDMwMzE5NTgyNFowdDEL
'' SIG '' MAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hpbmd0b24x
'' SIG '' EDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jv
'' SIG '' c29mdCBDb3Jwb3JhdGlvbjEeMBwGA1UEAxMVTWljcm9z
'' SIG '' b2Z0IENvcnBvcmF0aW9uMIICIjANBgkqhkiG9w0BAQEF
'' SIG '' AAOCAg8AMIICCgKCAgEAnhZbtyCbTJtA3AlBeRCh1Cof
'' SIG '' y9OmtScr8V9mlWmqcgAccAyDcMZkktDEeTm6r1+EyoWF
'' SIG '' 9iHO/hzYTY8WYO1CVEzGpkQ3Jp0t0B2DnqKrIL3i9Zhk
'' SIG '' LLwalkThItrQXvD68Ca2HeLXn5XfNZGkNXJ287lLqLt3
'' SIG '' 7gBzbnSZwAluUqj5mRxeeuSI+48DHiT8VOSR7DwLP2Nd
'' SIG '' Wlj8SPOZFRFHnI3zjKSMeaE15zYvVJ8OwUr/0kq135Mg
'' SIG '' MhcqrvjzfcpiFi5jgD2gJyfkMRkWfQ+4ycuH2StEcTtR
'' SIG '' pT02o4fcYG8+0g0ngu9M/EaPJoDtyJqwg7+CnSc7U+XZ
'' SIG '' wonlVyzEsQqlopHys55qAmgKhubJHcpS+QhYvE0FSgEm
'' SIG '' 9kEdDI0tX6l9BaTpIIm7u/pthD846d+kpIGdU11XwDt4
'' SIG '' +QY0WU/1V2lktGZPnjZ/P0kH/FPy0UaZ7iV4ZDllQTSB
'' SIG '' quXsOhLCiEJuQ7Xq+TU0iifIFJaosAymdR7mkxFp9T5o
'' SIG '' DdGGBfWr/Hw03lWxD0HtOMr+O6PJWKZXRTNAfZFjnJCH
'' SIG '' NFPoVzQv/qZw1VIdn4zfibTGiyk0znIlzNhdLbdwm3Sj
'' SIG '' vnAppQs0roTfWnkNphhJ0GN791d1tebmlKWBC02Dk3k8
'' SIG '' A1ZGCVwmSv8zUV8VN/K0Pi8MSznkVTbxGIdibNJ7l9EC
'' SIG '' AwEAAaOCAb4wggG6MA4GA1UdDwEB/wQEAwIHgDAfBgNV
'' SIG '' HSUEGDAWBgorBgEEAYI3PQYBBggrBgEFBQcDAzAMBgNV
'' SIG '' HRMBAf8EAjAAMB0GA1UdDgQWBBSfMrW3QLbYu4n2imys
'' SIG '' bT8G75SYkjBUBgNVHREETTBLpEkwRzEtMCsGA1UECxMk
'' SIG '' TWljcm9zb2Z0IElyZWxhbmQgT3BlcmF0aW9ucyBMaW1p
'' SIG '' dGVkMRYwFAYDVQQFEw0yMzA4NjUrNTA2OTY1MB8GA1Ud
'' SIG '' IwQYMBaAFB6C3w7XjLPXAjSDDtqrrWW5r7jsMGoGA1Ud
'' SIG '' HwRjMGEwX6BdoFuGWWh0dHA6Ly93d3cubWljcm9zb2Z0
'' SIG '' LmNvbS9wa2lvcHMvY3JsL01pY3Jvc29mdCUyMFdpbmRv
'' SIG '' d3MlMjBDb2RlJTIwU2lnbmluZyUyMFBDQSUyMDIwMjQu
'' SIG '' Y3JsMHcGCCsGAQUFBwEBBGswaTBnBggrBgEFBQcwAoZb
'' SIG '' aHR0cDovL3d3dy5taWNyb3NvZnQuY29tL3BraW9wcy9j
'' SIG '' ZXJ0cy9NaWNyb3NvZnQlMjBXaW5kb3dzJTIwQ29kZSUy
'' SIG '' MFNpZ25pbmclMjBQQ0ElMjAyMDI0LmNydDANBgkqhkiG
'' SIG '' 9w0BAQwFAAOCAgEAmFhSMo035OTrzq8QPKAEto20uvz9
'' SIG '' Awyy4qmbMsunWPb34nfj9rmsLsoHqFcJLxqjDtFA1rrq
'' SIG '' bMvFUP+RcPhl38e5/QH76FYN9Kx5vPN7IlkPfxmmsgod
'' SIG '' tfZW3mq5Uc4sqk2aM+0obwNt30aCrNyPS5V1ljh9XeQn
'' SIG '' hbbsl9A+KEQVNaUEvoow0r/OPGYi8Ko4oEO1wWmIjzVU
'' SIG '' CPMTJJFXiHOgee+a1bMaixea0BTLl2YcFPgVxG1WuLZl
'' SIG '' QM2PYHj913Tj/i/zsFkFfN2eqaE/0VukDKpDaYH+z3N6
'' SIG '' Ehihk6a99gMByLrcJlmhGo/GrMg1IxQAcyQRugB/KboE
'' SIG '' 3+ONK+tbjZcOpg16aXzmVcrh7h/d7jc2iDb7lv2P8hGE
'' SIG '' g3U78ukp+RsFqxyjQNt1EdfAG7uwdrjng4Yk6uvaHj5i
'' SIG '' hAD44xzE0Aa2VF/lQcL/r+zCQa/ANLOM4PwGPgPy5jeb
'' SIG '' 3kKXAI04/R/tpihEKG0U1BygQ1tU9X12EG9SXVkFwyvS
'' SIG '' J+i8fBGljhMWJLQHHhn88QvTaAo8QVG/G2ukDkFzWqq8
'' SIG '' 0JQ8xsKsS7IgpTfh+oefKQXxRdjqEmi5YKYodFkX6e7E
'' SIG '' xnXbKemo2wAF+1UiP1t9qNhuymgyHNY4qJOuAZwUaHsL
'' SIG '' SpzZtzctLpZieiICGQOQzgMU/bT7RLTYcB5obIcxghs2
'' SIG '' MIIbMgIBATB2MF8xCzAJBgNVBAYTAlVTMR4wHAYDVQQK
'' SIG '' ExVNaWNyb3NvZnQgQ29ycG9yYXRpb24xMDAuBgNVBAMT
'' SIG '' J01pY3Jvc29mdCBXaW5kb3dzIENvZGUgU2lnbmluZyBQ
'' SIG '' Q0EgMjAyNAITMwAAASJsBjOj0VK23QAAAAABIjANBglg
'' SIG '' hkgBZQMEAgEFAKCB+jAZBgkqhkiG9w0BCQMxDAYKKwYB
'' SIG '' BAGCNwIBBDAvBgkqhkiG9w0BCQQxIgQgPx5Ydb0eocKG
'' SIG '' uSqV7yII1JQhIeeOjapMIdMo3bllOXwwUAYKKwYBBAGC
'' SIG '' NwoDHDFCDEA5NzREQTU1MUE5NjRFRDlGN0IzMkRBQ0FF
'' SIG '' NDFBODVENkFFRDY2MzQ1MzhCM0IzRjBBMDRFNEY2OTFC
'' SIG '' MEM1QTI0MFoGCisGAQQBgjcCAQwxTDBKoCSAIgBNAGkA
'' SIG '' YwByAG8AcwBvAGYAdAAgAFcAaQBuAGQAbwB3AHOhIoAg
'' SIG '' aHR0cDovL3d3dy5taWNyb3NvZnQuY29tL3dpbmRvd3Mw
'' SIG '' DQYJKoZIhvcNAQEBBQAEggIAQiqDJdRkU5Fi/SqK0Sl1
'' SIG '' kuXH+QemfkfKx32HJkCk6YMlb0kwNSlYY7jZT2pyro3W
'' SIG '' pk2eQUaKlXxYmvC6BMJHzLrCC54RVwy2yzBf1qWcwULf
'' SIG '' CfBK0CgbbBM0v6S9Aok7BpNSGdo/ogUtHEMO2LNyLMIo
'' SIG '' NQLSCfTHrrAs6/VUGRr4jiaq8FoURjbH0AYQL8PhACZd
'' SIG '' Nqlfxx6P8Pwu5SBK5mj3y3RVeglyKklnSdln7tRmvxgg
'' SIG '' mxet4VKKG8TsDSGmzBTvMruCRU9o4I8DsBFcee9zCKmV
'' SIG '' qC8F1n1prpuw5YEYL2Egk41H6xGsnXlb3yuCmXo94HXd
'' SIG '' jE11TiurVem+qWdX5QQ2QlfByMZHW8bMFe+QCZze8QVV
'' SIG '' dmaj2/F23LzC5OmR6Hki4ZEnCUQiycCVmSdoH3up5hCV
'' SIG '' xDv2oWAD0f25w4CvZTS8+P2oz8N2IR418yOcWFeO1w6X
'' SIG '' qHH9ngntE7+GqI/pHeXGbT8NeXitIOdElFCldyaZjosy
'' SIG '' peZMV00B+y5MHHdoTibIcuGhA+OqaWO0G+6zV2uJpIbz
'' SIG '' rrtRVWtRRJ3hsupFk+qWYJLiKzEbYi/T25WTeEGqTnDr
'' SIG '' XTqNnmg0agnyPN3Epz7QSd1S65a+ECxwA4IZmN+kzxgX
'' SIG '' 51+FU+kw+HddKmfSPmfbdb5Obfny34DAY/08u9349MZL
'' SIG '' 98KhgheUMIIXkAYKKwYBBAGCNwMDATGCF4Awghd8Bgkq
'' SIG '' hkiG9w0BBwKgghdtMIIXaQIBAzEPMA0GCWCGSAFlAwQC
'' SIG '' AQUAMIIBUgYLKoZIhvcNAQkQAQSgggFBBIIBPTCCATkC
'' SIG '' AQEGCisGAQQBhFkKAwEwMTANBglghkgBZQMEAgEFAAQg
'' SIG '' eVJZRIKSDDUm/+9miUELwUzwNSBlyj3CM1tuBZe7X/8C
'' SIG '' BmqElZ9uJhgTMjAyNjA5MTIxNzA4NDEuNDI2WjAEgAIB
'' SIG '' 9KCB0aSBzjCByzELMAkGA1UEBhMCVVMxEzARBgNVBAgT
'' SIG '' Cldhc2hpbmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAc
'' SIG '' BgNVBAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjElMCMG
'' SIG '' A1UECxMcTWljcm9zb2Z0IEFtZXJpY2EgT3BlcmF0aW9u
'' SIG '' czEnMCUGA1UECxMeblNoaWVsZCBUU1MgRVNOOkEwMDAt
'' SIG '' MDVFMC1EOTQ3MSUwIwYDVQQDExxNaWNyb3NvZnQgVGlt
'' SIG '' ZS1TdGFtcCBTZXJ2aWNloIIR6jCCByAwggUIoAMCAQIC
'' SIG '' EzMAAAIruwBQ/007mqEAAQAAAiswDQYJKoZIhvcNAQEL
'' SIG '' BQAwfDELMAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hp
'' SIG '' bmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoT
'' SIG '' FU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEmMCQGA1UEAxMd
'' SIG '' TWljcm9zb2Z0IFRpbWUtU3RhbXAgUENBIDIwMTAwHhcN
'' SIG '' MjYwMjE5MTk0MDExWhcNMjcwNTE3MTk0MDExWjCByzEL
'' SIG '' MAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hpbmd0b24x
'' SIG '' EDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jv
'' SIG '' c29mdCBDb3Jwb3JhdGlvbjElMCMGA1UECxMcTWljcm9z
'' SIG '' b2Z0IEFtZXJpY2EgT3BlcmF0aW9uczEnMCUGA1UECxMe
'' SIG '' blNoaWVsZCBUU1MgRVNOOkEwMDAtMDVFMC1EOTQ3MSUw
'' SIG '' IwYDVQQDExxNaWNyb3NvZnQgVGltZS1TdGFtcCBTZXJ2
'' SIG '' aWNlMIICIjANBgkqhkiG9w0BAQEFAAOCAg8AMIICCgKC
'' SIG '' AgEAl95oujg97MlKkJuEKoJKyj23LCv0Md32HLS/PlTN
'' SIG '' bjmN26KIuRscGrk4EH+iRRyE06MUu4I6ipSvDhS8y+lE
'' SIG '' 5dI8RCubeg7jnICV3b7rYpqE5TktAt5MiE1wQF6I/4Ke
'' SIG '' oUUfc+lkYqdSrZIpW93SVwo0Kk/T9grro6/lc/K/mfow
'' SIG '' 5dPY4v4nP+Bt+K95lcI7P/xp8fT7t9VfK1xYnDYgM8ab
'' SIG '' m2sKW3fKan85Vk9r5xt5BfZejIkRG7yd1xy1MB0LIdLf
'' SIG '' 060hcf7P8gqqSVmCeqApRu9Lb7BR9GkT/MAeHD/whWti
'' SIG '' C75NuotznCQZfqaiox00gcvZr8EzxA5Z83KNDbfEeqUj
'' SIG '' 012YAbLHB4aCnwtFkJjs2NpHl2wJkU3GTMl8+b/wCW5q
'' SIG '' CNMtOwWs77eTZF3XRvUxK0FsLbBciCqxJQ4Fnx3gqE7t
'' SIG '' cLtnIg93Su9s93GtoM6BA8U9o/QVyFCmok803UD0bADG
'' SIG '' jt3VNM2hsDDJcLUicg4deGBIGaFLub0vDLoDKnazY6Yc
'' SIG '' i+ucioY6QFm4WJCBzv9LmY7vebT/M2TalyEYeLXX1hyT
'' SIG '' wE5/a/nMZMrodsdFS3X8dZZivV9zYx9DbYALOSQf8DpZ
'' SIG '' MrrncZhU31lckay9+4rKTmfGjwBYL8kenDU5BqZBaN+S
'' SIG '' UY3IjZmYlOKk/VLcvleYLnRZNY8CAwEAAaOCAUkwggFF
'' SIG '' MB0GA1UdDgQWBBQ+Fo7kE1CW7W3d45r2ZLtBWdnlNjAf
'' SIG '' BgNVHSMEGDAWgBSfpxVdAF5iXYP05dJlpxtTNRnpcjBf
'' SIG '' BgNVHR8EWDBWMFSgUqBQhk5odHRwOi8vd3d3Lm1pY3Jv
'' SIG '' c29mdC5jb20vcGtpb3BzL2NybC9NaWNyb3NvZnQlMjBU
'' SIG '' aW1lLVN0YW1wJTIwUENBJTIwMjAxMCgxKS5jcmwwbAYI
'' SIG '' KwYBBQUHAQEEYDBeMFwGCCsGAQUFBzAChlBodHRwOi8v
'' SIG '' d3d3Lm1pY3Jvc29mdC5jb20vcGtpb3BzL2NlcnRzL01p
'' SIG '' Y3Jvc29mdCUyMFRpbWUtU3RhbXAlMjBQQ0ElMjAyMDEw
'' SIG '' KDEpLmNydDAMBgNVHRMBAf8EAjAAMBYGA1UdJQEB/wQM
'' SIG '' MAoGCCsGAQUFBwMIMA4GA1UdDwEB/wQEAwIHgDANBgkq
'' SIG '' hkiG9w0BAQsFAAOCAgEAzvwirHIhDPJK9X6h+E5X0+uh
'' SIG '' DaE48V8PNdKchKtD3a4C8H4E98ftYM+wkB7VHXr6jEOa
'' SIG '' h8gy4ZuqU/ddQmJBjfuoPjFO3zGE6+nd0sYnicASKFpH
'' SIG '' 0eIO0orRszClOOuShGHo33XaFIKLwv8XEaWgCzuad/wN
'' SIG '' uPAcoSYjLbQUDQ7bE/x2ghcERQlEW8v3/HNZJMvBfMZA
'' SIG '' lxc/vzLWeXdZVhY8DiNoHmR1qvV4oQzoHnuZ0tpKKOVe
'' SIG '' p/FxtttFE3r1X/qYJqSB+9Vyg1SGExhmSbOsj5Xydml6
'' SIG '' sNTBODUeqJDbGNz9TN9R+gzGEXyRjQTXqefeZFxod2Mw
'' SIG '' N3AosoPo5iefIf307454CKblBXzg6Q4xcdInNWKCwDcY
'' SIG '' Qhd0YUvamDOyuNDRISrIWLmgJCBtlwSmIoN6/9P29LI7
'' SIG '' 4wcLOeQGKJzJtwPKnF/+pPVX3NJr/XbaJx7lhnwNm/qh
'' SIG '' NqqQp4cxm3Qx6u4jkmRMNNZzbqQDH9XONZPSKE0Ns94s
'' SIG '' OsOGWaCzsoOEyjG6dZK6U+La4qf8t9Ar+ZIcqggzaml0
'' SIG '' KQZDmDjfC4LaEN2plTl+4seY3a58f71MU1EooF761nS+
'' SIG '' 1JPJKZktM7aNk6Mu2k+aAcwk734/YifwTfxNb4RQZISQ
'' SIG '' r2ez1b7DEp005pMdhWpdpVZM7bgCOOHw/7siyXWjEEsw
'' SIG '' ggdxMIIFWaADAgECAhMzAAAAFcXna54Cm0mZAAAAAAAV
'' SIG '' MA0GCSqGSIb3DQEBCwUAMIGIMQswCQYDVQQGEwJVUzET
'' SIG '' MBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UEBxMHUmVk
'' SIG '' bW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBvcmF0
'' SIG '' aW9uMTIwMAYDVQQDEylNaWNyb3NvZnQgUm9vdCBDZXJ0
'' SIG '' aWZpY2F0ZSBBdXRob3JpdHkgMjAxMDAeFw0yMTA5MzAx
'' SIG '' ODIyMjVaFw0zMDA5MzAxODMyMjVaMHwxCzAJBgNVBAYT
'' SIG '' AlVTMRMwEQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQH
'' SIG '' EwdSZWRtb25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29y
'' SIG '' cG9yYXRpb24xJjAkBgNVBAMTHU1pY3Jvc29mdCBUaW1l
'' SIG '' LVN0YW1wIFBDQSAyMDEwMIICIjANBgkqhkiG9w0BAQEF
'' SIG '' AAOCAg8AMIICCgKCAgEA5OGmTOe0ciELeaLL1yR5vQ7V
'' SIG '' gtP97pwHB9KpbE51yMo1V/YBf2xK4OK9uT4XYDP/XE/H
'' SIG '' ZveVU3Fa4n5KWv64NmeFRiMMtY0Tz3cywBAY6GB9alKD
'' SIG '' RLemjkZrBxTzxXb1hlDcwUTIcVxRMTegCjhuje3XD9gm
'' SIG '' U3w5YQJ6xKr9cmmvHaus9ja+NSZk2pg7uhp7M62AW36M
'' SIG '' EBydUv626GIl3GoPz130/o5Tz9bshVZN7928jaTjkY+y
'' SIG '' OSxRnOlwaQ3KNi1wjjHINSi947SHJMPgyY9+tVSP3PoF
'' SIG '' VZhtaDuaRr3tpK56KTesy+uDRedGbsoy1cCGMFxPLOJi
'' SIG '' ss254o2I5JasAUq7vnGpF1tnYN74kpEeHT39IM9zfUGa
'' SIG '' RnXNxF803RKJ1v2lIH1+/NmeRd+2ci/bfV+Autuqfjbs
'' SIG '' Nkz2K26oElHovwUDo9Fzpk03dJQcNIIP8BDyt0cY7afo
'' SIG '' mXw/TNuvXsLz1dhzPUNOwTM5TI4CvEJoLhDqhFFG4tG9
'' SIG '' ahhaYQFzymeiXtcodgLiMxhy16cg8ML6EgrXY28MyTZk
'' SIG '' i1ugpoMhXV8wdJGUlNi5UPkLiWHzNgY1GIRH29wb0f2y
'' SIG '' 1BzFa/ZcUlFdEtsluq9QBXpsxREdcu+N+VLEhReTwDwV
'' SIG '' 2xo3xwgVGD94q0W29R6HXtqPnhZyacaue7e3PmriLq0C
'' SIG '' AwEAAaOCAd0wggHZMBIGCSsGAQQBgjcVAQQFAgMBAAEw
'' SIG '' IwYJKwYBBAGCNxUCBBYEFCqnUv5kxJq+gpE8RjUpzxD/
'' SIG '' LwTuMB0GA1UdDgQWBBSfpxVdAF5iXYP05dJlpxtTNRnp
'' SIG '' cjBcBgNVHSAEVTBTMFEGDCsGAQQBgjdMg30BATBBMD8G
'' SIG '' CCsGAQUFBwIBFjNodHRwOi8vd3d3Lm1pY3Jvc29mdC5j
'' SIG '' b20vcGtpb3BzL0RvY3MvUmVwb3NpdG9yeS5odG0wEwYD
'' SIG '' VR0lBAwwCgYIKwYBBQUHAwgwGQYJKwYBBAGCNxQCBAwe
'' SIG '' CgBTAHUAYgBDAEEwCwYDVR0PBAQDAgGGMA8GA1UdEwEB
'' SIG '' /wQFMAMBAf8wHwYDVR0jBBgwFoAU1fZWy4/oolxiaNE9
'' SIG '' lJBb186aGMQwVgYDVR0fBE8wTTBLoEmgR4ZFaHR0cDov
'' SIG '' L2NybC5taWNyb3NvZnQuY29tL3BraS9jcmwvcHJvZHVj
'' SIG '' dHMvTWljUm9vQ2VyQXV0XzIwMTAtMDYtMjMuY3JsMFoG
'' SIG '' CCsGAQUFBwEBBE4wTDBKBggrBgEFBQcwAoY+aHR0cDov
'' SIG '' L3d3dy5taWNyb3NvZnQuY29tL3BraS9jZXJ0cy9NaWNS
'' SIG '' b29DZXJBdXRfMjAxMC0wNi0yMy5jcnQwDQYJKoZIhvcN
'' SIG '' AQELBQADggIBAJ1VffwqreEsH2cBMSRb4Z5yS/ypb+pc
'' SIG '' FLY+TkdkeLEGk5c9MTO1OdfCcTY/2mRsfNB1OW27DzHk
'' SIG '' wo/7bNGhlBgi7ulmZzpTTd2YurYeeNg2LpypglYAA7AF
'' SIG '' vonoaeC6Ce5732pvvinLbtg/SHUB2RjebYIM9W0jVOR4
'' SIG '' U3UkV7ndn/OOPcbzaN9l9qRWqveVtihVJ9AkvUCgvxm2
'' SIG '' EhIRXT0n4ECWOKz3+SmJw7wXsFSFQrP8DJ6LGYnn8Atq
'' SIG '' gcKBGUIZUnWKNsIdw2FzLixre24/LAl4FOmRsqlb30mj
'' SIG '' dAy87JGA0j3mSj5mO0+7hvoyGtmW9I/2kQH2zsZ0/fZM
'' SIG '' cm8Qq3UwxTSwethQ/gpY3UA8x1RtnWN0SCyxTkctwRQE
'' SIG '' cb9k+SS+c23Kjgm9swFXSVRk2XPXfx5bRAGOWhmRaw2f
'' SIG '' pCjcZxkoJLo4S5pu+yFUa2pFEUep8beuyOiJXk+d0tBM
'' SIG '' drVXVAmxaQFEfnyhYWxz/gq77EFmPWn9y8FBSX5+k77L
'' SIG '' +DvktxW/tM4+pTFRhLy/AsGConsXHRWJjXD+57XQKBqJ
'' SIG '' C4822rpM+Zv/Cuk0+CQ1ZyvgDbjmjJnW4SLq8CdCPSWU
'' SIG '' 5nR0W2rRnj7tfqAxM328y+l7vzhwRNGQ8cirOoo6CGJ/
'' SIG '' 2XBjU02N7oJtpQUQwXEGahC0HVUzWLOhcGbyoYIDTTCC
'' SIG '' AjUCAQEwgfmhgdGkgc4wgcsxCzAJBgNVBAYTAlVTMRMw
'' SIG '' EQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQHEwdSZWRt
'' SIG '' b25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29ycG9yYXRp
'' SIG '' b24xJTAjBgNVBAsTHE1pY3Jvc29mdCBBbWVyaWNhIE9w
'' SIG '' ZXJhdGlvbnMxJzAlBgNVBAsTHm5TaGllbGQgVFNTIEVT
'' SIG '' TjpBMDAwLTA1RTAtRDk0NzElMCMGA1UEAxMcTWljcm9z
'' SIG '' b2Z0IFRpbWUtU3RhbXAgU2VydmljZaIjCgEBMAcGBSsO
'' SIG '' AwIaAxUACaw/dMpB6aP9ABm+5ZsL7ArakTmggYMwgYCk
'' SIG '' fjB8MQswCQYDVQQGEwJVUzETMBEGA1UECBMKV2FzaGlu
'' SIG '' Z3RvbjEQMA4GA1UEBxMHUmVkbW9uZDEeMBwGA1UEChMV
'' SIG '' TWljcm9zb2Z0IENvcnBvcmF0aW9uMSYwJAYDVQQDEx1N
'' SIG '' aWNyb3NvZnQgVGltZS1TdGFtcCBQQ0EgMjAxMDANBgkq
'' SIG '' hkiG9w0BAQsFAAIFAO5QBY8wIhgPMjAyNjA5MTIxNzA4
'' SIG '' MzFaGA8yMDI2MDkxMzE3MDgzMVowdDA6BgorBgEEAYRZ
'' SIG '' CgQBMSwwKjAKAgUA7lAFjwIBADAHAgEAAgIgJDAHAgEA
'' SIG '' AgISLTAKAgUA7lFXDwIBADA2BgorBgEEAYRZCgQCMSgw
'' SIG '' JjAMBgorBgEEAYRZCgMCoAowCAIBAAIDB6EgoQowCAIB
'' SIG '' AAIDAYagMA0GCSqGSIb3DQEBCwUAA4IBAQAKVXXwihBU
'' SIG '' PixK0KR+GqgjTGkhf57IgFFDgKX1VcQT41l7L8y9sOpK
'' SIG '' l+k1Rg3zE/ylvLTJQ2u9hR7WgQZ+p/ObCTOvcqGpEe7v
'' SIG '' PPK0rhzoLjNPnl3X3SFYifGGJ1rV9O8ipF46RC4nMlZU
'' SIG '' RH1oWY5v8PEJdpkRiM0MuDcEq/3Nzvs8PdK0tLLn89ES
'' SIG '' KOmc7IpDnLILIiA5xE3ekPAxkmvUlAhBv8I4kk9SpWva
'' SIG '' 6u2IEsdlr3CGJyeBUaWx0BYktR1xpO7piqiEH186Gq61
'' SIG '' zvnmTEU14HU5rc0qTRwig1kbO8+FCv+uoLA28z2BVEio
'' SIG '' Swa9513bDPKsH8eiNSGJ0vvUMYIEDTCCBAkCAQEwgZMw
'' SIG '' fDELMAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hpbmd0
'' SIG '' b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoTFU1p
'' SIG '' Y3Jvc29mdCBDb3Jwb3JhdGlvbjEmMCQGA1UEAxMdTWlj
'' SIG '' cm9zb2Z0IFRpbWUtU3RhbXAgUENBIDIwMTACEzMAAAIr
'' SIG '' uwBQ/007mqEAAQAAAiswDQYJYIZIAWUDBAIBBQCgggFK
'' SIG '' MBoGCSqGSIb3DQEJAzENBgsqhkiG9w0BCRABBDAvBgkq
'' SIG '' hkiG9w0BCQQxIgQghENTytPSKCCHJZm5RSHIf3h9LVHS
'' SIG '' cZdUq5PvnC7R2+EwgfoGCyqGSIb3DQEJEAIvMYHqMIHn
'' SIG '' MIHkMIG9BCByDiP0P5BX7WAPjNjmPtQcd2owQ+v1gwLT
'' SIG '' 09rxZL9uUjCBmDCBgKR+MHwxCzAJBgNVBAYTAlVTMRMw
'' SIG '' EQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQHEwdSZWRt
'' SIG '' b25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29ycG9yYXRp
'' SIG '' b24xJjAkBgNVBAMTHU1pY3Jvc29mdCBUaW1lLVN0YW1w
'' SIG '' IFBDQSAyMDEwAhMzAAACK7sAUP9NO5qhAAEAAAIrMCIE
'' SIG '' IN5/R9fGeBVo3mHgG3hgqtP4yRKLzY76JUL5gHnlZf8f
'' SIG '' MA0GCSqGSIb3DQEBCwUABIICAAxgmRhZlp0QklHk/U4a
'' SIG '' Q7gWo+jzkvE8S7s8txu6Nko4r8JDYvTVQ64SMLm9jss4
'' SIG '' LxcyGXfcbtlgbeBS00/SAeDcnz7xm9RXsd0vfDJMR9XW
'' SIG '' k5QjCAwyiIVQC/PwvCtz64EC/DQzh8sCYfWELzl0UkdI
'' SIG '' esaemVDPlYT2CqFqhgEZRMybw48X+jyxskhKmy4vqniD
'' SIG '' O7o2EdwaijCjyq2RiTR66JNgdQ64pOTGWNnQwzK8WY+r
'' SIG '' fUYjgPGHi3bN7prQtMsMeJN/5CrnFu6wenedOMOP9HOB
'' SIG '' nI+CDjfE5kC133kd+NP3Xq3hAb0gmKICL+PfCVz4r507
'' SIG '' 15XG6+0kCIPDaOGsSdjPzaQF/RmUXsGy0XOnCN0AtKRc
'' SIG '' JNz/MNIsGllIGjDNyGOHm5vbBpDLoxBlCx1nIuVGFUEU
'' SIG '' UGjapWFArrL8AUO0JX0B5D0LRx6F3QJsFl7x+wrppzFG
'' SIG '' 5BDtk3qxhdZYHdDvgWyw/fQyoIugMPjoHuf8zotVuPVU
'' SIG '' ThxKo5dXaaYi1OOpZdwmxD67oML+Q1l1UtbtaQ24Gcpm
'' SIG '' r6yITV5zkZZAhqsMsE02+APeVmCk7idlQK/lfpLc2IWb
'' SIG '' gNX1Od5FNlZuDyj6k9kJaDjGEvg8tg4YNGzRKflW7BYp
'' SIG '' 3mySetqwQbplKsV5VspWifkQXiepYreckWX1eCsCPfRR
'' SIG '' U9Ry
'' SIG '' End signature block
