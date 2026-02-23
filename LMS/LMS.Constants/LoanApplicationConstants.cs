namespace LMS.Constants
{
    public class LoanApplicationConstants
    {
        public static class LoanApplicationConst
        {
            public const int GenderId = 3;
            public const string Male = "MALE";
            public const string Female = "FMALE";

            public const int BranchId = 21;

            public const int ApplicationTypeId = 1004;
            public const string New = "NEWAP";
            public const string Top_Up = "TOPAP";
            public const string Pre_Closure = "PREAP";
            public const string Refinance = "REFAP";
            public const string Closure = "CLOAP";
            public const string Write_Off = "WROAP";
            public const string ChangeInGuarantor = "CHIGU";

            public const int InterestCalculationTypeId = 1005;
            public const string SimpleInterest = "SIMIN";
            public const string CompoundInterest = "COMIN";

            public const int ApplicationSubTypeId = 1006;
            public const string Secure = "SECLN";
            public const string UnSecure = "UNSLN";

            public const int DocumentTypeId = 1009;
            public const int CheckListId = 1010;
            public const int MemberTypeId = 1012;

            public const int ApplicationStatusId = 1014;
            public const string PendingSubmission = "PENDS";
            public const string PendingVerification = "PENVR";
            public const string PendingApproval = "PENDA";
            public const string Approved = "APPRO";
            public const string Rejected = "REJEC";
            public const string Cancelled = "CANCE";

            public const int LoanApplicationCategoryId = 1015;
            public const string Assessment = "ESTIM";
            public const string Actual = "ACTUL";

            public const int MaritalStatusId = 1017;
            public const string Married = "MARED";
            public const string UnMarried = "UMAED";
            public const string Divorced = "DIVED";
            public const string SingleParent = "SIPNT";


            public const int AccountTypeId = 1018;
            public const int PaymentModeId = 1019;
            public const int LoanPaymentStatusId = 1020;
            public const int ApplicantRelationshipId = 1021;
            public const int CurrencyTypeId = 1022;
            public const int RepaymentModeId = 1023;

            public const int ReceivedModeId = 1024;
            public const string FaceToFace = "FCTFC";
            public const string Email = "EMAIL";
            public const string Online = "ONLIN";
            public const string Postal = "POSTL";

            public const int CurrentResidenceId = 1025;
            public const string Owned = "OWNED";
            public const string Rented = "RNTED";
            public const string CompanyProvided = "CMPPD";
            public const string Relatives = "RLTVS";

            public const int OccupationId = 1032;
            public const string Doctor = "DOCTR";
            public const string Police = "POLIC";

            public const int DesignationId = 1033;
            public const string Manager = "MANG";
            public const string GeneralManager = "MANGM";

            public const string Group = "Group";
            public const string AssignedTo = "AssignedTo";
            public const string ReAssign = "ReAssign";
            public const string LoanApplicationWorkFlow = "LAPWF";
            public const string NotesDDL = "NotesDDL";

            public const int LoanTypeId = 1003;
            public const string AgricultureLoan = "AGRIC";
            public const string BusinessLoan = "BUSIN";
            public const string HousingLoan = "HOUSH";
            public const string MedicalLoan = "MEDIC";
            public const string PersonalLoan = "PERSL";
            public const string VehicleLoan = "VEHIC";
            public const string LegacyLoan = "LEGLN";
            public const string FuneralLoan = "FUNEL";
            public const string SESSLoan = "SESSL";
            public const string COVID19HardshipLoan = "COVID";
            public const string DisasterRecoveryLoan = "DISRC";
            public const string QuickLoan = "QUICK";
        }
        public static class ReferenceNumberConstants
        {
            public const int Id = 1034;
            public const string Constant = "LAPRN";
            public const string MetadataName = "ReferenceNumber";
            public const string GenerateApplicationRefNo = "GenerateApplicationRefNo";
            public const string Prefix = "PrefixAliceName";

        }

        public static class AttachmentPath
        {
            public const int AttacthMentPathID = 1048;
            public const string AttachmentFolder = "ATFOL";
            public const string AttachmentFolderMetadataName = "AttachmentFolder";
        }

        public static class LoanEducationApplicationDetail
        {
            public const int EducationalInstitutionId = 1035;
            public const int TermTypeId = 1036;
        }

        public static class LoanHousingApplicationDetail
        {
            public const int AssistanceTypeId = 1037;
            public const int LoanPurposeTypeId = 1038;
        }

        public static class LoanMedicalApplicationDetail
        {
            public const int MedicalInstituteId = 1039;
            public const int LoanPurposeTypeId = 1040;
        }

        public static class LoanPersonalApplicationDetail
        {
            public const int PurposeTypeId = 1041;
        }

        public static class LoanVehicleApplicationDetail
        {
            public const int LoanPurposeTypeId = 1042;
            public const string Personal = "LPTPR";
            public const int VehicleTypeId = 1043;
            public const string Car = "VHCAR";
            public const int VehicleCategoryId = 1044;
            public const string New = "VCNEW";
        }

        public static class LoanBusinessApplicationDetail
        {
            public const int BusinessTypeId = 1045;
            public const string Small = "SMALL";
            public const int PurposeTypeId = 1046;
            public const string New = "PTNEW";
        }

        public static class Report
        {
            public const string Amortization_Schedule = "Amortization_Schedule_Template";
        }

        public static class LoanAccount
        {
            public static class Status
            {
                public const int Id = 1053;
                public const string LAIMP = "In Moratorium Period";
                public const string LAACT = "Active";
                public const string LADFT = "Default";
                public const string LAPCL = "Preclosed";
                public const string LAWOF = "Written Off";
                public const string LACLS = "Closed";
                public const string LARCD = "Recovered";
                public const string DEMND = "Demand";
            }
        }
    }
}
