using Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Products.Exceptions
{
    internal class ProductNotFoundException : NotFoundException
    {
        public ProductNotFoundException(Guid Id) : base("Product", Id  )
        {
        }
    }
}
