using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace Prosol.Core.Model
{
  public  class Prosol_AttributesGroup
    {
        public ObjectId _id { get; set; }
        public string Noun { get; set; }
       public string Modifier { get; set; }
       public string Attribute1 { get; set; }
       public string Attribute2 { get; set; }
       public string Attribute3 { get; set; }
    }
}
