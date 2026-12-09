using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WpfPR11
{
    public partial class basepart_
    {
        public string DisplayName => $"{name} — {price:N0} ₽";
    }
}
