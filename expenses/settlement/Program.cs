using AmountSplit.Controllers;
using AmountSplit.Models.DbContext;
using AmountSplit.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Amount Split");

            InMemoryDBContext.Seed();

            var contoller = new  SettlementController();
            var request = new SettleGroupRequestDto();
            request.GroupId = 1;
            var result = contoller.SettleGroup(request);
            foreach (Transaction txn in result.Data)
            {
                Console.WriteLine(txn.ToString());
            }



            if (!Console.IsInputRedirected) Console.ReadKey();
        }
    }
}
