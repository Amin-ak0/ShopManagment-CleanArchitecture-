//using Application.Interfaces;
//using Microsoft.IdentityModel.JsonWebTokens;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;

//namespace Infrastructure.Repositories
//{
//    public class CurrentUserService : ICurrentUserService
//    {
//        public Guid UserId { get; }
//        public string Username { get; }
//        public string Role { get; }

//        public CurrentUserService(IHttpContextAccessor accessor)
//        {
//            var user = accessor.HttpContext?.User;

//            if (user != null)
//            {
//                var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
//                         ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);

//                if (id != null)
//                    UserId = Guid.Parse(id);

//                Username = user.FindFirstValue("username");
//                Role = user.FindFirstValue(ClaimTypes.Role);
//            }
//        }
//    }
//}
