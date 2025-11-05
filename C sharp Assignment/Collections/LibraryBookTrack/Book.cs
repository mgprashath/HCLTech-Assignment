using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookTrack
{
    public class Book
    {
        public string BookId { get;  } = Guid.NewGuid().ToString();
        public string Title { get; set; }

        public string Author { get; set; }

        public bool IsIssued { get; set; } = false;

        public override string ToString()
        {
            return $"{Title} by {Author} - {(IsIssued?"Issued":"Available")}";
        }
    }
}
