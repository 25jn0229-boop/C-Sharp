using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToshoLibrary
{
    public class Yoyaku
    {
        public int YoyakuNo { get; set; }
        public string Isbn { get; set; }
        public string GakuNo { get; set; }
        public DateTime YoyakuDate { get; set; }
        public string Title { get; set; }
        public string GakuName { get; set; }
        public string MailAddress { get; set; }
    }
}
