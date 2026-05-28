using FitnessTrackerApp;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FitnessTrackerTests
{
    [TestClass]
    public sealed class MembershipTests
    {
        [TestMethod]
        public void JoinDate_FutureDate_ShouldThrowException()
        {
            //AAA - Arrange / Act / Assert
            //1. Arrange : Pick a date that is clearly in the future
            DateTime futureDate = DateTime.Now.AddDays(5);

            //2 Act.
            Assert.Throws<ArgumentException>(() =>
            {
                //This execution should trigger an error
                new BasicMembership("Rhyno", futureDate, 200.0);
            });
        }

        [TestMethod]
        public void MembershipClass_ShouldBeAbstract()
        {
            //Arrange & Act
            Type type = typeof(Membership);

            //Assert : Prove it cannot be made directly
            Assert.IsTrue(type.IsAbstract, "The membership class must be abstract");
        }

        [TestMethod]
        public void CalculateMonthlyFee_BasicMembership_CalculatesCorrectly()
        {
            //1. Arrange : 
            Membership member = new BasicMembership("Rhyno", DateTime.Now, 200.0);
            double expectedFee = 220.0;

            //2. Act
            double actualFee = member.CalculateMonthlyFee(4);

            //3.
            Assert.AreEqual(expectedFee, actualFee);
        }
    }
}
