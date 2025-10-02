#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD User Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDUser.cs" >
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
    public class APDUser
    {
        #region Properties
        /// <summary>
        /// UUID for User
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// User's First Name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// User's Last Name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// User's Privilege Level
        /// </summary>
        public USER_PRIVILEGE UserPrivilege { get; set; }

        /// <summary>
        /// User's Audit Device Username
        /// </summary>
        public string AuditDeviceUsername { get; set; }

        /// <summary>
        /// User's Audit Device Password
        /// </summary>
        public string AuditDevicePassword { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// User privilege level
        /// </summary>
        public enum USER_PRIVILEGE
        {
            ADMIN = 0,
            TEAM_LEADER,
            OPERATOR
        }

        /// <summary>
        /// Extract User Details Field List
        /// </summary>
        public enum USER_DETAILS_FIELD
        {
            FIRST_NAME = 0,
            LAST_NAME,
            USER_PRIVILEGE,
            AUDIT_DEVICE_USERNAME,
            AUDIT_DEVICE_PASSWORD,
        }

        private const byte NAME_LENGTH_LIMIT = 20;
        #endregion

        #region Variables
        private readonly ILogger<APDUser> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDUser(ILogger<APDUser> logging = null)
        {
            // Assign default values
            UUID = Guid.NewGuid().ToString();
            FirstName = string.Empty;
            LastName = string.Empty;
            UserPrivilege = USER_PRIVILEGE.OPERATOR;
            AuditDeviceUsername = string.Empty;
            AuditDevicePassword = string.Empty;
            _logging = logging;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Build List of Details for User for sending to APD
        /// </summary>
        /// <returns>List of Fields for adding to APD Comms Message</returns>
        public List<string> GetDetails()
        {
            //Build List
            //Limit First and Last Names to 20 characters each
            string L_strFirstName = FirstName.Trim();
            string L_strLastName = LastName.Trim();
            if (L_strFirstName.Length > NAME_LENGTH_LIMIT) L_strFirstName = L_strFirstName.Substring(0, NAME_LENGTH_LIMIT);
            if (L_strLastName.Length > NAME_LENGTH_LIMIT) L_strLastName = L_strLastName.Substring(0, NAME_LENGTH_LIMIT);
            List<string> L_lstUserDetails = new List<string>
            {
                UUID,
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(L_strFirstName),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(L_strLastName),
                ((byte)UserPrivilege).ToString(),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(AuditDeviceUsername),
                APDPCCommsConnectDLL.ConvertUnicodeToASCIIHex(AuditDevicePassword)
            };
            return L_lstUserDetails;
        }

        /// <summary>
        /// Extract Details for User from list of fields received from APD
        /// </summary>
        /// <param name="P_lstUserDetails">List of Field values</param>
        public void ExtractDetails(List<string> P_lstUserDetails)
        {
            try
            {
                //List of fields will not include UUID
                FirstName = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstUserDetails[(int)USER_DETAILS_FIELD.FIRST_NAME]);
                LastName = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstUserDetails[(int)USER_DETAILS_FIELD.LAST_NAME]);
                int L_intUserPrivilege = Math.Abs(Convert.ToInt16(P_lstUserDetails[(int)USER_DETAILS_FIELD.USER_PRIVILEGE])); // TEMP BUG FIX
                UserPrivilege = (USER_PRIVILEGE)L_intUserPrivilege;
                AuditDeviceUsername = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstUserDetails[(int)USER_DETAILS_FIELD.AUDIT_DEVICE_USERNAME]);
                AuditDevicePassword = APDPCCommsConnectDLL.ConvertASCIIHexToUnicode(P_lstUserDetails[(int)USER_DETAILS_FIELD.AUDIT_DEVICE_PASSWORD]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach(string L_strEntry in P_lstUserDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract User details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
}
