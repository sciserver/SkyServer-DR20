using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace SkyserverCore.Models
{
    public class ScrollSkyModel
    {
        public ScrollSkyModel()
        {
            ScrollSkyRow = new List<List<ScrollSkyCell>>();
        }
        public List<List<ScrollSkyCell>> ScrollSkyRow { get; set; }
    }

    public class ScrollSkyCell
    {
        public string run { get; set; }
    }

    public class ScrollSkyTable
    {
        public string TableName { get; set; }
        public ScrollSkyRun[] Rows { get; set; }
    }
    public class ScrollSkyRun
    {
        public int stripe { get; set; }
        public string run { get; set; }
    }
}