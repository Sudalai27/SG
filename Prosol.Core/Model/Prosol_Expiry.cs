using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosol.Core.Model
{
    public class Prosol_Expiry
    {
        public ObjectId _id { get; set; }
        public string LicenceKey { get; set; }
        public string Year { get; set; }
        public string Flag { get; set; }
    }
}
