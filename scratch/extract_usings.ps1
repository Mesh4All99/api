
$projects = @("Application", "Core", "infrastructural", "WebAPI")
$results = @{}

foreach ($project in $projects) {
    Write-Host "Processing project: $project"
    $usings = Get-ChildItem -Path $project -Recurse -Filter *.cs | 
              Select-String -Pattern "^using\s+[\w\.]+;" |
              ForEach-Object { $_.Matches.Value } |
              Select-Object -Unique |
              Sort-Object
    
    $results[$project] = $usings
}

$results | ConvertTo-Json
