#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Header Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJobHeader.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace APDPCCommsDLL
{
    public class APDJobHeader
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Job's Name
        /// </summary>
        public string JobName { get; set; }

        /// <summary>
        /// Job's Description Part 1
        /// </summary>
        public string JobDescriptionPart1 { get; set; }

        /// <summary>
        /// Job's Description Part 2
        /// </summary>
        public string JobDescriptionPart2 { get; set; }

        /// <summary>
        /// Job's Description Part 3
        /// </summary>
        public string JobDescriptionPart3 { get; set; }

        /// <summary>
        /// Number of Readings Per Subgroups
        /// </summary>
        public int ReadingsPerSubgroup { get; set; }

        /// <summary>
        /// Number of Subgroups for the Job
        /// </summary>
        public int NumberOfSubgroups { get; set; }

        /// <summary>
        /// Prompt For Job Comment
        /// </summary>
        public PROMPT_MODE JobCommentPrompt { get; set; }

        /// <summary>
        /// Prompt For Subgroup Comment
        /// </summary>
        public PROMPT_MODE SubgroupCommentPrompt { get; set; }

        /// <summary>
        /// Prompt For Subgroup Reference
        /// </summary>
        public PROMPT_MODE SubgroupReferencePrompt { get; set; }

        /// <summary>
        /// Retry Mode
        /// </summary>
        public RETRY_MODE RetryMode { get; set; }

        /// <summary>
        /// Graph Mode
        /// </summary>
        public GRAPH_MODE GraphMode { get; set; }

        /// <summary>
        /// Certification Job Flag
        /// </summary>
        public JOB_TYPE JobType { get; set; }

        /// <summary>
        /// Offline Certification Job Flag
        /// </summary>
        public OFFLINE_JOB_TYPE OfflineJobType { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Prompt Mode
        /// </summary>
        public enum PROMPT_MODE
        {
            NONE = 0,
            AFTER,
            BEFORE
        }

        /// <summary>
        /// Retry Mode
        /// </summary>
        public enum RETRY_MODE
        {
            NEVER = 0,
            ALWAYS,
            MANUAL,
            SINGLE
        }

        /// <summary>
        /// Graph Mode
        /// </summary>
        public enum GRAPH_MODE
        {
            NO_GRAPH = 0,
            GRAPH_STORED_AFTER_EVERY_READING,
            OPTION_TO_STORE_AFTER_EVERY_READING,
            GRAPH_STORED_AFTER_NOK_READING,
            OMS_MODE
        }

        /// <summary>
        /// Job Type
        /// </summary>
        public enum JOB_TYPE
        {
            STANDARD = 0,
            ONLINE_CERTIFICATION
        }

        /// <summary>
        /// Offline Job Type
        /// </summary>
        public enum OFFLINE_JOB_TYPE
        {
            STANDARD = 0,
            OFFLINE_CERTIFICATION,
            OFFLINE_VALIDATION
        }

        /// <summary>
        /// Extract Job Header Details Field List
        /// </summary>
        public enum JOB_HEADER_DETAILS_FIELD
        {
            JOB_NAME = 0,
            JOB_DESCRIPTION_PART_1,
            JOB_DESCRIPTION_PART_2,
            JOB_DESCRIPTION_PART_3,
            READINGS_PER_SUBGROUP,
            NUMBER_OF_SUBGROUPS,
            JOB_COMMENT_PROMPT,
            SUBGROUP_COMMENT_PROMPT,
            SUBGROUP_REFERENCE_PROMPT,
            RETRY_MODE,
            GRAPH_MODE,
            JOB_TYPE,
            OFFLINE_JOB_TYPE
        }
        #endregion

        #region Variables
        private readonly ILogger<APDJobHeader> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJobHeader(ILogger<APDJobHeader> logging = null)
        {
            // Assign default values
            UUID = string.Empty;
            JobName = string.Empty;
            JobDescriptionPart1 = string.Empty;
            JobDescriptionPart2 = string.Empty;
            JobDescriptionPart3 = string.Empty;
            ReadingsPerSubgroup = 0;
            NumberOfSubgroups = 0;
            JobCommentPrompt = PROMPT_MODE.NONE;
            SubgroupCommentPrompt = PROMPT_MODE.NONE;
            SubgroupReferencePrompt = PROMPT_MODE.NONE;
            RetryMode = RETRY_MODE.NEVER;
            GraphMode = GRAPH_MODE.NO_GRAPH;
            JobType = JOB_TYPE.STANDARD;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for Job Header for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            List<string> L_lstJobHeaderDetails = new List<string>
            {
                UUID,
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(JobName),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(JobDescriptionPart1),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(JobDescriptionPart2),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(JobDescriptionPart3),
                ReadingsPerSubgroup.ToString(),
                NumberOfSubgroups.ToString(),
                ((byte)JobCommentPrompt).ToString(),
                ((byte)SubgroupCommentPrompt).ToString(),
                ((byte)SubgroupReferencePrompt).ToString(),
                ((byte)RetryMode).ToString(),
                ((byte)GraphMode).ToString(),
                ((byte)JobType).ToString(),
                ((byte)OfflineJobType).ToString()
            };
            return L_lstJobHeaderDetails;
        }

        /// <summary>
        /// Extract Details for Job Header from list of fields received from APD
        /// </summary>
        /// <param name="P_lstJobHeaderDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstJobHeaderDetails)
        {
            try
            {
                //List of fields will not include UUID
                JobName = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_NAME]);
                JobDescriptionPart1 = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_1]);
                JobDescriptionPart2 = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_2]);
                JobDescriptionPart3 = APDPCCommsConnectDLL.ConvertReversedASCIIHexToUnicode(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_3]);
                ReadingsPerSubgroup = Convert.ToInt32(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.READINGS_PER_SUBGROUP]);
                NumberOfSubgroups = Convert.ToInt32(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.NUMBER_OF_SUBGROUPS]);
                JobCommentPrompt = (PROMPT_MODE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_COMMENT_PROMPT]);
                SubgroupCommentPrompt = (PROMPT_MODE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.SUBGROUP_COMMENT_PROMPT]);
                SubgroupReferencePrompt = (PROMPT_MODE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.SUBGROUP_REFERENCE_PROMPT]);

                // Check number of fields in Details to prevent exceptions
                if (P_lstJobHeaderDetails.Count > (int)JOB_HEADER_DETAILS_FIELD.RETRY_MODE)
                {
                    RetryMode = (RETRY_MODE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.RETRY_MODE]);
                }
                else
                {
                    RetryMode = RETRY_MODE.NEVER;
                }
                if (P_lstJobHeaderDetails.Count > (int)JOB_HEADER_DETAILS_FIELD.GRAPH_MODE)
                {
                    GraphMode = (GRAPH_MODE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.GRAPH_MODE]);
                }
                else
                {
                    GraphMode = GRAPH_MODE.NO_GRAPH;
                }
                if (P_lstJobHeaderDetails.Count > (int)JOB_HEADER_DETAILS_FIELD.JOB_TYPE)
                {
                    JobType = (JOB_TYPE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.JOB_TYPE]);
                }
                else
                {
                    JobType = JOB_TYPE.STANDARD;
                }
                if (P_lstJobHeaderDetails.Count > (int)JOB_HEADER_DETAILS_FIELD.OFFLINE_JOB_TYPE)
                {
                    OfflineJobType = (OFFLINE_JOB_TYPE)Convert.ToByte(P_lstJobHeaderDetails[(int)JOB_HEADER_DETAILS_FIELD.OFFLINE_JOB_TYPE]);
                }
                else
                {
                    OfflineJobType = OFFLINE_JOB_TYPE.STANDARD;
                }
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach (string L_strEntry in P_lstJobHeaderDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Job Header details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
