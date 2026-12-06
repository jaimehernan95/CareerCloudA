using CareerCloud.BusinessLogicLayer;
using CareerCloud.EntityFrameworkDataAccess;
using CareerCloud.gRPC.Protos;
using CareerCloud.Pocos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using System.Threading.Tasks;
using static CareerCloud.gRPC.Protos.SystemCountryCode;

namespace CareerCloud.gRPC.Services
{
    public class SystemCountryCodeService : SystemCountryCodeBase
    {
        private readonly SystemCountryCodeLogic _logic;

        public SystemCountryCodeService()
        {
            _logic = new SystemCountryCodeLogic(new EFGenericRepository<SystemCountryCodePoco>());
        }

        public override Task<SystemCountryCodePayLoad> ReadSystemCountryCode(IdRequestCountryCode request, ServerCallContext context)
        {
            SystemCountryCodePoco poco = _logic.Get(request.Code);
            return Task.FromResult(new SystemCountryCodePayLoad
            {
                Code = poco.Code,
                Name = poco.Name
            });
        }

        public override Task<Empty> CreateSystemCountryCode(SystemCountryCodePayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new SystemCountryCodePoco
                {
                    Code = request.Code,
                    Name = request.Name
                }
            };
            _logic.Add(pocos);
            return Task.FromResult(new Empty());
        }

        public override Task<Empty> UpdateSystemCountryCode(SystemCountryCodePayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new SystemCountryCodePoco
                {
                    Code = request.Code,
                    Name = request.Name
                }
            };
            _logic.Update(pocos);
            return Task.FromResult(new Empty());
        }

        public override Task<Empty> DeleteSystemCountryCode(SystemCountryCodePayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new SystemCountryCodePoco
                {
                    Code = request.Code,
                    Name = request.Name
                }
            };
            _logic.Delete(pocos);
            return Task.FromResult(new Empty());
        }
    }
}
