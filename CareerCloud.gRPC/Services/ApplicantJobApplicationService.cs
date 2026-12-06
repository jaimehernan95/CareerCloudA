using CareerCloud.BusinessLogicLayer;
using CareerCloud.EntityFrameworkDataAccess;
using CareerCloud.gRPC.Protos;
using CareerCloud.Pocos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using System;
using System.Threading.Tasks;
using static CareerCloud.gRPC.Protos.ApplicantJobApplication;

namespace CareerCloud.gRPC.Services
{
    public class ApplicantJobApplicationService : ApplicantJobApplicationBase
    {
        private readonly ApplicantJobApplicationLogic _logic;

        public ApplicantJobApplicationService()
        {
            _logic = new ApplicantJobApplicationLogic(new EFGenericRepository<ApplicantJobApplicationPoco>());
        }

        public override Task<ApplicantJobApplicationPayLoad> ReadApplicantJobApplication(IdRequestJobApplication request, ServerCallContext context)
        {
            ApplicantJobApplicationPoco poco = _logic.Get(Guid.Parse(request.Id));
            return Task.FromResult(new ApplicantJobApplicationPayLoad
            {
                Id = poco.Id.ToString(),
                Applicant = poco.Applicant.ToString(),
                Job = poco.Job.ToString(),
                ApplicationDate = Timestamp.FromDateTime(DateTime.SpecifyKind(poco.ApplicationDate, DateTimeKind.Utc)),
            });
        }

        public override Task<Empty> CreateApplicantJobApplication(ApplicantJobApplicationPayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new ApplicantJobApplicationPoco
                {
                    Id = Guid.Parse(request.Id),
                    Applicant = Guid.Parse(request.Applicant),
                    Job = Guid.Parse(request.Job),
                    ApplicationDate = request.ApplicationDate.ToDateTime()
                }
            };
            _logic.Add(pocos);
            return Task.FromResult(new Empty());
        }

        public override Task<Empty> UpdateApplicantJobApplication(ApplicantJobApplicationPayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new ApplicantJobApplicationPoco
                {
                    Id = Guid.Parse(request.Id),
                    Applicant = Guid.Parse(request.Applicant),
                    Job = Guid.Parse(request.Job),
                    ApplicationDate = request.ApplicationDate.ToDateTime()
                }
            };
            _logic.Update(pocos);
            return Task.FromResult(new Empty());
        }

        public override Task<Empty> DeleteApplicantJobApplication(ApplicantJobApplicationPayLoad request, ServerCallContext context)
        {
            var pocos = new[]
            {
                new ApplicantJobApplicationPoco
                {
                    Id = Guid.Parse(request.Id),
                    Applicant = Guid.Parse(request.Applicant),
                    Job = Guid.Parse(request.Job),
                    ApplicationDate = request.ApplicationDate.ToDateTime()
                }
            };
            _logic.Delete(pocos);
            return Task.FromResult(new Empty());
        }
    }
}
