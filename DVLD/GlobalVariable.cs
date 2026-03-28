using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD
{
    public  class GlobalVariable
    {

        public static clsPeopleBussiness _Person;

        public static clsUsersBussiness _User;
        
        public static clsUsersBussiness _CurrentUser;

        public static clsManageApplictionTypeBussiness _ApplicationType;

        public static clsManageTestTypeBussiness _TestTypes;

        public static clsLocalDrivingLicenseAppsBussiness _LocalDrivingLicense;

        public static clsApplicationsBussiness _Application;

        public static clsLicenseClassesBussiness _LicenseClass;

        public static clsTestAppointmentsBussiness _TestAppointment;

        public static clsTestBussiness _Test;

        public static clsDriverBussiness _Driver;

        public static clsLicenseBussiness _License;

        public static clsInternatioinalLicenseBussiness _InternationalLicense;

        public static clsDetainedLicensesBussiness _DetainedLicnese;

        public static string _FemalePath = @"C:\Users\Admin\source\repos\DVLD\Resources\Female 512.png";
        public static string _MalePath = @"C:\Users\Admin\source\repos\DVLD\Resources\Male 512.png";


        public static List<string> Countries = clsCountriesBussiness.GetAllCountries();

        public  enum EnApplicationsType
        {
            NewLocalDrivingLicenseService=1,
            RenewDrivingLicenseService=2,
            ReplacementforaLostDrivingLicense=3,
            ReplacementforaDamagedDrivingLicense=4,
            ReleaseDetainedDrivingLicsense=5,
            NewInternationalLicense=6,
            RetakeTest=8

        }

        public enum EnStatus
        {
            New = 1,
            Cancelled = 2,
            Completed = 3
        }

        public enum EnTestType
        {
            VisionTest=1,
            Written_TheoryTest=2,
            Practical_StreetTest=3
        };

        public enum enTestResult
        {
            Fail=0,
            Success=1
        }

        public enum enLicensesClasses
        {
             SmallMotorcycle=1,
             HeavyMotorcycleLicense=2,
             Ordinarydrivinglicense=3,
             Commercial=4,
             Agricultural=5,
             Smallandmediumbus=6,
             Truckandheavyvehicle=7
        }

        public enum enIssueReason
        {
            FirstTime=1,
            Renew=2,
            ReplaceForDamaged=3,
            ReplaceForLost=4
        }

        
    }
}
