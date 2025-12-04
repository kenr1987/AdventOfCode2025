Get-ChildItem .\ -include bin,obj -Recurse | foreach ($_) { 
	Write-Host "Deleting $_.fullname"
	Remove-Item $_.fullname -Force -Recurse
}
