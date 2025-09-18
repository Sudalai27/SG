using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosol.Core.Model
{
    public class Prosol_BatchInfo
    {
        public ObjectId _id { get; set; }
    
        public string BarchId { get; set; }
        public int Delivered { get; set; }
        public int Rework { get; set; }
        public DateTime UpdatedOn { get; set; }
     

    }
}
