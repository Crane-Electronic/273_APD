using System;
using NUnit.Framework;
using APDPCCommsDLL;
using System.Collections.Generic;

namespace APDPCCommsDLL_Unit_Tests
{
    public partial class Tests
    {
        #region APD Object Tests
        [Test]
        public void TestApdCommentsExtractDetails()
        {
            APDJobComments apdComments = new APDJobComments();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                "1",
                "5400650073007400",
                "5400650073007400"
            };
            apdComments.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdComments.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdComments.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdComments.JobOrSubgroupComment, Is.EqualTo("Test"));
            Assert.That(apdComments.SubgroupReference, Is.EqualTo("Test"));
        }

        [Test]
        public void TestApdCommentsExtractDetailsException()
        {
            APDJobComments apdComments = new APDJobComments();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                "D"
            };
            apdComments.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdComments.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdComments.SubgroupNumber, Is.EqualTo(0));
            Assert.That(apdComments.JobOrSubgroupComment, Is.Empty);
            Assert.That(apdComments.SubgroupReference, Is.Empty);
        }

        [Test]
        public void TestApdConnectedTransducerExtractDetails()
        {
            APDConnectedTransducer apdConnectedTransducer = new APDConnectedTransducer();
            List<string> returnValues = new List<string>()
            {
                "12345",
                "75.0",
                "2021-10-11",
                "180",
                "2",
                "78.5"
            };
            apdConnectedTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdConnectedTransducer.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdConnectedTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdConnectedTransducer.TransducerRecalDate, Is.EqualTo(new DateTime(2021, 10, 11).Date));
            Assert.That(apdConnectedTransducer.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdConnectedTransducer.TransducerType, Is.EqualTo(APDConnectedTransducer.TRANSDUCER_TYPE.ROTARY));
            Assert.That(apdConnectedTransducer.TransducerCSMMVV, Is.EqualTo(78.5));
        }

        [Test]
        public void TestApdConnectedTransducerExtractDetailsZeroSerialNumber()
        {
            APDConnectedTransducer apdConnectedTransducer = new APDConnectedTransducer();
            List<string> returnValues = new List<string>()
            {
                "0"
            };
            apdConnectedTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdConnectedTransducer.TransducerSerialNumber, Is.EqualTo(0));
            Assert.That(apdConnectedTransducer.TransducerSpan, Is.EqualTo(0));
            Assert.That(apdConnectedTransducer.TransducerRecalDate, Is.EqualTo(DateTime.Now.Date));
            Assert.That(apdConnectedTransducer.TransducerPPR, Is.EqualTo(0));
            Assert.That(apdConnectedTransducer.TransducerType, Is.EqualTo(APDConnectedTransducer.TRANSDUCER_TYPE.UNKNOWN));
            Assert.That(apdConnectedTransducer.TransducerCSMMVV, Is.EqualTo(0));
        }

        [Test]
        public void TestApdConnectedTransducerExtractDetailsBadRecalBadCsmmvv()
        {
            APDConnectedTransducer apdConnectedTransducer = new APDConnectedTransducer();
            List<string> returnValues = new List<string>()
            {
                "12345",
                "75.0",
                "26/26/26",
                "180",
                "2",
                "BFG"
            };
            apdConnectedTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdConnectedTransducer.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdConnectedTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdConnectedTransducer.TransducerRecalDate, Is.EqualTo(new DateTime(2000, 1,1)));
            Assert.That(apdConnectedTransducer.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdConnectedTransducer.TransducerType, Is.EqualTo(APDConnectedTransducer.TRANSDUCER_TYPE.ROTARY));
            Assert.That(apdConnectedTransducer.TransducerCSMMVV, Is.EqualTo(0));
        }

        [Test]
        public void TestApdConnectedTransducerExtractDetailsException()
        {
            APDConnectedTransducer apdConnectedTransducer = new APDConnectedTransducer();
            List<string> returnValues = new List<string>()
            {
                "12345",
                "75.0",
                "2021-10-11",
                "NNN"
            };
            apdConnectedTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdConnectedTransducer.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdConnectedTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdConnectedTransducer.TransducerRecalDate, Is.EqualTo(new DateTime(2021, 10, 11).Date));
            Assert.That(apdConnectedTransducer.TransducerPPR, Is.EqualTo(0));
            Assert.That(apdConnectedTransducer.TransducerType, Is.EqualTo(APDConnectedTransducer.TRANSDUCER_TYPE.UNKNOWN));
            Assert.That(apdConnectedTransducer.TransducerCSMMVV, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJob()
        {
            APDJob apdJob = new APDJob()
            {
                JobName = "Test",
                JobDescription = "Short description",
                ReadingsPerSubgroup = 2,
                NumberOfSubgroups = 3,
                JobCommentPrompt = APDJobHeader.PROMPT_MODE.NONE,
                SubgroupCommentPrompt = APDJobHeader.PROMPT_MODE.AFTER,
                SubgroupReferencePrompt = APDJobHeader.PROMPT_MODE.BEFORE,
                RetryMode = APDJobHeader.RETRY_MODE.ALWAYS,
                GraphMode = APDJobHeader.GRAPH_MODE.GRAPH_STORED_AFTER_EVERY_READING,
                JobType = APDJobHeader.JOB_TYPE.ONLINE_CERTIFICATION,
                MeasurementMode = APDJobParameters.MEASUREMENT_MODE.PEAK,
                DisplayUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT,
                CycleEndTme = 500,
                MeasurementDirection = APDJobParameters.MEASUREMENT_DIRECTION.AUTO,
                FrequencyResponse = 1345,
                SecondaryParameter = APDJobParameters.SECONDARY_PARAMETER.ANGLE,
                ControlLimits = APDJobParameters.CONTROL_LIMITS.SAME_AS_SPEC_LIMITS,
                NumberOfPulsesToIgnore = 3,
                NumberOfMoveOnFeatures = 0,
                ClickDipThreshold = 5,
                AuditAngle = 0,
                PrimaryThreshold = 5,
                PrimaryLSL = 10,
                PrimaryLCL = 10,
                PrimaryTarget = 20,
                PrimaryUCL = 30,
                PrimaryUSL = 30,
                SecondaryThreshold = 15,
                SecondaryLSL = 100,
                SecondaryLCL = 100,
                SecondaryTarget = 200,
                SecondaryUCL = 300,
                SecondaryUSL = 300,
                TransducerDetailsPresent = APDJobParameters.TRANSDUCER_DETAILS.PRESENT,
                TransducerType = APDJobTransducer.TRANSDUCER_TYPE.UTA,
                TransducerSpan = 75,
                TransducerSpanUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM,
                TransducerPPR = 180,
                TransducerBridgeResistance = 300,
                TransducerMillivoltsPerVolt = 2,
                TransducerTorqueAt2mVV = 75,
                TransducerSerialNumber = 12345,
                AdapterSelectionMode = APDJobTransducer.ADAPTER_SELECTION_MODE.ID_NUMBER,
                AdapterIDNumber = 15,
                AdapterLength = 0
            };

            // Check result
            Assert.That(apdJob.UUID, Is.Not.EqualTo(ZeroUuid));
            Assert.That(apdJob.JobName, Is.EqualTo("Test"));
            Assert.That(apdJob.JobDescription, Is.EqualTo("Short description"));
            Assert.That(apdJob.ReadingsPerSubgroup, Is.EqualTo(2));
            Assert.That(apdJob.NumberOfSubgroups, Is.EqualTo(3));
            Assert.That(apdJob.JobCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.NONE));
            Assert.That(apdJob.SubgroupCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.AFTER));
            Assert.That(apdJob.SubgroupReferencePrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.BEFORE));
            Assert.That(apdJob.RetryMode, Is.EqualTo(APDJobHeader.RETRY_MODE.ALWAYS));
            Assert.That(apdJob.GraphMode, Is.EqualTo(APDJobHeader.GRAPH_MODE.GRAPH_STORED_AFTER_EVERY_READING));
            Assert.That(apdJob.JobType, Is.EqualTo(APDJobHeader.JOB_TYPE.ONLINE_CERTIFICATION));
            Assert.That(apdJob.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJob.DisplayUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT));
            Assert.That(apdJob.CycleEndTme, Is.EqualTo(500));
            Assert.That(apdJob.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.AUTO));
            Assert.That(apdJob.FrequencyResponse, Is.EqualTo(1345));
            Assert.That(apdJob.SecondaryParameter, Is.EqualTo(APDJobParameters.SECONDARY_PARAMETER.ANGLE));
            Assert.That(apdJob.ControlLimits, Is.EqualTo(APDJobParameters.CONTROL_LIMITS.SAME_AS_SPEC_LIMITS));
            Assert.That(apdJob.NumberOfPulsesToIgnore, Is.EqualTo(3));
            Assert.That(apdJob.NumberOfMoveOnFeatures, Is.EqualTo(0));
            Assert.That(apdJob.ClickDipThreshold, Is.EqualTo(5));
            Assert.That(apdJob.AuditAngle, Is.EqualTo(0));
            Assert.That(apdJob.PrimaryThreshold, Is.EqualTo(5));
            Assert.That(apdJob.PrimaryLSL, Is.EqualTo(10));
            Assert.That(apdJob.PrimaryLCL, Is.EqualTo(10));
            Assert.That(apdJob.PrimaryTarget, Is.EqualTo(20));
            Assert.That(apdJob.PrimaryUCL, Is.EqualTo(30));
            Assert.That(apdJob.PrimaryUSL, Is.EqualTo(30));
            Assert.That(apdJob.SecondaryThreshold, Is.EqualTo(15));
            Assert.That(apdJob.SecondaryLSL, Is.EqualTo(100));
            Assert.That(apdJob.SecondaryLCL, Is.EqualTo(100));
            Assert.That(apdJob.SecondaryTarget, Is.EqualTo(200));
            Assert.That(apdJob.SecondaryUCL, Is.EqualTo(300));
            Assert.That(apdJob.SecondaryUSL, Is.EqualTo(300));
            Assert.That(apdJob.TransducerDetailsPresent, Is.EqualTo(APDJobParameters.TRANSDUCER_DETAILS.PRESENT));
            Assert.That(apdJob.TransducerType, Is.EqualTo(APDJobTransducer.TRANSDUCER_TYPE.UTA));
            Assert.That(apdJob.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJob.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJob.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdJob.TransducerBridgeResistance, Is.EqualTo(300));
            Assert.That(apdJob.TransducerMillivoltsPerVolt, Is.EqualTo(2));
            Assert.That(apdJob.TransducerTorqueAt2mVV, Is.EqualTo(75));
            Assert.That(apdJob.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdJob.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.ID_NUMBER));
            Assert.That(apdJob.AdapterIDNumber, Is.EqualTo(15));
            Assert.That(apdJob.AdapterLength, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobLongerDescription()
        {
            APDJob apdJob = new APDJob {JobDescription = "Long description for job which is empty"};

            // Check result
            Assert.That(apdJob.JobDescription, Is.EqualTo("Long description for job which is empty"));
        }

        [Test]
        public void TestApdJobEvenLongerDescription()
        {
            APDJob apdJob = new APDJob
            {
                JobDescription = "Very long description for a job which does nothing at all and goes on forever"
            };

            // Check result
            Assert.That(apdJob.JobDescription, Is.EqualTo("Very long description for a job which does nothing at all and goes on forever"));
        }

        [Test]
        public void TestApdJobTooLongDescription()
        {
            APDJob apdJob = new APDJob
            {
                JobDescription =
                    "Too long description for a job which does nothing at all and goes on and on and on and on and on and on and on"
            };

            // Check result
            Assert.That(apdJob.JobDescription, Is.EqualTo("Too long description for a job which does nothing at all and goes on and on and on and on and on and"));
        }

        [Test]
        public void TestApdJobHeaderGetDetails()
        {
            APDJobHeader apdJobHeader = new APDJobHeader
            {
                UUID = ZeroUuid,
                JobName = "Test",
                JobDescriptionPart1 = "Test",
                JobDescriptionPart2 = "",
                JobDescriptionPart3 = "",
                ReadingsPerSubgroup = 2,
                NumberOfSubgroups = 3,
                JobCommentPrompt = APDJobHeader.PROMPT_MODE.NONE,
                SubgroupCommentPrompt = APDJobHeader.PROMPT_MODE.AFTER,
                SubgroupReferencePrompt = APDJobHeader.PROMPT_MODE.BEFORE,
                RetryMode = APDJobHeader.RETRY_MODE.ALWAYS,
                GraphMode = APDJobHeader.GRAPH_MODE.GRAPH_STORED_AFTER_EVERY_READING,
                JobType = APDJobHeader.JOB_TYPE.ONLINE_CERTIFICATION
            };
            List<string> jobDetails = apdJobHeader.GetDetails();

            // Check result
            Assert.That(jobDetails[0], Is.EqualTo(ZeroUuid));
            jobDetails.RemoveAt(0);
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_NAME], Is.EqualTo("5400650073007400"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_1], Is.EqualTo("5400650073007400"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_2], Is.Empty);
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_DESCRIPTION_PART_3], Is.Empty);
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.READINGS_PER_SUBGROUP], Is.EqualTo("2"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.NUMBER_OF_SUBGROUPS], Is.EqualTo("3"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_COMMENT_PROMPT], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.SUBGROUP_COMMENT_PROMPT], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.SUBGROUP_REFERENCE_PROMPT], Is.EqualTo("2"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.RETRY_MODE], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.GRAPH_MODE], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobHeader.JOB_HEADER_DETAILS_FIELD.JOB_TYPE], Is.EqualTo("1"));
        }

        [Test]
        public void TestApdJobHeaderExtractDetails()
        {
            APDJobHeader apdJobHeader = new APDJobHeader();
            List<string> returnValues = new List<string>()
            {
                "0054006500730074",
                "0054006500730074",
                "",
                "",
                "2",
                "3",
                "0",
                "1",
                "2",
                "1",
                "1",
                "1"
            };
            apdJobHeader.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobHeader.JobName, Is.EqualTo("Test"));
            Assert.That(apdJobHeader.JobDescriptionPart1, Is.EqualTo("Test"));
            Assert.That(apdJobHeader.JobDescriptionPart2, Is.Empty);
            Assert.That(apdJobHeader.JobDescriptionPart3, Is.Empty);
            Assert.That(apdJobHeader.ReadingsPerSubgroup, Is.EqualTo(2));
            Assert.That(apdJobHeader.NumberOfSubgroups, Is.EqualTo(3));
            Assert.That(apdJobHeader.JobCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.NONE));
            Assert.That(apdJobHeader.SubgroupCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.AFTER));
            Assert.That(apdJobHeader.SubgroupReferencePrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.BEFORE));
            Assert.That(apdJobHeader.RetryMode, Is.EqualTo(APDJobHeader.RETRY_MODE.ALWAYS));
            Assert.That(apdJobHeader.GraphMode, Is.EqualTo(APDJobHeader.GRAPH_MODE.GRAPH_STORED_AFTER_EVERY_READING));
            Assert.That(apdJobHeader.JobType, Is.EqualTo(APDJobHeader.JOB_TYPE.ONLINE_CERTIFICATION));
        }

        [Test]
        public void TestApdJobHeaderExtractDetailsException()
        {
            APDJobHeader apdJobHeader = new APDJobHeader();
            List<string> returnValues = new List<string>()
            {
                "0054006500730074",
                "0054006500730074",
                "",
                "",
                "D"
            };
            apdJobHeader.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobHeader.JobName, Is.EqualTo("Test"));
            Assert.That(apdJobHeader.JobDescriptionPart1, Is.EqualTo("Test"));
            Assert.That(apdJobHeader.JobDescriptionPart2, Is.Empty);
            Assert.That(apdJobHeader.JobDescriptionPart3, Is.Empty);
            Assert.That(apdJobHeader.ReadingsPerSubgroup, Is.EqualTo(0));
            Assert.That(apdJobHeader.NumberOfSubgroups, Is.EqualTo(0));
            Assert.That(apdJobHeader.JobCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.NONE));
            Assert.That(apdJobHeader.SubgroupCommentPrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.NONE));
            Assert.That(apdJobHeader.SubgroupReferencePrompt, Is.EqualTo(APDJobHeader.PROMPT_MODE.NONE));
            Assert.That(apdJobHeader.RetryMode, Is.EqualTo(APDJobHeader.RETRY_MODE.NEVER));
            Assert.That(apdJobHeader.GraphMode, Is.EqualTo(APDJobHeader.GRAPH_MODE.NO_GRAPH));
            Assert.That(apdJobHeader.JobType, Is.EqualTo(APDJobHeader.JOB_TYPE.STANDARD));
        }

        [Test]
        public void TestApdJobParametersGetDetails()
        {
            APDJobParameters apdJobParameters = new APDJobParameters
            {
                UUID = ZeroUuid,
                MeasurementMode = APDJobParameters.MEASUREMENT_MODE.PEAK,
                DisplayUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT,
                CycleEndTme = 500,
                MeasurementDirection = APDJobParameters.MEASUREMENT_DIRECTION.AUTO,
                FrequencyResponse = 1345,
                SecondaryParameter = APDJobParameters.SECONDARY_PARAMETER.ANGLE,
                ControlLimits = APDJobParameters.CONTROL_LIMITS.SAME_AS_SPEC_LIMITS,
                NumberOfPulsesToIgnore = 3,
                NumberOfMoveOnFeatures = 0,
                ClickDipThreshold = 5,
                AuditAngle = 0,
                PrimaryThreshold = 5,
                PrimaryLSL = 10,
                PrimaryLCL = 10,
                PrimaryTarget = 20,
                PrimaryUCL = 30,
                PrimaryUSL = 30,
                SecondaryThreshold = 15,
                SecondaryLSL = 100,
                SecondaryLCL = 100,
                SecondaryTarget = 200,
                SecondaryUCL = 300,
                SecondaryUSL = 300,
                TransducerDetailsPresent = APDJobParameters.TRANSDUCER_DETAILS.ABSENT
            };
            List<string> jobDetails = apdJobParameters.GetDetails();

            // Check result
            Assert.That(jobDetails[0], Is.EqualTo(ZeroUuid));
            jobDetails.RemoveAt(0);
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.MEASUREMENT_MODE], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.DISPLAY_UNITS], Is.EqualTo("01"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.CYCLE_END_TIME], Is.EqualTo("500"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.MEASUREMENT_DIRECTION], Is.EqualTo("2"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.FREQUENCY_RESPONSE], Is.EqualTo("1345"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_PARAMETER], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.USE_CONTROL_LIMITS], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.NUMBER_OF_PULSES_TO_IGNORE], Is.EqualTo("3"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.NUMBER_OF_MOVE_ON_FEATURES], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.CLICK_DIP_THRESHOLD], Is.EqualTo("5"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.AUDIT_ANGLE], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_THRESHOLD], Is.EqualTo("5"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_LSL], Is.EqualTo("10"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_LCL], Is.EqualTo("10"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_TARGET], Is.EqualTo("20"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_UCL], Is.EqualTo("30"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.PRIMARY_USL], Is.EqualTo("30"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_THRESHOLD], Is.EqualTo("15"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_LSL], Is.EqualTo("100"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_LCL], Is.EqualTo("100"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_TARGET], Is.EqualTo("200"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_UCL], Is.EqualTo("300"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.SECONDARY_USL], Is.EqualTo("300"));
            Assert.That(jobDetails[(int)APDJobParameters.JOB_PARAMETERS_DETAILS_FIELD.TRANSDUCER_DETAILS], Is.EqualTo("0"));
        }

        [Test]
        public void TestApdJobParametersExtractDetails()
        {
            APDJobParameters apdJobParameters = new APDJobParameters();
            List<string> returnValues = new List<string>()
            {
                "1",
                "01",
                "500",
                "2",
                "1345",
                "1",
                "0",
                "3",
                "0",
                "5",
                "0",
                "5",
                "10",
                "10",
                "20",
                "30",
                "30",
                "15",
                "100",
                "100",
                "200",
                "300",
                "300",
                "0"
            };
            apdJobParameters.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobParameters.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJobParameters.DisplayUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT));
            Assert.That(apdJobParameters.CycleEndTme, Is.EqualTo(500));
            Assert.That(apdJobParameters.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.AUTO));
            Assert.That(apdJobParameters.FrequencyResponse, Is.EqualTo(1345));
            Assert.That(apdJobParameters.SecondaryParameter, Is.EqualTo(APDJobParameters.SECONDARY_PARAMETER.ANGLE));
            Assert.That(apdJobParameters.ControlLimits, Is.EqualTo(APDJobParameters.CONTROL_LIMITS.SAME_AS_SPEC_LIMITS));
            Assert.That(apdJobParameters.NumberOfPulsesToIgnore, Is.EqualTo(3));
            Assert.That(apdJobParameters.NumberOfMoveOnFeatures, Is.EqualTo(0));
            Assert.That(apdJobParameters.ClickDipThreshold, Is.EqualTo(5));
            Assert.That(apdJobParameters.AuditAngle, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryThreshold, Is.EqualTo(5));
            Assert.That(apdJobParameters.PrimaryLSL, Is.EqualTo(10));
            Assert.That(apdJobParameters.PrimaryLCL, Is.EqualTo(10));
            Assert.That(apdJobParameters.PrimaryTarget, Is.EqualTo(20));
            Assert.That(apdJobParameters.PrimaryUCL, Is.EqualTo(30));
            Assert.That(apdJobParameters.PrimaryUSL, Is.EqualTo(30));
            Assert.That(apdJobParameters.SecondaryThreshold, Is.EqualTo(15));
            Assert.That(apdJobParameters.SecondaryLSL, Is.EqualTo(100));
            Assert.That(apdJobParameters.SecondaryLCL, Is.EqualTo(100));
            Assert.That(apdJobParameters.SecondaryTarget, Is.EqualTo(200));
            Assert.That(apdJobParameters.SecondaryUCL, Is.EqualTo(300));
            Assert.That(apdJobParameters.SecondaryUSL, Is.EqualTo(300));
            Assert.That(apdJobParameters.TransducerDetailsPresent, Is.EqualTo(APDJobParameters.TRANSDUCER_DETAILS.ABSENT));
        }

        [Test]
        public void TestApdJobParametersExtractDetailsException()
        {
            APDJobParameters apdJobParameters = new APDJobParameters();
            List<string> returnValues = new List<string>()
            {
                "1",
                "01",
                "NNN"
            };
            apdJobParameters.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobParameters.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJobParameters.DisplayUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_LBFT));
            Assert.That(apdJobParameters.CycleEndTme, Is.EqualTo(0));
            Assert.That(apdJobParameters.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.CLOCKWISE));
            Assert.That(apdJobParameters.FrequencyResponse, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryParameter, Is.EqualTo(APDJobParameters.SECONDARY_PARAMETER.NONE));
            Assert.That(apdJobParameters.ControlLimits, Is.EqualTo(APDJobParameters.CONTROL_LIMITS.SAME_AS_SPEC_LIMITS));
            Assert.That(apdJobParameters.NumberOfPulsesToIgnore, Is.EqualTo(0));
            Assert.That(apdJobParameters.NumberOfMoveOnFeatures, Is.EqualTo(0));
            Assert.That(apdJobParameters.ClickDipThreshold, Is.EqualTo(0));
            Assert.That(apdJobParameters.AuditAngle, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryThreshold, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryLSL, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryLCL, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryTarget, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryUCL, Is.EqualTo(0));
            Assert.That(apdJobParameters.PrimaryUSL, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryThreshold, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryLSL, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryLCL, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryTarget, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryUCL, Is.EqualTo(0));
            Assert.That(apdJobParameters.SecondaryUSL, Is.EqualTo(0));
            Assert.That(apdJobParameters.TransducerDetailsPresent, Is.EqualTo(APDJobParameters.TRANSDUCER_DETAILS.ABSENT));
        }

        [Test]
        public void TestApdJobTransducerGetDetails()
        {
            APDJobTransducer apdJobTransducer = new APDJobTransducer
            {
                UUID = ZeroUuid,
                TransducerType = APDJobTransducer.TRANSDUCER_TYPE.UTA,
                TransducerSpan = 75,
                TransducerSpanUnits = APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM,
                TransducerPPR = 180,
                TransducerBridgeResistance = 300,
                TransducerMillivoltsPerVolt = 2,
                TransducerTorqueAt2mVV = 75,
                TransducerSerialNumber = 12345,
                AdapterSelectionMode = APDJobTransducer.ADAPTER_SELECTION_MODE.ID_NUMBER,
                AdapterIDNumber = 15,
                AdapterLength = 0,
                AdapterMultiplier = 0
            };
            List<string> jobDetails = apdJobTransducer.GetDetails();

            // Check result
            Assert.That(jobDetails[0], Is.EqualTo(ZeroUuid));
            jobDetails.RemoveAt(0);
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_TYPE], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SPAN], Is.EqualTo("75"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SPAN_UNITS], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_PPR], Is.EqualTo("180"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_BRIDGE_RESISTANCE], Is.EqualTo("300"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_MILLIVOLTS_PER_VOLT], Is.EqualTo("2"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_TORQUE_AT_2MVV], Is.EqualTo("75"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.TRANSDUCER_SERIAL_NUMBER], Is.EqualTo("12345"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_SELECTION_MODE], Is.EqualTo("1"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_ID_NUMBER], Is.EqualTo("15"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_LENGTH], Is.EqualTo("0"));
            Assert.That(jobDetails[(int)APDJobTransducer.JOB_TRANSDUCER_DETAILS_FIELD.ADAPTER_MULTIPLIER], Is.EqualTo("0"));
        }

        [Test]
        public void TestApdJobTransducerExtractDetails()
        {
            APDJobTransducer apdJobTransducer = new APDJobTransducer();
            List<string> returnValues = new List<string>()
            {
                "1",
                "75",
                "0",
                "180",
                "300",
                "2",
                "75",
                "12345",
                "1",
                "15",
                "0",
                "0"
            };
            apdJobTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobTransducer.TransducerType, Is.EqualTo(APDJobTransducer.TRANSDUCER_TYPE.UTA));
            Assert.That(apdJobTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJobTransducer.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobTransducer.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdJobTransducer.TransducerBridgeResistance, Is.EqualTo(300));
            Assert.That(apdJobTransducer.TransducerMillivoltsPerVolt, Is.EqualTo(2));
            Assert.That(apdJobTransducer.TransducerTorqueAt2mVV, Is.EqualTo(75));
            Assert.That(apdJobTransducer.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdJobTransducer.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.ID_NUMBER));
            Assert.That(apdJobTransducer.AdapterIDNumber, Is.EqualTo(15));
            Assert.That(apdJobTransducer.AdapterLength, Is.EqualTo(0));
            Assert.That(apdJobTransducer.AdapterMultiplier, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobTransducerExtractDetailsWithoutAdapterMultiplier()
        {
            APDJobTransducer apdJobTransducer = new APDJobTransducer();
            List<string> returnValues = new List<string>()
            {
                "1",
                "75",
                "0",
                "180",
                "300",
                "2",
                "75",
                "12345",
                "1",
                "15",
                "0"
            };
            apdJobTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobTransducer.TransducerType, Is.EqualTo(APDJobTransducer.TRANSDUCER_TYPE.UTA));
            Assert.That(apdJobTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJobTransducer.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobTransducer.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdJobTransducer.TransducerBridgeResistance, Is.EqualTo(300));
            Assert.That(apdJobTransducer.TransducerMillivoltsPerVolt, Is.EqualTo(2));
            Assert.That(apdJobTransducer.TransducerTorqueAt2mVV, Is.EqualTo(75));
            Assert.That(apdJobTransducer.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdJobTransducer.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.ID_NUMBER));
            Assert.That(apdJobTransducer.AdapterIDNumber, Is.EqualTo(15));
            Assert.That(apdJobTransducer.AdapterLength, Is.EqualTo(0));
            Assert.That(apdJobTransducer.AdapterMultiplier, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobTransducerExtractDetailsException()
        {
            APDJobTransducer apdJobTransducer = new APDJobTransducer();
            List<string> returnValues = new List<string>()
            {
                "1",
                "75",
                "0",
                "NNN"
            };
            apdJobTransducer.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobTransducer.TransducerType, Is.EqualTo(APDJobTransducer.TRANSDUCER_TYPE.UTA));
            Assert.That(apdJobTransducer.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJobTransducer.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobTransducer.TransducerPPR, Is.EqualTo(0));
            Assert.That(apdJobTransducer.TransducerBridgeResistance, Is.EqualTo(300));
            Assert.That(apdJobTransducer.TransducerMillivoltsPerVolt, Is.EqualTo(2));
            Assert.That(apdJobTransducer.TransducerTorqueAt2mVV, Is.EqualTo(0));
            Assert.That(apdJobTransducer.TransducerSerialNumber, Is.EqualTo(0));
            Assert.That(apdJobTransducer.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.NONE));
            Assert.That(apdJobTransducer.AdapterIDNumber, Is.EqualTo(0));
            Assert.That(apdJobTransducer.AdapterLength, Is.EqualTo(0));
            Assert.That(apdJobTransducer.AdapterMultiplier, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobResultExtractDetails()
        {
            APDJobResult apdJobResult = new APDJobResult();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                ZeroUuid,
                "1",
                "1",
                "1500",
                "0",
                "12:00:00",
                "2021-10-31",
                "1",
                "12345",
                "75",
                "0",
                "180",
                "24.5",
                "2",
                "123.5",
                "2",
                "0",
                "0",
                "0054006500730074",
                "1000",
                "1000",
                "0",
                "3",
                "0",
                "0",
                "0",
                "0"
            };
            apdJobResult.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobResult.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.UserUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.ReadingNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.Duration, Is.EqualTo(1500));
            Assert.That(apdJobResult.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.CLOCKWISE));
            Assert.That(apdJobResult.Time.Hour, Is.EqualTo(12));
            Assert.That(apdJobResult.Time.Minute, Is.EqualTo(0));
            Assert.That(apdJobResult.Time.Second, Is.EqualTo(0));
            Assert.That(apdJobResult.Date.Year, Is.EqualTo(2021));
            Assert.That(apdJobResult.Date.Month, Is.EqualTo(10));
            Assert.That(apdJobResult.Date.Day, Is.EqualTo(31));
            Assert.That(apdJobResult.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJobResult.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdJobResult.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJobResult.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobResult.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdJobResult.PrimaryValue, Is.EqualTo(24.5));
            Assert.That(apdJobResult.PrimaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.OK));
            Assert.That(apdJobResult.SecondaryValue, Is.EqualTo(123.5));
            Assert.That(apdJobResult.SecondaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.OK));
            Assert.That(apdJobResult.TertiaryValue, Is.EqualTo(0));
            Assert.That(apdJobResult.TertiaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.NOT_USED));
            Assert.That(apdJobResult.CauseComment, Is.EqualTo("Test"));
            Assert.That(apdJobResult.PrimaryValuePeakSampleNumber, Is.EqualTo(1000));
            Assert.That(apdJobResult.SecondaryValuePeakSampleNumber, Is.EqualTo(1000));
            Assert.That(apdJobResult.TertiaryValuePeakSampleNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.NONE));
            Assert.That(apdJobResult.AdapterIDNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterLength, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterMultiplier, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobResultExtractDetailsNoAdapter()
        {
            APDJobResult apdJobResult = new APDJobResult();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                ZeroUuid,
                "1",
                "1",
                "1500",
                "0",
                "12:00:00",
                "2021-10-31",
                "1",
                "12345",
                "75",
                "0",
                "180",
                "24.5",
                "2",
                "123.5",
                "2",
                "0",
                "0",
                "0054006500730074",
                "1000",
                "1000"
            };
            apdJobResult.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobResult.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.UserUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.ReadingNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.Duration, Is.EqualTo(1500));
            Assert.That(apdJobResult.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.CLOCKWISE));
            Assert.That(apdJobResult.Time.Hour, Is.EqualTo(12));
            Assert.That(apdJobResult.Time.Minute, Is.EqualTo(0));
            Assert.That(apdJobResult.Time.Second, Is.EqualTo(0));
            Assert.That(apdJobResult.Date.Year, Is.EqualTo(2021));
            Assert.That(apdJobResult.Date.Month, Is.EqualTo(10));
            Assert.That(apdJobResult.Date.Day, Is.EqualTo(31));
            Assert.That(apdJobResult.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJobResult.TransducerSerialNumber, Is.EqualTo(12345));
            Assert.That(apdJobResult.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdJobResult.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobResult.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdJobResult.PrimaryValue, Is.EqualTo(24.5));
            Assert.That(apdJobResult.PrimaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.OK));
            Assert.That(apdJobResult.SecondaryValue, Is.EqualTo(123.5));
            Assert.That(apdJobResult.SecondaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.OK));
            Assert.That(apdJobResult.TertiaryValue, Is.EqualTo(0));
            Assert.That(apdJobResult.TertiaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.NOT_USED));
            Assert.That(apdJobResult.CauseComment, Is.EqualTo("Test"));
            Assert.That(apdJobResult.PrimaryValuePeakSampleNumber, Is.EqualTo(1000));
            Assert.That(apdJobResult.SecondaryValuePeakSampleNumber, Is.EqualTo(1000));
        }

        [Test]
        public void TestApdJobResultExtractDetailsException()
        {
            APDJobResult apdJobResult = new APDJobResult();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                ZeroUuid,
                "1",
                "1",
                "1500",
                "0",
                "25:00:00"
            };
            apdJobResult.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobResult.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.UserUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobResult.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.ReadingNumber, Is.EqualTo(1));
            Assert.That(apdJobResult.Duration, Is.EqualTo(1500));
            Assert.That(apdJobResult.MeasurementDirection, Is.EqualTo(APDJobParameters.MEASUREMENT_DIRECTION.CLOCKWISE));
            Assert.That(apdJobResult.Date.Date, Is.EqualTo(DateTime.Now.Date));
            Assert.That(apdJobResult.MeasurementMode, Is.EqualTo(APDJobParameters.MEASUREMENT_MODE.PEAK));
            Assert.That(apdJobResult.TransducerSerialNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.TransducerSpan, Is.EqualTo(0));
            Assert.That(apdJobResult.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdJobResult.TransducerPPR, Is.EqualTo(0));
            Assert.That(apdJobResult.PrimaryValue, Is.EqualTo(0));
            Assert.That(apdJobResult.PrimaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.NOT_USED));
            Assert.That(apdJobResult.SecondaryValue, Is.EqualTo(0));
            Assert.That(apdJobResult.SecondaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.NOT_USED));
            Assert.That(apdJobResult.TertiaryValue, Is.EqualTo(0));
            Assert.That(apdJobResult.TertiaryValueStatus, Is.EqualTo(APDJobResult.JOB_RESULT_STATUS.NOT_USED));
            Assert.That(apdJobResult.CauseComment, Is.Empty);
            Assert.That(apdJobResult.PrimaryValuePeakSampleNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.SecondaryValuePeakSampleNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.TertiaryValuePeakSampleNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterSelectionMode, Is.EqualTo(APDJobTransducer.ADAPTER_SELECTION_MODE.NONE));
            Assert.That(apdJobResult.AdapterIDNumber, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterLength, Is.EqualTo(0));
            Assert.That(apdJobResult.AdapterMultiplier, Is.EqualTo(0));
        }

        [Test]
        public void TestApdJobReadingCountExtractDetails()
        {
            APDJobReadingCount apdJobReadingCount = new APDJobReadingCount {UUID = ZeroUuid};
            List<string> returnValues = new List<string>()
            {
                "10;3",
                "5;0"
            };
            apdJobReadingCount.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdJobReadingCount.UUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdJobReadingCount.Total, Is.EqualTo(15));
            Assert.That(apdJobReadingCount.SubgroupCounts.Count, Is.EqualTo(2));
            Assert.That(apdJobReadingCount.SubgroupCounts[0].Total, Is.EqualTo(10));
            Assert.That(apdJobReadingCount.SubgroupCounts[0].SubgroupComments, Is.EqualTo(APDReadingCount.SUBGROUP_COMMENT.BOTH));
            Assert.That(apdJobReadingCount.SubgroupCounts[1].Total, Is.EqualTo(5));
            Assert.That(apdJobReadingCount.SubgroupCounts[1].SubgroupComments, Is.EqualTo(APDReadingCount.SUBGROUP_COMMENT.NONE));
        }

        [Test]
        public void TestApdReadingCountExtractDetails()
        {
            APDReadingCount apdReadingCount = new APDReadingCount();
            List<string> returnValues = new List<string>()
            {
                "10",
                "3"
            };
            apdReadingCount.ExtractDetails(returnValues.ToArray());

            // Check result
            Assert.That(apdReadingCount.Total, Is.EqualTo(10));
            Assert.That(apdReadingCount.SubgroupComments, Is.EqualTo(APDReadingCount.SUBGROUP_COMMENT.BOTH));
        }

        [Test]
        public void TestApdReadingCountExtractDetailsException()
        {
            APDReadingCount apdReadingCount = new APDReadingCount();
            List<string> returnValues = new List<string>()
            {
                "10",
                "N"
            };
            apdReadingCount.ExtractDetails(returnValues.ToArray());

            // Check result
            Assert.That(apdReadingCount.Total, Is.EqualTo(10));
            Assert.That(apdReadingCount.SubgroupComments, Is.EqualTo(APDReadingCount.SUBGROUP_COMMENT.NONE));
        }

        [Test]
        public void TestApdRoundGetDetails()
        {
            APDRound apdRound = new APDRound
            {
                UUID = ZeroUuid,
                RoundName = "Test",
                RoundDescription = "Test",
                NumberOfJobs = 2,
                RoundDirection = APDRound.ROUND_DIRECTION.HORIZONTAL
            };
            List<string> roundDetails = apdRound.GetDetails();

            // Check result
            Assert.That(roundDetails[0], Is.EqualTo(ZeroUuid));
            roundDetails.RemoveAt(0);
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.ROUND_NAME], Is.EqualTo("5400650073007400"));
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_1], Is.EqualTo("5400650073007400"));
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_2], Is.Empty);
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.ROUND_DESCRIPTION_3], Is.Empty);
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.NUMBER_OF_JOBS], Is.EqualTo("2"));
            Assert.That(roundDetails[(int)APDRound.ROUND_DETAILS_FIELD_LATER.ROUND_DIRECTION], Is.EqualTo("2"));
        }

        [Test]
        public void TestApdRoundExtractDetails()
        {
            APDRound apdRound = new APDRound();
            List<string> returnValues = new List<string>()
            {
                "5400650073007400",
                "5400650073007400",
                "",
                "",
                "2",
                "3"
            };
            apdRound.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdRound.RoundName, Is.EqualTo("Test"));
            Assert.That(apdRound.RoundDescriptionPart1, Is.EqualTo("Test"));
            Assert.That(apdRound.RoundDescriptionPart2, Is.Empty);
            Assert.That(apdRound.RoundDescriptionPart3, Is.Empty);
            Assert.That(apdRound.NumberOfJobs, Is.EqualTo(2));
            Assert.That(apdRound.RoundDirection, Is.EqualTo(APDRound.ROUND_DIRECTION.VERTICAL_WITH_PROMPT));
        }

        [Test]
        public void TestApdShortRoundExtractDetails()
        {
            APDRound apdRound = new APDRound();
            List<string> returnValues = new List<string>()
            {
                "5400650073007400",
                "5400650073007400",
                "2",
                "3"
            };
            apdRound.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdRound.RoundName, Is.EqualTo("Test"));
            Assert.That(apdRound.RoundDescriptionPart1, Is.EqualTo("Test"));
            Assert.That(apdRound.NumberOfJobs, Is.EqualTo(2));
            Assert.That(apdRound.RoundDirection, Is.EqualTo(APDRound.ROUND_DIRECTION.VERTICAL_WITH_PROMPT));
        }

        [Test]
        public void TestApdRoundExtractDetailsException()
        {
            APDRound apdRound = new APDRound();
            List<string> returnValues = new List<string>()
            {
                "5400650073007400",
                "5400650073007400",
                "",
                "",
                "NNN"
            };
            apdRound.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdRound.RoundName, Is.EqualTo("Test"));
            Assert.That(apdRound.RoundDescriptionPart1, Is.EqualTo("Test"));
            Assert.That(apdRound.RoundDescriptionPart2, Is.Empty);
            Assert.That(apdRound.RoundDescriptionPart3, Is.Empty);
            Assert.That(apdRound.NumberOfJobs, Is.EqualTo(0));
            Assert.That(apdRound.RoundDirection, Is.EqualTo(APDRound.ROUND_DIRECTION.ANY_ORDER));
        }

        [Test]
        public void TestApdRoundLongerDescription()
        {
            APDRound apdRound = new APDRound {RoundDescription = "Long description for round which is empty"};

            // Check result
            Assert.That(apdRound.RoundDescription, Is.EqualTo("Long description for round which is empty"));
        }

        [Test]
        public void TestApdRoundEvenLongerDescription()
        {
            APDRound apdRound = new APDRound
            {
                RoundDescription = "Very long description for a round which does nothing at all and goes on forever"
            };

            // Check result
            Assert.That(apdRound.RoundDescription, Is.EqualTo("Very long description for a round which does nothing at all and goes on forever"));
        }

        [Test]
        public void TestApdRoundTooLongDescription()
        {
            APDRound apdRound = new APDRound
            {
                RoundDescription =
                    "Too long description for a round which does nothing at all and goes on and on and on and on and on and on and on"
            };

            // Check result
            Assert.That(apdRound.RoundDescription, Is.EqualTo("Too long description for a round which does nothing at all and goes on and on and on and on and on a"));
        }

        [Test]
        public void TestApdRoundJobGetDetails()
        {
            APDRoundJob apdRoundJob = new APDRoundJob {RoundUUID = ZeroUuid, JobIndex = 0, JobUUID = ZeroUuid};
            List<string> roundDetails = apdRoundJob.GetDetails();

            // Check result
            Assert.That(roundDetails[(int)APDRoundJob.ROUND_JOB_DETAILS_FIELD.ROUND_UUID], Is.EqualTo(ZeroUuid));
            Assert.That(roundDetails[(int)APDRoundJob.ROUND_JOB_DETAILS_FIELD.JOB_INDEX], Is.EqualTo("0"));
            Assert.That(roundDetails[(int)APDRoundJob.ROUND_JOB_DETAILS_FIELD.JOB_UUID], Is.EqualTo(ZeroUuid));
        }

        [Test]
        public void TestApdRoundJobExtractDetails()
        {
            APDRoundJob apdRoundJob = new APDRoundJob();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                "0",
                ZeroUuid
            };
            apdRoundJob.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdRoundJob.RoundUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdRoundJob.JobIndex, Is.EqualTo(0));
            Assert.That(apdRoundJob.JobUUID, Is.EqualTo(ZeroUuid));
        }

        [Test]
        public void TestApdRoundJobExtractDetailsException()
        {
            APDRoundJob apdRoundJob = new APDRoundJob();
            List<string> returnValues = new List<string>()
            {
                ZeroUuid,
                "NNN"
            };
            apdRoundJob.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdRoundJob.RoundUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdRoundJob.JobIndex, Is.EqualTo(0));
            Assert.That(apdRoundJob.JobUUID, Is.Empty);
        }

        [Test]
        public void TestApdTraceExtractDetails()
        {
            APDTrace apdTrace = new APDTrace {JobUUID = ZeroUuid, SubgroupNumber = 1, ReadingNumber = 1};
            List<string> returnValues = new List<string>()
            {
                "100",
                "1000",
                "250",
                "75",
                "0",
                "180"
            };
            apdTrace.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdTrace.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdTrace.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdTrace.ReadingNumber, Is.EqualTo(1));
            Assert.That(apdTrace.SampleRate, Is.EqualTo(100));
            Assert.That(apdTrace.TotalSamples, Is.EqualTo(1000));
            Assert.That(apdTrace.CompressedDataSize, Is.EqualTo(250));
            Assert.That(apdTrace.TransducerSpan, Is.EqualTo(75));
            Assert.That(apdTrace.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdTrace.TransducerPPR, Is.EqualTo(180));
            Assert.That(apdTrace.RawTraceData.Count, Is.EqualTo(0));
            Assert.That(apdTrace.ScaledTraceData.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestApdTraceExtractDetailsException()
        {
            APDTrace apdTrace = new APDTrace {JobUUID = ZeroUuid, SubgroupNumber = 1, ReadingNumber = 1};
            List<string> returnValues = new List<string>()
            {
                "100",
                "NNN"
            };
            apdTrace.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdTrace.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdTrace.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdTrace.ReadingNumber, Is.EqualTo(1));
            Assert.That(apdTrace.SampleRate, Is.EqualTo(100));
            Assert.That(apdTrace.TotalSamples, Is.EqualTo(0));
            Assert.That(apdTrace.CompressedDataSize, Is.EqualTo(0));
            Assert.That(apdTrace.TransducerSpan, Is.EqualTo(0));
            Assert.That(apdTrace.TransducerSpanUnits, Is.EqualTo(APDJobParameters.TORQUE_FORCE_UNITS.TORQUE_NM));
            Assert.That(apdTrace.TransducerPPR, Is.EqualTo(0));
            Assert.That(apdTrace.RawTraceData.Count, Is.EqualTo(0));
            Assert.That(apdTrace.ScaledTraceData.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestApdTraceIdentifier()
        {
            APDTraceIdentifier apdTraceIdentifier = new APDTraceIdentifier
            {
                JobUUID = ZeroUuid, SubgroupNumber = 1, ReadingNumber = 1
            };

            // Check result
            Assert.That(apdTraceIdentifier.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdTraceIdentifier.SubgroupNumber, Is.EqualTo(1));
            Assert.That(apdTraceIdentifier.ReadingNumber, Is.EqualTo(1));
        }

        [Test]
        public void TestApdTracesCountExtractDetails()
        {
            APDTraceCount apdTracesCount = new APDTraceCount {JobUUID = ZeroUuid};
            List<string> returnValues = new List<string>()
            {
                "1"
            };
            apdTracesCount.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdTracesCount.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdTracesCount.TracesCount, Is.EqualTo(1));
        }

        [Test]
        public void TestApdTracesCountExtractDetailsException()
        {
            APDTraceCount apdTracesCount = new APDTraceCount {JobUUID = ZeroUuid};
            List<string> returnValues = new List<string>()
            {
                "NNN"
            };
            apdTracesCount.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdTracesCount.JobUUID, Is.EqualTo(ZeroUuid));
            Assert.That(apdTracesCount.TracesCount, Is.EqualTo(0));
        }

        [Test]
        public void TestApdTraceSample()
        {
            APDTraceSample apdTraceSample = new APDTraceSample
            {
                TorqueValue = 24.5, AngleValue = 45.6, TimeValue = 0.01, ForceValue = 0
            };

            // Check result
            Assert.That(apdTraceSample.TorqueValue, Is.EqualTo(24.5));
            Assert.That(apdTraceSample.AngleValue, Is.EqualTo(45.6));
            Assert.That(apdTraceSample.TimeValue, Is.EqualTo(0.01));
            Assert.That(apdTraceSample.ForceValue, Is.EqualTo(0));
        }

        [Test]
        public void TestApdTraceRawSample()
        {
            APDTraceRAWSample apdTraceRawSample = new APDTraceRAWSample {AnglePulseCount = 10, RawADC = 0x3245};

            // Check result
            Assert.That(apdTraceRawSample.AnglePulseCount, Is.EqualTo(10));
            Assert.That(apdTraceRawSample.RawADC, Is.EqualTo(0x3245));
        }

        [Test]
        public void TestApdUserGetDetails()
        {
            APDUser apdUser = new APDUser
            {
                FirstName = "Test",
                LastName = "Test",
                UserPrivilege = APDUser.USER_PRIVILEGE.OPERATOR,
                AuditDeviceUsername = "Test",
                AuditDevicePassword = ""
            };
            List<string> userDetails = apdUser.GetDetails();

            // Check result
            Assert.That(userDetails[0], Is.Not.EqualTo(ZeroUuid));
            userDetails.RemoveAt(0);
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.FIRST_NAME], Is.EqualTo("5400650073007400"));
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.LAST_NAME], Is.EqualTo("5400650073007400"));
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.USER_PRIVILEGE], Is.EqualTo("2"));
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.AUDIT_DEVICE_USERNAME], Is.EqualTo("5400650073007400"));
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.AUDIT_DEVICE_PASSWORD], Is.Empty);
        }

        [Test]
        public void TestApdUserReallyLongNames()
        {
            APDUser apdUser = new APDUser
            {
                FirstName = "Really long First Name of person", LastName = "Really long Last Name of person"
            };
            List<string> userDetails = apdUser.GetDetails();
            userDetails.RemoveAt(0);
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.FIRST_NAME].Length, Is.EqualTo(80));
            Assert.That(userDetails[(int)APDUser.USER_DETAILS_FIELD.LAST_NAME].Length, Is.EqualTo(80));
        }

        [Test]
        public void TestApdUserExtractDetails()
        {
            APDUser apdUser = new APDUser();
            List<string> returnValues = new List<string>()
            {
                "5400650073007400",
                "5400650073007400",
                "2",
                "5400650073007400",
                ""
            };
            apdUser.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdUser.FirstName, Is.EqualTo("Test"));
            Assert.That(apdUser.LastName, Is.EqualTo("Test"));
            Assert.That(apdUser.UserPrivilege, Is.EqualTo(APDUser.USER_PRIVILEGE.OPERATOR));
            Assert.That(apdUser.AuditDeviceUsername, Is.EqualTo("Test"));
            Assert.That(apdUser.AuditDevicePassword, Is.Empty);
        }

        [Test]
        public void TestApdUserExtractDetailsException()
        {
            APDUser apdUser = new APDUser();
            List<string> returnValues = new List<string>()
            {
                "5400650073007400",
                "5400650073007400",
                "NNN"
            };
            apdUser.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdUser.FirstName, Is.EqualTo("Test"));
            Assert.That(apdUser.LastName, Is.EqualTo("Test"));
            Assert.That(apdUser.UserPrivilege, Is.EqualTo(APDUser.USER_PRIVILEGE.OPERATOR));
            Assert.That(apdUser.AuditDeviceUsername, Is.Empty);
            Assert.That(apdUser.AuditDevicePassword, Is.Empty);
        }

        [Test]
        public void TestApdVersionsExtractDetails()
        {
            APDVersions apdVersions = new APDVersions();
            List<string> returnValues = new List<string>()
            {
                "201-4.00",
                "202-13.5",
                "203-2.00",
                "123456"
            };
            apdVersions.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdVersions.TMVersion, Is.EqualTo("201-4.00"));
            Assert.That(apdVersions.HMIVersion, Is.EqualTo("202-13.5"));
            Assert.That(apdVersions.KBVersion, Is.EqualTo("203-2.00"));
            Assert.That(apdVersions.SerialNumber, Is.EqualTo("123456"));
        }

        [Test]
        public void TestApdVersionsExtractDetailsNoSerialNumber()
        {
            APDVersions apdVersions = new APDVersions();
            List<string> returnValues = new List<string>()
            {
                "201-4.00",
                "202-13.5",
                "203-2.00"
            };
            apdVersions.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdVersions.TMVersion, Is.EqualTo("201-4.00"));
            Assert.That(apdVersions.HMIVersion, Is.EqualTo("202-13.5"));
            Assert.That(apdVersions.KBVersion, Is.EqualTo("203-2.00"));
            Assert.That(apdVersions.SerialNumber, Is.Empty);
        }

        [Test]
        public void TestApdVersionsExtractDetailsException()
        {
            APDVersions apdVersions = new APDVersions();
            List<string> returnValues = new List<string>()
            {
                "201-4.00",
                "202-13.5"
            };
            apdVersions.ExtractDetails(returnValues);

            // Check result
            Assert.That(apdVersions.TMVersion, Is.EqualTo("201-4.00"));
            Assert.That(apdVersions.HMIVersion, Is.EqualTo("202-13.5"));
            Assert.That(apdVersions.KBVersion, Is.Empty);
            Assert.That(apdVersions.SerialNumber, Is.Empty);
        }
        #endregion
    }
}