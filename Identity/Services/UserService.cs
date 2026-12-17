using AutoMapper;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Dtos.Identity;
using GameStore.Application.Exceptions;
using GameStore.Application.Interfaces.Identity;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Models.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace GameStore.Identity.Services
{
    public class UserService(UserManager<ApplicationUser> userManager, IMapper mapper, ILoggerService<UserService> loggerService) : IUserService
    {
        public async Task<HttpResponseDto<UserDto>> ReadAllAsync()
        {
            var methodName = "UserService.ReadAllAsync";

            try
            {
                loggerService.LogBeginInformation(methodName);

                var applicationUsers = await userManager.GetUsersInRoleAsync(Roles.User.ToString());

                var userDtos = applicationUsers
                    .Select(mapper.Map<UserDto>)
                    .ToArray();

                return loggerService.LogDoneInformation<UserDto>(methodName, userDtos, StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<UserDto>(ex, methodName);
            }
        }

        public async Task<HttpResponseDto<UserDto>> ReadByIdAsync(string id)
        {
            var methodName = "UserService.ReadByIdAsync";

            try
            {
                loggerService.LogBeginInformation(methodName, id);

                if (String.IsNullOrEmpty(id))
                {
                    return loggerService.LogArgumentNullException<UserDto>(new ArgumentNullException(nameof(id)), methodName);
                }

                var applicationUser = await userManager.FindByIdAsync(id);

                if (applicationUser == null)
                {
                    return loggerService.LogNotFoundException<UserDto>(new NotFoundException($"Could not find User with Id {id}."), methodName);
                }

                var userDto = mapper.Map<UserDto>(applicationUser);

                return loggerService.LogDoneInformation<UserDto>(methodName, userDto, StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<UserDto>(ex, methodName);
            }
        }
    }
}
