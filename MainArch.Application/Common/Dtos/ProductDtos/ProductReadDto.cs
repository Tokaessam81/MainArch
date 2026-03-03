using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common.Dtos.ProductDtos
{
    public class ProductReadDto:BaseProductDto
    {
        public Guid Id { get; set; }
        public string? PictureUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
