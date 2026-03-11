using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab19.Folder
{
    class Manager : WorkerDay
    {
        protected override void DoMainWork()
        {
            schedule.AppendLine("Перевірка пошти");
            schedule.AppendLine("Проведення нарад");
            schedule.AppendLine("Планування задач");
        }
    }
}
