$reportsFolder = Join-Path $PSScriptRoot "Reports"

if (Test-Path $reportsFolder) {
    $files = Get-ChildItem -Path $reportsFolder -Filter *.rdlc -Recurse
    Write-Host "Scanning reports in $reportsFolder..."
    
    foreach ($file in $files) {
        $content = [System.IO.File]::ReadAllText($file.FullName, [System.Text.Encoding]::UTF8)
        
        if ($content -match "2016/01/reportdefinition" -or $content -match "2010/01/reportdefinition") {
            Write-Host "Downgrading schema for $($file.Name)..."
            
            # 1. Downgrade namespace
            $content = $content -replace "http://schemas.microsoft.com/sqlserver/reporting/2016/01/reportdefinition", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition"
            $content = $content -replace "http://schemas.microsoft.com/sqlserver/reporting/2010/01/reportdefinition", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition"
            
            # 2. Remove ReportSections wrapper
            $content = $content -replace "(?i)<ReportSections>\s*<ReportSection>", ""
            $content = $content -replace "(?i)</ReportSection>\s*</ReportSections>", ""
            
            # 3. Remove AutoRefresh
            $content = $content -replace "(?i)<AutoRefresh>\d*</AutoRefresh>", ""
            
            # 4. Remove ReportParametersLayout
            $content = $content -replace "(?is)<ReportParametersLayout>.*?</ReportParametersLayout>", ""
            
            # 5. Remove ReportUnitType & ReportID
            $content = $content -replace "(?i)<rd:ReportUnitType>.*?</rd:ReportUnitType>", ""
            $content = $content -replace "(?i)<rd:ReportID>.*?</rd:ReportID>", ""
            
            [System.IO.File]::WriteAllText($file.FullName, $content, [System.Text.Encoding]::UTF8)
            Write-Host "Successfully fixed $($file.Name)!"
        }
    }
    Write-Host "Scan completed! All reports are now compatible (2008 schema)."
} else {
    Write-Host "Reports folder not found at $reportsFolder!"
}
