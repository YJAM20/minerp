using MiniERP.Models;
using System;
using System.Collections.Generic;

namespace MiniERP.ViewModels
{


    public class PurchasesReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Purchase> Purchases { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int TotalPurchases { get; set; }
    }

   

    public class ProfitLossReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal ProfitLoss { get; set; }
    }
}
