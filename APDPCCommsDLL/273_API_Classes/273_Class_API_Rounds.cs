#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>API Job Functions</DESCRIPTION>
//<COPYRIGHT file = "273_Class_API_Jobs.cs" >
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
        private const string CLEAR_ALL_ROUNDS_COMMAND_ID = "640";
        private const string CLEAR_SPECIFIC_ROUND_COMMAND_ID = "641";
        private const string SEND_ROUND_HEADER_COMMAND_ID = "642";
        private const string SEND_ROUND_JOB_COMMAND_ID = "643";
        private const string REQUEST_ROUND_HEADER_COMMAND_ID = "644";
        private const string REQUEST_ROUND_JOB_COMMAND_ID = "645";
        private const string REQUEST_ROUND_LIST_COMMAND_ID = "646";
        private const string CLEAR_ROUND_RESULTS_COMMAND_ID = "647";
        private const string REQUEST_NUMBER_OF_ROUNDS_PRESENT_COMMAND_ID = "648";

        private const byte GET_ROUNDS_LIST_LIMIT = 20;
        private const byte GET_ROUND_JOBS_LIST_LIMIT = 20;
        #endregion

        #region Public Methods
        /// <summary>
        /// Send Delete All Rounds Command
        /// </summary>
        /// <returns>True if successful</returns>
        public bool Command_Clear_All_Rounds()
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Send Delete All Rounds
            bool L_boolMessageSentOK = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_ALL_ROUNDS_COMMAND_ID));
            if (L_boolMessageSentOK)
            {
                // Send Delete All Jobs
                L_boolMessageSentOK = Command_Clear_All_Jobs();
            }

            // Return result of Comms Operation
            return L_boolMessageSentOK;
        }

        /// <summary>
        /// Send Delete Round List Command (Rounds Only)
        /// </summary>
        /// <param name="pLstApdRoundUuiDs">List of Round UUIDs for the Rounds to be deleted</param>
        /// <returns>True if successful</returns>
        public bool Command_Clear_List_Of_Rounds_Only(List<string> pLstApdRoundUuiDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;
            bool lBoolSuccess = true;

            // Create List of Parameters
            List<string> L_lstClearRoundParameterList = new List<string>();
            using (IEnumerator<string> L_lstRoundUUIDs = pLstApdRoundUuiDs.GetEnumerator())
            {
                // Loop through Round UUIDs
                while (L_lstRoundUUIDs.MoveNext() && lBoolSuccess)
                {
                    // Add Round UUID to message parameter list
                    L_lstClearRoundParameterList.Clear();
                    L_lstClearRoundParameterList.Add(L_lstRoundUUIDs.Current);

                    // Send Delete Round Message
                    lBoolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_SPECIFIC_ROUND_COMMAND_ID, L_lstClearRoundParameterList));
                }
            }

            // Return result of Comms Operation
            return lBoolSuccess;
        }

        /// <summary>
        /// Send Delete Round List Command
        /// </summary>
        /// <param name="P_lstAPDRoundUUIDs">List of Round UUIDs for the Rounds to be deleted</param>
        /// <returns>True if successful</returns>
        public bool Command_Clear_List_Of_Rounds(List<string> P_lstAPDRoundUUIDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;
            bool L_boolSuccess = true;

            // Create List of Parameters
            List<string> L_lstClearRoundParameterList = new List<string>();
            int L_intRoundCount = P_lstAPDRoundUUIDs.Count;
            using (IEnumerator<string> L_lstRoundUUIDs = P_lstAPDRoundUUIDs.GetEnumerator())
            {
                // Loop through Round UUIDs
                while (L_lstRoundUUIDs.MoveNext() && L_boolSuccess)
                {
                    // Get list of Jobs within the Round
                    string L_strRoundUUID = L_lstRoundUUIDs.Current;
                    List<string> L_lstRoundJobUUIDsList = new List<string>();
                    L_boolSuccess = Command_Request_Round_Job_List(L_strRoundUUID, ref L_lstRoundJobUUIDsList);
                    if (!L_boolSuccess) return L_boolSuccess;

                    // Delete all the Jobs that are in the Round
                    if (L_lstRoundJobUUIDsList.Count > 0)
                    {
                        L_boolSuccess = Command_Clear_List_Of_Jobs(L_lstRoundJobUUIDsList);
                        if (!L_boolSuccess) return L_boolSuccess;
                    }

                    // Add Round UUID to message parameter list
                    L_lstClearRoundParameterList.Clear();
                    L_lstClearRoundParameterList.Add(L_lstRoundUUIDs.Current);
                    
                    // Send Delete Round Message
                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_SPECIFIC_ROUND_COMMAND_ID, L_lstClearRoundParameterList));
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Send Round command to APD
        /// </summary>
        /// <param name="P_udtAPDRound">APD Round</param>
        /// <param name="P_lstRoundJobs">APD Jobs List for Round</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Send_Round(APDRound P_udtAPDRound, List<APDJob> P_lstRoundJobs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Send Header
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_ROUND_HEADER_COMMAND_ID, P_udtAPDRound.GetDetails()));
            if (L_boolSuccess)
            {
                // Send Job and Round Job
                int L_intJobIndex = 0;
                List<string> L_lstSendRoundJobListParameterList = new List<string>();
                foreach (APDJob L_udtAPDJob in P_lstRoundJobs)
                {
                    // Send Job
                    L_boolSuccess = Command_Send_Job(L_udtAPDJob);
                    if (!L_boolSuccess)
                    {
                        // Only break if NACK is not 'Already Exists'
                        if (NACKCode != APDCommsProtocol.NACK_CODES.JOB_ALREADY_EXISTS) break;
                    }

                    // Send Round Job
                    L_lstSendRoundJobListParameterList.Clear();
                    L_lstSendRoundJobListParameterList.Add(P_udtAPDRound.UUID);
                    L_lstSendRoundJobListParameterList.Add(L_intJobIndex.ToString());
                    L_lstSendRoundJobListParameterList.Add(L_udtAPDJob.UUID);
                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_ROUND_JOB_COMMAND_ID, 
                                                     L_lstSendRoundJobListParameterList));
                    if (!L_boolSuccess) break;

                    // Increment Index
                    L_intJobIndex++;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Add Job to Round in APD
        /// </summary>
        /// <param name="P_udtAPDRound">APD Round</param>
        /// <param name="P_udtRoundJob">APD Job</param>
        /// <param name="index">Index</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Add_Job_To_Round(APDRound P_udtAPDRound, APDJob P_udtRoundJob, int index)
        {
            // Add Round Job
            List<string> jobListParameterList = new List<string>();
            jobListParameterList.Clear();
            jobListParameterList.Add(P_udtAPDRound.UUID);
            jobListParameterList.Add(index.ToString());
            jobListParameterList.Add(P_udtRoundJob.UUID);
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_ROUND_JOB_COMMAND_ID,
                                                  jobListParameterList));

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Get Number Of Rounds Present Command
        /// </summary>
        /// <param name="P_intNumberOfRoundsPresent">Number Of Rounds Present</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Number_Of_Rounds_Present(ref int P_intNumberOfRoundsPresent)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise return Parameter
            P_intNumberOfRoundsPresent = 0;

            // Send Set Maximum Number of Subgroups
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_NUMBER_OF_ROUNDS_PRESENT_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any value returned
                try
                {
                    // Get Number Of Rounds Present
                    P_intNumberOfRoundsPresent = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                }
                catch (Exception L_exError)
                {
                    // Log Exception Error
                    string L_strListEntries = _apdComms.DataFromLatestReply[0];
                    Logging?.LogError("Exception when attempting to extract Number Of Rounds Present from " + L_strListEntries, L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Round Job List command to APD
        /// </summary>
        /// <param name="P_strRoundUUID">UUID of Round in APD</param>
        /// <param name="P_lstRoundJobUUIDsList">List of Job UUIDs of Round in APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Round_Job_List(string P_strRoundUUID, ref List<string> P_lstRoundJobUUIDsList)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // First get the Total Number of Jobs in the Round on the APD device
            int L_intTotalNumberOfRoundJobs = 0;
            int L_intTotalNumberOfUUIDsReceived = 0;
            P_lstRoundJobUUIDsList.Clear();
            APDRound L_udtAPDRound = new APDRound(_loggingFactory?.CreateLogger<APDRound>());
            List<string> L_lstGetRoundJobListParameterList = new List<string>();
            bool L_boolSuccess = Command_Request_Round(P_strRoundUUID, ref L_udtAPDRound);
            if (!L_boolSuccess) return false;
            L_intTotalNumberOfRoundJobs = L_udtAPDRound.NumberOfJobs;

            // Loop Through to Get the List of Jobs UUIDs in the Round
            if (L_boolSuccess && L_intTotalNumberOfRoundJobs > 0)
            {
                // Send Requests to get all the UUIDs 
                while ((L_intTotalNumberOfUUIDsReceived < L_intTotalNumberOfRoundJobs) && L_boolSuccess)
                {
                    // Perform Comms Operation
                    L_lstGetRoundJobListParameterList.Clear();
                    L_lstGetRoundJobListParameterList.Add(P_strRoundUUID);
                    L_lstGetRoundJobListParameterList.Add((L_intTotalNumberOfUUIDsReceived + 1).ToString());
                    L_lstGetRoundJobListParameterList.Add(GET_ROUND_JOBS_LIST_LIMIT.ToString());
                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_ROUND_JOB_COMMAND_ID, L_lstGetRoundJobListParameterList));
                    if (L_boolSuccess)
                    {
                        // Check if any Rounds UUIDs returned
                        try
                        {
                            int L_intRoundJobCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                            L_intTotalNumberOfUUIDsReceived += L_intRoundJobCount;
                            if (L_intRoundJobCount > 0)
                            {
                                // Copy UUIDs (excluding blanks) to prevent list being overwritten by next reply
                                using (IEnumerator<string> L_lstRoundJobUUIDs = _apdComms.DataFromLatestReply.GetEnumerator())
                                {
                                    // Ignore Round Job Count
                                    L_lstRoundJobUUIDs.MoveNext();

                                    // Loop through UUIDs in reply
                                    while (L_lstRoundJobUUIDs.MoveNext())
                                    {
                                        string L_udtRoundUUID = L_lstRoundJobUUIDs.Current;
                                        if (L_udtRoundUUID.Trim() != String.Empty) P_lstRoundJobUUIDsList.Add(L_udtRoundUUID);
                                    }
                                }
                            }
                            else
                            {
                                // Assume Jobs have already been deleted
                                Logging?.LogError("No Jobs UUIDs for Round from APD when some were expected");
                                P_lstRoundJobUUIDsList.Clear();
                                L_boolSuccess = true;
                                break;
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
                            Logging?.LogError("Exception when attempting to extract Round UUIDs from " + L_strListEntries, L_exError.Message);
                            L_boolSuccess = false;
                        }
                    }
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Round List command to APD
        /// </summary>
        /// <param name="P_lstRoundUUIDs">List of UUIDS received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Round_List(ref List<string> P_lstRoundUUIDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise list of UUIDs
            if (P_lstRoundUUIDs == null) P_lstRoundUUIDs = new List<string>();
            P_lstRoundUUIDs.Clear();

            // First get the Total Number of Rounds on the APD device
            int L_intTotalNumberOfRounds = 0;
            int L_intTotalNumberOfUUIDsReceived = 0;
            List<string> L_lstGetRoundListParameterList = new List<string>();
            bool L_boolSuccess = Command_Request_Number_Of_Rounds_Present(ref L_intTotalNumberOfRounds);
            if (L_boolSuccess && L_intTotalNumberOfRounds > 0)
            {
                // Send Requests to get all the UUIDs 
                while ((L_intTotalNumberOfUUIDsReceived < L_intTotalNumberOfRounds) && L_boolSuccess)
                {
                    // Perform Comms Operation
                    L_lstGetRoundListParameterList.Clear();
                    L_lstGetRoundListParameterList.Add((L_intTotalNumberOfUUIDsReceived + 1).ToString());
                    L_lstGetRoundListParameterList.Add(GET_ROUNDS_LIST_LIMIT.ToString());
                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_ROUND_LIST_COMMAND_ID, L_lstGetRoundListParameterList));
                    if (L_boolSuccess)
                    {
                        // Check if any Rounds UUIDs returned
                        try
                        {
                            int L_intRoundCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                            L_intTotalNumberOfUUIDsReceived += L_intRoundCount;
                            if (L_intRoundCount > 0)
                            {
                                // Copy UUIDs (excluding blanks) to prevent list being overwritten by next reply
                                using (IEnumerator<string> L_lstRoundUUIDs = _apdComms.DataFromLatestReply.GetEnumerator())
                                {
                                    // Ignore Round Count
                                    L_lstRoundUUIDs.MoveNext();

                                    // Loop through UUIDs in reply
                                    while (L_lstRoundUUIDs.MoveNext())
                                    {
                                        string L_udtRoundUUID = L_lstRoundUUIDs.Current;
                                        if (L_udtRoundUUID.Trim() != String.Empty) P_lstRoundUUIDs.Add(L_udtRoundUUID);
                                    }
                                }
                            }
                            else
                            {
                                // No more UUIDs to receive
                                Logging?.LogInformation($"No more jobs on connected device. Total Number of Jobs = {L_intTotalNumberOfRounds}, Number of UUIDs received = {L_intTotalNumberOfUUIDsReceived}");
                                L_intTotalNumberOfRounds = L_intTotalNumberOfUUIDsReceived;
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
                            Logging?.LogError("Exception when attempting to extract Round UUIDs from " + L_strListEntries, L_exError.Message);
                            L_boolSuccess = false;
                        }
                    }
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Round command to APD
        /// </summary>
        /// <param name="P_strRoundUUID">Round UUID</param>
        /// <param name="P_udtAPDRound">APD Round</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Round(string P_strRoundUUID, ref APDRound P_udtAPDRound)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Round
            P_udtAPDRound = new APDRound(_loggingFactory?.CreateLogger<APDRound>());

            // Add specific Round UUID
            List<string> L_lstRoundUUID = new List<string>();
            L_lstRoundUUID.Add(P_strRoundUUID);

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_ROUND_HEADER_COMMAND_ID, L_lstRoundUUID));
            if (L_boolSuccess)
            {
                // Check if any Round Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Round Details received
                    P_udtAPDRound.UUID = P_strRoundUUID;
                    P_udtAPDRound.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Clear Round Results command to APD
        /// </summary>
        /// <param name="P_strRoundUUID">Round UUID</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Clear_Round_Results(string P_strRoundUUID)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Add Round UUID
            List<string> L_strRoundUUID = new List<string>
            {
                P_strRoundUUID
            };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_ROUND_RESULTS_COMMAND_ID, L_strRoundUUID));

            // Return result of Comms Operation
            return L_boolSuccess;
        }
        #endregion
    }
}
