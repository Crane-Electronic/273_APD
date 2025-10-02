#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>API General Function</DESCRIPTION>
//<COPYRIGHT file = "273_Class_API_General.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace APDPCCommsDLL
{
    public partial class APDPCCommsConnectDLL
    {
        #region Variables
        private delegate void OnWorkerMethodCompleteDelegate(TASK_STATUS P_udtTaskStatus);
        private event OnWorkerMethodCompleteDelegate OnWorkerComplete;
        byte[] M_arrDecompressionBuffer = new byte[180000];
        #endregion

        #region Constants
        private const byte DESCRIPTION_INDEX = 0;
        private const byte SERIAL_NUMBER_INDEX = 1;
        private const char BUS_DESCRIPTION_SEPARATOR = '-';
        private const string TEST_COMMS_COMMAND_ID = "100";
        private const string REQUEST_LOG_LENGTH_COMMAND_ID = "650";
        private const string REQUEST_LOG_COMMAND_ID = "651";
        private const string REQUEST_LOG_LENGTH = "250";
        private const string DELETE_LOG_COMMAND_ID = "652";
        private const string REQUEST_SOFTWARE_COMMAND_ID = "653";
        private const string REQUEST_CONNECTED_TRANSDUCER_ID = "630";
        private const string REQUEST_DATE_TIME_COMMAND_ID = "680";
        private const string SET_DATE_TIME_COMMAND_ID = "681";
        private const int REQUEST_CONNECTED_TRANSDUCER_ID_TIMEOUT = 2000;
        private const int REQUEST_TRACE_HEADER_TIMEOUT = 5000;
        private const int ALLOWED_DRIFT_IN_SECONDS = 5;

        [DllImport("LZ4DLL.dll")]
        public static extern int LZ4_decompress_safe(byte[] src, byte[] dst, int srcSize, int dstCapacity);

        private const string REQUEST_JOB_TRACES_COUNT_COMMAND_ID = "660";
        private const string REQUEST_JOB_TRACE_IDENTIFIERS_COMMAND_ID = "661";
        private const string REQUEST_JOB_TRACE_HEADER_COMMAND_ID = "662";
        private const string REQUEST_JOB_TRACE_DATA_COMMAND_ID = "663";

        private const byte GET_TRACES_LIST_LIMIT = 20;
        private const int GET_TRACE_DATA_LIMIT = 1000;
        private const int GET_TRACE_DATA_LIMIT_DECREMENT = 500;

        #endregion

        #region Properties
        /// <summary>
        /// Data from Reply to Latest Message
        /// </summary>
        public List<string> ReplyData
        {
            get => _apdComms.DataFromLatestReply;
            set => _apdComms.DataFromLatestReply = value;
        }

        /// <summary>
        /// Data from Reply to Latest Message
        /// </summary>
        public List<BadResult> BadResults { get; set; }
        #endregion

        #region Public Methods
        /// <summary>
        /// Connect to Advanced Protocol Device</summary>
        /// <param name="adpUsbPorts">ADP USB Ports</param>
        /// <param name="adpSerialPorts">ADP Serial Ports</param>
        /// <returns>Return True if only one APD connected</returns>
        public bool ConnectToAPD(List<string> adpUsbPorts = null, List<string> adpSerialPorts = null)
        {
            // Return True if only one APD connected
            Logging?.LogInformation("Connect to APD called");
            if (adpUsbPorts != null)
            {
                Logging?.LogInformation("There are " + adpUsbPorts.Count + " ADP USB port(s)");
                foreach (string port in adpUsbPorts)
                {
                    Logging?.LogInformation("ADP USB Port: " + port);
                }
            }
            if (adpSerialPorts != null)
            {
                Logging?.LogInformation("There are " + adpSerialPorts.Count + " APD Serial port(s)");
                foreach (string port in adpSerialPorts)
                {
                    Logging?.LogInformation("APD Serial Port: " + port);
                }
            }
            int apDevicesCount = GetAPDevices(adpUsbPorts, adpSerialPorts);

            // Check if single AP device found
            if (apDevicesCount == 1)
            {
                // Auto select the only APD detected
                ConnectedAPD = DetectedAPDevices[0];
                _apdComms.ComPortName = ConnectedAPD.COMPort;
            }
            return (apDevicesCount == 1);
        }

        /// <summary>
        /// Set APD COM Port Name
        /// </summary>
        /// <param name="strComPortName">COM Port Name</param>
        public void SetComPort(string strComPortName = null)
        {
            // Set APD COM Port
            _apdComms.ComPortName = strComPortName;
        }

        /// <summary>
        /// Set APD COM Port Baud Rate
        /// </summary>
        /// <param name="baudRate">Baud Rate</param>
        public void SetComBaudRate(int baudRate)
        {
            // Set APD COM Port Baud Rate
            _apdComms.BaudRate = baudRate;
        }

        /// <summary>
        /// List Detected COM Ports
        /// </summary>
        /// <returns>List of Detected APD COM Ports</returns>
        public List<string> ListDetectedCOMPorts()
        {
            // List of detected COM Ports
            GetAPDevices();
            List<string> L_lstDetectedCOMPorts = new List<string>();
            foreach (APDevice L_udtDevice in DetectedAPDevices)
            {
                string L_strDetectedCOMPort = string.Format("APD:     COM Port {0}: Bus Description = '{1}'   Dongle ID = '{2}'   VID = '{3}'   PID = '{4}'",
                                                            L_udtDevice.COMPort, L_udtDevice.Description, L_udtDevice.DongleID,
                                                            L_udtDevice.VID, L_udtDevice.PID);
                L_lstDetectedCOMPorts.Add(L_strDetectedCOMPort);
            }
            foreach (Win32DeviceMgmt.DeviceInfo L_udtDevice in DetectedCOMPorts)
            {
                string L_strDetectedCOMPort = string.Format("Serial:  COM Port {0}: Bus Description = '{1}'   Dongle ID = '{2}'   VID = '{3}'   PID = '{4}'",
                                                            L_udtDevice.COMPort, L_udtDevice.Bus_Description, L_udtDevice.Dongle_ID,
                                                            L_udtDevice.VID, L_udtDevice.PID);
                L_lstDetectedCOMPorts.Add(L_strDetectedCOMPort);
            }
            return L_lstDetectedCOMPorts;
        }

        /// <summary>
        /// Perform Comms Test with APD
        /// </summary>
        /// <returns>Return True if Comms OK otherwise false</returns>
        public bool TestCommsWithAPD()
        {
            // Build simple Test Comms Command
            _apdComms.CloseComms();
            bool L_boolResult = _apdComms.CommunicateWithAPD(TEST_COMMS_COMMAND_ID);
            _apdComms.CloseComms();
            return L_boolResult;
        }

        /// <summary>
        /// Close Comms with APD
        /// </summary>
        /// <returns>Return True if Comms Closed OK otherwise false</returns>
        public bool CloseCommsWithAPD()
        {
            // Close Comms with APD
            return _apdComms.CloseComms();
        }

        /// <summary>
        /// Send Request Log Length Command
        /// </summary>
        /// <param name="P_strLogFilename">Length Of Log in Bytes</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Log_Length(ref long P_lngLogLength)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Send Request
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_LOG_LENGTH_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any value returned
                try
                {
                    // Get Log Length
                    P_lngLogLength = Convert.ToInt64(_apdComms.DataFromLatestReply[0]);
                }
                catch (Exception L_exError)
                {
                    // Log Exception Error
                    Logging?.LogError("Exception when attempting to extract Log Length from " + _apdComms.DataFromLatestReply[0], L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Log Command
        /// </summary>
        /// <param name="P_lngLogLength">Length Of Log in Bytes</param>
        /// <param name="P_strLogFilename">Log Filename</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Log(long P_lngLogLength, string P_strLogFilename)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Run Task in the Background
            LogLength = P_lngLogLength;
            LogFilename = P_strLogFilename;
            OnWorkerComplete += OnWorkerMethodComplete;
            ThreadStart L_stdStartThread = RunGetLogTaskBackground;
            var L_tdLocalThread = new Thread(L_stdStartThread);
            L_tdLocalThread.Start();

            // Return that Task has started 
            return true;
        }

        /// <summary>
        /// Send Delete Log Command
        /// </summary>
        /// <returns>True if successful</returns>
        public bool Command_Delete_Log()
        {
            // Build Delete Log Command
            return _apdComms.CommunicateWithAPD(DELETE_LOG_COMMAND_ID);
        }

        /// <summary>
        /// Send Request Versions command to APD
        /// </summary>
        /// <param name="pUdtApdVersions">Versions Details received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Versions(ref APDVersions pUdtApdVersions)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Versions
            pUdtApdVersions = new APDVersions(_loggingFactory?.CreateLogger<APDVersions>());

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_SOFTWARE_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any Versions Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Versions Details received
                    pUdtApdVersions.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Date/Time command to APD
        /// </summary>
        /// <param name="pUdtApdDateTime">Versions Details received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_DateTime(ref APDDateTime pUdtApdDateTime)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Versions
            pUdtApdDateTime = new APDDateTime(_loggingFactory?.CreateLogger<APDDateTime>());

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_DATE_TIME_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any Versions Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Versions Details received
                    pUdtApdDateTime.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Date/Time command to APD
        /// </summary>
        /// <param name="newDateTime">Versions Details received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Set_DateTime(DateTime newDateTime)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise new Date and Time
            APDDateTime newApdDateTime = new APDDateTime(_loggingFactory?.CreateLogger<APDDateTime>())
            {
                DateTime = newDateTime
            };

            // Create List of Parameters (only one in this case)
            List<string> L_lstKeyPressParameterList = newApdDateTime.GetDetails();

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SET_DATE_TIME_COMMAND_ID, 
                                                  L_lstKeyPressParameterList));
 
            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Connected Transducer command to APD
        /// </summary>
        /// <param name="P_bytSwitchBoxSlotNumber">Switch Box Port Number</param>
        /// <param name="P_udtConnectedTransducer">Connected Transducer details received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Connected_Transducer(byte P_bytSwitchBoxSlotNumber, ref APDConnectedTransducer P_udtConnectedTransducer)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise Connected Transducer
            P_udtConnectedTransducer = new APDConnectedTransducer(_loggingFactory?.CreateLogger<APDConnectedTransducer>());

            // Create List of Parameters (only one in this case)
            List<string> L_lstRequestConnectedTransducerParameterList = new List<string>
            {
                P_bytSwitchBoxSlotNumber.ToString()
            };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_CONNECTED_TRANSDUCER_ID, 
                                                  L_lstRequestConnectedTransducerParameterList, 
                                                  REQUEST_CONNECTED_TRANSDUCER_ID_TIMEOUT));
            if (L_boolSuccess)
            {
                // Check if any Versions Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Connected Transducer received
                    P_udtConnectedTransducer.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Get Number Of Traces Present Command
        /// </summary>
        /// <param name="P_lstAPDJobUUIDs">List of Job UUIDs for the Trace Counts are to be obtained</param>
        /// <param name="P_lstAPDTraceIdentifiers">List Of Traces Identifiers</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Trace_Identifiers(List<string> P_lstAPDJobUUIDs, ref List<APDTraceIdentifier> P_lstAPDTraceIdentifiers)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise list of UUIDs
            if (P_lstAPDTraceIdentifiers == null) P_lstAPDTraceIdentifiers = new List<APDTraceIdentifier>();
            List<string> L_strJobUUIDList = new List<string>();
            List<string> L_lstGetTraceIdentifierListParameterList = new List<string>();

            // Loop Through list of Job UUIDs
            bool L_boolSuccess = true;
            foreach (string L_setJobUUID in P_lstAPDJobUUIDs)
            {
                // Add specific Job UUID
                L_strJobUUIDList.Clear();
                L_strJobUUIDList.Add(L_setJobUUID);

                // Send Set Get Trace Count
                L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_TRACES_COUNT_COMMAND_ID, L_strJobUUIDList));
                if (L_boolSuccess)
                {
                    // Check if any value returned
                    try
                    {
                        // Get Number Of Traces Present
                        APDTraceCount L_udtTraceCount = new APDTraceCount(_loggingFactory?.CreateLogger<APDTraceCount>())
                        {
                            JobUUID = L_setJobUUID,
                            TracesCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0])
                        };
                        if (L_udtTraceCount.TracesCount > 0)
                        {
                            // Get Trace Identifiers
                            L_boolSuccess = GetTraceIdentifiers(L_udtTraceCount, ref P_lstAPDTraceIdentifiers);
                        }
                    }
                    catch (Exception L_exError)
                    {
                        // Log Exception Error
                        string L_strListEntries = string.Empty;
                        foreach (string L_strEntry in _apdComms.DataFromLatestReply)
                        {
                            if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                            L_strListEntries += L_strEntry;
                        }
                        Logging?.LogError("Exception when attempting to extract Number Of Traces Present from " + L_strListEntries, L_exError.Message);
                        L_boolSuccess = false;
                        break;
                    }
                }

            }
            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Trace command to APD
        /// </summary>
        /// <param name="P_strTraceIdentifier">Trace UUID</param>
        /// <param name="P_udtAPDTrace">APD Trace</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Trace(APDTraceIdentifier P_strTraceIdentifier, ref APDTrace P_udtAPDTrace)
        {
            List<byte> L_lstCompressedData = new List<byte>();
            int L_intBlockSize = GET_TRACE_DATA_LIMIT;

            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Trace
            P_udtAPDTrace = new APDTrace(_loggingFactory?.CreateLogger<APDTrace>())
            {
                JobUUID = P_strTraceIdentifier.JobUUID,
                SubgroupNumber = P_strTraceIdentifier.SubgroupNumber,
                ReadingNumber = P_strTraceIdentifier.ReadingNumber,
                JobUnits = GetJobDisplayUnits(P_strTraceIdentifier.JobUUID)
            };

            // Add specific Job UUID, Subgroup Number and Reading number
            List<string> L_strTraceHeaderListParameterList = new List<string>
            {
                P_strTraceIdentifier.JobUUID,
                P_strTraceIdentifier.SubgroupNumber.ToString(),
                P_strTraceIdentifier.ReadingNumber.ToString()
            };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_TRACE_HEADER_COMMAND_ID, 
                                                  L_strTraceHeaderListParameterList, REQUEST_TRACE_HEADER_TIMEOUT));
            if (L_boolSuccess)
            {
                // Check if any Trace Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Trace Details received
                    P_udtAPDTrace.ExtractDetails(_apdComms.DataFromLatestReply);
                }

                // If OK then Continue to get Raw Trace Data
                if (L_boolSuccess)
                {
                    // Retrieve compressed data from APD
                    L_boolSuccess = ReceiveTraceData(P_strTraceIdentifier, ref L_lstCompressedData,
                                                     ref L_intBlockSize, ref P_udtAPDTrace);
                }
                if (L_boolSuccess)
                {
                    // Process compressed data from APD into APD Trace
                    L_boolSuccess = ProcessTraceData(ref L_lstCompressedData, ref P_udtAPDTrace);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Update list on connected APD devices
        /// </summary>
        /// <param name="adpUsbPorts">ADP USB Ports</param>
        /// <param name="adpSerialPorts">ADP Serial Ports</param>
        /// <returns>Number of APD Devices detected</returns>
        private int GetAPDevices(List<string> adpUsbPorts = null, List<string> adpSerialPorts = null)
        {
            // Clear current list
            Logging?.LogInformation("Get AP Devices called");
            DetectedAPDevices.Clear();

            // Check Date & Time
            CheckDateAndTime();

            // Get List of Ports to check
            if (adpUsbPorts == null && adpSerialPorts == null)
            {
                // If no ports defined try Automatic search
                AutomaticApdSearch();
            }
            else
            {
                if (adpUsbPorts != null)
                {
                    // Test each USB Port using Comms
                    TryIdentifyingByComms(adpUsbPorts, "APD without Baud Rate");
                }
                if (adpSerialPorts != null)
                {
                    // Remove any already Detected Devices from list
                    List<string> lstUnusedComPorts = new List<string>();
                    foreach (var serialPort in adpSerialPorts)
                    {
                        bool boolAlreadyDetected = false;
                        foreach (var detectedApDevice in DetectedAPDevices)
                        {
                            if (detectedApDevice.COMPort == serialPort)
                            {
                                boolAlreadyDetected = true;
                                break;
                            }
                        }

                        // Only add Ports if they haven't already be detected
                        if (!boolAlreadyDetected)
                        {
                            lstUnusedComPorts.Add(serialPort);
                        }
                    }

                    // Only try to identify if there are unused ports left
                    if (lstUnusedComPorts.Count > 0)
                    {
                        CloseCommsWithAPD();
                        SetComBaudRate(APD_BAUD_RATE);
                        TryIdentifyingByComms(lstUnusedComPorts, "APD with Baud Rate");
                    }
                }
            }

            // Return count of connected APDs found
            return (DetectedAPDevices.Count);
        }

        /// <summary>
        /// Automatic Apd Search
        /// </summary>
        private void AutomaticApdSearch()
        {
            // No ADP ports defined so use old method to identify APDs
            Logging?.LogInformation("No APD Ports specified, so using previous method to identify APDs");

            // Check Windows Management System
            CheckWindowsManagementSystem();
            if (DetectedAPDevices.Count > 0) return;

            // Alternative ID method if No APD detected by Windows Management System
            if (DetectedAPDevices.Count == 0 && DetectedCOMPorts.Count == 0)
            {
                // Indicate No APD Devices found via Windows Device Management
                Logging?.LogInformation("AP Device: No APD Devices detected via _win32devicemgmt.GetAllCOMPorts.");

                // Test Serial Com Ports for APD devices
                List<string> lstPortNames = _win32devicemgmt.GetPortNames();

                // Check if any COM Ports to check
                if (lstPortNames.Count == 0)
                {
                    Logging?.LogInformation("No APD COM Ports detected via SerialPort.GetPortNames");
                }
                else
                {
                    Logging?.LogInformation("There are " + lstPortNames.Count + " COM ports found via SerialPort.GetPortNames");
                    foreach (string comPort in lstPortNames)
                    {
                        Logging?.LogInformation("COM Port: " + comPort);
                    }
                    TryIdentifyingByComms(lstPortNames, "APD");
                }
            }
        }

        /// <summary>
        /// Update list on connected APD devices
        /// </summary>
        private void CheckWindowsManagementSystem(List<string> adpUsbPorts = null)
        {
            // Get list on connected devices
            DetectedCOMPorts = new List<Win32DeviceMgmt.DeviceInfo>();
            DetectedCOMPorts = _win32devicemgmt.GetAllCOMPorts();
            List<Win32DeviceMgmt.DeviceInfo> apdPorts = new List<Win32DeviceMgmt.DeviceInfo>();

            // Add All Ports, if not specified
            if (adpUsbPorts == null)
            {
                apdPorts.AddRange(DetectedCOMPorts);
            }
            else
            {
                // Look at only APD USB Ports, if specified
                foreach (var detectedComPort in DetectedCOMPorts)
                {
                    if (adpUsbPorts.Contains(detectedComPort.COMPort))
                    {
                        apdPorts.Add(detectedComPort);
                    }
                }
            }

            DetectedCOMPorts.Clear();
            DetectedCOMPorts.AddRange(apdPorts);
            if (DetectedCOMPorts.Count == 0)
            {
                Logging?.LogInformation("No COM Ports detected via Windows Management System GetAllCOMPorts()");
                return;
            }
            else
            {
                Logging?.LogInformation("There are " + DetectedCOMPorts.Count + " COM ports found via Windows Management System GetAllCOMPorts()");
                foreach (Win32DeviceMgmt.DeviceInfo deviceInfo in DetectedCOMPorts)
                {
                    Logging?.LogInformation("COM Port: " + deviceInfo.COMPort);
                }
            }

            // Loop for devices found through Windows Management
            ExamineDevicesFound();
        }

        /// <summary>
        /// Examines the list of detected COM ports and identifies connected devices, categorizing them as recognized or
        /// unrecognized.
        /// </summary>
        /// <remarks>This method iterates through the detected COM ports and analyzes the bus description
        /// of each device to determine its type. Recognized devices are added to the list of detected AP devices, with
        /// additional details such as description, serial number,  vendor ID (VID), and product ID (PID) extracted and
        /// stored. For IQWrench3 devices, the transducer span is also retrieved. Unrecognized devices are logged with
        /// their bus description and dongle ID.</remarks>
        private void ExamineDevicesFound()
        {
            // Loop for devices found through Windows Management
            foreach (Win32DeviceMgmt.DeviceInfo L_udtDevice in DetectedCOMPorts)
            {
                var deviceDescription = L_udtDevice.Bus_Description.ToUpper();
                var NEW_TORQUESTAR_PRO_DEVICE_BUS_DESCRIPTION = "TORQUESTAR PRO";
                var NEW_IQW3_DEVICE_BUS_DESCRIPTION = "IQWRENCH3";

                // Check if device is APD
                if (deviceDescription.Contains(NEW_TORQUESTAR_PRO_DEVICE_BUS_DESCRIPTION) ||
                    deviceDescription.Contains(NEW_IQW3_DEVICE_BUS_DESCRIPTION))
                {
                    // Add Connected APD to List
                    APDevice connectedApDevice = new APDevice
                    {
                        DongleID = L_udtDevice.Dongle_ID,
                        COMPort = L_udtDevice.COMPort
                    };

                    // Check if IQW 3, if so get the span
                    if (deviceDescription.Contains(NEW_IQW3_DEVICE_BUS_DESCRIPTION))
                    {
                        Logging?.LogInformation("Wrench detected");
                        APDConnectedTransducer apdTransducer = new APDConnectedTransducer(_loggingFactory?.CreateLogger<APDConnectedTransducer>());
                        ConnectedAPD = connectedApDevice;
                        SetComPort(ConnectedAPD.COMPort);
                        if (Command_Request_Connected_Transducer(1, ref apdTransducer))
                        {
                            if (apdTransducer.TransducerSerialNumber != 0)
                            {
                                connectedApDevice.Span = apdTransducer.TransducerSpan;
                                connectedApDevice.IsAWrench = true;
                                Logging?.LogInformation($"Wrench span {connectedApDevice.Span}");
                            }
                        }
                    }

                    // Check for Bus Separator
                    if (deviceDescription.Contains(BUS_DESCRIPTION_SEPARATOR))
                    {
                        try
                        {
                            // Split Bus Description into Description and Serial Number
                            string[] busDescriptionParts = L_udtDevice.Bus_Description.Split(new char[] { BUS_DESCRIPTION_SEPARATOR });
                            connectedApDevice.Description = busDescriptionParts[DESCRIPTION_INDEX].Trim();
                            connectedApDevice.SerialNumber = busDescriptionParts[SERIAL_NUMBER_INDEX].Trim();
                            Logging?.LogInformation("AP Device: " +
                                $"Bus Description: {connectedApDevice.Description} found on {connectedApDevice.COMPort}. Serial Number = {connectedApDevice.SerialNumber}");
                        }
                        catch (Exception exError)
                        {
                            // Log Error
                            Logging?.LogError("Unable to extract Description and Serial Number from " + L_udtDevice.Bus_Description,
                                                         exError.Message);
                        }
                    }
                    else
                    {
                        // No Serial Number, use Dongle ID instead
                        connectedApDevice.Description = L_udtDevice.Bus_Description;
                        connectedApDevice.SerialNumber = L_udtDevice.Dongle_ID.Substring(0, 6);
                        Logging?.LogInformation("AP Device: " +
                            $"Bus Description: {connectedApDevice.Description} found on {connectedApDevice.COMPort}. Serial Number = {connectedApDevice.SerialNumber}");
                    }

                    // Save VID and PID
                    connectedApDevice.VID = Convert.ToInt32(L_udtDevice.VID, 16);
                    connectedApDevice.PID = Convert.ToInt32(L_udtDevice.PID, 16);
                    DetectedAPDevices.Add(connectedApDevice);
                }
                else
                {
                    try
                    {
                        Logging?.LogInformation("Unrecognised Device: " +
                            $"Bus Description: {L_udtDevice.Description} found on {L_udtDevice.COMPort}. Dongle ID = {L_udtDevice.Dongle_ID}");
                    }
                    catch (Exception exError)
                    {
                        // Log Error
                        Logging?.LogError("Unable to extract Description, ComPortName and Dongle ID from Unrecognised Device. Exception: {Message}", exError.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Try Identifying AP Devices by Comms
        /// </summary>
        /// <param name="portNames">Ports to try</param>
        /// <param name="portTypes">Port types</param>
        private void TryIdentifyingByComms(List<string> portNames, string portTypes = "APD")
        {
            List<string> foundComPorts = new List<string>();
            Logging?.LogInformation($"AP Device {portTypes} Serial Port Count = {portNames.Count}");
            foreach (string port in portNames)
            {
                try
                {
                    // Check it isn't already in the list
                    if (!foundComPorts.Contains(port))
                    {
                        // Add Connected APD to List
                        Logging?.LogInformation($"AP Device: Serial Port {port}");
                        APDevice connectedAp = new APDevice
                        {
                            DongleID = "Unknown",
                            COMPort = port,
                            Description = "Serial Port",
                            SerialNumber = "Unknown",
                            VID = 0,
                            PID = 0,
                            IsAWrench = false
                        };

                        // Test Comms with APD
                        Logging?.LogInformation($"#### TRYING AP Device: Serial Port {connectedAp.COMPort}");
                        _apdComms.ComPortName = connectedAp.COMPort;
                        ConnectedAPD.COMPort = connectedAp.COMPort;
                        if (TestCommsWithAPD())
                        {
                            connectedAp.Description = "AP Device";
                            APDVersions versions = new APDVersions(_loggingFactory?.CreateLogger<APDVersions>());
                            if (Command_Request_Versions(ref versions))
                            {
                                // Get Serial Number
                                connectedAp.SerialNumber = versions.SerialNumber;
                                Logging?.LogInformation($"AP Device: APD found on {connectedAp.COMPort}");
                                if (versions.HMIVersion.Contains("241"))
                                {
                                    APDConnectedTransducer connectedTransducer = new APDConnectedTransducer(_loggingFactory?.CreateLogger<APDConnectedTransducer>());
                                    if (Command_Request_Connected_Transducer(1, ref connectedTransducer))
                                    {
                                        if (connectedTransducer.TransducerSpan > 0)
                                        {
                                            Logging?.LogInformation($"AP Device: Wrench with span {connectedTransducer.TransducerSpan}Nm");
                                            connectedAp.IsAWrench = true;
                                            connectedAp.Span = connectedTransducer.TransducerSpan;
                                        }
                                    }
                                }
                                DetectedAPDevices.Add(connectedAp);
                                foundComPorts.Add(port);
                            }
                        }
                    }
                }
                catch (Exception exError)
                {
                    // Log Error
                    Logging?.LogError("Exception Error has occurred when trying to determine whether a APD is connected to one of the Serial Ports. Exception: {Message}", exError.Message);
                }
            }
        }

        /// <summary>
        /// Update Task Status according to the result of the latest communication with APD
        /// </summary>
        /// <param name="P_boolLastCommunicationSucceeded">Last Communication Succeeded</param>
        /// <returns>True if Task Success</returns>
        private bool UpdateTaskStatus(bool P_boolLastCommunicationSucceeded)
        {
            if (P_boolLastCommunicationSucceeded)
            {
                // Command executed OK
                TaskStatus = TASK_STATUS.SUCCESS;
            }
            else
            {
                // Command not executed
                switch (_apdComms.CommsResult)
                {
                    // Timeout occurred
                    case APDCommsProtocol.COMMS_RESULT.REPLY_TIMEOUT:
                        TaskStatus = TASK_STATUS.FAILURE_TIMEOUT;
                        break;

                    // NACK received
                    case APDCommsProtocol.COMMS_RESULT.NACK_RESPONSE:
                        NACKCode = _apdComms.NACKCode;
                        if (_apdComms.NACKCode == APDCommsProtocol.NACK_CODES.UNRECOGNISED_COMMAND)
                        {
                            // Unrecognised Command
                            TaskStatus = TASK_STATUS.FAILURE_COMMAND_UNSUPPORTED;
                        }
                        else
                        {
                            // Other NACK Response
                            TaskStatus = TASK_STATUS.FAILURE_APD_NACK_RESPONSE;
                        }
                        break;

                    // APD Access Denied
                    case APDCommsProtocol.COMMS_RESULT.ACCESS_DENIED_BY_ANOTHER_PROCESS:
                        TaskStatus = TASK_STATUS.FAILURE_ACCESS_DENIED_BT_ANOTHER_PROCESS;
                        break;

                    // APD gave unexpected response
                    default:
                        TaskStatus = TASK_STATUS.FAILURE_UNEXPECTED_RESPONSE;
                        break;
                }
            }

            // Return 
            return (TaskStatus == TASK_STATUS.SUCCESS);
        }

        /// <summary>
        /// Get Log From APD Background Routine
        /// </summary>
        private void RunGetLogTaskBackground()
        {
            // Log Starting a Background Task
            Logging?.LogInformation("Starting RunGetLogTaskBackground");

            APDVersions lUdtApdVersions = new APDVersions(_loggingFactory?.CreateLogger<APDVersions>());
            if (Command_Request_Versions(ref lUdtApdVersions))
            {
                File.AppendAllText(LogFilename, "Log from:" + Environment.NewLine);
                File.AppendAllText(LogFilename, ConnectedAPD.Description + Environment.NewLine);
                File.AppendAllText(LogFilename, "Serial Number = " + ConnectedAPD.SerialNumber + Environment.NewLine);
                if (!ConnectedAPD.Description.Contains("Wrench"))
                {
                    File.AppendAllText(LogFilename, "TM Version = " + lUdtApdVersions.TMVersion + Environment.NewLine);
                    File.AppendAllText(LogFilename, "HMI Version = " + lUdtApdVersions.HMIVersion + Environment.NewLine);
                    File.AppendAllText(LogFilename, "KB Version = " + lUdtApdVersions.KBVersion + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(LogFilename, "Version = " + lUdtApdVersions.HMIVersion + Environment.NewLine);
                }
                File.AppendAllText(LogFilename, "====================================" + Environment.NewLine);
                File.AppendAllText(LogFilename, Environment.NewLine);
            }

            // Send Request
            TaskPercentageComplete = 0;
            bool L_boolSuccess = false;
            int L_intLogIndex = 0;
            int L_intBytesReceived = 0;
            long L_lngTotalLogBytesReceived = 0;
            string L_strLogSection = string.Empty;
            List<string> L_lstGetLogParameterList = new List<string>();
            while (L_lngTotalLogBytesReceived < LogLength)
            {
                L_lstGetLogParameterList.Clear();
                L_lstGetLogParameterList.Add(L_intLogIndex.ToString());
                L_lstGetLogParameterList.Add(REQUEST_LOG_LENGTH);
                L_boolSuccess = _apdComms.CommunicateWithAPD(REQUEST_LOG_COMMAND_ID, L_lstGetLogParameterList);
                if (L_boolSuccess)
                {
                    // Check if any value returned
                    try
                    {
                        // Get Number of Bytes Received and the Content
                        L_intBytesReceived = Convert.ToInt32(_apdComms.DataFromLatestReply[0]);
                        L_strLogSection = ConvertASCIIHexToUnicode(_apdComms.DataFromLatestReply[1]);

                        // Write Section out to Log File, swapping Carriage Return with New Line
                        L_strLogSection = L_strLogSection.Replace("\r", Environment.NewLine);
                        File.AppendAllText(LogFilename, L_strLogSection);
                        L_lngTotalLogBytesReceived += L_intBytesReceived;
                        L_intLogIndex += L_intBytesReceived;
                        TaskPercentageComplete = ((double)L_lngTotalLogBytesReceived / LogLength) * 100.0;
                    }
                    catch (Exception L_exError)
                    {
                        // Log Exception Error
                        string L_strListEntries = string.Empty;
                        foreach (string L_strEntry in _apdComms.DataFromLatestReply)
                        {
                            if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                            L_strListEntries += L_strEntry;
                        }
                        Logging?.LogError("Exception when attempting to extract Log from " + L_strListEntries, L_exError.Message);
                        OnWorkerComplete(TASK_STATUS.FAILURE_UNEXPECTED_RESPONSE);
                        break;
                    }
                }
                else
                {
                    UpdateTaskStatus(L_boolSuccess);
                    break;
                }
            }

            // Check if complete Log received
            if (L_lngTotalLogBytesReceived >= LogLength)
            {
                TaskStatus = TASK_STATUS.SUCCESS;
            }

            // Indicate Task is Complete
            OnWorkerComplete?.Invoke(TaskStatus);
        }

        /// <summary>
        /// Worker Complete Delegate
        /// </summary>
        /// <param name="P_udtTaskStatus">Message</param>
        private void OnWorkerMethodComplete(TASK_STATUS P_udtTaskStatus)
        {
            // Log Ending a Background Task
            Logging?.LogInformation("Ending RunGetLogTaskBackground. Task Status = " + P_udtTaskStatus);
        }

        /// <summary>
        /// Get Trace Identifiers
        /// </summary>
        /// <param name="P_udtTraceCount">Trace Count</param>
        /// <param name="P_lstAPDTraceIdentifiers">List Of Traces Identifiers</param>
        /// <returns>True if successful</returns>
        public bool GetTraceIdentifiers(APDTraceCount P_udtTraceCount, ref List<APDTraceIdentifier> P_lstAPDTraceIdentifiers)
        {
            List<string> L_lstGetTraceIdentifierListParameterList = new List<string>();
            bool L_boolSuccess = true;

            // Perform Comms Operation
            L_lstGetTraceIdentifierListParameterList.Clear();
            int L_intTraceIdentifersReceivedForJob = 1;
            while ((L_intTraceIdentifersReceivedForJob <= P_udtTraceCount.TracesCount) && L_boolSuccess)
            {
                L_lstGetTraceIdentifierListParameterList.Clear();
                L_lstGetTraceIdentifierListParameterList.Add(P_udtTraceCount.JobUUID);
                L_lstGetTraceIdentifierListParameterList.Add(L_intTraceIdentifersReceivedForJob.ToString());
                L_lstGetTraceIdentifierListParameterList.Add(GET_TRACES_LIST_LIMIT.ToString());
                L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_TRACE_IDENTIFIERS_COMMAND_ID,
                                                                                  L_lstGetTraceIdentifierListParameterList));
                if (L_boolSuccess)
                {
                    // Check if any Traces UUIDs returned
                    try
                    {
                        int L_intTraceIdentifierCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                        L_intTraceIdentifersReceivedForJob += L_intTraceIdentifierCount;
                        if (L_intTraceIdentifierCount > 0)
                        {
                            int L_intIndex = 1;
                            for (int L_intCounter = 1; L_intCounter <= L_intTraceIdentifierCount; L_intCounter++)
                            {
                                APDTraceIdentifier L_udtAPDTraceIdentifier = new APDTraceIdentifier
                                {
                                    JobUUID = P_udtTraceCount.JobUUID,
                                    SubgroupNumber = Convert.ToInt32(_apdComms.DataFromLatestReply[L_intIndex++]),
                                    ReadingNumber = Convert.ToInt32(_apdComms.DataFromLatestReply[L_intIndex++])
                                };
                                P_lstAPDTraceIdentifiers.Add(L_udtAPDTraceIdentifier);
                            }
                        }
                    }
                    catch (Exception L_exError)
                    {
                        //Log Exception Error
                        string L_strListEntries = string.Empty;
                        foreach (string L_strEntry in _apdComms.DataFromLatestReply)
                        {
                            if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                            L_strListEntries += L_strEntry;
                        }
                        Logging?.LogError("Exception when attempting to extract Trace Identifiers from " + L_strListEntries, L_exError.Message);
                        L_boolSuccess = false;
                    }
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Receive Trace Data from APD
        /// </summary>
        /// <param name="P_strTraceIdentifier">Trace Identifier</param>
        /// <param name="P_lstCompressedData">Compressed Data</param>
        /// <param name="P_intBlockSize">Block Size</param>
        /// <param name="P_udtAPDTrace">APD Trace</param>
        /// <returns></returns>
        private bool ReceiveTraceData(APDTraceIdentifier P_strTraceIdentifier, ref List<byte> P_lstCompressedData,
                                      ref int P_intBlockSize, ref APDTrace P_udtAPDTrace)
        {
            // Loop until all trace data received
            bool L_boolSuccess = true;
            int L_intRequestSize = 0;
            int L_intCompressDataReceivedForTrace = 0;
            while ((L_intCompressDataReceivedForTrace < P_udtAPDTrace.CompressedDataSize) && L_boolSuccess)
            {
                L_boolSuccess = false;
                while (!L_boolSuccess && P_intBlockSize >= 0)
                {
                    _apdComms.ResetComms();
                    L_intRequestSize = P_intBlockSize;
                    if (P_udtAPDTrace.CompressedDataSize - L_intCompressDataReceivedForTrace < P_intBlockSize)
                    {
                        L_intRequestSize = P_udtAPDTrace.CompressedDataSize - L_intCompressDataReceivedForTrace;
                    }

                    // Setup and send Request for block of compressed data
                    List<string> L_strTraceDataListParameterList = new List<string>();
                    L_strTraceDataListParameterList.Clear();
                    L_strTraceDataListParameterList.Add(P_strTraceIdentifier.JobUUID);
                    L_strTraceDataListParameterList.Add(P_strTraceIdentifier.SubgroupNumber.ToString());
                    L_strTraceDataListParameterList.Add(P_strTraceIdentifier.ReadingNumber.ToString());
                    L_strTraceDataListParameterList.Add(L_intCompressDataReceivedForTrace.ToString());
                    L_strTraceDataListParameterList.Add(L_intRequestSize.ToString());

                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_TRACE_DATA_COMMAND_ID,
                                                                                      L_strTraceDataListParameterList, 2000,
                                                                                      APDCommsProtocol.MESSAGE_DEFAULT_DESTINATION,
                                                                                      true, L_intRequestSize));
                    if (!L_boolSuccess)
                    {
                        Logging?.LogWarning(
                            $"Trace Block at {L_intCompressDataReceivedForTrace} failed. {_apdComms.CommsResult}");

                        // Retry with a smaller block size
                        P_intBlockSize -= GET_TRACE_DATA_LIMIT_DECREMENT;
                        if (P_intBlockSize <= 0) return false;
                        P_lstCompressedData.Clear();
                        L_intCompressDataReceivedForTrace = 0;
                    }
                }
                if (L_boolSuccess)
                {
                    // Check if any Trace data returned
                    try
                    {
                        // Only add if some data has been received
                        if (_apdComms.BinaryDataFromLatestReply.Count == L_intRequestSize)
                        {
                            P_lstCompressedData.AddRange(_apdComms.BinaryDataFromLatestReply);
                            L_intCompressDataReceivedForTrace += _apdComms.BinaryDataFromLatestReply.Count;
                        }
                        else
                        {
                            Logging?.LogWarning($"Last Trace Data reply less than expected: {_apdComms.BinaryDataFromLatestReply.Count} < {L_intRequestSize} ");
                            TaskStatus = TASK_STATUS.FAILURE_APD_INCOMPLETE_TRACE;
                            L_boolSuccess = false;
                            break;
                        }
                    }
                    catch (Exception L_exError)
                    {
                        //Log Exception Error
                        Logging?.LogError("Exception when attempting to extract Binary Data from APD Reply. Exception: {Message}", L_exError.Message);
                        L_boolSuccess = false;
                    }
                }
                else
                {
                    if (_apdComms.NACKCode != APDCommsProtocol.NACK_CODES.BAD_CHECKSUM)
                    {
                        P_lstCompressedData.AddRange(_apdComms.BinaryDataFromLatestReply);
                        L_intCompressDataReceivedForTrace += _apdComms.BinaryDataFromLatestReply.Count;
                        L_boolSuccess = P_lstCompressedData.Count > 0;
                    }
                }
            }
            return L_boolSuccess;
        }

        /// <summary>
        /// Process received trace Data
        /// </summary>
        /// <param name="P_lstCompressedData">Compressed Data</param>
        /// <param name="P_udtAPDTrace">APD Trace</param>
        private bool ProcessTraceData(ref List<byte> P_lstCompressedData, ref APDTrace P_udtAPDTrace)
        {
            bool L_boolSuccess = false;
            // Try to decompress and process Trace Data
            try
            {
                // Remove excess padding
                while (P_lstCompressedData.Count > P_udtAPDTrace.CompressedDataSize)
                {
                    P_lstCompressedData.RemoveAt(P_lstCompressedData.Count - 1);
                }

                // Decompress Data into Raw Samples
                int L_intResult = LZ4_decompress_safe(P_lstCompressedData.ToArray(), M_arrDecompressionBuffer,
                                                      P_lstCompressedData.Count, M_arrDecompressionBuffer.Length);
                int L_intIndex = 0;
                for (int L_intCounter = 0; L_intCounter < P_udtAPDTrace.TotalSamples; L_intCounter++)
                {
                    // Extract Raw Trace Sample
                    APDTraceRAWSample L_udtRawSample = new APDTraceRAWSample
                    {
                        RawADC = BitConverter.ToInt16(M_arrDecompressionBuffer, L_intIndex)
                    };
                    L_intIndex += sizeof(Int16);
                    L_udtRawSample.AnglePulseCount = BitConverter.ToInt32(M_arrDecompressionBuffer, L_intIndex);
                    L_intIndex += sizeof(Int32);
                    P_udtAPDTrace.RawTraceData.Add(L_udtRawSample);
                }

                // Convert Raw Trace Samples into Scaled Trace Data
                L_intIndex = 0;
                int L_intAngleStartCount = 0;
                if (P_udtAPDTrace.RawTraceData.Count > 0) L_intAngleStartCount = P_udtAPDTrace.RawTraceData[0].AnglePulseCount;
                foreach (APDTraceRAWSample L_udtRawSample in P_udtAPDTrace.RawTraceData)
                {
                    APDTraceSample L_udtTraceSample = new APDTraceSample
                    {
                        TorqueValue = (double)L_udtRawSample.RawADC / 16384 * P_udtAPDTrace.TransducerSpan
                    };
                    L_udtTraceSample.TorqueValue = ConvertTorque(L_udtTraceSample.TorqueValue,
                        ConvertUnits(P_udtAPDTrace.TransducerSpanUnits),
                        ConvertUnits(P_udtAPDTrace.JobUnits));
                    if (P_udtAPDTrace.TransducerPPR > 0)
                    {
                        L_udtTraceSample.AngleValue = (double)(L_udtRawSample.AnglePulseCount - L_intAngleStartCount) * 90 / P_udtAPDTrace.TransducerPPR;
                    }
                    L_udtTraceSample.ForceValue = L_udtTraceSample.TorqueValue;
                    L_udtTraceSample.TimeValue = (double)L_intIndex++ * P_udtAPDTrace.SampleRate / 1000;
                    P_udtAPDTrace.ScaledTraceData.Add(L_udtTraceSample);
                }
                L_boolSuccess = true;
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                Logging?.LogError("Exception when attempting to decompress and process Trace Data. Exception: {Message}", L_exError.Message);
            }
            return L_boolSuccess;
        }

        /// <summary>
        /// Get Job's Display Units
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        private APDJobParameters.TORQUE_FORCE_UNITS GetJobDisplayUnits(string P_strJobUUID)
        {
            APDJobParameters.TORQUE_FORCE_UNITS jobUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM;
            APDJob apdJob = new APDJob(_loggingFactory);
            List<string> L_lstJobUUID = new List<string>();
            L_lstJobUUID.Add(P_strJobUUID);

            // Get Job Parameters so that Display Units of Job can be obtained
            if (GetJobParameters(L_lstJobUUID, P_strJobUUID, ref apdJob))
            {
                jobUnits = apdJob.DisplayUnits;
            }

            return jobUnits;
        }

        /// <summary>
        /// Check Date and Time of Connected APD
        /// </summary>
        private void CheckDateAndTime()
        {
            // Get Current Date/Time
            var apdDateTime = new APDDateTime(_loggingFactory?.CreateLogger<APDDateTime>());
            var success = Command_Request_DateTime(ref apdDateTime);
            if (success)
            {
                var timeDiff = apdDateTime.DateTime - DateTime.Now;
                if (Math.Abs(timeDiff.TotalSeconds) > ALLOWED_DRIFT_IN_SECONDS)
                {
                    // Time has drifted too far
                    Command_Set_DateTime(DateTime.Now);
                }
            }
        }
        #endregion
    }
}
