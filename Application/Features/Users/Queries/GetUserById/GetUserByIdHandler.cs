using Application.Features.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Users.Queries.GetUserById;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IDapperService _dapper;

    public GetUserByIdHandler(IDapperService dapper)
    {
        _dapper = dapper;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT 
                Id,
                Username,
                Role
            FROM Users
            WHERE Id = @Id
            """;

        var user = await _dapper.QuerySingleAsync<UserDto>(
            sql,
            new { request.Id });

        if (user == null)
            throw new Exception("User not found.");

        return user;
    }
}
