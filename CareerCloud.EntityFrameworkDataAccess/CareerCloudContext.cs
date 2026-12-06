using CareerCloud.Pocos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace CareerCloud.EntityFrameworkDataAccess
{
    public class CareerCloudContext : DbContext
    {
        public CareerCloudContext()
        {
        }

        public CareerCloudContext(DbContextOptions<CareerCloudContext> options) : base(options)
        {
        }

        public DbSet<ApplicantEducationPoco> ApplicantEducations { get; set; }
        public DbSet<ApplicantJobApplicationPoco> ApplicantJobApplications { get; set; }
        public DbSet<ApplicantProfilePoco> ApplicantProfiles { get; set; }
        public DbSet<ApplicantResumePoco> ApplicantResumes { get; set; }
        public DbSet<ApplicantSkillPoco> ApplicantSkills { get; set; }
        public DbSet<ApplicantWorkHistoryPoco> ApplicantWorkHistory { get; set; }
        public DbSet<CompanyDescriptionPoco> CompanyDescriptions { get; set; }
        public DbSet<CompanyJobDescriptionPoco> CompanyJobDescriptions { get; set; }
        public DbSet<CompanyJobEducationPoco> CompanyJobEducations { get; set; }
        public DbSet<CompanyJobPoco> CompanyJobs { get; set; }
        public DbSet<CompanyJobSkillPoco> CompanyJobSkills { get; set; }
        public DbSet<CompanyLocationPoco> CompanyLocations { get; set; }
        public DbSet<CompanyProfilePoco> CompanyProfiles { get; set; }
        public DbSet<SecurityLoginPoco> SecurityLogins { get; set; }
        public DbSet<SecurityLoginsLogPoco> SecurityLoginsLog { get; set; }
        public DbSet<SecurityLoginsRolePoco> SecurityLoginsRoles { get; set; }
        public DbSet<SecurityRolePoco> SecurityRoles { get; set; }
        public DbSet<SystemCountryCodePoco> SystemCountryCodes { get; set; }
        public DbSet<SystemLanguageCodePoco> SystemLanguageCodes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string useInMemEnv = Environment.GetEnvironmentVariable("CAREERCLOUD_USE_INMEMORY");
                string path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

                if (string.Equals(useInMemEnv, "true", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(useInMemEnv, "1", StringComparison.OrdinalIgnoreCase) ||
                    !File.Exists(path))
                {
                    optionsBuilder.UseInMemoryDatabase("CareerCloudDb");
                }
                else
                {
                    var root = new ConfigurationBuilder()
                        .AddJsonFile(path, optional: false)
                        .Build();

                    string useInMemCfg = root["UseInMemory"];
                    string connStr = root.GetSection("ConnectionStrings").GetSection("DataConnection").Value;

                    if (string.Equals(useInMemCfg, "true", StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrWhiteSpace(connStr))
                    {
                        optionsBuilder.UseInMemoryDatabase("CareerCloudDb");
                    }
                    else
                    {
                        optionsBuilder.UseSqlServer(connStr);
                    }
                }
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicantEducationPoco>(entity =>
            {
                entity.HasOne(e => e.ApplicantProfile)
                    .WithMany(p => p.ApplicantEducations)
                    .HasForeignKey(e => e.Applicant);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<ApplicantProfilePoco>(entity =>
            {
                entity.HasOne(e => e.SecurityLogin)
                    .WithMany(p => p.ApplicantProfiles)
                    .HasForeignKey(e => e.Login);
                entity.HasOne(e => e.SystemCountryCode)
                    .WithMany(p => p.ApplicantProfiles)
                    .HasForeignKey(e => e.Country);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<ApplicantResumePoco>(entity =>
            {
                entity.HasOne(e => e.ApplicantProfile)
                    .WithMany(p => p.ApplicantResumes)
                    .HasForeignKey(e => e.Applicant);
            });

            modelBuilder.Entity<ApplicantSkillPoco>(entity =>
            {
                entity.HasOne(e => e.ApplicantProfile)
                    .WithMany(p => p.ApplicantSkills)
                    .HasForeignKey(e => e.Applicant);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<ApplicantJobApplicationPoco>(entity =>
            {
                entity.HasOne(e => e.ApplicantProfile)
                    .WithMany(p => p.ApplicantJobApplications)
                    .HasForeignKey(e => e.Applicant);
                entity.HasOne(e => e.CompanyJob)
                    .WithMany(p => p.ApplicantJobApplications)
                    .HasForeignKey(e => e.Job);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<ApplicantWorkHistoryPoco>(entity =>
            {
                entity.HasOne(e => e.ApplicantProfile)
                    .WithMany(p => p.ApplicantWorkHistorys)
                    .HasForeignKey(e => e.Applicant);
                entity.HasOne(e => e.SystemCountryCode)
                    .WithMany(p => p.ApplicantWorkHistories)
                    .HasForeignKey(e => e.CountryCode);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<SecurityLoginPoco>(entity =>
            {
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<SecurityLoginsLogPoco>(entity =>
            {
                entity.HasOne(e => e.SecurityLogin)
                    .WithMany(p => p.SecurityLoginsLogs)
                    .HasForeignKey(e => e.Login);
            });

            modelBuilder.Entity<SecurityLoginsRolePoco>(entity =>
            {
                entity.HasOne(e => e.SecurityLogin)
                    .WithMany(p => p.SecurityLoginsRoles)
                    .HasForeignKey(e => e.Login);
                entity.HasOne(e => e.SecurityRole)
                    .WithMany(p => p.SecurityLoginsRoles)
                    .HasForeignKey(e => e.Role);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyProfilePoco>(entity =>
            {
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyDescriptionPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyProfile)
                    .WithMany(p => p.CompanyDescriptions)
                    .HasForeignKey(e => e.Company);
                entity.HasOne(e => e.SystemLanguageCode)
                    .WithMany(p => p.CompanyDescriptions)
                    .HasForeignKey(e => e.LanguageId);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyJobPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyProfile)
                    .WithMany(p => p.CompanyJobs)
                    .HasForeignKey(e => e.Company);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyJobSkillPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyJob)
                    .WithMany(p => p.CompanyJobSkills)
                    .HasForeignKey(e => e.Job);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyJobEducationPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyJob)
                    .WithMany(p => p.CompanyJobEducations)
                    .HasForeignKey(e => e.Job);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyJobDescriptionPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyJob)
                    .WithMany(p => p.CompanyJobDescriptions)
                    .HasForeignKey(e => e.Job);
                entity.Ignore(e => e.TimeStamp);
            });

            modelBuilder.Entity<CompanyLocationPoco>(entity =>
            {
                entity.HasOne(e => e.CompanyProfile)
                    .WithMany(p => p.CompanyLocations)
                    .HasForeignKey(e => e.Company);
                entity.HasOne(e => e.SystemCountryCode)
                    .WithMany(p => p.CompanyLocations)
                    .HasForeignKey(e => e.CountryCode);
                entity.Ignore(e => e.TimeStamp);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
