using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSHOP.DAL.Data;
using SMSHOP.DAL.Models;
using SMSHOP.DAL.Repositories.Interfaces;

namespace SMSHOP.DAL.Repositories.Classes
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
       

        public CategoryRepository(ApplicationDbContext context): base(context)
        {
           
        }

  
      
     
        

     
       
    }
}
