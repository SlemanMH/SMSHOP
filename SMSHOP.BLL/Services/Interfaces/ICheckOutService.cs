using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SMSHOP.DAL.DTO.Requests;
using SMSHOP.DAL.DTO.Responses;

namespace SMSHOP.BLL.Services.Interfaces
{
    public interface ICheckOutService
    {
        Task<CheckOutResponse> ProcsessPaymentAsync(CheckOutRequest request, string UserId, HttpRequest httpRequest);

        Task<bool> HandlePaymentSuccessAsync(int orderId);
    }
}
