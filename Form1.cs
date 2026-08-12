using Python.Runtime;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
namespace excelToDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Runtime.PythonDLL = "python313.dll";
            destButton.Enabled = false;
            dest.Enabled = false;
            doButton.Enabled = false;
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = false;

            source.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            sourceButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            destButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            doButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void Form1_Load(object sender, EventArgs e) //Initializing Python Engine
        {
            try
            {
                PythonEngine.Initialize();
                PythonEngine.BeginAllowThreads();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Python init failed:  " + ex.Message);
            }
        }

        string sourcePath="";
        private void sourceButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog opn = new OpenFileDialog())  //Select excel file
            {
                opn.Title = "Select your excel";
                opn.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm;*.xlsb;*.xltx;*.xltm|" +
                            "Excel 97-2003 (*.xls)|*.xls|" +
                            "Excel Workbook (*.xlsx)|*.xlsx|" +
                            "Excel Macro-Enabled Workbook (*.xlsm)|*.xlsm|" +
                            "Excel Binary Workbook (*.xlsb)|*.xlsb";
                opn.FilterIndex = 1;
                opn.RestoreDirectory = true;
                if (opn.ShowDialog() == DialogResult.OK)
                {
                    sourcePath = opn.FileName;
                    Control[] findResult = this.Controls.Find("source", true);
                    if (findResult != null)
                    {
                        TextBox sbox = findResult[0] as TextBox;
                        sbox.Text = sourcePath;
                        dest.Enabled = true;
                        destButton.Enabled = true;
                    }
                }
            }
        }

        private void source_TextChanged(object sender, EventArgs e)
        {
            sourcePath = source.Text;
            dest.Enabled = true;
            destButton.Enabled = true;
        }

        string destPath="";
        private void destButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dbFile = new SaveFileDialog())
            {
                dbFile.Filter = "Database Files (*.db)|*.db";
                dbFile.DefaultExt = ".db";  //automatically adds .db if user doesnt type it
                dbFile.AddExtension = true; //forces the extension
                dbFile.Title = "Create New Database File";
                dbFile.OverwritePrompt = true; //asks confirmation if file already exists
                dbFile.CheckPathExists = true;

                if (dbFile.ShowDialog() == DialogResult.OK)
                {
                    destPath = dbFile.FileName;

                    Control[] findResult = this.Controls.Find("dest", true);
                    if (findResult != null)
                    {
                        TextBox destBox = findResult[0] as TextBox;
                        destBox.Text = destPath;
                        doButton.Enabled = true;
                    }
                }
            }
        }

        private async void doButton_Click(object sender, EventArgs e)
        {
            using (Py.GIL())
            {
                doButton.Enabled = false;
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;

                BackgroundWorker worker = new BackgroundWorker();

                worker.DoWork += (s, args) =>
                {
                    try
                    {
                        // Python code runs on background thread
                        using (Py.GIL())
                        {
                            dynamic sys = Py.Import("sys");
                            sys.path.append(Application.StartupPath);

                            dynamic excelToDb = Py.Import("excelToDbModule");
                            args.Result = excelToDb.excelToDB(sourcePath, destPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        args.Result = "Error: " + ex.Message;
                    }
                };

                worker.RunWorkerCompleted += (s, args) =>
                {
                    progressBar.Visible = false;
                    doButton.Enabled = true;

                    if (args.Error != null)
                        MessageBox.Show("Error: " + args.Error.Message);
                    else
                        MessageBox.Show(args.Result?.ToString() ?? "Unknown error");
                };

                worker.RunWorkerAsync();
            }
        }

        private void dest_TextChanged(object sender, EventArgs e)
        {
            destPath = dest.Text;
            doButton.Enabled = true;
        }
    }
}
