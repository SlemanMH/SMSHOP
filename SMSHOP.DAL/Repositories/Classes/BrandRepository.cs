using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSHOP.DAL.Data;
using SMSHOP.DAL.Models;
using SMSHOP.DAL.Repositories.Interfaces;

namespace SMSHOP.DAL.Repositories.Classes
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {

        public BrandRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
