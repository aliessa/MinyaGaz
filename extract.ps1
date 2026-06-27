[xml]$xml = Get-Content 'c:\Users\Ali Eissa\source\repos\salesdemo\DynamicsTrade\Reports\ButagascoReport.rdlc'
$ns = New-Object System.Xml.XmlNamespaceManager($xml.NameTable)
$ns.AddNamespace('rdlc', 'http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition')
$xml.SelectNodes('//rdlc:Textbox', $ns) | Select-Object -Property Name, @{Name='Value';Expression={$_.Paragraphs.Paragraph.TextRuns.TextRun.Value}}
