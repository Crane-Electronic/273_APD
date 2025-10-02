#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>API User Functions</DESCRIPTION>
//<COPYRIGHT file = "273_Class_API_Users.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace APDPCCommsDLL
{
    public partial class APDPCCommsConnectDLL
    {
        #region Constants
        private const string CLEAR_ALL_USERS_COMMAND_ID = "600";
        private const string SEND_USER_COMMAND_ID = "601";
        private const string REQUEST_USER_LIST_COMMAND_ID = "602";
        private const string REQUEST_USER_DETAILS_COMMAND_ID = "603";
        #endregion

        #region Public Methods
        /// <summary>
        /// Send Clear Users command to APD
        /// </summary>
        /// <param name="P_strUserUUID">User UUID if only clearing one User</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Clear_Users(string P_strUserUUID = "")
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Add specific User UUID if any
            List<string> L_strUserUUID = null;
            L_strUserUUID = new List<string>();
            if (P_strUserUUID != string.Empty)
            {
                L_strUserUUID.Add("0");
                L_strUserUUID.Add(P_strUserUUID);
            }
            else
            {
                L_strUserUUID.Add("1");
                L_strUserUUID.Add("");
            }

            // Return result of Comms Operation
            return (UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_ALL_USERS_COMMAND_ID, L_strUserUUID)));
        }

        /// <summary>
        /// Send Send User command to APD
        /// </summary>
        /// <param name="P_udtAPDUser">APD User</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Send_User(APDUser P_udtAPDUser)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Return result of Comms Operation
            return (UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_USER_COMMAND_ID, P_udtAPDUser.GetDetails())));
        }

        /// <summary>
        /// Send Request User List command to APD
        /// </summary>
        /// <param name="P_lstUserUUIDs">List of UUIDs received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_User_List(ref List<string> P_lstUserUUIDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise list of UUIDs
            if (P_lstUserUUIDs == null) P_lstUserUUIDs = new List<string>();
            P_lstUserUUIDs.Clear();

            // Perform Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_USER_LIST_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any Users UUIDs returned
                try
                {
                    int L_intUserCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                    if (L_intUserCount > 0)
                    {
                        // Get list of UUIDs received
                        P_lstUserUUIDs.Clear();

                        // Copy UUIDs (excluding blanks) to prevent list being overwritten by next reply
                        using (IEnumerator<string> L_lstUserUUIDs = _apdComms.DataFromLatestReply.GetEnumerator())
                        {
                            while (L_lstUserUUIDs.MoveNext())
                            {
                                string L_udtUserUUID = L_lstUserUUIDs.Current;
                                if (L_udtUserUUID != String.Empty) P_lstUserUUIDs.Add(L_udtUserUUID);
                            }
                        }

                        // Remove User Count
                        P_lstUserUUIDs.RemoveAt(0);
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
                    Logging?.LogError("Exception when attempting to extract User UUIDs from " + L_strListEntries, L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request User Details command to APD
        /// </summary>
        /// <param name="P_strUserUUID">User UUID</param>
        /// <param name="P_udtAPDUser">User Details received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_User_Details(string P_strUserUUID, ref APDUser P_udtAPDUser)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD User
            P_udtAPDUser = new APDUser(_loggingFactory?.CreateLogger<APDUser>());

            // Add specific User UUID
            List<string> L_strUserUUID = new List<string> { P_strUserUUID };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_USER_DETAILS_COMMAND_ID, L_strUserUUID));
            if (L_boolSuccess)
            {
                // Check if any User Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get User Details received
                    P_udtAPDUser.UUID = P_strUserUUID;
                    P_udtAPDUser.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }
        #endregion
    }
}
