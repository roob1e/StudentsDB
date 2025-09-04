using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsDB
{
    public class FilterSortParams
    {
        public string TableName { get; set; }
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }
        public Dictionary<string, object> Filters { get; set; }

        public FilterSortParams()
        {
            Filters = new Dictionary<string, object>();
        }
    }
}
