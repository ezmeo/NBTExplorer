param([string]$MsiPath, [string]$LangID)
$msiexec = New-Object -ComObject WindowsInstaller.Installer -Strict
$msi = $msiexec.OpenDatabase($MsiPath,1)
$suminfo = $msi.SummaryInformation(1)
$template = $suminfo.Property(7).ToString()
if ($template.IndexOf(';').Equals(-1)) {$platform = ";"}
else {$platform = $template.Split(';')[0] + ";"}
$suminfo.Property(7) = $platform + $LangID
$suminfo.Persist()
Write-Host "Setting Package Language "$LangID" for "$MsiPath
$msi.Commit()