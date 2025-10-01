using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSHOP.DAL.DTO.Requests;
using SMSHOP.DAL.DTO.Responses;
using SMSHOP.DAL.Models;

namespace SMSHOP.BLL.Services.Interfaces
{
    public interface IBrandService : IGenericService<BrandRequest, BrandResponses, Brand>
    {
        Task<int> CreateFileAsync(BrandRequest request);
    }
}
