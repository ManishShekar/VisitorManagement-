using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
using VisitorRequestWebAPI.Data.Interfaces;
using VisitorWebApi.Core.Models;

namespace VisitorWebApi.Data.Repositories
{
    public class VisitorRepository : IVisitorRepository
    {
        private readonly DbConnectionFactory _factory;

        private readonly ILogger<VisitorRepository> _logger;

        public VisitorRepository(
            DbConnectionFactory factory,
            ILogger<VisitorRepository> logger)
        {
            _factory = factory;

            _logger = logger;
        }

        public async Task<IEnumerable<VisitorRequest>> GetAllRequests()
        {
            try
            {
              

                using var connection =
                    _factory.CreateConnection();

                return await connection.QueryAsync<VisitorRequest>(
                    "GetVisitorRequests_SP",
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while fetching all visitor requests"
                );

                throw;
            }
        }

        public async Task<IEnumerable<VisitorRequest>> GetPendingRequests()
        {
            try
            {
            
                using var connection =
                    _factory.CreateConnection();

                return await connection.QueryAsync<VisitorRequest>(
                    "GetPendingVisitorRequests_SP",
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while fetching pending requests"
                );

                throw;
            }
        }

        public async Task<int> AddRequest(
            VisitorRequest request)
        {
            try
            {
               
                using var connection =
                    _factory.CreateConnection();

                return await connection.ExecuteAsync(
                    "AddVisitorRequest_SP",
                    new
                    {
                        request.VisitorName,
                        request.MobileNumber,
                        request.CompanyName,
                        request.PersonToMeet,
                        request.Purpose,
                        request.VisitDate
                    },
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while adding visitor request"
                );

                throw;
            }
        }

        public async Task<int> UpdateRequest(
            VisitorRequest request)
        {
            try
            {
               

                using var connection =
                    _factory.CreateConnection();

                return await connection.ExecuteAsync(
                    "UpdateVisitorRequest_SP",
                    new
                    {
                        request.RequestId,
                        request.VisitorName,
                        request.MobileNumber,
                        request.CompanyName,
                        request.PersonToMeet,
                        request.Purpose,
                        request.VisitDate
                    },
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while updating visitor request"
                );

                throw;
            }
        }

        public async Task<int> DeleteRequest(int id)
        {
            try
            {
                _logger.LogInformation(
                    "Deleting visitor request {RequestId}",
                    id
                );

                using var connection =
                    _factory.CreateConnection();

                return await connection.ExecuteAsync(
                    "DeleteVisitorRequest_SP",
                    new
                    {
                        RequestId = id
                    },
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while deleting visitor request"
                );

                throw;
            }
        }

        public async Task<int> ApproveRequest(int id)
        {
            try
            {
                _logger.LogInformation(
                    "Approving visitor request {RequestId}",
                    id
                );

                using var connection =
                    _factory.CreateConnection();

                return await connection.ExecuteAsync(
                    "ApproveVisitorRequest_SP",
                    new
                    {
                        RequestId = id
                    },
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while approving visitor request"
                );

                throw;
            }
        }

        public async Task<int> RejectRequest(
            int id,
            string remarks)
        {
            try
            {
                _logger.LogInformation(
                    "Rejecting visitor request {RequestId}",
                    id
                );

                using var connection =
                    _factory.CreateConnection();

                return await connection.ExecuteAsync(
                    "RejectVisitorRequest_SP",
                    new
                    {
                        RequestId = id,
                        Remarks = remarks
                    },
                    commandType: CommandType.StoredProcedure
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while rejecting visitor request"
                );

                throw;
            }
        }

        public async Task<VisitorRequest> GetRequestById(int id)
        {
            try
            {
                _logger.LogInformation(
                    "Fetching visitor request by id {RequestId}",
                    id
                );

                using var connection =
                    _factory.CreateConnection();

                return await connection
                    .QueryFirstOrDefaultAsync<VisitorRequest>(
                        "GetVisitorRequestById_SP",
                        new
                        {
                            RequestId = id
                        },
                        commandType: CommandType.StoredProcedure
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while fetching visitor request by id"
                );

                throw;
            }
        }
    }
}