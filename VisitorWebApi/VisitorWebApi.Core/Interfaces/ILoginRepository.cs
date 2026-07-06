using VisitorWebApi.Core.Models;

namespace VisitorRequestWebAPI.Data.Interfaces
{
    public interface ILoginRepository
    {
        Task<LoginModel?> CheckLogin(string username, string password);
    }
}