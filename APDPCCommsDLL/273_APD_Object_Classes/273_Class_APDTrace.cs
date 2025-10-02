#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Trace Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDTrace.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace APDPCCommsDLL
{
    public class APDTrace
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
		
        /// <summary>
        /// Sample Rate In Milliseconds
        /// </summary>
		public int SampleRate { get; set; }
		
        /// <summary>
        /// Total Number Of Samples
        /// </summary>
		public int TotalSamples { get; set; }
		
        /// <summary>
        /// Compressed Data Size
        /// </summary>
		public int CompressedDataSize { get; set; }

        /// <summary>
        /// Transducer Span
        /// </summary>
        public float TransducerSpan { get; set; }

        /// <summary>
        /// Transducer Units
        /// </summary>
        public APDJobParameters.TORQUE_FORCE_UNITS TransducerSpanUnits { get; set; }

        /// <summary>
        /// Transducer Units
        /// </summary>
        public APDJobParameters.TORQUE_FORCE_UNITS JobUnits { get; set; }

        /// <summary>
        /// Transducer PPR (Pulses Per Rev)
        /// </summary>
        public int TransducerPPR { get; set; }
		
        /// <summary>
        /// List of Raw Data Points
        /// </summary>
		public List<APDTraceRAWSample> RawTraceData { get; set; }
		
        /// <summary>
        /// List of Scaled Data Points
        /// </summary>
		public List<APDTraceSample> ScaledTraceData { get; set; }
        #endregion

        #region Constants
        /// <summary>
        /// Extract Traces Count Details Field List
        /// </summary>
        public enum TRACE_HEADER_FIELD
        {
            SAMPLE_RATE = 0,
			SAMPLE_COUNT,
			COMPRESSED_DATA_SIZE,
            TRANSDUCER_SPAN,
            TRANSDUCER_SPAN_UNITS,
            TRANSDUCER_PPR
        }
		#endregion

		#region Variables
		private readonly ILogger<APDTrace> _logging;
		#endregion

		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public APDTrace(ILogger<APDTrace> logging = null)
        {
            // Assign default values
            JobUUID = string.Empty;
            SubgroupNumber = 0;
            ReadingNumber = 0;
            SampleRate = 0;
            TotalSamples = 0;
            CompressedDataSize = 0;
            TransducerSpan = 0;
            TransducerSpanUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM;
            TransducerPPR = 0;
            JobUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM;
            RawTraceData = new List<APDTraceRAWSample>();
            ScaledTraceData = new List<APDTraceSample>();
            _logging = logging;
        }
		#endregion

		#region Public Methods
		/// <summary>
		/// Extract Details for Traces Count from list of fields received from APD
		/// </summary>
		/// <param name="P_lstTraceHeaderDetails">List of Field values</param>
		public void ExtractDetails(List<string> P_lstTraceHeaderDetails)
        {
            try
            {
                //List of fields
                SampleRate = Convert.ToInt32(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.SAMPLE_RATE]);
                TotalSamples = Convert.ToInt32(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.SAMPLE_COUNT]);
                CompressedDataSize = Convert.ToInt32(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.COMPRESSED_DATA_SIZE]);
                TransducerSpan = Convert.ToSingle(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.TRANSDUCER_SPAN], CultureInfo.InvariantCulture.NumberFormat);
                TransducerSpanUnits = (APDJobParameters.TORQUE_FORCE_UNITS)Convert.ToByte(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.TRANSDUCER_SPAN_UNITS]);
                TransducerPPR = Convert.ToInt32(P_lstTraceHeaderDetails[(int)TRACE_HEADER_FIELD.TRANSDUCER_PPR]);
            }
            catch (Exception L_exError)
            {
                //Log Exception Error
                string L_strListEntries = string.Empty;
                foreach(string L_strEntry in P_lstTraceHeaderDetails)
                {
                    if (L_strListEntries != string.Empty) L_strListEntries += ", ";
                    L_strListEntries += L_strEntry;
                }
                _logging?.LogError("Exception when attempting to extract Trace Header details from " + L_strListEntries, L_exError.Message);
            }
        }
        #endregion
    }
	
	/// <summary>
	/// Class for defining Scaled Trace Values
	/// </summary>
	public class APDTraceSample
    {
        #region Properties
        /// <summary>
        /// Scaled Torque Value
        /// </summary>
        public double TorqueValue { get; set; }

        /// <summary>
        /// Scaled Angle Value
        /// </summary>
        public double AngleValue { get; set; }

        /// <summary>
        /// Scaled Time Value
        /// </summary>
        public double TimeValue { get; set; }

        /// <summary>
        /// Scaled Force Value
        /// </summary>
        public double ForceValue { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDTraceSample()
        {
            // Assign default values
            TorqueValue = 0;
            AngleValue = 0;
			TimeValue = 0;
			ForceValue = 0;
        }
        #endregion
    }

	/// <summary>
	/// Class for defining RAW Trace Values
	/// </summary>
	public class APDTraceRAWSample
    {
        #region Properties
        /// <summary>
        /// Raw Transducer ADC
        /// </summary>
        public int RawADC { get; set; }

        /// <summary>
        /// Raw Transducer Angle Pulse Count
        /// </summary>
        public int AnglePulseCount { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDTraceRAWSample()
        {
            // Assign default values
            RawADC = 0;
            AnglePulseCount = 0;
        }
        #endregion
    }
}
