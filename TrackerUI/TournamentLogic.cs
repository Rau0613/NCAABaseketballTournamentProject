using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public static class TournamentLogic
    {
        /// <summary>
        /// 创建轮次
        ///     - 打乱队伍顺序
        ///     - 计算比赛需要几场
        ///     - 计算轮空
        ///     - 创建第一轮
        /// </summary>
        /// <param name="model"></param>
        public static void CreateRounds(TournamentModel model)
        {
            List<TeamModel> randomizedTeams = RandomizeTeamOrder(model.EnteredTeams);
            int rounds = FindNumberofRounds(randomizedTeams.Count);
            int byes = NumberOfByes(rounds, randomizedTeams.Count);

            model.Rounds.Add(CreateFirstRound(byes, randomizedTeams));
        }
        
        /// <summary>
        /// 计算第一轮
        ///     - 先把轮空的单独装进一个比赛模型，参赛队伍只有一个，轮次为1
        ///     - 轮空次数为 0 后，再按顺序把两个队伍装进一个比赛模型，参赛队伍两个，轮次为1
        ///     - 其中 MatchupModel 只赋值了轮次和参赛队伍列表
        ///     - MatchupEntryModel 只赋值了参赛队伍
        /// </summary>
        /// <param name="byes"></param>
        /// <param name="teams"></param>
        /// <returns></returns>
        private static List<MatchupModel> CreateFirstRound(int byes, List<TeamModel> teams)
        {
            List<MatchupModel> output = new List<MatchupModel>();
            MatchupModel curr = new MatchupModel();

            foreach (TeamModel team in teams)
            {
                curr.Entries.Add(new MatchupEntryModel { TeamCompeting = team });

                // 如果还有轮空名额或当前比赛已经有两个队伍了，就把当前比赛加入第一轮列表
                if (byes > 0 || curr.Entries.Count > 1)
                {
                    curr.MatchupRound = 1;
                    output.Add(curr);
                    curr = new MatchupModel();

                    if (byes > 0)
                    {
                        byes -= 1;
                    }
                }
            }

            return output;
        }

        /// <summary>
        /// 计算轮空
        ///     - 计算不轮空的情况下有多少支队伍
        ///     - 不轮空的总队伍数减去实际队伍数就是要轮空的队伍数
        /// </summary>
        /// <param name="rounds"></param>
        /// <param name="numberOfTeams"></param>
        /// <returns>第一轮需要轮空的队伍数</returns>
        private static int NumberOfByes(int rounds, int numberOfTeams)
        {
            int output = 0;
            int totalTeams = 1;

            for (int i = 1; i <= rounds; i++)
                totalTeams *= 2;

            output = totalTeams - numberOfTeams;

            return output;
        }

        /// <summary>
        /// 计算比赛需要几轮
        ///     - 如果是 2 的偶数倍，按照淘汰赛制，参赛队伍的 -2 的 output 次
        ///     - 如果不是 2 的偶数倍，有些队伍就要轮空
        /// </summary>
        /// <param name="teamCount"></param>
        /// <returns>轮次数</returns>
        private static int FindNumberofRounds(int teamCount)
        {
            int output = 1;
            int val = 2;

            while (val < teamCount)
            {
                output += 1;

                val *= 2;
            }
            return output;
        }

        /// <summary>
        /// 打乱队伍顺序
        ///     - Random.Shared.Next 每次调用返回一个随机整数
        ///     - OrederBy 使用委托将列表重新打乱顺序
        /// </summary>
        /// <param name="teams"></param>
        /// <returns>打乱顺序的队伍列表</returns>
        private static List<TeamModel> RandomizeTeamOrder(List<TeamModel> teams)
        {
            return teams.OrderBy(x => Random.Shared.Next()).ToList();
        }
    }
}
