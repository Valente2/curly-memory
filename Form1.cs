namespace curly_memory;


public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        textBox1.Multiline = true;
        textBox1.ReadOnly = true;
        textBox2.ReadOnly = true;
        label1.Text = "Neurotransmiter levels:";
        label2.Text = "Neuron atrophy";
        label3.Text = "Battery Power";
        textBox3.ReadOnly = true;
        int battery = 100;
        int rand;
        int rand2;
        string tex = "";
        string tex2 = "";
        string tex3 = "";
        tex3 = battery.ToString();
        textBox3.Text = tex3;
        await Task.Run(async () =>
        {
            while (true)
            {
                rand = Random.Shared.Next();
                tex = rand.ToString();
                textBox1.Text = tex;
                rand2 = Random.Shared.Next();
                tex2 = rand2.ToString();
                textBox2.Text = tex2;
                await Task.Delay(1000);
                
            }
            
        });

        await Task.Run(async () =>
        {
            while (true)
            {
                tex3 = battery.ToString();
                textBox3.Text = tex3;
                battery--;
                await Task.Delay(180000);
            }
        });


    }


    private void toolStripMenuItem1_Click(object sender, EventArgs e)
    {
       Application.Exit();
    }
    
    private void textBox1_TextChanged(object sender, EventArgs e)
    {}
    
    private void textBox2_TextChanged(object sender, EventArgs e)
    {}
    private void textBox3_TextChanged(object sender, EventArgs e)
    {}
    private void label1_Click(object sender, EventArgs e)
    {}
    private void label2_Click(object sender, EventArgs e)
    {}
    private void label3_Click(object sender, EventArgs e)
    {}
}