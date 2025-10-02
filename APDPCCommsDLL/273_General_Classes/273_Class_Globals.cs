#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>Global objects for APDPCCommsConnectDLL Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_Globals.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Abstractions;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Logging;

namespace APDPCCommsDLL
{
    public partial class APDPCCommsConnectDLL
    {
        #region Properties
        /// <summary>
        /// Current Task Status
        /// </summary>
        public TASK_STATUS TaskStatus { get; set; }

        /// <summary>
        /// Current Task Percentage Complete
        /// </summary>
        public double TaskPercentageComplete { get; set; }

        /// <summary>
        /// Latest NACK Code received
        /// </summary>
        public APDCommsProtocol.NACK_CODES NACKCode { get; private set; }

        /// <summary>
        /// List of All Detected COM Ports
        /// </summary>
        public List<Win32DeviceMgmt.DeviceInfo> DetectedCOMPorts { get; private set; }

        /// <summary>
        /// List of Detected APD Devices
        /// </summary>
        public List<APDevice> DetectedAPDevices { get; private set; }

        /// <summary>
        /// Details about current APD Device
        /// </summary>
        public APDevice ConnectedAPD { get; set; }

        /// <summary>
        /// Length of connected APD's Log
        /// </summary>
        public long LogLength { get; private set; }

        /// <summary>
        /// Filename to be used saving the connected APD's Log to
        /// </summary>
        public string LogFilename { get; set; }
        #endregion

        #region Global Variables
        private readonly ILoggerFactory _loggingFactory;
        public readonly ILogger<APDPCCommsConnectDLL> Logging;

        // Comms
        private APDCommsProtocol _apdComms;
        private readonly IFileSystem _fileSystem;
        private readonly IWindows32Device _win32devicemgmt;
        #endregion

        #region Global Constants
        // APD Baud Rate
        public const int APD_BAUD_RATE = 460800;

        // Task Result 
        public enum TASK_STATUS
        {
            STARTING_TASK = 0,
            EXECUTING_TASK,
            SUCCESS,
            FAILURE_NO_AP_DEVICE_CONNECTED,
            FAILURE_MULTIPLE_AP_DEVICES_CONNECTED,
            FAILURE_TIMEOUT,
            FAILURE_COMMS_ERROR,
            FAILURE_UNEXPECTED_RESPONSE,
            FAILURE_COMMAND_UNSUPPORTED,
            FAILURE_APD_NACK_RESPONSE,
            FAILURE_ACCESS_DENIED_BT_ANOTHER_PROCESS,
            FAILURE_APD_INCOMPLETE_TRACE
        }

        // Torque Unit Conversion Factors
        public const double OZIN_TO_NM = 0.0070621;
        public const double LBIN_TO_NM = 0.112985;
        public const double LBFT_TO_NM = 1.35582;
        public const double NCM_TO_NM = 0.01;
        public const double NM_TO_NM = 1;
        public const double KGCM_TO_NM = 0.0980665;
        public const double KGM_TO_NM = 9.8066504;
        public const double KLBFT_TO_NM = 1355.82;
        public const double KNM_TO_NM = 1000;
        public static List<double> TORQUE_CONVERSION_FACTORS = new List<double>()
        {OZIN_TO_NM, LBIN_TO_NM, LBFT_TO_NM, NCM_TO_NM, NM_TO_NM,
            KGCM_TO_NM, KGM_TO_NM, KLBFT_TO_NM, KNM_TO_NM};

        // Torque Only Units 
        public enum TORQUE_UNITS
        {
            OZIN = 0,
            LBIN,
            LBFT,
            NCM,
            NM,
            KGCM,
            KGM,
            KLBFT,
            KNM
        }

        private const int PROGRAM_NUMBER = 273;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor for DLL
        /// </summary>
        public APDPCCommsConnectDLL(ILoggerFactory logging = null)
        {
            // Initialise Properties
            _loggingFactory = logging;
            if (logging != null)
            {
                Logging = _loggingFactory?.CreateLogger<APDPCCommsConnectDLL>();
                _apdComms = new APDCommsProtocol(_loggingFactory?.CreateLogger<APDCommsProtocol>())
                {
                    ComPort = new RealComms()
                };
            }
            else
            {
                _apdComms = new APDCommsProtocol
                {
                    ComPort = new RealComms()
                };
            }
            DetectedAPDevices = new List<APDevice>();
            ConnectedAPD = new APDevice();
            _fileSystem = new FileSystem();
            _win32devicemgmt = new Win32DeviceMgmt();
        }

        /// <summary>
        /// Alternate Constructor for DLL
        /// </summary>
        public APDPCCommsConnectDLL(IFileSystem file_system, IWindows32Device windows_device_management = null, ISerialComms serial_comms = null, ILoggerFactory logging = null)
        {
            // Initialise Properties
            _loggingFactory = logging;
            if (logging != null)
            {
                Logging = _loggingFactory?.CreateLogger<APDPCCommsConnectDLL>();
                _apdComms = new APDCommsProtocol(_loggingFactory?.CreateLogger<APDCommsProtocol>())
                {
                    ComPort = serial_comms,
                };
            }
            else
            {
                _apdComms = new APDCommsProtocol()
                {
                    ComPort = serial_comms,
                };
            }
            DetectedAPDevices = new List<APDevice>();
            ConnectedAPD = new APDevice();
            BadResults = new List<BadResult>();
            _fileSystem = file_system;
            _win32devicemgmt = windows_device_management;
        }
        #endregion

        #region Public Global Routines
        /// <summary>
        /// Log Version
        /// </summary>
        public void LogVersionAPDCommsDLL()
        {
            // Get Version
            Assembly L_objAssembly = Assembly.GetExecutingAssembly();
            AssemblyName L_StrAssemblyName = L_objAssembly.GetName();
            Version L_objVersion = L_StrAssemblyName.Version;
            string strVersion = L_objVersion.Major.ToString("0") + "." + L_objVersion.Minor.ToString("00");
            if (L_objVersion.Build != 0)
            {
                strVersion += "." + L_objVersion.Build.ToString("0") + "." + L_objVersion.Revision.ToString("00");
            }
            Logging?.LogInformation($"APD PC Comms DLL Version {PROGRAM_NUMBER}-{strVersion}");
        }

        /// <summary>
        /// Reset APD Comms
        /// </summary>
        public void ResetAPDComms()
        {
            _apdComms = null;
            _apdComms = _loggingFactory != null ? new APDCommsProtocol(_loggingFactory?.CreateLogger<APDCommsProtocol>()) : new APDCommsProtocol();
        }

        /// <summary>
        /// Convert Unicode string of characters into a string of ASCII Hex Values
        /// </summary>
        /// <param name="P_strUnicode">Unicode String</param>
        /// <returns>ASCII Hex String</returns>
        public static string ConvertUnicodeToASCIIHex(string P_strUnicode)
        {
            byte[] L_bytUnicodeCharacters = Encoding.Unicode.GetBytes(P_strUnicode);
            string L_strASCIIHex = string.Empty;
            foreach (byte L_bytByte in L_bytUnicodeCharacters)
            {
                L_strASCIIHex += L_bytByte.ToString("X2");
            }
            return L_strASCIIHex;
        }

        /// <summary>
        /// Convert a string of ASCII Hex Values into a Unicode string of characters
        /// </summary>
        /// <param name="P_strASCIIHex">ASCII Hex String</param>
        /// <returns>Unicode String</returns>
        public static string ConvertASCIIHexToUnicode(string P_strASCIIHex)
        {
            // Convert ASCII Hex into list of Bytes
            List<string> L_lstASCIICharacters = Enumerable.Range(0, P_strASCIIHex.Length / 2)
                                                .Select(i => P_strASCIIHex.Substring(i * 2, 2)).ToList();
            List<byte> L_lstUnicodeBytes = new List<byte>();
            foreach (string L_strCharacter in L_lstASCIICharacters)
            {
                L_lstUnicodeBytes.Add(Convert.ToByte(L_strCharacter, 16));
            }

            // Convert bytes into Unicode String
            string L_strUnicode = Encoding.Unicode.GetString(L_lstUnicodeBytes.ToArray());
            return L_strUnicode;
        }

        /// <summary>
        /// Convert a string of reversed ASCII Hex Values into a Unicode string of characters
        /// </summary>
        /// <param name="P_strASCIIHex">Reversed ASCII Hex String</param>
        /// <returns>Unicode String</returns>
        public static string ConvertReversedASCIIHexToUnicode(string P_strASCIIHex)
        {
            // Convert Reversed ASCII Hex into list of Bytes
            List<string> L_lstASCIICharacters = Enumerable.Range(0, P_strASCIIHex.Length / 2)
                .Select(i => P_strASCIIHex.Substring(i * 2, 2)).ToList();
            List<byte> L_lstUnicodeBytes = new List<byte>();
            for (int counter = 0; counter < L_lstASCIICharacters.Count; counter += 2)
            {
                L_lstUnicodeBytes.Add(Convert.ToByte(L_lstASCIICharacters[counter + 1], 16));
                L_lstUnicodeBytes.Add(Convert.ToByte(L_lstASCIICharacters[counter], 16));
            }

            // Convert bytes into Unicode String
            string L_strUnicode = Encoding.Unicode.GetString(L_lstUnicodeBytes.ToArray());
            return L_strUnicode;
        }
        #endregion

        #region Private Routines
        /// <summary>
        /// Indicate that the Task has started to execute
        /// </summary>
        private bool BeginTask()
        {
            // Task can begin
            if (ConnectedAPD.COMPort != String.Empty)
            {
                // There is a APD Connected
                TaskStatus = TASK_STATUS.EXECUTING_TASK;
                return true;
            }

            // No APD Connected
            TaskStatus = TASK_STATUS.FAILURE_NO_AP_DEVICE_CONNECTED;
            return false;
        }

        /// <summary>
        /// Converts Torque Values from old Units to new Units
        /// </summary>
        /// <param name="Torque_Value">Torque Value in Nm</param>
        /// <param name="Old_Torque_Units">Old Torque Units</param>
        /// <param name="New_Torque_Units">New Torque Units</param>
        /// <returns></returns>
        private static double ConvertTorque(double Torque_Value, byte Old_Torque_Units, byte New_Torque_Units)
        {
            double lDblTorque = ConvertTorqueToNm(Torque_Value, Old_Torque_Units);
            lDblTorque = ConvertTorqueFromNm(lDblTorque, New_Torque_Units);
            return lDblTorque;
        }

        /// <summary>
        /// Converts Torque Values into their Nm equivalents
        /// </summary>
        /// <param name="P_dblOriginalTorqueValue">Original Torque Value</param>
        /// <param name="P_bytTorqueUnits">Original Torque Units</param>
        /// <returns>Torque Value in Nm</returns>
        private static double ConvertTorqueToNm(double P_dblOriginalTorqueValue, byte P_bytTorqueUnits)
        {
            double L_dblTorqueInNm = P_dblOriginalTorqueValue;
            if (P_bytTorqueUnits >= 0)
            {
                L_dblTorqueInNm *= TORQUE_CONVERSION_FACTORS[P_bytTorqueUnits];
            }
            return L_dblTorqueInNm;
        }

        /// <summary>
        /// Converts Torque Values in Nm to new Units
        /// </summary>
        /// <param name="P_dblTorqueValueInNm">Torque Value in Nm</param>
        /// <param name="P_bytTorqueUnits">Torque Units</param>
        /// <returns></returns>
        private static double ConvertTorqueFromNm(double P_dblTorqueValueInNm, byte P_bytTorqueUnits)
        {
            double L_dblTorqueFromNm = P_dblTorqueValueInNm;
            if (P_bytTorqueUnits >= 0)
            {
                L_dblTorqueFromNm /= TORQUE_CONVERSION_FACTORS[P_bytTorqueUnits];
            }
            return L_dblTorqueFromNm;
        }

        /// <summary>
        /// Converts Display Units
        /// </summary>
        /// <param name="Torque_Units">Torque Units</param>
        /// <returns>Torque Units</returns>
        private static byte ConvertUnits(APDJobParameters.TORQUE_FORCE_UNITS Torque_Units)
        {

            byte newUnits = (byte)TORQUE_UNITS.NM;
            switch (Torque_Units)
            {
                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_OZIN:
                    newUnits = (byte)TORQUE_UNITS.OZIN;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBIN:
                    newUnits = (byte)TORQUE_UNITS.LBIN;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT:
                    newUnits = (byte)TORQUE_UNITS.LBFT;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NCM:
                    newUnits = (byte)TORQUE_UNITS.NCM;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM:
                    newUnits = (byte)TORQUE_UNITS.NM;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_KGCM:
                    newUnits = (byte)TORQUE_UNITS.KGCM;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_KGM:
                    newUnits = (byte)TORQUE_UNITS.KGM;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_KLBFT:
                    newUnits = (byte)TORQUE_UNITS.KLBFT;
                    break;

                case APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_KNM:
                    newUnits = (byte)TORQUE_UNITS.KNM;
                    break;

                default:
                    newUnits = (byte)TORQUE_UNITS.NM;
                    break;
            }
            return newUnits;
        }
        #endregion
    }

    // APD Device Class for holding information about connected APD Devices
    public class APDevice
    {
        #region Properties
        /// <summary>
        /// APD Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// APD Serial Number
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// APD COM Port
        /// </summary>
        public string COMPort { get; set; }

        /// <summary>
        /// APD VID
        /// </summary>
        public int VID { get; set; }

        /// <summary>
        /// APD PID
        /// </summary>
        public int PID { get; set; }

        /// <summary>
        /// APD Dongle ID
        /// </summary>
        public string DongleID { get; set; }

        /// <summary>
        /// Span
        /// </summary>
        public double Span { get; set; }

        /// <summary>
        /// Is a Wrench
        /// </summary>
        public bool IsAWrench { get; set; }

        /// <summary>
        /// MQTT Broker URL
        /// </summary>
        public string MqttBrokerUrl { get; set; }

        /// <summary>
        /// MQTT Broker Port
        /// </summary>
        public int MqttBrokerPort { get; set; }

        /// <summary>
        /// MQTT Secure
        /// </summary>
        public bool MqttSecure { get; set; }

        /// <summary>
        /// MQTT Tx Topic
        /// </summary>
        public string MqttTxTopic { get; set; }

        /// <summary>
        /// MQTT Rx Topic
        /// </summary>
        public string MqttRxTopic { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDevice()
        {
            Description = string.Empty;
            COMPort = string.Empty;
            SerialNumber = string.Empty;
            DongleID = string.Empty;
            Span = 0;
            IsAWrench = false;
            MqttBrokerUrl = string.Empty;
            MqttBrokerPort = 0;
            MqttSecure = false;
            MqttTxTopic = string.Empty;
            MqttRxTopic = string.Empty;
        }
        #endregion
    };
}
