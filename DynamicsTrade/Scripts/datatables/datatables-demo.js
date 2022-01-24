// Call the dataTables jQuery plugin
$(document).ready(function () {

    var currentDate = new Date()
    var day = currentDate.getDate() - 1
    var month = currentDate.getMonth() + 1
    var year = currentDate.getFullYear()
    var dateyasteday = day + "-" + month + "-" + year;

   
    
    $('#dataTable').DataTable();
    //$('#a').DataTable({
    //    "lengthMenu": [[10, 25, 50, -1], [10, 25, 50, "All"]]
    //});
  
    var table = $('#Reports').DataTable({
        "footerCallback": function (row, data, start, end, display) {
            var api = this.api(), data;

            // Remove the formatting to get integer data for summation
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                        i : 0;
            };

            // Total over all pages
            total = api
                .column(2)
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Total over this page
            pageTotal = api
                .column(2, { page: 'current' })
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Update footer
            $(api.column(2).footer()).html(
                'KG ' + pageTotal + ' ( KG ' + total + ' total)'
            );
        },
        "pageLength": [15],
        select: {
            style: 'multi'
        },
        "dom": 'Bfrtip',
        
        columnDefs: [
            {
                targets: 0,
                className: 'noVis'
            }
        ],
        buttons: [
            {
                extend: 'colvis',
                columns: ':not(.noVis)',
                text: 'Visibility control',
                collectionTitle: 'Visibility control',
                collectionLayout: 'two-column'
            },
            //{
            //    extend: 'pdfHtml5',
            //    download: 'open'
            //},
            {
                extend: 'excelHtml5',
                footer: true,
                exportOptions: {
                    columns: ':visible'
                },
                autoFilter: true,
                sheetName: 'Exported data',
                title: "  Report by Day   " + $(".plain").text() + "  " + $(".tplain").text()
            },
            {
                extend: 'print',
                footer: true,
                exportOptions: {
                    columns: ':visible'
                },
                text: 'Print selected',
                title: "  Report by Day   " + $(".plain").text() + "   " + $(".tplain").text()
            },
            {
                text: 'Select none',
                action: function () {
                    table.rows().deselect();
                }
            }
            //all
            //{
            //    collectionTitle: 'Visibility control',
            //    extend: 'colvis',
            //    collectionLayout: 'two-column'
            //}
        ]
        
    });

    
    //$('#dataTabl').DataTable({
    //    dom: 'Bfrtip',
    //    buttons: [
    //        {
    //            extend: 'pdfHtml5',
    //            download: 'open',
    //            title: "report" + d
    //        },
    //        {
    //            extend: 'excelHtml5',
    //            autoFilter: true,
    //            sheetName: 'Exported data',
    //            title: "report" + d
    //        },
    //        'copy', 'csv', 'excel', 'pdf', 'print'
    //    ],
    //    "pageLength": 50
    //});
    //$('#exportcopy').DataTable({
    //    dom: 'Bfrtip',
    //    buttons: [
    //        'copy'
    //    ]
    //});

       


        
    //var table = $('#WOReport').DataTable({
    //    "pageLength": [15],
    //    select: {
    //        style: 'multi'
    //    },
    //    "dom": 'Bfrtip',

    //    columnDefs: [
    //        {
    //            targets: 0,
    //            className: 'noVis'
    //        }
    //    ],
    //    buttons: [
    //        {
    //            extend: 'colvis',
    //            columns: ':not(.noVis)',
    //            text: 'Visibility control',
    //            collectionTitle: 'Visibility control',
    //            collectionLayout: 'two-column'
    //        },
    //        //{
    //        //    extend: 'pdfHtml5',
    //        //    download: 'open'
    //        //},
    //        {
    //            extend: 'excelHtml5',
    //            exportOptions: {
    //                columns: ':visible'
    //            },
    //            autoFilter: true,
    //            sheetName: 'Exported data',
    //            title: "  Report Work Order   "
    //        },
    //        {
    //            extend: 'print',
    //            exportOptions: {
    //                columns: ':visible'
    //            },
    //            text: 'Print selected',
    //            title: "  Report Work Order   " 
    //        },
    //        {
    //            text: 'Select none',
    //            action: function () {
    //                table.rows().deselect();
    //            }
    //        }
    //        //all
    //        //{
    //        //    collectionTitle: 'Visibility control',
    //        //    extend: 'colvis',
    //        //    collectionLayout: 'two-column'
    //        //}
    //    ]
    //});
    //$("#min").datepicker({ onSelect: function () { table.draw(); }, changeMonth: true, changeYear: true });
    //$("#max").datepicker({ onSelect: function () { table.draw(); }, changeMonth: true, changeYear: true });
    //$.fn.dataTable.ext.search.push(
    //    function (settings, data, dataIndex) {
    //        var min = $('#min').datepicker("getDate");
    //        var max = $('#max').datepicker("getDate");
    //        var startDate = new Date(data[5]);
    //        if (min == null && max == null) { return true; }
    //        if (min == null && startDate <= max) { return true; }
    //        if (max == null && startDate >= min) { return true; }
    //        if (startDate <= max && startDate >= min) { return true; }
    //        return false;
    //    }
    //);
    //    // Event listener to the two range filtering inputs to redraw on input
    //    $('#min, #max').change(function () {
    //        table.draw();
    //    });


   

   
});
