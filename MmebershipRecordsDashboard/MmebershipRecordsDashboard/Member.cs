using System;
using System.Collections.Generic;
using System.Text;
using MmebershipRecordsDashboard;
namespace MmebershipRecordsDashboard
{
    public class Member
    {
        public string FullName { get; set; }

        public string MemberShipType { get; set; }

        public Member(string fullName, string membershipType)
        {
            FullName = fullName;
            MemberShipType = membershipType;
        }

    }
}
