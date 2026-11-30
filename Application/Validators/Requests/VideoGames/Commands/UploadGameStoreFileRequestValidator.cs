using FluentValidation;
using GameStore.Application.Features.VideoGames.Requests.Commands;
using GameStore.Application.Validators.General;

namespace GameStore.Application.Validators.Requests.VideoGames.Commands
{
    public class UploadGameStoreFileRequestValidator : AbstractValidator<UploadGameStoreFileRequest>
    {
        public UploadGameStoreFileRequestValidator()
        {
            RuleFor(uploadGameStoreRequest => uploadGameStoreRequest.FormFile)
                .NotNull()
                .SetValidator(uploadGameStoreRequest => new FormFileValidator());
        }
    }
}
