using huzcodes.Persistence.Interfaces.Mongo;
using Newtonsoft.Json;

namespace Users.Docker.API.Models;

public class UsersCollection : IMongoProviderEntity
{

    [JsonProperty("firstName")]
    public string FirstName { get; set; } = null;
    [JsonProperty("lastName")]
    public string LastName { get; set; } = null;

    public UsersCollection(UsersModel usermodel)
    {
        FirstName = usermodel.FirstName;
        LastName =usermodel.LastName;
     }
}
