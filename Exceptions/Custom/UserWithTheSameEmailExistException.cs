
namespace API.Exceptions.Custom
{
    public class UserWithTheSameEmailExistException(string message):Exception(message){}
}