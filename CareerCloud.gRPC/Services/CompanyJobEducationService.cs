using CareerCloud.BusinessLogicLayer;
using CareerCloud.EntityFrameworkDataAccess;
using CareerCloud.gRPC.Protos;
using CareerCloud.Pocos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static CareerCloud.gRPC.Protos.CompanyJobEducation;

namespace CareerCloud.gRPC.Services
{
    public class CompanyJobEducationService : CompanyJobEducationBase
    {

        private readonly CompanyJobEducationLogic _logic;

        public CompanyJobEducationService()
        {
            _logic = new CompanyJobEducationLogic(new EFGenericRepository<CompanyJobEducationPoco>());
        }

        public override Task<CompanyJobEducationPayLoad> ReadCompanyJobEducation(IdRequestJobEducation request, ServerCallContext context)
        {
            CompanyJobEducationPoco poco = _logic.Get(Guid.Parse(request.Id));
            return Task.FromResult(new CompanyJobEducationPayLoad()
            {

                Id = poco.Id.ToString(),
                Job = poco.Job.ToString(),
                Major = poco.Major,
                Importance = poco.Importance
            });
        }
        public override Task<Empty> CreateCompanyJobEducation(CompanyJobEducationPayLoad request, ServerCallContext context)
        {
            CompanyJobEducationPoco[] pocos = new CompanyJobEducationPoco[] { new CompanyJobEducationPoco(){
                Id = Guid.Parse(request.Id),
                Job = Guid.Parse(request.Job),
                Major = request.Major,
                Importance = (short) request.Importance
                }
             };
            _logic.Add(pocos);

            return Task.FromResult(new Empty());
        }

        public override Task<Empty> UpdateCompanyJobEducation(CompanyJobEducationPayLoad request, ServerCallContext context)
        {
            CompanyJobEducationPoco[] pocos = new CompanyJobEducationPoco[] { new CompanyJobEducationPoco(){
                Id = Guid.Parse(request.Id),
                Job = Guid.Parse(request.Job),
                Major = request.Major,
                Importance = (short) request.Importance
                }
             };
            _logic.Update(pocos);

            return Task.FromResult(new Empty());
        }
        public override Task<Empty> DeleteCompanyJobEducation(CompanyJobEducationPayLoad request, ServerCallContext context)
        {
            CompanyJobEducationPoco[] pocos = new CompanyJobEducationPoco[] { new CompanyJobEducationPoco(){
                Id = Guid.Parse(request.Id),
                Job = Guid.Parse(request.Job),
                Major = request.Major,
                Importance = (short) request.Importance
                }
             };
            _logic.Delete(pocos);

            return Task.FromResult(new Empty());
        }

    }

}