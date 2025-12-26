using Application.Interfaces;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserHandler:IRequestHandler<RegisterUserCommand,string>
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwt;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(IUserRepository userRepo, IJwtService jwt, IPasswordHasher passwordHasher)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var exists = await _userRepo.GetByUsernameAsync(request.Username);
            if (exists != null)
                throw new Exception("Username already exists.");

            var user = new User
            {
                Username = request.Username,
                PasswordHash = _passwordHasher.Hash(request.Password),
                Role = "User"
            };

            await _userRepo.AddAsync(user);
            
            return _jwt.GenerateToken(user.Id,user.Username,user.Role);
        }
    }
}
