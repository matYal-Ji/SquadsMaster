using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public interface IScheduler
    {
        List<MatchSlot> Generate(ScheduleRequest request);
    }
}
