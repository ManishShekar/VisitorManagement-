using VisitorWebApi.Core.Models;

namespace VisitorRequestWebAPI.Data.Interfaces
{
    public interface IVisitorRepository
    {
        Task<IEnumerable<VisitorRequest>> GetAllRequests();
        Task<IEnumerable<VisitorRequest>> GetPendingRequests();
        Task<int> AddRequest(VisitorRequest request);
        Task<int> UpdateRequest(VisitorRequest request);
        Task<int> DeleteRequest(int id);
        Task<int> ApproveRequest(int id);
        Task<int> RejectRequest(int id, string remarks);

        Task<VisitorRequest> GetRequestById(int id);
    }
}
