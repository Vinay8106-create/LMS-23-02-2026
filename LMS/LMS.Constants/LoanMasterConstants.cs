namespace LMS.Constants
{
    public class LoanMasterConstants
    {
        public static class LoanMasterDraft
        {
            public const int DraftStatusId = 1001;
            public const string PendingSubmission = "PENDS";
            public const string PendingApproval = "PENDA";
            public const string Approved = "APPRO";
            public const string Rejected = "REJEC";
            public const string Cancelled = "CANCE";

            public const int LoanMasterStatusId = 1002;
            public const string LoanMasterActive = "ACTIV";
            public const string LoanMasterInActive = "INACT";

            public const int LoanTypeId = 1003;
            public const string AgricultureLoan = "AGRIC";
            public const string BusinessLoan = "BUSIN";
            public const string EducationLoan = "EDUCT";
            public const string HousingLoan = "HOUSH";
            public const string MedicalLoan = "MEDIC";
            public const string PersonalLoan = "PERSL";
            public const string VehicleLoan = "VEHIC";
            public const string LegacyLoan = "LEGLN";
            public const string FuneralLoan = "FUNEL";
            public const string SESSLoan = "SESSL";
            public const string Covid_19HardshipLoan = "COVID";
            public const string DisasterRecoveryLoan = "DISRC";
            public const string QuickLoan = "QUICK";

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
            public const string DocumentForType = "DOCUMENT_FOR_TYPE";
            public const string DocumentDDL = "DocumentDDL";

            public const int CheckListId = 1010;
            public const string CheckListForType = "CHECKLIST_FOR_TYPE";

            public const int BranchId = 21;
            public const int MemberTypeId = 1012;
            public const int FeeCategoryId = 1007;
            public const int FrequencyTypeId = 1008;
            public const int AmountTypeId = 1013;
            public const int UnAuthorized = 1001;

            public const string LoanCode = "LoanCode";
            public const string LoanMasterDraftWorkFlow = "LMDWF";
            public const string NotesDDL = "NotesDDL";
            public const string AssignedTo = "AssignedTo";
            public const string Group = "Group";
            public const string ReAssign = "ReAssign";
        }
    }
}