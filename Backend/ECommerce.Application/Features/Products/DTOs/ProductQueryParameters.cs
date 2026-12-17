using ECommerce.Application.Common.Models;


namespace ECommerce.Application.Features.Products.DTOs
{
    public class ProductQueryParameters : PaginationParameters
    {
        public string? Search { get; set; }

        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? InStockOnly { get; set; }
        //public int Page { get; set; } = 1;//defualt page is 1
       // public int PageSize { get; set; } = 10;// display 10 items on a page
    }
}
