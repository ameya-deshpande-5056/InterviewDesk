using InterviewDesk.Application.Authentication;
using InterviewDesk.Domain.Users;

namespace InterviewDesk.Application.Abstractions;

public interface IAccessTokenGenerator
{
    AccessToken Generate(User user);
}
