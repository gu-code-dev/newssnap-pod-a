namespace NewsSnap.Infrastructure.Identity;

public interface IAccessTokenIssuer
{
    string Issue(UserAccount user);
}