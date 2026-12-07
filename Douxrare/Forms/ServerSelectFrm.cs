using Guna.UI2.WinForms;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Douxrare.Forms
{
    public partial class ServerSelectFrm : Form
    {
        public ServerSelectFrm()
        {
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
            serverTxt.SelectedIndex = 0;
        }

        private void EndProcess()
            => Process.GetCurrentProcess().Kill();

        private async void btnSel_Click(object sender, EventArgs e)
            => await Task.Run(async () =>
            {
                if(btnSel.Text == "Submit")
                {
                    if(serverTxt.SelectedIndex == 0)
                    {
                        new Guna2MessageDialog() { Style = MessageDialogStyle.Dark, Icon = MessageDialogIcon.Error, Parent = this }.Show("Please select a valid server!", "Uh Oh!");
                        return;
                    }

                    btnSel.Text = "Awaiting Endpoints ...";
                    serverTxt.Enabled = false;
                    await MSP2.Server.InitEndpoints(serverTxt.Text);

                    if(!MSP2.Server.EndpointsAvailable())
                    {
                        btnSel.Text = "Submit";
                        serverTxt.Enabled = true;
                        new Guna2MessageDialog() { Style = MessageDialogStyle.Dark, Icon = MessageDialogIcon.Error, Parent = this }.Show("Unable to grab endpoint data.", "Uh Oh!");
                        return;
                    }

                    Hide();
                    new MainFrm().ShowDialog();
                }
            });

        private void ServerSelectFrm_Load(object sender, EventArgs e)
        {
            var fingerPrintUUID = UUID.GenerateKey(Environment.OSVersion.ToString() + Environment.UserName + Environment.MachineName + "douxrares");

            if(fingerPrintUUID is null)
                EndProcess();

            if(!File.Exists($"{fingerPrintUUID}.zen"))
            {
                Clipboard.SetText(fingerPrintUUID);
                MessageBox.Show($"Please paste keyCode to the developer for a keyFile in return to gain access (copied to clipboard):\n{fingerPrintUUID}", "Access Required!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                EndProcess();
            }
            else
            {
                var keyAuth = File.ReadAllText($"{fingerPrintUUID}.zen");

                if(keyAuth.Length < fingerPrintUUID.Length)
                    EndProcess();

                for(int i = 0; i < keyAuth.Length; i++)
                {
                    var isHex = (keyAuth[i] >= '0' && keyAuth[i] <= '9') ||
                     (keyAuth[i] >= 'a' && keyAuth[i] <= 'f') ||
                     (keyAuth[i] >= 'A' && keyAuth[i] <= 'F');

                    if (!isHex)
                        EndProcess();
                }
            }
        }
    }
}
