#region Copyright
//*********************************[BEGIN]********************************
//<Header>
//<PROGRAM>273</PROGRAM>
//<DESCRIPTION>APD Job Class</DESCRIPTION>
//<COPYRIGHT file = "273_Class_APDJob.cs" >
//     COPYRIGHT(C) CRANE ELECTRONICS LIMITED 2018
//</COPYRIGHT>
//</Header>
//**********************************[END]*********************************
#endregion

using Microsoft.Extensions.Logging;
using System;

namespace APDPCCommsDLL
{
    public class APDJob
    {
        #region Properties
        /// <summary>
        /// UUID for Job
        /// </summary>
        public string UUID
        {
            get { return Header.UUID; }
            set
            {
                // Assign same UUID to the three sets of fields
                Header.UUID = value;
                Parameters.UUID = value;
                Transducer.UUID = value;
            }
        }

        #region Job Header
        /// <summary>
        /// Job Header Fields
        /// </summary>
        public APDJobHeader Header { get; set; }

        /// <summary>
        /// Job's Name
        /// </summary>
        public string JobName
        {
            get { return Header.JobName; }
            set { Header.JobName = value; }
        }

        /// <summary>
        /// Job's Description
        /// </summary>
        public string JobDescription
        {
            get
            {
                // Join the 3 parts together
                return Header.JobDescriptionPart1 + 
                       Header.JobDescriptionPart2 + 
                       Header.JobDescriptionPart3;
            }
            set
            {
                // Split Description into three parts
                Header.JobDescriptionPart1 = string.Empty;
                Header.JobDescriptionPart2 = string.Empty;
                Header.JobDescriptionPart3 = string.Empty;
                string L_strDescription = value;
                if (L_strDescription.Length <= DESCRIPTION_PART_1_LENGTH)
                {
                    // Only Part 1 field needed
                    Header.JobDescriptionPart1 = L_strDescription;
                    return;
                }
                if (L_strDescription.Length <= (DESCRIPTION_PART_1_LENGTH + DESCRIPTION_PART_2_LENGTH))
                {
                    // Only Part 1 & 2 fields needed
                    Header.JobDescriptionPart1 = L_strDescription.Substring(0, DESCRIPTION_PART_1_LENGTH);
                    Header.JobDescriptionPart2 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH);
                    return;
                }

                // Check that the Description is not too long
                if (L_strDescription.Length > DESCRIPTION_MAXIMUM_LENGTH)
                {
                    // Truncate the Description to maximum permitted length
                    L_strDescription = L_strDescription.Substring(0, DESCRIPTION_MAXIMUM_LENGTH);
                }

                // All Part fields needed
                Header.JobDescriptionPart1 = L_strDescription.Substring(0, DESCRIPTION_PART_1_LENGTH);
                Header.JobDescriptionPart2 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH, DESCRIPTION_PART_2_LENGTH);
                Header.JobDescriptionPart3 = L_strDescription.Substring(DESCRIPTION_PART_1_LENGTH + DESCRIPTION_PART_2_LENGTH);
            }
        }

        /// <summary>
        /// Number of Readings Per Subgroups
        /// </summary>
        public int ReadingsPerSubgroup
        {
            get { return Header.ReadingsPerSubgroup; }
            set { Header.ReadingsPerSubgroup = value; }
        }

        /// <summary>
        /// Number of Subgroups for the Job
        /// </summary>
        public int NumberOfSubgroups
        {
            get { return Header.NumberOfSubgroups; }
            set { Header.NumberOfSubgroups = value; }
        }

        /// <summary>
        /// Prompt For Job Comment
        /// </summary>
        public APDJobHeader.PROMPT_MODE JobCommentPrompt
        {
            get { return Header.JobCommentPrompt; }
            set { Header.JobCommentPrompt = value; }
        }

        /// <summary>
        /// Prompt For Subgroup Comment
        /// </summary>
        public APDJobHeader.PROMPT_MODE SubgroupCommentPrompt
        {
            get { return Header.SubgroupCommentPrompt; }
            set { Header.SubgroupCommentPrompt = value; }
        }

        /// <summary>
        /// Prompt For Subgroup Reference
        /// </summary>
        public APDJobHeader.PROMPT_MODE SubgroupReferencePrompt
        {
            get { return Header.SubgroupReferencePrompt; }
            set { Header.SubgroupReferencePrompt = value; }
        }

        /// <summary>
        /// Retry Mode
        /// </summary>
        public APDJobHeader.RETRY_MODE RetryMode
        {
            get { return Header.RetryMode; }
            set { Header.RetryMode = value; }
        }

        /// <summary>
        /// Graph Mode
        /// </summary>
        public APDJobHeader.GRAPH_MODE GraphMode
        {
            get { return Header.GraphMode; }
            set { Header.GraphMode = value; }
        }

        /// <summary>
        /// Job Type
        /// </summary>
        public APDJobHeader.JOB_TYPE JobType
        {
            get { return Header.JobType; }
            set { Header.JobType = value; }
        }

        /// <summary>
        /// Offline Job Type
        /// </summary>
        public APDJobHeader.OFFLINE_JOB_TYPE OfflineJobType
        {
            get { return Header.OfflineJobType; }
            set { Header.OfflineJobType = value; }
        }
        #endregion

        #region Job Parameters
        /// <summary>
        /// Job Parameter Fields
        /// </summary>
        public APDJobParameters Parameters { get; set; }

        /// <summary>
        /// Measurement Mode
        /// </summary>
        public APDJobParameters.MEASUREMENT_MODE MeasurementMode
        {
            get { return Parameters.MeasurementMode; }
            set { Parameters.MeasurementMode = value; }
        }

        /// <summary>
        /// Dipslay Units
        /// </summary>
        public APDJobParameters.TORQUE_FORCE_UNITS DisplayUnits
        {
            get { return Parameters.DisplayUnits; }
            set { Parameters.DisplayUnits = value; }
        }

        /// <summary>
        /// Cycle End Time
        /// </summary>
        public int CycleEndTme
        {
            get { return Parameters.CycleEndTme; }
            set { Parameters.CycleEndTme = value; }
        }

        /// <summary>
        /// Measurement Direction
        /// </summary>
        public APDJobParameters.MEASUREMENT_DIRECTION MeasurementDirection
        {
            get { return Parameters.MeasurementDirection; }
            set { Parameters.MeasurementDirection = value; }
        }

        /// <summary>
        /// Frequency Response
        /// </summary>
        public int FrequencyResponse
        {
            get { return Parameters.FrequencyResponse; }
            set { Parameters.FrequencyResponse = value; }
        }

        /// <summary>
        /// Number Of Pulses To Ignore
        /// </summary>
        public byte NumberOfPulsesToIgnore
        {
            get { return Parameters.NumberOfPulsesToIgnore; }
            set { Parameters.NumberOfPulsesToIgnore = value; }
        }

        /// <summary>
        /// Number Of Move On Features
        /// </summary>
        public byte NumberOfMoveOnFeatures
        {
            get { return Parameters.NumberOfMoveOnFeatures; }
            set { Parameters.NumberOfMoveOnFeatures = value; }
        }

        /// <summary>
        /// Secondary Parameter
        /// </summary>
        public APDJobParameters.SECONDARY_PARAMETER SecondaryParameter
        {
            get { return Parameters.SecondaryParameter; }
            set { Parameters.SecondaryParameter = value; }
        }

        /// <summary>
        /// Control Limits
        /// </summary>
        public APDJobParameters.CONTROL_LIMITS ControlLimits
        {
            get { return Parameters.ControlLimits; }
            set { Parameters.ControlLimits = value; }
        }

        /// <summary>
        /// Click Dip Threshold
        /// </summary>
        public float ClickDipThreshold
        {
            get { return Parameters.ClickDipThreshold; }
            set { Parameters.ClickDipThreshold = value; }
        }

        /// <summary>
        /// Audit Angle
        /// </summary>
        public float AuditAngle
        {
            get { return Parameters.AuditAngle; }
            set { Parameters.AuditAngle = value; }
        }

        /// <summary>
        /// Primary Threshold
        /// </summary>
        public float PrimaryThreshold
        {
            get { return Parameters.PrimaryThreshold; }
            set { Parameters.PrimaryThreshold = value; }
        }

        /// <summary>
        /// Primary LSL (Lower Spec Limit)
        /// </summary>
        public float PrimaryLSL
        {
            get { return Parameters.PrimaryLSL; }
            set { Parameters.PrimaryLSL = value; }
        }

        /// <summary>
        /// Primary LCL (Lower Control Limit)
        /// </summary>
        public float PrimaryLCL
        {
            get { return Parameters.PrimaryLCL; }
            set { Parameters.PrimaryLCL = value; }
        }

        /// <summary>
        /// Primary Target
        /// </summary>
        public float PrimaryTarget
        {
            get { return Parameters.PrimaryTarget; }
            set { Parameters.PrimaryTarget = value; }
        }

        /// <summary>
        /// Primary UCL (Upper Control Limit)
        /// </summary>
        public float PrimaryUCL
        {
            get { return Parameters.PrimaryUCL; }
            set { Parameters.PrimaryUCL = value; }
        }

        /// <summary>
        /// Primary USL (Upper Spec Limit)
        /// </summary>
        public float PrimaryUSL
        {
            get { return Parameters.PrimaryUSL; }
            set { Parameters.PrimaryUSL = value; }
        }

        /// <summary>
        /// Secondary Threshold
        /// </summary>
        public float SecondaryThreshold
        {
            get { return Parameters.SecondaryThreshold; }
            set { Parameters.SecondaryThreshold = value; }
        }

        /// <summary>
        /// Secondary LSL (Lower Spec Limit)
        /// </summary>
        public float SecondaryLSL
        {
            get { return Parameters.SecondaryLSL; }
            set { Parameters.SecondaryLSL = value; }
        }

        /// <summary>
        /// Secondary LCL (Lower Control Limit)
        /// </summary>
        public float SecondaryLCL
        {
            get { return Parameters.SecondaryLCL; }
            set { Parameters.SecondaryLCL = value; }
        }

        /// <summary>
        /// Secondary Target
        /// </summary>
        public float SecondaryTarget
        {
            get { return Parameters.SecondaryTarget; }
            set { Parameters.SecondaryTarget = value; }
        }

        /// <summary>
        /// Secondary UCL (Upper Control Limit)
        /// </summary>
        public float SecondaryUCL
        {
            get { return Parameters.SecondaryUCL; }
            set { Parameters.SecondaryUCL = value; }
        }

        /// <summary>
        /// Secondary USL (Upper Spec Limit)
        /// </summary>
        public float SecondaryUSL
        {
            get { return Parameters.SecondaryUSL; }
            set { Parameters.SecondaryUSL = value; }
        }

        /// <summary>
        /// Transducer Details Present
        /// </summary>
        public APDJobParameters.TRANSDUCER_DETAILS TransducerDetailsPresent
        {
            get { return Parameters.TransducerDetailsPresent; }
            set { Parameters.TransducerDetailsPresent = value; }
        }
        #endregion

        #region Job Transducer
        /// <summary>
        /// Job Transducer Fields
        /// </summary>
        public APDJobTransducer Transducer { get; set; }

        /// <summary>
        /// Transducer Type
        /// </summary>
        public APDJobTransducer.TRANSDUCER_TYPE TransducerType
        {
            get { return Transducer.TransducerType; }
            set { Transducer.TransducerType = value; }
        }

        /// <summary>
        /// Transducer Span
        /// </summary>
        public float TransducerSpan
        {
            get { return Transducer.TransducerSpan; }
            set { Transducer.TransducerSpan = value; }
        }

        /// <summary>
        /// Transducer Units
        /// </summary>
        public APDJobParameters.TORQUE_FORCE_UNITS TransducerSpanUnits
        {
            get { return Transducer.TransducerSpanUnits; }
            set { Transducer.TransducerSpanUnits = value; }
        }

        /// <summary>
        /// Transducer PPR (Pulses Per Rev)
        /// </summary>
        public int TransducerPPR
        {
            get { return Transducer.TransducerPPR; }
            set { Transducer.TransducerPPR = value; }
        }

        /// <summary>
        /// Transducer Bridge Resistance
        /// </summary>
        public int TransducerBridgeResistance
        {
            get { return Transducer.TransducerBridgeResistance; }
            set { Transducer.TransducerBridgeResistance = value; }
        }

        /// <summary>
        /// Transducer Millivolts Per Volt
        /// </summary>
        public float TransducerMillivoltsPerVolt
        {
            get { return Transducer.TransducerMillivoltsPerVolt; }
            set { Transducer.TransducerMillivoltsPerVolt = value; }
        }

        /// <summary>
        /// Transducer Torque at 2mV/V
        /// </summary>
        public float TransducerTorqueAt2mVV
        {
            get { return Transducer.TransducerTorqueAt2mVV; }
            set { Transducer.TransducerTorqueAt2mVV = value; }
        }

        /// <summary>
        /// Transducer Serial Number
        /// </summary>
        public int TransducerSerialNumber
        {
            get { return Transducer.TransducerSerialNumber; }
            set { Transducer.TransducerSerialNumber = value; }
        }

        /// <summary>
        /// Adapter Selection Mode
        /// </summary>
        public APDJobTransducer.ADAPTER_SELECTION_MODE AdapterSelectionMode
        {
            get { return Transducer.AdapterSelectionMode; }
            set { Transducer.AdapterSelectionMode = value; }
        }

        /// <summary>
        /// Adapter ID Number
        /// </summary>
        public int AdapterIDNumber
        {
            get { return Transducer.AdapterIDNumber; }
            set { Transducer.AdapterIDNumber = value; }
        }

        /// <summary>
        /// Adapter Length
        /// </summary>
        public int AdapterLength
        {
            get { return Transducer.AdapterLength; }
            set { Transducer.AdapterLength = value; }
        }
        #endregion
        #endregion

        #region Constants
        private const byte DESCRIPTION_PART_1_LENGTH = 35;
        private const byte DESCRIPTION_PART_2_LENGTH = 35;
        private const byte DESCRIPTION_PART_3_LENGTH = 30;
        private const byte DESCRIPTION_MAXIMUM_LENGTH = DESCRIPTION_PART_1_LENGTH + 
                                                        DESCRIPTION_PART_2_LENGTH + 
                                                        DESCRIPTION_PART_3_LENGTH;
        #endregion

        #region Variables
        private readonly ILogger<APDJob> _logging;
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public APDJob(ILoggerFactory logging = null)
        {
            // Assign default values
            if (logging != null)
            {
                _logging = logging.CreateLogger<APDJob>();
                Header = new APDJobHeader(logging.CreateLogger<APDJobHeader>());
                Parameters = new APDJobParameters(logging.CreateLogger<APDJobParameters>());
                Transducer = new APDJobTransducer(logging.CreateLogger<APDJobTransducer>());
            }
            else
            {
                Header = new APDJobHeader();
                Parameters = new APDJobParameters();
                Transducer = new APDJobTransducer();
            }

            UUID = Guid.NewGuid().ToString();
        }
        #endregion
    }
}
