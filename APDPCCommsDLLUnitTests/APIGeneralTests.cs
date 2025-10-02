using APDPCCommsDLL;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace APDPCCommsDLL_Unit_Tests
{
    public partial class Tests
    {
        #region API General Tests
        [Test]
        public void TestRequestLogLength()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));
            long logLength = 0;
            _boolResult = ApdComms.Command_Request_Log_Length(ref logLength);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(logLength, Is.EqualTo(500000));
        }

        [Test]
        public void TestRequestLog()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            var logFile = $"Log_{Guid.NewGuid()}.txt";
            if (File.Exists(logFile)) File.Delete(logFile);
            long logLength = 4;
            _boolResult = ApdComms.Command_Request_Log(logLength, logFile);
            Assert.That(_boolResult, Is.EqualTo(true));
            Thread.Sleep(100);

            _boolResult = ApdComms.Command_Delete_Log();
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestConnectedTransducer()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDConnectedTransducer connectedTransducer = new APDConnectedTransducer();
            _boolResult = ApdComms.Command_Request_Connected_Transducer(1, ref connectedTransducer);
            Assert.That(_boolResult, Is.EqualTo(true));
            Assert.That(connectedTransducer.TransducerSpan, Is.EqualTo(10));
        }

        [Test]
        public void TestTraceIdentifiers()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            List<APDTraceIdentifier> traceIdentifiers = new List<APDTraceIdentifier>();
            List<string> jobUuiDs = new List<string> {ZeroUuid};
            _boolResult = ApdComms.Command_Request_Trace_Identifiers(jobUuiDs, ref traceIdentifiers);
            Assert.That(_boolResult, Is.EqualTo(true));
        }

        [Test]
        public void TestTrace()
        {
            _boolResult = ApdComms.ConnectToAPD();
            Assert.That(_boolResult, Is.EqualTo(true));

            APDTraceIdentifier traceIdentifier = new APDTraceIdentifier();
            traceIdentifier.JobUUID = ZeroUuid;
            traceIdentifier.ReadingNumber = 1;
            traceIdentifier.SubgroupNumber = 1;
            APDTrace trace = new APDTrace();
            _boolResult = ApdComms.Command_Request_Trace(traceIdentifier, ref trace);
            Assert.That(_boolResult, Is.EqualTo(false));
        }
        #endregion
    }
}