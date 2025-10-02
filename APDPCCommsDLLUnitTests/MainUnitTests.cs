using NUnit.Framework;
using APDPCCommsDLL;
using System.Collections.Generic;
using System.Text;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;

namespace APDPCCommsDLL_Unit_Tests
{
    /// <summary>
    /// Mack Version of Serial Comms
    /// </summary>
    public class MockComms : ISerialComms
    {
        #region Variables
        private readonly byte[] _buffer = new byte[1000];
        private int _buffercounter;
        public static byte[] byteArray = new byte[500];
        #endregion

        #region Constants
        private readonly Dictionary<string, bool> _presentApds = new Dictionary<string, bool>()
        {
            {"COM1", false},
            {"COM2", true}
        };

        private readonly Dictionary<string, string> _supportedMessages = new Dictionary<string, string>()
        {
            {"$7100*08", "$7505,100*14\r"},
            {"$7101*09", "$7505,102*16\r"},
            {"$7102*0A", "$ABCDEFGHIJ*\005"},
            {"$7103*0B", "$ABCDEFGHIJ*"},
            {"$7104*0C", "7505,104\r"},
            {"$7105*0D", "$7505,105*25\r"},
            {"$7106*0E", "$7504,60*22\r"},
            {"$7107*0F", "$7504,5G*56\r"},
            {"$7108*00", "$7506*0A\r"},
            {"$7109*01", "$7504,60*22\r"},
            {"$7110*09", "$7504,6N*22\r"},
            {"$7111*08", "$ABCDEFGHIJ*\007"},
            {"$7630,1,2.00*21", "$7505,630,60569,10.00,2005-02-19,0,0*22\r"},
            {"$7653*09", "$7505,653,201-8.03,202-13.1202,203-2.0,123456*19\r"},

            {"$7650*0A", "$7505,650,500000*3F\r"},
            {"$7651,0,250*0C", "$7505,651,4,5400650073007400*26\r"},
            {"$7652*08", "$7505,652*14\r"},

            {"$7630,1*11", "$7505,630,60569,10.00,2005-02-19,0,0*22\r"},

            {"$7925,0123,4567,89AB,CDEF*01", "$7505,925*1B\r"},
            {"$7926*04", "$7505,926*18\r"},
            {"$7660,00000000-0000-0000-0000-000000000000*25", "$7505,660,1*08\r"},
            {"$7661,00000000-0000-0000-0000-000000000000,1,20*17", "$7505,661,1,1,1*09\r"},
            {"$7662,00000000-0000-0000-0000-000000000000,1,1*27", "$7505,662,5,12,12,75.0,0,180*37\r"},
            {"$7663,00000000-0000-0000-0000-000000000000,1,1,0,12*15", byteArray.ToString()},

            {"$7600,1,*3E", "$7505,600*13\r"},
            {"$7600,0,00000000-0000-0000-0000-000000000000*3F", "$7505,600*13\r"},
            {"$7601,00000000-0000-0000-0000-000000000000,4600720065006400,53006D00690074006800,0,4600720065006400200053006D00690074006800,6100*3B", "$7505,601*12\r"},
            {"$7602*0D", "$7505,602,1,3221b21f-ba2b-4447-88a2-2c762c444fa1*25\r"},
            {"$7603,3221b21f-ba2b-4447-88a2-2c762c444fa1*25", "$7505,603,4600720065006400,53006D00690074006800,1,,600*4B\r"},

            {"$7610,0*12", "$7505,610*12\r"},
            {"$7610,1,3221b21f-ba2b-4447-88a2-2c762c444fa1*3A", "$7505,610*12\r"},
            {"$7610,20,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1*20","$7505,610*12\r"},
            {"$7610,15,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1,3221b21f-ba2b-4447-88a2-2c762c444fa1*0F","$7505,610*12\r"},
            {"$7611,150*17", "$7505,611*11\r"},
            {"$7612*0C", "$7505,612,200,150,10000,150,15000*0B\r"},
            {"$7613,00000000-0000-0000-0000-000000000000,4A006F0069006E00740020003100,,,,5,3,0,0,0,0,4,0,0*45", "$7505,613*11\r"},
            {"$7613,00000000-0000-0000-0000-000000000000,4A006F0069006E00740020003100,,,,5,3,0,0,0,0,4,0*59", "$7505,613*11\r"},
            {"$7613,00000000-0000-0000-0000-000000000000,5400650073007400,,,,5,3,0,0,0,0,4,0,0*3A", "$7505,613*11\r"},
            {"$7613,00000000-0000-0000-0000-000000000000,5400650073007400,,,,5,3,0,0,0,0,4,0*26", "$7505,613*11\r"},
            {"$7614,00000000-0000-0000-0000-000000000000,1,00,1000,0,0527,0,0,0,4,0,0,3,6,6,7.5,9,9,0,0,0,0,0,0,0*0D", "$7505,614*16\r"},
            {"$7614,00000000-0000-0000-0000-000000000000,1,00,1000,0,0527,0,0,0,4,0,0,3,6,6,7.5,9,9,0,0,0,0,0,0,1*0C", "$7505,614*16\r"},
            {"$7615,00000000-0000-0000-0000-000000000000,0,0,0,0,0,0,0,0,0,0,0,0*27", "$7505,615*17\r"},
            {"$7615,00000000-0000-0000-0000-000000000000,1,75,0,180,300,2,0,0,0,0,0,0*1C", "$7505,615*17\r"},
            {"$7616*08", "$7505,616,1*09\r"},
            {"$7617,1,20*3A", "$7505,617,1,3221b21f-ba2b-4447-88a2-2c762c444fa1*21\r"},
            {"$7618,3221b21f-ba2b-4447-88a2-2c762c444fa1*2F", "$7505,618,5400650073007400,,,,5,3,0,0,0,0,4,0*1D\r"},
            {"$7618,3221b21f-ba2b-4447-88a2-2c762c444fa2*2C", "$7505,618,4A006F0069006E00740020003100,5400650073007400,,,5,3,0,0,0,0,4,0*67\r"},
            {"$7619,3221b21f-ba2b-4447-88a2-2c762c444fa1*2E", "$7505,619,1,00,1000,0,0527,0,0,0,4,0,0,3,6,6,7.5,9,9,0,0,0,0,0,0,1*31\r"},
            {"$7619,3221b21f-ba2b-4447-88a2-2c762c444fa2*2D", "$7505,619,1,00,1000,0,0527,0,0,0,4,0,0,3,6,6,7.5,9,9,0,0,0,0,0,0,0*30\r"},
            {"$7619,00000000-0000-0000-0000-000000000000*2B", "$7505,619,1,00,1000,0,0527,0,0,0,4,0,0,3,6,6,7.5,9,9,0,0,0,0,0,0,0*30\r"},
            {"$7620,3221b21f-ba2b-4447-88a2-2c762c444fa1*24", "$7505,620,1,75,0,180,300,2,0,0,0,0,0,0*2A\r"},
            {"$7621,3221b21f-ba2b-4447-88a2-2c762c444fa1*25", "$7505,621,5;0,5;0,5;0*02\r"},
            {"$7622,91bd662e-b993-44fe-9177-91e96dea1a8f,1,1*2C", "$7505,622,91bd662e-b993-44fe-9177-91e96dea1a8f,00000000-0000-0000-0000-000000000000,1,1,536,0,00:53:03,2018-01-01,1,60569,10.00,0,0,7.4976,2,0.0,0,0,0,,26,0,0*21\r"},
            {"$7622,91bd662e-b993-44fe-9177-91e96dea1a82,1,1*78", "$7505,622,91bd662e-b993-44fe-9177-91e96dea1a8f,00000000-0000-0000-0000-000000000000,1,2,536,0,00:53:03,2018-01-01,1,60569,10.00,0,0,7.4976,2,0.0,0,0,0,,26,0,0*22\r"},
            {"$7622,91bd662e-b993-44fe-9177-91e96dea1a8a,1,1*2B", "$7505,622,91bd662e-b993-44fe-9177-91e96dea1a8f,00000000-0000-0000-0000-000000000000,1,1,536,0,00:53:03,2018-01-01,1,60569,10.00,0,0,7.4976,2,0.0,0,0,0,,26,0,0*21\r"},
            {"$7622,91bd662e-b993-44fe-9177-91e96dea1a84,1,1*7E", "$7505,622,91bd662e-b993-44fe-9177-91e96dea1a8f,00000000-0000-0000-0000-000000000000,1,1,536,0,00:53:03,2018-01-01,1,60569,10.00,0,0,7.4976,2,0.0,0,0,0,,26,0,0*3B\r"},
            {"$7623,3221b21f-ba2b-4447-88a2-2c762c444fa1*27", "$7505,623*12\r"},
            {"$7624,3221b21f-ba2b-4447-88a2-2c762c444fa1,0*3C", "$7505,624,3221b21f-ba2b-4447-88a2-2c762c444fa1,0,5400650073007400,*25\r"},
            {"$7624,3221b21f-ba2b-4447-88a2-2c762c444fa1,1*3D", "$7505,624,3221b21f-ba2b-4447-88a2-2c762c444fa1,1,,5400650073007400*24\r"},

            {"$7640*0B", "$7505,640*17\r"},
            {"$7641,3221b21f-ba2b-4447-88a2-2c762c444fa1*23", "$7505,641*16\r"},
            {"$7642,00000000-0000-0000-0000-000000000000,5400650073007400,5400650073007400,,,1,0,0,0*24", "$7505,642*15\r"},
            {"$7642,00000000-0000-0000-0000-000000000000,5400650073007400,5400650073007400,,,1,0*24", "$7505,642*15\r"},
            {"$7643,00000000-0000-0000-0000-000000000000,0,00000000-0000-0000-0000-000000000000*14", "$7505,643*14\r"},
            {"$7644,3221b21f-ba2b-4447-88a2-2c762c444fa1*26", "$7505,644,5400650073007400,5400650073007400,,,1,0*12\r"},
            {"$7645,3221b21f-ba2b-4447-88a2-2c762c444fa1,1,20*14", "$7505,645,1,3221b21f-ba2b-4447-88a2-2c762c444fa1*26\r"},
            {"$7646,1,20*3E", "$7505,646,1,3221b21f-ba2b-4447-88a2-2c762c444fa1*25\r"},
            {"$7647,3221b21f-ba2b-4447-88a2-2c762c444fa1*25", "$7505,647*10\r"},
            {"$7648*03", "$7505,648,1*02\r"},

            {"$7670,1*15", "$7505,670*14\r"},
            {"$7671,3221b21f-ba2b-4447-88a2-2c762c444fa1*20", "$7505,671*15\r"},
            {"$7672,3221b21f-ba2b-4447-88a2-2c762c444fa1*23", "$7505,672*16\r"},
            {"$7673*0B", "$7505,673*17\r"},
            {"$7675,01*20", "$7505,675*11\r"}
        };
        #endregion
        
        #region Properties
        public string PortName { get; set; } = string.Empty;
        public int BaudRate { get; set; }
        public int BytesToRead { get; private set; }
        public bool IsOpen { get; private set; }
        #endregion

        #region Constructor
        public MockComms()
        {
            for (int i = 0; i < 500; i++)
            {
                byteArray[i] = 25;
            }
        }
        #endregion

        #region Public Methods
        public void Open()
        {
            IsOpen = true;
        }

        public void Close()
        {
            IsOpen = false;
        }

        public void Dispose()
        {
            Close();
        }

        public void Write(byte[] byteArray, int offset, int length)
        {
            // Check if APD is present
            if (_presentApds[PortName])
            {
                // Check if message supported
                string toBeSent = Encoding.Default.GetString(byteArray);
                if (toBeSent == "\r") return;
                if (_supportedMessages.ContainsKey(toBeSent))
                {
                    Encoding.Default.GetBytes(_supportedMessages[toBeSent]).CopyTo(_buffer, 0);
                    BytesToRead = _supportedMessages[toBeSent].Length;
                }
                else
                {
                    BytesToRead = 0;
                }
                _buffercounter = 0;
            }
        }

        public int ReadByte()
        {
            if (BytesToRead == 0) return 0;
            BytesToRead--;
            return _buffer[_buffercounter++]; 
        }

        public void DiscardInBuffer()
        {
        }

        public void DiscardOutBuffer()
        {
            BytesToRead = 0;
        }
        #endregion
    }

    /// <summary>
    /// Mock Version of Windows Management
    /// </summary>
    public class MockWindowsMgmt : IWindows32Device
    {
        #region Properties
        public bool NoDevices { get; set; }
        #endregion

        #region Public Methods
        /// <summary>
        /// Get all the COM Ports
        /// </summary>
        /// <returns>List of Device Info</returns>
        public List<Win32DeviceMgmt.DeviceInfo> GetAllCOMPorts()
        {
            List<Win32DeviceMgmt.DeviceInfo> listComPorts = new List<Win32DeviceMgmt.DeviceInfo>();
            if (!NoDevices)
            {
                Win32DeviceMgmt.DeviceInfo comPort1 = new Win32DeviceMgmt.DeviceInfo
                {
                    Bus_Description = "Virtual COM Port", Description = "Virtual COM Port", COMPort = "COM1", Dongle_ID = "1"
                };
                listComPorts.Add(comPort1);
                Win32DeviceMgmt.DeviceInfo comPort2 = new Win32DeviceMgmt.DeviceInfo
                {
                    Bus_Description = "Torquestar Pro-654321", Description = "Torquestar Pro", COMPort = "COM2", Dongle_ID = "87654321"
                };
                listComPorts.Add(comPort2);
            }
            return listComPorts;
        }

        public List<string> GetPortNames()
        {
            return new List<string>();
        }

        #endregion
    }

    public partial class Tests
    {
        #region Variables
        private static readonly IFileSystem MockFileSystem = new MockFileSystem();
        private static readonly MockWindowsMgmt MockWindowsManagement = new MockWindowsMgmt();
        private static APDPCCommsConnectDLL ApdComms = new APDPCCommsConnectDLL(MockFileSystem, MockWindowsManagement, new MockComms());
        private bool _boolResult;
        #endregion

        #region Constants
        private const string NoApd = "NoAPD.txt";
        private const string ComPortsList = "COMPorts.lst";
        private const string ZeroUuid = "00000000-0000-0000-0000-000000000000";
        #endregion

        [SetUp]
        public void SetupUnitTests()
        {
            // Create new instance of APD Comms
            ApdComms = new APDPCCommsConnectDLL(MockFileSystem, MockWindowsManagement, new MockComms());

            // Make sure Windows Management finds the devices
            MockWindowsManagement.NoDevices = false;

            // Make sure mock files are deleted
            if (MockFileSystem.File.Exists(NoApd)) MockFileSystem.File.Delete(NoApd);
            if (MockFileSystem.File.Exists(ComPortsList)) MockFileSystem.File.Delete(ComPortsList);
        }

        [TearDown]
        public void TearDownUnitTests()
        {
            // Close down comms if still open and dispose of object
            ApdComms.CloseCommsWithAPD();
            ApdComms = null;
        }

        #region Main Tests
        [Test]
        public void TestConnect()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));
            _boolResult = ApdComms.TestCommsWithAPD();
            Assert.That(_boolResult, Is.EqualTo(true));
            _boolResult = ApdComms.CloseCommsWithAPD();
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestConnectDetectedComPorts()
        {
            List<string> detectedComPorts = ApdComms.ListDetectedCOMPorts();
            Assert.That(detectedComPorts.Count, Is.EqualTo(3));
        }

        [Test]
        public void TestConnectNoWindowsManagement()
        {
            MockWindowsManagement.NoDevices = true;
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(false));
        }

        [Test]
        public void TestRealConstructorForCoverage()
        {
            APDPCCommsConnectDLL apdRealComms = new APDPCCommsConnectDLL {TaskPercentageComplete = 100};
            apdRealComms.ResetAPDComms();
            long logLength = 0;
            _boolResult = apdRealComms.Command_Request_Log_Length(ref logLength);
            Assert.That(logLength, Is.EqualTo(0));
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdRealComms.TaskPercentageComplete, Is.EqualTo(100));
            Assert.That(apdRealComms.NACKCode, Is.EqualTo(APDCommsProtocol.NACK_CODES.NONE));
            Assert.That(apdRealComms.LogFilename, Is.EqualTo(null));
            Assert.That(apdRealComms.LogLength, Is.EqualTo(0));
        }

        [Test]
        public void TestMockCommsCoverage()
        {
            MockComms mockComms = new MockComms();
            mockComms.Dispose();
            mockComms.PortName = "COM2";
            string test = "HELLO";
            mockComms.Write(Encoding.ASCII.GetBytes(test), 0, test.Length);
            Assert.That(mockComms.ReadByte(), Is.EqualTo(0));
        }

        [Test]
        public void BadResultCoverage()
        {
            BadResult badResult = new BadResult
            {
                JobUUID = ZeroUuid,
                ExpectedSubgroup = 1,
                ExpectedReading = 1,
                ActualSubgroup = 2,
                ActualReading = 2
            };
            Assert.That(badResult.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(badResult.ExpectedSubgroup, Is.EqualTo(1));
            Assert.That(badResult.ExpectedReading, Is.EqualTo(1));
            Assert.That(badResult.ActualSubgroup, Is.EqualTo(2));
            Assert.That(badResult.ActualReading, Is.EqualTo(2));
        }

        [Test]
        public void TestAdvanceProtocolCommunicateWithApd()
        {
            APDCommsProtocol apdCommsProtocol = new APDCommsProtocol {IsOpenExceptionReturn = false};
            _boolResult = apdCommsProtocol.CommunicateWithAPD("100");
            apdCommsProtocol.IsOpenExceptionReturn = true;
            apdCommsProtocol.CloseComms();

            apdCommsProtocol.ComPort = new MockComms();
            _boolResult = apdCommsProtocol.CommunicateWithAPD("100");
            Assert.That(_boolResult, Is.EqualTo(false));
            apdCommsProtocol.CloseComms();

            apdCommsProtocol.ComPortName = "COM2";
            apdCommsProtocol.ComPort.PortName = apdCommsProtocol.ComPortName;
            _boolResult = apdCommsProtocol.CommunicateWithAPD("100");
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.SUCCESS));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("653");
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.SUCCESS));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("101");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.COMMAND_ID_ERROR));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("103", null,
                1000, 7, true, 20);
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.REPLY_TIMEOUT));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("104");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.BAD_STRING));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("105");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.BAD_CHECKSUM));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("106");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.NACK_RESPONSE));
            Assert.That(apdCommsProtocol.NACKCode, Is.EqualTo(APDCommsProtocol.NACK_CODES.INVALID_NUMBER_OF_SUBGROUPS));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("107");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.UNKNOWN_ERROR));

            _boolResult = apdCommsProtocol.CommunicateWithAPD("108");
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.UNKNOWN_ERROR));
        }

        [Test]
        public void TestAdvanceProtocolBinaryMessages()
        {
            APDCommsProtocol apdCommsProtocol = new APDCommsProtocol {ComPort = new MockComms(), ComPortName = "COM2"};
            apdCommsProtocol.ComPort.PortName = apdCommsProtocol.ComPortName;

            _boolResult = apdCommsProtocol.CommunicateWithAPD("102", null,
                1000, 7, true, 14);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.SUCCESS));
            _boolResult = apdCommsProtocol.CommunicateWithAPD("109", null,
                1000, 7, true, 11);
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.NACK_RESPONSE));
            _boolResult = apdCommsProtocol.CommunicateWithAPD("110", null,
                1000, 7, true, 11);
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.UNKNOWN_ERROR));
            _boolResult = apdCommsProtocol.CommunicateWithAPD("111", null,
                1000, 7, true, 14);
            Assert.That(_boolResult, Is.EqualTo(false));
            Assert.That(apdCommsProtocol.CommsResult, Is.EqualTo(APDCommsProtocol.COMMS_RESULT.BAD_CHECKSUM));
        }

        [Test]
        public void TestAdvanceProtocolBuildMessage()
        {
            APDCommsProtocol apdCommsProtocol = new APDCommsProtocol {ComPort = new MockComms(), ComPortName = "COM2"};
            apdCommsProtocol.ComPort.PortName = apdCommsProtocol.ComPortName;

            List<string> lLstRequestConnectedTransducerParameterList = new List<string> { "1", "2,00" };
            _boolResult = apdCommsProtocol.CommunicateWithAPD("630", lLstRequestConnectedTransducerParameterList);
            Assert.That(_boolResult, Is.EqualTo(true));
        }
        #endregion
    }
}