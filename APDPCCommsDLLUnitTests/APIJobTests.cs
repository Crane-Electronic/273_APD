using System;
using NUnit.Framework;
using APDPCCommsDLL;
using System.Collections.Generic;

namespace APDPCCommsDLL_Unit_Tests
{
    public partial class Tests
    {
        #region API Job Tests

        [Test]
        public void TestClearListOfJobs()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> jobList = new List<string>
                   {"3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1",
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", 
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1",
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1",
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1",
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1",
                    "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", "3221b21f-ba2b-4447-88a2-2c762c444fa1", };
            _boolResult = ApdComms.Command_Clear_List_Of_Jobs(jobList);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestSetMaximumSubgroup()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            ApdComms.Command_Set_Maximum_Subgroups(150);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestGetMemoryLimitations()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            int maximumSubgroups = 0;
            int maximumJobs = 0;
            int maximumResults = 0;
            _boolResult = ApdComms.Command_Request_Memory_Limitations(ref maximumSubgroups, ref maximumJobs, ref maximumResults);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(maximumSubgroups, Is.EqualTo(200));
            Assert.That(maximumJobs, Is.EqualTo(150));
            Assert.That(maximumResults, Is.EqualTo(10000));
        }

        [Test]
        public void TestGetMemoryAvailability()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            int maximumSubgroups = 0;
            int availableJobs = 0;
            int availableResults = 0;
            _boolResult = ApdComms.Command_Request_Memory_Availability(ref maximumSubgroups, ref availableJobs, ref availableResults);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(maximumSubgroups, Is.EqualTo(200));
            Assert.That(availableJobs, Is.EqualTo(150));
            Assert.That(availableResults, Is.EqualTo(15000));
        }

        [Test]
        public void TestSendJob()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJob job = new APDJob
            {
                UUID = ZeroUuid,
                JobName = "Test",
                ReadingsPerSubgroup = 5,
                NumberOfSubgroups = 3,
                GraphMode = APDJobHeader.GRAPH_MODE.OMS_MODE,
                MeasurementMode = APDJobParameters.MEASUREMENT_MODE.PEAK,
                CycleEndTme = 1000,
                FrequencyResponse = 527,
                NumberOfMoveOnFeatures = 4,
                PrimaryThreshold = 3,
                PrimaryLSL = 6,
                PrimaryLCL = 6,
                PrimaryTarget = (float)7.5,
                PrimaryUCL = 9,
                PrimaryUSL = 9,
                TransducerSpan = 75,
                TransducerPPR = 180
            };
            _boolResult = ApdComms.Command_Send_Job(job);
        }

        [Test]
        public void TestGetNumberOfJobs()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            int numberOfJobs = 0;
            _boolResult = ApdComms.Command_Request_Number_Of_Jobs_Present(ref numberOfJobs);
            Assert.That(numberOfJobs, Is.EqualTo(1));
        }

        [Test]
        public void TestJobList()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<string> jobList = new List<string>();
            _boolResult = ApdComms.Command_Request_Job_List(ref jobList);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(jobList.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestGetJob()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJob job = new APDJob();
            _boolResult = ApdComms.Command_Request_Job("3221b21f-ba2b-4447-88a2-2c762c444fa1", ref job);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(job.PrimaryTarget, Is.EqualTo(7.5));
            Assert.That(job.TransducerSpan, Is.EqualTo(75));

            _boolResult = ApdComms.Command_Request_Job("3221b21f-ba2b-4447-88a2-2c762c444fa2", ref job);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(job.PrimaryTarget, Is.EqualTo(7.5));
        }

        [Test]
        public void TestGetNumberOfResults()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJobReadingCount jobReadingCount = new APDJobReadingCount();
            _boolResult = ApdComms.Command_Request_Job_Results_Count("3221b21f-ba2b-4447-88a2-2c762c444fa1", ref jobReadingCount);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(jobReadingCount.SubgroupCounts.Count, Is.EqualTo(3));
        }

        [Test]
        public void TestGetJobResult()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJobResult jobResult = new APDJobResult();
            _boolResult = ApdComms.Command_Request_Job_Result("91bd662e-b993-44fe-9177-91e96dea1a8f", 1, 1, ref jobResult);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(jobResult.Date, Is.EqualTo(new DateTime(2018, 1, 1).Date));
            Assert.That(Math.Round(jobResult.PrimaryValue, 4), Is.EqualTo(7.4976));
        }

        [Test]
        public void TestClearJobResults()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJobReadingCount jobReadingCount = new APDJobReadingCount();
            _boolResult = ApdComms.Command_Clear_Job_Results("3221b21f-ba2b-4447-88a2-2c762c444fa1");
            Assert.That(_boolResult, Is.EqualTo(true));

            _boolResult = ApdComms.Command_Clear_Job_Results("3221b21f-ba2b-4447-88a2-2c762c444fa1", true);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestGetJobComments()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDJobComments jobComments = new APDJobComments();
            _boolResult = ApdComms.Command_Request_Job_Comments("3221b21f-ba2b-4447-88a2-2c762c444fa1", 0, ref jobComments);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(jobComments.JobOrSubgroupComment, Is.EqualTo("Test"));
            Assert.That(jobComments.SubgroupReference, Is.Empty);

            jobComments = new APDJobComments();
            _boolResult = ApdComms.Command_Request_Job_Comments("3221b21f-ba2b-4447-88a2-2c762c444fa1", 1, ref jobComments);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(jobComments.JobOrSubgroupComment, Is.Empty);
            Assert.That(jobComments.SubgroupReference, Is.EqualTo("Test"));
        }
        #endregion
    }
}