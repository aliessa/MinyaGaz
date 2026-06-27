
        public ActionResult ButagascoReport(string from, string to)
        {
            List<int> customersList = TempData["customersList"] as List<int>;
            DateTime fromdate = DateTime.ParseExact(from, "dd/MM/yyyy", null);
            DateTime todate = DateTime.ParseExact(to, "dd/MM/yyyy", null);
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ButagascoReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_INVOICES> tBL_INVOICESs = db.TBL_INVOICES
                .Include(x => x.TBL_EXTRATOTAL)
                .Include(x => x.TBL_EXTRATOTAL.Select(e => e.TBL_EXTRAFEES))
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromdate.Date 
                         && DbFunctions.TruncateTime(x.CreateDate) <= todate.Date 
                         && x.Deleted == false).ToList();

            if (customersList != null && customersList.Count > 0)
            {
                tBL_INVOICESs = tBL_INVOICESs.Where(x => customersList.Contains(int.Parse(x.Customer_ID.ToString()))).ToList();
            }

            decimal domQty = tBL_INVOICESs.Where(x => x.Item_ID == 1).Sum(x => (decimal?)x.Quantity) ?? 0;
            decimal comQty = tBL_INVOICESs.Where(x => x.Item_ID == 2).Sum(x => (decimal?)x.Quantity) ?? 0;
            
            // Value of Gas itself without extra fees
            decimal gasValue = tBL_INVOICESs.Sum(x => (decimal?)x.Total) ?? 0;
            
            decimal civilLiability = 0;
            decimal loading = 0;
            decimal taxes = 0;

            foreach (var inv in tBL_INVOICESs)
            {
                foreach (var extra in inv.TBL_EXTRATOTAL)
                {
                    if (extra.TBL_EXTRAFEES != null)
                    {
                        if (extra.TBL_EXTRAFEES.ExtraFees.Contains("مسئولية مدنية") || extra.TBL_EXTRAFEES.ExtraFees.Contains("المسئولية المدنية"))
                        {
                            civilLiability += extra.Total;
                        }
                        else if (extra.TBL_EXTRAFEES.ExtraFees.Contains("تحميل"))
                        {
                            loading += extra.Total;
                        }
                        else if (extra.TBL_EXTRAFEES.ExtraFees.Contains("ضرائب"))
                        {
                            taxes += extra.Total;
                        }
                    }
                }
            }

            cm.Add(new ReportModel()
            {
                ID = "1",
                Date = DateTime.Now,
                Data = "شركة بوتاجاسكو", // Name
                Numberl = fromdate.ToString("yyyy/MM/dd"), // From Date
                Numberll = todate.ToString("yyyy/MM/dd"), // To Date
                Num = domQty, // Domestic 12.5 Qty
                Numl = comQty, // Commercial 25 Qty
                Numll = gasValue, // Gas Value
                Dec = civilLiability, // Civil Liability
                Decl = loading, // Loading
                Decll = taxes // Taxes
            });

            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);
            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            lr.DataSources.Add(rd);
            lr.Refresh();
            
            string deviceInfo =
            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            string mimeType, encoding, fileNameExtension;

            renderedBytes = lr.Render(
                type,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        public ActionResult FactoryProductionSummary(int? month, int? year)
        {
            if (!month.HasValue) month = DateTime.Now.Month;
            if (!year.HasValue) year = DateTime.Now.Year;

            var vm = new FactoryProductionViewModel();
            vm.Month = month.Value;
            vm.Year = year.Value;
            vm.MonthName = new DateTime(year.Value, month.Value, 1).ToString("MMMM", new System.Globalization.CultureInfo("ar-EG"));

            int daysInMonth = DateTime.DaysInMonth(year.Value, month.Value);
            
            var ws = db.TBL_WS.FirstOrDefault();
            decimal equationRate = ws != null && ws.EquationRate.HasValue ? ws.EquationRate.Value : 1m;
            decimal totalPlanned = ws != null ? ws.Quantity : 0m;

            vm.TotalPlannedTons = totalPlanned;

            var startDate = new DateTime(year.Value, month.Value, 1);
            var endDate = new DateTime(year.Value, month.Value, daysInMonth);

            var incomingGasData = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.Date) >= startDate && DbFunctions.TruncateTime(x.Date) <= endDate)
                .Select(x => new { Date = x.Date, x.Quantity })
                .ToList();

            var shipmentData = db.TBL_SHIPMENT
                .Where(x => x.Completed && x.Deleted == false && DbFunctions.TruncateTime(x.Date) >= startDate && DbFunctions.TruncateTime(x.Date) <= endDate)
                .Select(x => new { x.Date, x.Item_ID, x.TBL_CUSTOMER.Type_ID, x.ActQuantity })
                .ToList();

            for (int i = 1; i <= daysInMonth; i++)
            {
                var currentDate = new DateTime(year.Value, month.Value, i);
                
                var row = new FactoryProductionRow();
                row.DateString = currentDate.ToString("dd-MMM", new System.Globalization.CultureInfo("en-US"));
                row.PlannedTons = Math.Round(totalPlanned / daysInMonth, 3);
                
                row.ImportedGasTons = incomingGasData.Where(x => x.Date.Date == currentDate).Sum(x => x.Quantity);

                var totalS = (decimal)(shipmentData.Where(x => x.Date.Date == currentDate && x.Item_ID == 1).Sum(x => x.ActQuantity) ?? 0);
                var totalL = (decimal)(shipmentData.Where(x => x.Date.Date == currentDate && x.Item_ID == 2).Sum(x => x.ActQuantity) ?? 0);
                
                row.ContractorDomestic = totalS;
                row.ContractorCommercial = totalL;
                
                row.ProductionTons = Math.Round((totalS + (totalL * 2)) / equationRate, 3);

                vm.DailyData.Add(row);
            }

            vm.TotalImportedGasTons = vm.DailyData.Sum(x => x.ImportedGasTons);
            vm.TotalContractorDomestic = vm.DailyData.Sum(x => x.ContractorDomestic);
            vm.TotalContractorCommercial = vm.DailyData.Sum(x => x.ContractorCommercial);
            vm.TotalProductionTons = vm.DailyData.Sum(x => x.ProductionTons);

            if (vm.TotalPlannedTons > 0)
            {
                vm.ImportedGasPercentage = Math.Round(vm.TotalImportedGasTons / vm.TotalPlannedTons, 2);
                var totalContractorTons = (vm.TotalContractorDomestic + (vm.TotalContractorCommercial * 2)) / equationRate;
                vm.ExecutionPercentage = Math.Round(totalContractorTons / vm.TotalPlannedTons, 2);
            }

            if (vm.TotalImportedGasTons > 0)
            {
                vm.OperatingPercentage = Math.Round(vm.TotalProductionTons / vm.TotalImportedGasTons, 2);
            }

            return View(vm);
        }
