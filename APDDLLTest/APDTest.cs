using APDPCCommsDLL;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class APDTest : Form
    {
        private readonly ILoggerFactory _loggerFactory;
        private APDPCCommsConnectDLL _apddll;

        /// <summary>
        /// Initializes a new instance of the <see cref="APDTest"/> class.
        /// </summary>
        /// <remarks>This constructor sets up the necessary components for the <see cref="APDTest"/>
        /// instance by calling the <see cref="InitializeComponent"/> method. Ensure that the required initialization
        /// logic is implemented in <see cref="InitializeComponent"/>.</remarks>
        public APDTest(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event for the APDTest form, initializing logging and setting up the APD communications DLL.
        /// </summary>
        /// <remarks>This method initializes a file-based logger with a timestamped log file name and
        /// configures the  APD communications DLL with logging enabled. It also logs the version of the APD
        /// communications DLL  and clears the text of the <see cref="APDTestLabel"/>.</remarks>
        /// <param name="sender">The source of the event. Typically, this is the form being loaded.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void APDTest_Load(object sender, EventArgs e)
        {
            _apddll = new APDPCCommsConnectDLL(_loggerFactory);
            _apddll.LogVersionAPDCommsDLL();
            APDTestLabel.Text = string.Empty;
        }

        /// <summary>
        /// Handles the click event for the APD Test button.
        /// </summary>
        /// <param name="sender">The source of the event, typically the button being clicked.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void APDTestButton_Click(object sender, EventArgs e)
        {
            DetectionTest();
            APDTestButton.Enabled = true;
        }

        /// <summary>
        /// Tests the connection to an AP device and retrieves its version information if connected.
        /// </summary>
        /// <remarks>This method attempts to establish a connection to an AP device using the <see
        /// cref="_apddll"/> object. If the connection is successful, it displays the device's description, serial
        /// number, COM port, and version information (TM, HMI, and KB versions) in the <see cref="APDTestLabel"/>
        /// control. If no device is detected, it updates the label to indicate that no device was found.</remarks>
        private void DetectionTest()
        {
            APDPCCommsConnectDLL.TASK_STATUS M_udtTaskStatus = _apddll.TaskStatus;
            if (_apddll.ConnectToAPD())
            {
                APDTestLabel.Text = "###############################################" + Environment.NewLine;
                APDTestLabel.Text += String.Format("{0} ({1}) connected on {2}", _apddll.ConnectedAPD.Description,
                    _apddll.ConnectedAPD.SerialNumber, _apddll.ConnectedAPD.COMPort);
                APDVersions apdVersions = new APDVersions();
                if (_apddll.Command_Request_Versions(ref apdVersions))
                {
                    APDTestLabel.Text += Environment.NewLine + "Request Versions PASSED:";
                    APDTestLabel.Text += Environment.NewLine + "TM Version = " + apdVersions.TMVersion;
                    APDTestLabel.Text += Environment.NewLine + "HMI Version = " + apdVersions.HMIVersion;
                    APDTestLabel.Text += Environment.NewLine + "KB Version = " + apdVersions.KBVersion;
                    APDTestLabel.Refresh();
                }
                APDTestLabel.Text += Environment.NewLine + "###############################################";
            }
            else
            {
                APDTestLabel.Text = "###############################################" + Environment.NewLine;
                APDTestLabel.Text += "             No AP device detected             " + Environment.NewLine;
                APDTestLabel.Text += "###############################################";
            }
        }

        /// <summary>
        /// Form Closing event handler.
        /// </summary>
        /// <param name="sender">The source of the event, typically the form being closed.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        private void APDTest_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }

}
