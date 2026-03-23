using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyObjectTest
{
    public class Video
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int ViewTimes { get; set; }

        public Video(string title, string author, int viewtimes)
        {
            this.Title = title;
            this.Author = author;
            this.ViewTimes = viewtimes;
        }

    }
}
