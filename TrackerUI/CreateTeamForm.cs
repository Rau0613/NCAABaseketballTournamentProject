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
using TrackerLibrary.DataAccess;

namespace TrackerUI
{
    public partial class CreateTeamForm : Form
    {
        private List<PersonModel> availableTeamMembers = new List<PersonModel>();
        private List<PersonModel> selectedTeamMembers = new List<PersonModel>();

        public CreateTeamForm()
        {
            InitializeComponent();
        }

        private void WireUpLists()
        {
            addMemberDropDown.DataSource = availableTeamMembers;
            addMemberDropDown.DisplayMember = "";
        }

        private void createMemberLabel_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PersonModel p = new PersonModel(firstNameValue.Text, lastNameValue.Text, cellphoneValue.Text, emailValue.Text);

                foreach (IDataConnection db in GlobalConfig.Connections)
                {
                    db.CreatePerson(p);
                }

                firstNameValue.Text = "";
                lastNameValue.Text = "";
                cellphoneValue.Text = "";
                emailValue.Text = "";
            }
            else
            {
                MessageBox.Show("填写内容不合规，请检查");
            }
        }

        private bool ValidateForm()
        {
            if (firstNameValue.Text.Length == 0)
            {
                return false;
            }
            if (lastNameValue.Text.Length == 0)
            {
                return false;
            }
            if (emailValue.Text.Length == 0)
            {
                return false;
            }
            if (cellphoneValue.Text.Length == 0)
            {
                return false;
            }

            return true;
        }
    }
}
