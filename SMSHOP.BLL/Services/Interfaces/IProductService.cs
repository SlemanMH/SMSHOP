using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SMSHOP.DAL.DTO.Requests;
using SMSHOP.DAL.DTO.Responses;
using SMSHOP.DAL.Models;

namespace SMSHOP.BLL.Services.Interfaces
{
    public interface IProductService : IGenericService<ProductRequest, ProductResponse, Product>
    {
        Task<int> CreateProductAsync(ProductRequest request);
        Task<List<ProductResponse>> GetAllProducts(HttpRequest request, bool onlayActive = false, int pageNumber = 1, int pageSize = 1);
    }
}
