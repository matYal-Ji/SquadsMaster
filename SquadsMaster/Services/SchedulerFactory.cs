using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public static class SchedulerFactory
    {
        public static IScheduler Create(ScheduleAlgorithm algorithm) =>
            algorithm switch
            {
                ScheduleAlgorithm.RoundRobin => new RoundRobinScheduler(),
                ScheduleAlgorithm.Knockout => new KnockoutScheduler(),
                _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
            };
    }
}
