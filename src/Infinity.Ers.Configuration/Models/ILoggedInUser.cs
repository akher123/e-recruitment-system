namespace Infinity.Ers.Configuration.Models
{
    public interface ILoggedInUser
    {
        string UserId { get; }
        string UserName { get; }
        string[] UserRoles { get; }
        string[] RoleIds { get; }


    }
}
