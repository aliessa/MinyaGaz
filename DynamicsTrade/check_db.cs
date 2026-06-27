using System;
using System.Linq;
using System.Data.Entity;
using DynamicsTrade.Models;
namespace CheckDB {
    class Program {
        static void Main() {
            using(var db = new DynamicsTradeEntities()) {
                var ws = db.TBL_WS.FirstOrDefault();
                if(ws != null) {
                    Console.WriteLine("Quantity: " + ws.Quantity);
                    Console.WriteLine("EquationRate: " + ws.EquationRate);
                }
            }
        }
    }
}
