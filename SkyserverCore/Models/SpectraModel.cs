using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class SpectraModel
    {
        public SelectListItem[] PlateSelect { get; set; }
    }

    public class SpectraTable
    {
        public string TableName { get; set; }
        public Plate[] Rows { get; set; }
    }
    public class Plate
    {
        public string plateID { get; set; }
        public string plate { get; set; }
        public string mjd { get; set; }
    }
}
