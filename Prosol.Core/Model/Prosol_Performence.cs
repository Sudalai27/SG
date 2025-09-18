using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosol.Core.Model
{
    public class Prosol_Performence
    {
        public ObjectId _id { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; } 
        public string Role { get; set; }
        public int Target { get; set; }
        public int Pending { get; set; }
        public int Rework { get; set; }
        public int Completed { get; set; }
        public int CLF { get; set; }
        public int Avail { get; set; }
        public DateTime UpdatedOn { get; set; }
     

    }
}
