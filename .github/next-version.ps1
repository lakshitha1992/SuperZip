param([version]$Requested, [string[]]$Tags)

$latest = $Tags | Where-Object { $_ -match '^v\d+\.\d+\.\d+$' } |
    ForEach-Object { [version]$_.Substring(1) } |
    Sort-Object -Descending | Select-Object -First 1
if ($latest -and $Requested -le $latest) {
    return "$($latest.Major).$($latest.Minor).$($latest.Build + 1)"
}
return $Requested.ToString(3)
