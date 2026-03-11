using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab19.Folder
{
    class Postman : WorkerDay
    {
        protected override void DoMainWork()
        {
            schedule.AppendLine("Сортування листів");
            schedule.AppendLine("Доставка пошти по будинках");
        }
    }
}
