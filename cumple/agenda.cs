using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Web;
using System.IO;
using System.Reflection;

namespace cumple
{
    class agenda
    {
        SqlConnection cnx;
        System.Timers.Timer mytimer = null;
        //double intervalo = (60000 * 1);
        double intervalo = (60000 * 60 * 1);
        DataTable dt, auxiliar;
        Boolean sindato;
        public String error, cad_JSON, cns = "", error_sender, puntosfinales;

        public void Start()
        {
            mytimer = new System.Timers.Timer(intervalo);
            mytimer.AutoReset = true;
            mytimer.Enabled = true;
            mytimer.Start();
            mytimer.Elapsed += new System.Timers.ElapsedEventHandler(mytimer_elapsed);
        }

        private void mytimer_elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            archivo();
        }


        void archivo()
        {
            //http://192.168.11.171:8880/ws4/servicioweb.asmx
            ws_ws4.serviciowebSoapClient cliente = new ws_ws4.serviciowebSoapClient();
            string respuesta=cliente.cumple();
        }
    }
}