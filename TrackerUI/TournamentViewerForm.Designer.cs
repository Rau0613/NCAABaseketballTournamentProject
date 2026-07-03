namespace TrackerUI
{
    partial class TournamentViewerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HeaderLabel = new Label();
            tournamentName = new Label();
            roundLabel = new Label();
            comboDropDown = new ComboBox();
            matchupListBox = new ListBox();
            teamOneName = new Label();
            teamOneScore = new Label();
            teamOneScoreText = new TextBox();
            teamTwoScoreText = new TextBox();
            teamTwoScore = new Label();
            teamTwoName = new Label();
            versusLabel = new Label();
            scoreButton = new Button();
            unplayedOnlyCheck = new CheckBox();
            SuspendLayout();
            // 
            // HeaderLabel
            // 
            HeaderLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            HeaderLabel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            HeaderLabel.Location = new Point(40, 29);
            HeaderLabel.Margin = new Padding(5, 0, 5, 0);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new Size(173, 43);
            HeaderLabel.TabIndex = 0;
            HeaderLabel.Text = "Tournament:";
            HeaderLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tournamentName
            // 
            tournamentName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            tournamentName.Location = new Point(212, 29);
            tournamentName.Margin = new Padding(5, 0, 5, 0);
            tournamentName.Name = "tournamentName";
            tournamentName.Size = new Size(164, 43);
            tournamentName.TabIndex = 1;
            tournamentName.Text = "<None>";
            tournamentName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundLabel
            // 
            roundLabel.AutoSize = true;
            roundLabel.BackColor = Color.White;
            roundLabel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            roundLabel.Location = new Point(40, 93);
            roundLabel.Name = "roundLabel";
            roundLabel.Size = new Size(95, 31);
            roundLabel.TabIndex = 2;
            roundLabel.Text = "Round";
            // 
            // comboDropDown
            // 
            comboDropDown.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            comboDropDown.FormattingEnabled = true;
            comboDropDown.Location = new Point(166, 93);
            comboDropDown.Name = "comboDropDown";
            comboDropDown.Size = new Size(222, 39);
            comboDropDown.TabIndex = 3;
            comboDropDown.SelectedIndexChanged += comboDropDown_SelectedIndexChanged;
            // 
            // matchupListBox
            // 
            matchupListBox.BorderStyle = BorderStyle.FixedSingle;
            matchupListBox.FormattingEnabled = true;
            matchupListBox.ItemHeight = 40;
            matchupListBox.Location = new Point(40, 209);
            matchupListBox.Name = "matchupListBox";
            matchupListBox.Size = new Size(355, 362);
            matchupListBox.TabIndex = 5;
            matchupListBox.SelectedIndexChanged += matchupListBox_SelectedIndexChanged;
            // 
            // teamOneName
            // 
            teamOneName.AutoSize = true;
            teamOneName.BackColor = Color.White;
            teamOneName.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            teamOneName.Location = new Point(427, 77);
            teamOneName.Name = "teamOneName";
            teamOneName.Size = new Size(253, 47);
            teamOneName.TabIndex = 6;
            teamOneName.Text = "<Team one>";
            // 
            // teamOneScore
            // 
            teamOneScore.AutoSize = true;
            teamOneScore.BackColor = Color.White;
            teamOneScore.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            teamOneScore.Location = new Point(442, 141);
            teamOneScore.Name = "teamOneScore";
            teamOneScore.Size = new Size(121, 47);
            teamOneScore.TabIndex = 7;
            teamOneScore.Text = "Score";
            // 
            // teamOneScoreText
            // 
            teamOneScoreText.BorderStyle = BorderStyle.FixedSingle;
            teamOneScoreText.Location = new Point(601, 145);
            teamOneScoreText.Name = "teamOneScoreText";
            teamOneScoreText.Size = new Size(150, 46);
            teamOneScoreText.TabIndex = 8;
            // 
            // teamTwoScoreText
            // 
            teamTwoScoreText.BorderStyle = BorderStyle.FixedSingle;
            teamTwoScoreText.Location = new Point(601, 401);
            teamTwoScoreText.Name = "teamTwoScoreText";
            teamTwoScoreText.Size = new Size(150, 46);
            teamTwoScoreText.TabIndex = 11;
            // 
            // teamTwoScore
            // 
            teamTwoScore.AutoSize = true;
            teamTwoScore.BackColor = Color.White;
            teamTwoScore.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            teamTwoScore.Location = new Point(442, 397);
            teamTwoScore.Name = "teamTwoScore";
            teamTwoScore.Size = new Size(121, 47);
            teamTwoScore.TabIndex = 10;
            teamTwoScore.Text = "Score";
            // 
            // teamTwoName
            // 
            teamTwoName.AutoSize = true;
            teamTwoName.BackColor = Color.White;
            teamTwoName.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            teamTwoName.Location = new Point(427, 306);
            teamTwoName.Name = "teamTwoName";
            teamTwoName.Size = new Size(255, 47);
            teamTwoName.TabIndex = 9;
            teamTwoName.Text = "<Team two>";
            // 
            // versusLabel
            // 
            versusLabel.AutoSize = true;
            versusLabel.BackColor = Color.White;
            versusLabel.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
            versusLabel.Location = new Point(539, 240);
            versusLabel.Name = "versusLabel";
            versusLabel.Size = new Size(100, 47);
            versusLabel.TabIndex = 12;
            versusLabel.Text = "-VS-";
            // 
            // scoreButton
            // 
            scoreButton.FlatAppearance.BorderColor = Color.Silver;
            scoreButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 128, 128);
            scoreButton.FlatAppearance.MouseOverBackColor = Color.White;
            scoreButton.FlatStyle = FlatStyle.Flat;
            scoreButton.Location = new Point(521, 480);
            scoreButton.Name = "scoreButton";
            scoreButton.Size = new Size(118, 62);
            scoreButton.TabIndex = 13;
            scoreButton.Text = "Score";
            scoreButton.UseVisualStyleBackColor = true;
            scoreButton.Click += scoreButton_Click;
            // 
            // unplayedOnlyCheck
            // 
            unplayedOnlyCheck.AutoSize = true;
            unplayedOnlyCheck.Location = new Point(54, 147);
            unplayedOnlyCheck.Name = "unplayedOnlyCheck";
            unplayedOnlyCheck.Size = new Size(341, 44);
            unplayedOnlyCheck.TabIndex = 14;
            unplayedOnlyCheck.Text = "unplayedOnlyCheck";
            unplayedOnlyCheck.UseVisualStyleBackColor = true;
            unplayedOnlyCheck.CheckedChanged += unplayedOnlyCheck_CheckedChanged_1;
            // 
            // TournamentViewerForm
            // 
            AutoScaleDimensions = new SizeF(19F, 40F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(824, 631);
            Controls.Add(unplayedOnlyCheck);
            Controls.Add(scoreButton);
            Controls.Add(versusLabel);
            Controls.Add(teamTwoScoreText);
            Controls.Add(teamTwoScore);
            Controls.Add(teamTwoName);
            Controls.Add(teamOneScoreText);
            Controls.Add(teamOneScore);
            Controls.Add(teamOneName);
            Controls.Add(matchupListBox);
            Controls.Add(comboDropDown);
            Controls.Add(roundLabel);
            Controls.Add(tournamentName);
            Controls.Add(HeaderLabel);
            Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 134);
            Margin = new Padding(5);
            Name = "TournamentViewerForm";
            Text = "Tournament Viewer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label HeaderLabel;
        private Label tournamentName;
        private Label roundLabel;
        private ComboBox comboDropDown;
        private ListBox matchupListBox;
        internal Label teamOneName;
        internal Label teamOneScore;
        private TextBox teamOneScoreText;
        private TextBox teamTwoScoreText;
        internal Label teamTwoScore;
        internal Label teamTwoName;
        internal Label versusLabel;
        private Button scoreButton;
        private CheckBox unplayedOnlyCheck;
    }
}
