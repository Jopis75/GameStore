using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Dtos.Identity;
using GameStore.Application.Exceptions;
using GameStore.Application.Interfaces.Identity;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Models.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ValidationException = FluentValidation.ValidationException;

namespace GameStore.Identity.Services
{
    public class AuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtSecurityService jwtSecurityService,
        IValidator<LoginRequestDto> loginRequestDtoValidator,
        IValidator<RegistrationRequestDto> registrationRequestDtoValidator,
        ILoggerService<AuthenticationService> loggerService) : IAuthenticationService
    {
        public async Task<HttpResponseDto<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            var methodName = "AuthenticationService.LoginAsync";

            try
            {
                loggerService.LogBeginInformation(methodName, loginRequestDto);

                if (loginRequestDto == null)
                {
                    return loggerService.LogArgumentNullException<LoginResponseDto>(new ArgumentNullException(nameof(loginRequestDto)), methodName);
                }

                var validationResult = await loginRequestDtoValidator.ValidateAsync(loginRequestDto, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<LoginResponseDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var applicationUser = await userManager.FindByEmailAsync(loginRequestDto.UserName);

                if (applicationUser == null)
                {
                    return loggerService.LogNotFoundException<LoginResponseDto>(new NotFoundException($"Could not find User with UserName {loginRequestDto.UserName}."), methodName);
                }

                var signInResult = await signInManager.CheckPasswordSignInAsync(applicationUser, loginRequestDto.Password, loginRequestDto.LockoutOnFailure);

                if (!signInResult.Succeeded)
                {
                    string message;

                    if (signInResult.IsLockedOut)
                    {
                        message = $"The user {loginRequestDto.UserName} is locked out.";
                    }
                    else if (signInResult.IsNotAllowed)
                    {
                        message = $"The user {loginRequestDto.UserName} is not allowed to sign-in.";
                    }
                    else if (signInResult.RequiresTwoFactor)
                    {
                        message = $"The user {loginRequestDto.UserName} requires two factor authentication.";
                    }
                    else
                    {
                        message = $"The user {loginRequestDto.UserName} failed to sign-in.";
                    }

                    return loggerService.LogBadRequestException<LoginResponseDto>(new BadRequestException(message), methodName);
                }

                var jwtSecurityToken = await jwtSecurityService.CreateTokenAsync(applicationUser);

                var loginResponseDto = new LoginResponseDto
                {
                    UserId = applicationUser.Id,
                    JwtSecurityToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    UserName = applicationUser.UserName,
                    Email = applicationUser.Email
                };

                return loggerService.LogDoneInformation<LoginResponseDto>(methodName, loginResponseDto, StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<LoginResponseDto>(ex, methodName);
            }
        }

        public async Task<HttpResponseDto<RegistrationResponseDto>> RegisterAsync(RegistrationRequestDto registrationRequestDto, CancellationToken cancellationToken)
        {
            var methodName = "AuthenticationService.RegisterAsync";

            try
            {
                loggerService.LogBeginInformation(methodName, registrationRequestDto);

                if (registrationRequestDto == null)
                {
                    return loggerService.LogArgumentNullException<RegistrationResponseDto>(new ArgumentNullException(nameof(registrationRequestDto)), methodName);
                }

                var validationResult = await registrationRequestDtoValidator.ValidateAsync(registrationRequestDto, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<RegistrationResponseDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var applicationUser = new ApplicationUser
                {
                    UserName = registrationRequestDto.UserName,
                    FirstName = registrationRequestDto.FirstName,
                    LastName = registrationRequestDto.LastName,
                    Email = registrationRequestDto.Email,
                    EmailConfirmed = true
                };

                var identityResult = await userManager.CreateAsync(applicationUser, registrationRequestDto.Password);

                if (!identityResult.Succeeded)
                {
                    var stringBuilder = new StringBuilder();

                    foreach (var error in identityResult.Errors)
                    {
                        stringBuilder.AppendLine($"{error.Code}: {error.Description}");
                    }

                    return loggerService.LogBadRequestException<RegistrationResponseDto>(new BadRequestException(stringBuilder.ToString()), methodName);
                }

                await userManager.AddToRoleAsync(applicationUser, registrationRequestDto.Role.ToString());

                var registrationResponseDto = new RegistrationResponseDto
                {
                    UserId = applicationUser.Id
                };

                return loggerService.LogDoneInformation<RegistrationResponseDto>(methodName, registrationResponseDto, StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<RegistrationResponseDto>(ex, methodName);
            }
        }
    }
}
