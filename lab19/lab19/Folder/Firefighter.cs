using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab19.Folder
{
    class Firefighter : WorkerDay
    {
        protected override void DoMainWork()
        {
            schedule.AppendLine("Перевірка обладнання");
            schedule.AppendLine("Тренування");
            schedule.AppendLine("Виїзд на виклик при пожежі");
        }
    }
}
