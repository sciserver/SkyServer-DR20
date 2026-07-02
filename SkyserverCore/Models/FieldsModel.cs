using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class FieldsModel
    {
        public Run[] RunsTable { get; set; }
        public SelectListItem[] RunSelect { get; set; }
    }

    public class RunsTable
    {
        public string TableName { get; set; }
        public Run[] Rows { get; set; }
    }
    public class Run
    {
        public string run { get; set; }
        public string stripe { get; set; }
        public string startField { get; set; }
        public string endField { get; set; }
    }
}
