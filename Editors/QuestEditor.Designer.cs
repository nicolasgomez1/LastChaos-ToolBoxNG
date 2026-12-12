using System.Windows.Forms;

namespace LastChaos_ToolBoxNG
{
	partial class QuestEditor
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			btnReload = new Button();
			btnAddNew = new Button();
			MainList = new ListBox();
			groupBox1 = new GroupBox();
			groupBox5 = new GroupBox();
			groupBox4 = new GroupBox();
			comboBox1 = new ComboBox();
			groupBox3 = new GroupBox();
			button1 = new Button();
			btnItem4Required = new Button();
			label13 = new Label();
			btnItem3Required = new Button();
			label14 = new Label();
			tbItem4RequiredAmount = new TextBox();
			cbZoneNumSelector = new ComboBox();
			tbItem3RequiredAmount = new TextBox();
			btnNPCID = new Button();
			label12 = new Label();
			label17 = new Label();
			lbStartFrom = new Label();
			label18 = new Label();
			label10 = new Label();
			cbStartFrom = new ComboBox();
			label11 = new Label();
			label4 = new Label();
			label15 = new Label();
			tbItem2RequiredAmount = new TextBox();
			btnItem2Required = new Button();
			label16 = new Label();
			label6 = new Label();
			tbItem1RequiredAmount = new TextBox();
			btnItem1Required = new Button();
			label9 = new Label();
			label45 = new Label();
			tbItem0RequiredAmount = new TextBox();
			btnItem0Required = new Button();
			label24 = new Label();
			lRequiredQuest = new Label();
			btnPreviousQuestNeeded = new Button();
			groupBox6 = new GroupBox();
			cbRvRGradeSelector = new ComboBox();
			label36 = new Label();
			cbRvRValueSelector = new ComboBox();
			label37 = new Label();
			tbNeededExperience = new TextBox();
			label39 = new Label();
			tbMaxLevel = new TextBox();
			label35 = new Label();
			tbMinLevel = new TextBox();
			cbType2 = new ComboBox();
			label31 = new Label();
			label8 = new Label();
			cbType1 = new ComboBox();
			label5 = new Label();
			cbEnable = new CheckBox();
			cbJob = new ComboBox();
			label7 = new Label();
			btnUpdate = new Button();
			cbType0 = new ComboBox();
			label1 = new Label();
			label3 = new Label();
			groupBox2 = new GroupBox();
			tbConditionDescription = new TextBox();
			label27 = new Label();
			tbRewardDescription = new TextBox();
			label23 = new Label();
			cbNationSelector = new ComboBox();
			tbName = new TextBox();
			label2 = new Label();
			tbStartDescription = new TextBox();
			label19 = new Label();
			tbID = new TextBox();
			btnCopy = new Button();
			btnDelete = new Button();
			tbSearch = new TextBox();
			panel1 = new Panel();
			groupBox1.SuspendLayout();
			groupBox6.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// btnReload
			// 
			btnReload.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnReload.BackColor = Color.FromArgb(40, 40, 40);
			btnReload.Enabled = false;
			btnReload.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnReload.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnReload.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnReload.FlatStyle = FlatStyle.Flat;
			btnReload.ForeColor = Color.FromArgb(208, 203, 148);
			btnReload.Location = new Point(13, 522);
			btnReload.Margin = new Padding(4, 3, 4, 3);
			btnReload.Name = "btnReload";
			btnReload.Size = new Size(70, 27);
			btnReload.TabIndex = 0;
			btnReload.Text = "Reload";
			btnReload.UseVisualStyleBackColor = false;
			btnReload.Click += btnReload_Click;
			// 
			// btnAddNew
			// 
			btnAddNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnAddNew.BackColor = Color.FromArgb(40, 40, 40);
			btnAddNew.Enabled = false;
			btnAddNew.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnAddNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnAddNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnAddNew.FlatStyle = FlatStyle.Flat;
			btnAddNew.ForeColor = Color.FromArgb(208, 203, 148);
			btnAddNew.Location = new Point(91, 522);
			btnAddNew.Margin = new Padding(4, 3, 4, 3);
			btnAddNew.Name = "btnAddNew";
			btnAddNew.Size = new Size(70, 27);
			btnAddNew.TabIndex = 0;
			btnAddNew.Text = "Add New";
			btnAddNew.UseVisualStyleBackColor = false;
			btnAddNew.Click += btnAddNew_Click;
			// 
			// MainList
			// 
			MainList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			MainList.BackColor = Color.FromArgb(28, 30, 31);
			MainList.BorderStyle = BorderStyle.FixedSingle;
			MainList.Enabled = false;
			MainList.ForeColor = Color.FromArgb(208, 203, 148);
			MainList.FormattingEnabled = true;
			MainList.Location = new Point(13, 41);
			MainList.Margin = new Padding(4, 3, 4, 3);
			MainList.Name = "MainList";
			MainList.Size = new Size(304, 467);
			MainList.TabIndex = 1;
			MainList.SelectedIndexChanged += MainList_SelectedIndexChanged;
			// 
			// groupBox1
			// 
			groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			groupBox1.Controls.Add(groupBox5);
			groupBox1.Controls.Add(groupBox4);
			groupBox1.Controls.Add(comboBox1);
			groupBox1.Controls.Add(groupBox3);
			groupBox1.Controls.Add(button1);
			groupBox1.Controls.Add(btnItem4Required);
			groupBox1.Controls.Add(label13);
			groupBox1.Controls.Add(btnItem3Required);
			groupBox1.Controls.Add(label14);
			groupBox1.Controls.Add(tbItem4RequiredAmount);
			groupBox1.Controls.Add(cbZoneNumSelector);
			groupBox1.Controls.Add(tbItem3RequiredAmount);
			groupBox1.Controls.Add(btnNPCID);
			groupBox1.Controls.Add(label12);
			groupBox1.Controls.Add(label17);
			groupBox1.Controls.Add(lbStartFrom);
			groupBox1.Controls.Add(label18);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(cbStartFrom);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label15);
			groupBox1.Controls.Add(tbItem2RequiredAmount);
			groupBox1.Controls.Add(btnItem2Required);
			groupBox1.Controls.Add(label16);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(tbItem1RequiredAmount);
			groupBox1.Controls.Add(btnItem1Required);
			groupBox1.Controls.Add(label9);
			groupBox1.Controls.Add(label45);
			groupBox1.Controls.Add(tbItem0RequiredAmount);
			groupBox1.Controls.Add(btnItem0Required);
			groupBox1.Controls.Add(label24);
			groupBox1.Controls.Add(lRequiredQuest);
			groupBox1.Controls.Add(btnPreviousQuestNeeded);
			groupBox1.Controls.Add(groupBox6);
			groupBox1.Controls.Add(tbNeededExperience);
			groupBox1.Controls.Add(label39);
			groupBox1.Controls.Add(tbMaxLevel);
			groupBox1.Controls.Add(label35);
			groupBox1.Controls.Add(tbMinLevel);
			groupBox1.Controls.Add(cbType2);
			groupBox1.Controls.Add(label31);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(cbType1);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(cbEnable);
			groupBox1.Controls.Add(cbJob);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(btnUpdate);
			groupBox1.Controls.Add(cbType0);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(groupBox2);
			groupBox1.Controls.Add(tbID);
			groupBox1.Controls.Add(panel1);
			groupBox1.FlatStyle = FlatStyle.Flat;
			groupBox1.ForeColor = Color.FromArgb(208, 203, 148);
			groupBox1.ImeMode = ImeMode.On;
			groupBox1.Location = new Point(325, 12);
			groupBox1.Margin = new Padding(4, 3, 4, 3);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new Padding(4, 3, 4, 3);
			groupBox1.Size = new Size(1015, 537);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Quest Data";
			// 
			// groupBox5
			// 
			groupBox5.ForeColor = Color.FromArgb(208, 203, 148);
			groupBox5.Location = new Point(732, 352);
			groupBox5.Margin = new Padding(4, 3, 4, 3);
			groupBox5.Name = "groupBox5";
			groupBox5.Padding = new Padding(4, 3, 4, 3);
			groupBox5.Size = new Size(275, 67);
			groupBox5.TabIndex = 1064;
			groupBox5.TabStop = false;
			groupBox5.Text = "Chooseable Rewards Data";
			// 
			// groupBox4
			// 
			groupBox4.ForeColor = Color.FromArgb(208, 203, 148);
			groupBox4.Location = new Point(298, 352);
			groupBox4.Margin = new Padding(4, 3, 4, 3);
			groupBox4.Name = "groupBox4";
			groupBox4.Padding = new Padding(4, 3, 4, 3);
			groupBox4.Size = new Size(426, 67);
			groupBox4.TabIndex = 1063;
			groupBox4.TabStop = false;
			groupBox4.Text = "Standard Rewards Data";
			// 
			// comboBox1
			// 
			comboBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			comboBox1.BackColor = Color.FromArgb(28, 30, 31);
			comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
			comboBox1.ForeColor = Color.FromArgb(208, 203, 148);
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(807, 321);
			comboBox1.Margin = new Padding(4, 3, 4, 3);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(200, 23);
			comboBox1.TabIndex = 1066;
			// 
			// groupBox3
			// 
			groupBox3.ForeColor = Color.FromArgb(208, 203, 148);
			groupBox3.Location = new Point(8, 431);
			groupBox3.Margin = new Padding(4, 3, 4, 3);
			groupBox3.Name = "groupBox3";
			groupBox3.Padding = new Padding(4, 3, 4, 3);
			groupBox3.Size = new Size(999, 80);
			groupBox3.TabIndex = 1062;
			groupBox3.TabStop = false;
			groupBox3.Text = "Objectives Data";
			// 
			// button1
			// 
			button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			button1.BackColor = Color.FromArgb(40, 40, 40);
			button1.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			button1.FlatStyle = FlatStyle.Flat;
			button1.ForeColor = Color.FromArgb(208, 203, 148);
			button1.ImageAlign = ContentAlignment.MiddleLeft;
			button1.Location = new Point(364, 319);
			button1.Margin = new Padding(4, 3, 4, 3);
			button1.Name = "button1";
			button1.Size = new Size(393, 27);
			button1.TabIndex = 1068;
			button1.UseVisualStyleBackColor = false;
			// 
			// btnItem4Required
			// 
			btnItem4Required.BackColor = Color.FromArgb(40, 40, 40);
			btnItem4Required.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnItem4Required.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnItem4Required.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnItem4Required.FlatStyle = FlatStyle.Flat;
			btnItem4Required.ForeColor = Color.FromArgb(208, 203, 148);
			btnItem4Required.ImageAlign = ContentAlignment.MiddleLeft;
			btnItem4Required.Location = new Point(644, 249);
			btnItem4Required.Margin = new Padding(4, 3, 4, 3);
			btnItem4Required.Name = "btnItem4Required";
			btnItem4Required.Size = new Size(250, 27);
			btnItem4Required.TabIndex = 1086;
			btnItem4Required.UseVisualStyleBackColor = false;
			// 
			// label13
			// 
			label13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			label13.AutoSize = true;
			label13.ForeColor = Color.FromArgb(208, 203, 148);
			label13.Location = new Point(765, 325);
			label13.Margin = new Padding(4, 0, 4, 0);
			label13.Name = "label13";
			label13.Size = new Size(34, 15);
			label13.TabIndex = 1069;
			label13.Text = "Zone";
			label13.TextAlign = ContentAlignment.MiddleRight;
			// 
			// btnItem3Required
			// 
			btnItem3Required.BackColor = Color.FromArgb(40, 40, 40);
			btnItem3Required.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnItem3Required.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnItem3Required.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnItem3Required.FlatStyle = FlatStyle.Flat;
			btnItem3Required.ForeColor = Color.FromArgb(208, 203, 148);
			btnItem3Required.ImageAlign = ContentAlignment.MiddleLeft;
			btnItem3Required.Location = new Point(644, 216);
			btnItem3Required.Margin = new Padding(4, 3, 4, 3);
			btnItem3Required.Name = "btnItem3Required";
			btnItem3Required.Size = new Size(250, 27);
			btnItem3Required.TabIndex = 1085;
			btnItem3Required.UseVisualStyleBackColor = false;
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.ForeColor = Color.FromArgb(208, 203, 148);
			label14.Location = new Point(302, 325);
			label14.Margin = new Padding(4, 0, 4, 0);
			label14.Name = "label14";
			label14.Size = new Size(54, 15);
			label14.TabIndex = 1067;
			label14.Text = "End NPC";
			label14.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbItem4RequiredAmount
			// 
			tbItem4RequiredAmount.BackColor = Color.FromArgb(28, 30, 31);
			tbItem4RequiredAmount.BorderStyle = BorderStyle.FixedSingle;
			tbItem4RequiredAmount.ForeColor = Color.FromArgb(208, 203, 148);
			tbItem4RequiredAmount.Location = new Point(961, 251);
			tbItem4RequiredAmount.Margin = new Padding(4, 3, 4, 3);
			tbItem4RequiredAmount.Name = "tbItem4RequiredAmount";
			tbItem4RequiredAmount.Size = new Size(46, 23);
			tbItem4RequiredAmount.TabIndex = 1084;
			tbItem4RequiredAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// cbZoneNumSelector
			// 
			cbZoneNumSelector.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			cbZoneNumSelector.BackColor = Color.FromArgb(28, 30, 31);
			cbZoneNumSelector.DropDownStyle = ComboBoxStyle.DropDownList;
			cbZoneNumSelector.ForeColor = Color.FromArgb(208, 203, 148);
			cbZoneNumSelector.FormattingEnabled = true;
			cbZoneNumSelector.Location = new Point(807, 288);
			cbZoneNumSelector.Margin = new Padding(4, 3, 4, 3);
			cbZoneNumSelector.Name = "cbZoneNumSelector";
			cbZoneNumSelector.Size = new Size(200, 23);
			cbZoneNumSelector.TabIndex = 1064;
			// 
			// tbItem3RequiredAmount
			// 
			tbItem3RequiredAmount.BackColor = Color.FromArgb(28, 30, 31);
			tbItem3RequiredAmount.BorderStyle = BorderStyle.FixedSingle;
			tbItem3RequiredAmount.ForeColor = Color.FromArgb(208, 203, 148);
			tbItem3RequiredAmount.Location = new Point(961, 218);
			tbItem3RequiredAmount.Margin = new Padding(4, 3, 4, 3);
			tbItem3RequiredAmount.Name = "tbItem3RequiredAmount";
			tbItem3RequiredAmount.Size = new Size(46, 23);
			tbItem3RequiredAmount.TabIndex = 1083;
			tbItem3RequiredAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// btnNPCID
			// 
			btnNPCID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			btnNPCID.BackColor = Color.FromArgb(40, 40, 40);
			btnNPCID.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnNPCID.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnNPCID.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnNPCID.FlatStyle = FlatStyle.Flat;
			btnNPCID.ForeColor = Color.FromArgb(208, 203, 148);
			btnNPCID.ImageAlign = ContentAlignment.MiddleLeft;
			btnNPCID.Location = new Point(364, 286);
			btnNPCID.Margin = new Padding(4, 3, 4, 3);
			btnNPCID.Name = "btnNPCID";
			btnNPCID.Size = new Size(393, 27);
			btnNPCID.TabIndex = 1065;
			btnNPCID.UseVisualStyleBackColor = false;
			// 
			// label12
			// 
			label12.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			label12.AutoSize = true;
			label12.ForeColor = Color.FromArgb(208, 203, 148);
			label12.Location = new Point(765, 292);
			label12.Margin = new Padding(4, 0, 4, 0);
			label12.Name = "label12";
			label12.Size = new Size(34, 15);
			label12.TabIndex = 1065;
			label12.Text = "Zone";
			label12.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label17
			// 
			label17.AutoSize = true;
			label17.ForeColor = Color.FromArgb(208, 203, 148);
			label17.Location = new Point(902, 255);
			label17.Margin = new Padding(4, 0, 4, 0);
			label17.Name = "label17";
			label17.Size = new Size(51, 15);
			label17.TabIndex = 1082;
			label17.Text = "Amount";
			label17.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// lbStartFrom
			// 
			lbStartFrom.AutoSize = true;
			lbStartFrom.ForeColor = Color.FromArgb(208, 203, 148);
			lbStartFrom.Location = new Point(298, 292);
			lbStartFrom.Margin = new Padding(4, 0, 4, 0);
			lbStartFrom.Name = "lbStartFrom";
			lbStartFrom.Size = new Size(58, 15);
			lbStartFrom.TabIndex = 1064;
			lbStartFrom.Text = "Start NPC";
			lbStartFrom.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label18
			// 
			label18.AutoSize = true;
			label18.ForeColor = Color.FromArgb(208, 203, 148);
			label18.Location = new Point(546, 255);
			label18.Margin = new Padding(4, 0, 4, 0);
			label18.Name = "label18";
			label18.Size = new Size(90, 15);
			label18.TabIndex = 1081;
			label18.Text = "Item Required 4";
			label18.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.ForeColor = Color.FromArgb(208, 203, 148);
			label10.Location = new Point(902, 222);
			label10.Margin = new Padding(4, 0, 4, 0);
			label10.Name = "label10";
			label10.Size = new Size(51, 15);
			label10.TabIndex = 1078;
			label10.Text = "Amount";
			label10.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// cbStartFrom
			// 
			cbStartFrom.AllowDrop = true;
			cbStartFrom.BackColor = Color.FromArgb(28, 30, 31);
			cbStartFrom.DropDownStyle = ComboBoxStyle.DropDownList;
			cbStartFrom.FlatStyle = FlatStyle.Flat;
			cbStartFrom.ForeColor = Color.FromArgb(208, 203, 148);
			cbStartFrom.FormattingEnabled = true;
			cbStartFrom.Location = new Point(368, 257);
			cbStartFrom.Margin = new Padding(4, 3, 4, 3);
			cbStartFrom.Name = "cbStartFrom";
			cbStartFrom.Size = new Size(170, 23);
			cbStartFrom.TabIndex = 1059;
			cbStartFrom.Visible = false;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.ForeColor = Color.FromArgb(208, 203, 148);
			label11.Location = new Point(546, 222);
			label11.Margin = new Padding(4, 0, 4, 0);
			label11.Name = "label11";
			label11.Size = new Size(90, 15);
			label11.TabIndex = 1077;
			label11.Text = "Item Required 3";
			label11.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.ForeColor = Color.FromArgb(208, 203, 148);
			label4.Location = new Point(298, 261);
			label4.Margin = new Padding(4, 0, 4, 0);
			label4.Name = "label4";
			label4.Size = new Size(62, 15);
			label4.TabIndex = 1060;
			label4.Text = "Start From";
			label4.TextAlign = ContentAlignment.MiddleRight;
			label4.Visible = false;
			// 
			// label15
			// 
			label15.AutoSize = true;
			label15.ForeColor = Color.FromArgb(208, 203, 148);
			label15.Location = new Point(902, 189);
			label15.Margin = new Padding(4, 0, 4, 0);
			label15.Name = "label15";
			label15.Size = new Size(51, 15);
			label15.TabIndex = 1074;
			label15.Text = "Amount";
			label15.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// tbItem2RequiredAmount
			// 
			tbItem2RequiredAmount.BackColor = Color.FromArgb(28, 30, 31);
			tbItem2RequiredAmount.BorderStyle = BorderStyle.FixedSingle;
			tbItem2RequiredAmount.ForeColor = Color.FromArgb(208, 203, 148);
			tbItem2RequiredAmount.Location = new Point(961, 185);
			tbItem2RequiredAmount.Margin = new Padding(4, 3, 4, 3);
			tbItem2RequiredAmount.Name = "tbItem2RequiredAmount";
			tbItem2RequiredAmount.Size = new Size(46, 23);
			tbItem2RequiredAmount.TabIndex = 1075;
			tbItem2RequiredAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// btnItem2Required
			// 
			btnItem2Required.BackColor = Color.FromArgb(40, 40, 40);
			btnItem2Required.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnItem2Required.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnItem2Required.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnItem2Required.FlatStyle = FlatStyle.Flat;
			btnItem2Required.ForeColor = Color.FromArgb(208, 203, 148);
			btnItem2Required.ImageAlign = ContentAlignment.MiddleLeft;
			btnItem2Required.Location = new Point(644, 183);
			btnItem2Required.Margin = new Padding(4, 3, 4, 3);
			btnItem2Required.Name = "btnItem2Required";
			btnItem2Required.Size = new Size(250, 27);
			btnItem2Required.TabIndex = 1072;
			btnItem2Required.UseVisualStyleBackColor = false;
			// 
			// label16
			// 
			label16.AutoSize = true;
			label16.ForeColor = Color.FromArgb(208, 203, 148);
			label16.Location = new Point(546, 189);
			label16.Margin = new Padding(4, 0, 4, 0);
			label16.Name = "label16";
			label16.Size = new Size(90, 15);
			label16.TabIndex = 1073;
			label16.Text = "Item Required 2";
			label16.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.ForeColor = Color.FromArgb(208, 203, 148);
			label6.Location = new Point(902, 156);
			label6.Margin = new Padding(4, 0, 4, 0);
			label6.Name = "label6";
			label6.Size = new Size(51, 15);
			label6.TabIndex = 1070;
			label6.Text = "Amount";
			label6.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// tbItem1RequiredAmount
			// 
			tbItem1RequiredAmount.BackColor = Color.FromArgb(28, 30, 31);
			tbItem1RequiredAmount.BorderStyle = BorderStyle.FixedSingle;
			tbItem1RequiredAmount.ForeColor = Color.FromArgb(208, 203, 148);
			tbItem1RequiredAmount.Location = new Point(961, 152);
			tbItem1RequiredAmount.Margin = new Padding(4, 3, 4, 3);
			tbItem1RequiredAmount.Name = "tbItem1RequiredAmount";
			tbItem1RequiredAmount.Size = new Size(46, 23);
			tbItem1RequiredAmount.TabIndex = 1071;
			tbItem1RequiredAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// btnItem1Required
			// 
			btnItem1Required.BackColor = Color.FromArgb(40, 40, 40);
			btnItem1Required.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnItem1Required.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnItem1Required.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnItem1Required.FlatStyle = FlatStyle.Flat;
			btnItem1Required.ForeColor = Color.FromArgb(208, 203, 148);
			btnItem1Required.ImageAlign = ContentAlignment.MiddleLeft;
			btnItem1Required.Location = new Point(644, 150);
			btnItem1Required.Margin = new Padding(4, 3, 4, 3);
			btnItem1Required.Name = "btnItem1Required";
			btnItem1Required.Size = new Size(250, 27);
			btnItem1Required.TabIndex = 1068;
			btnItem1Required.UseVisualStyleBackColor = false;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.ForeColor = Color.FromArgb(208, 203, 148);
			label9.Location = new Point(546, 156);
			label9.Margin = new Padding(4, 0, 4, 0);
			label9.Name = "label9";
			label9.Size = new Size(90, 15);
			label9.TabIndex = 1069;
			label9.Text = "Item Required 1";
			label9.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label45
			// 
			label45.AutoSize = true;
			label45.ForeColor = Color.FromArgb(208, 203, 148);
			label45.Location = new Point(902, 123);
			label45.Margin = new Padding(4, 0, 4, 0);
			label45.Name = "label45";
			label45.Size = new Size(51, 15);
			label45.TabIndex = 1066;
			label45.Text = "Amount";
			label45.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// tbItem0RequiredAmount
			// 
			tbItem0RequiredAmount.BackColor = Color.FromArgb(28, 30, 31);
			tbItem0RequiredAmount.BorderStyle = BorderStyle.FixedSingle;
			tbItem0RequiredAmount.ForeColor = Color.FromArgb(208, 203, 148);
			tbItem0RequiredAmount.Location = new Point(961, 119);
			tbItem0RequiredAmount.Margin = new Padding(4, 3, 4, 3);
			tbItem0RequiredAmount.Name = "tbItem0RequiredAmount";
			tbItem0RequiredAmount.Size = new Size(46, 23);
			tbItem0RequiredAmount.TabIndex = 1067;
			tbItem0RequiredAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// btnItem0Required
			// 
			btnItem0Required.BackColor = Color.FromArgb(40, 40, 40);
			btnItem0Required.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnItem0Required.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnItem0Required.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnItem0Required.FlatStyle = FlatStyle.Flat;
			btnItem0Required.ForeColor = Color.FromArgb(208, 203, 148);
			btnItem0Required.ImageAlign = ContentAlignment.MiddleLeft;
			btnItem0Required.Location = new Point(644, 117);
			btnItem0Required.Margin = new Padding(4, 3, 4, 3);
			btnItem0Required.Name = "btnItem0Required";
			btnItem0Required.Size = new Size(250, 27);
			btnItem0Required.TabIndex = 1064;
			btnItem0Required.UseVisualStyleBackColor = false;
			// 
			// label24
			// 
			label24.AutoSize = true;
			label24.ForeColor = Color.FromArgb(208, 203, 148);
			label24.Location = new Point(546, 123);
			label24.Margin = new Padding(4, 0, 4, 0);
			label24.Name = "label24";
			label24.Size = new Size(90, 15);
			label24.TabIndex = 1065;
			label24.Text = "Item Required 0";
			label24.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lRequiredQuest
			// 
			lRequiredQuest.AutoSize = true;
			lRequiredQuest.ForeColor = Color.FromArgb(208, 203, 148);
			lRequiredQuest.Location = new Point(546, 90);
			lRequiredQuest.Margin = new Padding(4, 0, 4, 0);
			lRequiredQuest.Name = "lRequiredQuest";
			lRequiredQuest.Size = new Size(130, 15);
			lRequiredQuest.TabIndex = 1063;
			lRequiredQuest.Text = "Previous Quest Needed";
			lRequiredQuest.TextAlign = ContentAlignment.MiddleRight;
			lRequiredQuest.Visible = false;
			// 
			// btnPreviousQuestNeeded
			// 
			btnPreviousQuestNeeded.BackColor = Color.FromArgb(40, 40, 40);
			btnPreviousQuestNeeded.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnPreviousQuestNeeded.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnPreviousQuestNeeded.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnPreviousQuestNeeded.FlatStyle = FlatStyle.Flat;
			btnPreviousQuestNeeded.ForeColor = Color.FromArgb(208, 203, 148);
			btnPreviousQuestNeeded.ImageAlign = ContentAlignment.MiddleLeft;
			btnPreviousQuestNeeded.Location = new Point(684, 84);
			btnPreviousQuestNeeded.Margin = new Padding(4, 3, 4, 3);
			btnPreviousQuestNeeded.Name = "btnPreviousQuestNeeded";
			btnPreviousQuestNeeded.Size = new Size(323, 27);
			btnPreviousQuestNeeded.TabIndex = 1062;
			btnPreviousQuestNeeded.UseVisualStyleBackColor = false;
			btnPreviousQuestNeeded.Visible = false;
			// 
			// groupBox6
			// 
			groupBox6.Controls.Add(cbRvRGradeSelector);
			groupBox6.Controls.Add(label36);
			groupBox6.Controls.Add(cbRvRValueSelector);
			groupBox6.Controls.Add(label37);
			groupBox6.ForeColor = Color.FromArgb(208, 203, 148);
			groupBox6.Location = new Point(298, 171);
			groupBox6.Margin = new Padding(4, 3, 4, 3);
			groupBox6.Name = "groupBox6";
			groupBox6.Padding = new Padding(4, 3, 4, 3);
			groupBox6.Size = new Size(240, 80);
			groupBox6.TabIndex = 1061;
			groupBox6.TabStop = false;
			groupBox6.Text = "RvR Data";
			// 
			// cbRvRGradeSelector
			// 
			cbRvRGradeSelector.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cbRvRGradeSelector.BackColor = Color.FromArgb(28, 30, 31);
			cbRvRGradeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
			cbRvRGradeSelector.Enabled = false;
			cbRvRGradeSelector.ForeColor = Color.FromArgb(208, 203, 148);
			cbRvRGradeSelector.FormattingEnabled = true;
			cbRvRGradeSelector.Location = new Point(54, 51);
			cbRvRGradeSelector.Margin = new Padding(4, 3, 4, 3);
			cbRvRGradeSelector.Name = "cbRvRGradeSelector";
			cbRvRGradeSelector.Size = new Size(178, 23);
			cbRvRGradeSelector.TabIndex = 1007;
			// 
			// label36
			// 
			label36.AutoSize = true;
			label36.ForeColor = Color.FromArgb(208, 203, 148);
			label36.Location = new Point(9, 55);
			label36.Margin = new Padding(4, 0, 4, 0);
			label36.Name = "label36";
			label36.Size = new Size(38, 15);
			label36.TabIndex = 1008;
			label36.Text = "Grade";
			label36.TextAlign = ContentAlignment.MiddleRight;
			// 
			// cbRvRValueSelector
			// 
			cbRvRValueSelector.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cbRvRValueSelector.BackColor = Color.FromArgb(28, 30, 31);
			cbRvRValueSelector.DropDownStyle = ComboBoxStyle.DropDownList;
			cbRvRValueSelector.ForeColor = Color.FromArgb(208, 203, 148);
			cbRvRValueSelector.FormattingEnabled = true;
			cbRvRValueSelector.Location = new Point(54, 22);
			cbRvRValueSelector.Margin = new Padding(4, 3, 4, 3);
			cbRvRValueSelector.Name = "cbRvRValueSelector";
			cbRvRValueSelector.Size = new Size(178, 23);
			cbRvRValueSelector.TabIndex = 16;
			// 
			// label37
			// 
			label37.AutoSize = true;
			label37.ForeColor = Color.FromArgb(208, 203, 148);
			label37.Location = new Point(12, 26);
			label37.Margin = new Padding(4, 0, 4, 0);
			label37.Name = "label37";
			label37.Size = new Size(35, 15);
			label37.TabIndex = 1006;
			label37.Text = "Value";
			label37.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbNeededExperience
			// 
			tbNeededExperience.BackColor = Color.FromArgb(28, 30, 31);
			tbNeededExperience.BorderStyle = BorderStyle.FixedSingle;
			tbNeededExperience.ForeColor = Color.FromArgb(208, 203, 148);
			tbNeededExperience.Location = new Point(687, 55);
			tbNeededExperience.Margin = new Padding(4, 3, 4, 3);
			tbNeededExperience.Name = "tbNeededExperience";
			tbNeededExperience.Size = new Size(320, 23);
			tbNeededExperience.TabIndex = 1057;
			tbNeededExperience.TextAlign = HorizontalAlignment.Center;
			// 
			// label39
			// 
			label39.AutoSize = true;
			label39.ForeColor = Color.FromArgb(208, 203, 148);
			label39.Location = new Point(572, 59);
			label39.Margin = new Padding(4, 0, 4, 0);
			label39.Name = "label39";
			label39.Size = new Size(107, 15);
			label39.TabIndex = 1058;
			label39.Text = "Needed Experience";
			label39.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbMaxLevel
			// 
			tbMaxLevel.BackColor = Color.FromArgb(28, 30, 31);
			tbMaxLevel.BorderStyle = BorderStyle.FixedSingle;
			tbMaxLevel.ForeColor = Color.FromArgb(208, 203, 148);
			tbMaxLevel.Location = new Point(366, 55);
			tbMaxLevel.Margin = new Padding(4, 3, 4, 3);
			tbMaxLevel.Name = "tbMaxLevel";
			tbMaxLevel.Size = new Size(57, 23);
			tbMaxLevel.TabIndex = 1055;
			tbMaxLevel.TextAlign = HorizontalAlignment.Center;
			// 
			// label35
			// 
			label35.AutoSize = true;
			label35.ForeColor = Color.FromArgb(208, 203, 148);
			label35.Location = new Point(299, 59);
			label35.Margin = new Padding(4, 0, 4, 0);
			label35.Name = "label35";
			label35.Size = new Size(59, 15);
			label35.TabIndex = 1056;
			label35.Text = "Max Level";
			label35.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbMinLevel
			// 
			tbMinLevel.BackColor = Color.FromArgb(28, 30, 31);
			tbMinLevel.BorderStyle = BorderStyle.FixedSingle;
			tbMinLevel.ForeColor = Color.FromArgb(208, 203, 148);
			tbMinLevel.Location = new Point(234, 55);
			tbMinLevel.Margin = new Padding(4, 3, 4, 3);
			tbMinLevel.Name = "tbMinLevel";
			tbMinLevel.Size = new Size(57, 23);
			tbMinLevel.TabIndex = 1040;
			tbMinLevel.TextAlign = HorizontalAlignment.Center;
			tbMinLevel.TextChanged += tbAttack_TextChanged;
			// 
			// cbType2
			// 
			cbType2.BackColor = Color.FromArgb(28, 30, 31);
			cbType2.DropDownStyle = ComboBoxStyle.DropDownList;
			cbType2.FlatStyle = FlatStyle.Flat;
			cbType2.ForeColor = Color.Black;
			cbType2.FormattingEnabled = true;
			cbType2.Location = new Point(347, 142);
			cbType2.Margin = new Padding(4, 3, 4, 3);
			cbType2.Name = "cbType2";
			cbType2.Size = new Size(190, 23);
			cbType2.TabIndex = 1053;
			// 
			// label31
			// 
			label31.AutoSize = true;
			label31.ForeColor = Color.FromArgb(208, 203, 148);
			label31.Location = new Point(298, 146);
			label31.Margin = new Padding(4, 0, 4, 0);
			label31.Name = "label31";
			label31.Size = new Size(41, 15);
			label31.TabIndex = 1054;
			label31.Text = "Type 2";
			label31.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.ForeColor = Color.FromArgb(208, 203, 148);
			label8.Location = new Point(168, 59);
			label8.Margin = new Padding(4, 0, 4, 0);
			label8.Name = "label8";
			label8.Size = new Size(58, 15);
			label8.TabIndex = 1041;
			label8.Text = "Min Level";
			label8.TextAlign = ContentAlignment.MiddleRight;
			// 
			// cbType1
			// 
			cbType1.BackColor = Color.FromArgb(28, 30, 31);
			cbType1.DropDownStyle = ComboBoxStyle.DropDownList;
			cbType1.FlatStyle = FlatStyle.Flat;
			cbType1.ForeColor = Color.Black;
			cbType1.FormattingEnabled = true;
			cbType1.Location = new Point(347, 113);
			cbType1.Margin = new Padding(4, 3, 4, 3);
			cbType1.Name = "cbType1";
			cbType1.Size = new Size(190, 23);
			cbType1.TabIndex = 1051;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.ForeColor = Color.FromArgb(208, 203, 148);
			label5.Location = new Point(298, 117);
			label5.Margin = new Padding(4, 0, 4, 0);
			label5.Name = "label5";
			label5.Size = new Size(41, 15);
			label5.TabIndex = 1052;
			label5.Text = "Type 1";
			label5.TextAlign = ContentAlignment.MiddleRight;
			// 
			// cbEnable
			// 
			cbEnable.AutoSize = true;
			cbEnable.ForeColor = Color.FromArgb(208, 203, 148);
			cbEnable.Location = new Point(99, 57);
			cbEnable.Margin = new Padding(4, 3, 4, 3);
			cbEnable.Name = "cbEnable";
			cbEnable.Size = new Size(61, 19);
			cbEnable.TabIndex = 1050;
			cbEnable.Text = "Enable";
			cbEnable.UseVisualStyleBackColor = true;
			// 
			// cbJob
			// 
			cbJob.AllowDrop = true;
			cbJob.BackColor = Color.FromArgb(28, 30, 31);
			cbJob.DropDownStyle = ComboBoxStyle.DropDownList;
			cbJob.FlatStyle = FlatStyle.Flat;
			cbJob.ForeColor = Color.FromArgb(208, 203, 148);
			cbJob.FormattingEnabled = true;
			cbJob.Location = new Point(464, 55);
			cbJob.Margin = new Padding(4, 3, 4, 3);
			cbJob.Name = "cbJob";
			cbJob.Size = new Size(100, 23);
			cbJob.TabIndex = 1038;
			cbJob.Visible = false;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.ForeColor = Color.FromArgb(208, 203, 148);
			label7.Location = new Point(431, 59);
			label7.Margin = new Padding(4, 0, 4, 0);
			label7.Name = "label7";
			label7.Size = new Size(25, 15);
			label7.TabIndex = 1039;
			label7.Text = "Job";
			label7.TextAlign = ContentAlignment.MiddleRight;
			label7.Visible = false;
			// 
			// btnUpdate
			// 
			btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			btnUpdate.BackColor = Color.FromArgb(40, 40, 40);
			btnUpdate.Enabled = false;
			btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnUpdate.FlatStyle = FlatStyle.Flat;
			btnUpdate.Location = new Point(7, 22);
			btnUpdate.Margin = new Padding(4, 3, 4, 3);
			btnUpdate.Name = "btnUpdate";
			btnUpdate.Size = new Size(1000, 27);
			btnUpdate.TabIndex = 999;
			btnUpdate.Text = "Update";
			btnUpdate.UseVisualStyleBackColor = false;
			btnUpdate.Click += btnUpdate_Click;
			// 
			// cbType0
			// 
			cbType0.BackColor = Color.FromArgb(28, 30, 31);
			cbType0.DropDownStyle = ComboBoxStyle.DropDownList;
			cbType0.FlatStyle = FlatStyle.Flat;
			cbType0.ForeColor = Color.Black;
			cbType0.FormattingEnabled = true;
			cbType0.Location = new Point(347, 84);
			cbType0.Margin = new Padding(4, 3, 4, 3);
			cbType0.Name = "cbType0";
			cbType0.Size = new Size(190, 23);
			cbType0.TabIndex = 16;
			cbType0.SelectedIndexChanged += cbGradeSelector_SelectedIndexChanged;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.ForeColor = Color.FromArgb(208, 203, 148);
			label1.Location = new Point(8, 59);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(18, 15);
			label1.TabIndex = 1;
			label1.Text = "ID";
			label1.TextAlign = ContentAlignment.MiddleRight;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.ForeColor = Color.FromArgb(208, 203, 148);
			label3.Location = new Point(298, 88);
			label3.Margin = new Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new Size(41, 15);
			label3.TabIndex = 1006;
			label3.Text = "Type 0";
			label3.TextAlign = ContentAlignment.MiddleRight;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(tbConditionDescription);
			groupBox2.Controls.Add(label27);
			groupBox2.Controls.Add(tbRewardDescription);
			groupBox2.Controls.Add(label23);
			groupBox2.Controls.Add(cbNationSelector);
			groupBox2.Controls.Add(tbName);
			groupBox2.Controls.Add(label2);
			groupBox2.Controls.Add(tbStartDescription);
			groupBox2.Controls.Add(label19);
			groupBox2.FlatStyle = FlatStyle.Flat;
			groupBox2.Location = new Point(8, 84);
			groupBox2.Margin = new Padding(4, 3, 4, 3);
			groupBox2.Name = "groupBox2";
			groupBox2.Padding = new Padding(4, 3, 4, 3);
			groupBox2.Size = new Size(282, 341);
			groupBox2.TabIndex = 1000;
			groupBox2.TabStop = false;
			// 
			// tbConditionDescription
			// 
			tbConditionDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbConditionDescription.BackColor = Color.FromArgb(28, 30, 31);
			tbConditionDescription.BorderStyle = BorderStyle.FixedSingle;
			tbConditionDescription.ForeColor = Color.FromArgb(208, 203, 148);
			tbConditionDescription.Location = new Point(8, 269);
			tbConditionDescription.Margin = new Padding(4, 3, 4, 3);
			tbConditionDescription.Multiline = true;
			tbConditionDescription.Name = "tbConditionDescription";
			tbConditionDescription.ScrollBars = ScrollBars.Vertical;
			tbConditionDescription.Size = new Size(266, 66);
			tbConditionDescription.TabIndex = 18;
			// 
			// label27
			// 
			label27.AutoSize = true;
			label27.ForeColor = Color.FromArgb(208, 203, 148);
			label27.Location = new Point(8, 251);
			label27.Margin = new Padding(4, 0, 4, 0);
			label27.Name = "label27";
			label27.Size = new Size(123, 15);
			label27.TabIndex = 19;
			label27.Text = "Condition Description";
			label27.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbRewardDescription
			// 
			tbRewardDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbRewardDescription.BackColor = Color.FromArgb(28, 30, 31);
			tbRewardDescription.BorderStyle = BorderStyle.FixedSingle;
			tbRewardDescription.ForeColor = Color.FromArgb(208, 203, 148);
			tbRewardDescription.Location = new Point(8, 182);
			tbRewardDescription.Margin = new Padding(4, 3, 4, 3);
			tbRewardDescription.Multiline = true;
			tbRewardDescription.Name = "tbRewardDescription";
			tbRewardDescription.ScrollBars = ScrollBars.Vertical;
			tbRewardDescription.Size = new Size(266, 66);
			tbRewardDescription.TabIndex = 16;
			// 
			// label23
			// 
			label23.AutoSize = true;
			label23.ForeColor = Color.FromArgb(208, 203, 148);
			label23.Location = new Point(8, 164);
			label23.Margin = new Padding(4, 0, 4, 0);
			label23.Name = "label23";
			label23.Size = new Size(109, 15);
			label23.TabIndex = 17;
			label23.Text = "Reward Description";
			label23.TextAlign = ContentAlignment.MiddleRight;
			// 
			// cbNationSelector
			// 
			cbNationSelector.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cbNationSelector.BackColor = Color.FromArgb(28, 30, 31);
			cbNationSelector.DropDownStyle = ComboBoxStyle.DropDownList;
			cbNationSelector.ForeColor = Color.FromArgb(208, 203, 148);
			cbNationSelector.FormattingEnabled = true;
			cbNationSelector.Location = new Point(8, 22);
			cbNationSelector.Margin = new Padding(4, 3, 4, 3);
			cbNationSelector.Name = "cbNationSelector";
			cbNationSelector.Size = new Size(266, 23);
			cbNationSelector.TabIndex = 11;
			cbNationSelector.SelectedIndexChanged += cbNationSelector_SelectedIndexChanged;
			// 
			// tbName
			// 
			tbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbName.BackColor = Color.FromArgb(28, 30, 31);
			tbName.BorderStyle = BorderStyle.FixedSingle;
			tbName.ForeColor = Color.FromArgb(208, 203, 148);
			tbName.Location = new Point(55, 51);
			tbName.Margin = new Padding(4, 3, 4, 3);
			tbName.Name = "tbName";
			tbName.Size = new Size(219, 23);
			tbName.TabIndex = 12;
			tbName.TextChanged += tbName_TextChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.ForeColor = Color.FromArgb(208, 203, 148);
			label2.Location = new Point(8, 55);
			label2.Margin = new Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new Size(39, 15);
			label2.TabIndex = 14;
			label2.Text = "Name";
			label2.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbStartDescription
			// 
			tbStartDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbStartDescription.BackColor = Color.FromArgb(28, 30, 31);
			tbStartDescription.BorderStyle = BorderStyle.FixedSingle;
			tbStartDescription.ForeColor = Color.FromArgb(208, 203, 148);
			tbStartDescription.Location = new Point(8, 95);
			tbStartDescription.Margin = new Padding(4, 3, 4, 3);
			tbStartDescription.Multiline = true;
			tbStartDescription.Name = "tbStartDescription";
			tbStartDescription.ScrollBars = ScrollBars.Vertical;
			tbStartDescription.Size = new Size(266, 66);
			tbStartDescription.TabIndex = 13;
			// 
			// label19
			// 
			label19.AutoSize = true;
			label19.ForeColor = Color.FromArgb(208, 203, 148);
			label19.Location = new Point(8, 77);
			label19.Margin = new Padding(4, 0, 4, 0);
			label19.Name = "label19";
			label19.Size = new Size(94, 15);
			label19.TabIndex = 15;
			label19.Text = "Start Description";
			label19.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbID
			// 
			tbID.BackColor = Color.FromArgb(28, 30, 31);
			tbID.BorderStyle = BorderStyle.FixedSingle;
			tbID.ForeColor = Color.FromArgb(208, 203, 148);
			tbID.Location = new Point(34, 55);
			tbID.Margin = new Padding(4, 3, 4, 3);
			tbID.Name = "tbID";
			tbID.ReadOnly = true;
			tbID.Size = new Size(57, 23);
			tbID.TabIndex = 1;
			tbID.TextAlign = HorizontalAlignment.Center;
			// 
			// btnCopy
			// 
			btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnCopy.BackColor = Color.FromArgb(40, 40, 40);
			btnCopy.Enabled = false;
			btnCopy.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnCopy.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnCopy.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnCopy.FlatStyle = FlatStyle.Flat;
			btnCopy.ForeColor = Color.FromArgb(208, 203, 148);
			btnCopy.Location = new Point(169, 522);
			btnCopy.Margin = new Padding(4, 3, 4, 3);
			btnCopy.Name = "btnCopy";
			btnCopy.Size = new Size(70, 27);
			btnCopy.TabIndex = 0;
			btnCopy.Text = "Copy";
			btnCopy.UseVisualStyleBackColor = false;
			btnCopy.Click += btnCopy_Click;
			// 
			// btnDelete
			// 
			btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnDelete.BackColor = Color.FromArgb(40, 40, 40);
			btnDelete.Enabled = false;
			btnDelete.FlatAppearance.BorderColor = Color.FromArgb(91, 85, 76);
			btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
			btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 56, 54);
			btnDelete.FlatStyle = FlatStyle.Flat;
			btnDelete.ForeColor = Color.FromArgb(208, 203, 148);
			btnDelete.Location = new Point(247, 522);
			btnDelete.Margin = new Padding(4, 3, 4, 3);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(70, 27);
			btnDelete.TabIndex = 0;
			btnDelete.Text = "Delete";
			btnDelete.UseVisualStyleBackColor = false;
			btnDelete.Click += btnDelete_Click;
			// 
			// tbSearch
			// 
			tbSearch.BackColor = Color.FromArgb(28, 30, 31);
			tbSearch.BorderStyle = BorderStyle.FixedSingle;
			tbSearch.ForeColor = Color.FromArgb(208, 203, 148);
			tbSearch.Location = new Point(13, 12);
			tbSearch.Margin = new Padding(4, 3, 4, 3);
			tbSearch.Name = "tbSearch";
			tbSearch.Size = new Size(304, 23);
			tbSearch.TabIndex = 0;
			tbSearch.TextChanged += tbSearch_TextChanged;
			tbSearch.KeyDown += tbSearch_KeyDown;
			// 
			// panel1
			// 
			panel1.Location = new Point(0, 11);
			panel1.Name = "panel1";
			panel1.Size = new Size(1015, 526);
			panel1.TabIndex = 1087;
			// 
			// QuestEditor
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(40, 40, 40);
			ClientSize = new Size(1353, 561);
			Controls.Add(tbSearch);
			Controls.Add(btnDelete);
			Controls.Add(btnCopy);
			Controls.Add(MainList);
			Controls.Add(btnAddNew);
			Controls.Add(btnReload);
			Controls.Add(groupBox1);
			DoubleBuffered = true;
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = Properties.Resources.NG;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimumSize = new Size(1040, 580);
			Name = "QuestEditor";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Quest Editor";
			FormClosing += RareOptionEditor_FormClosing;
			Load += RareOptionEditor_LoadAsync;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox6.ResumeLayout(false);
			groupBox6.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btnReload;
		private System.Windows.Forms.Button btnAddNew;
		private System.Windows.Forms.ListBox MainList;
		private System.Windows.Forms.GroupBox groupBox1;
		private TextBox tbID;
		private Button btnUpdate;
		private Button btnCopy;
		private Button btnDelete;
		private Label label1;
		private Label label2;
		private TextBox tbName;
		private ComboBox cbNationSelector;
		private GroupBox groupBox2;
		private Label label3;
		private TextBox tbSearch;
		private ComboBox cbType0;
		private ComboBox cbJob;
		private Label label7;
		private TextBox tbMinLevel;
		private Label label8;
		private CheckBox cbEnable;
		private TextBox tbStartDescription;
		private Label label19;
		private TextBox tbRewardDescription;
		private Label label23;
		private TextBox tbConditionDescription;
		private Label label27;
		private ComboBox cbType1;
		private Label label5;
		private ComboBox cbType2;
		private Label label31;
		private TextBox tbMaxLevel;
		private Label label35;
		private TextBox tbNeededExperience;
		private Label label39;
		private ComboBox cbStartFrom;
		private Label label4;
		private GroupBox groupBox6;
		private ComboBox cbRvRGradeSelector;
		private Label label36;
		private ComboBox cbRvRValueSelector;
		private Label label37;
		private Label lRequiredQuest;
		private Button btnPreviousQuestNeeded;
		private Button btnNPCID;
		private Label lbStartFrom;
		private ComboBox cbZoneNumSelector;
		private Label label12;
		private ComboBox comboBox1;
		private Button button1;
		private Label label13;
		private Label label14;
		private Label label17;
		private Label label18;
		private Label label10;
		private Label label11;
		private Label label15;
		private TextBox tbItem2RequiredAmount;
		private Button btnItem2Required;
		private Label label16;
		private Label label6;
		private TextBox tbItem1RequiredAmount;
		private Button btnItem1Required;
		private Label label9;
		private Label label45;
		private TextBox tbItem0RequiredAmount;
		private Button btnItem0Required;
		private Label label24;
		private TextBox tbItem3RequiredAmount;
		private TextBox tbItem4RequiredAmount;
		private Button btnItem4Required;
		private Button btnItem3Required;
		private GroupBox groupBox3;
		private GroupBox groupBox4;
		private GroupBox groupBox5;
		private Panel panel1;
	}
}