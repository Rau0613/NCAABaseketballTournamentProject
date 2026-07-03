using System.ComponentModel;
using TrackerLibrary;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class TournamentViewerForm : Form
    {
        private TournamentModel tournament;
        BindingList<int> rounds = new BindingList<int>();
        BindingList<MatchupModel> selectedMatchups = new BindingList<MatchupModel>();

        public TournamentViewerForm(TournamentModel tournamentModel)
        {
            InitializeComponent();

            tournament = tournamentModel;

            WireUpLists();

            LoadFormData();

            LoadRounds();
        }

        /// <summary>
        /// 加载比赛名称
        /// </summary>
        private void LoadFormData()
        {
            tournamentName.Text = tournament.TournamentName;
        }

        /// <summary>
        /// 绑定下拉框和 ListBox 的数据源
        /// </summary>
        private void WireUpLists()
        {
            comboDropDown.DataSource = rounds;
            matchupListBox.DataSource = selectedMatchups;
            matchupListBox.DisplayMember = "DisplayName";

            teamOneName.Visible = false;
            teamOneScore.Visible = false;
            teamOneScoreText.Visible = false;
            teamTwoName.Visible = false;
            teamTwoScore.Visible = false;
            teamTwoScoreText.Visible = false;
            versusLabel.Visible = false;
            scoreButton.Visible = false;
        }

        /// <summary>
        /// 加载比赛轮次
        ///     - 比赛有 x 轮，就会添加 1 到 x 所有的整数进 rounds
        ///     - 在 ListBox 展示第一轮的比赛信息
        /// </summary>
        private void LoadRounds()
        {
            rounds.Clear();

            rounds.Add(1);
            int currRound = 1;

            foreach (List<MatchupModel> matchups in tournament.Rounds)
            {
                if (matchups.First().MatchupRound > currRound)
                {
                    currRound = matchups.First().MatchupRound;
                    rounds.Add(currRound);
                }
            }

            LoadMatchups(1);
        }

        /// <summary>
        /// 下拉框选择事件
        ///     - 下拉框选择了几，就调用函数展示第几轮的比赛信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void comboDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMatchups((int)comboDropDown.SelectedItem);
        }

        /// <summary>
        /// 加载某一轮的比赛
        ///     - 下拉框 Round 选定了数字几，ListBox 就会显示第几轮的比赛信息
        ///     - 如果有比赛就显示第一场比赛的信息
        ///     - 显示比赛录入区域
        /// </summary>
        /// <param name="round"></param>
        private void LoadMatchups(int round)
        {
            foreach (List<MatchupModel> matchups in tournament.Rounds)
            {
                if (matchups.First().MatchupRound == round)
                {
                    selectedMatchups.Clear();
                    foreach (MatchupModel m in matchups)
                    {
                        if (!unplayedOnlyCheck.Checked || m.Winner == null)
                        {
                            selectedMatchups.Add(m);
                        }
                    }
                }
            }

            if (selectedMatchups.Count > 0)
            {
                LoadMatchup(selectedMatchups.First());
            }

            DisplayMatchupInfo();
        }

        /// <summary>
        /// 控件显示/隐藏
        ///     - 如果当前有比赛，就显示第一场比赛的比分录入区域
        ///     - 如果没有比赛，就隐藏
        /// </summary>
        private void DisplayMatchupInfo()
        {
            bool isVisible = (selectedMatchups.Count > 0);

            teamOneName.Visible = isVisible;
            teamOneScore.Visible = isVisible;
            teamOneScoreText.Visible = isVisible;
            teamTwoName.Visible = isVisible;
            teamTwoScore.Visible = isVisible;
            teamTwoScoreText.Visible = isVisible;
            versusLabel.Visible = isVisible;
            scoreButton.Visible = isVisible;
        }

        /// <summary>
        /// 加载某一场比赛详情
        /// </summary>
        /// <param name="m"></param>
        private void LoadMatchup(MatchupModel m)
        {
            for (int i = 0; i < m.Entries.Count; i++)
            {
                if (i == 0)
                {
                    if (m.Entries[0].TeamCompeting != null)
                    {
                        teamOneName.Text = m.Entries[0].TeamCompeting.TeamName;
                        teamOneScoreText.Text = m.Entries[0].Score.ToString();

                        teamTwoName.Text = "<bye>";
                        teamTwoScoreText.Text = "0";
                    }
                    else
                    {
                        teamOneName.Text = "Not Yet Set";
                        teamOneScoreText.Text = "";
                    }
                }
                if (i == 1)
                {
                    if (m.Entries[1].TeamCompeting != null)
                    {
                        teamTwoName.Text = m.Entries[1].TeamCompeting.TeamName;
                        teamTwoScoreText.Text = m.Entries[1].Score.ToString();
                    }
                    else
                    {
                        teamTwoName.Text = "Not Yet Set";
                        teamTwoScoreText.Text = "";
                    }
                }
            }
        }

        /// <summary>
        /// 选择比赛事件
        ///     - ListBox 改变比赛选定目标时会展示选定比赛的分数信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void matchupListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (matchupListBox.SelectedIndex == -1)
            {
                return;
            }

            LoadMatchup((MatchupModel)matchupListBox.SelectedItem);
        }

        /// <summary>
        /// 分数按钮点击事件
        ///  
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void scoreButton_Click(object sender, EventArgs e)
        {
            if (matchupListBox.SelectedItem is not MatchupModel m)
            {
                return;
            }

            if (m.Entries.Count < 2 ||
                m.Entries[0].TeamCompeting == null ||
                m.Entries[1].TeamCompeting == null)
            {
                MessageBox.Show("This matchup is not ready to be scored.");
                return;
            }

            bool teamOneScoreValid = int.TryParse(teamOneScoreText.Text, out int teamOneScore);
            bool teamTwoScoreValid = int.TryParse(teamTwoScoreText.Text, out int teamTwoScore);

            if (!teamOneScoreValid || teamOneScore < 0)
            {
                MessageBox.Show("Please enter a valid score for team 1.");
                return;
            }

            if (!teamTwoScoreValid || teamTwoScore < 0)
            {
                MessageBox.Show("Please enter a valid score for team 2.");
                return;
            }

            if (teamOneScore == teamTwoScore)
            {
                MessageBox.Show("I do not handle tie games.");
                return;
            }

            m.Entries[0].Score = teamOneScore;
            m.Entries[1].Score = teamTwoScore;

            if (teamOneScore > teamTwoScore)
            {
                m.Winner = m.Entries[0].TeamCompeting;
            }
            else
            {
                m.Winner = m.Entries[1].TeamCompeting;
            }

            GlobalConfig.Connection.UpdateMatchup(m);

            LoadMatchups((int)comboDropDown.SelectedItem);
        }

        /// <summary>
        /// 勾选复选框
        ///     - 立刻更新 ListBox 的信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void unplayedOnlyCheck_CheckedChanged_1(object sender, EventArgs e)
        {
            LoadMatchups((int)comboDropDown.SelectedItem);
        }
    }
}
