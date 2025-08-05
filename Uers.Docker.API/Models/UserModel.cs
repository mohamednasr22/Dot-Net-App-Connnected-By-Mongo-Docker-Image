namespace Users.Docker.API.Models;
public class UsersModel
{
    public string? Id { get; set; }
    public string FirstName { get; set; } = null;
    public string LastName { get; set; } = null;
    public UsersModel() { }

    public UsersModel(UsersCollection user)
    {
        FirstName = user.FirstName;
        LastName = user.LastName;
        Id = user.Id;
    }
}