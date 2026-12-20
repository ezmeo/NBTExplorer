param([string]$MsiPath, [string]$SubStoragePath, [string]$SubStorageName)
$msiexec = New-Object -ComObject WindowsInstaller.Installer -Strict
$msi = $msiexec.OpenDatabase($MsiPath,1)
$view = $msi.OpenView("SELECT `Name`,`Data` FROM _Storages")
$record = $msiexec.CreateRecord(2)
$record.StringData(1) = $SubStorageName
$view.Execute($record)
$record.SetStream(2,$SubStoragePath)
Write-Host "Adding Sub Storage "$SubStorageName" from "$SubStoragePath" to "$MsiPath
$view.Modify(3,$record)
$msi.Commit()