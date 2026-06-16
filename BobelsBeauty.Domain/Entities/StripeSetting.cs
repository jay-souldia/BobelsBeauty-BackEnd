using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BobelsBeauty.Domain.Entities
{
    public class StripeSetting
    {
        public string? SecretKey { get; set; }
        public string? PublicKey { get; set; } = null;
    }
}
