using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPR13
{
    internal static class Core
    {
        public static CosmicLodgeEntities Context = new CosmicLodgeEntities();
        public static Users CurrentUser { get; set; }
    }
}
