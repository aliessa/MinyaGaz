$content = Get-Content 'c:\Users\Ali Eissa\source\repos\salesdemo\DynamicsTrade\Reports\ButagascoReport.rdlc' -Raw;
$content = $content.Replace('http://schemas.microsoft.com/sqlserver/reporting/2016/01/reportdefinition', 'http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition');
$content = $content.Replace('<ReportSections>', '');
$content = $content.Replace('</ReportSections>', '');
$content = $content.Replace('<ReportSection>', '');
$content = $content.Replace('</ReportSection>', '');
$content = $content -replace '(?s)<ReportParametersLayout>.*?</ReportParametersLayout>', '';
Set-Content -Path 'c:\Users\Ali Eissa\source\repos\salesdemo\DynamicsTrade\Reports\ButagascoReport.rdlc' -Value $content;
