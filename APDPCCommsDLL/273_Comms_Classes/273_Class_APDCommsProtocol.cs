#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Comms Functions Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDCommsProtocol.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace APDPCCommsDLL
{
    /// <summary>
    /// Serial Comms interface
    /// </summary>
    public interface ISerialComms
    {
        #region Properties
        string PortName { get; set; }
        int BaudRate { get; set; }
        int BytesToRead { get; }
        bool IsOpen { get; }
        #endregion

        #region Public Methods
        void Open();
        void Close();
        void Dispose();
        void Write(byte[] byte_array, int offset, int length);
        int ReadByte();
        void DiscardInBuffer();
        void DiscardOutBuffer();
        #endregion
    }

    /// <summary>
    /// Real Version of Serial Comms
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class RealComms : ISerialComms
    {
        #region Variables
        private SerialPort _serialPort = new SerialPort();
        #endregion

        #region Properties
        public string PortName
        {
            get => _serialPort.PortName;
            set => _serialPort.PortName = value;
        }
        public int BaudRate
        {
            get => _serialPort.BaudRate;
            set => _serialPort.BaudRate = value;
        }
        public int BytesToRead => _serialPort.BytesToRead;
        public bool IsOpen => _serialPort.IsOpen;
        #endregion

        #region Public Methods
        public void Open()
        {
            _serialPort.Open();
        }
 
        public void Close()
        {
            _serialPort.Close();
        }

        public void Dispose()
        {
            _serialPort.Dispose();
        }

        public void Write(byte[] byte_array, int offset, int length)
        {
            _serialPort.Write(byte_array, offset, length);
        }

        public int ReadByte()
        {
            return _serialPort.ReadByte();
        }

        public void DiscardInBuffer()
        {
            _serialPort.DiscardInBuffer();
        }

        public void DiscardOutBuffer()
        {
            _serialPort.DiscardOutBuffer();
        }
        #endregion
    }

    /// <summary>
    /// The primary function of this control is to handle the low-level protocol 
    /// for sending Crane Advanced Protocol messages and getting replies
    /// </summary>
    public class APDCommsProtocol
    {
        #region Properties
        /// <summary>
        /// COM Port Name
        /// </summary>
        public string ComPortName { get; set; }

        /// <summary>
        /// COM Port Baud Rate
        /// </summary>
        public int BaudRate { get; set; }

        /// <summary>
        /// List of values extracted from latest reply from APD
        /// </summary>
        public List<string> DataFromLatestReply { get; set; }

        /// <summary>
        /// List of Bytes extracted from latest binary reply from APD
        /// </summary>
        public List<byte> BinaryDataFromLatestReply { get; private set; }

        /// <summary>
        /// Comms Result
        /// </summary>
        public COMMS_RESULT CommsResult { get; private set; }

        /// <summary>
        /// Latest NACK Code received
        /// </summary>
        public NACK_CODES NACKCode { get; private set; }

        /// <summary>
        /// ID of Command whose reply is to be corrupted
        /// </summary>
        public string CommandToCorrupt { get; set; }

        /// <summary>
        /// Index of reply to be corrupted
        /// </summary>
        public int CorruptReplyIndex { get; set; }

        /// <summary>
        /// Corruption String
        /// </summary>
        public string CorruptReplyString { get; set; }
        #endregion

        #region Variables
        public ISerialComms ComPort;
        public bool IsOpenExceptionReturn;
        private string _strTransmitMessage = "";
        private string _strReceivedReply = "";
        private int _intTimeout = DEFAULT_TIMEOUT;
        private int _retries = 0;
        private bool _boolWaitForByteTimeout = false;
        readonly Regex _replaceRegex = new Regex(",", RegexOptions.Compiled);
        private bool _doNotLog = false;
        private readonly ILogger<APDCommsProtocol> _logging;
        #endregion

        #region Constants
        // Default Timeout & Retries
        public const int DEFAULT_TIMEOUT = 1000;

        // Message Constants
        public const byte MESSAGE_DEFAULT_DESTINATION = 7;
        private const string MESSAGE_START_MARKER = "$";
        private const string ADDITIONAL_INFO_SEPARATOR = ",";
        private const string MESSAGE_END_MARKER = "*";
        private const byte MESSAGE_TERMINATOR = 13;
        private const int CONVERT_TO_DECIMAL = 96;
        private const int RETRY_ATTEMPTS = 3;

        // APD ACK and NACK
        private const string APD_ACK = "505";
        private const string APD_NACK = "504";

        private const string SEND_USER_COMMAND_PART = "$7601,";
        private const string REQUEST_USER_REPLY_PART = "$7505,603,";
        private const string PASSWORD_REPLACEMENT = "**********";
        private const byte NUMBER_OF_SEND_USER_COMMAND_PARTS = 7;
        private const byte NUMBER_OF_REQUEST_USER_REPLY_PARTS = 7;
        
        // Comms Result 
        public enum COMMS_RESULT
        {
            IN_PROGRESS = -1,
            SUCCESS,
            REPLY_TIMEOUT,
            NACK_RESPONSE,
            COMMAND_ID_ERROR,
            BAD_STRING,
            BAD_CHECKSUM,
            UNKNOWN_ERROR,
            EXCEPTION_ERROR,
            ACCESS_DENIED_BY_ANOTHER_PROCESS,
            CONNECT_TIMEOUT
        }

        // NACK Codes
        public enum NACK_CODES
        {
            NONE = 0,

            // Standard NACK Codes
            BAD_STRING = 1,
            BAD_CHECKSUM,
            UNRECOGNISED_COMMAND,
            INVALID_FONT_SELECTED,
            MEMORY_FULL,
            PROCESSOR_RESTARTED,

            TRANSDUCER_SATURATED = 23,

            // Command NACK Codes
            INVALID_NUMBER_OF_SUBGROUPS = 60,
            JOBS_PRESENT_IN_MEMORY,
            REQUEST_TOO_LONG,
            INVALID_UUID,
            JOB_MISSING_HEADER,
            INSUFFICIENT_MEMORY,
            JOB_ALREADY_EXISTS,
            RESULT_NOT_AVAILABLE,
            JOB_DIRECTION_INVALID,
            APD_IS_NOT_IN_CERT_MODE,
            CLICK_DIP_NOT_FOUND,
            TOO_MANY_READINGS,
            CANT_DELETE_READINGS_AVAILABLE,
            OFFLINE_CERTS_NOT_ENABLED
        }

        private const uint ACCESS_DENIED = 0x80070005;
        #endregion

        #region Constructor
        /// <summary>
        /// Initialisation to be performed when this object is created 
        /// </summary>
        public APDCommsProtocol(ILogger<APDCommsProtocol> logging = null)
        {
            // Initialise Comms
            IsOpenExceptionReturn = false;
            DataFromLatestReply = new List<string>();
            BinaryDataFromLatestReply = new List<byte>();
            ResetComms();
            CommandToCorrupt = String.Empty;
            CorruptReplyIndex = 0;
            CorruptReplyString = String.Empty;
            BaudRate = APDPCCommsConnectDLL.APD_BAUD_RATE;
            _retries = 0;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Perform a single message communication with APD
        /// </summary>
        /// <param name="strCommandId">Command ID</param>
        /// <param name="lstAdditionalInfoList">List of Additional Info fields</param>
        /// <param name="intTimeout">Timeout in Milliseconds</param>
        /// <param name="bytMessageDestination">Message Destination</param>
        /// <param name="boolBinaryDataReply">Binary Data Reply</param>
        /// <param name="intExpectedLength">Expected Length of Binary Data Reply</param>
        /// <param name="boolDoNotLog">Do not log this message</param>
        /// <returns>True if message sent and reply received</returns>
        public bool CommunicateWithAPD(string strCommandId, List<string> lstAdditionalInfoList = null, int intTimeout = DEFAULT_TIMEOUT, 
                                       byte bytMessageDestination = MESSAGE_DEFAULT_DESTINATION, bool boolBinaryDataReply = false, int intExpectedLength = 0, 
                                       bool boolDoNotLog = false)
        {
            // Build Comms Command
            ResetComms();
            NACKCode = NACK_CODES.NONE;
            bool lBoolResult = false;
            _intTimeout = intTimeout;
            _retries = 0;
            _doNotLog = boolDoNotLog;
            while (_retries <= RETRY_ATTEMPTS)
            {
                BuildMessage(strCommandId, lstAdditionalInfoList, bytMessageDestination);
                if (SendMessageToAPD(_doNotLog))
                {
                    // Wait for Reply
                    if (!boolBinaryDataReply)
                    {
                        // Wait for ASCII Reply
                        lBoolResult = AwaitAsciiReply(strCommandId);
                        if (lBoolResult) break;
                    }
                    else
                    {
                        // Wait for Binary Reply
                        BinaryDataFromLatestReply.Clear();
                        if (WaitForBinaryReplyFromAPD(intExpectedLength))
                        {
                            // Check that the correct amount of data has been received
                            lBoolResult = (BinaryDataFromLatestReply.Count == intExpectedLength);
                        }

                        // Only Exit if expected reply received
                        if (lBoolResult)
                        {
                            break;
                        }
                        else
                        {
                            // Retry
                            CloseComms();
                            _retries++;
                        }
                    }
                }
                else
                {
                    // Retry
                    CloseComms();
                    _retries++;
                }
            }

            // Close Comms
            return lBoolResult;
        }

        /// <summary>
        /// Reset Comms
        /// </summary>
        public void ResetComms()
        {
            // Reset Comms variables
            _strTransmitMessage = string.Empty;
            _strReceivedReply = string.Empty;
            CommsResult = COMMS_RESULT.SUCCESS;
            _boolWaitForByteTimeout = false;
            DataFromLatestReply.Clear();
            BinaryDataFromLatestReply.Clear();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Build Message, ready for sending (excluding CR terminator)
        /// </summary>
        /// <param name="strCommandId">Command ID</param>
        /// <param name="lstAdditionalInfoList">List of Additional Info fields</param>
        /// <param name="bytMessageDestination">Message Destination</param>
        private void BuildMessage(string strCommandId, List<string> lstAdditionalInfoList = null, 
                                  byte bytMessageDestination = MESSAGE_DEFAULT_DESTINATION)
        {
            // Reset Comms
            ResetComms();
            
            // Message always contains Start Marker, Destination and Command ID
            _strTransmitMessage = MESSAGE_START_MARKER + bytMessageDestination.ToString() + strCommandId;
            
            // Add Additional Info, if any
            if (lstAdditionalInfoList != null)
            {
                foreach (string field in lstAdditionalInfoList)
                {
                    var strCommand = field;
                    if (field.Contains(","))
                    {
                        strCommand = _replaceRegex.Replace(field, ".");
                    }
                    _strTransmitMessage += ADDITIONAL_INFO_SEPARATOR + strCommand;
                }
            }

            // Add End Marker
            _strTransmitMessage += MESSAGE_END_MARKER;

            // Add Checksum
            _strTransmitMessage += CalculateMessageChecksum(_strTransmitMessage);
        }

        /// <summary>
        /// Calculate Message Checksum and return as two character string
        /// </summary>
        /// <param name="P_strMessage">Message</param>
        /// <returns>Checksum string</returns>
        private string CalculateMessageChecksum(string P_strMessage)
        {
            int intChecksum = 0;
            var bytStringBytes = Encoding.ASCII.GetBytes(P_strMessage);
            foreach (var bytCharacter in bytStringBytes)
            {
                // XOR all the characters in the string
                intChecksum ^= bytCharacter;
            }

            // Return result as ASCII string
            return intChecksum.ToString("X2");
        }

        /// <summary>
        /// Calculate Binary Data Checksum and return as integer
        /// </summary>
        /// <returns>Checksum string</returns>
        private int CalculateBinaryDataChecksum()
        {
            int L_intChecksum = 0;
            for (int L_intCounter = 0; L_intCounter < (BinaryDataFromLatestReply.Count - 1); L_intCounter++)
            {
                //XOR all the characters in the string
                L_intChecksum = L_intChecksum ^ BinaryDataFromLatestReply[L_intCounter];
            }

            //Return result as integer
            return L_intChecksum;
        }

        /// <summary>
        /// Send a message to APD
        /// </summary>
        /// <returns>True if message sent OK</returns>
        private bool SendMessageToAPD(bool P_boolDoNotLog = false)
        {
            // Clear Last Message Received
            bool boolResult = OpenComms();
            if (CommsResult != COMMS_RESULT.ACCESS_DENIED_BY_ANOTHER_PROCESS)
            {
                if (boolResult)
                {
                    while (boolResult)
                    {
                        try
                        {
                            // Send Message as an array of Bytes
                            byte[] bytStringBytes = Encoding.ASCII.GetBytes(_strTransmitMessage);
                            ComPort.Write(bytStringBytes, 0, bytStringBytes.Length);
                            ComPort.Write(new byte[] { MESSAGE_TERMINATOR }, 0, 1);

                            // Log Message Sent
                            if (!P_boolDoNotLog)
                            {
                                var strLogString = $"{ComPort.PortName} >>> ";
                                if (_retries > 0) strLogString = $"Retry {_retries} >>> ";
                                _logging?.LogInformation(strLogString + HidePassword(_strTransmitMessage));
                            }
                            CommsResult = COMMS_RESULT.IN_PROGRESS;
                            break;
                        }
                        catch (Exception exError)
                        {
                            // Log Exception Error
                            _logging?.LogError("Exception when attempting to send " + HidePassword(_strTransmitMessage) + " on Comms Port",
                                exError.Message);

                            // Don't Retry
                            boolResult = false;
                            CommsResult = COMMS_RESULT.EXCEPTION_ERROR;
                        }
                    }
                }
                else
                {
                    // If Exception Error trying to open Port then don't retry
                    if (CommsResult == COMMS_RESULT.EXCEPTION_ERROR)
                    {
                        _retries = RETRY_ATTEMPTS;
                    }
                }
            }
            return boolResult;
        }

        /// <summary>
        /// Masks sensitive password information in a log message by replacing it with a fixed-length placeholder.
        /// </summary>
        /// <remarks>This method identifies specific patterns in the log message that indicate the
        /// presence of a password and replaces the password with a fixed-length placeholder to prevent sensitive
        /// information from being exposed. The method assumes that the log message follows a predefined format with
        /// specific delimiters and structure.</remarks>
        /// <param name="logMessage">The log message that may contain sensitive password information.</param>
        /// <returns>A modified log message with any detected password information replaced by a fixed-length placeholder. If no
        /// password is detected, the original log message is returned unchanged.</returns>
        private string HidePassword(string logMessage)
        {
            // Check is sending a User
            if (logMessage.Contains(SEND_USER_COMMAND_PART))
            {
                // Split message into parts
                var parts = logMessage.Split(ADDITIONAL_INFO_SEPARATOR);

                // Check there are enough parts to contain a password
                if (parts.Length >= NUMBER_OF_SEND_USER_COMMAND_PARTS)
                {
                    // Replace Audit Device Password (last item) with asterisks of fixed length to hide true length
                    parts[NUMBER_OF_SEND_USER_COMMAND_PARTS - 1] = PASSWORD_REPLACEMENT;

                    // Reconstruct the log message
                    logMessage = string.Join(ADDITIONAL_INFO_SEPARATOR, parts);
                }
            }

            // Check is sending a User
            if (logMessage.Contains(REQUEST_USER_REPLY_PART))
            {
                // Split message into parts
                var parts = logMessage.Split(ADDITIONAL_INFO_SEPARATOR);

                // Check there are enough parts to contain a password
                if (parts.Length >= NUMBER_OF_REQUEST_USER_REPLY_PARTS)
                {
                    // Replace Audit Device Password (last item) with asterisks of fixed length to hide true length
                    parts[NUMBER_OF_REQUEST_USER_REPLY_PARTS - 1] = PASSWORD_REPLACEMENT;

                    // Reconstruct the log message
                    logMessage = string.Join(ADDITIONAL_INFO_SEPARATOR, parts);
                }
            }
            return logMessage;
        }

        /// <summary>
        /// Waits for a reply from the APD (Automated Processing Device) and verifies that the reply corresponds  to the
        /// specified command ID.
        /// </summary>
        /// <remarks>This method waits for a reply from the APD and performs several checks to ensure the
        /// reply is valid: <list type="bullet"> <item><description>Verifies that the reply contains the expected
        /// command ID.</description></item> <item><description>Handles cases where the reply is corrupted based on
        /// predefined conditions.</description></item> <item><description>Retries communication if the reply is
        /// invalid, except for specific NACK (Negative Acknowledgment) codes.</description></item> </list> If the reply
        /// is corrupted intentionally (based on the <c>CommandToCorrupt</c> property), the reply data is modified
        /// accordingly. The method will retry communication in certain failure scenarios, incrementing the retry
        /// count.</remarks>
        /// <param name="strCommandId">The command ID to verify against the reply received from the APD.</param>
        /// <returns><see langword="true"/> if the reply is successfully received and matches the expected command ID; 
        /// otherwise, <see langword="false"/>.</returns>
        private bool AwaitAsciiReply(string strCommandId)
        {
            // Wait for Reply
            if (WaitForReplyFromAPD())
            {
                if (DataFromLatestReply.Count > 0)
                {
                    // Check that the correct command has been ACKed
                    var lBoolResult = (DataFromLatestReply[0] == strCommandId);
                    if (!lBoolResult)
                    {
                        _logging?.LogInformation("Unexpected Command ID in reply received from APD: " + _strReceivedReply,
                                                 "Received = " + DataFromLatestReply[0] +
                                                 " Expected = " + strCommandId, true);
                        CommsResult = COMMS_RESULT.COMMAND_ID_ERROR;
                    }

                    // Remove Command ID from Reply Data
                    DataFromLatestReply.RemoveAt(0);

                    // Check if reply is to be corrupted
                    if (strCommandId == CommandToCorrupt)
                    {
                        // Corrupt reply
                        DataFromLatestReply[CorruptReplyIndex] = CorruptReplyString;
                        CommandToCorrupt = String.Empty;
                        CorruptReplyIndex = 0;
                        CorruptReplyString = String.Empty;
                    }

                    // Only Exit if expected reply received
                    if (lBoolResult)
                    {
                        // Exit from While Loop
                        return true;
                    }
                    else
                    {
                        // Retry
                        CloseComms();
                        _retries++;
                    }
                }
            }
            else
            {
                // Don't retry if NACK Code is Job Already Exists or Invalid UUID or Transducer Saturated or
                // Result Not Available or Offline Certs not enabled
                if (NACKCode != NACK_CODES.JOB_ALREADY_EXISTS &&
                    NACKCode != NACK_CODES.INVALID_UUID &&
                    NACKCode != NACK_CODES.TRANSDUCER_SATURATED &&
                    NACKCode != NACK_CODES.RESULT_NOT_AVAILABLE &&
                    NACKCode != NACK_CODES.OFFLINE_CERTS_NOT_ENABLED)
                {
                    // Retry
                    CloseComms();
                    _retries++;
                }
                else
                {
                    return true;
                }
            }

            // Retry
            return false;
        }

        /// <summary>
        /// Wait For APD reply from APD
        /// </summary>
        /// <returns>True if message sent OK</returns>
        private bool WaitForReplyFromAPD()
        {
            // Go into Wait Loop
            do
            {
                // Wait for next byte
                byte bytReceivedByte = WaitForByte();
                if (bytReceivedByte != 0)
                {
                    if (bytReceivedByte != MESSAGE_TERMINATOR)
                    {
                        // Add received byte to string
                        _strReceivedReply += Encoding.ASCII.GetString(new[] { bytReceivedByte });
                    }
                    else
                    {
                        // Complete reply received
                        ProcessReply();
                    }
                }
            }
            while (CommsResult == COMMS_RESULT.IN_PROGRESS);
            return (CommsResult == COMMS_RESULT.SUCCESS);
        }

        /// <summary>
        /// Wait For Binary APD reply from APD
        /// </summary>
        /// <param name="P_intExpectedLength">Expected Length</param>
        /// <returns>True if message sent OK</returns>
        private bool WaitForBinaryReplyFromAPD(int P_intExpectedLength)
        {
            // Create Timer to handle Timeout
            TimerCallback adrTimerDelegate = WaitForByteTimeout;
            Timer timeout = new Timer(adrTimerDelegate, DBNull.Value, _intTimeout, System.Threading.Timeout.Infinite);
            _boolWaitForByteTimeout = false;

            // Go into Wait Loop
            do
            {
                // Wait for next byte
                if (BinaryDataFromLatestReply.Count < P_intExpectedLength + 1)
                {
                    // Check for Byte present
                    while (ComPort.BytesToRead > 0)
                    {
                        // Assign Byte to return value
                        var bytReceivedByte = (byte)ComPort.ReadByte();

                        // Add received byte to list & to string
                        _strReceivedReply += Encoding.ASCII.GetString(new[] { bytReceivedByte });
                        BinaryDataFromLatestReply.Add(bytReceivedByte);
                    }
                }
                else
                {
                    // Complete reply received
                    ProcessBinaryReply();
                }

                // Test if Timeout
                if (_boolWaitForByteTimeout)
                {
                    _logging?.LogError(
                        $"Binary Reply Timeout: Expected {P_intExpectedLength} bytes for Trace Block. Received so far: {BinaryDataFromLatestReply.Count}");
                }
            }
            while (CommsResult == COMMS_RESULT.IN_PROGRESS);

            // Destroy timer
            timeout.Dispose();
            return (CommsResult == COMMS_RESULT.SUCCESS);
        }

        /// <summary>
        /// Process reply from APD
        /// </summary>
        private void ProcessReply()
        {
            // Check reply contains Start and End Markers
            if (!_strReceivedReply.Contains(MESSAGE_START_MARKER) ||
                !_strReceivedReply.Contains(MESSAGE_END_MARKER))
            {
                // Log incomplete reply
                _logging?.LogWarning("Incomplete reply received from APD: " +
                                     _strReceivedReply);
                CommsResult = COMMS_RESULT.BAD_STRING;
                return;
            }

            // Check Checksum
            string[] replyParts = _strReceivedReply.Split(new string[] { MESSAGE_END_MARKER }, StringSplitOptions.None);
            if (replyParts[1] != CalculateMessageChecksum(replyParts[0] + MESSAGE_END_MARKER))
            {
                // Log bad checksum
                _logging?.LogWarning("Bad checksum in reply received from APD: " + _strReceivedReply, 
                                     "Received = " + replyParts[1] + 
                                     " Calculated = " + CalculateMessageChecksum(replyParts[0] + MESSAGE_END_MARKER));
                CommsResult = COMMS_RESULT.BAD_CHECKSUM;
                return;
            }

            // Remove Message Start Marker and Fixed Destination
            replyParts[0] = replyParts[0].Remove(0, 2);
            replyParts = replyParts[0].Split(new string[] { ADDITIONAL_INFO_SEPARATOR }, StringSplitOptions.None);

            // Check for NACK from APD
            if (replyParts[0] == APD_NACK)
            {
                try
                {
                    // Convert Hex String to Number
                    int L_intNumber = Convert.ToInt32(replyParts[1], 16);
                    if (L_intNumber >= CONVERT_TO_DECIMAL)
                    {
                        L_intNumber -= CONVERT_TO_DECIMAL;
                        L_intNumber += (byte)NACK_CODES.INVALID_NUMBER_OF_SUBGROUPS;
                    }

                    // Extract NACK Code
                    NACKCode = (NACK_CODES)L_intNumber;
                    CommsResult = COMMS_RESULT.NACK_RESPONSE;

                    // Log NACK response (if not Result Not Available)
                    if (NACKCode != NACK_CODES.RESULT_NOT_AVAILABLE)
                    {
                        _logging?.LogWarning("APD has responded with NACK. Code: " + NACKCode);
                    }
                }
                catch (Exception exError)
                {
                    // Log Exception Error
                    _logging?.LogError("Exception when attempting to extract NACK Code from " +
                                       replyParts[1], exError.Message);
                    CommsResult = COMMS_RESULT.UNKNOWN_ERROR;
                }
            }
            else
            {
                // Check for ACK from APD
                if (replyParts[0] == APD_ACK)
                {
                    // APD has responded with ACK
                    CommsResult = COMMS_RESULT.SUCCESS;

                    // Log Reply received
                    if (!_doNotLog)
                    {
                        _logging?.LogInformation($"{ComPort.PortName} <<< " + HidePassword(_strReceivedReply));
                    }

                    // Save any Data in the reply (skipping ACK)
                    for (int L_intCounter = 1; L_intCounter < replyParts.Length; L_intCounter++)
                    {
                        DataFromLatestReply.Add(replyParts[L_intCounter]);
                    }
                }
                else
                {
                    // Log unexpected response
                    _logging?.LogWarning("APD has responded with unexpected reply: " + HidePassword(_strReceivedReply));
                    CommsResult = COMMS_RESULT.UNKNOWN_ERROR;
                }
            }
        }

        /// <summary>
        /// Process binary reply from APD
        /// </summary>
        private void ProcessBinaryReply()
        {
            // Check if reply contains Start and End Markers
            try
            {
                if ((_strReceivedReply[0].ToString() == MESSAGE_START_MARKER) &&
                    _strReceivedReply.Contains(APD_NACK) &&
                    _strReceivedReply.Contains(MESSAGE_END_MARKER))
                {
                    // Remove Message Start Marker and Fixed Destination
                    string[] replyParts = _strReceivedReply.Split(new string[] { MESSAGE_END_MARKER }, StringSplitOptions.None);
                    replyParts[0] = replyParts[0].Remove(0, 2);
                    replyParts = replyParts[0].Split(new string[] { ADDITIONAL_INFO_SEPARATOR }, StringSplitOptions.None);

                    // Check for NACK from APD
                    if (replyParts[0] == APD_NACK)
                    {
                        try
                        {
                            // Extract NACK Code
                            NACKCode = (NACK_CODES)Convert.ToByte(replyParts[1]);
                            CommsResult = COMMS_RESULT.NACK_RESPONSE;
                            _logging?.LogWarning("APD has responded with NACK. Code: " + NACKCode);
                        }
                        catch (Exception exError)
                        {
                            //Log Exception Error
                            _logging?.LogError("Exception when attempting to extract NACK Code from " +
                                               replyParts[1], exError.Message);
                            CommsResult = COMMS_RESULT.UNKNOWN_ERROR;
                        }
                    }
                    return;
                }
            }
            catch (Exception exError)
            {
                // Log Exception
                _logging?.LogError($"ProcessBinaryReply: Exception processing _strReceivedReply: '{_strReceivedReply}' Length: {_strReceivedReply.Length}",
                    exError.Message, true);
            }

            try
            {
                // Check Checksum
                if (BinaryDataFromLatestReply.Count > 0)
                {
                    if (BinaryDataFromLatestReply[BinaryDataFromLatestReply.Count - 1] != CalculateBinaryDataChecksum())
                    {
                        // Log Bad checksum
                        _logging?.LogWarning("Bad checksum in reply received from APD: " + 
                            "Received " + (BinaryDataFromLatestReply.Count - 1).ToString() + " bytes. Checksum received = " +
                            BinaryDataFromLatestReply[BinaryDataFromLatestReply.Count - 1].ToString("X2") +
                            " Calculated = " + CalculateBinaryDataChecksum().ToString("X2"));
                        CommsResult = COMMS_RESULT.BAD_CHECKSUM;
                        return;
                    }

                    // APD has responded with just binary data
                    CommsResult = COMMS_RESULT.SUCCESS;

                    // Log Reply received
                    _logging?.LogInformation($"{ComPort.PortName} <<< Binary Reply: {BinaryDataFromLatestReply.Count - 1} bytes received.");

                    // Remove Checksum Byte
                    BinaryDataFromLatestReply.RemoveAt(BinaryDataFromLatestReply.Count - 1);
                }
                else
                {
                    _logging?.LogInformation($"{ComPort.PortName} <<< No Binary Reply received.");
                }
            }
            catch (Exception exError)
            {
                // Log Exception
                _logging?.LogError($"ProcessBinaryReply: Exception processing BinaryDataFromLatestReply. Count: {BinaryDataFromLatestReply.Count}",
                    exError.Message);
            }
        }

        /// <summary>
        /// Wait for byte from Device 
        /// </summary>
        /// <returns>Byte received or Null </returns>
        private byte WaitForByte()
        {
            // Before creating timer, check to see if Byte already present
            byte bytWaitForByte = 0;
            if (ByteReceived(ref bytWaitForByte)) return bytWaitForByte;

            // Create Timer to handle Timeout
            TimerCallback adrTimerDelegate = WaitForByteTimeout;
            Timer timeout = new Timer(adrTimerDelegate, DBNull.Value, _intTimeout, System.Threading.Timeout.Infinite);

            // Initialise Return value
            bytWaitForByte = 0;
            _boolWaitForByteTimeout = false;

            // Loop until Byte received or Timeout
            while (!_boolWaitForByteTimeout)
            {
                // Allow other events to occur
                Thread.Sleep(0);

                // Check for Byte present
                if (ByteReceived(ref bytWaitForByte)) break;
            }

            // Destroy timer
            timeout.Dispose();
            return bytWaitForByte;
        }

        /// <summary>
        ///  Wait For Byte Timeout
        ///  Timer delegate routine for Wait For Idle Timer     
        /// </summary>
        /// <param name="objStateInfo">State Info</param>
        private void WaitForByteTimeout(object objStateInfo)
        {
            // Set Timeout flag
            _boolWaitForByteTimeout = true;
            CommsResult = COMMS_RESULT.REPLY_TIMEOUT;
            _logging?.LogWarning("Timeout occurred awaiting reply from APD on Comms Port " +
                                 ComPort.PortName);
            try
            {
                // Discard Input and Output buffers, if COM Port still open
                if (IsCommsOpen())
                {
                    ComPort.DiscardInBuffer();
                    ComPort.DiscardOutBuffer();
                }
            }
            catch (Exception exError)
            {
                // Log Exception Error
                _logging?.LogError("Exception when attempting to discard Com Port buffers. Exception: {Message}", exError.Message);
            }
        }

        /// <summary>
        /// Check if Byte received
        /// </summary>
        /// <param name="bytByteReceived">Buffer for received Byte</param>
        /// <returns>True if Byte received </returns>
        private bool ByteReceived(ref byte bytByteReceived)
        {
            // Initialise Return value
            bool boolByteReceived = false;

            // Check for Byte present
            try
            {
                if (ComPort.BytesToRead > 0)
                {
                    // Assign Byte to return value
                    bytByteReceived = (byte)ComPort.ReadByte();
                    boolByteReceived = true;
                }
            }
            catch
            {
                bytByteReceived = 0;
                boolByteReceived = false;
            }
            return boolByteReceived;
        }

        /// <summary>
        /// Is Comms Open  
        /// </summary>
        /// <returns>TRUE if Comms Channel is open </returns>
        private bool IsCommsOpen()
        {
            try
            {
                return ComPort.IsOpen;
            }
            catch (Exception exError)
            {
                // Log Exception Error
                _logging?.LogError("Exception when attempting to check Comms Port IsOpen. Exception: {Message}", exError.Message);
                return IsOpenExceptionReturn;
            }
        }

        /// <summary>
        /// Open Comms Channel
        /// </summary>
        /// <returns>TRUE if Comms Channel opened OK</returns>
        private bool OpenComms(bool boolForceClose = false)
        {
            // Close Port if not the same as the Connected APD Com Port
            if (ComPort != null)
            {
                if (ComPort.PortName != ComPortName)
                {
                    ComPort.Close();
                    _logging?.LogInformation($"(Old: {ComPort.PortName} New: {ComPortName}) Comms Port {ComPort.PortName} closed");
                }
            }

            // Check Com Port already open
            bool boolResult = IsCommsOpen();
            if (!boolResult)
            {
                try
                {
                    // Setup and Open Comms Port
                    ComPort.PortName = ComPortName;
                    ComPort.BaudRate = BaudRate;
                    ComPort.Open();

                    // Check that COM port is now open
                    if (IsCommsOpen())
                    {
                        // COM Port is open
                        boolResult = true;
                    }
                }
                catch (Exception exError)
                {
                    // Log Exception Error
                    if ((uint)exError.HResult == ACCESS_DENIED)
                    {
                        _logging?.LogWarning($"Access denied to {ComPort.PortName}, probably by another program or process. Check what's running with Task Manager.");
                        CommsResult = COMMS_RESULT.ACCESS_DENIED_BY_ANOTHER_PROCESS;
                        return false;
                    }
                    else
                    {
                        _logging?.LogError("Exception when attempting to open Comms Port. Exception: {Message}", exError.Message);
                        CommsResult = COMMS_RESULT.EXCEPTION_ERROR;
                        return false;
                    }
                }
            }

            try
            {
                // Discard Input and Output buffers
                ComPort.DiscardInBuffer();
                ComPort.DiscardOutBuffer();
            }
            catch (Exception exError)
            {
                // Log Exception Error
                _logging?.LogError("Exception when attempting to open Comms Port. Exception: {Message}", exError.Message);
            }
            return boolResult;
        }

        /// <summary>
        /// Close Comms Channel
        /// </summary>
        /// <returns>TRUE if Comms Channel closed OK</returns>
        public bool CloseComms()
        {
            // Check Com Port still open
            bool boolResult = !IsCommsOpen();
            if (!boolResult)
            {
                try
                {
                    // Close Comms Port
                    ComPort.Close();
                    _logging?.LogInformation($"Comms Port {ComPort.PortName} closed");

                    // COM Port is closed
                    boolResult = true;
                }
                catch (Exception exError)
                {
                    // Log Exception Error
                    _logging?.LogError("Exception when attempting to close Comms Port. Exception: {Message}", exError.Message);
                    CommsResult = COMMS_RESULT.EXCEPTION_ERROR;
                }
            }
            return boolResult;
        }
        #endregion
    }
}