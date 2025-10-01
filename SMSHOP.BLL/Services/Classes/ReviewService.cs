using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSHOP.BLL.Services.Interfaces;
using SMSHOP.DAL.DTO;
using Mapster;
using SMSHOP.BLL.Services.Interfaces;
using SMSHOP.DAL.DTO.Requests;
using SMSHOP.DAL.Models;
using SMSHOP.DAL.Repositories.Interfaces;

namespace SMSHOP.BLL.Services.Classes
{
    public class ReviewService : IReviewService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IReviewRepository _reviewRepository;
        public ReviewService(IOrderRepository orderRepository, IReviewRepository reviewRepository)
        {
            _orderRepository = orderRepository;
            _reviewRepository = reviewRepository;
        }
        public async Task<bool> AddReviewAsync(ReviewRequest reviewRequest, string userId)
        {
            var hasOrder = await _orderRepository.UserHasApprovedOrderForProductAsync(userId, reviewRequest.ProductId);

            if (!hasOrder) return false;

            var alreadyReviews = await _reviewRepository.UserHasReviewedProductAsync(userId, reviewRequest.ProductId);
            if (alreadyReviews) return false;

            var review = reviewRequest.Adapt<Review>();

            await _reviewRepository.AddReviewAsync(review, userId);
            return true;
        }
    }
}
