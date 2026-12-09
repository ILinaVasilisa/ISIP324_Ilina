using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WpfPR11
{
    internal partial class assembly_
    {
        public decimal TotalPrice => partassembly_.Sum(pa => pa.basepart_.price);

        public string Title => $"{name} (Автор: {author})";
    }
}
