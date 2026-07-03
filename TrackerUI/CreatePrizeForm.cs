using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrackerLibrary;
using TrackerLibrary.DataAccess;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreatePrizeForm : Form
    {
        IPrizeRequester callingForm;
        public CreatePrizeForm(IPrizeRequester caller)
        {
            InitializeComponent();

            callingForm = caller;
        }

        /// <summary>
        /// 创建奖项按钮点击事件
        ///     - 输入表单信息，执行 sql 插入数据库，返回包含 Id 的奖项对象
        ///     - 将生成的奖项对象返回添加给上一张表单的泛型列表
        ///     - 关闭此窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createPrizeButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PrizeModel model = new PrizeModel
                {
                    PlaceName = placeNameValue.Text,
                    PlaceNumber = int.Parse(placeNumberValue.Text),
                    PrizeAmount = string.IsNullOrWhiteSpace(prizeAmountValue.Text) ? null : decimal.Parse(prizeAmountValue.Text),
                    PrizePercentage = string.IsNullOrWhiteSpace(prizePercentageValue.Text) ? null : decimal.Parse(prizePercentageValue.Text)
                };

                GlobalConfig.Connection.CreatePrize(model);

                callingForm.PrizeComplete(model);

                this.Close();
            }
            else
            {
                MessageBox.Show("填写内容不合规，请检查");
            }
        }

        /// <summary>
        /// 检查输入数据格式是否符合要求
        ///     - Place Number 的值必须为大于0的整数
        ///     - Place NameValue 必须只由英文字母和单词之间的单个空格组成，并且总长度不能超过 16。
        ///     - Prize Amount 的值要为大于 0 的浮点数
        ///     - Prize Percentage 的值要为 0 到 100 的浮点数
        ///     - Prize Amount 和 Prize Percentage 两个至少填一个
        /// </summary>
        private bool ValidateForm()
        {
            bool placeNumberValid = int.TryParse(placeNumberValue.Text, out int placeNumber) && placeNumber >= 0;
            bool placeNameValid = Regex.IsMatch(placeNameValue.Text, @"^[A-Za-z]+( [A-Za-z]+)*$") && placeNameValue.Text.Length <= 16;
            bool prizeAmountValid = decimal.TryParse(prizeAmountValue.Text, out decimal prizeAmount) && prizeAmount > 0;
            bool prizePercentageValid = decimal.TryParse(prizePercentageValue.Text, out decimal prizePercentage) && (prizePercentage > 0 && prizePercentage <=100);
            bool prizeValid = prizeAmountValid || prizePercentageValid;

            bool output = placeNumberValid && placeNameValid && prizeValid;
            return output;
        }
    }
}
