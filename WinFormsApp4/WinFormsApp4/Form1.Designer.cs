using System.Drawing;
using System.Windows.Forms;

namespace QueueMergerApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSurname;
        private Button btnAddToQueue1;
        private Button btnAddToQueue2;
        private Button btnMergeQueues;
        private Button btnClearAll;
        private ListBox lstQueue1;
        private ListBox lstQueue2;
        private ListBox lstMergedQueue;
        private Label lblQueue1;
        private Label lblQueue2;
        private Label lblMergedQueue;
        private Label lblStatus;
        private Label lblInstruction;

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
            this.components = new System.ComponentModel.Container();
            this.Size = new Size(850, 650);
            this.Text = "Объединение очередей клиентов";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Gray;
            this.Padding = new Padding(10);

            // Instruction Label
            this.lblInstruction = new Label();
            this.lblInstruction.Location = new Point(20, 15);
            this.lblInstruction.Size = new Size(800, 40);
            this.lblInstruction.Text = "Введите фамилию клиента и добавьте в одну из очередей, затем нажмите 'Объединить очереди'";
            this.lblInstruction.Font = new Font("Arial", 10, FontStyle.Bold);
            this.lblInstruction.ForeColor = Color.White;
            this.Controls.Add(this.lblInstruction);

            // Surname TextBox
            this.txtSurname = new TextBox();
            this.txtSurname.Location = new Point(20, 60);
            this.txtSurname.Size = new Size(200, 25);
            this.txtSurname.Font = new Font("Arial", 10);
            this.txtSurname.PlaceholderText = "Введите фамилию";
            this.txtSurname.KeyDown += new KeyEventHandler(this.TxtSurname_KeyDown);
            this.Controls.Add(this.txtSurname);

            // Add to Queue 1 Button
            this.btnAddToQueue1 = new Button();
            this.btnAddToQueue1.Location = new Point(230, 60);
            this.btnAddToQueue1.Size = new Size(130, 30);
            this.btnAddToQueue1.Text = "Добавить в очередь 1";
            this.btnAddToQueue1.BackColor = Color.White;
            this.btnAddToQueue1.Font = new Font("Arial", 9, FontStyle.Bold);
            this.btnAddToQueue1.UseVisualStyleBackColor = false;
            this.btnAddToQueue1.Click += new EventHandler(this.BtnAddToQueue1_Click);
            this.Controls.Add(this.btnAddToQueue1);

            // Add to Queue 2 Button
            this.btnAddToQueue2 = new Button();
            this.btnAddToQueue2.Location = new Point(370, 60);
            this.btnAddToQueue2.Size = new Size(130, 30);
            this.btnAddToQueue2.Text = "Добавить в очередь 2";
            this.btnAddToQueue2.BackColor = Color.LightGreen;
            this.btnAddToQueue2.Font = new Font("Arial", 9, FontStyle.Bold);
            this.btnAddToQueue2.UseVisualStyleBackColor = false;
            this.btnAddToQueue2.Click += new EventHandler(this.BtnAddToQueue2_Click);
            this.Controls.Add(this.btnAddToQueue2);

            // Merge Queues Button
            this.btnMergeQueues = new Button();
            this.btnMergeQueues.Location = new Point(510, 60);
            this.btnMergeQueues.Size = new Size(130, 30);
            this.btnMergeQueues.Text = "Объединить очереди";
            this.btnMergeQueues.BackColor = Color.Gold;
            this.btnMergeQueues.Font = new Font("Arial", 9, FontStyle.Bold);
            this.btnMergeQueues.UseVisualStyleBackColor = false;
            this.btnMergeQueues.Click += new EventHandler(this.BtnMergeQueues_Click);
            this.Controls.Add(this.btnMergeQueues);

            // Clear All Button
            this.btnClearAll = new Button();
            this.btnClearAll.Location = new Point(650, 60);
            this.btnClearAll.Size = new Size(130, 30);
            this.btnClearAll.Text = "Очистить все";
            this.btnClearAll.BackColor = Color.LightCoral;
            this.btnClearAll.Font = new Font("Arial", 9, FontStyle.Bold);
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new EventHandler(this.BtnClearAll_Click);
            this.Controls.Add(this.btnClearAll);

            // Queue 1 Label
            this.lblQueue1 = new Label();
            this.lblQueue1.Location = new Point(20, 110);
            this.lblQueue1.Size = new Size(250, 25);
            this.lblQueue1.Text = "Очередь 1 (клиенты):";
            this.lblQueue1.Font = new Font("Arial", 10, FontStyle.Bold);
            this.lblQueue1.ForeColor = Color.Blue;
            this.Controls.Add(this.lblQueue1);

            // Queue 1 ListBox
            this.lstQueue1 = new ListBox();
            this.lstQueue1.Location = new Point(20, 140);
            this.lstQueue1.Size = new Size(250, 300);
            this.lstQueue1.Font = new Font("Arial", 10);
            this.lstQueue1.BackColor = Color.White;
            this.Controls.Add(this.lstQueue1);

            // Queue 2 Label
            this.lblQueue2 = new Label();
            this.lblQueue2.Location = new Point(290, 110);
            this.lblQueue2.Size = new Size(250, 25);
            this.lblQueue2.Text = "Очередь 2 (клиенты):";
            this.lblQueue2.Font = new Font("Arial", 10, FontStyle.Bold);
            this.lblQueue2.ForeColor = Color.White;
            this.Controls.Add(this.lblQueue2);

            // Queue 2 ListBox
            this.lstQueue2 = new ListBox();
            this.lstQueue2.Location = new Point(290, 140);
            this.lstQueue2.Size = new Size(250, 300);
            this.lstQueue2.Font = new Font("Arial", 10);
            this.lstQueue2.BackColor = Color.White;
            this.Controls.Add(this.lstQueue2);

            // Merged Queue Label
            this.lblMergedQueue = new Label();
            this.lblMergedQueue.Location = new Point(560, 110);
            this.lblMergedQueue.Size = new Size(250, 25);
            this.lblMergedQueue.Text = "Объединенная очередь:";
            this.lblMergedQueue.Font = new Font("Arial", 10, FontStyle.Bold);
            this.lblMergedQueue.ForeColor = Color.DarkOrange;
            this.Controls.Add(this.lblMergedQueue);

            // Merged Queue ListBox
            this.lstMergedQueue = new ListBox();
            this.lstMergedQueue.Location = new Point(560, 140);
            this.lstMergedQueue.Size = new Size(250, 300);
            this.lstMergedQueue.Font = new Font("Arial", 10);
            this.lstMergedQueue.BackColor = Color.White;
            this.Controls.Add(this.lstMergedQueue);

            // Status Label
            this.lblStatus = new Label();
            this.lblStatus.Location = new Point(20, 460);
            this.lblStatus.Size = new Size(790, 40);
            this.lblStatus.Text = "Готов к работе. Введите фамилию клиента и выберите очередь для добавления.";
            this.lblStatus.Font = new Font("Arial", 10);
            this.lblStatus.BorderStyle = BorderStyle.FixedSingle;
            this.lblStatus.BackColor = Color.White;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatus.Padding = new Padding(5);
            this.Controls.Add(this.lblStatus);
        }

        #endregion
    }
}
