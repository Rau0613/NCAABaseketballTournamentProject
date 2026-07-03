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
using Microsoft.Data.SqlClient;
using Dapper;
using TrackerLibrary.DataAccess;

namespace TrackerUI
{
    public partial class CreateTeamForm : Form
    {
        private List<PersonModel> selectedTeamMembers = new List<PersonModel>();
        private ITeamRequester callingForm;

        public CreateTeamForm(ITeamRequester caller)
        {
            InitializeComponent();

            callingForm = caller;
            WireUpLists();
        }

        /// <summary>
        /// 更新表单
        ///     - 绑定下拉框和 ListBox 数据源
        /// </summary>
        private void WireUpLists()
        {
            UIHelpers.BindList(teamMemberListBox, selectedTeamMembers, "FullName");
        }

        /// <summary>
        /// 清空队员添加信息表单
        /// </summary>
        private void ClearForm()
        {
            firstNameValue.Text = "";
            lastNameValue.Text = "";
            cellphoneValue.Text = "";
            emailValue.Text = "";
        }

        /// <summary>
        /// 验证表单
        ///     - 队伍名不能为空
        ///     - 已选 ListBox 不能为空
        /// </summary>
        /// <returns></returns>
        private bool ValidateTeamForm()
        {
            bool teamNameValid = !string.IsNullOrWhiteSpace(teamValue.Text);
            bool teamMembersValid = selectedTeamMembers.Count > 0;

            return teamNameValid && teamMembersValid;
        }

        /// <summary>
        /// 检查输入数据不能为空值或空格
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            return !(
                string.IsNullOrWhiteSpace(firstNameValue.Text) ||
                string.IsNullOrWhiteSpace(lastNameValue.Text) ||
                string.IsNullOrWhiteSpace(emailValue.Text) ||
                string.IsNullOrWhiteSpace(cellphoneValue.Text)
            );
        }

        /// <summary>
        /// 创建成员按钮点击事件
        ///     - 输入成员信息，执行 sql，插入数据库
        ///     - 已选 ListBox 添加新成员，更新表单，刷新信息输入框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createMemberLabel_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PersonModel model = new PersonModel
                {
                    FirstName = firstNameValue.Text,
                    LastName = lastNameValue.Text,
                    CellPhoneNumber = cellphoneValue.Text,
                    EmailAddress = emailValue.Text,
                };

                GlobalConfig.Connection.CreatePerson(model);

                selectedTeamMembers.Add(model);

                WireUpLists();

                ClearForm();
            }
            else
            {
                MessageBox.Show("填写内容不合规，请检查");
            }
        }

        /// <summary>
        /// 移除已选成员按钮点击事件
        ///     - 将 ListBox 选定成员移动到下拉框区域
        ///     - 可选成员列表增加成员对象，已选成员列表删除
        ///     - 更新表单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void removeSelectedMemberButton_Click(object sender, EventArgs e)
        {
            if (teamMemberListBox.SelectedItem == null) { return; }

            PersonModel removeMember = (PersonModel)teamMemberListBox.SelectedItem;

            selectedTeamMembers.Remove(removeMember);

            WireUpLists();
        }

        /// <summary>
        /// 创建队伍按钮点击事件
        ///     - 创建对象，包括队伍名和已选 ListBox 的成员列表
        ///     - 执行 sql，插入数据库，返回一个包含了 Id、队伍名称和成员列表的对象
        ///     - 将生成的队伍对象返回添加给上一张表单的泛型列表
        ///     - 关闭此窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createTeamButton_Click(object sender, EventArgs e)
        {
            if (ValidateTeamForm())
            {
                TeamModel model = new TeamModel
                {
                    TeamName = teamValue.Text,
                    TeamMembers = selectedTeamMembers
                };

                GlobalConfig.Connection.CreateTeam(model);

                callingForm.TeamComplete(model);

                this.Close();
            }
            else
            {
                MessageBox.Show("输入内容补全，请补充。");
            }
        }
    }
}
