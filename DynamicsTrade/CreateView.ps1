$path = "c:\Users\Ali Eissa\source\repos\salesdemo\DynamicsTrade\Views\Report\InternalAudit.cshtml"
$content = @"
@model dynamic
@{
    ViewBag.Title = `"تقرير المراجعة الداخلية`";
    var customerTransactions = ViewBag.CustomerTransactions as System.Collections.Generic.IEnumerable<DynamicsTrade.Models.TBL_CUSTOMERTRANSACTION>;
    var accountTransactions = ViewBag.AccountTransactions as System.Collections.Generic.IEnumerable<DynamicsTrade.Models.TBL_ACCOUNTSTRANSACTION>;
}

<h2>تقرير المراجعة الداخلية (تتبع حركات اليوم)</h2>

<div class=`"row`">
    <div class=`"col-md-12`">
        <form method=`"get`" action=`"@Url.Action(`"InternalAudit`")`" class=`"form-inline`">
            <div class=`"form-group`">
                <label>التاريخ:</label>
                <input type=`"date`" name=`"filterDate`" class=`"form-control`" value=`"@(((DateTime)ViewBag.FilterDate).ToString(`"yyyy-MM-dd`"))`" />
            </div>
            <button type=`"submit`" class=`"btn btn-primary`">بحث</button>
        </form>
    </div>
</div>
<hr />

<!-- Nav tabs -->
<ul class=`"nav nav-tabs`" role=`"tablist`">
    <li role=`"presentation`" class=`"active`"><a href=`"#customers`" aria-controls=`"customers`" role=`"tab`" data-toggle=`"tab`">حركات العملاء (@(customerTransactions?.System.Linq.Enumerable.Count() ?? 0))</a></li>
    <li role=`"presentation`"><a href=`"#accounts`" aria-controls=`"accounts`" role=`"tab`" data-toggle=`"tab`">حركات الخزينة (@(accountTransactions?.System.Linq.Enumerable.Count() ?? 0))</a></li>
</ul>

<!-- Tab panes -->
<div class=`"tab-content`">
    <div role=`"tabpanel`" class=`"tab-pane active`" id=`"customers`">
        <br />
        <table id=`"customersTable`" class=`"table table-bordered table-striped text-center`">
            <thead>
                <tr>
                    <th class=`"text-center`">رقم الحركة</th>
                    <th class=`"text-center`">التاريخ والوقت</th>
                    <th class=`"text-center`">المستخدم</th>
                    <th class=`"text-center`">العميل</th>
                    <th class=`"text-center`">البيان (العملية)</th>
                    <th class=`"text-center`">الرصيد السابق</th>
                    <th class=`"text-center`">الكمية</th>
                    <th class=`"text-center`">الرصيد الحالي</th>
                </tr>
            </thead>
            <tbody>
                @if (customerTransactions != null)
                {
                    foreach (var item in customerTransactions)
                    {
                        <tr>
                            <td>@item.ID</td>
                            <td dir=`"ltr`">@item.CreateDate.ToString(`"yyyy-MM-dd hh:mm tt`")</td>
                            <td>@(item.AspNetUser != null ? item.AspNetUser.UserName : item.User_ID)</td>
                            <td>@(item.TBL_CUSTOMER != null ? item.TBL_CUSTOMER.Customer : `"`")</td>
                            <td>@item.Note</td>
                            <td dir=`"ltr`">@item.QBefore</td>
                            <td dir=`"ltr`">@item.Quantity</td>
                            <td dir=`"ltr`">@item.QAfter</td>
                        </tr>
                    }
                }
            </tbody>
        </table>
    </div>
    
    <div role=`"tabpanel`" class=`"tab-pane`" id=`"accounts`">
        <br />
        <table id=`"accountsTable`" class=`"table table-bordered table-striped text-center`">
            <thead>
                <tr>
                    <th class=`"text-center`">رقم الحركة</th>
                    <th class=`"text-center`">التاريخ والوقت</th>
                    <th class=`"text-center`">المستخدم</th>
                    <th class=`"text-center`">الخزينة</th>
                    <th class=`"text-center`">البيان (العملية)</th>
                    <th class=`"text-center`">الرصيد السابق</th>
                    <th class=`"text-center`">المبلغ</th>
                    <th class=`"text-center`">الرصيد الحالي</th>
                </tr>
            </thead>
            <tbody>
                @if (accountTransactions != null)
                {
                    foreach (var item in accountTransactions)
                    {
                        <tr>
                            <td>@item.ID</td>
                            <td dir=`"ltr`">@item.CreateDate.ToString(`"yyyy-MM-dd hh:mm tt`")</td>
                            <td>@(item.AspNetUser != null ? item.AspNetUser.UserName : item.User_ID)</td>
                            <td>@(item.TBL_ACCOUNTS != null ? item.TBL_ACCOUNTS.Account : `"`")</td>
                            <td>@item.Note</td>
                            <td dir=`"ltr`">@item.QBefore</td>
                            <td dir=`"ltr`">@item.Quantity</td>
                            <td dir=`"ltr`">@item.QAfter</td>
                        </tr>
                    }
                }
            </tbody>
        </table>
    </div>
</div>

@section Scripts {
    <script>
        `$(document).ready(function () {
            `$('#customersTable').DataTable({
                `"language`": {
                    `"url`": `"//cdn.datatables.net/plug-ins/1.10.24/i18n/Arabic.json`"
                },
                `"order`": [[1, `"desc`"]] // Sort by Date descending
            });
            `$('#accountsTable').DataTable({
                `"language`": {
                    `"url`": `"//cdn.datatables.net/plug-ins/1.10.24/i18n/Arabic.json`"
                },
                `"order`": [[1, `"desc`"]]
            });
        });
    </script>
}
"@

$utf8BOM = New-Object System.Text.UTF8Encoding $true
[System.IO.File]::WriteAllText($path, $content, $utf8BOM)
