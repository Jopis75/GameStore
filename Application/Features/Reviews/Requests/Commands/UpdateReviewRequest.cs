using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Reviews.Requests.Commands
{
    public class UpdateReviewRequest : IRequest<HttpResponseDto<ReviewDto>>
    {
        public int? ConsoleId { get; set; }

        // Grade between 0 and 100.
        public int Grade { get; set; }

        public int Id { get; set; }

        public DateTime ReviewDate { get; set; }

        public string ReviewText { get; set; } = String.Empty;

        public int? VideoGameId { get; set; }
    }
}
