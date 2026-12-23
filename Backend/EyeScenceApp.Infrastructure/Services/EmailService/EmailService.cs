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
            

            

            
                    

                    

                    
                    
                    
                        private readonly EmailSettings _emailSettings;
                        private readonly ILogger<EmailService> _logger;
                        private readonly IApplicationUserRepository _userRepository;




                    


                    


            

        public EmailService(
                            EmailSettings emailSettings,
                            ILogger<EmailService> logger,
                            IApplicationUserRepository userRepository)
                        {
                            _emailSettings = emailSettings ?? throw new ArgumentNullException(nameof(emailSettings));
                            _logger = logger;
                            _userRepository = userRepository;
                        }
    }
}
