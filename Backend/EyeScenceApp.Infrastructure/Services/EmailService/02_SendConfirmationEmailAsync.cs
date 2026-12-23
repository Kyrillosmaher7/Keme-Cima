using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Shared;
using Microsoft.Extensions.Logging;
using MailKit.Net.Smtp;
using MimeKit;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class EmailService : IEmailService
    {
        public async Task<bool> SendConfirmationEmailAsync(string email, string callbackUrl)
                            {
                                var user = await _userRepository.GetByEmailAsync(email);
                                if (user == null)
                                {
                                    _logger.LogWarning($"Attempted to send confirmation email to non-existent user: {email}");
                                    return false;
                                }

                                var subject = "Confirm your email";
                                var message = $@"
                                                  <html>
                                                  <head>
                                                    <style>
                                                      body {{
                                                        font-family: Arial, sans-serif;
                                                        background-color: #f4f4f4;
                                                        margin: 0;
                                                        padding: 0;
                                                      }}
                                                      .container {{
                                                        max-width: 600px;
                                                        margin: 40px auto;
                                                        background-color: #ffffff;
                                                        padding: 30px;
                                                        border-radius: 8px;
                                                        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
                                                      }}
                                                      .header {{
                                                        text-align: center;
                                                        padding-bottom: 20px;
                                                      }}
                                                      .header h1 {{
                                                        color: #333;
                                                      }}
                                                      .content {{
                                                        font-size: 16px;
                                                        line-height: 1.6;
                                                        color: #555;
                                                      }}
                                                      .btn {{
                                                        display: inline-block;
                                                        margin-top: 25px;
                                                        padding: 12px 25px;
                                                        background-color: #007bff;
                                                        color: #ffffff;
                                                        text-decoration: none;
                                                        border-radius: 5px;
                                                        font-weight: bold;
                                                      }}
                                                      .footer {{
                                                        margin-top: 30px;
                                                        font-size: 12px;
                                                        text-align: center;
                                                        color: #888;
                                                      }}
                                                    </style>
                                                  </head>
                                                  <body>
                                                    <div class='container'>
                                                      <div class='header'>
                                                        <h1>Confirm Your Email</h1>
                                                      </div>
                                                      <div class='content'>
                                                        <p>Hi {user.UserName},</p>
                                                        <p>Thank you for registering! Please confirm your email address by clicking the button below:</p>
                                                        <p style='text-align:center;'>
                                                          <a href='{callbackUrl}' class='btn'>Confirm Email</a>
                                                        </p>
                                                        <p>If you didn’t create an account, you can safely ignore this email.</p>
                                                      </div>
                                                      <div class='footer'>
                                                        &copy; {DateTime.UtcNow.Year} EYE SCENE APPLICATION. All rights reserved.
                                                      </div>
                                                    </div>
                                                  </body>
                                                  </html>";


                                return await SendEmailAsync(email, subject, message);
                            }
    }
}
