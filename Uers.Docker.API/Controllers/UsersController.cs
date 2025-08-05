using System.Threading.Tasks;
using huzcodes.Persistence.Interfaces.Mongo;
using Microsoft.AspNetCore.Mvc;
using Users.Docker.API.Models;

namespace Users.Docker.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(IMongoProvider<UsersCollection> provider) : ControllerBase
{
    private readonly IMongoProvider<UsersCollection> _provider = provider;



    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UsersModel usersModel)
    {
        try
        {

            var userEntity = new UsersCollection(usersModel);
            await _provider.CreateAsync(
                userEntity,
                DataConstant.ConnectionString,
                DataConstant.DbName,
                DataConstant.UsersCollection);
            return Ok();

        }
        catch (Exception ex)
        {
            return UnprocessableEntity(ex.Message);
        }
    }
    [HttpGet("/read")]
    public async Task<ActionResult<List<UsersModel>>> ReadUser()
    {
       
        try
        {

            var userData = await _provider.GetAsync(
                DataConstant.ConnectionString,
                DataConstant.DbName,
                DataConstant.UsersCollection);
            var usersModel = userData.Select(user => new UsersModel(user));
            return Ok(usersModel);

        }
        catch (Exception ex)
        {
            return UnprocessableEntity(ex.Message);
        }
    }
}
