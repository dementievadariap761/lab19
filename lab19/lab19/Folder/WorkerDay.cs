using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab19.Folder
{
    abstract class WorkerDay
    {
        protected StringBuilder schedule = new StringBuilder();

        public string BuildDay()
        {
            schedule.Clear();

            WakeUp();
            GoToWork();
            DoMainWork();
            Lunch();
            FinishWork();
            GoHome();

            return schedule.ToString();
        }

        protected virtual void WakeUp()
        {
            schedule.AppendLine("Прокинутися о 7:00");
        }

        protected virtual void GoToWork()
        {
            schedule.AppendLine("Дорога на роботу");
        }

        protected abstract void DoMainWork();

        protected virtual void Lunch()
        {
            schedule.AppendLine("Обідня перерва");
        }

        protected virtual void FinishWork()
        {
            schedule.AppendLine("Закінчення роботи");
        }

        protected virtual void GoHome()
        {
            schedule.AppendLine("Повернення додому");
        }
    }
}
