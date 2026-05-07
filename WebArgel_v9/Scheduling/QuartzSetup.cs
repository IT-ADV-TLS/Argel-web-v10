using Quartz;
using WebArgel_v9.Jobs;

namespace WebArgel_v9.Scheduling
{
    public static class QuartzSetup
    {
        public static IServiceCollection AddQuartzScheduling(this IServiceCollection services)
        {
            services.AddQuartz(q =>
            {
                var jobKey = new JobKey("ExtractionJob");

                q.AddJob<ExtractionJob>(opts => opts.WithIdentity(jobKey));

                q.AddTrigger(t => t
                    .ForJob(jobKey)
                    .WithIdentity("ExtractionTrigger")
                    .WithCronSchedule("0 4 13 * * ?"));
            });

            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);

            return services;
        }
    }
}
