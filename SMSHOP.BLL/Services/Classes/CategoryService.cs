using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mapster;
using SMSHOP.BLL.Services.Interfaces;
using SMSHOP.DAL.DTO.Requests;
using SMSHOP.DAL.DTO.Responses;
using SMSHOP.DAL.Models;
using SMSHOP.DAL.Repositories.Interfaces;

namespace SMSHOP.BLL.Services.Classes
{
    public class CategoryService : GenericService<CategoryRequest, CategoryResponses, Category>, ICategoryService
    {
       

        public CategoryService(ICategoryRepository categoryRepository): base(categoryRepository)
        {
           
        }
       

      

     

     

    
    }
}
