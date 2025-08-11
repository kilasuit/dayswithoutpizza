param(
    [string]$DateTime = (Get-Date -Format 'yyyy-MM-ddTHH:mm:ssZ'),
    [string]$Place = 'Unknown',
    [string]$What = 'Pizza'
)

$configPath = Join-Path $PSScriptRoot 'config.json'

if (-Not (Test-Path $configPath)) {
    Write-Error "Config file not found: $configPath"
    exit 1
}

$config = Get-Content $configPath | ConvertFrom-Json

if (-not $config.pizzaHistory) {
    $config | Add-Member -MemberType NoteProperty -Name pizzaHistory -Value @()
}

$newEvent = [PSCustomObject]@{
    dateTime = $DateTime
    place = $Place
    what = $What
}

$config.pizzaHistory += $newEvent

$config | ConvertTo-Json -Depth 5 | Set-Content $configPath
Write-Host "Added pizza event: $($newEvent | ConvertTo-Json) to $configPath"
