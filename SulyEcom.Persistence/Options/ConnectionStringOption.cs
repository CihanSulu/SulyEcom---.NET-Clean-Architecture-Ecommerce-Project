using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SulyEcom.Persistence.Options
{
    public class ConnectionStringOption
    {
        public const string SectionName = "ConnectionStrings";
        public string? DefaultConnectionString { get; set; }
    }
}
