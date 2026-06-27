$path = "Reports\ButagascoReport.rdlc"
[xml]$doc = Get-Content $path -Encoding UTF8

$ns = New-Object System.Xml.XmlNamespaceManager($doc.NameTable)
$ns.AddNamespace("r", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition")

$tablix = $doc.SelectSingleNode("//r:Tablix", $ns)
if ($tablix -ne $null) {
    $cols = $tablix.SelectNodes(".//r:TablixColumn", $ns)
    if ($cols.Count -ge 7) {
        $cols[0].Width = "0in"
        $cols[1].Width = "0in"
        $cols[2].Width = "0in"
    }

    $rows = $tablix.SelectNodes(".//r:TablixRow", $ns)
    if ($rows.Count -ge 1) {
        $cells = $rows[0].SelectNodes(".//r:TablixCell", $ns)
        if ($cells.Count -ge 7) {
            $cells[3].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "الصافي"
            $cells[4].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "قيمة"
            $cells[5].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "كمية"
            $cells[6].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "بيان"
        }
    }
    
    if ($rows.Count -ge 2) {
        $cells = $rows[1].SelectNodes(".//r:TablixCell", $ns)
        if ($cells.Count -ge 7) {
            $cells[3].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "=Fields!Numll.Value"
            $cells[4].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "=Fields!Dec.Value"
            
            # format node creation or update
            $style = $cells[4].CellContents.Textbox.Style
            if ($style -eq $null) {
               $style = $doc.CreateElement("Style", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition")
               $cells[4].CellContents.Textbox.AppendChild($style) | Out-Null
            }
            $format = $style.SelectSingleNode("r:Format", $ns)
            if ($format -eq $null) {
               $format = $doc.CreateElement("Format", "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition")
               $style.AppendChild($format) | Out-Null
            }
            $format.InnerText = "0.00"

            $cells[5].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "=Fields!Num.Value"
            $cells[6].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "=Fields!Data.Value"
        }
    }
    
    if ($rows.Count -ge 3) {
        $cells = $rows[2].SelectNodes(".//r:TablixCell", $ns)
        if ($cells.Count -ge 7) {
            $cells[3].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "=Sum(Fields!Numll.Value)"
            $cells[4].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = ""
            $cells[5].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = ""
            $cells[6].CellContents.Textbox.Paragraphs.Paragraph.TextRuns.TextRun.Value = "صافي المطالبة"
        }
    }
}

$values = $doc.SelectNodes("//r:Value", $ns)
foreach ($valNode in $values) {
    $val = $valNode.InnerText
    
    if ($val -match "=\`".*\?{2,}.*\[.*FormatNumber") {
        $valNode.InnerText = '="نرجوا من سيادتكم التكرم بموافاتنا بمبلغ (" & FormatNumber(Fields!Datall.Value, 2) & ") " & Fields!Name.Value & " الخاص بمسحوبات شركة بوتاجاسكو من مصنعنا بالمنيا الجديدة عن الفترة من " & Fields!Numberl.Value & " الى " & Fields!Numberll.Value & " م وذلك طبقا للفاتورة المرفقة باجمالى المبلغ ."'
    }
    elseif ($val -match "\?{6,} \?{6,} \?{4,}") {
        $valNode.InnerText = "علما بانة تم مراجعة الكميات المستلمة مع ادارة بوتاجاسكو بمحافظة المنيا لذا نرجوا من سيادتكم سرعة اصدار الشيك بمستحقاتنا باسم شركة منيا جاز .`r`nمع التكرم باصدار الشيك مسحوبا على حسابكم بالبنك الاهلى المصرى .`r`nمرفق بيان تفصيلى بارقام اذون الشحن ."
    }
    elseif ($val -match "^[\? ]+$") {
        if ($val.Length -eq 16) { $valNode.InnerText = "السادة / شركة بوتاجاسكو" }
        elseif ($val.Length -eq 8 -or $val.Length -eq 10) { $valNode.InnerText = "مطالبة" }
        elseif ($val.Length -eq 5) {
            $parent = $valNode.ParentNode
            while ($parent -ne $null -and $parent.LocalName -ne "Textbox") { $parent = $parent.ParentNode }
            if ($parent -ne $null -and $parent.GetAttribute("Name") -eq "Textbox12") {
                $valNode.InnerText = "مدير عام المصنع"
            } else {
                $valNode.InnerText = "تحية طيبة .. وبعد ،،،"
            }
        }
        elseif ($val.Length -eq 4) { $valNode.InnerText = "مدير عام المصنع" }
        elseif ($val.Length -eq 3) { $valNode.InnerText = "من" }
        elseif ($val.Length -eq 2) { $valNode.InnerText = "إلى" }
    }
    elseif ($val -eq "???? ?????") {
        $valNode.InnerText = "رئيس الشئون التجارية"
    }
}

$doc.Save((Get-Item $path).FullName)
Write-Host "Successfully updated ButagascoReport.rdlc via PowerShell"
