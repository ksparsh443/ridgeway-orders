using System;
using System.Diagnostics;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Timers;
using Ridgeway.Data;

namespace Ridgeway.Services.Jobs
{
    public static class NightlyInvoiceJob
    {
        private const string WorkFolder = @"D:\RidgewayData\Invoices\";
        private const string FinanceShare = @"\\rw-files\finance\invoices\";
        private static Timer timer;

        public static void Start()
        {
            timer = new Timer(24 * 60 * 60 * 1000);
            timer.Elapsed += (s, e) => Run(DateTime.Today);
            timer.Start();
        }

        public static void Run(DateTime day)
        {
            var csv = new StringBuilder("reference,customer,email,phone,vat_number,price\r\n");
            foreach (var o in new OrderRepository().ConfirmedOn(day.ToString("yyyy-MM-dd")))
            {
                csv.AppendLine(o.Reference + "," + o.CustomerName + "," + o.CustomerEmail + "," + o.CustomerPhone + "," +
                               o.VatNumber + "," + o.Price);
            }
            var file = WorkFolder + "invoices-" + day.ToString("yyyyMMdd") + ".csv";
            File.WriteAllText(file, csv.ToString());
            Process.Start("cmd.exe", "/c copy " + file + " " + FinanceShare);
            EventLog.WriteEntry("RidgewayOrders", "Invoice file written: " + file);

            var mail = new SmtpClient("rw-mail-01", 25);
            mail.Send("orders@ridgeway.example", "finance@ridgeway.example", "Invoice file " + day.ToShortDateString(), file);
        }
    }
}
