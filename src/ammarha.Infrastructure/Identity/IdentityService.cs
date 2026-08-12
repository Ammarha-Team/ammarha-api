using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using ammarha.Infrastructure.Authentication;
using Azure.Core;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ammarha.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUrlGenerator _urlGenerator;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly JwtOptions _jwtOptions;

        public IdentityService(UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            IUrlGenerator urlGenerator,
            IEmailService emailService,
            IJwtService jwtService,
            IOptions<JwtOptions> jwtOptions)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _urlGenerator = urlGenerator;
            _emailService = emailService;
            _jwtService = jwtService;
            _jwtOptions = jwtOptions.Value;
        }

        public async Task<Result<string>> RegisterAsync(RegistrationRequest request, string role)
        {
            if (await _userManager.FindByEmailAsync(request.Email) is not null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.EmailAlreadyRegistered",
                              "Email is already registered!",
                              ErrorType.Validation)
                });
            }

            var user = new ApplicationUser
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email,
                Location = request.Location,
                PhoneNumber = request.PhoneNumber,
                Role = Enum.Parse<UserRole>(role),
                CreatedAt = DateTime.UtcNow
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => new Error("Auth.UserCreationFailed", e.Description, ErrorType.Failure))
                    .ToList();

                return Result<string>.Failure(errors);
            }

            if(role == UserRole.Technician.ToString())
            {
                var technician = new Technician
                {
                    UserId = user.Id,
                    ProfessionId = request.ProfessionId,
                    YearsOfExperience = request.YearsOfExperience
                };
                await _unitOfWork.TechnicianRepository.AddAsync(technician);
            }
            await _unitOfWork.SaveAsync();
            await _userManager.AddToRoleAsync(user, role);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var confirmationLink =
                _urlGenerator.GenerateEmailConfirmationLink(user.Id, token);

            var email = new Email
            {
                To = user.Email,
                Subject = "Confirm your email address",
                Body = $"Please confirm your email by clicking the following link:\n{confirmationLink}\n\nIf you did not create this account, you can safely ignore this email.",
                HtmlBody = $@"
                    <div style='font-family:Arial,sans-serif; line-height:1.6;'>
                        <h2>Welcome!</h2>
                        <p>Thank you for signing up. Please confirm your email address to activate your account.</p>
                        
                        <p>
                            <a href='{confirmationLink}' 
                               style='display:inline-block; padding:10px 16px; background:#007bff; color:#fff; 
                                      text-decoration:none; border-radius:5px;'>
                                Confirm Email
                            </a>
                        </p>

                        <p style='color:#666; font-size:12px;'>
                            If you did not create this account, you can ignore this email.
                        </p>
                    </div>"
            };

            await _emailService.SendAsync(email);

            return Result<string>.Success("Registration successful. Please confirm your email.");
        }

        public async Task<Result<string>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.UserNotFound", "User not found", ErrorType.NotFound)
                });
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => new Error("Auth.InvalidToken", e.Description, ErrorType.Validation))
                    .ToList();

                return Result<string>.Failure(errors);
            }

            return Result<string>.Success("Email confirmed successfully");
        }

        public async Task<Result<string>> ResendConfirmationEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.UserNotFound", "User not found", ErrorType.NotFound)
                });
            }

            if (user.EmailConfirmed)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.EmailAlreadyConfirmed", "Email is already confirmed", ErrorType.Validation)
                });
            }

            if (user.EmailConfirmationRetryCount >= 5 &&
                user.LastEmailSentOn.HasValue &&
                user.LastEmailSentOn.Value.AddHours(1) > DateTime.UtcNow)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.EmailRetryLimitExceeded",
                              "You have exceeded the number of confirmation email requests. Please try again later.",
                              ErrorType.Validation)
                });
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = _urlGenerator.GenerateEmailConfirmationLink(user.Id, token);

            var emailMessage = new Email
            {
                To = user.Email,
                Subject = "Confirm your email",
                Body = $"Click here to confirm your email: {confirmationLink}",
                HtmlBody = $"<p>Click <a href='{confirmationLink}'>here</a> to confirm your email!</p>"
            };

            await _emailService.SendAsync(emailMessage);

            user.EmailConfirmationRetryCount++;
            user.LastEmailSentOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result<string>.Success("Confirmation email has been sent.");
        }

        public async Task<Result<AuthResponse>> LoginAsync(AuthRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Result<AuthResponse>.Failure(new List<Error>{
                    new Error("Auth.InvalidCredentials",
                    "Email or password is incorrect!"
                    , ErrorType.Validation)
                });
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                return Result<AuthResponse>.Failure(new List<Error>
                {
                    new Error("Auth.EmailNotConfirmed",
                              "Email is not confirmed. Please confirm your email before logging in.",
                              ErrorType.Validation)
                });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userTokenData = new UserTokenData
            {
                Id = user.Id,
                Email = user.Email!,
                Roles = roles.ToList()
            };
            var accessToken = await _jwtService.GenerateAccessToken(userTokenData);

            var oldRefreshToken = user.RefreshTokens
                .FirstOrDefault(t => t.RevokedOn == null && t.ExpiresOn > DateTime.UtcNow);

            if (oldRefreshToken != null)
            {
                oldRefreshToken.RevokedOn = DateTime.UtcNow;
            }

            var plainToken = _jwtService.GenerateRefreshToken(out var refreshToken);
            user.RefreshTokens.Add(refreshToken);
            //user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var response = new AuthResponse
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Token = accessToken,
                Roles = roles.ToList(),
                IsAuthenticated = true,
                RefreshToken = plainToken,
                RefreshTokenExpiration = refreshToken.ExpiresOn,
                Message = "Login successful"
            };

            return Result<AuthResponse>.Success(response);
        }

        public async Task<Result<AuthResponse>> RefreshTokenAsync(string plainToken)
        {
            if (string.IsNullOrEmpty(plainToken))
            {
                return Result<AuthResponse>.Failure(new List<Error>
                {
                    new Error("Auth.RefreshTokenMissing",
                              "Refresh token is missing.",
                              ErrorType.Validation)
                });
            }

            var tokenHash = ComputeSha256Hash(plainToken);

            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .SingleOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t =>
                        t.Token == tokenHash &&
                        t.RevokedOn == null &&
                        t.ExpiresOn > DateTime.UtcNow));

            if (user is null)
            {
                return Result<AuthResponse>.Failure(new List<Error>
                {
                    new Error("Auth.InvalidToken",
                              "Invalid token",
                              ErrorType.NotFound)
                });
            }

            var oldRefreshToken = user.RefreshTokens
                .SingleOrDefault(t => t.Token == tokenHash);

            if (oldRefreshToken != null)
            {
                oldRefreshToken.RevokedOn = DateTime.UtcNow;
            }

            var newPlainToken = _jwtService.GenerateRefreshToken(out var newRefreshToken);
            user.RefreshTokens.Add(newRefreshToken);
            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var userTokenData = new UserTokenData
            {
                Id = user.Id,
                Email = user.Email!,
                Roles = roles.ToList()
            };
            var jwtToken = await _jwtService.GenerateAccessToken(userTokenData);

            

            AuthResponse response = new AuthResponse
            {
                Id = user.Id,
                Token = jwtToken,
                //ExpiresOn = jwtToken.ValidTo,
                Email = user.Email,
                FullName = user.FullName,
                Roles = roles.ToList(),
                IsAuthenticated = true,
                RefreshToken = newPlainToken,
                RefreshTokenExpiration = newRefreshToken.ExpiresOn,
                Message = "Token refreshed successfully"
            };

            return Result<AuthResponse>.Success(response);
        }

        public async Task<Result<string>> LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.AlreadyLoggedOut",
                              "User already logged out",
                              ErrorType.Validation)
                });
            }

            var tokenHash = ComputeSha256Hash(refreshToken);

            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .SingleOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t =>
                        t.Token == tokenHash &&
                        t.RevokedOn == null &&
                        t.ExpiresOn > DateTime.UtcNow));

            if (user is null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.InvalidToken",
                              "Invalid token",
                              ErrorType.NotFound)
                });
            }

            var token = user.RefreshTokens.Single(t => t.Token == tokenHash);

            token.RevokedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return Result<string>.Success("Logged out successfully");
        }

        public async Task<Result<string>> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.UserNotFound", "User not found", ErrorType.NotFound)
                });
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.EmailNotConfirmed", "Email is not confirmed", ErrorType.Validation)
                });
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var resetLink = _urlGenerator.GeneratePasswordResetLink(user.Id, token);

            var emailMessage = new Email
            {
                To = user.Email,
                Subject = "Reset your password",
                Body = $"Click here to reset your password: {resetLink}",
                HtmlBody = $"<p>Click <a href='{resetLink}'>here</a> to reset your password</p>"
            };

            await _emailService.SendAsync(emailMessage);

            return Result<string>.Success("Password reset email has been sent.");
        }

        public async Task<Result<string>> ResetPasswordAsync(Application.Common.Models.ResetPasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user is null)
            {
                return Result<string>.Failure(new List<Error>
                {
                    new Error("Auth.UserNotFound", "User not found", ErrorType.NotFound)
                });
            }

            var tokenFromQuery = HttpUtility.UrlDecode(request.Token);
            var result = await _userManager.ResetPasswordAsync(user, tokenFromQuery, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => new Error("Auth.PasswordResetFailed", e.Description, ErrorType.Validation))
                    .ToList();

                return Result<string>.Failure(errors);
            }

            return Result<string>.Success("Password has been reset successfully.");
        }

        public async Task<Result<AuthResponse>> SignInWithGoogleAsync(GoogleSignInRequest request, string role)
        {
            if (string.IsNullOrEmpty(request.IdToken))
            {
                return Result<AuthResponse>.Failure(new List<Error>
                {
                    new Error("Auth.InvalidToken", "ID Token cannot be null or empty", ErrorType.Validation)
                });
            }

            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _jwtOptions.GoogleClientId }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);
            }
            catch (Exception ex)
            {
                return Result<AuthResponse>.Failure(new List<Error>
                {
                    new Error("Auth.InvalidGoogleToken", "Invalid Google ID token: " + ex.Message, ErrorType.Validation)
                });
            }

            var user = await _userManager.FindByEmailAsync(payload.Email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    Email = payload.Email,
                    UserName = payload.Email,
                    FullName = $"{payload.GivenName} {payload.FamilyName}",
                    Location = request.Location,
                    EmailConfirmed = true,
                    Role = Enum.Parse<UserRole>(role),
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await _userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                {
                    var errors = createResult.Errors
                        .Select(e => new Error("Auth.UserCreationFailed", e.Description, ErrorType.Failure))
                        .ToList();

                    return Result<AuthResponse>.Failure(errors);
                }
                if (role == UserRole.Technician.ToString())
                {
                    var technician = new Technician
                    {
                        UserId = user.Id,
                        ProfessionId = request.ProfessionId,
                        YearsOfExperience = request.YearsOfExperience
                    };
                    await _unitOfWork.TechnicianRepository.AddAsync(technician);
                }
                await _unitOfWork.SaveAsync();
                await _userManager.AddToRoleAsync(user, role);

                var email = new Email
                {
                    To = user.Email,
                    Subject = "Welcome to Ammarha 🚀",
                    Body = $@"
                        Welcome to Ammarha!
                        
                        Hi {user.UserName},
                        
                        We're excited to have you join our community.
                        
                        You can now explore opportunities, build connections, and start growing your journey with us.
                        
                        If you have any questions, feel free to reach out to our support team.
                        
                        — The Ammarha Team
                        ",

                    HtmlBody = $@"
                        <div style='font-family: Arial, sans-serif; padding:20px; background-color:#f4f6f9;'>
                            <div style='max-width:600px; margin:auto; background:white; padding:30px; border-radius:8px;'>
                                <h2 style='color:#2c3e50;'>Welcome to Ammarha 🚀</h2>
                                <p>Hi <strong>{user.UserName}</strong>,</p>
                                <p>
                                    We're excited to have you join our community.
                                </p>
                                <p>
                                    You can now explore opportunities, build connections, and start growing your journey with us.
                                </p>
                                <p>
                                    If you have any questions, feel free to reach out to our support team.
                                </p>
                                <hr style='margin:30px 0;'/>
                                <p style='color:gray; font-size:14px;'>
                                    — The Ammarha Team
                                </p>
                            </div>
                        </div>"
                };

                await _emailService.SendAsync(email);

            }


            var roles = await _userManager.GetRolesAsync(user);
            var userTokenData = new UserTokenData
            {
                Id = user.Id,
                Email = user.Email!,
                Roles = roles.ToList()
            };
            var jwtSecurityToken = await _jwtService.GenerateAccessToken(userTokenData);

            var oldRefreshToken = user.RefreshTokens
                .FirstOrDefault(t => t.RevokedOn == null && t.ExpiresOn > DateTime.UtcNow);

            if (oldRefreshToken != null)
            {
                oldRefreshToken.RevokedOn = DateTime.UtcNow;
            }

            var plainToken = _jwtService.GenerateRefreshToken(out var refreshToken);
            user.RefreshTokens.Add(refreshToken);
            await _userManager.UpdateAsync(user);

            var response = new AuthResponse
            {
                Id = user.Id,
                Email = user.Email,
                Token = jwtSecurityToken,
                Roles = roles.ToList(),
                IsAuthenticated = true,
                RefreshToken = plainToken,
                RefreshTokenExpiration = refreshToken.ExpiresOn,
                Message = "Google Sign-In successful"
            };

            return Result<AuthResponse>.Success(response);
        }

        private string ComputeSha256Hash(string rawData)
        {
            if (string.IsNullOrEmpty(rawData))
                throw new ArgumentException("Token cannot be null or empty", nameof(rawData));

            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData)));
        }

        public async Task<(string FullName, string? ProfilePictureUrl)> GetUserDetailsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (string.Empty, null);
            return (user.FullName, user.ProfilePictureUrl);
        }
    }
}
