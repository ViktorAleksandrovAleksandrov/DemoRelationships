using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Data
{
    public class Author:BaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set;} = null!;

        public int BiographyId { get; set; }

        public virtual Biography Biography { get; set; } = null!;
    }
}
