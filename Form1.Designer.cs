namespace curly_memory;

partial class Form1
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        textBox1 = new System.Windows.Forms.TextBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        textBox2 = new System.Windows.Forms.TextBox();
        menuStrip1 = new System.Windows.Forms.MenuStrip();
        fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        label3 = new System.Windows.Forms.Label();
        textBox3 = new System.Windows.Forms.TextBox();
        menuStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(388, 69);
        textBox1.Multiline = true;
        textBox1.Name = "textBox1";
        textBox1.ReadOnly = true;
        textBox1.Size = new System.Drawing.Size(140, 30);
        textBox1.TabIndex = 0;
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(184, 78);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(159, 21);
        label1.TabIndex = 1;
        label1.Click += label1_Click;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(205, 129);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(138, 27);
        label2.TabIndex = 2;
        label2.Click += label2_Click;
        // 
        // textBox2
        // 
        textBox2.Location = new System.Drawing.Point(388, 126);
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(140, 27);
        textBox2.TabIndex = 3;
        // 
        // menuStrip1
        // 
        menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem });
        menuStrip1.Location = new System.Drawing.Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new System.Drawing.Size(622, 28);
        menuStrip1.TabIndex = 4;
        menuStrip1.Text = "menuStrip1";
        // 
        // fileToolStripMenuItem
        // 
        fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { exitToolStripMenuItem });
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
        fileToolStripMenuItem.Text = "File";
        // 
        // exitToolStripMenuItem
        // 
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.Size = new System.Drawing.Size(116, 26);
        exitToolStripMenuItem.Text = "Exit";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(205, 198);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(137, 30);
        label3.TabIndex = 5;
        label3.Text = "label3";
        label3.Click += label3_Click;
        // 
        // textBox3
        // 
        textBox3.Location = new System.Drawing.Point(386, 200);
        textBox3.Name = "textBox3";
        textBox3.Size = new System.Drawing.Size(141, 27);
        textBox3.TabIndex = 6;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(622, 977);
        Controls.Add(textBox3);
        Controls.Add(label3);
        Controls.Add(textBox2);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(textBox1);
        Controls.Add(menuStrip1);
        Cursor = System.Windows.Forms.Cursors.AppStarting;
        Icon = ((System.Drawing.Icon)resources.GetObject("$this.Icon"));
        MainMenuStrip = menuStrip1;
        Text = "ARE YOU, ARE YOU COMING TO THE TREE";
        Load += Form1_Load;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TextBox textBox3;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

    private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;

    private System.Windows.Forms.MenuStrip menuStrip1;

    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox textBox1;

    #endregion
}
