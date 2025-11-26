
namespace HvorenkovAO_01_01
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.iblBaseTitle = new System.Windows.Forms.Label();
            this.iblName = new System.Windows.Forms.Label();
            this.iblProtein = new System.Windows.Forms.Label();
            this.iblCarbs = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtProtein = new System.Windows.Forms.TextBox();
            this.txtCarbs = new System.Windows.Forms.TextBox();
            this.btnCreateBase = new System.Windows.Forms.Button();
            this.info = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.iblName2 = new System.Windows.Forms.Label();
            this.iblProtein2 = new System.Windows.Forms.Label();
            this.iblCarbs2 = new System.Windows.Forms.Label();
            this.txtName2 = new System.Windows.Forms.TextBox();
            this.txtProtein2 = new System.Windows.Forms.TextBox();
            this.txtCarbs2 = new System.Windows.Forms.TextBox();
            this.btnCreateChild = new System.Windows.Forms.Button();
            this.btnShowChild = new System.Windows.Forms.Button();
            this.iblFats = new System.Windows.Forms.Label();
            this.txtFats = new System.Windows.Forms.TextBox();
            this.txtBaseInfo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtChildInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // iblBaseTitle
            // 
            this.iblBaseTitle.AutoSize = true;
            this.iblBaseTitle.Location = new System.Drawing.Point(77, 62);
            this.iblBaseTitle.Name = "iblBaseTitle";
            this.iblBaseTitle.Size = new System.Drawing.Size(84, 13);
            this.iblBaseTitle.TabIndex = 0;
            this.iblBaseTitle.Text = "базовый класс";
            // 
            // iblName
            // 
            this.iblName.AutoSize = true;
            this.iblName.Location = new System.Drawing.Point(78, 106);
            this.iblName.Name = "iblName";
            this.iblName.Size = new System.Drawing.Size(57, 13);
            this.iblName.TabIndex = 0;
            this.iblName.Text = "Название";
            // 
            // iblProtein
            // 
            this.iblProtein.AutoSize = true;
            this.iblProtein.Location = new System.Drawing.Point(77, 170);
            this.iblProtein.Name = "iblProtein";
            this.iblProtein.Size = new System.Drawing.Size(38, 13);
            this.iblProtein.TabIndex = 0;
            this.iblProtein.Text = "Белки";
            // 
            // iblCarbs
            // 
            this.iblCarbs.AutoSize = true;
            this.iblCarbs.Location = new System.Drawing.Point(77, 235);
            this.iblCarbs.Name = "iblCarbs";
            this.iblCarbs.Size = new System.Drawing.Size(58, 13);
            this.iblCarbs.TabIndex = 0;
            this.iblCarbs.Text = "Углеводы";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(81, 137);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 20);
            this.txtName.TabIndex = 1;
            // 
            // txtProtein
            // 
            this.txtProtein.Location = new System.Drawing.Point(80, 199);
            this.txtProtein.Name = "txtProtein";
            this.txtProtein.Size = new System.Drawing.Size(100, 20);
            this.txtProtein.TabIndex = 1;
            // 
            // txtCarbs
            // 
            this.txtCarbs.Location = new System.Drawing.Point(81, 265);
            this.txtCarbs.Name = "txtCarbs";
            this.txtCarbs.Size = new System.Drawing.Size(100, 20);
            this.txtCarbs.TabIndex = 1;
            // 
            // btnCreateBase
            // 
            this.btnCreateBase.Location = new System.Drawing.Point(81, 314);
            this.btnCreateBase.Name = "btnCreateBase";
            this.btnCreateBase.Size = new System.Drawing.Size(75, 23);
            this.btnCreateBase.TabIndex = 2;
            this.btnCreateBase.Text = "добавить";
            this.btnCreateBase.UseVisualStyleBackColor = true;
            this.btnCreateBase.Click += new System.EventHandler(this.btnCreateBase_Click);
            // 
            // info
            // 
            this.info.Location = new System.Drawing.Point(80, 354);
            this.info.Name = "info";
            this.info.Size = new System.Drawing.Size(148, 23);
            this.info.TabIndex = 2;
            this.info.Text = "Показать информацию";
            this.info.UseVisualStyleBackColor = true;
            this.info.Click += new System.EventHandler(this.btnShowBase_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(406, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Второй класс\r\n";
            // 
            // iblName2
            // 
            this.iblName2.AutoSize = true;
            this.iblName2.Location = new System.Drawing.Point(407, 106);
            this.iblName2.Name = "iblName2";
            this.iblName2.Size = new System.Drawing.Size(57, 13);
            this.iblName2.TabIndex = 0;
            this.iblName2.Text = "Название";
            // 
            // iblProtein2
            // 
            this.iblProtein2.AutoSize = true;
            this.iblProtein2.Location = new System.Drawing.Point(406, 170);
            this.iblProtein2.Name = "iblProtein2";
            this.iblProtein2.Size = new System.Drawing.Size(38, 13);
            this.iblProtein2.TabIndex = 0;
            this.iblProtein2.Text = "Белки";
            // 
            // iblCarbs2
            // 
            this.iblCarbs2.AutoSize = true;
            this.iblCarbs2.Location = new System.Drawing.Point(406, 235);
            this.iblCarbs2.Name = "iblCarbs2";
            this.iblCarbs2.Size = new System.Drawing.Size(58, 13);
            this.iblCarbs2.TabIndex = 0;
            this.iblCarbs2.Text = "Углеводы";
            // 
            // txtName2
            // 
            this.txtName2.Location = new System.Drawing.Point(410, 137);
            this.txtName2.Name = "txtName2";
            this.txtName2.Size = new System.Drawing.Size(100, 20);
            this.txtName2.TabIndex = 1;
            // 
            // txtProtein2
            // 
            this.txtProtein2.Location = new System.Drawing.Point(409, 199);
            this.txtProtein2.Name = "txtProtein2";
            this.txtProtein2.Size = new System.Drawing.Size(100, 20);
            this.txtProtein2.TabIndex = 1;
            // 
            // txtCarbs2
            // 
            this.txtCarbs2.Location = new System.Drawing.Point(410, 265);
            this.txtCarbs2.Name = "txtCarbs2";
            this.txtCarbs2.Size = new System.Drawing.Size(100, 20);
            this.txtCarbs2.TabIndex = 1;
            // 
            // btnCreateChild
            // 
            this.btnCreateChild.Location = new System.Drawing.Point(410, 375);
            this.btnCreateChild.Name = "btnCreateChild";
            this.btnCreateChild.Size = new System.Drawing.Size(75, 23);
            this.btnCreateChild.TabIndex = 2;
            this.btnCreateChild.Text = "добавить";
            this.btnCreateChild.UseVisualStyleBackColor = true;
            this.btnCreateChild.Click += new System.EventHandler(this.btnCreateChild_Click);
            // 
            // btnShowChild
            // 
            this.btnShowChild.Location = new System.Drawing.Point(409, 415);
            this.btnShowChild.Name = "btnShowChild";
            this.btnShowChild.Size = new System.Drawing.Size(148, 23);
            this.btnShowChild.TabIndex = 2;
            this.btnShowChild.Text = "Показать информацию";
            this.btnShowChild.UseVisualStyleBackColor = true;
            this.btnShowChild.Click += new System.EventHandler(this.btnShowChild_Click);
            // 
            // iblFats
            // 
            this.iblFats.AutoSize = true;
            this.iblFats.Location = new System.Drawing.Point(406, 300);
            this.iblFats.Name = "iblFats";
            this.iblFats.Size = new System.Drawing.Size(35, 13);
            this.iblFats.TabIndex = 0;
            this.iblFats.Text = "жиры";
            // 
            // txtFats
            // 
            this.txtFats.Location = new System.Drawing.Point(410, 330);
            this.txtFats.Name = "txtFats";
            this.txtFats.Size = new System.Drawing.Size(100, 20);
            this.txtFats.TabIndex = 1;
            // 
            // txtBaseInfo
            // 
            this.txtBaseInfo.Location = new System.Drawing.Point(81, 415);
            this.txtBaseInfo.Name = "txtBaseInfo";
            this.txtBaseInfo.Size = new System.Drawing.Size(100, 20);
            this.txtBaseInfo.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(80, 461);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 4;
            // 
            // txtChildInfo
            // 
            this.txtChildInfo.AutoSize = true;
            this.txtChildInfo.Location = new System.Drawing.Point(429, 461);
            this.txtChildInfo.Name = "txtChildInfo";
            this.txtChildInfo.Size = new System.Drawing.Size(0, 13);
            this.txtChildInfo.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 614);
            this.Controls.Add(this.txtChildInfo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBaseInfo);
            this.Controls.Add(this.btnShowChild);
            this.Controls.Add(this.btnCreateChild);
            this.Controls.Add(this.info);
            this.Controls.Add(this.txtFats);
            this.Controls.Add(this.txtCarbs2);
            this.Controls.Add(this.btnCreateBase);
            this.Controls.Add(this.txtProtein2);
            this.Controls.Add(this.txtCarbs);
            this.Controls.Add(this.txtName2);
            this.Controls.Add(this.iblFats);
            this.Controls.Add(this.txtProtein);
            this.Controls.Add(this.iblCarbs2);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.iblProtein2);
            this.Controls.Add(this.iblCarbs);
            this.Controls.Add(this.iblName2);
            this.Controls.Add(this.iblProtein);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.iblName);
            this.Controls.Add(this.iblBaseTitle);
            this.Name = "Form1";
            this.Text = "1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label iblBaseTitle;
        private System.Windows.Forms.Label iblName;
        private System.Windows.Forms.Label iblProtein;
        private System.Windows.Forms.Label iblCarbs;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtProtein;
        private System.Windows.Forms.TextBox txtCarbs;
        private System.Windows.Forms.Button btnCreateBase;
        private System.Windows.Forms.Button info;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label iblName2;
        private System.Windows.Forms.Label iblProtein2;
        private System.Windows.Forms.Label iblCarbs2;
        private System.Windows.Forms.TextBox txtName2;
        private System.Windows.Forms.TextBox txtProtein2;
        private System.Windows.Forms.TextBox txtCarbs2;
        private System.Windows.Forms.Button btnCreateChild;
        private System.Windows.Forms.Button btnShowChild;
        private System.Windows.Forms.Label iblFats;
        private System.Windows.Forms.TextBox txtFats;
        private System.Windows.Forms.TextBox txtBaseInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label txtChildInfo;
    }
}

