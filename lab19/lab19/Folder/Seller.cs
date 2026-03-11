using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab19.Folder
{
    class Seller : WorkerDay
    {
        protected override void DoMainWork()
        {
            schedule.AppendLine("Відкриття магазину");
            schedule.AppendLine("Обслуговування покупців");
            schedule.AppendLine("Робота з касою");
        }
    }
}
