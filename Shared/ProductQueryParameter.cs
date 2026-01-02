using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductQueryParameter
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public ProductSortingOptions SortingOptions { get; set; }

        public string? SearchValue { get; set; }

        #region pagination

        private const int _defaultPageSize = 5;
        private const int _maxPageSize = 10;

        public int PageIndex { get; set; } = 1;

        // public int PageSize { get; set; }
        private int pageSize = _defaultPageSize;
        public int PageSize
        {
            get { return pageSize ; }
            set { pageSize = value>_maxPageSize? _maxPageSize: value ; }
        }

        #endregion

    }
}
