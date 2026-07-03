using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrackerLibrary;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreateTournamentForm : Form, IPrizeRequester, ITeamRequester
    {
        List<TeamModel> availableTeams = GlobalConfig.Connection.GetTeamAll();
        List<TeamModel> selectedTeams = new List<TeamModel>();
        List<PrizeModel> selectedPrizes = new List<PrizeModel>();

        public CreateTournamentForm()
        {
            InitializeComponent();

            WireUpLists();
        }

        /// <summary>
        /// 更新表单
        ///     - 绑定选择队伍下拉框的数据源 availableTeams，显示每个队伍的名称
        ///     - 绑定已选择队伍 ListBox 的数据源 selectedTeams，显示每个队伍的名称
        ///     - 绑定已选择奖项 ListBox 的数据源 selectedPrizes，显示每个奖项的名称
        /// </summary>
        private void WireUpLists()
        {
            UIHelpers.BindList(addTeamDropDown, availableTeams, "TeamName");
            UIHelpers.BindList(tournamentPlayersListBox, selectedTeams, "TeamName");
            UIHelpers.BindList(prizesListBox, selectedPrizes, "PlaceName");
        }
        
        /// <summary>
        /// 创建奖项按钮点击事件
        ///     - 实例化创建奖项表单对象，将本表单作为参数传入
        ///     - 打开创建奖项窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createPrizeButton_Click(object sender, EventArgs e)
        {
            // this 代表本窗体
            CreatePrizeForm frm = new CreatePrizeForm(this);
            frm.ShowDialog();
        }

        /// <summary>
        /// 奖项回调函数
        ///     - 返回创建好的奖项对象
        /// </summary>
        /// <param name="model"></param>
        public void PrizeComplete(PrizeModel model)
        {
            selectedPrizes.Add(model);
            WireUpLists();
        }

        /// <summary>
        /// 创建队伍链接点击事件
        ///     - 打开创建队伍窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createNewTeamLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateTeamForm frm = new CreateTeamForm(this);
            frm.ShowDialog();
        }

        /// <summary>
        /// 将创建的队伍对象添加给泛型列表已选队伍，更新表单
        /// </summary>
        /// <param name="model"></param>
        public void TeamComplete(TeamModel model)
        {
            selectedTeams.Add(model);
            WireUpLists();
        }

        
        /// <summary>
        /// 添加队伍按钮点击事件
        ///     - 将下拉框选定队伍移动到 ListBox 区域
        ///     - 可选队伍列表删除队伍对象，已选队伍列表增加
        ///     - 更新表单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void addTeamButton_Click(object sender, EventArgs e)
        {
            TeamModel addTeam = (TeamModel)addTeamDropDown.SelectedItem;

            if (addTeam != null)
            {
                availableTeams.Remove(addTeam);
                selectedTeams.Add(addTeam);

                WireUpLists();
            }
        }

        /// <summary>
        /// 移除已选队伍按钮点击事件
        ///     - 将 ListBox 选定队伍移动到下拉框区域
        ///     - 可选队伍列表增加队伍对象，已选队伍列表删除
        ///     - 更新表单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void removePlayerSelectedButton_Click(object sender, EventArgs e)
        {
            TeamModel removeTeam = (TeamModel)tournamentPlayersListBox.SelectedItem;

            if (removeTeam != null)
            {
                selectedTeams.Remove(removeTeam);
                availableTeams.Add(removeTeam);

                WireUpLists();
            }
        }

        /// <summary>
        /// 移除已选奖项按钮点击事件
        ///     - 删除奖项列表的选定对象
        ///     - 更新表单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void removePrizeSelectedButton_Click(object sender, EventArgs e)
        {
            PrizeModel removePrize = (PrizeModel)prizesListBox.SelectedItem;

            if (removePrize != null)
            {
                selectedPrizes.Remove(removePrize);

                WireUpLists();
            }
        }

        /// <summary>
        /// 表单验证
        ///     - 比赛名称不能为空
        ///     - 报名费必须是大于等于0的数字
        ///     - 比赛队伍数必须大于等于2
        ///     - 奖项数不能为0
        /// </summary>
        /// <returns>true/false</returns>
        private bool ValidateForm(out decimal fee)
        {
            fee = 0;

            if (string.IsNullOrWhiteSpace(tournamentValue.Text))
            {
                MessageBox.Show(
                    "You need to enter a tournament name.",
                    "Invalid Tournament Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            if (!decimal.TryParse(entryFeeValue.Text, out fee) || fee < 0)
            {
                MessageBox.Show(
                    "You need to enter a valid Entry Fee.",
                    "Invalid Fee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            if (selectedTeams.Count < 2)
            {
                MessageBox.Show(
                    "You need to select at least two teams.",
                    "Invalid Teams",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            if (selectedPrizes.Count == 0)
            {
                MessageBox.Show(
                    "You need to select at least one prize.",
                    "Invalid Prizes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            return true;
        }

        /// <summary>
        /// 创建锦标赛按钮点击事件
        ///     - 输入比赛名称，报名费用，选定参赛队伍和奖项
        ///     - 创造参赛队伍的第一轮比赛
        ///     - 将信息传入数据库
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createTournamentButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm(out decimal fee))
            {
                TournamentModel model = new TournamentModel 
                { 
                    TournamentName = tournamentValue.Text,
                    EntryFee = fee,
                    Prizes = selectedPrizes,
                    EnteredTeams = selectedTeams
                };

                TournamentLogic.CreateRounds(model);

                GlobalConfig.Connection.CreateTournament(model);

                this.Close();
            }
            else
            {
                MessageBox.Show("输入内容有错，请重新输入");
            }
            
        }
    }
}
