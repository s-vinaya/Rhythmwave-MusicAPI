using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<Review> CreateReviewAsync(Review review)
        {
            review.ReviewDate = DateTime.Now;
            review.IsVerified = false; // default
            return await _reviewRepository.AddReviewAsync(review);
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _reviewRepository.GetAllReviewsAsync();
        }

        public async Task<Review?> GetReviewByIdAsync(int reviewId)
        {
            return await _reviewRepository.GetReviewByIdAsync(reviewId);
        }

        public async Task<Review> UpdateReviewAsync(Review review)
        {
            return await _reviewRepository.UpdateReviewAsync(review);
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            return await _reviewRepository.DeleteReviewAsync(reviewId);
        }
    }
}
