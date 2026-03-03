using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common.Specifications.ProductSpecs
{
    public class ProductSpecParams:BaseSpecificationParams
    {
        public bool? IsActive { get; set; }=true;
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
    }
}
