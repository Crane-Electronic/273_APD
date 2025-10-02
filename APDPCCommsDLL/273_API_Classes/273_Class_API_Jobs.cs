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
        private const string CLEAR_JOBS_COMMAND_ID = "610";
        private const int CLEAR_JOBS_TIMEOUT = 5000;
        private const string SEND_MAXIMUM_NUMBER_OF_SUBGROUPS_COMMAND_ID = "611";
        private const string REQUEST_MEMORY_LIMITATIONS_COMMAND_ID = "612";
        private const string SEND_JOB_HEADER_COMMAND_ID = "613";
        private const string SEND_JOB_PARAMETERS_COMMAND_ID = "614";
        private const string SEND_JOB_TRANSDUCER_COMMAND_ID = "615";
        private const string REQUEST_NUMBER_OF_JOBS_PRESENT_COMMAND_ID = "616";
        private const string REQUEST_JOB_LIST_COMMAND_ID = "617";
        private const string REQUEST_JOB_HEADER_COMMAND_ID = "618";
        private const string REQUEST_JOB_PARAMETERS_COMMAND_ID = "619";
        private const string REQUEST_JOB_TRANSDUCER_COMMAND_ID = "620";
        private const string REQUEST_JOB_RESULTS_COUNT_COMMAND_ID = "621";
        private const string REQUEST_JOB_RESULT_COMMAND_ID = "622";
        private const string CLEAR_JOB_RESULTS_COMMAND_ID = "623";
        private const string REQUEST_JOB_COMMENTS_COMMAND_ID = "624";
        private const string CLEAR_LATEST_JOB_RESULT_COMMAND_ID = "672";

        private const byte DELETE_JOBS_LIST_LIMIT = 20;
        private const byte GET_JOBS_LIST_LIMIT = 20;
        #endregion

        #region Public Methods
        /// <summary>
        /// Send Delete All Jobs Command
        /// </summary>
        /// <returns>True if successful</returns>
        public bool Command_Clear_All_Jobs()
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Create List of Parameters (only one in this case)
            List<string> L_lstClearAllJobsParameterList = new List<string>();
            L_lstClearAllJobsParameterList.Add("0");

            // Send Header
            bool L_boolMessageSentOK = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_JOBS_COMMAND_ID, L_lstClearAllJobsParameterList));

            // Return result of Comms Operation
            return L_boolMessageSentOK;
        }

        /// <summary>
        /// Send Delete Job List Command
        /// </summary>
        /// <param name="P_lstAPDJobUUIDs">List of Job UUIDs for the Jobs to be deleted</param>
        /// <returns>True if successful</returns>
        public bool Command_Clear_List_Of_Jobs(List<string> P_lstAPDJobUUIDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;
            bool L_boolSuccess = true;
            Logging?.LogInformation("Command_Clear_List_Of_Jobs: Total number of Jobs to clear: " + P_lstAPDJobUUIDs.Count);

            // Create List of Parameters
            List<string> L_lstClearJobsParameterList = new List<string>();
            int L_intJobCount = P_lstAPDJobUUIDs.Count;
            byte L_bytMessageJobCount = 0;
            using (IEnumerator<string> L_lstJobUUIDs = P_lstAPDJobUUIDs.GetEnumerator())
            {
                // Loop through Job UUIDs
                while (L_lstJobUUIDs.MoveNext() && L_boolSuccess)
                {
                    // Check if starting a message
                    if (L_bytMessageJobCount == 0)
                    {
                        // Begin construction of message
                        L_lstClearJobsParameterList.Clear();
                        if (L_intJobCount >= DELETE_JOBS_LIST_LIMIT)
                        {
                            // Maximum number of UUIDs allowed
                            L_lstClearJobsParameterList.Add(DELETE_JOBS_LIST_LIMIT.ToString());
                            L_intJobCount -= DELETE_JOBS_LIST_LIMIT;
                            Logging?.LogInformation("Command_Clear_List_Of_Jobs: Number of Jobs being cleared: " + DELETE_JOBS_LIST_LIMIT);
                            Logging?.LogInformation("Command_Clear_List_Of_Jobs: Number of Jobs left to clear: " + L_intJobCount);
                        }
                        else
                        {
                            // Remaining number of UUIDs
                            L_lstClearJobsParameterList.Add(L_intJobCount.ToString());
                            Logging?.LogInformation("Command_Clear_List_Of_Jobs: Number of Jobs being cleared: " + L_intJobCount);
                            L_intJobCount = 0;
                        }
                    }

                    // Add Job UUID to message parameter list
                    string L_strJobUUID = L_lstJobUUIDs.Current;
                    L_lstClearJobsParameterList.Add(L_lstJobUUIDs.Current);
                    L_bytMessageJobCount++;
                    if (L_bytMessageJobCount >= DELETE_JOBS_LIST_LIMIT)
                    {
                        // Send Delete Jobs Message 
                        L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_JOBS_COMMAND_ID, L_lstClearJobsParameterList, CLEAR_JOBS_TIMEOUT));
                        L_bytMessageJobCount = 0;
                        Logging?.LogInformation("Command_Clear_List_Of_Jobs: Result of Jobs Clear: " + _apdComms.CommsResult.ToString());
                    }
                }
            }

            // Send list of any remaining Job UUIDs
            if (L_bytMessageJobCount > 0 && L_boolSuccess)
            {
                L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(CLEAR_JOBS_COMMAND_ID, L_lstClearJobsParameterList, CLEAR_JOBS_TIMEOUT));
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Set Maximum Number of Subgroups Command
        /// </summary>
        /// <param name="P_intMaximumSubgroups">Maximum Number of Subgroups</param>
        /// <returns>True if successful</returns>
        public bool Command_Set_Maximum_Subgroups(int P_intMaximumSubgroups)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Create List of Parameters (only one in this case)
            List<string> L_lstSetMaximumSubgroupsParameterList = new List<string>();
            L_lstSetMaximumSubgroupsParameterList.Add(P_intMaximumSubgroups.ToString());

            // Return result of Comms Operation
            return UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_MAXIMUM_NUMBER_OF_SUBGROUPS_COMMAND_ID, L_lstSetMaximumSubgroupsParameterList));
        }

        /// <summary>
        /// Send Get Memory Limitations Command
        /// </summary>
        /// <param name="P_intMaximumSubgroups">Maximum Number of Subgroups</param>
        /// <param name="P_intMaximumJobs">Maximum Number of Jobs</param>
        /// <param name="P_intMaximumResults">Maximum Number of Results</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Memory_Limitations(ref int P_intMaximumSubgroups, ref int P_intMaximumJobs, ref int P_intMaximumResults)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise return Parameter
            P_intMaximumSubgroups = 0;
            P_intMaximumJobs = 0;
            P_intMaximumResults = 0;

            // Send Set Maximum Number of Subgroups
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_MEMORY_LIMITATIONS_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any value returned
                try
                {
                    // Get Maximum Number of Subgroups, Jobs & Results
                    P_intMaximumSubgroups = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                    P_intMaximumJobs = Convert.ToInt16(_apdComms.DataFromLatestReply[1]);
                    P_intMaximumResults = Convert.ToInt16(_apdComms.DataFromLatestReply[2]);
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
                    Logging?.LogError("Exception when attempting to extract Maximum Number of Subgroups from " + L_strListEntries, L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Get Memory Availability Command
        /// </summary>
        /// <param name="P_intMaximumSubgroups">Maximum Number of Subgroups</param>
        /// <param name="P_intAvailableJobs">Number of Jobs Available</param>
        /// <param name="P_intAvailableResults">Number of Results Available</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Memory_Availability(ref int P_intMaximumSubgroups, ref int P_intAvailableJobs, ref int P_intAvailableResults)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise return Parameter
            P_intMaximumSubgroups = 0;
            P_intAvailableJobs = 0;
            P_intAvailableResults = 0;

            // Send Set Maximum Number of Subgroups
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_MEMORY_LIMITATIONS_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any value returned
                try
                {
                    // Get Maximum Number of Subgroups and Number Jobs & Results Available
                    P_intMaximumSubgroups = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                    P_intAvailableJobs = Convert.ToInt16(_apdComms.DataFromLatestReply[3]);
                    P_intAvailableResults = Convert.ToInt16(_apdComms.DataFromLatestReply[4]);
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
                    Logging?.LogError("Exception when attempting to extract Maximum Number of Subgroups from " + L_strListEntries, L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Send Job command to APD
        /// </summary>
        /// <param name="P_udtAPDJob">APD Job</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Send_Job(APDJob P_udtAPDJob)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;
            if (P_udtAPDJob.TransducerSpan != 0 || P_udtAPDJob.AdapterSelectionMode != APDJobTransducer.ADAPTER_SELECTION_MODE.NONE) 
            {
                // Send Transducer Details if required
                P_udtAPDJob.Parameters.TransducerDetailsPresent = APDJobParameters.TRANSDUCER_DETAILS.PRESENT;
            }

            // Send Header
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_JOB_HEADER_COMMAND_ID, P_udtAPDJob.Header.GetDetails()));
            if (L_boolSuccess)
            {
                // Send Parameters
                L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_JOB_PARAMETERS_COMMAND_ID, P_udtAPDJob.Parameters.GetDetails()));
            }
            if (L_boolSuccess && (P_udtAPDJob.Parameters.TransducerDetailsPresent == APDJobParameters.TRANSDUCER_DETAILS.PRESENT))
            {
                // Send Transducer Details if required
                L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(SEND_JOB_TRANSDUCER_COMMAND_ID, P_udtAPDJob.Transducer.GetDetails()));
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Get Number Of Jobs Present Command
        /// </summary>
        /// <param name="P_intNumberOfJobsPresent">Number Of Jobs Present</param>
        /// <returns>True if successful</returns>
        public bool Command_Request_Number_Of_Jobs_Present(ref int P_intNumberOfJobsPresent)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise return Parameter
            P_intNumberOfJobsPresent = 0;

            // Send Set Maximum Number of Subgroups
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_NUMBER_OF_JOBS_PRESENT_COMMAND_ID));
            if (L_boolSuccess)
            {
                // Check if any value returned
                try
                {
                    // Get Number Of Jobs Present
                    P_intNumberOfJobsPresent = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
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
                    Logging?.LogError("Exception when attempting to extract Number Of Jobs Present from " + L_strListEntries, L_exError.Message);
                    L_boolSuccess = false;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job List command to APD
        /// </summary>
        /// <param name="P_lstJobUUIDs">List of UUIDS received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_List(ref List<string> P_lstJobUUIDs)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise list of UUIDs
            if (P_lstJobUUIDs == null) P_lstJobUUIDs = new List<string>();
            P_lstJobUUIDs.Clear();

            // First get the Total Number of Jobs on the APD device
            int L_intTotalNumberOfJobs = 0;
            int L_intTotalNumberOfUUIDsReceived = 0;
            List<string> L_lstGetJobListParameterList = new List<string>();
            bool L_boolSuccess = Command_Request_Number_Of_Jobs_Present(ref L_intTotalNumberOfJobs);
            if (L_boolSuccess && L_intTotalNumberOfJobs > 0)
            {
                // Send Requests to get all the UUIDs 
                while ((L_intTotalNumberOfUUIDsReceived < L_intTotalNumberOfJobs) && L_boolSuccess)
                {
                    // Perform Comms Operation
                    L_lstGetJobListParameterList.Clear();
                    L_lstGetJobListParameterList.Add((L_intTotalNumberOfUUIDsReceived + 1).ToString());
                    L_lstGetJobListParameterList.Add(GET_JOBS_LIST_LIMIT.ToString());
                    L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_LIST_COMMAND_ID, L_lstGetJobListParameterList));
                    if (L_boolSuccess)
                    {
                        // Check if any Jobs UUIDs returned
                        try
                        {
                            int L_intJobCount = Convert.ToInt16(_apdComms.DataFromLatestReply[0]);
                            L_intTotalNumberOfUUIDsReceived += L_intJobCount;
                            if (L_intJobCount > 0)
                            {
                                // Copy UUIDs (excluding blanks) to prevent list being overwritten by next reply
                                using (IEnumerator<string> L_lstJobUUIDs = _apdComms.DataFromLatestReply.GetEnumerator())
                                {
                                    // Ignore Job Count
                                    L_lstJobUUIDs.MoveNext();

                                    // Loop through UUIDs in reply
                                    while (L_lstJobUUIDs.MoveNext())
                                    {
                                        string L_udtJobUUID = L_lstJobUUIDs.Current;
                                        if (L_udtJobUUID.Trim() != String.Empty) P_lstJobUUIDs.Add(L_udtJobUUID);
                                    }
                                }
                            }
                            else
                            {
                                // No more UUIDs to receive
                                Logging?.LogInformation($"No more jobs on connected device. Total Number of Jobs = {L_intTotalNumberOfJobs}, Number of UUIDs received = {L_intTotalNumberOfUUIDsReceived}");
                                L_intTotalNumberOfJobs = L_intTotalNumberOfUUIDsReceived;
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
                            Logging?.LogError("Exception when attempting to extract Job UUIDs from " + L_strListEntries, L_exError.Message);
                            L_boolSuccess = false;
                        }
                    }
                }
            }

            // Return result of Comms Operation
            CloseCommsWithAPD();
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJob">APD Job</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job(string P_strJobUUID, ref APDJob P_udtAPDJob)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initilaise APD Job
            P_udtAPDJob = new APDJob(_loggingFactory);

            // Add specific Job UUID
            List<string> L_lstJobUUID = new List<string>();
            L_lstJobUUID.Add(P_strJobUUID);

            // Return result of Comms Operation
            bool L_boolSuccess = false;
            if (GetJobHeader(L_lstJobUUID, P_strJobUUID, ref P_udtAPDJob))
            {
                // If OK then Continue to get Parameters
                if (GetJobParameters(L_lstJobUUID, P_strJobUUID, ref P_udtAPDJob))
                {
                    // Check if Transducer Details also required
                    if (P_udtAPDJob.Parameters.TransducerDetailsPresent == APDJobParameters.TRANSDUCER_DETAILS.PRESENT)
                    {
                        if (GetJobTransducer(L_lstJobUUID, P_strJobUUID, ref P_udtAPDJob)) L_boolSuccess = true;
                    }
                    else L_boolSuccess = true;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job Header to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJobHeader">APD Job Header</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_Header(string P_strJobUUID, ref APDJobHeader P_udtAPDJobHeader)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Job Header
            P_udtAPDJobHeader = new APDJobHeader(_loggingFactory?.CreateLogger<APDJobHeader>());

            // Add specific Job UUID
            List<string> L_lstJobUUID = new List<string>();
            L_lstJobUUID.Add(P_strJobUUID);

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_HEADER_COMMAND_ID, L_lstJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Job Parameters received
                    P_udtAPDJobHeader.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job Parameters to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJobParameters">APD Job Parameters</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_Parameters(string P_strJobUUID, ref APDJobParameters P_udtAPDJobParameters)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise APD Job Parameters
            P_udtAPDJobParameters = new APDJobParameters(_loggingFactory?.CreateLogger<APDJobParameters>());

            // Add specific Job UUID
            List<string> L_lstJobUUID = new List<string>();
            L_lstJobUUID.Add(P_strJobUUID);

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_PARAMETERS_COMMAND_ID, L_lstJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Job Parameters received
                    P_udtAPDJobParameters.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job Results Count command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJobReadingCount">Job Reading Count received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_Results_Count(string P_strJobUUID, ref APDJobReadingCount P_udtAPDJobReadingCount)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise Job Results Count 
            P_udtAPDJobReadingCount = new APDJobReadingCount(_loggingFactory);

            // Add Job UUID
            List<string> L_strJobUUID = new List<string>
            {
                P_strJobUUID
            };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_RESULTS_COUNT_COMMAND_ID, L_strJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Results
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get User Details received
                    P_udtAPDJobReadingCount.UUID = P_strJobUUID;
                    P_udtAPDJobReadingCount.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }
            else
            {
                // Check NACK Code
                if (_apdComms.NACKCode == APDCommsProtocol.NACK_CODES.INVALID_UUID)
                {
                    // Assume the Job has been deleted, so no readings
                    P_udtAPDJobReadingCount.UUID = P_strJobUUID;
                    P_udtAPDJobReadingCount.SubgroupCounts.Clear();
                    TaskStatus = TASK_STATUS.SUCCESS;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Single Job Result command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_intReadingNumber">Reading Number</param>
        /// <param name="P_intSubgroupNumber">Subgroup Number</param>
        /// <param name="P_udtAPDJobResult">Job Reading Result received from APD</param>
        /// <param name="P_boolCertificationResult">Certification Job Result flag</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_Result(string P_strJobUUID, int P_intSubgroupNumber, int P_intReadingNumber, ref APDJobResult P_udtAPDJobResult)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise Job Result
            P_udtAPDJobResult = new APDJobResult(_loggingFactory?.CreateLogger<APDJobResult>());

            // Add Job UUID, Subgroup Number and Reading Number
            List<string> L_strAdditionalParameters = new List<string>
            {
                P_strJobUUID,
                P_intSubgroupNumber.ToString(),
                P_intReadingNumber.ToString()
            };

            // Return result of Comms Operation
            string L_strCommand = REQUEST_JOB_RESULT_COMMAND_ID;
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(L_strCommand, L_strAdditionalParameters));
            if (L_boolSuccess)
            {
                // Check if any Job Results
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get User Details received
                    P_udtAPDJobResult.JobUUID = P_strJobUUID;
                    P_udtAPDJobResult.ExtractDetails(_apdComms.DataFromLatestReply);

                    // Retry sending request if Bad Result
                    byte retries = 0;
                    while (++retries <= 3 && ((P_udtAPDJobResult.SubgroupNumber != P_intSubgroupNumber) ||
                                              (P_udtAPDJobResult.ReadingNumber != P_intReadingNumber)))
                    {
                        Retry_Command_Request_Job_Result(P_strJobUUID, P_intSubgroupNumber, P_intReadingNumber,
                            ref P_udtAPDJobResult);
                    }

                    // Check for Bad Result
                    if ((P_udtAPDJobResult.SubgroupNumber != P_intSubgroupNumber) ||
                        (P_udtAPDJobResult.ReadingNumber != P_intReadingNumber))
                    {
                        // Log Bad Result
                        Logging?.LogInformation(string.Format("Bad Job Result for Job {0}: Expected: {1}, {2}  Actual: {3}, {4}", 
                                                 P_udtAPDJobResult.JobUUID, P_intSubgroupNumber, P_intReadingNumber,
                                                 P_udtAPDJobResult.SubgroupNumber, P_udtAPDJobResult.ReadingNumber));

                        // Create Bad Result and add to the list
                        BadResult L_udtBadResult = new BadResult
                        {
                            JobUUID = P_udtAPDJobResult.JobUUID,
                            ExpectedSubgroup = P_intSubgroupNumber,
                            ExpectedReading = P_intReadingNumber,
                            ActualSubgroup = P_udtAPDJobResult.SubgroupNumber,
                            ActualReading = P_udtAPDJobResult.ReadingNumber
                        };
                        BadResults.Add(L_udtBadResult);

                        // Clear Result Data to avoid duplication in database
                        P_udtAPDJobResult = new APDJobResult(_loggingFactory?.CreateLogger<APDJobResult>())
                        {
                            JobUUID = P_strJobUUID,
                            SubgroupNumber = P_intSubgroupNumber,
                            ReadingNumber = P_intReadingNumber
                        };
                    }//Check for job uuid mismatch returned by reading.
                    else if (P_strJobUUID?.Contains(P_udtAPDJobResult.JobUUID) == false)
                    {
                        // Log Bad Result
                        Logging?.LogInformation($"Bad Job uuid for Job {P_strJobUUID}: " +
                                               $"Expected: {P_strJobUUID} " +
                                               $" Actual: {P_udtAPDJobResult.JobUUID}");

                        // Create Bad Result and add to the list
                        var L_udtBadResult = new BadResult
                        {
                            JobUUID = P_udtAPDJobResult.JobUUID,
                            ExpectedSubgroup = P_intSubgroupNumber,
                            ExpectedReading = P_intReadingNumber,
                            ActualSubgroup = P_udtAPDJobResult.SubgroupNumber,
                            ActualReading = P_udtAPDJobResult.ReadingNumber
                        };
                        BadResults.Add(L_udtBadResult);

                        // Clear Result Data to avoid duplication in database
                        P_udtAPDJobResult = new APDJobResult(_loggingFactory?.CreateLogger<APDJobResult>())
                        {
                            JobUUID = P_strJobUUID,
                            SubgroupNumber = P_intSubgroupNumber,
                            ReadingNumber = P_intReadingNumber
                        };
                    }
                }
            }
            else
            {
                // Check if Result Not Available
                if (NACKCode != APDCommsProtocol.NACK_CODES.RESULT_NOT_AVAILABLE &&
                    NACKCode != APDCommsProtocol.NACK_CODES.TRANSDUCER_SATURATED)
                {
                    Logging?.LogInformation("Request for Job Result produced the following NACK response. " + _apdComms.NACKCode);

                    // Ignore error and send back a bad result
                    BadResult L_udtBadResult = new BadResult
                    {
                        JobUUID = P_udtAPDJobResult.JobUUID,
                        ExpectedSubgroup = P_intSubgroupNumber,
                        ExpectedReading = P_intReadingNumber,
                        ActualSubgroup = 0,
                        ActualReading = 0
                    };
                    BadResults.Add(L_udtBadResult);

                    // Clear Result Data to avoid duplication in database
                    P_udtAPDJobResult = new APDJobResult(_loggingFactory?.CreateLogger<APDJobResult>())
                    {
                        JobUUID = P_strJobUUID,
                        SubgroupNumber = P_intSubgroupNumber,
                        ReadingNumber = P_intReadingNumber
                    };
                    L_boolSuccess = true;
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Retry Send Request Single Job Result command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_intReadingNumber">Reading Number</param>
        /// <param name="P_intSubgroupNumber">Subgroup Number</param>
        /// <param name="P_udtAPDJobResult">Job Reading Result received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Retry_Command_Request_Job_Result(string P_strJobUUID, int P_intSubgroupNumber, int P_intReadingNumber, ref APDJobResult P_udtAPDJobResult)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise Job Result
            P_udtAPDJobResult = new APDJobResult(_loggingFactory?.CreateLogger<APDJobResult>());

            // Add Job UUID, Subgroup Number and Reading Number
            List<string> L_strAdditionalParameters = new List<string>
            {
                P_strJobUUID,
                P_intSubgroupNumber.ToString(),
                P_intReadingNumber.ToString()
            };

            // Return result of Comms Operation
            string L_strCommand = REQUEST_JOB_RESULT_COMMAND_ID;
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(L_strCommand, L_strAdditionalParameters));
            if (L_boolSuccess)
            {
                // Check if any Job Results
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get User Details received
                    P_udtAPDJobResult.JobUUID = P_strJobUUID;
                    P_udtAPDJobResult.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Request Job Comments command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_intSubgroupNumber">Subgroup Number</param>
        /// <param name="P_udtAPDJobComments">Job Comments received from APD</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Request_Job_Comments(string P_strJobUUID, int P_intSubgroupNumber, ref APDJobComments P_udtAPDJobComments)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Initialise Job Result
            P_udtAPDJobComments = new APDJobComments(_loggingFactory?.CreateLogger<APDJobComments>());

            // Add Job UUID, Subgroup Number and Reading Number
            List<string> L_strAdditionalParameters = null;
            L_strAdditionalParameters = new List<string>
            {
                P_strJobUUID,
                P_intSubgroupNumber.ToString(),
            };

            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_COMMENTS_COMMAND_ID, L_strAdditionalParameters));
            if (L_boolSuccess)
            {
                // Check if Comments
                 if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Comment Details received
                    P_udtAPDJobComments.JobUUID = P_strJobUUID;
                    P_udtAPDJobComments.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }

            // Return result of Comms Operation
            return L_boolSuccess;
        }

        /// <summary>
        /// Send Clear Job Results command to APD
        /// </summary>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_boolLatestOnly">Latest Only</param>
        /// <returns>True if Task Completed OK</returns>
        public bool Command_Clear_Job_Results(string P_strJobUUID, bool P_boolLatestOnly = false)
        {
            // Check that Task can begin
            if (!BeginTask()) return false;

            // Add Job UUID
            List<string> L_strJobUUID = new List<string>
            {
                P_strJobUUID
            };

            // Return result of Comms Operation
            string L_strCommand = CLEAR_JOB_RESULTS_COMMAND_ID;
            if (P_boolLatestOnly) L_strCommand = CLEAR_LATEST_JOB_RESULT_COMMAND_ID;
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(L_strCommand, L_strJobUUID));

            // Return result of Comms Operation
            return L_boolSuccess;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Get Job Header
        /// </summary>
        /// <param name="P_lstJobUUID">Parameter List for Command</param>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJob">APD Job</param>
        /// <returns></returns>
        private bool GetJobHeader(List<string> P_lstJobUUID, string P_strJobUUID, ref APDJob P_udtAPDJob)
        {
            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_HEADER_COMMAND_ID, P_lstJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Job Details received
                    P_udtAPDJob.UUID = P_strJobUUID;
                    P_udtAPDJob.Header.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }
            return L_boolSuccess;
        }

        /// <summary>
        /// Get Job Parameters
        /// </summary>
        /// <param name="P_lstJobUUID">Parameter List for Command</param>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJob">APD Job</param>
        private bool GetJobParameters(List<string> P_lstJobUUID, string P_strJobUUID, ref APDJob P_udtAPDJob)
        {
            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_PARAMETERS_COMMAND_ID, P_lstJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Job Parameters received
                    P_udtAPDJob.Parameters.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }
            return L_boolSuccess;
        }

        /// <summary>
        /// Get Job Transducer
        /// </summary>
        /// <param name="P_lstJobUUID">Parameter List for Command</param>
        /// <param name="P_strJobUUID">Job UUID</param>
        /// <param name="P_udtAPDJob">APD Job</param>
        private bool GetJobTransducer(List<string> P_lstJobUUID, string P_strJobUUID, ref APDJob P_udtAPDJob)
        {
            // Return result of Comms Operation
            bool L_boolSuccess = UpdateTaskStatus(_apdComms.CommunicateWithAPD(REQUEST_JOB_TRANSDUCER_COMMAND_ID, P_lstJobUUID));
            if (L_boolSuccess)
            {
                // Check if any Job Details
                if (_apdComms.DataFromLatestReply.Count > 0)
                {
                    // Get Job Transducer received
                    P_udtAPDJob.Transducer.ExtractDetails(_apdComms.DataFromLatestReply);
                }
            }
            return L_boolSuccess;
        }
        #endregion
    }

    /// <summary>
    /// Class to hold bad result
    /// </summary>
    public class BadResult
    {
        #region Properties
        /// <summary>
        /// Job UUID
        /// </summary>
        public string JobUUID { get; set; }

        /// <summary>
        /// Expected Subgroup Number
        /// </summary>
        public int ExpectedSubgroup { get; set; }

        /// <summary>
        /// Expected Reading Number
        /// </summary>
        public int ExpectedReading { get; set; }

        /// <summary>
        /// Actual Subgroup Number
        /// </summary>
        public int ActualSubgroup { get; set; }

        /// <summary>
        /// Actual Reading Number
        /// </summary>
        public int ActualReading { get; set; }
        #endregion
    }
}
