using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace cumple
{
    public partial class elcumple: ServiceBase
    {
        public elcumple()
        {
            InitializeComponent();
            iniciosender();
        }

        private void iniciosender()
        {
            agenda obj_agenda3 = new agenda();
            obj_agenda3.Start();
        }


        protected override void OnStart(string[] args)
        {
        }
 
        protected override void OnStop()
        {
        }
    }
}
