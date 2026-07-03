using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using static Dapper.SqlMapper;
using System.Text.RegularExpressions;

namespace TrackerLibrary.DataAccess
{
    public class SqlConnector : IDataConnection
    {
        private string connectionString = "Server=.;Database=Tournaments;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// dbo.spPrizes_Insert
        ///     - 【条件】奖项对象的四个属性为输入，自动增长值 Id 为输出
        ///     - 【查询】输入值插入表 Prizes
        ///     -> 返回生成的 Id 值
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public void CreatePrize(PrizeModel model)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            
            DynamicParameters p = new DynamicParameters();

            p.Add("@PlaceNumber", model.PlaceNumber);
            p.Add("@PlaceName", model.PlaceName);
            p.Add("@PrizeAmount", model.PrizeAmount);
            p.Add("@PrizePercentage", model.PrizePercentage);
            p.Add(
                "@Id",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            connection.Execute(
                "dbo.spPrizes_Insert",
                p,
                commandType: CommandType.StoredProcedure);

            model.Id = p.Get<int>("Id");
        }

        /// <summary>
        /// dbo.spPeople_Insert
        ///     - 【条件】成员对象的四个属性为输入，自动增长值 Id 为输出
        ///     - 【查询】输入值插入表 People
        ///     -> 返回生成的 Id 值
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public void CreatePerson(PersonModel model)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            DynamicParameters p = new DynamicParameters();

            p.Add("@FirstName", model.FirstName);
            p.Add("@LastName", model.LastName);
            p.Add("@CellPhoneNumber", model.CellPhoneNumber);
            p.Add("@EmailAddress", model.EmailAddress);
            p.Add(
                "@Id",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            connection.Execute(
                "dbo.spPeople_Insert",
                p,
                commandType: CommandType.StoredProcedure);

            model.Id = p.Get<int>("Id");
        }

        /// <summary>
        /// dbo.spTeams_Insert
        ///     - 为表 Teams 插入队伍名
        ///     - identity 自动生成 Id 值，赋值 @Id 输出参数
        ///     -> 将数据插入数据库，返回一个包含了 Id、名称和成员列表的队伍对象
        /// dbo.spTeamMembers
        ///     - 为表 TeamMembers 插入队伍 Id 和成员 Id
        ///     - identity 自动生成 Id 值，赋值 @Id 输出参数
        ///     -> 将队伍和成员的关系信息插入数据库
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public void CreateTeam(TeamModel model)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            DynamicParameters p = new DynamicParameters();

            p.Add("@TeamName", model.TeamName);
            p.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

            connection.Execute(
                "dbo.spTeams_Insert",
                p,
                commandType: CommandType.StoredProcedure);

            model.Id = p.Get<int>("@Id");

            foreach (PersonModel tm in model.TeamMembers)
            {
                p = new DynamicParameters();
                p.Add("@TeamId", model.Id);
                p.Add("@PersonId", tm.Id);

                connection.Execute(
                    "dbo.spTeamMembers_Insert",
                    p,
                    commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// 把一个 TournamentModel 保存到数据库中
        ///     - 保存比赛基本信息
        ///     - 保存比赛奖项
        ///     - 保存参赛队伍
        ///     - 保存比赛轮次和对阵
        /// </summary>
        /// <param name="model"></param>
        public void CreateTournament(TournamentModel model)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            SaveTournament(connection, model);

            SaveTournamentPrizes(connection, model);

            SaveTournamentEntries(connection, model);

            SaveTournamentRounds(connection, model);
        }

        /// <summary>
        /// dbo.spTournament_Insert
        ///     - 【条件】TournamentName、EntryFee 为输入，Id 为输出
        ///     - 【查询】将输入值插入表 Tournaments
        ///     -> 返回自动增长的 Id 值
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="model"></param>
        private void SaveTournament(SqlConnection connection, TournamentModel model)
        {
            DynamicParameters p = new DynamicParameters();

            p.Add("@TournamentName", model.TournamentName);
            p.Add("@EntryFee", model.EntryFee);
            p.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);


            connection.Execute(
                "dbo.spTournament_Insert",
                p,
                commandType: CommandType.StoredProcedure);

            model.Id = p.Get<int>("@Id");
        }

        /// <summary>
        /// dbo.spTournamentPrizes_Insert
        ///     - 【条件】TournamentId、PrizeId 为输入，Id 为输出
        ///     - 【查询】将输入值插入表 TournamentPrizes
        ///     -> 返回自动增长的 Id 值
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="model"></param>
        private void SaveTournamentPrizes(SqlConnection connection, TournamentModel model)
        {
            foreach (PrizeModel pm in model.Prizes)
            {
                DynamicParameters p = new DynamicParameters();
                p.Add("@TournamentId", model.Id);
                p.Add("@PrizeId", pm.Id);

                connection.Execute(
                    "dbo.spTournamentPrizes_Insert",
                    p,
                    commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// dbo.spTournamentEntries_Insert
        ///     - 【条件】TournamentId、TeamId 为输入，Id 为输出
        ///     - 【查询】将输入值插入表 TournamentsEntries
        ///     -> 返回自动增长的 Id 值
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="model"></param>
        private void SaveTournamentEntries(SqlConnection connection, TournamentModel model)
        {
            foreach (TeamModel tm in model.EnteredTeams)
            {
                DynamicParameters p = new DynamicParameters();
                p.Add("@TournamentId", model.Id);
                p.Add("@TeamId", tm.Id);

                connection.Execute(
                    "dbo.spTournamentEntries_Insert",
                    p,
                    commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// dbo.spMatchups_Insert
        ///     - 【条件】TournamentId、MatchupRound 为输入，Id 为输出
        ///     - 【查询】将输入值插入表 TournamentRounds
        ///     -> 返回自动增长的 Id 值
        ///     
        /// dbo.spMatchupEntries_Insert
        ///     - 【条件】MatchupId、ParentMatchupId、TeamCompetingId 为输入，Id 为输出
        ///     - 【查询】将输入值插入表 MatchupEntries
        ///     -> 返回自动增长的 Id 值
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="model"></param>
        private void SaveTournamentRounds(SqlConnection connection, TournamentModel model)
        {
            foreach (List<MatchupModel> round in model.Rounds)
            {
                foreach (MatchupModel matchup in round)
                {
                    DynamicParameters p = new DynamicParameters();
                    p.Add("@TournamentId", model.Id);
                    p.Add("@MatchupRound", matchup.MatchupRound);
                    p.Add("@Id",
                        dbType: DbType.Int32,
                        direction: ParameterDirection.Output);

                    connection.Execute(
                        "dbo.spMatchups_Insert",
                        p,
                        commandType: CommandType.StoredProcedure);
                    
                    matchup.Id = p.Get<int>("@Id");
                    
                    foreach (MatchupEntryModel entry in matchup.Entries)
                    {
                        p = new DynamicParameters();

                        p.Add("@MatchupId", matchup.Id);

                        if (entry.TeamCompeting == null)
                        {
                            p.Add("@TeamCompetingId", null);
                        }
                        else
                        {
                            p.Add("@TeamCompetingId", entry.TeamCompeting.Id);
                        }

                        connection.Execute(
                            "dbo.spMatchupEntries_Insert",
                            p,
                            commandType: CommandType.StoredProcedure);
                    }
                }
            }
        }

        /// <summary>
        /// dbo.spPeople_GetAll
        ///     - 【查询】查询表 People，返回所有列
        ///     -> 查询结果映射
        /// </summary>
        /// <returns>填充好信息的成员列表</returns>
        public List<PersonModel> GetPersonAll()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            List<PersonModel> output = connection.Query<PersonModel>("dbo.spPeople_GetAll").ToList();

            return output;
        }

        /// <summary>
        /// dbo.spTeam_GetAll
        ///     - 【查询】查询表 Teams，返回所有列
        ///     -> 查询结果映射
        /// dbo.spTeamMembers_GetByTeam 
        ///     - 【条件】TeamId 为输入
        ///     - 【查询】通过 PersonId-Id 连接表 TeamMembers 和 People，查询表 People 中 Id 为输入值的人员信息
        ///     -> 查询结果映射
        /// </summary>
        /// <returns>填充好成员信息的队伍列表</returns>
        public List<TeamModel> GetTeamAll()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            List<TeamModel> output = connection.Query<TeamModel>(
                "dbo.spTeam_GetAll",
                commandType: CommandType.StoredProcedure).ToList();

            foreach (TeamModel tm in output)
            {
                DynamicParameters p = new DynamicParameters();
                p.Add("@TeamId", tm.Id);

                tm.TeamMembers = connection.Query<PersonModel>(
                    "dbo.spTeamMembers_GetByTeam",
                    p,
                    commandType: CommandType.StoredProcedure).ToList();
            }

            return output;
        }

        /// <summary>
        /// dbo.spTournaments_GetAll
        ///     - 【查询】返回表 Tournaments 的 Id、TournamentName、EntryFee
        ///     -> 查询结果映射
        /// 
        /// dbo.spPrizes_GetByTournament
        ///     - 【条件】输入变量 @TournamentId 通过表 TournamentPrizes 的 PrizeId、TournamentId 和表 Prizes 的 Id 对应
        ///     - 【查询】返回表 Prizes 符合条件的 PlaceName、PlaceNumber、PrizeAmount、PrizePercentage、Id
        ///     -> 返回一个比赛的奖项列表
        ///     -> 比赛列表内不包括 EnteredTeams、Rounds
        ///     
        /// dbo.spTeam_GetByTournament
        ///     - 【条件】输入变量 @TournamentId 通过表 TournamentsEntries 的 TournamentId、TeamId 和表 Teams 的 Id 对应
        ///     - 【查询】返回表 Teams 符合条件的 Id、TeamName
        ///     -> 返回一个比赛的参赛队伍列表
        ///     -> 队伍列表不包括 TeamMembers，比赛列表内不包括 Rounds
        ///     
        /// dbo.spTeamMembers_GetByTeam
        ///     - 【条件】输入变量 @TeamId 通过表 TeamMembers 的 TeamId、PersonId 和表 People 的 Id 对应
        ///     - 【查询】返回表 People 符合条件的 Id、FirstName、LastName、EmailAddress、CellPhoneNumber
        ///     -> 返回一个比赛的参赛队伍列表中参赛队伍的队员信息
        ///     -> 比赛列表内不包括 Rounds
        ///     
        /// dbo.spMatchups_GetByTournament
        /// </summary>
        /// <returns></returns>
        public List<TournamentModel> GetTournamentAll()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            List<TournamentModel> output = connection.Query<TournamentModel>(
                "dbo.spTournaments_GetAll",
                commandType: CommandType.StoredProcedure).ToList();

            DynamicParameters p = new DynamicParameters();

            foreach (TournamentModel t in output)
            {
                p = new DynamicParameters();
                p.Add("@TournamentId", t.Id);

                t.Prizes = connection.Query<PrizeModel>(
                    "dbo.spPrizes_GetByTournament",
                    p,
                    commandType: CommandType.StoredProcedure).ToList();

                p = new DynamicParameters();
                p.Add("@TournamentId", t.Id);

                t.EnteredTeams = connection.Query<TeamModel>(
                    "dbo.spTeam_GetByTournament",
                    p,
                    commandType:CommandType.StoredProcedure).ToList();

                foreach (TeamModel team in t.EnteredTeams)
                {
                    p = new DynamicParameters();
                    p.Add("@TeamId", team.Id);

                    team.TeamMembers = connection.Query<PersonModel>(
                        "dbo.spTeamMembers_GetByTeam",
                        p,
                        commandType: CommandType.StoredProcedure).ToList();
                }

                p = new DynamicParameters();
                p.Add("@TournamentId", t.Id);

                List<MatchupModel> matchups = connection.Query<MatchupModel>(
                    "dbo.spMatchups_GetByTournament",
                    p,
                    commandType: CommandType.StoredProcedure
                ).ToList();

                foreach (MatchupModel m in matchups)
                {
                    p = new DynamicParameters();
                    p.Add("@MatchupId", m.Id);

                    m.Entries = connection.Query<MatchupEntryModel>(
                        "dbo.spMatchupEntries_GetByTournament",
                        p,
                        commandType: CommandType.StoredProcedure
                    ).ToList();

                    List<TeamModel> allTeams = GetTeamAll();

                    if (m.WinnerId > 0)
                    {
                        m.Winner = allTeams.Where(x => x.Id == m.WinnerId).First();
                    }

                    foreach (var me in m.Entries)
                    {
                        if (me.TeamCompetingId > 0)
                        {
                            me.TeamCompeting = allTeams.Where(x => x.Id == me.TeamCompetingId).First();
                        }
                    }
                }

                t.Rounds.Add(matchups);
            }

            return output;
        }

        /// <summary>
        /// dbo.spMatchups_Update
        /// 
        /// dbo.spMatchupEntries_Update
        /// </summary>
        /// <param name="model"></param>
        public void UpdateMatchup(MatchupModel model)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            DynamicParameters p = new DynamicParameters();

            if (model.Winner != null)
            {
                p.Add("@Id", model.Id);
                p.Add("@WinnerId", model.Winner.Id);

                connection.Execute(
                "dbo.spMatchups_Update",
                p,
                commandType: CommandType.StoredProcedure);
            }
            
            foreach (MatchupEntryModel me in model.Entries)
            {
                if (me.TeamCompeting != null)
                {
                    p = new DynamicParameters();
                    p.Add("@Id", model.Id);
                    p.Add("@Score", me.Score);

                    connection.Execute(
                        "dbo.spMatchupEntries_Update",
                        p,
                        commandType: CommandType.StoredProcedure);
                }
            }
        }
    }
}
