namespace SquadsMaster.Models
{
    public class Game
    {
        Dictionary<Team, int> _score = null!;
        public List<Team> Teams { get; set; }
        public Game(List<Team> teams, int round = -1)
        {
            Teams = teams;
            Round = round;
        }
        public DateTime DateTime { get; set; }
        public int Round { get; set; }

        public Dictionary<Team, int> Scores
        {
            get
            {
                return _score ??= GetScore();
            }
        }

        Dictionary<Team, int> GetScore()
        {
            return Teams.ToDictionary(item => item, item => 0);
        }
    }
}