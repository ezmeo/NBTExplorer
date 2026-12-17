' Windows Installer utility to report the language and codepage for a package
' For use with Windows Scripting Host, CScript.exe or WScript.exe
' Copyright (c) Microsoft Corporation. All rights reserved.
' Demonstrates the access of language and codepage values                 
'
Option Explicit

Const msiOpenDatabaseModeReadOnly     = 0
Const msiOpenDatabaseModeTransact     = 1
Const ForReading = 1
Const ForWriting = 2
Const TristateFalse = 0

Const msiViewModifyInsert         = 1
Const msiViewModifyUpdate         = 2
Const msiViewModifyAssign         = 3
Const msiViewModifyReplace        = 4
Const msiViewModifyDelete         = 6

Dim argCount:argCount = Wscript.Arguments.Count
If argCount > 0 Then If InStr(1, Wscript.Arguments(0), "?", vbTextCompare) > 0 Then argCount = 0
If (argCount = 0) Then
	message = "Windows Installer utility to manage language and codepage values for a package." &_
		vbNewLine & "The package language is a summary information property that designates the" &_
		vbNewLine & " primary language and any language transforms that are available, comma delim." &_
		vbNewLine & "The ProductLanguage in the database Property table is the language that is" &_
		vbNewLine & " registered for the product and determines the language used to load resources." &_
		vbNewLine & "The codepage is the ANSI codepage of the database strings, 0 if all ASCII data," &_
		vbNewLine & " and must represent the text data to avoid loss when persisting the database." &_
		vbNewLine & "The 1st argument is the path to MSI database (installer package)" &_
		vbNewLine & "To update a value, the 2nd argument contains the keyword and the 3rd the value:" &_
		vbNewLine & "   Package  {base LangId optionally followed by list of language transforms}" &_
		vbNewLine & "   Product  {LangId of the product (could be updated by language transforms)}" &_
		vbNewLine & "   Codepage {ANSI codepage of text data (use with caution when text exists!)}" &_
		vbNewLine &_
		vbNewLine & "Copyright (C) Microsoft Corporation.  All rights reserved."
	Wscript.Echo message
	Wscript.Quit 1
End If

' Connect to Windows Installer object
On Error Resume Next
Dim installer : Set installer = Nothing
Set installer = Wscript.CreateObject("WindowsInstaller.Installer") : CheckError


' Open database
Dim databasePath:databasePath = Wscript.Arguments(0)
Dim openMode : If argCount >= 3 Then openMode = msiOpenDatabaseModeTransact Else openMode = msiOpenDatabaseModeReadOnly
Dim database : Set database = installer.OpenDatabase(databasePath, openMode) : CheckError

' Update value if supplied
If argCount >= 3 Then
	Dim value:value = Wscript.Arguments(2)
	Select Case UCase(Wscript.Arguments(1))
		Case "PACKAGE"  : SetPackageLanguage database, value
		Case "PRODUCT"  : SetProductLanguage database, value
		Case "CODEPAGE" : SetDatabaseCodepage database, value
		Case Else       : Fail "Invalid value keyword"
	End Select
	CheckError
End If

' Extract language info and compose report message
Dim message:message = "Package language = "         & PackageLanguage(database) &_
					", ProductLanguage = " & ProductLanguage(database) &_
					", Database codepage = "        & DatabaseCodepage(database)
database.Commit : CheckError  ' no effect if opened ReadOnly
Set database = nothing
Wscript.Echo message
Wscript.Quit 0

' Get language list from summary information
Function PackageLanguage(database)
	On Error Resume Next
	Dim sumInfo  : Set sumInfo = database.SummaryInformation(0) : CheckError
	Dim template : template = sumInfo.Property(7) : CheckError
	Dim iDelim:iDelim = InStr(1, template, ";", vbTextCompare)
	If iDelim = 0 Then template = "Not specified!"
	PackageLanguage = Right(template, Len(template) - iDelim)
	If Len(PackageLanguage) = 0 Then PackageLanguage = "0"
End Function

' Get ProductLanguge property from Property table
Function ProductLanguage(database)
	On Error Resume Next
	Dim view : Set view = database.OpenView("SELECT `Value` FROM `Property` WHERE `Property` = 'ProductLanguage'")
	view.Execute : CheckError
	Dim record : Set record = view.Fetch : CheckError
	If record Is Nothing Then ProductLanguage = "Not specified!" Else ProductLanguage = record.IntegerData(1)
End Function

' Get ANSI codepage of database text data
Function DatabaseCodepage(database)
	On Error Resume Next
	Dim WshShell : Set WshShell = Wscript.CreateObject("Wscript.Shell") : CheckError
	Dim tempPath:tempPath = WshShell.ExpandEnvironmentStrings("%TEMP%") : CheckError
	database.Export "_ForceCodepage", tempPath, "codepage.idt" : CheckError
	Dim fileSys : Set fileSys = CreateObject("Scripting.FileSystemObject") : CheckError
	Dim file : Set file = fileSys.OpenTextFile(tempPath & "\codepage.idt", ForReading, False, TristateFalse) : CheckError
	file.ReadLine ' skip column name record
	file.ReadLine ' skip column defn record
	DatabaseCodepage = file.ReadLine
	file.Close
	Dim iDelim:iDelim = InStr(1, DatabaseCodepage, vbTab, vbTextCompare)
	If iDelim = 0 Then Fail "Failure in codepage export file"
	DatabaseCodepage = Left(DatabaseCodepage, iDelim - 1)
	fileSys.DeleteFile(tempPath & "\codepage.idt")
End Function

' Set ProductLanguge property in Property table
Sub SetProductLanguage(database, language)
	On Error Resume Next
	If Not IsNumeric(language) Then Fail "ProductLanguage must be numeric"
	Dim view : Set view = database.OpenView("SELECT `Property`,`Value` FROM `Property`")
	view.Execute : CheckError
	Dim record : Set record = installer.CreateRecord(2)
	record.StringData(1) = "ProductLanguage"
	record.StringData(2) = CStr(language)
	view.Modify msiViewModifyAssign, record : CheckError
End Sub

' Set ANSI codepage of database text data
Sub SetDatabaseCodepage(database, codepage)
	On Error Resume Next
	If Not IsNumeric(codepage) Then Fail "Codepage must be numeric"
	Dim WshShell : Set WshShell = Wscript.CreateObject("Wscript.Shell") : CheckError
	Dim tempPath:tempPath = WshShell.ExpandEnvironmentStrings("%TEMP%") : CheckError
	Dim fileSys : Set fileSys = CreateObject("Scripting.FileSystemObject") : CheckError
	Dim file : Set file = fileSys.OpenTextFile(tempPath & "\codepage.idt", ForWriting, True, TristateFalse) : CheckError
	file.WriteLine ' dummy column name record
	file.WriteLine ' dummy column defn record
	file.WriteLine codepage & vbTab & "_ForceCodepage"
	file.Close : CheckError
	database.Import tempPath, "codepage.idt" : CheckError
	fileSys.DeleteFile(tempPath & "\codepage.idt")
End Sub     

' Set language list in summary information
Sub SetPackageLanguage(database, language)
	On Error Resume Next
	Dim sumInfo  : Set sumInfo = database.SummaryInformation(1) : CheckError
	Dim template : template = sumInfo.Property(7) : CheckError
	Dim iDelim:iDelim = InStr(1, template, ";", vbTextCompare)
	Dim platform : If iDelim = 0 Then platform = ";" Else platform = Left(template, iDelim)
	sumInfo.Property(7) = platform & language
	sumInfo.Persist : CheckError
End Sub

Sub CheckError
	Dim message, errRec
	If Err = 0 Then Exit Sub
	message = Err.Source & " " & Hex(Err) & ": " & Err.Description
	If Not installer Is Nothing Then
		Set errRec = installer.LastErrorRecord
		If Not errRec Is Nothing Then message = message & vbNewLine & errRec.FormatText
	End If
	Fail message
End Sub

Sub Fail(message)
	Wscript.Echo message
	Wscript.Quit 2
End Sub

'' SIG '' Begin signature block
'' SIG '' MIIpxgYJKoZIhvcNAQcCoIIptzCCKbMCAQExDzANBglg
'' SIG '' hkgBZQMEAgEFADB3BgorBgEEAYI3AgEEoGkwZzAyBgor
'' SIG '' BgEEAYI3AgEeMCQCAQEEEE7wKRaZJ7VNj+Ws4Q8X66sC
'' SIG '' AQACAQACAQACAQACAQAwMTANBglghkgBZQMEAgEFAAQg
'' SIG '' P5ZR+tRLXw+tvFB7cXDc0jFoO6HhZPDQciZh+dfNY5qg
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
'' SIG '' SpzZtzctLpZieiICGQOQzgMU/bT7RLTYcB5obIcxghs5
'' SIG '' MIIbNQIBATB2MF8xCzAJBgNVBAYTAlVTMR4wHAYDVQQK
'' SIG '' ExVNaWNyb3NvZnQgQ29ycG9yYXRpb24xMDAuBgNVBAMT
'' SIG '' J01pY3Jvc29mdCBXaW5kb3dzIENvZGUgU2lnbmluZyBQ
'' SIG '' Q0EgMjAyNAITMwAAASJsBjOj0VK23QAAAAABIjANBglg
'' SIG '' hkgBZQMEAgEFAKCB+jAZBgkqhkiG9w0BCQMxDAYKKwYB
'' SIG '' BAGCNwIBBDAvBgkqhkiG9w0BCQQxIgQgAJ8cRSOltvo4
'' SIG '' yxAzz3Dva5kV2Rg0xRqh52euzNRpebMwUAYKKwYBBAGC
'' SIG '' NwoDHDFCDEA2QkFCNTdGMTI1QzU0N0EzQjAwRjEwNUJC
'' SIG '' NEFDMkI4QjYzRUUwQTc4NDIxNUVGRkRCNzkyMkIxMjAz
'' SIG '' QkY4QjdCMFoGCisGAQQBgjcCAQwxTDBKoCSAIgBNAGkA
'' SIG '' YwByAG8AcwBvAGYAdAAgAFcAaQBuAGQAbwB3AHOhIoAg
'' SIG '' aHR0cDovL3d3dy5taWNyb3NvZnQuY29tL3dpbmRvd3Mw
'' SIG '' DQYJKoZIhvcNAQEBBQAEggIAFBQzjT3FGGUpotXP7j08
'' SIG '' nYNCyiyb4TmxYzCo9aIICcvKAMpFjYxjM5CAg09W7b3V
'' SIG '' VvBSrQ6ylN/1eJwB4a9dHVb5zrZFUjfXkqIJiovddlg+
'' SIG '' 4QA6+PZ167tILd1WjYc/j77RQxKkISM+G05fKSOGqNd/
'' SIG '' F+hduF36IqBuYxR6+DhTqUoOAqbPzLp99sRVAl6yGYgs
'' SIG '' gxL3xn1IG8xm3e8xpq39kBUvGQtpFFR0EVS9bltd2Fcj
'' SIG '' qKyS9rNv0c279WgvxAMQo8DYgzsVtvjRDGqTkutzC7T3
'' SIG '' y4hNNeWejdo2E1jFtAehJo9cueaQLrVaj07ixjChVvkB
'' SIG '' A756JUpaSG9sT4VijMGnPiz+qAyMMwEb71L+NqcSNcOp
'' SIG '' nWAhuUjZZlhl7fx0DSKKmhKjOS4ywLTYbMZUCZFLxX0J
'' SIG '' xEg40JjUOsQDqu32V3dHTCmEpV0DDCiRIz2fDntuHLJn
'' SIG '' ezAu2CObTGqowYqsSnci1O6q/JHdTxYktZTCDQ0p6Eny
'' SIG '' nV2r+rHTVtKWk5BCOj4PECLQ7vVTdZ7uww8mOfNQywYg
'' SIG '' RXC/68dfK1WvWkDmo+ISPRJ6rk6GymelwjyrbR9V2Sth
'' SIG '' fPYRAdABA9D3WJGJZZm5CrOeliUm6Pll1chVVBO2QQoV
'' SIG '' k+tHEYm/U7Yd4va6HWhGbS8uLnI7F0I/ZyHnKQG+uInn
'' SIG '' XJWhgheXMIIXkwYKKwYBBAGCNwMDATGCF4Mwghd/Bgkq
'' SIG '' hkiG9w0BBwKgghdwMIIXbAIBAzEPMA0GCWCGSAFlAwQC
'' SIG '' AQUAMIIBUgYLKoZIhvcNAQkQAQSgggFBBIIBPTCCATkC
'' SIG '' AQEGCisGAQQBhFkKAwEwMTANBglghkgBZQMEAgEFAAQg
'' SIG '' J9xs1zqpGf/rJLrTWiQVvAHmA//SoRIZqW77oUlWZiwC
'' SIG '' BmqcTchEmBgTMjAyNjA5MTIxNzA4NDQuODUzWjAEgAIB
'' SIG '' 9KCB0aSBzjCByzELMAkGA1UEBhMCVVMxEzARBgNVBAgT
'' SIG '' Cldhc2hpbmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAc
'' SIG '' BgNVBAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjElMCMG
'' SIG '' A1UECxMcTWljcm9zb2Z0IEFtZXJpY2EgT3BlcmF0aW9u
'' SIG '' czEnMCUGA1UECxMeblNoaWVsZCBUU1MgRVNOOjMzMDMt
'' SIG '' MDVFMC1EOTQ3MSUwIwYDVQQDExxNaWNyb3NvZnQgVGlt
'' SIG '' ZS1TdGFtcCBTZXJ2aWNloIIR7TCCByAwggUIoAMCAQIC
'' SIG '' EzMAAAIhM8A1+9IPIaQAAQAAAiEwDQYJKoZIhvcNAQEL
'' SIG '' BQAwfDELMAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hp
'' SIG '' bmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoT
'' SIG '' FU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEmMCQGA1UEAxMd
'' SIG '' TWljcm9zb2Z0IFRpbWUtU3RhbXAgUENBIDIwMTAwHhcN
'' SIG '' MjYwMjE5MTkzOTU0WhcNMjcwNTE3MTkzOTU0WjCByzEL
'' SIG '' MAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hpbmd0b24x
'' SIG '' EDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jv
'' SIG '' c29mdCBDb3Jwb3JhdGlvbjElMCMGA1UECxMcTWljcm9z
'' SIG '' b2Z0IEFtZXJpY2EgT3BlcmF0aW9uczEnMCUGA1UECxMe
'' SIG '' blNoaWVsZCBUU1MgRVNOOjMzMDMtMDVFMC1EOTQ3MSUw
'' SIG '' IwYDVQQDExxNaWNyb3NvZnQgVGltZS1TdGFtcCBTZXJ2
'' SIG '' aWNlMIICIjANBgkqhkiG9w0BAQEFAAOCAg8AMIICCgKC
'' SIG '' AgEA23EwAqlNWL0aHMli9jy/X8n//lC7Nqiu1NWmbEZw
'' SIG '' 2Up5Qq+yu44AN3hQhCS+QWe3VEwtA3mXqX/mQvuxxGwe
'' SIG '' CHc5iX0AFAxRXq6mOVUx5kLz9lwN5VkhY++NInXBlB4J
'' SIG '' T+R/z2wiVOxgB1j9h3XAo3cdZWAKNAPsyyO8cJ00HjMj
'' SIG '' l19tdhIOFJgzzyYMXUzMOlhVVrAT1kQYuYA4sctrPu0f
'' SIG '' AA5OZWwQRQweYdAo6zViDe7ggMxeYO7a6y/J1yCqddJo
'' SIG '' /UcYXBkPrZYbelSL3coEVU1BncxQdv5wbyakPZMcRZbU
'' SIG '' Ek+9HxHceE8miqMP3+fgUoeM+P/X+zVyFVUy5//JHCQH
'' SIG '' 0ahZka6xbdyCm8u1a85mLqEFg9JZjRbRkOewayZD6zxQ
'' SIG '' D3pNQC7XG2+xR950Kb4vJ4M/zBV//nJ5jRVhVNvVVS5s
'' SIG '' wfV7y2cW2L5HnrbdJoeZX7XnjdqxMFMq3ayrn8/Ydkuq
'' SIG '' W2rXvgtodNgq18EpGtMens6U5hpCCSxbdubm/1GFzS3R
'' SIG '' 3bMRg+hH3JDiKCWLJuDEvRf70qizRyvPSNL0ywZ4EBKe
'' SIG '' iyBZCDWp0U9z7Tcd6TSkSiUQC3Oi+poVuIS+Ghy++Paj
'' SIG '' 30O9reagDJucYimDICdlmp4nUSzbiNudSSDe62mngP9r
'' SIG '' 29FxZGXCG00daX0BrHKOFNIObY8CAwEAAaOCAUkwggFF
'' SIG '' MB0GA1UdDgQWBBTmIyLOamuqX7qrj8sitRU6+UAwpzAf
'' SIG '' BgNVHSMEGDAWgBSfpxVdAF5iXYP05dJlpxtTNRnpcjBf
'' SIG '' BgNVHR8EWDBWMFSgUqBQhk5odHRwOi8vd3d3Lm1pY3Jv
'' SIG '' c29mdC5jb20vcGtpb3BzL2NybC9NaWNyb3NvZnQlMjBU
'' SIG '' aW1lLVN0YW1wJTIwUENBJTIwMjAxMCgxKS5jcmwwbAYI
'' SIG '' KwYBBQUHAQEEYDBeMFwGCCsGAQUFBzAChlBodHRwOi8v
'' SIG '' d3d3Lm1pY3Jvc29mdC5jb20vcGtpb3BzL2NlcnRzL01p
'' SIG '' Y3Jvc29mdCUyMFRpbWUtU3RhbXAlMjBQQ0ElMjAyMDEw
'' SIG '' KDEpLmNydDAMBgNVHRMBAf8EAjAAMBYGA1UdJQEB/wQM
'' SIG '' MAoGCCsGAQUFBwMIMA4GA1UdDwEB/wQEAwIHgDANBgkq
'' SIG '' hkiG9w0BAQsFAAOCAgEAOCP925HZ08Q9qxbptzBfMVSn
'' SIG '' RJKIQDm23j60PtH6+W0Ypo8/bFZCk/+4HI+DjHApUmBv
'' SIG '' iHV+jKdxGLCx1n478H8xaHmRPsk23QY/9VR2UEbgpsOk
'' SIG '' KnlQk28Np50u5wcZ1nfaGV2z1KahGsB+Q6l0GlhYEfQO
'' SIG '' CllSvyL11QzI9T5TwhEtT9yaJzW3YZJJM+PaybijpuW+
'' SIG '' 3vwR/JaKgJlzl0XNtssVlUzFqxKeKbJZr/Hk+1aGPF/4
'' SIG '' 3SmEz1RF7H5i21RXKszLgfLxRn1MlrFkTkvMIKu5UGH1
'' SIG '' nGKoezcpqAE1/sFmCt81hu2kXIjxlAM8513X/mh7SFp0
'' SIG '' CzWuRxZkl5ImpN30rqa1mGYh4bmIxNeoa6AKXAR6ZvvE
'' SIG '' v5DaoZvVo0F/tgcZ2L/iXo8upak4vHywS0tOvVl1cP6b
'' SIG '' X+SFfhbWJd+Br1aHoN9VKFJlVWXtUg1CZJvXQ13PJf6g
'' SIG '' Q2IgCE9ggrD08rfVwPSVbh8XT+t5+wob1gDv+O0Ebgg7
'' SIG '' FJRSaFsMgcJe43mKWkVTLULdIriTBho4BGiV9UP9o/LF
'' SIG '' 1Eb03Hixww/YqVrdPdmQ1jEHIg0ZoRzRTl9XZ4wb5P5N
'' SIG '' VDHIPfe4+aGM5wJ0qSb5YP+AT92lRNIf2B9ioLCm1ODV
'' SIG '' 2RwIyV49kpaqNQtdeQhuqgWWhZDPFurz2Qpuap0nszow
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
'' SIG '' 2XBjU02N7oJtpQUQwXEGahC0HVUzWLOhcGbyoYIDUDCC
'' SIG '' AjgCAQEwgfmhgdGkgc4wgcsxCzAJBgNVBAYTAlVTMRMw
'' SIG '' EQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQHEwdSZWRt
'' SIG '' b25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29ycG9yYXRp
'' SIG '' b24xJTAjBgNVBAsTHE1pY3Jvc29mdCBBbWVyaWNhIE9w
'' SIG '' ZXJhdGlvbnMxJzAlBgNVBAsTHm5TaGllbGQgVFNTIEVT
'' SIG '' TjozMzAzLTA1RTAtRDk0NzElMCMGA1UEAxMcTWljcm9z
'' SIG '' b2Z0IFRpbWUtU3RhbXAgU2VydmljZaIjCgEBMAcGBSsO
'' SIG '' AwIaAxUAC2xIGWZ8mB1ydQxm+Xxo6ZV6bbmggYMwgYCk
'' SIG '' fjB8MQswCQYDVQQGEwJVUzETMBEGA1UECBMKV2FzaGlu
'' SIG '' Z3RvbjEQMA4GA1UEBxMHUmVkbW9uZDEeMBwGA1UEChMV
'' SIG '' TWljcm9zb2Z0IENvcnBvcmF0aW9uMSYwJAYDVQQDEx1N
'' SIG '' aWNyb3NvZnQgVGltZS1TdGFtcCBQQ0EgMjAxMDANBgkq
'' SIG '' hkiG9w0BAQsFAAIFAO5PXPowIhgPMjAyNjA5MTIwNTA5
'' SIG '' MTRaGA8yMDI2MDkxMzA1MDkxNFowdzA9BgorBgEEAYRZ
'' SIG '' CgQBMS8wLTAKAgUA7k9c+gIBADAKAgEAAgIFwgIB/zAH
'' SIG '' AgEAAgITVzAKAgUA7lCuegIBADA2BgorBgEEAYRZCgQC
'' SIG '' MSgwJjAMBgorBgEEAYRZCgMCoAowCAIBAAIDB6EgoQow
'' SIG '' CAIBAAIDAYagMA0GCSqGSIb3DQEBCwUAA4IBAQA7nu3x
'' SIG '' HqhB3XnbnQ2F4DIX67yL2cMfUJmUkakx2IfTyOHvhyyj
'' SIG '' WsF9xpqyUnitGlFnDWT0GcEs3OXGZuePsg6UfeVKOvgK
'' SIG '' H5MNGe0eVTcYJb6bdkEXI3JXPSnCjWOSkqDBm3hEkwVG
'' SIG '' qdXNKxB0n9pvdAXMzo5Na1ezrLkjSpx7RIVAvdw+6qQs
'' SIG '' B2X9JyqmWjXoC05BPYKEs00pSm3Bj7O1wf1AEIqytAGg
'' SIG '' 2Y9woJvdc0l31ALXKck33YPNH6JouBdBHC2WDKa3k8mF
'' SIG '' 9CQnv6XSFOImuGK+JHoAc//aNju6hwFrE0QL7vY3F5Hy
'' SIG '' aTnrKU/lgGWYnTzIqJofas5D4corMYIEDTCCBAkCAQEw
'' SIG '' gZMwfDELMAkGA1UEBhMCVVMxEzARBgNVBAgTCldhc2hp
'' SIG '' bmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoT
'' SIG '' FU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEmMCQGA1UEAxMd
'' SIG '' TWljcm9zb2Z0IFRpbWUtU3RhbXAgUENBIDIwMTACEzMA
'' SIG '' AAIhM8A1+9IPIaQAAQAAAiEwDQYJYIZIAWUDBAIBBQCg
'' SIG '' ggFKMBoGCSqGSIb3DQEJAzENBgsqhkiG9w0BCRABBDAv
'' SIG '' BgkqhkiG9w0BCQQxIgQgin4lXUp0rc5JMCfMw/zX8KrP
'' SIG '' YIS7eiuwA4DQUoCY4AgwgfoGCyqGSIb3DQEJEAIvMYHq
'' SIG '' MIHnMIHkMIG9BCAA7yEHnxVVGuAScvCGcsDAL5hkinVF
'' SIG '' ahJsvQPvjwo9RDCBmDCBgKR+MHwxCzAJBgNVBAYTAlVT
'' SIG '' MRMwEQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQHEwdS
'' SIG '' ZWRtb25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29ycG9y
'' SIG '' YXRpb24xJjAkBgNVBAMTHU1pY3Jvc29mdCBUaW1lLVN0
'' SIG '' YW1wIFBDQSAyMDEwAhMzAAACITPANfvSDyGkAAEAAAIh
'' SIG '' MCIEICRcoOPe5RDxy/QsyLebQq5bULIGy13LoS6rJDMS
'' SIG '' rPC+MA0GCSqGSIb3DQEBCwUABIICABLPGUgD8nsWULt0
'' SIG '' yXmQTK2n1WZYqdWLVLJ9y8VBaSLzKemXTQwPak0ulwhx
'' SIG '' 84JSVO2oveO1hoOzQ1jUqPuvXkCyGspWGJY489Wcqagc
'' SIG '' x8BZK/M216aAS5UU4B62ULtlEut+CKqQXT24RxVMgk11
'' SIG '' TGGDj0vQrvMX/J4A+T4e38HrysEaNvtaDcUlNNoPtEY5
'' SIG '' COYfWrNklI0wA7p2Zf/CXC/CkcRK3Rpycq8jR5R9Pfz3
'' SIG '' Phad10xLTHKKLAzIhCb3t2IBXzYp6QiyFpG55gtXVBma
'' SIG '' Svo4AcmvvY/1d13kIlIWkbkHWwz/PFWOHZuartWExuRY
'' SIG '' XBj4HvMjDAZ0JxgYkOu2tlmB+Qq7CEXdTdxN8mD1r4u3
'' SIG '' OVsvgZZFdIoOqaoAlllZkiIUydS5SliwbNWXxFNsijOQ
'' SIG '' twrhRZZ2dNakeuMZrgBe2kKcQUJVYjFg0QQ6grZIPC8I
'' SIG '' DenBfNGwQv80/zmo+AETYwZDCN/99IZ9wrAcsqMXX1Hk
'' SIG '' fsYAqovHcr5WMBQCfFDbZm58Oh/gvbqRivxLDvIKv1ha
'' SIG '' I5lDvo8yXs9Kqesbij9ljXJ5mbOPbkMvvkxk0vAb58ut
'' SIG '' vQW/b2yH6KU7RW9EdN60mHU3qxH3RrY7wAW9+hsNKib7
'' SIG '' LhoCi7VXOFeJQHd8Lg/dGn32P1W3YERhfP+1vAzyHMsS
'' SIG '' 08PNnatm
'' SIG '' End signature block
