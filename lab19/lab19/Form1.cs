using lab19.Folder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            WorkerDay worker = null;

            switch (cmbWorkers.SelectedItem.ToString())
            {
                case "Поштар":
                    worker = new Postman();
                    break;

                case "Пожежник":
                    worker = new Firefighter();
                    break;

                case "Продавець":
                    worker = new Seller();
                    break;

                case "Менеджер":
                    worker = new Manager();
                    break;
            }

            if (worker != null)
            {
                rtbSchedule.Text = worker.BuildDay();
            }
        }
    }
}
