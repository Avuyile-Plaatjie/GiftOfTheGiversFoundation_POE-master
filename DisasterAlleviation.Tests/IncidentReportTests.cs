using System;
using DisasterAlleviation.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DisasterAlleviation.Tests
{
    [TestClass]
    public class IncidentReportTests
    {
        [TestMethod]
        public void IncidentReport_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            var report = new IncidentReport
            {
                IncidentID = 1,
                IncidentTitle = "Flood in City Center",
                IncidentDateTime = new DateTime(2025, 11, 3, 14, 0, 0),
                Location = "Cape Town",
                DisasterType = "Flood",
                Description = "Severe flooding due to heavy rainfall."
            };

            // Act & Assert
            Assert.AreEqual(1, report.IncidentID);
            Assert.AreEqual("Flood in City Center", report.IncidentTitle);
            Assert.AreEqual("Cape Town", report.Location);
            Assert.AreEqual("Flood", report.DisasterType);
            Assert.AreEqual("Severe flooding due to heavy rainfall.", report.Description);
        }

        [TestMethod]
        public void IncidentReport_ShouldSetCreatedAtAutomatically()
        {
            // Arrange
            var report = new IncidentReport();

            // Act
            var createdTime = report.CreatedAt;

            // Assert
            Assert.IsTrue((DateTime.Now - createdTime).TotalSeconds < 5,
                "CreatedAt should be automatically set to the current time.");
        }

        [TestMethod]
        public void IncidentReport_ShouldAllowEmptyDescription()
        {
            // Arrange
            var report = new IncidentReport
            {
                IncidentID = 2,
                IncidentTitle = "Fire at Factory",
                IncidentDateTime = DateTime.Now,
                Location = "Johannesburg",
                DisasterType = "Fire",
                Description = null
            };

            // Act & Assert
            Assert.IsNull(report.Description, "Description should allow null values.");
        }
    }
}

