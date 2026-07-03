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
    public partial class TournamentDashboardForm : Form
    {
        List<TournamentModel> tournaments = new();

        public TournamentDashboardForm()
        {
            InitializeComponent();

            WireUpLists();
        }

        /// <summary>
        /// 更新表单
        ///     - 获取所有的比赛信息
        ///     - 绑定加载队伍下拉框的数据源 tournaments，显示每个比赛的名称
        /// </summary>
        private void WireUpLists()
        {
            tournaments = GlobalConfig.Connection.GetTournamentAll();

            UIHelpers.BindList(loadExitingTournamentDropDown, tournaments, "TournamentName");
        }

        /// <summary>
        /// 创建比赛按钮点击事件
        ///     - 实例一个新的比赛创建表单并加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createTournamentButton_Click(object sender, EventArgs e)
        {
            CreateTournamentForm frm = new CreateTournamentForm();
            frm.ShowDialog();

            WireUpLists();
        }

        /// <summary>
        /// 加载比赛按钮点击事件
        ///     - 实例一个新的比赛信息表单并加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void loadTournamentButton_Click(object sender, EventArgs e)
        {
            TournamentModel tm = (TournamentModel)loadExitingTournamentDropDown.SelectedItem;
            TournamentViewerForm frm = new TournamentViewerForm(tm);
            frm.ShowDialog();
        }
    }
}
