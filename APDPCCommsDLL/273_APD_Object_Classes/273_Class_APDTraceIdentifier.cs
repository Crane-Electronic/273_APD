#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Trace Identifier Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDTraceIdentifier.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using System;
using System.Collections.Generic;

namespace APDPCCommsDLL
{
    public class APDTraceIdentifier
    {
        #region Properties
        /// <summary>
        /// Job UUID
        /// </summary>
        public string JobUUID { get; set; }

        /// <summary>
        /// Subgroup Number
        /// </summary>
        public int SubgroupNumber { get; set; }

        /// <summary>
        /// Reading Number
        /// </summary>
        public int ReadingNumber { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDTraceIdentifier()
        {
            // Assign default values
            JobUUID = string.Empty;
            SubgroupNumber = 0;
			ReadingNumber = 0;
        }
        #endregion
    }
}
